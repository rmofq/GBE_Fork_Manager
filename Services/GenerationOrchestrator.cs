using GBE_Fork_Manager.Models;

namespace GBE_Fork_Manager.Services;

public static class GenerationOrchestrator
{
    public static async Task<GenerationResult> RunAsync(GameInfo game, string generatorPath, Func<string> getLog, Action<string> onOutput, Action<string> onError, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(game.AppId))
            return new GenerationResult { Status = "MissingAppId" };

        if (!GeneratorService.Validate(generatorPath))
            return new GenerationResult { Status = "MissingGenerator" };

        int exit = await GeneratorService.RunAsync(generatorPath, game.AppId, onOutput, onError, ct);
        var status = exit == 0 ? "Success" : "Failed";
        var outDir = Path.Combine(Path.GetDirectoryName(generatorPath) ?? "", "output", game.AppId);
        HistoryService.Add(new OperationHistory
        {
            GameName = game.GameName,
            AppId = game.AppId,
            Date = DateTime.Now,
            Status = status,
            OutputDirectory = outDir,
            Log = getLog()
        });
        return new GenerationResult { ExitCode = exit, Status = status, OutputDirectory = outDir };
    }
}
