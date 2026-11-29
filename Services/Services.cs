using GBE_Fork_Manager.Models;
namespace GBE_Fork_Manager.Services;
public static class FileSystemService
{
    public static bool IsValidDll(string path) => false;
    public static string GetArchitecture(string path) => "Unknown";
}

public static class GameDetectionService
{
    public static (string AppId, string Name, string Confidence) Detect(string gameDir) => (string.Empty, string.Empty, "Low");
}

public static class SteamDbSearchService
{
    public static Task<List<SteamDbResult>> SearchAsync(string term) => Task.FromResult(new List<SteamDbResult>());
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
    public static Task<int> RunAsync(string exePath, string appId, Action<string> onOutput, Action<string> onError, CancellationToken ct = default) => Task.FromResult(0);
}


