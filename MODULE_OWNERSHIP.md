# MODULE_OWNERSHIP.md

| Module / Path | Owner Agent | Notes |
|---|---|---|
| `Services/FileSystemService.cs` | Backend | DLL validation, PE arch detection |
| `Services/GameDetectionService.cs` | Backend | App ID detection |
| `Services/SettingsService.cs` | Backend | Settings persistence (currently no-op) |
| `Services/HistoryService.cs` | Backend | History persistence (currently no-op) |
| `Services/SteamDbSearchService.cs` | Backend | Steam store HTTP search/lookup |
| `Services/GeneratorService.cs` | Backend | ConPTY process runner |
| `Services/GenerationOrchestrator.cs` | Backend | Generation validation, generator invocation, and history handoff |
| `Services/FileOperationService.cs` | Backend | Copy/backup helpers |
| `Services/ImageDownloadService.cs` | Backend/Frontend | Image download helper |
| `Forms/MainForm.cs` | Orchestrator | Shell; do not edit directly |
| `PageCatalog.cs` | Orchestrator | Root-level page registry; coordinate changes |
| `Forms/DashboardForm.cs` | Frontend | |
| `Forms/GameConfigurationForm.cs` | Frontend | |
| `Forms/GeneratorForm.cs` | Frontend | |
| `Forms/ApplyChangesForm.cs` | Frontend | |
| `Forms/HistoryForm.cs` | Frontend | |
| `Forms/SettingsForm.cs` | Frontend | |
| `Forms/AboutForm.cs` | Frontend | |
| `Forms/ChangelogForm.cs` | Frontend | |
| `Forms/SteamDbSearchDialog.cs` | Frontend | |
| `Forms/Dialogs.cs` | Frontend | |
| `Forms/DebugWindow.cs`, `Forms/DebugPasswordDialog.cs` | Frontend | |
| `Controls/*` | Frontend | |
| `Theme.cs`, `AppIcon.cs`, `AppState.cs` | Orchestrator | Shared; AppState changes require dependency review |
| `GBE_Fork_Manager.csproj`, `Tests/GBE_Fork_Manager.Tests.csproj` | Orchestrator | Coordinate project-wide dependency/build changes; test code stays with its test file owner |
| `Models/Models.cs` | Backend | Shared DTOs; coordinate changes |
| `Tests/SmokeTests.cs` | Test owner | Existing xUnit smoke tests |
| `Tests/FileSystemServiceTests.cs` | Test owner | File-system service tests |
| `Tests/GameDetectionServiceTests.cs` | Test owner | Game-detection service tests |
| `Tests/GenerationOrchestratorTests.cs` | Test owner | Generation preflight tests |
