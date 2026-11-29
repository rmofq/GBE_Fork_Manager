using System;
using System.Runtime.InteropServices;
using System.Reflection;
using System.Windows.Forms;
using GBE_Fork_Manager;

namespace GBE_Fork_Manager;

internal static class Program
{
    private static Mutex? _mutex;

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    private static extern IntPtr FindWindow(string? lpClassName, string lpWindowName);

    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    [STAThread]
    static void Main(string[] args)
    {
        const string mutexName = "Global\\GBE_Fork_Manager_SingleInstance";
        bool createdNew;
        _mutex = new Mutex(true, mutexName, out createdNew);
        if (!createdNew)
        {
            var hWnd = FindWindow(null, "GBE_Fork Manager");
            if (hWnd != IntPtr.Zero)
            {
                ShowWindow(hWnd, 9);
                SetForegroundWindow(hWnd);
            }
            return;
        }

        if (args.Contains("--screenshots"))
        {
            var form = new MainForm();
            form.CaptureAll("screenshots");
            return;
        }
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());

        _mutex.ReleaseMutex();
    }
}



