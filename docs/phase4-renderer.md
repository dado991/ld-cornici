# Phase 4 (first part): renderer, reduced preview, next photo in the background

Date: 2026-12-03. Branch: `modernization/phase4-renderer` (from `modernization/phase3-fixes`).

Goal: make editing feel fast on a weak laptop with 6000 x 4000 photos, without changing what the card looks like. These changes are based on reading the code and on how GDI+ works. **None of them has been run or measured**, because there is no Windows machine yet.

## Changes (one commit each)

### 1. `CardRenderer`: the drawing code is separate from the window

- The drawing code moved from the form into `CardRenderer.Paint`. It no longer reads any control. The form collects the values (images, texts, fonts, colours, positions) into a `CardRenderState` and passes it in.
- The preview and the export use the same method as before.
- The change is mechanical, and the drawing steps are the same in the same order. The five copies of the text drawing code are now one small method.
- Why it matters: the renderer can later run on its own (for tests on Windows, for a background export), and the form shrinks.

### 2. Reduced copy of the photo for the preview

- A photo larger than 3000 px on its long edge gets a reduced copy when it is loaded: 6000 x 4000 becomes 3000 x 2000, in the 32-bit premultiplied format that GDI+ draws fastest. It takes about 24 MB next to the 96 MB original.
- The preview draws the reduced copy as long as the photo is shown at or below the size of that copy. At the starting size (the photo fitted to the frame) the photo is shown at about 17% of its original size, so the copy is used. If you zoom in beyond about 3 times the starting size, the preview switches to the original so it stays sharp.
- The export always uses the original photo.
- Why it should help: each repaint during dragging, zooming and rotating no longer samples a 24 MP image. This was the main cost in the assessment.
- The rule that decides which image to use is in `LD - Cornici.Core/PreviewSizing.cs` and has 14 unit tests.

### 3. The next photo is prepared in the background (folder mode)

- While you work on a photo, a low-priority thread reads the next photo (with EXIF rotation) and makes its reduced copy. "Salva e avanti" and "next" then show it at once. If it is not ready yet, the app waits for it. If the preparation fails, the app loads the photo normally and shows the usual error.
- Only the next photo is prepared, so at most two photos are in memory: about 250 MB, plus a short peak while one is being read.
- Closing the window stops and frees the preparation.
- `PrecaricamentoAttivo = false` in the form turns the feature off.

### 4. Zoom and rotation speed no longer depends on the PC

- The buttons applied a fixed step per timer tick, so a slow PC that redraws slowly zoomed and rotated slowly. The step now follows the time that passed, up to 4 normal steps per tick.
- On a fast PC the speed is the nominal one (zoom 1.1 and 1 degree per 50 ms). The timer in Windows usually ticks a little slower than 50 ms, so the old speed on a fast PC was slightly lower. If it feels too fast, I change one constant.

## What I checked

- `dotnet build` of the whole solution: 0 errors, 0 warnings.
- `dotnet test`: 33 tests pass (19 for the file name parser, 14 for the preview rules).
- I could not check any drawing or timing, because `System.Drawing` does not run on Linux.

## What needs a Windows check

1. **Look:** the preview looks the same as 1.9.0 (photo, frame, texts in the same places), with a 6000 x 4000 photo and with a small photo (no reduced copy). Export a card and compare it with the export of the previous branch. It should be identical, because the export does not use the reduced copy.
2. **Sharpness:** with the photo at the starting size, then zoomed in to about 3 times and beyond, the preview stays sharp and does not jump when it switches to the original.
3. **Speed:** dragging, zooming and rotating a 24 MP photo is smooth. Compare with the previous branch on the weakest laptop.
4. **Folder mode:** with 20 to 30 photos, "Salva e avanti" shows the next photo almost at once, and memory in Task Manager stays flat (about 2 photos).
5. **Possible stutter:** GDI+ may block the window for a moment while the background thread reads a photo, if GDI+ serialises its calls. If dragging stutters right after a photo is shown, set `PrecaricamentoAttivo = false` and tell me. The reduced copy is still used.
6. **Zoom and rotate speed** feel right on the weakest laptop and on a fast one.

## Next

- Measurements on the weakest laptop (a timing log is simple to add when Windows is available).
- Remaining performance items: time spent in `MeasureString` and `Settings.Save` is small and was left alone.
- The new layout, the photo lock, the split reset button and keeping position and zoom for the next photo.
