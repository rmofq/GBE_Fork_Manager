using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using GBE_Fork_Manager.Models;

namespace GBE_Fork_Manager.Services;

public static class GeneratorService
{
    private const uint EXTENDED_STARTUPINFO_PRESENT = 0x00080000;
    private const uint CREATE_UNICODE_ENVIRONMENT = 0x00000400;
    private const int PROC_THREAD_ATTRIBUTE_PSEUDOCONSOLE = 0x00020016;
    private const uint INFINITE = 0xFFFFFFFF;

    private static IntPtr _inputHandle = IntPtr.Zero;

    [StructLayout(LayoutKind.Sequential)]
    private struct COORD { public short X; public short Y; }

    [StructLayout(LayoutKind.Sequential)]
    private struct SECURITY_ATTRIBUTES { public int nLength; public IntPtr lpSecurityDescriptor; public bool bInheritHandle; }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct STARTUPINFO
    {
        public int cb; public string lpReserved; public string lpDesktop; public string lpTitle;
        public int dwX; public int dwY; public int dwXSize; public int dwYSize;
        public int dwXCountChars; public int dwYCountChars; public int dwFillAttribute; public int dwFlags;
        public short wShowWindow; public short cbReserved2; public IntPtr lpReserved2;
        public IntPtr hStdInput; public IntPtr hStdOutput; public IntPtr hStdError;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct STARTUPINFOEX { public STARTUPINFO StartupInfo; public IntPtr lpAttributeList; }

    [StructLayout(LayoutKind.Sequential)]
    private struct PROCESS_INFORMATION { public IntPtr hProcess; public IntPtr hThread; public int dwProcessId; public int dwThreadId; }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool CreatePipe(out IntPtr hReadPipe, out IntPtr hWritePipe, ref SECURITY_ATTRIBUTES lpPipeAttributes, uint nSize);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern int CreatePseudoConsole(COORD size, IntPtr hInput, IntPtr hOutput, uint dwFlags, out IntPtr phPC);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern void ClosePseudoConsole(IntPtr hPC);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool InitializeProcThreadAttributeList(IntPtr lpAttributeList, int dwAttributeCount, int dwFlags, ref IntPtr lpSize);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool UpdateProcThreadAttribute(IntPtr lpAttributeList, uint dwFlags, IntPtr Attribute, IntPtr lpValue, IntPtr cbSize, IntPtr lpPreviousValue, IntPtr lpReturnSize);

    [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern bool CreateProcess(string? lpApplicationName, string lpCommandLine, IntPtr lpProcessAttributes, IntPtr lpThreadAttributes, bool bInheritHandles, uint dwCreationFlags, IntPtr lpEnvironment, string? lpCurrentDirectory, ref STARTUPINFOEX lpStartupInfo, out PROCESS_INFORMATION lpProcessInformation);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool ReadFile(IntPtr hFile, byte[] lpBuffer, uint nNumberOfBytesToRead, out uint lpNumberOfBytesRead, IntPtr lpOverlapped);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool CloseHandle(IntPtr hObject);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern uint WaitForSingleObject(IntPtr hHandle, uint dwMilliseconds);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetExitCodeProcess(IntPtr hProcess, out int lpExitCode);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool TerminateProcess(IntPtr hProcess, uint uExitCode);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool WriteFile(IntPtr hFile, byte[] lpBuffer, uint nNumberOfBytesToWrite, out uint lpNumberOfBytesWritten, IntPtr lpOverlapped);

    public static bool Validate(string path) => !string.IsNullOrWhiteSpace(path) && File.Exists(path);

    public static void WriteInput(string text)
    {
        if (_inputHandle == IntPtr.Zero) return;
        if (!text.EndsWith("\n")) text += "\r\n";
        var bytes = Encoding.UTF8.GetBytes(text);
        WriteFile(_inputHandle, bytes, (uint)bytes.Length, out _, IntPtr.Zero);
    }

    public static async Task<int> RunAsync(string exePath, string appId, Action<string> onOutput, Action<string> onError, CancellationToken ct = default)
    {
        var sa = new SECURITY_ATTRIBUTES { nLength = Marshal.SizeOf<SECURITY_ATTRIBUTES>(), bInheritHandle = true };

        if (!CreatePipe(out var hOutRead, out var hOutWrite, ref sa, 0))
            throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
        if (!CreatePipe(out var hInRead, out var hInWrite, ref sa, 0))
            throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());

        var size = new COORD { X = 120, Y = 30 };
        int hr = CreatePseudoConsole(size, hInRead, hOutWrite, 0, out var hPC);
        if (hr != 0)
            throw new System.ComponentModel.Win32Exception(hr);

        CloseHandle(hInRead);
        CloseHandle(hOutWrite);
        _inputHandle = hInWrite;

        var attrSize = IntPtr.Zero;
        InitializeProcThreadAttributeList(IntPtr.Zero, 1, 0, ref attrSize);
        var attrList = Marshal.AllocHGlobal(attrSize);
        if (!InitializeProcThreadAttributeList(attrList, 1, 0, ref attrSize))
            throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
        if (!UpdateProcThreadAttribute(attrList, 0, (IntPtr)PROC_THREAD_ATTRIBUTE_PSEUDOCONSOLE, hPC, (IntPtr)IntPtr.Size, IntPtr.Zero, IntPtr.Zero))
            throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());

        var si = new STARTUPINFOEX();
        si.StartupInfo.cb = Marshal.SizeOf<STARTUPINFOEX>();
        si.lpAttributeList = attrList;

        var pi = new PROCESS_INFORMATION();
        string cmdLine = $"\"{exePath}\" {appId}";
        string workDir = Path.GetDirectoryName(exePath) ?? "";

        bool created = CreateProcess(null, cmdLine, IntPtr.Zero, IntPtr.Zero, false, EXTENDED_STARTUPINFO_PRESENT | CREATE_UNICODE_ENVIRONMENT, IntPtr.Zero, workDir, ref si, out pi);
        if (!created)
        {
            ClosePseudoConsole(hPC);
            throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
        }

        CloseHandle(pi.hThread);

        var sb = new StringBuilder();
        bool doneDetected = false;
        var readTask = Task.Run(() =>
        {
            var buffer = new byte[4096];
            while (true)
            {
                if (ct.IsCancellationRequested)
                {
                    try { TerminateProcess(pi.hProcess, 1); } catch { }
                    break;
                }
                bool ok = ReadFile(hOutRead, buffer, (uint)buffer.Length, out uint read, IntPtr.Zero);
                if (!ok || read == 0) break;
                var text = Encoding.UTF8.GetString(buffer, 0, (int)read);
                sb.Append(text);
                int idx;
                while ((idx = sb.ToString().IndexOf('\n')) >= 0)
                {
                    var line = sb.ToString(0, idx).TrimEnd('\r');
                    sb.Remove(0, idx + 1);
                    onOutput(line);
                    if (line.Contains("done for app id", StringComparison.OrdinalIgnoreCase)) { doneDetected = true; try { ClosePseudoConsole(hPC); } catch { } break; }
                }
                if (sb.Length > 0) { onOutput(sb.ToString()); if (sb.ToString().Contains("done for app id", StringComparison.OrdinalIgnoreCase)) { doneDetected = true; try { ClosePseudoConsole(hPC); } catch { } } sb.Clear(); }
            }
            if (sb.Length > 0) onOutput(sb.ToString());
        });

        await readTask;
        WaitForSingleObject(pi.hProcess, INFINITE);
        GetExitCodeProcess(pi.hProcess, out int exitCode);
        if (doneDetected) exitCode = 0;

        _inputHandle = IntPtr.Zero;
        ClosePseudoConsole(hPC);
        CloseHandle(hOutRead);
        CloseHandle(hInWrite);
        CloseHandle(pi.hProcess);
        Marshal.FreeHGlobal(attrList);

        return exitCode;
    }
}
