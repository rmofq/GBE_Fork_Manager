using System.Text.RegularExpressions;

namespace GBE_Fork_Manager.Services;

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
                var m = Regex.Match(content, @"store\.steampowered\.com/app/(\d+)", RegexOptions.IgnoreCase);
                if (m.Success) { appId = m.Groups[1].Value; confidence = "High"; }
            }
        }
        catch { }
        return (appId, name, confidence);
    }
}
