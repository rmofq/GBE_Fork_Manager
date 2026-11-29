using System.Diagnostics;
using GBE_Fork_Manager.Models;
namespace GBE_Fork_Manager.Services;

public static class FileSystemService
{
    public static bool IsValidDll(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path)) return false;
        var name = Path.GetFileName(path).ToLowerInvariant();
        return name == "steam_api.dll" || name == "steam_api64.dll";
    }

    public static string GetArchitecture(string path)
    {
        try
        {
            using var fs = new FileStream(path, FileMode.Open, FileAccess.Read);
            using var br = new BinaryReader(fs);
            if (br.ReadUInt16() != 0x5A4D) return "Unknown";
            fs.Seek(0x3C, SeekOrigin.Begin);
            int peOffset = br.ReadInt32();
            fs.Seek(peOffset, SeekOrigin.Begin);
            if (br.ReadUInt32() != 0x00004550) return "Unknown";
            ushort machine = br.ReadUInt16();
            return machine switch { 0x014C => "x86", 0x8664 => "x64", _ => "Unknown" };
        }
        catch { return "Unknown"; }
    }
}

public static class GameDetectionService
{
    public static (string AppId, string Name, string Confidence) Detect(string gameDir)
    {
        string appId = string.Empty;
        string name = string.Empty;
        string confidence = "Low";
        try
        {
            var appidFile = Path.Combine(gameDir, "steam_appid.txt");
            if (File.Exists(appidFile))
            {
                var txt = File.ReadAllText(appidFile).Trim();
                if (int.TryParse(txt, out _)) { appId = txt; confidence = "High"; }
            }
        }
        catch { }
        try
        {
            var emuFile = Path.Combine(gameDir, "steam_emu.ini");
            if (File.Exists(emuFile))
            {
                var content = File.ReadAllText(emuFile);
                var m = System.Text.RegularExpressions.Regex.Match(content, @"store\.steampowered\.com/app/(\d+)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                if (m.Success) { appId = m.Groups[1].Value; confidence = "High"; }
            }
        }
        catch { }
        return (appId, name, confidence);
    }
}

public static class SettingsService
{
    public static AppSettings Load() => new();
    public static void Save(AppSettings settings) { }
}

public static class HistoryService
{
    public static List<OperationHistory> Load() => new();
    public static void Save(List<OperationHistory> items) { }
    public static void Add(OperationHistory item) { }
    public static void Clear() { }
}

public static class GeneratorService
{
    public static bool Validate(string path) => !string.IsNullOrWhiteSpace(path) && File.Exists(path);

    public static async Task<int> RunAsync(string exePath, string appId, Action<string> onOutput, Action<string> onError, CancellationToken ct = default)
    {
        var psi = new ProcessStartInfo
        {
            FileName = exePath,
            WorkingDirectory = Path.GetDirectoryName(exePath) ?? string.Empty,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = false
        };
        psi.ArgumentList.Add(appId);
        using var proc = new Process { StartInfo = psi };
        proc.OutputDataReceived += (s, e) => { if (e.Data != null) onOutput(e.Data); };
        proc.ErrorDataReceived += (s, e) => { if (e.Data != null) onError(e.Data); };
        proc.Start();
        proc.BeginOutputReadLine();
        proc.BeginErrorReadLine();
        await proc.WaitForExitAsync(ct);
        return proc.ExitCode;
    }
}

