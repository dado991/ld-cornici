LD - Cornici 2.0.0-beta.1
=========================

First test version of the .NET 10 rewrite. It has been built and unit-tested, but it has
NEVER been started on Windows before this file reached you. Expect small problems,
especially in the layout of the window.

Requirements
------------
Windows 10 or 11, 64-bit. Nothing to install: the .NET runtime is inside the package.

Start
-----
1. Unzip the whole package into a normal folder (for example C:\LD-Cornici). Do not run
   the program from inside the zip.
2. If Windows says the file is blocked: right-click the zip BEFORE unzipping, choose
   Properties, tick "Unblock", OK. Then unzip.
3. Double-click "LD - Cornici.exe".
   If SmartScreen shows "Windows protected your PC": More info, then Run anyway
   (the program is not signed).
4. The title bar must read "LD - Cornici - v.2.0.0-beta.1".

Folder or single file
---------------------
- "folder" package: many files, starts the fastest in theory.
- "singlefile" package: one big .exe, it may unpack files on the first start.
Try both on the slowest laptop and note which one starts faster.

What to try first (about 15 minutes)
------------------------------------
Compare with version 1.9.0 if you can.

1. The window fits on screen. Try 100% and 150% display scaling on the 1080p laptop.
   Nothing cut off at the bottom, no overlapping controls. Take a screenshot.
2. Choose a frame (the "..." next to Cornice). The window gets the shape of the frame.
3. Choose a photo (Singola) or several photos (Cartella). The photo appears upright,
   also portrait shots.
4. Drag the photo, use the mouse wheel on the preview, use the zoom and rotate buttons.
   Is it smooth with a 6000 x 4000 photo? Note anything that lags.
5. Drag the name and the statistics directly on the preview. The cursor is a hand over them.
6. "Blocca" (padlock button): with it on the photo cannot move, zoom or rotate, but the
   texts still move.
7. The circular-arrow button in the left strip fits the photo only (texts untouched).
   "Posizioni testi predefinite" (Testo tab) resets the texts (asks for confirmation).
8. Folder mode: "Salva e avanti". The next photo should appear almost at once and keep
   the position and zoom of the previous one. Check the status line at the bottom.
9. Export PNG, JPEG, BMP. The area not covered by the photo is white. Look at the
   result at 100%: sharp photo, clean text, nothing shifted by a pixel at the frame edges.

What to report
--------------
- Screenshots of the window (100% and 150%) and of anything that looks wrong.
- Any error window: copy its text (it contains technical details).
- What felt slow, and on which laptop.
- Anything that behaves differently from 1.9.0 and was not supposed to.

Settings
--------
The settings (text positions, fonts, colours) are saved per user in %LOCALAPPDATA%\LD.
Settings saved by version 1.9.0 are not imported. To start again from the defaults,
close the program and delete that folder.

Remove
------
Delete the program folder, and the settings folder above.
