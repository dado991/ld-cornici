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

- Windows with .NET Framework 4.0 or later.
- To build: Visual Studio 2013 or later, or MSBuild with the .NET 4.0 targeting pack.

## Build

```powershell
msbuild "src\LD - Cornici.sln" /p:Configuration=Release
```

The executable is written to `src\LD - Cornici\bin\Release\`.

## Repository layout

```
assets/                     Source artwork (icon)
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
- The project targets .NET Framework 4.0 (the project file says v4.0).
- Click-once publishing settings remain in the project file. The temporary signing key was removed from the repository and manifest signing is disabled.
