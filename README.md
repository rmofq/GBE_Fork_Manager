# GBE_Fork Manager

GBE_Fork Manager is a Windows desktop utility for generating and applying game configuration files with an external `generate_emu_config.exe` tool.

**Download:** [Latest Windows x64 release](https://github.com/rmofq/GBE_Fork_Manager/releases/latest)

## Requirements

- Windows 10 or 11, 64-bit.
- The GitHub release is a self-contained executable; a separate .NET runtime installation is not required.
- `generate_emu_config.exe` is not bundled. Select its path in **Settings** before generating a configuration.
- Internet access is needed for SteamDB searches; manual Steam App ID entry is also available.

## Quick Start

1. Download `GBE_Fork_Manager-<version>-win-x64.exe` from the latest GitHub release and run it.
2. Open **Game Configuration** and browse to the game's `steam_api.dll` or `steam_api64.dll`. The application validates the DLL and detects an App ID from `steam_appid.txt` or `steam_emu.ini` when available.
3. Confirm the detected game with SteamDB, search SteamDB, or enter the Steam App ID manually.
4. In **Settings**, select the external `generate_emu_config.exe`.
5. Open **Generator** and select **Generate Configuration**. If the generator requests a Steam Guard code, enter it in the prompt field and press **Enter**.
6. To install the generated files, open **Apply Changes**. Select the generated `steam_settings` folder, an emulator DLL, and the original game DLL. The emulator DLL filename must match the original DLL filename. Select **Copy** to apply, or **Undo** to restore the DLL backup and remove the copied settings folder.

The generator output is expected at `<generator directory>/output/<Steam App ID>/`. The original game DLL is backed up as a `.bak` file before replacement.

## Features

- Validates `steam_api.dll` and `steam_api64.dll`, and displays the detected architecture.
- Detects Steam App IDs from common local metadata files, with manual entry and SteamDB lookup as fallbacks.
- Runs the configured generator with an interactive console for progress and Steam Guard input.
- Copies generated settings and an emulator DLL into the selected game directory, with backup and undo support.
- Includes Dashboard, Game Configuration, Generator, Apply Changes, History, Settings, and About pages.

## Build and Test

Install the .NET 8 SDK on Windows, then run these commands from the repository root:

```powershell
dotnet build GBE_Fork_Manager.csproj
dotnet test Tests/GBE_Fork_Manager.Tests.csproj
```

To publish a self-contained Windows x64 single-file executable, set the release version and publish:

```powershell
$version = "1.0.17"
$assemblyVersion = "1.0.17.0"
dotnet publish GBE_Fork_Manager.csproj -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:EnableCompressionInSingleFile=true -p:DebugType=None -p:DebugSymbols=false `
  "-p:Version=$version" "-p:AssemblyVersion=$assemblyVersion" "-p:FileVersion=$assemblyVersion" `
  "-p:InformationalVersion=$version" -o "Release/v$version"
```

The release process uploads the resulting executable to GitHub Releases. `Release/` is ignored by Git; do not commit build output. The version-specific output folder avoids mixing this build with older local artifacts.

## Known Limitations

- Settings and operation history are not currently persisted across application restarts.
- The generator is a separate dependency and must be obtained and configured independently.
- Use the tool only with software and game files you are authorized to modify; follow applicable platform and game rules.
