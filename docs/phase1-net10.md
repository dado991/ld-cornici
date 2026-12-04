# Phase 1: move to .NET 10

Date: 2026-12-03. Branch: `modernization/phase1-net10` (from `modernization/assessment`).

Goal: build the same app on .NET 10 with a modern project file, with the least possible change to the C# code. No new feature, no layout change.

## What changed

| Item | Before | After |
|---|---|---|
| Project file | Old format, ToolsVersion 12, manual file list, `System.Deployment` and other legacy references | SDK-style, `net10.0-windows`, Windows Forms, files found automatically |
| Assembly information | `Properties/AssemblyInfo.cs` | In the project file (title, company, product, copyright, version 1.9.0, neutral language `it`). `AssemblyInfo.cs` deleted. The source revision hash is not appended to the version, so the title bar still shows `v.1.9.0` |
| `app.config` | Setting defaults and .NET Framework start-up entry | Deleted. The setting defaults are also in `Settings.Designer.cs`, and modern .NET does not use the start-up entry |
| Manifest | Code Access Security block, long Italian comments, commented-out entries | Clean: runs as the invoking user, declares Windows 10/11 |
| Start-up | `EnableVisualStyles` and `SetCompatibleTextRenderingDefault` in `Program.cs` | `ApplicationConfiguration.Initialize()`, generated from project properties: visual styles on, DPI-unaware, default font Microsoft Sans Serif 8.25 pt |
| SDK | None pinned | `global.json`: .NET SDK 10.0.100 or a later 10.0 feature band |
| Editor settings | None | `.editorconfig` (encoding, indentation) |
| README | .NET Framework build steps | `dotnet build` steps |

The only C# file touched is `Program.cs` (one line replaced). The other 2,400 lines are unchanged.

### Why the default font is set

Windows Forms on .NET Framework used Microsoft Sans Serif 8.25 pt as the default font. Modern .NET changed the default to Segoe UI 9 pt. This window uses fixed pixel positions and sizes (`AutoScaleMode.None`), so a different font could clip texts or shift controls. Setting the old font keeps the layout as it was. This is a project property, so it is one line to remove later when the new layout replaces it.

This `Program.cs` change was planned for phase 2. I moved it into phase 1 because it protects the current layout. It is in a separate commit and easy to drop.

## What I checked

Built in the sandbox with the .NET 10.0.404 SDK (Linux, `EnableWindowsTargeting`):

- `dotnet build "src/LD - Cornici.sln" -c Release`: **0 errors, 0 warnings**, clean rebuild.
- The output assembly has version 1.9.0 (file and informational), the copyright text, and the embedded resources `LDCornici.InserimentoCornice_Form.resources` and `LDCornici.Properties.Resources.resources`.
- `LD - Cornici.runtimeconfig.json` targets `Microsoft.NETCore.App` and `Microsoft.WindowsDesktop.App` 10.0.0.
- The generated start-up code applies visual styles, DPI-unaware mode and the default font as intended.
- The resource files contain no BinaryFormatter data (modern .NET no longer supports it). The matches in the file are only the explanatory comment in the standard resx header.

## What I could not check

The sandbox is Linux, so the app was **never started**. Everything about run-time behaviour is still unverified. When a Windows machine is available, run this list on the build from this branch and on version 1.9.0, and compare:

1. The app starts, the title bar shows `LD - Cornici - v.1.9.0`, and the window looks the same as in 1.9.0 (control positions, text not clipped, toolbar images, icon).
2. Open a frame (PNG) and a photo (JPEG). The preview matches 1.9.0.
3. Drag the photo, zoom and rotate with the buttons (hold to repeat), "Reset".
4. Name and statistics: from file name and custom, drag each text, change font and colour.
5. Background colour and "No Back".
6. Export PNG, JPEG and BMP at 100% and at another percentage. Compare the files with the 1.9.0 exports pixel by pixel (use the reference images of phase 0).
7. Folder mode with several photos: "Salva e avanti", next, previous.
8. Close and start again: the text positions, fonts and colours are restored. On first start the values are the defaults. (They are not imported from 1.9.0, by decision.)
9. At 100% and at 150% Windows scaling the window is scaled as in 1.9.0 (blurred but the same size).

The most likely differences, if any: text drawing and measurement in the preview and export, the `Font` and `Color` user settings round trip, and control sizes.

## Not in this phase

- Self-contained publishing and start-up tuning (phase 6).
- Fixes and refactoring (phases 3 and 4), performance work, the new layout, PerMonitorV2.
- The `.sln` file keeps the old Visual Studio 2013 header. It works, and can be refreshed when the project is opened in a current Visual Studio.
