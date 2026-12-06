# AGENTS.md

Global instructions for AI coding agents working on `GBE_Fork_Manager`.

## Project
Windows Forms desktop app (.NET 8, `net8.0-windows`), C#, single project `GBE_Fork_Manager.csproj`. No test infrastructure.

## Build
```
dotnet build GBE_Fork_Manager.csproj
```
Must succeed with 0 errors before any change is considered complete.

## Coding Standards
- Preserve existing behavior; no business-logic changes during refactoring.
- Maintain public static APIs of services unless an interface is introduced.
- Nullable reference types are enabled; avoid new warnings.
- One responsibility per file; do not re-add multiple classes to `Services/Services.cs` (deleted).
- Do not edit `AppState` global mutable state casually; coordinate with orchestrator.
- Keep `Theme` as the single source of colors/fonts.

## Agent Ownership
- Shared files (`MainForm.cs`, `AppState.cs`, `Theme.cs`, `PageCatalog.cs`, csproj) are owned by the Orchestrator. Other agents must not edit them; request changes via the orchestrator.
- Each service file under `Services/` has a single owner.
- Each form under `Forms/` has a single owner, except `MainForm`.

## Conventions
- Services are `public static class` with async methods where IO is involved.
- Forms are `public class ... : Form` with manual layout.
- Use `GBE_Fork_Manager.Services` namespace for services, `GBE_Fork_Manager.Forms` for forms, `GBE_Fork_Manager.Controls` for controls.

## Do Not
- Do not commit secrets or user-specific paths.
- Do not introduce new dependencies without approval.
- Do not delete uncommitted user changes.
