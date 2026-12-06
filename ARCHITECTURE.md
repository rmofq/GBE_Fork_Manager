# ARCHITECTURE.md

## Overview
Single-project WinForms app. Entry point `Program.Main` → `MainForm`. Navigation is page-based: `MainForm` hosts a content panel and swaps child forms registered in `PageCatalog`.

## Layers
- **Shell**: `MainForm`, `SidebarControl`, `PageCatalog`.
- **Forms (Views)**: one class per file under `Forms/`.
- **Controls**: reusable UI (`ModernButton`, `RoundedPanel`, `SidebarControl`).
- **Services**: static utility classes under `Services/` (file system, detection, settings, history, SteamDB HTTP, generator process, file ops, image download).
- **Models**: POCOs in `Models/Models.cs`.
- **Shared state**: `AppState` (static), `Theme` (static).

## Data Flow
1. User selects game DLL → `GameConfigurationForm` → `FileSystemService`/`GameDetectionService` → `SteamDbSearchService.LookupAsync` → confirmation dialog.
2. User runs generator → `GeneratorForm` → `GeneratorService.RunAsync` (ConPTY) → output parsed → `HistoryService.Add`.
3. User applies changes → `ApplyChangesForm` → `FileOperationService` copies steam_settings + DLL.

## Dependencies
- WinForms, .NET 8 Windows.
- External: Steam store search API (HTTP), `generate_emu_config.exe` (external binary).

## Key Shared Files
`MainForm.cs`, `AppState.cs`, `Theme.cs`, `PageCatalog.cs`, csproj. Owned by Orchestrator.
