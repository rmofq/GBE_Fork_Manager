using System.Text.Json;
using GBE_Fork_Manager.Models;

namespace GBE_Fork_Manager.Services;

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
