using GBE_Fork_Manager.Models;

namespace GBE_Fork_Manager.Services;

public static class SettingsService
{
    public static AppSettings Load() => new();
    public static void Save(AppSettings settings) { }
}
