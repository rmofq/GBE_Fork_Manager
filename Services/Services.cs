using System.Text.Json;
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

public static class SteamDbSearchService
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(15) };

    public static async Task<List<SteamDbResult>> SearchAsync(string term, CancellationToken ct = default)
    {
        var results = new List<SteamDbResult>();
        if (string.IsNullOrWhiteSpace(term)) return results;
        try
        {
            var url = $"https://store.steampowered.com/api/storesearch/?term={Uri.EscapeDataString(term)}&l=english&cc=US";
            var json = await Http.GetStringAsync(url, ct);
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.TryGetProperty("items", out var items))
            {
                foreach (var item in items.EnumerateArray())
                {
                    var name = item.TryGetProperty("name", out var n) ? n.GetString() ?? "" : "";
                    var id = item.TryGetProperty("id", out var i) ? i.GetInt32().ToString() : "";
                    var img = item.TryGetProperty("tiny_image", out var t) ? t.GetString() ?? "" : "";
                    if (!string.IsNullOrEmpty(id)) results.Add(new SteamDbResult { Name = name, AppId = id, ImageUrl = img });
                }
            }
        }
        catch { }
        return results;
    }

    public static async Task<SteamDbResult?> LookupAsync(string appId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(appId)) return null;
        try
        {
            var url = $"https://store.steampowered.com/api/appdetails?appids={appId}&l=english";
            var json = await Http.GetStringAsync(url, ct);
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.TryGetProperty(appId, out var entry) && entry.TryGetProperty("success", out var succ) && succ.GetBoolean())
            {
                if (entry.TryGetProperty("data", out var data) && data.TryGetProperty("name", out var nameProp))
                {
                    var name = nameProp.GetString() ?? "";
                    var img = data.TryGetProperty("header_image", out var hi) ? hi.GetString() ?? "" : "";
                    return new SteamDbResult { Name = name, AppId = appId, ImageUrl = img };
                }
            }
        }
        catch { }
        return null;
    }
}
