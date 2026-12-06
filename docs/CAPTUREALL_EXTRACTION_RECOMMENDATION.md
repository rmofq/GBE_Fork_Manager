# MainForm.CaptureAll Extraction Recommendation

## Current Responsibilities

`Forms/MainForm.cs::CaptureAll(string outDir)` currently performs one debug/screenshot workflow:

1. Creates the destination directory and changes the main window's visibility, window state, position, `TopMost`, activation, and focus.
2. Iterates cached pages, calls the private page-switch method, waits for rendering, copies the desktop screen into bitmaps, and saves one image per page.
3. Opens specific Steam DB search and debug windows, activates and screenshots them, then closes them.

`MainForm.RegisterPages()` owns page creation and configures each page as an embedded form. `ShowPage()` owns form attachment, visibility, and navigation. `CaptureAll` therefore depends on the live form's page dictionary, page-switch method, form geometry, and the concrete `SteamDbSearchDialog` and `DebugWindow` types. It has no direct `AppState` reference.

## UI-Thread and Lifecycle Requirements

- The routine mutates WinForms state and invokes `Application.DoEvents`; it must run on the UI thread. Current known call sites are the screenshot command path in `Program.Main` (STA thread) and the Debug Tools button click handler in `Forms/DebugWindow.cs`.
- It uses `Thread.Sleep` to wait for rendering, including five-second waits for search dialogs. This blocks the calling UI thread while `DoEvents` permits reentrant message handling.
- The main form's previous page, position, window state, visibility, and `TopMost` value are not restored.
- Search/debug captures use broad empty `catch` blocks. Those blocks can hide a partial capture failure and do not guarantee cleanup if failure occurs before `Close()`.
- Directory creation and the main page-capture loop are not caught; failure aborts the workflow and there is no partial-result contract.
- The command-line screenshot path passes relative `screenshots`; the Debug Tools path uses `AppContext.BaseDirectory\screenshots`. They match only when the process working directory is the application base directory.

## Dependency and History Evidence

- `MainForm` has no direct `AppState` dependency. Other forms make `AppState.Navigate()` calls, but `MainForm` routes sidebar events directly to `ShowPage`; no source file subscribes to `AppState.NavigateRequested` (see `docs/APPSTATE_DEPENDENCY_ANALYSIS.md`).
- Git history shows `MainForm` was introduced in the initial commit, later received a larger layout/source change, and most recently had page registration moved to root-level `PageCatalog.cs`. `CaptureAll` remained in `MainForm`; the history supports extraction of the page registry but does not establish an independent capture boundary.

## Recommendation

Do **not** extract `CaptureAll` into a generic service at this time. The workflow is inherently UI-bound and remains coupled to live page switching, window activation, concrete form types, screen geometry, and timing. Moving the method wholesale would relocate rather than remove those dependencies and would complicate ownership and testing.

A narrow helper for the bitmap-copy/save primitive could be extracted only if another independently owned feature needs the same primitive. It would not own page traversal, form lifecycle, waiting, or dialog orchestration, and therefore offers little standalone value today. Keep the workflow in the orchestrator-owned `MainForm.cs` until a concrete second consumer or testable non-UI capture contract exists.

Potential future improvements to error reporting, cleanup/restoration, and asynchronous rendering waits are separate behavior changes; they are not required for extraction and are not implemented here.
