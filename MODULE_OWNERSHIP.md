# MODULE_OWNERSHIP.md

| Module / Path | Owner Agent | Notes |
|---|---|---|
| `Services/FileSystemService.cs` | Backend | DLL validation, PE arch detection |
| `Services/GameDetectionService.cs` | Backend | App ID detection |
| `Services/SettingsService.cs` | Backend | Settings persistence (currently no-op) |
| `Services/HistoryService.cs` | Backend | History persistence (currently no-op) |
| `Services/SteamDbSearchService.cs` | Backend | Steam store HTTP search/lookup |
| `Services/GeneratorService.cs` | Backend | ConPTY process runner |
| `Services/FileOperationService.cs` | Backend | Copy/backup helpers |
| `Services/ImageDownloadService.cs` | Backend/Frontend | Image download helper |
| `Forms/MainForm.cs` | Orchestrator | Shell; do not edit directly |
| `Forms/PageCatalog.cs` (root) | Orchestrator | Page registry |
| `Forms/DashboardForm.cs` | Frontend | |
| `Forms/GameConfigurationForm.cs` | Frontend | |
| `Forms/GeneratorForm.cs` | Frontend | |
| `Forms/ApplyChangesForm.cs` | Frontend | |
| `Forms/HistoryForm.cs` | Frontend | |
| `Forms/SettingsForm.cs` | Frontend | |
| `Forms/AboutForm.cs` | Frontend | |
| `Forms/SteamDbSearchDialog.cs` | Frontend | |
| `Forms/Dialogs.cs` | Frontend | |
| `Forms/DebugWindow.cs`, `DebugPasswordDialog.cs` | Frontend | |
| `Controls/*` | Frontend | |
| `Theme.cs`, `AppIcon.cs`, `AppState.cs` | Orchestrator | Shared |
| `GBE_Fork_Manager.csproj` | Orchestrator | |
| `Models/Models.cs` | Backend | Shared DTOs; coordinate changes |
