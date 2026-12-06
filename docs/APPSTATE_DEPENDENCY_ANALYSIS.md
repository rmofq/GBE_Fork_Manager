# AppState Dependency Analysis

## Scope

This document describes the current source state without proposing an immediate `AppState` replacement or interface-based redesign. `AppState` is defined in root-level `AppState.cs` as a static class with mutable `Settings`, mutable `CurrentGame`, the `NavigateRequested` event, and mutable `GeneratorPath`.

## Consumers and Mutations

| Member | Consumers and access | Writers / mutations | Side effects |
|---|---|---|---|
| `Settings` | `Forms/SettingsForm.cs` reads it when constructing controls and saving. | `SettingsForm.Save()` mutates the existing settings object and assigns it back; reset replaces it with a new `AppSettings`. | Save calls `SettingsService.Save`; reset does not synchronize `GeneratorPath`. |
| `CurrentGame` | `Forms/GameConfigurationForm.cs`, `Forms/GeneratorForm.cs`, and `Forms/ApplyChangesForm.cs`. | Game Configuration mutates DLL path, directory, architecture, detection confidence, game name, and App ID. Apply Changes can mutate DLL path and directory after target selection. No current consumer replaces the `CurrentGame` reference. | These mutations feed detection, SteamDB lookup, generation, output paths, and file-copy operations. |
| `GeneratorPath` | `Forms/GeneratorForm.cs` validates and runs the generator and derives output paths; `Forms/ApplyChangesForm.cs` derives the generator/output folder. | `Forms/SettingsForm.cs` copies the settings value during save. | It is a second in-memory source of the generator path alongside `Settings.GeneratorPath`. |
| `NavigateRequested` / `Navigate(string)` | Navigation is requested by `DashboardForm`, `GameConfigurationForm`, `GeneratorForm`, and `ApplyChangesForm`. | The event is raised by `AppState.Navigate`; no source file subscribes to it. | Calls currently have no effect on `MainForm`. Sidebar navigation is wired separately to `MainForm.ShowPage`. |

### Mutable Model Fields Used Through AppState

- `AppSettings`: `SettingsForm` reads and writes `Theme`, `GeneratorPath`, `ConfirmBeforeClose`, and `AutoValidateGenerator`. `OutputDirectory`, `LastGameDirectory`, and `LastGeneratorDirectory` currently have no consumer in the AppState-related form flow.
- `GameInfo`: forms read or write `GameName`, `AppId`, `Architecture`, `Directory`, and `DllPath`. `DetectionConfidence` is assigned during detection but has no current reader; `Confirmed` has no current consumer or assignment in those forms.

## Consumer Inventory

| File | Dependency and behavior |
|---|---|
| `Forms/DashboardForm.cs` | Dashboard cards call `AppState.Navigate(target)` for card and child-control clicks. With no event subscriber, those calls do not switch pages. |
| `Forms/GameConfigurationForm.cs` | Reads and mutates `CurrentGame` during DLL selection, detection, SteamDB lookup, and manual App ID entry. It requests navigation to Generator after a successful selection. |
| `Forms/GeneratorForm.cs` | Reads `CurrentGame` and `GeneratorPath`, invokes `GenerationOrchestrator`, derives output paths, and requests navigation on validation/success branches. The async operation retains the captured game object reference. |
| `Forms/ApplyChangesForm.cs` | Reads game and generator paths for copy/undo operations; selecting a target DLL mutates `CurrentGame.DllPath` and `.Directory`. It requests navigation on validation failures. |
| `Forms/SettingsForm.cs` | Reads `Settings` into controls; save mutates settings and synchronizes `GeneratorPath`; reset replaces settings and saves but leaves `GeneratorPath` unchanged. |
| `Forms/MainForm.cs` | No direct `AppState` reference. It listens to `SidebarControl.NavigationRequested` and routes the sidebar to its private `ShowPage` method. |

Repository-wide source search found no `AppState.NavigateRequested +=` subscription. This is a verified integration gap, not an assumed redesign opportunity. Changing it would change behavior and should be a separate, explicitly reviewed fix that also considers sidebar selection synchronization and static-event lifetime.

## Initialization and Lifecycle

- `AppState` initializes `Settings` and `CurrentGame` with new objects and `GeneratorPath` with an empty string. There is no explicit application bootstrap that loads persisted settings.
- `Program.Main` constructs `MainForm`; screenshot mode also constructs it directly. Neither path loads `SettingsService`.
- `MainForm` creates and caches all pages from root-level `PageCatalog.cs` before showing Dashboard. `GameConfigurationForm` and `SettingsForm` read AppState during construction, not on every visit.
- `SettingsService.Load()` is currently a stub returning defaults and has no current caller. `SettingsService.Save()` is a no-op.
- Page instances are reused. `ApplyChangesForm.RefreshPaths()` has no initial or page-activation call; it runs after target DLL selection. UI values derived from global state may therefore be stale.

## Cross-Module Side Effects and Risks

- Game Configuration state changes affect generation and Apply Changes because those modules read the same mutable `CurrentGame` instance.
- Settings changes affect generation and Apply Changes through `GeneratorPath`; the settings object and the dedicated path property can diverge, notably after reset.
- Programmatic navigation calls are currently disconnected from the MainForm router, while sidebar navigation has an independent working event route.
- Public mutable objects provide no change notification, validation boundary, or concurrency control. Async generation retains the game object reference while the UI remains available.
- A static event subscription to a form would require an explicit lifetime policy to avoid retaining a disposed `MainForm`.

## Potential Ownership Boundaries

- **Game session state:** `CurrentGame` and its mutation operations could eventually belong to a dedicated game-session boundary, but current forms directly edit several fields.
- **Settings:** `Settings` and `GeneratorPath` currently overlap. A future settings boundary should establish one source of truth and a single initialization path before changing callers.
- **Navigation:** `MainForm` owns page instances and `ShowPage`; `AppState.Navigate` currently offers a second disconnected route. Navigation should be owned by the UI shell rather than made part of general mutable application state.
- **Shared contracts:** Keep `AppState` and `PageCatalog` orchestrator-owned until their consumers migrate through a reviewed API.

## Safe Isolation and Staged Recommendation

Independent service or form work can safely proceed when it preserves the current `AppState` and model contracts. Changes to shared fields, navigation wiring, generator-path synchronization, or page lifecycle cross ownership boundaries and need coordination.

1. Add characterization tests for startup defaults, settings save/reset synchronization, and programmatic navigation behavior before changing semantics.
2. Decide intended navigation and reset behavior. Treat wiring `NavigateRequested` as a focused behavior fix; synchronize sidebar state and test event lifecycle in the same change.
3. Establish one settings initialization path and one authoritative generator-path source. Persistence implementation should be a separate change behind the current service API.
4. Add explicit page activation/refresh behavior for pages with state-derived UI, especially Apply Changes.
5. Migrate direct `CurrentGame` and settings mutations incrementally to controlled operations or snapshots. Retire the static mutable API only after all consumers have moved.

Do not combine navigation repair, persistence, page refresh, and global-state replacement into one high-risk refactor. No AppState redesign is implemented by this audit remediation.
