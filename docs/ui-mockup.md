# Main window mock-up (revision 2)

Date: 2026-12-03. Branch: `modernization/assessment`.

This is a picture of a proposed layout, not working code. It keeps the same functions as version 1.9.0 and the same idea: one window that does one thing, composing a collectible card. The UI text stays in Italian.

| View | File |
|---|---|
| Main window, "Testo" tab | [mockups/mockup-testo.png](mockups/mockup-testo.png) |
| Main window, "Esporta" tab, photo locked | [mockups/mockup-esporta.png](mockups/mockup-esporta.png) |
| Window on a 1920 x 1080 screen at 150% | [mockups/mockup-screen.png](mockups/mockup-screen.png) |
| Editable source (HTML) | [mockups/window.html](mockups/window.html) |

The fonts and icons in the pictures are approximate. The real window will use Windows fonts and controls.

## 1. Decisions applied in this revision

| Your answer | What changed |
|---|---|
| The preview window should fit the frame file, like today. Keep the interface simple. | The window is **not freely resizable**. The preview is exactly the size of the frame, and the window width follows the frame's aspect ratio, as in 1.9.0. The preview height is set from the screen work area. |
| Drag texts directly by clicking on them. A button locks the player photo and disables its dragging. | No more "move name / move statistics" modes. Dragging a text moves the text. Dragging elsewhere moves the photo, unless the photo is locked. A **"Blocca foto"** button is in the tool strip (see 3). |
| Mouse wheel yes, keyboard no. | The wheel zooms the photo. No keyboard shortcuts. |
| Keep position and zoom for the next photo (rotation back to zero). | Applied, see 4. |

## 2. Layout and size

```
+-------+---------------------------+----------------------------+
| Tools | Preview = frame size      | Cornice / Foto / Sfondo     |
|  +    |                           | [Testo | Esporta]           |
|  -    |   frame + photo + texts   |   tab content               |
|  <-   |                           |-----------------------------|
|  ->   |                           | [<] [>]  Foto 3 di 25       |
| Adatta|                           | Verrà salvato come: ...     |
| Blocca|                           | [      Salva e avanti >>  ] |
+-------+---------------------------+----------------------------+
| Status bar                                                      |
+-----------------------------------------------------------------+
```

| Item | Value |
|---|---|
| Window content height | 640 logical px (31 more for the title bar = 671) |
| Space on 1080p at 150% | 720 logical px minus a 32 px taskbar = 688 |
| Today's window | about 735, so it does not fit |
| Window width | tool strip 60 + preview (frame aspect x 616 px high) + side panel 380. For a 13 x 18 frame the preview is 445 px wide and the window about 887 px |

For a very wide frame the preview is limited by the width of the screen, so the window never grows past it (today there is no limit).

The photo and frame sections at the top of the side panel are a few compact rows. The action area (previous, next, file name, "Salva e avanti") is fixed at the bottom of the side panel, so it is always visible and the preview keeps the full height.

## 3. "Blocca foto"

- **Unlocked** (default): drag moves the photo, the wheel zooms, the zoom, rotate and "Adatta" buttons work.
- **Locked**: the photo cannot be dragged, zoomed (wheel and buttons), rotated or re-fitted. The tool buttons are dimmed and the preview shows "Foto bloccata" in the top left corner. The texts can still be dragged, because the point of the lock is to move the texts without touching the photo.
- The lock is a toggle. It is not saved between sessions, and it resets to unlocked when the app starts.
- Going to the next photo while locked keeps the lock. (To confirm: you may prefer it to unlock on every new photo.)

## 4. Position and zoom kept between photos

When you go to the next or previous photo, the photo keeps its position relative to the frame and its zoom. Rotation goes back to zero. If the next photo has a different size or orientation, the app fits it to the frame and says so in the status bar. The status bar also shows when the placement was kept.

Today the placement is reset on every photo, so this is a behaviour change.

## 5. The Reset button, explained

Today there is one button, "Reset" (the circular arrow). I read the code to see exactly what it does. One click does two different things:

1. **Photo:** it fits the photo to the frame again: zoom, rotation and position go back to the start values.
2. **All five texts** (name, team, birth date, weight, height): they all go back to default positions. The name goes to the bottom centre. The four statistics go to the left edge, in the middle of the card, one on top of the other. These default positions are then **saved as your new text layout**, replacing the layout you had placed by hand.

Two problems with a single button:
- Fitting one photo again, which you may do on many photos, also wipes the text layout you spent time placing. There is no undo and no warning, and the loss is permanent because it is saved.
- With the new "keep position and zoom" behaviour, you will often want to re-fit one photo without touching the texts.

Proposal: split it into two actions.

| Action | Where | What it does | Confirmation |
|---|---|---|---|
| **Adatta** | Tool strip (circular arrow replaced by a "fit" icon) | Fits the current photo to the frame (zoom, rotation, position). Texts untouched. | None |
| **Posizioni testi predefinite** | Button in the Testo tab | Puts the five texts back at the default positions and saves them. Photo untouched. | Yes: "Ripristinare le posizioni predefinite dei testi?" |

Alternatives:
- **Keep one "Reset" button** as it is today (photo and texts together). Simplest, but has the problems above.
- **Only "Adatta"**, and no way to reset the texts except dragging them. Simplest interface, but there is no recovery if the layout goes wrong.

I recommend the split, with the confirmation on the text positions only.

## 6. What changes compared with 1.9.0

| Today | Proposed |
|---|---|
| Fixed 844 x 696 window, option column 693 px tall, does not fit 1080p at 150% | Window about 671 px tall, fits |
| Window width follows the frame | Same, now with a limit |
| Option boxes in one tall column | Compact top section, then two tabs |
| "Salva e avanti" inside the "Esporta" box, hidden in single mode | Large button always visible at the bottom of the side panel |
| Message box "File Salvato." after each save | Status line. Errors still use a dialog |
| Move name / move statistics toggle buttons | Direct drag on the texts |
| No way to protect the photo | "Blocca foto" |
| Zoom only with the buttons | Buttons and mouse wheel |
| "Reset" does photo and texts | Split (section 5) |
| Placement reset on every photo | Kept for the next photo |
| "No Back" button | "Bianco" button, white by default |
| Output file name visible only in the save dialog | Shown above "Salva e avanti" |

## 7. Not shown yet

- The empty state before a frame and photo are chosen.
- The font and colour pickers (the standard Windows dialogs stay).
- Dark mode and high-contrast themes.
- Exact control sizes: they will be set in the designer and scaled by Windows at 100%, 125%, 150% and 200%.

## 8. Implementation notes

- The layout uses docking panels (`TableLayoutPanel`) instead of absolute positions, so it scales with the DPI. This goes together with the PerMonitorV2 switch.
- The preview becomes its own double-buffered control with the drawing in a renderer class. The current `PictureBox` and its tiled background image are removed.
- Hit-testing for texts uses the real text size, which also fixes the weight/height hit-test bug in the current code.
- Each of the five text fields is one reusable control (check box, source, text, font, colour), instead of five copies.

## 9. Questions

1. **Reset:** do you want the split in section 5 (recommended), a single button as today, or only "Adatta"?
2. **Lock:** is the behaviour in section 3 right? In particular: locked also blocks zoom, rotate and "Adatta", and the lock stays on when you go to the next photo.
3. **Layout:** is this revision acceptable? If yes, it becomes the target for the layout work, and I can start phase 1 (modern project, no C# changes) on a new branch.

## 10. Decisions (2026-12-03)

1. **Reset:** split as proposed. "Adatta" for the photo, and "Posizioni testi predefinite" (with confirmation) for the texts.
2. **Lock:** as described in section 3. Locked blocks drag, wheel zoom, the zoom and rotate buttons and "Adatta". Texts stay draggable. The lock stays on when going to the next photo.
3. **Layout:** approved as the target for the layout work.
