using GBE_Fork_Manager.Models;
using GBE_Fork_Manager.Services;

namespace GBE_Fork_Manager.Tests;

public class GenerationOrchestratorTests
{
    [Fact]
    public async Task RunAsync_ReturnsMissingAppIdBeforeGeneratorValidation()
    {
        var result = await GenerationOrchestrator.RunAsync(
            new GameInfo(),
            string.Empty,
            () => string.Empty,
            _ => { },
            _ => { });

        Assert.Equal("MissingAppId", result.Status);
        Assert.Equal(-1, result.ExitCode);
    }

    [Fact]
    public async Task RunAsync_ReturnsMissingGeneratorForUnknownPath()
    {
        var result = await GenerationOrchestrator.RunAsync(
            new GameInfo { AppId = "123" },
            Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"), "generator.exe"),
            () => string.Empty,
            _ => { },
            _ => { });

        Assert.Equal("MissingGenerator", result.Status);
        Assert.Equal(-1, result.ExitCode);
    }

}
