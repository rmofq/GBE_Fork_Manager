# DEPENDENCIES.md

## Internal Dependencies
- `Forms/*` depend on `Services/*`, `Models/*`, `Controls/*`, `Theme`, `AppState`.
- `Services/SteamDbSearchService` and `ImageDownloadService` depend on `System.Net.Http`.
- `Services/GeneratorService` depends on Win32 P/Invoke (kernel32).
- `MainForm` depends on `PageCatalog` and all page forms.

## Integration Contracts
- `AppState.CurrentGame: GameInfo` — shared mutable game state; navigation target.
- `AppState.GeneratorPath`, `AppState.Settings`.
- `AppState.Navigate(string page)` raises `NavigateRequested`; currently no source subscriber is wired, while `MainForm` routes sidebar navigation directly.
- Service public static methods must keep signatures (backward compat).

## External
- Steam store search/details API.
- `generate_emu_config.exe` (path configured in Settings).

## Rules for Agents
- Do not change service method signatures without orchestrator approval.
- Do not add new public state to `AppState` without orchestrator approval.
- New pages must be registered in `PageCatalog` (orchestrator-owned).
