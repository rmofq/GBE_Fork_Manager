using Xunit;
using GBE_Fork_Manager.Services;

namespace GBE_Fork_Manager.Tests;

public class SmokeTests
{
    [Fact]
    public void FileSystemService_IsValidDll_RejectsBadPath()
    {
        Assert.False(FileSystemService.IsValidDll("C:\\nope.dll"));
        Assert.False(FileSystemService.IsValidDll(""));
    }

    [Fact]
    public void GameDetectionService_Detect_HandlesMissingDir()
    {
        var (appId, name, conf) = GameDetectionService.Detect("C:\\does\\not\\exist");
        Assert.Equal(string.Empty, appId);
    }
}
