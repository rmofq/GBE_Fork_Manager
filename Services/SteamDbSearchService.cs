using System.Net.Http;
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
                    if (!string.IsNullOrEmpty(id)) results.Add(new SteamDbResult { Name = name, AppId = id });
                }
            }
        }
        catch { }
        return results;
    }
}
