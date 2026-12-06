using GBE_Fork_Manager.Services;

namespace GBE_Fork_Manager.Tests;

public class FileSystemServiceTests
{
    [Fact]
    public void IsValidDll_RequiresExistingRecognizedFileName()
    {
        var directory = CreateTempDirectory();
        try
        {
            var acceptedPath = Path.Combine(directory, "steam_api64.dll");
            var rejectedPath = Path.Combine(directory, "other.dll");
            File.WriteAllBytes(acceptedPath, Array.Empty<byte>());
            File.WriteAllBytes(rejectedPath, Array.Empty<byte>());

            Assert.True(FileSystemService.IsValidDll(acceptedPath));
            Assert.False(FileSystemService.IsValidDll(rejectedPath));
            Assert.False(FileSystemService.IsValidDll(Path.Combine(directory, "steam_api.dll")));
            Assert.False(FileSystemService.IsValidDll(string.Empty));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public void GetArchitecture_ReturnsUnknownForInvalidPeFile()
    {
        var directory = CreateTempDirectory();
        var path = Path.Combine(directory, "invalid.dll");
        try
        {
            File.WriteAllBytes(path, new byte[] { 0x00, 0x00 });

            Assert.Equal("Unknown", FileSystemService.GetArchitecture(path));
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
