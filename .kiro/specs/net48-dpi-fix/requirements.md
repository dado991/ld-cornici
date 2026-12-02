# Requirements: Retarget to .NET Framework 4.8 and fix high-DPI export misalignment

## Introduction

LD - Cornici is a WinForms app (C#, .NET Framework 4.0, written in 2014) that composes a player photo behind a frame and overlays name and statistics text. This spec covers two changes, done with the smallest possible code change, because the app must be usable within 2 days:

1. Retarget the project from .NET Framework 4.0 to 4.8, which ships with Windows 10 (1903+) and Windows 11.
2. Fix the bug where, on screens scaled above 100%, the exported image is misaligned compared with the preview.

Evidence of the bug is in `docs/bug/` (`bug01.png`, `bug02.png`, `bug03.png`, `bordo.png`, `giocatore.jpg`). At 150% scale (144 DPI) the export shows the frame, the photo and the text at 2/3 size (96/144), while the text positions stay where they are in the preview. The cause: images get the screen DPI (`SetResolution(g.DpiX, g.DpiY)`), but the export bitmap is 96 DPI. Both images and fonts are scaled by the DPI of the `Graphics` they are drawn on.

## Out of scope
- Refactoring the form, new features, automated tests, the installer, migration to modern .NET.
- Making the app DPI-aware in the manifest (risky for the fixed layout, `AutoScaleMode.None`).
- Changing how text positions are stored.

## Requirements

### Requirement 1: Target .NET Framework 4.8

**User story:** As the maintainer, I want the app to target .NET Framework 4.8 so it runs on current Windows without extra installs.

#### Acceptance criteria
1. The project SHALL target `v4.8` and `app.config` SHALL declare `supportedRuntime` for `.NETFramework,Version=v4.8`.
2. ClickOnce publish settings and the obsolete `BootstrapperPackage` entries SHALL be removed from the project file.
3. The Release configuration SHALL build with no errors on this machine.
4. The assembly name `LD - Cornici`, the namespace `LDCornici`, the icon, the resources and the settings structure SHALL stay unchanged.
5. The README SHALL state the new requirements and the working build command.

### Requirement 2: Export matches the preview at any screen scale

**User story:** As a photographer, I want the exported card to look exactly like the preview at any Windows display scale.

#### Acceptance criteria
1. WHEN a card is exported, THE frame, photo, name and statistics SHALL have the same relative sizes and positions as in the preview.
2. WHEN the reference files `docs/bug/bordo.png` and `docs/bug/giocatore.jpg` are exported with the "High DPI scaling override: Application" setting at 150%, THE frame SHALL fill the full export width and the `bug03.png` symptom SHALL NOT occur.
3. The export SHALL give the same result with the setting above on and off (DPI-unaware).
4. The exported image pixel size SHALL remain frame size x the chosen percentage, and the saved file SHALL keep 96 DPI metadata.
5. The change SHALL be limited to the export routine (`EsportaFile`) and, if needed, the image loading code.

### Requirement 3: No regression

**User story:** As the maintainer, I want everything else to keep working.

#### Acceptance criteria
1. Single and batch modes ("next", "save and next", wrap-around message) SHALL work as before.
2. Photo move, zoom, rotation, reset and background color SHALL work as before.
3. File-name parsing and the output file naming options SHALL be unchanged.
4. Export to PNG, JPEG and BMP SHALL work, and the "File Salvato" message SHALL still appear.
