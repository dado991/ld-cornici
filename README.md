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

- Windows 10 (1903 or later) or Windows 11. .NET Framework 4.8 is included in these versions, nothing to install.
- To build: Visual Studio 2019 or later, or MSBuild with the .NET Framework 4.8 targeting pack (Developer Pack, or the NuGet package `Microsoft.NETFramework.ReferenceAssemblies.net48`).

## Build

```powershell
msbuild "src\LD - Cornici.sln" /p:Configuration=Release
```

The executable is written to `src\LD - Cornici\bin\Release\`.

If only the .NET Framework runtime is installed (no targeting pack), extract the NuGet package `Microsoft.NETFramework.ReferenceAssemblies.net48` and point MSBuild at it:

```powershell
$fw  = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319"
$ref = "<extracted package>\build\.NETFramework\v4.8"
& "$fw\MSBuild.exe" "src\LD - Cornici.sln" /p:Configuration=Release /p:FrameworkPathOverride="$ref"
```

## Repository layout

```
assets/                     Source artwork (icon)
LICENSE                     All rights reserved
.kiro/specs/net48-dpi-fix/    Design notes for the .NET 4.8 retarget and DPI fix
src/
  LD - Cornici.sln          Visual Studio solution
  LD - Cornici/
    Program.cs              Entry point
    InserimentoCornice_Form.*   Main (and only) window: UI, drawing, export
    Properties/             Assembly info, resources, user settings
    Resources/              Toolbar button images
    app.config              Default values for the user settings
```

## Notes

- Code, comments and UI text are in Italian.
- The project targets .NET Framework 4.8 (retargeted from 4.0).
- ClickOnce publishing settings were removed from the project file.
- The export uses the window's DPI while drawing, so the exported image matches the preview at any Windows display scale. The app is still DPI-unaware in its manifest, so Windows scales the window as before.

## License

All rights reserved. The source is public for viewing only. You may not use, copy, modify or distribute it without written permission from the author. See [LICENSE](LICENSE).
