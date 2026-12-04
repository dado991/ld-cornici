# Phase 3: fixes and small improvements

Date: 2026-12-03. Branch: `modernization/phase3-fixes` (from `modernization/phase1-net10`).

Goal: fix the bugs and print-quality problems found in the assessment, with small changes to the existing code. No new layout, no new feature.

## Changes

| # | Change | Where |
|---|---|---|
| 1 | **File-name parsing uses only the file name.** A `_` in a folder name no longer shifts team, birth date, weight and height. The parser is a small class with unit tests. A file name without extension now also works for the height | `LD - Cornici.Core/FileNameParser.cs`, 19 tests |
| 2 | **Hit-test of weight and height** used the width of the team text. It now uses their own widths, so dragging them works when the texts differ in length | `InserimentoCornice_Form.cs` |
| 3 | **`transformPoint(Matrix m, ...)`** now uses the matrix it receives (it always used `v2w`). The one call that passed the wrong matrix (`w2v`, in the centred zoom) now passes `v2w`, so the zoom behaves exactly as before | same |
| 4 | **Error dialogs** in the font handlers had message and title swapped. The load error of the player photo said `loadCornice` instead of `loadGiocatore` | same |
| 5 | **White background.** The default and "no background" colour is now opaque white instead of transparent. A transparent colour saved by an older version becomes white. The button "No Back" is now "Bianco". PNG, JPEG and BMP exports are all white where the photo does not cover the frame | same, `Designer.cs` |
| 6 | **Photos and frames no longer lock their files**, and the previous image is released when the next one is loaded. Images are read into memory and the file is closed at once | `ImageFiles.cs`, form |
| 7 | **EXIF orientation** is applied to player photos, so portrait shots from the camera are not rotated by 90 degrees | `ImageFiles.cs` |
| 8 | **Export quality for print.** JPEG quality 95 (the default of the library is lower). The photo is reduced with high-quality bicubic interpolation. Texts use grayscale smoothing instead of ClearType. The preview is drawn as before | `ImageFiles.cs`, `paint` |
| 9 | **Fewer leaked drawing objects**: brushes, fonts and matrices created while painting are now disposed, the graphics objects used to read the DPI are disposed, and only one repeat timer exists at a time | form |
| 10 | **Wait cursor during export** | form |

Not changed on purpose:
- The 96 dpi tag of exported files stays (printing scales to the paper).
- `SmoothingMode.AntiAlias` stays. It also smooths the edges of a rotated photo, so removing it could change the picture.
- The "File Salvato." message box stays. It is replaced by a status line in the new layout.
- File, colour and font dialogs are still not disposed. The five copies of the font handlers are replaced in the structure phase, so I left them alone.

## What I checked

In the sandbox (.NET 10.0.404, Linux):
- `dotnet build "src/LD - Cornici.sln" -c Release`: 0 errors, 0 warnings, clean rebuild.
- `dotnet test`: 19 of 19 tests pass.

## What I could not check (needs Windows)

The app was not started. Please check these on a Windows machine, comparing with 1.9.0:

1. **Background:** a new session shows a white preview. "Bianco" restores white. A custom colour still works. Export PNG, JPEG and BMP with a photo that does not cover the frame: the uncovered area is white in all three.
2. **Photo files:** open a photo, then rename or delete it in Explorer while the app is open. It must work (the file is not locked).
3. **Orientation:** open a portrait photo from the mirrorless camera. It must appear upright.
4. **File names:** a photo in a folder whose name contains `_` shows the correct team, birth date, weight and height.
5. **Dragging weight and height texts** works when they are shorter or longer than the team text.
6. **Zoom** with the buttons still zooms around the centre of the preview as before.
7. **Export quality:** compare a 1.9.0 export and a new export of the same card at 100%, enlarged. The photo should be at least as sharp, the text edges should have no coloured fringes, and the JPEG should show fewer artefacts. Check that the frame edges did not get a faint line or shift by a pixel (high-quality drawing mode).
8. **Batch of 20 to 30 photos:** memory in Task Manager stays flat instead of growing with each photo.
9. **Settings saved by 1.9.0** are not read, so the first start uses the defaults.

If item 7 shows a frame-edge problem, the fix is to draw the frame without the high-quality offset mode. It is a one-line change.

## Open points for later phases

- Preview-sized images and faster dragging (phase 4, needs the renderer).
- Keeping the photo position and zoom for the next photo, the lock, the split reset button, and the new layout.
- The remaining performance items of `performance-assessment.md`.
