using GBE_Fork_Manager.Services;

namespace GBE_Fork_Manager.Tests;

public class GameDetectionServiceTests
{
    [Fact]
    public void Detect_ReadsNumericSteamAppIdFile()
    {
        var directory = CreateTempDirectory();
        try
        {
            File.WriteAllText(Path.Combine(directory, "steam_appid.txt"), " 12345\r\n");

            var result = GameDetectionService.Detect(directory);

            Assert.Equal("12345", result.AppId);
            Assert.Equal("High", result.Confidence);
            Assert.Equal(string.Empty, result.Name);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public void Detect_UsesSteamEmuUrlWhenPresent()
    {
        var directory = CreateTempDirectory();
        try
        {
            File.WriteAllText(Path.Combine(directory, "steam_appid.txt"), "111");
            File.WriteAllText(Path.Combine(directory, "steam_emu.ini"), "URL=HTTPS://STORE.STEAMPOWERED.COM/APP/222333/");

            var result = GameDetectionService.Detect(directory);

            Assert.Equal("222333", result.AppId);
            Assert.Equal("High", result.Confidence);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public void Detect_LeavesInvalidAppIdAtLowConfidence()
    {
        var directory = CreateTempDirectory();
        try
        {
            File.WriteAllText(Path.Combine(directory, "steam_appid.txt"), "not-an-id");

            var result = GameDetectionService.Detect(directory);

            Assert.Equal(string.Empty, result.AppId);
            Assert.Equal("Low", result.Confidence);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    private static string CreateTempDirectory()
    {
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(path);
        return path;
    }
}
