using GBE_Fork_Manager.Models;

namespace GBE_Fork_Manager;

public static class AppState
{
    public static AppSettings Settings { get; set; } = new();
    public static GameInfo CurrentGame { get; set; } = new();
    public static event Action<string>? NavigateRequested;
    public static void Navigate(string page) => NavigateRequested?.Invoke(page);
    public static string GeneratorPath { get; set; } = string.Empty;
}
