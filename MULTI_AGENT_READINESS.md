# MULTI_AGENT_READINESS.md

## Assessment Date
2026-12-06

## Build Status
`dotnet build GBE_Fork_Manager.csproj` → 0 errors, 5 warnings (pre-existing). No test infrastructure.

## Shared-File Modification Reduction
| File | Before (commits) | After (expected) |
|---|---|---|
| `Services/Services.cs` (deleted) | 7 | 0 (split into 6 files) |
| `Forms/MainForm.cs` | 7 | ~2 (shell only; pages via catalog) |

## Independently Executable Tasks After Restructuring
Estimated ~14 independent tasks, each assignable to a single agent without file overlap:
1. `FileSystemService` changes
2. `GameDetectionService` changes
3. `SettingsService` persistence implementation
4. `HistoryService` persistence implementation
5. `SteamDbSearchService` API changes
6. `GeneratorService` process runner changes
7. `FileOperationService` changes
8. `ImageDownloadService` changes
9. `DashboardForm` UI
10. `GameConfigurationForm` UI
11. `GeneratorForm` UI
12. `ApplyChangesForm` UI
13. `HistoryForm` UI
14. `SettingsForm` UI

## Remaining Risks
- `AppState` global mutable state is a contention point; no interface yet.
- No automated tests; regression is build + manual.
- `Theme` is shared static; single owner (Orchestrator).
- Branches `fix-layout-and-capture` / `restore-and-improve` may conflict with these splits on merge.

## Recommendations
- Implement settings/history persistence behind the existing static APIs (no signature change).
- Add a smoke-test project (requires approval for new dependency).
- Introduce `IAppState`/service interfaces only when a second implementation is needed.
- Keep `PageCatalog` as the single page-registration point.
