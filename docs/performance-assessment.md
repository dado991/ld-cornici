# Performance assessment (low-end laptops)

Date: 2026-12-03. Branch: `modernization/assessment`. Baseline: version 1.9.0.

Scope: how the app behaves on economy laptops (slow CPU, 4 GB RAM or less, HDD or eMMC storage, 1366x768 or 1920x1080 screen at 125 to 150% scaling).

## How to read this

This is a code-reading assessment. I have not measured anything: the sandbox is Linux and `System.Drawing` does not run there, and no Windows machine is available yet. Every cost below is a reasoned estimate from the code, and each item has a measurement attached in section 5. I do not know the typical size of the photos and frames, so the memory figures are examples, not observations.

## 1. Where the time goes

### 1.1 Preview repaint while dragging, zooming, rotating (main issue)

`PictBox_MouseMove` calls `Invalidate()` on every mouse event, and the zoom and rotate buttons do the same every 50 ms. Each repaint (`paint`) does the following from scratch:

1. Fills the background.
2. Draws the **full-resolution player photo** through a scale and rotation matrix (`g.DrawImage(Giocatore, ...)`).
3. Draws the **full-resolution frame PNG**, scaled down to the preview (`ratioCornice`).
4. Draws up to five text fields, creating a new `Font` and `SolidBrush` for each.

The preview is 554 x 672 pixels (about 0.37 megapixel), but the images are drawn at their original size. A 12 MP phone photo is therefore resampled down by roughly 30 times on every mouse move. GDI+ does this on the CPU. A rotated `DrawImage` is also normally slower than an axis-aligned one. On a fast desktop this is invisible. On a low-end CPU I expect visible lag while dragging, and the lag grows with photo size.

What would reduce it:
- Draw from a **preview-size copy** of each image (made once at load) while the user interacts, and use the original only for export.
- Convert both images once to `Format32bppPArgb`, the pixel format GDI+ draws fastest. I expect this to help, but it must be measured.
- Draw at low interpolation quality while dragging, and redraw at high quality after the mouse stops.

### 1.2 Export runs on the UI thread

`EsportaFile` builds the bitmap, draws, encodes and saves PNG/JPEG/BMP inside the click handler. The window freezes ("Not responding" after a few seconds is possible) for the whole export. PNG encoding of a large image is the slowest step on a weak CPU. At 100% the bitmap has the frame's pixel size, for example 2000 x 3000 = 6 MP = 24 MB.

In batch mode ("save and next") the same thread then loads the next photo (full decode), and a modal "File Salvato." message box needs a click after **every** photo. The message box is the largest cost for the operator in a batch of many photos, regardless of CPU.

What would reduce it:
- Run export on a background task, using a snapshot of the render settings (fields, positions, fonts, colours, matrix). This requires the renderer extraction in phase 4, because today `paint` reads form controls directly.
- Replace the success message box with a status line, and keep message boxes only for errors.
- In batch mode, decode the next photo in the background while the user positions the current one.

### 1.3 Memory growth in batch mode

`loadGiocatore` replaces `Giocatore` without disposing the previous bitmap, and `Cornice` too when reloaded. Each decoded 32-bit bitmap takes width x height x 4 bytes: 48 MB for 12 MP, 96 MB for 24 MP. Disposal then depends on the garbage collector finalizer, which does not know how much unmanaged memory GDI+ holds, so it runs late. On a 4 GB laptop with a browser open, a batch of large photos can reach `OutOfMemoryException`. GDI+ reports that as "Parameter is not valid" or "Out of memory", which would surface as the generic error box.

`Bitmap.FromFile` also keeps the source file locked while the bitmap lives.

What would reduce it: dispose the previous bitmaps when loading the next one, and load through a stream into a copy so the file is not locked.

### 1.4 Allocation churn in `paint`

Per repaint: up to 6 `SolidBrush`, up to 5 `Font`, and one `Font("Arial", 20)` for the empty-state text, none of them cached, the brushes never disposed. At mouse-move rate this creates garbage and GDI handle churn. It is a small cost compared with 1.1 but trivial to fix (cache per field and rebuild only when the font or colour changes).

`SmoothingMode.AntiAlias` is set, but the only vector drawing is an axis-aligned `FillRectangle`. Text and images are not affected by it. It costs nothing meaningful but has no benefit, so it can go.

### 1.5 Zoom and rotation speed depends on the PC speed

The zoom and rotate buttons apply a fixed step (x1.1 zoom, 1 degree) per 50 ms timer tick. If a repaint takes longer than 50 ms, ticks are delayed or merged and the effect becomes slower in proportion. The same action behaves differently on a fast and a slow PC. Using elapsed time per tick instead of a fixed step makes the speed the same everywhere. A new `Timer` is also created on every button press and never disposed.

### 1.6 Window size on small screens

The window is fixed at 844 x 696 client pixels (`FormBorderStyle.FixedSingle`, `AutoScaleMode.None`), and the preview height is fixed at 672 pixels. With the title bar the window is about 735 pixels tall. On a 1366 x 768 screen at 100%, the usable height is about 728 pixels after the taskbar, so the bottom of the window is probably cut off. On a 1920 x 1080 screen at 150%, Windows scales the window up (the app is DPI-unaware), which gives roughly 1,100 pixels of height on a 1,080 pixel screen. Loading a wide frame also widens the window, with no limit.

I have not seen this on a real screen. If confirmed, it is a usability problem on exactly the machines in question, and it is separate from CPU speed. The fix belongs with the PerMonitorV2 work: size the preview to the available work area and let the controls reflow.

### 1.7 Smaller items

- `Settings.Save()` is called on every mouse release in move mode and five times on Reset. This is a small XML write, but on a slow disk it blocks the UI. Saving once on form close (and when a value is committed) is enough.
- `MeasureString` runs on every key press in the text boxes. The cost is small. It can stay.
- Photo orientation: `Bitmap.FromFile` ignores the EXIF orientation tag, so phone photos taken in portrait may appear rotated. This is a functional issue, not speed, and needs a check with a real photo.

## 2. Start-up and installation size

Self-contained is the chosen delivery. Points that matter on weak machines:

- **Start-up:** .NET Framework 4.8 compiles code at start-up too. Modern .NET does the same by default. Publishing with **ReadyToRun** ships precompiled code and shortens the first start. It makes the files larger.
- **Trimming:** not usable. Microsoft does not support trimming for Windows Forms, and the SDK blocks it ([discussion](https://github.com/dotnet/sdk/issues/22763)). So a self-contained build will be large (the whole .NET runtime plus the Windows Desktop libraries, well over 100 MB unpacked by my estimate; I will measure it when the build exists).
- **Single file vs folder:** a single `.exe` is convenient, but it may unpack native files to a temporary folder on first start, and compression makes start-up slower. On an HDD, a plain folder (zipped for distribution, or put in an installer) may start faster. I will publish both and measure.
- **Runtime switches** to test, not to adopt blindly: `System.GC.Concurrent=false` (no background GC thread) and `TieredPGO=false` (less instrumentation). Keep them only if the measurements show a gain.
- **x64 only:** target `win-x64`. If any target PC is 32-bit Windows 10 or ARM, tell me, because that needs another publish profile.

## 3. What the code already does well

- Fonts are measured and drawn in pixel units (`FontPx`), so there is no per-DPI conversion cost.
- The preview and export share one `paint` method, so any speed-up of the drawing code benefits both.
- No background threads, no polling and no network calls. Idle CPU use should be near zero apart from the timer while a button is held.

## 4. Proposed actions, ordered by effect

| # | Action | Fixes | Effort | Phase |
|---|---|---|---|---|
| 1 | Measure first (section 5) | Replaces guesses with numbers | Small | Before phase 1 |
| 2 | Dispose previous bitmaps, load without file lock | 1.3 | Small | 3 |
| 3 | Cache brushes and fonts, drop AntiAlias | 1.4 | Small | 3 |
| 4 | Success message box replaced by a status line | 1.2 (operator time in batch) | Small | 3 |
| 5 | Preview-size copies, `Format32bppPArgb`, low quality while dragging | 1.1 | Medium | 4 |
| 6 | Time-based zoom and rotation, one reusable timer | 1.5 | Small | 4 |
| 7 | Export and next-photo loading on a background task | 1.2 | Medium | 4 |
| 8 | Preview sized to the work area, responsive layout | 1.6 | Medium to large | with PerMonitorV2 |
| 9 | ReadyToRun, single-file vs folder comparison, runtime switches | Section 2 | Small | 6 |
| 10 | Save settings on close or commit, not on every mouse release | 1.7 | Small | 4 |

Items 2 to 4 are small and safe and could ship with the first modernized build. Item 5 gives the biggest visible change on slow PCs. Item 7 depends on the renderer extraction.

## 5. Measurement plan (needs a Windows machine)

1. Build a **measurement variant** of the current 1.9.0 code on a separate branch. It only adds timers (`Stopwatch`) and writes a log file. No behaviour change.
2. Measure on the **slowest real target laptop**, with a real photo and a real frame, and record:
   - photo load time and frame load time;
   - paint time while dragging (median and worst case, over 10 seconds of dragging);
   - paint time while holding zoom and rotate;
   - export time per format at 100% and at the largest percentage used;
   - peak memory (Task Manager "Peak working set" or `GetProcessMemoryInfo`) after 20 photos in batch mode;
   - start-up time to the first visible window, cold (after reboot) and warm.
3. Repeat the same measurements after each action in section 4 and keep the numbers in `docs/`.
4. Automated tests (xUnit) cover correctness only: parser, layout maths and renderer output against reference images. Timing is machine-dependent, so it is recorded by hand and not enforced by a pass/fail test.

## 6. Information I need

1. Typical **photo resolution and file size** (for example 12 MP JPEG from a phone), and the typical **frame size in pixels**.
2. The **hardware of the weakest target laptop**: CPU, RAM, HDD or SSD, screen resolution and Windows scaling.
3. The **largest batch** processed in one session (10 photos, 100, 500?).
4. Does the window already **not fit** on any of those screens today?
5. Are all targets **64-bit Windows**?
