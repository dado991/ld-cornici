# Main window mock-up

Date: 2026-12-03. Branch: `modernization/assessment`.

This is a picture of a proposed layout, not working code. It shows the same functions as version 1.9.0, rearranged so that the window fits a 1080p screen at 150% and the editing work needs fewer clicks. The UI text stays in Italian.

| View | File |
|---|---|
| Main window, "Testo" tab | [mockups/mockup-testo.png](mockups/mockup-testo.png) |
| Main window, "Esporta" tab | [mockups/mockup-esporta.png](mockups/mockup-esporta.png) |
| Window on a 1920 x 1080 screen at 150% | [mockups/mockup-screen.png](mockups/mockup-screen.png) |
| Editable source (HTML) | [mockups/main-window.html](mockups/main-window.html) |

The fonts and icons in the pictures are approximate. The real window will use Windows fonts and controls.

## 1. Size budget

| Item | Value |
|---|---|
| Screen | 1920 x 1080 at 150% = 1280 x 720 logical pixels |
| Taskbar | about 32 logical pixels |
| Space for the window | about 688 logical pixels tall |
| Today's window | about 735 tall, so it does not fit |
| Proposed window | 671 tall (31 title bar + 640 content), 1180 wide |

The window becomes **resizable** and remembers its size. On start it takes the size of the screen work area, up to the size shown. The preview takes all the free space and shows the frame at the largest size that fits, whatever the frame's aspect ratio. The window no longer changes width when a frame is loaded.

## 2. Layout

```
+--------------------------------------------------------------+--------------+
| Tools | Preview (fills the free space)                        | Cornice      |
|  +    |                                                       | Foto         |
|  -    |            frame + photo + texts                      | Sfondo       |
|  <-   |                                                       | [Testo|Esporta]
|  ->   |                                                       |   tab content |
| Adatta|-------------------------------------------------------|              |
|       | [<] [>]  Foto 3 di 25   Salvato come ...  [Salva e avanti >>]        |
+-------+-------------------------------------------------------+--------------+
| Status bar: last result, hints, frame and photo size                          |
+-------------------------------------------------------------------------------+
```

1. **Tool strip (left).** Zoom in, zoom out, rotate left, rotate right, and "Adatta" (fit the photo to the frame). The buttons keep the hold-to-repeat behaviour.
2. **Preview (centre).** Largest area. Drag moves the photo. The mouse wheel zooms. A small overlay shows the zoom percentage.
3. **Action bar (under the preview).** Previous, next, "Foto 3 di 25", the name of the file that will be written, and one large "Salva e avanti" button. This is the control used on every photo, so it is always visible and not inside a group box. In single-photo mode the bar shows "Esporta…" instead, and previous/next are hidden.
4. **Side panel (right).** Three compact sections that rarely change during a session (frame file, photo file and mode, background colour), then two tabs: **Testo** (name and statistics) and **Esporta** (size, format, file name).
5. **Status bar.** Replaces the "File Salvato." message box. Errors still use a dialog.

## 3. What changes compared with 1.9.0

| Today | Proposed | Why |
|---|---|---|
| Fixed 844 x 696 window, preview fixed at 672 px | Resizable window, preview fills the free space | Fits 1080p at 150% and other screens |
| One tall column of group boxes | Three short sections and two tabs | Column no longer needs 693 px of height |
| "Salva e avanti" at the bottom of the column, inside "Esporta" | Large button next to the preview, always visible | Used on every photo |
| Message box "File Salvato." after each save | Status line | One click less per photo |
| Move name / Move statistics toggle buttons (green when on) | Drag a text directly (see 4.1) | No mode to remember |
| "Reset" resets photo and all texts together | "Adatta" for the photo, and a "reset text positions" action in the Testo tab | Fitting a photo no longer moves the texts |
| Zoom and rotate buttons only | Same buttons plus mouse wheel and keyboard (see 4.2) | Faster editing |
| Photo position and zoom reset on every photo | Kept for the next photo (see 4.3) | Your request |
| "No Back" button | "Bianco" button, background defaults to white | Decision of 2026-12-03 |
| Output file name only visible after the save dialog | Shown in the action bar before saving | Check without opening the Esporta tab |

## 4. Interaction details

### 4.1 Moving the texts (needs your decision)

- **Option A, as today:** toggle buttons switch between "move the photo" and "move name/statistics". Safe against accidental moves, but you must remember which mode is on.
- **Option B, recommended:** no mode. The pointer changes over a text (dashed outline in the mock-up). Dragging on a text moves the text, dragging anywhere else moves the photo. To avoid moving a text by accident, holding **Ctrl** while dragging always moves the photo, and a "lock texts" check box in the Testo tab turns text dragging off.

### 4.2 Mouse wheel and keyboard (proposed additions)

| Action | Input |
|---|---|
| Zoom in or out around the pointer | Mouse wheel |
| Move the photo by 1 px (10 px with Shift) | Arrow keys |
| Zoom | + and - |
| Previous / next photo without saving | Page up / Page down |
| Save and go to the next photo | Ctrl+Enter |
| Fit the photo | Home |

The wheel and keyboard are additions, not replacements. All existing buttons stay.

### 4.3 Keeping position and zoom between photos

When you go to the next (or previous) photo, the photo keeps the placement it had: the same position relative to the frame and the same zoom. This assumes the photos have the same size and orientation, as your 6000 x 4000 camera files do. Rotation goes back to zero. "Adatta" fits the photo to the frame again. If a photo has a different size or orientation, the app fits it to the frame and says so in the status bar.

Today the placement is reset on every photo, so this is a behaviour change.

## 5. What the mock-up does not show yet

- The empty state before a frame and photo are chosen.
- The font and colour pickers (the standard Windows dialogs stay).
- Dark mode and high-contrast themes.
- The exact control sizes. They will be set in the designer and scaled by Windows at 100%, 125%, 150% and 200%.

## 6. Implementation notes

- Layout with `TableLayoutPanel`/`SplitContainer` and docking, so the window can be resized, instead of the absolute positions used now. This needs the PerMonitorV2 work, and replaces `AutoScaleMode.None`.
- The preview becomes its own double-buffered control with the drawing code in a renderer class. The current `PictureBox` and its tiled background image are removed.
- The tab content and the side sections are plain WinForms controls, no third-party library.
- Each of the five text fields is one reusable control (checkbox, source, text, font, colour), instead of five copies.

## 7. Questions

1. **Layout:** is the general arrangement acceptable (tool strip left, preview centre, tabs right, action bar under the preview)?
2. **Moving texts:** Option A (as today) or Option B (drag directly, recommended)?
3. **Wheel and keyboard shortcuts:** add them, as in 4.2?
4. **Keeping the placement:** is the rule in 4.3 right (position and zoom kept, rotation reset to zero)?
5. **Reset:** is it acceptable to split today's "Reset" into "Adatta" for the photo and a separate action for the text positions?
