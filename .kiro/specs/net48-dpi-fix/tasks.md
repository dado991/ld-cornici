# Tasks

- [x] 1. Build prerequisites
  - Reference assemblies for 4.8 obtained from the NuGet package `Microsoft.NETFramework.ReferenceAssemblies.net48` (extracted to `build/refasm48`, no install or admin rights needed).
  - _Requirements: 1.3_

- [x] 2. Retarget to .NET Framework 4.8
  - [x] 2.1 Update `LD - Cornici.csproj` (target v4.8, remove ClickOnce and bootstrapper entries)
    - _Requirements: 1.1, 1.2, 1.4_
  - [x] 2.2 Add `supportedRuntime` for v4.8 to `app.config`
    - _Requirements: 1.1_
  - [x] 2.3 Build Release with `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe`, fix any errors
    - _Requirements: 1.3_

- [x] 3. Fix the DPI export bug
  - [x] 3.1 Change `EsportaFile` as in the design (use window DPI for drawing, restore 96 DPI before saving, dispose `Bitmap` and `Graphics`)
    - _Requirements: 2.1, 2.4, 2.5_
  - [x] 3.2 Build Release and check there are no errors
    - _Requirements: 1.3_

- [x] 4. Checkpoint: manual verification (user)
  - Verified with exports in `docs/fix/`: 125% and 150% with override "Application", and with the override off. Frame and photo are identical in all runs and the export matches the preview. Text size follows the screen scale when the override is on (1.25x at 125%, 1.5x at 150%), as described in the design trade-off, so requirement 2.3 holds for frame and photo but not for text size.
  - Run the new exe with "Override high DPI scaling: Application" at 150%. Export `docs/bug/bordo.png` + `docs/bug/giocatore.jpg` and confirm the frame fills the full width and the text and photo match the preview.
  - Repeat with the override off (DPI-unaware) and compare the two exports.
  - Check the saved file DPI is 96.
  - Quick regression: single mode, batch "save and next", zoom, rotate, background color, PNG/JPG/BMP export.
  - _Requirements: 2.2, 2.3, 2.4, 3.1, 3.2, 3.3, 3.4_

- [x] 5. Update the README (requirements, build command, notes on the DPI behavior)
  - _Requirements: 1.5_
