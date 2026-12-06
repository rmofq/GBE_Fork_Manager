# REFACTORING_ROADMAP.md

## Completed
- [x] P0-1: Split `Services/Services.cs` into individual service files.
- [x] P0-2: Extracted page registry into `PageCatalog`.
- [x] P1: Moved `ApplyChangesForm.CopyDirectory` into `FileOperationService`.
- [x] P1: Moved `SteamDbSearchDialog.LoadImageAsync` into `ImageDownloadService`.
- [x] P1: Split `GeneratorForm` orchestration into `GenerationOrchestrator`.
- [x] Removed dead files: `Forms/OtherForms.cs`, `diag3.txt`.
- [x] Added smoke-test project `Tests/` (xUnit) with 2 passing tests; excluded from main build via csproj.
- [x] Documentation: AGENTS, ARCHITECTURE, MODULE_OWNERSHIP, DEPENDENCIES, MULTI_AGENT_READINESS.

## Pending
- [ ] Implement settings/history persistence behind existing static APIs.
- [ ] Introduce interfaces when a second implementation is needed.
- [ ] Merge coordination with `fix-layout-and-capture` / `restore-and-improve` branches.

## Validation
- Build: `dotnet build GBE_Fork_Manager.csproj` → 0 errors.
