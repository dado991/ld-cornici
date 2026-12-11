# LD - Cornici

<img src="assets/icona.png" alt="LD - Cornici icon" width="96" align="right">

Windows desktop tool (WinForms, C#) that places a player's photo inside a transparent frame ("cornice") and prints the player's details on top. It was written in 2014-2015 for producing player cards, and the UI is in Italian.

## Features

- Load a frame image (PNG or GIF) and a player photo (JPG, PNG, GIF, TIFF).
- Move, zoom and rotate the photo behind the frame. Reset restores the default placement.
- Overlay text fields: name, team, date of birth, weight and height. Each field has its own position, font and colour, set by dragging it on the preview. The name and the statistics can have a coloured border (0-30 px). The name and the statistics can have a coloured border (0-30 px).
- Optional background colour behind the photo.
- Single mode for one photo, or batch mode for a folder of photos. In batch mode you step through the photos with "next" or "save and next".
- The name can be typed or taken from the photo file name.
- Export to PNG, JPEG or BMP, scaled as a percentage of the frame size.
- Text positions, fonts and colours are saved as user settings and restored at the next start.

## User guide

[Quick start guide (PDF, Italian, 2 pages)](docs/guida-rapida.pdf): what each button does, and the single-photo and batch workflows. It is also attached to each GitHub release. The source is [docs/guida-rapida.html](docs/guida-rapida.html); export it to PDF with Edge (print to PDF, A4, no margins).

## Requirements
- Windows 10 (1903 or later) or Windows 11, 64-bit or 32-bit. .NET Framework 4.8 is included in these versions, nothing to install.
- Older Windows 10 builds (before 1903), Windows 8.1 and Windows 7 SP1 work only after installing [.NET Framework 4.8](https://dotnet.microsoft.com/download/dotnet-framework/net48).
- To build: the .NET SDK (see `global.json`; the SDK brings the .NET Framework 4.8 reference assemblies through NuGet) or Visual Studio 2022. No targeting pack needs to be installed.

## Build
```powershell
dotnet build "src\LD - Cornici.sln" -c Release
```
The executable is written to `src\LD - Cornici\bin\Release\net48\`. Keep the DLLs and `LD - Cornici.exe.config` next to the exe.

## Tests
```powershell
dotnet test "src\LD - Cornici.sln" -c Release
```
The tests run on .NET Framework 4.8 and cover the logic that does not need a window, such as reading the player data from the photo file name.

## Release package
```powershell
.\scripts\publish.ps1               # zip package
.\scripts\publish.ps1 -Installer    # also builds the Setup.exe installer (needs Inno Setup 6)
```
The script builds, runs the tests and writes a zip to `artifacts\`, with a SHA-256 file. With `-Installer` it also builds `LD-Cornici-<version>-Setup.exe` from `installer\LD-Cornici.iss` (per-user install, no administrator rights; `winget install JRSoftware.InnoSetup`). The installer stops with a message if .NET Framework 4.8 is missing. The version is read from `AssemblyInfo.cs`.

## Repository layout
```
assets/                     Source artwork (icon)
LICENSE                     All rights reserved
global.json                 .NET SDK version used to build
src/
  LD - Cornici.sln          Visual Studio solution
  LD - Cornici.Core/        Logic without any window (file name parser, photo placement, preview size rules)
  LD - Cornici.Tests/       xUnit tests for LD - Cornici.Core
  LD - Cornici/
    LD - Cornici.csproj     SDK-style project (net48)
    CardRenderer.cs         Draws the card (preview and export)
    ImageFiles.cs           Reads and writes image files (EXIF orientation, JPEG quality, reduced preview copy)
    PhotoPrefetcher.cs      Prepares the next photo in the background
    Program.cs              Entry point, copies the settings of the previous version at first start, copies the settings of the previous version at first start
    InserimentoCornice_Form.*   Main (and only) window: UI, drawing, export
    Properties/             Assembly info, resources, user settings, application manifest
    Resources/              Toolbar button images
    app.config              Default values for the user settings
```

## Notes
- Code, comments and UI text are in Italian.
- Version 3.0.0 has the interface and features of the 2.0.0 rewrite, built on .NET Framework 4.8. Version 2.0.0 (.NET 10) was withdrawn because it did not run on many PCs with older Windows 10.
- User settings are stored per user in `%LOCALAPPDATA%\LD`, in a folder named after the program version. At the first start of a new version, `Program.Main` copies the settings of the previous version (`Settings.Upgrade()`, flagged by the `AggiornamentoRichiesto` setting), so an update keeps text positions, fonts and colours. Settings saved by 1.9.0 and 2.0.x are not imported, so a PC without a 3.x version starts with the default values.
- The export uses the window's DPI while drawing, so the exported image matches the preview at any Windows display scale. The app is DPI-unaware in its manifest, so Windows scales the window as before.
- The batch folder picker is the classic Windows folder tree, because the newer dialog options are not available in .NET Framework.

## License

All rights reserved. The source is public for viewing only. You may not use, copy, modify or distribute it without written permission from the author. See [LICENSE](LICENSE).
