# Tasks

- [ ] 1. Build prerequisites
  - Install the .NET Framework 4.8 Developer Pack (reference assemblies), e.g. `winget install Microsoft.DotNet.Framework.DeveloperPack_4`. Ask the user before installing.
  - _Requirements: 1.3_

- [ ] 2. Retarget to .NET Framework 4.8
  - [ ] 2.1 Update `LD - Cornici.csproj` (target v4.8, remove ClickOnce and bootstrapper entries)
    - _Requirements: 1.1, 1.2, 1.4_
  - [ ] 2.2 Add `supportedRuntime` for v4.8 to `app.config`
    - _Requirements: 1.1_
  - [ ] 2.3 Build Release with `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe`, fix any errors
    - _Requirements: 1.3_

- [ ] 3. Fix the DPI export bug
  - [ ] 3.1 Change `EsportaFile` as in the design (use window DPI for drawing, restore 96 DPI before saving, dispose `Bitmap` and `Graphics`)
    - _Requirements: 2.1, 2.4, 2.5_
  - [ ] 3.2 Build Release and check there are no errors
    - _Requirements: 1.3_

- [ ] 4. Checkpoint: manual verification (user)
  - Run the new exe with "Override high DPI scaling: Application" at 150%. Export `docs/bug/bordo.png` + `docs/bug/giocatore.jpg` and confirm the frame fills the full width and the text and photo match the preview.
  - Repeat with the override off (DPI-unaware) and compare the two exports.
  - Check the saved file DPI is 96.
  - Quick regression: single mode, batch "save and next", zoom, rotate, background color, PNG/JPG/BMP export.
  - _Requirements: 2.2, 2.3, 2.4, 3.1, 3.2, 3.3, 3.4_

- [ ] 5. Update the README (requirements, build command, notes on the DPI behavior)
  - _Requirements: 1.5_
