# Changelog

## [Unreleased]

## [1.0.17] - 2026-12-07

- Audit: add reproducible Git contention analysis and document AppState, model, screenshot-capture, and multi-agent dependencies.
- Tests: expand xUnit coverage for file-system validation, game detection, and generation preflight.
- Fix: centralize generator input validation and remove unused/duplicate declarations.
- Docs: add the repository contribution workflow and correct ownership, architecture, and test guidance.
- Workflow: require changelog review for every PR and document automatic squash merging after local validation and review.
- Docs: reference the shared local workflow template from the project contributor guide.
- Docs: add README with setup, generator workflow, limitations, and release download/build guidance.
- Release: publish a self-contained Windows x64 executable.

## [1.0.16] - 2026-12-06

- Refactor: split `Services/Services.cs` into per-responsibility service files.
- Refactor: extract `PageCatalog` from `MainForm`.
- Refactor: move file-copy and image-download helpers into services.
- Refactor: extract `GenerationOrchestrator` from `GeneratorForm`.
- Add smoke-test project (xUnit) with 2 passing tests.
- Add architecture, ownership, dependencies, and multi-agent readiness docs.

## [1.0.15] - 2026-11-28

- Apply Changes tab refinements and image buttons.
- Generator error handling and navigation.
- SteamDB search grid and single-game confirmation.
- UI layout refinements.

## [1.0.14] - 2026-11-28

- Apply Changes tab with backup/undo and image buttons.
- UI: layout refinements.

## [1.0.12] - 2026-11-28

- Added Apply Changes tab with backup and undo.
- UI: SteamDB search grid with game images.
- UI: JetBrains Mono font embedded.
- Generator: Steam Guard input and real-time ConPTY output.

## [1.0.11] - 2026-11-28

- UI: hidden row headers in history grid.
- UI: SteamDB search grid with game images.
- UI: JetBrains Mono font embedded.
- Generator: Steam Guard input and real-time ConPTY output.

## [1.0.10] - 2026-11-28

- UI: hidden row headers in history grid.
- UI: SteamDB search grid with game images.
- UI: JetBrains Mono font embedded.
- Generator: Steam Guard input and real-time ConPTY output.

## [1.0.9] - 2026-11-28

- UI: double-click game result now confirms selection.
- Generator: restored console window for Steam Guard interaction.
- Icons: switched to hydra-achievement-trophy icon.

## [1.0.8] - 2026-11-28

- UI: About icon uses executable icon; fixed overlap with title/version.
- UI: console output border fits within scroll area.
- UI: sidebar uses executable icon.

## [1.0.7] - 2026-11-28

- UI: reverted to blue gear glyph icon in sidebar and About.
- Generator: simplified to Generate button and console output only.
- UI: console output field bordered.

## [1.0.6] - 2026-11-28

- UI: sidebar and About use the executable icon.
- About: version number opens changelog.
- Search dialog: Enter key triggers search; double-click selects a game.
- Generator: removed browse button; no terminal window.
- Dashboard: cards resize to window width.

## [1.0.5] - 2026-11-28

- Game config: removed extra popup; SteamDB dialog opens with empty search by default.

## [1.0.4] - 2026-11-28

- Game config: game name starts empty; prompt to enter name for SteamDB search.

## [1.0.3] - 2026-11-28

- Game config: reset game name per selected DLL to avoid stale search terms.
- Game config: SteamDB search defaults to first two words.

## [1.0.2] - 2026-11-28

- Game config: SteamDB search defaults to first two words of the folder name.
- UI: remembered last opened directories for DLL and generator.
- UI: added explanatory notes to each tab.
- UI: responsive layouts to avoid cutoff fields.
- UI: sidebar spacing adjustments.

## [1.0.1] - 2026-11-28

- UI: modern dark shell, sidebar navigation, dashboard quick actions, rounded cards.
- Icons: generated application and taskbar icon.
- Layout: fixed sidebar spacing and text clipping.
- Versioning: added changelog and assembly version display.
- Build: standalone Windows x64 publish output.

## [1.0.0] - 2026-11-28

- Initial release of GBE_Fork Manager.
- Modern dark WinForms shell with sidebar navigation.
- Game DLL selection with drag-and-drop and detection.
- SteamDB search and manual App ID entry.
- Generator integration with live console output.
- Operation history and persistent settings.
