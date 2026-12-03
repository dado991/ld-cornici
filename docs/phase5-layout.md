# Phase 5: new window and interaction (version 2.0)

Date: 2026-12-03. Branch: `modernization/phase5-layout` (from `modernization/phase4-renderer`).

This phase builds the window approved in `docs/ui-mockup.md`. **Nothing here has been seen or run.** The window layout was written from numbers, without the Visual Studio designer and without a Windows machine, so small layout errors are likely. The first Windows session should start with this list.

## What was built

| Item | Done |
|---|---|
| Window shape | Tool strip on the left (60 px), preview in the middle, side panel on the right (380 px), status bar at the bottom. The window is 640 px tall (about 671 with the title bar) |
| Preview = frame size | The preview has the same proportion as the frame, and the window width follows it. If a very wide frame would not fit on the screen, the preview is made smaller instead |
| Side panel | Frame, photo and background at the top. Tabs "Testo" and "Esporta" in the middle. At the bottom: previous, next, photo number, file name, the name of the file that will be saved, and one large "Salva e avanti" (or "Esporta..." in single mode) |
| Drag texts directly | Dragging a text moves it. Dragging anywhere else moves the photo. Over a text the cursor is a hand. The two "move" toggle buttons are gone |
| "Blocca foto" | Toggle button in the tool strip. Locked: no drag, no wheel zoom, and the zoom, rotate and "Adatta" buttons are disabled. Texts stay draggable. The lock stays on when moving to the next photo |
| Mouse wheel | Zooms the photo around the pointer (15% per notch), only when the pointer is on the preview. The wheel does not take the focus from text boxes |
| Reset split | "Adatta" (tool strip) fits only the photo. "Posizioni testi predefinite" (Testo tab) resets the texts after a confirmation |
| Position and zoom kept | Going to another photo keeps the position and zoom of the previous one. Rotation goes back to zero. If the frame changes, the photo keeps its place relative to the new preview |
| Status bar | "Salvato: file" replaces the "File Salvato." dialog. The sizes of frame and photo are shown on the right. The text in the status bar says when the photo is locked |
| First start | The texts are placed in their default positions when the first photo is loaded (before, the "Reset" button had to be pressed) |
| Tests | 6 new tests for the position and zoom rule (`PhotoPlacement`), 39 in total |

## Differences from the mock-up

- The tool buttons show the old icons, without the small captions under them. The tool tips explain them.
- The buttons for font are text buttons "Font..." (also for the statistics). The colour buttons are small colour swatches.
- The lock is a toggle button with the word "Blocca".
- The "Cartella [Batch]" radio button keeps its old name.
- The window does not show the fixed text "Foto 3 di 25" in single mode: it shows "Foto singola".

## What I checked

- `dotnet build`: 0 errors, 0 warnings. `dotnet test`: 39 of 39 pass.
- The geometry by arithmetic: the side panel needs about 150 + 120 + a tab of about 330 px of the 618 px available, and the contents of each tab fit inside it with a few pixels to spare. The label with the file name format at the bottom of the Testo tab is the tightest element.

## What needs a Windows check

1. **Layout at 100% and 150% scaling** on a 1080p screen. Nothing is cut off, the window fits above the taskbar, and no control overlaps another. Compare with `docs/mockups/mockup-testo.png` and `mockup-esporta.png`. Check especially the bottom of the Testo tab, the name and statistics rows, and the action area.
2. **Frame sizes:** a portrait frame (13 x 18), a square frame, and a wide landscape frame. The window width follows the frame, and a wide frame is shrunk instead of leaving the screen.
3. **Drag:** drag the name and each statistic. Hand cursor over a text, move cursor over the photo. With statistics and name overlapping, the one drawn on top is the one that moves.
4. **Lock:** drag the photo, use the wheel and the buttons. With the lock on, none of them work, and the texts still move. The disabled buttons look disabled.
5. **Wheel:** zooms around the pointer, only over the preview, and with a dialog open it does nothing.
6. **Reset buttons:** "Adatta" does not move the texts. "Posizioni testi predefinite" asks first and does not move the photo.
7. **Folder of photos:** after "Salva e avanti" the next photo has the same position and zoom as the previous one. "Foto 3 di 25", the file name and "Verrà salvato come" are correct, and change when the file name options change.
8. **Export** still matches the earlier branch (the drawing code is unchanged).
9. **First start** (delete the settings folder of the app): the texts appear in sensible places with the first photo.

## Not done

- A layout that adapts to a changed window size. The window is fixed, as before.
- Per-monitor DPI (PerMonitorV2). The app is still DPI-unaware, so Windows scales the window.
- Text positions are saved in preview pixels, as before. They are correct as long as the preview keeps the same height (it does for normal frames).
