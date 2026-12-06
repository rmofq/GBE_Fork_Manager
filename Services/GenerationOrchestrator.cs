using GBE_Fork_Manager.Models;

namespace GBE_Fork_Manager.Services;

public static class GenerationOrchestrator
{
    private static string? GetValidationError(GameInfo game, string generatorPath)
    {
        if (string.IsNullOrWhiteSpace(game.AppId))
            return "MissingAppId";

        if (!GeneratorService.Validate(generatorPath))
            return "MissingGenerator";

        return null;
    }

    public static async Task<GenerationResult> RunAsync(GameInfo game, string generatorPath, Func<string> getLog, Action<string> onOutput, Action<string> onError, CancellationToken ct = default)
    {
        var validationError = GetValidationError(game, generatorPath);
        if (validationError == "MissingAppId")
            return new GenerationResult { Status = "MissingAppId" };

        if (validationError == "MissingGenerator")
            return new GenerationResult { Status = "MissingGenerator" };

        onOutput($"Starting generation for {game.GameName} ({game.AppId})...");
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
