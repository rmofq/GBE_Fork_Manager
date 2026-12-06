# MULTI_AGENT_READINESS.md

## Assessment Date
2026-12-06

## Repository Snapshot
- Application: .NET 8 Windows Forms (`GBE_Fork_Manager.csproj`).
- Test infrastructure: xUnit project at `Tests/GBE_Fork_Manager.Tests.csproj`.
- C# source files, excluding `bin/` and `obj/`: 35 total (31 application files, 4 test files).
- Current module counts: root 5, Controls 3, Forms 13, Services 9, Models 1, Tests 4.
- Main and test builds must both pass: `dotnet build GBE_Fork_Manager.csproj` and `dotnet test Tests/GBE_Fork_Manager.Tests.csproj`.

## Verified Baseline
- Build: 0 errors, 0 warnings after clean compilation.
- Tests: 9 passing xUnit tests across four test files; the project is real test infrastructure, not merely a future recommendation.
- Git history: 11 reachable commits across local and remote-tracking branches; author emails normalize to one identity using available metadata. See `docs/GIT_CONTENTION_REPORT.md` for the reproducible analysis and limitations.
- The historically high-activity aggregate files `Services/Services.cs` and `Forms/OtherForms.cs` are deleted in the current tree. Their historical counts explain past coupling, not active shared-file ownership.

## Current Ownership Boundaries
- Each service has its own source file. `Services/GenerationOrchestrator.cs` is explicitly owned as a generation workflow service.
- Each form has its own file except the central `Forms/MainForm.cs` shell, which remains orchestrator-owned.
- `AppState.cs`, `Models/Models.cs`, `Theme.cs`, `PageCatalog.cs`, and the application project file remain coordinated shared files.
- Test cases are split into subsystem-specific files so parallel service work does not converge on one shared `SmokeTests.cs`.
- Full path ownership is maintained in `MODULE_OWNERSHIP.md`.

## Parallel Task Simulation
These are simulated assignments against the current ownership map, not evidence that independent agents actually edited concurrently.

| Task | Owns / may edit | Read-only shared dependencies | Expected conflicts | Required coordination |
|---|---|---|---|---|
| File-system validation and tests | `Services/FileSystemService.cs`, `Tests/FileSystemServiceTests.cs` | Test project configuration | Low; isolated service and dedicated test file | Coordinate only if public service signatures or project configuration must change. |
| Game detection behavior and tests | `Services/GameDetectionService.cs`, `Tests/GameDetectionServiceTests.cs` | Test project configuration | Low; distinct service/test files | Coordinate any change that alters the public `Detect` tuple or shared model schema. |
| Dashboard navigation/UI | `Forms/DashboardForm.cs` | `AppState.cs` navigation API, `Theme.cs`, `Controls/*`, `PageCatalog.cs` | Low for isolated layout; high if wiring navigation or changing shared navigation contracts | Keep shared files read-only; route navigation-contract changes to the orchestrator. |

The first two assignments use separate test files; they can run in parallel without editing the same source or test file. The dashboard task can also run independently while the existing navigation API is preserved. A deliberate change to `AppState.NavigateRequested` or `PageCatalog` requires coordination because it crosses the shell/forms boundary.

## AppState and Models Assessment
- `AppState` does not prevent independent work on services or isolated forms as long as their public contract remains stable.
- `AppState` does prevent uncoordinated work that changes global mutable state, generator-path ownership, or navigation. Current source has no subscriber to `NavigateRequested`; document and approve a targeted navigation correction separately rather than treating it as a routine refactor.
- `Models/Models.cs` is shared by forms and services, but its DTO types have relatively few direct consumers and no current serializer/persistence implementation. Stable schemas permit independent module work; model-field or property changes remain coordinated.
- Detailed inventories and staged recommendations are in `docs/APPSTATE_DEPENDENCY_ANALYSIS.md` and `docs/MODELS_DEPENDENCY_ANALYSIS.md`.

## Remaining Risks and Recommendations
- `AppState` and `Models/Models.cs` remain high-dependency shared files despite low historical commit counts; avoid parallel schema/state changes.
- `Forms/MainForm.cs` is a shell and UI lifecycle boundary. `CaptureAll` remains coupled to live WinForms state; its extraction assessment is in `docs/CAPTUREALL_EXTRACTION_RECOMMENDATION.md`.
- The repository history cannot show actual concurrent editing or merge-conflict rates. Use the Git report as a task-allocation signal, not a conflict probability.
- Persistence services are still stubs; tests can characterize current behavior, but storage semantics require a separate approved implementation task.
- Continue assigning one owner per service/form and one test file per subsystem; shared contract changes remain orchestrator-mediated.
