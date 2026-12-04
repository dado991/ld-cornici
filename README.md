# LD - Cornici

<img src="assets/icona.png" alt="LD - Cornici icon" width="96" align="right">

Windows desktop tool (WinForms, C#) that places a player's photo inside a transparent frame ("cornice") and prints the player's details on top. It was written in 2014-2015 for producing player cards, and the UI is in Italian.

## Features

- Load a frame image (PNG or GIF) and a player photo (JPG, PNG, GIF, TIFF).
- Move, zoom and rotate the photo behind the frame. Reset restores the default placement.
- Overlay text fields: name, team, date of birth, weight and height. Each field has its own position, font and colour, set by dragging it on the preview.
- Optional background colour behind the photo.
- Single mode for one photo, or batch mode for a folder of photos. In batch mode you step through the photos with "next" or "save and next".
- The name can be typed or taken from the photo file name.
- Export to PNG, JPEG or BMP, scaled as a percentage of the frame size.
- Text positions, fonts and colours are saved as user settings and restored at the next start.

## Requirements

- Windows 10 or Windows 11, 64-bit. The release is self-contained, so nothing needs to be installed.
- Older Windows (Windows 7 SP1, 8, 8.1) is not supported by version 2.x. On those systems use [version 1.9.0](https://github.com/dado991/ld-cornici/releases/tag/v1.9.0), which is built on .NET Framework 4.8 (needs .NET Framework 4.8 installed).
- To build: the .NET 10 SDK (see `global.json`). Visual Studio is optional; use a version that supports .NET 10.

## Build

```powershell
dotnet build "src\LD - Cornici.sln" -c Release
```

The executable is written to `src\LD - Cornici\bin\Release\net10.0-windows\`. This build needs the .NET 10 runtime to run. The self-contained release package is a later step (see `docs/modernization-assessment.md`).

## Release package

```powershell
.\scripts\publish.ps1               # folder package (recommended)
.\scripts\publish.ps1 -SingleFile   # one single .exe
.\scripts\publish.ps1 -Installer    # also builds the Setup.exe installer (needs Inno Setup 6)
```

The script runs the tests, publishes a self-contained build for 64-bit Windows 10 and 11 with ReadyToRun (nothing to install on the target PC), and writes a zip to `artifacts\`. With `-Installer` it also builds `LD-Cornici-<version>-Setup.exe` from `installer\LD-Cornici.iss` (per-user install, no administrator rights; needs Inno Setup 6, `winget install JRSoftware.InnoSetup`). A SHA-256 file is written next to the zip and the installer. The default version is `2.0.0`; change it with `-Version`.

## Tests

```powershell
dotnet test "src\LD - Cornici.sln" -c Release
```

The tests cover the logic that does not need a window, such as reading the player data from the photo file name.

## Repository layout

```
assets/                     Source artwork (icon)
LICENSE                     All rights reserved
docs/                       Modernization assessment, performance assessment, UI mock-up
global.json                 .NET SDK version used to build
.kiro/specs/net48-dpi-fix/    Design notes for the earlier .NET 4.8 retarget and DPI fix
src/
  LD - Cornici.sln          Visual Studio solution
  LD - Cornici.Core/        Logic without any window (file name parser, preview size rules)
  LD - Cornici.Tests/       xUnit tests for LD - Cornici.Core
  LD - Cornici/
    LD - Cornici.csproj     SDK-style project (net10.0-windows), assembly information
    CardRenderer.cs         Draws the card (preview and export)
    ImageFiles.cs           Reads and writes image files (EXIF orientation, JPEG quality, reduced preview copy)
    PhotoPrefetcher.cs      Prepares the next photo in the background
    Program.cs              Entry point
    InserimentoCornice_Form.*   Main (and only) window: UI, drawing, export
    Properties/             Resources, user settings, application manifest
    Resources/              Toolbar button images
```

## Notes

- Code, comments and UI text are in Italian.
- The project targets .NET 10 (`net10.0-windows`), Windows Forms.
- The export uses the window's DPI while drawing, so the exported image matches the preview at any Windows display scale. The app is DPI-unaware, so Windows scales the window as before.
- The default font is set to Microsoft Sans Serif 8.25 pt in the project file, to keep the layout of the .NET Framework version.
- User settings are stored in a new location by modern .NET. The settings saved by version 1.9.0 are not imported, so the first start uses the default values.

## License

All rights reserved. The source is public for viewing only. You may not use, copy, modify or distribute it without written permission from the author. See [LICENSE](LICENSE).
