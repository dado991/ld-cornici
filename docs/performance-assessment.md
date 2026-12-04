# Performance assessment (low-end laptops)

Date: 2026-12-03. Branch: `modernization/assessment`. Baseline: version 1.9.0.

Scope: how the app behaves on economy laptops (slow CPU, 4 GB RAM or less, HDD or eMMC storage, 1366x768 or 1920x1080 screen at 125 to 150% scaling).

## How to read this

This is a code-reading assessment. I have not measured anything: the sandbox is Linux and `System.Drawing` does not run there, and no Windows machine is available yet. Every cost below is a reasoned estimate from the code, and each item has a measurement attached in section 5.

## 0. Your workload (answers of 2026-12-03)

| Item | Value | Derived figure |
|---|---|---|
| Input photo | 6000 x 4000 from a mirrorless camera | 24 MP. Decoded as 32-bit bitmap: **96 MB** |
| Output | 13 x 18 cm at 300 dpi | **1535 x 2126 px** (3.3 MP), 13 MB as 32-bit bitmap. Frame at 100% is presumably this size |
| Target PC | 4 CPU, 6 GB RAM, 250 GB SSD, 1080p, 64-bit Windows | Window does not fit at 150% (confirmed) |
| Batch | 20 to 30 photos per session | 30 photos x 96 MB = about **2.9 GB** if none is released |

Further answers (second round):
- **Output size** is set by the frame file: its pixel size and aspect ratio decide everything, scaled by the export percentage. The user does not force the photo to fill the frame. White areas are acceptable.
- **Printing** is done by scaling the image to the largest size that fits the paper. The pixel size matters, the dpi tag in the file does not.
- **Photos are always JPEG.**
- **"Batch" is a folder workflow, not unattended processing.** The user opens a set of photos once, then checks each one by hand: centres, zooms, crops, and saves. The time per photo is mostly human time. The app must feel instant while the user works on the current photo, and the next photo should already be ready when they move on.

Consequences:
- The preview shows about 0.37 MP, so each repaint reads up to 24 MP of source pixels to produce 0.37 MP (section 1.1).
- The export draws the photo at about 0.53 scale (6000 x 4000 into a 1535 x 2126 frame, cover mode). That is a 1.9x linear reduction, and the interpolation mode matters for print quality (section 1.8).
- The SSD removes the disk concerns (settings writes, single-file extraction). The 4 cores allow background work: export photo N while the user positions photo N+1.
- 6 GB RAM minus Windows and other programs leaves perhaps 3 GB. Section 1.3 is a real risk, not a theoretical one.

## 1. Where the time goes

### 1.1 Preview repaint while dragging, zooming, rotating (main issue)

`PictBox_MouseMove` calls `Invalidate()` on every mouse event, and the zoom and rotate buttons do the same every 50 ms. Each repaint (`paint`) does the following from scratch:

1. Fills the background.
2. Draws the **full-resolution player photo** through a scale and rotation matrix (`g.DrawImage(Giocatore, ...)`).
3. Draws the **full-resolution frame PNG**, scaled down to the preview (`ratioCornice`).
4. Draws up to five text fields, creating a new `Font` and `SolidBrush` for each.

The preview is 554 x 672 pixels (about 0.37 megapixel), but the images are drawn at their original size. With your 24 MP photos the drawing code resamples the photo down to roughly 6 times smaller in each direction (scale 0.17) on every mouse move. GDI+ does this on the CPU, on one core. A rotated `DrawImage` is also normally slower than an axis-aligned one. On a fast desktop this is invisible. On a low-end CPU I expect visible lag while dragging, and the lag grows with photo size.

What would reduce it:
- Draw from a **preview-size copy** of each image (made once at load) while the user interacts, and use the original only for export. For your photos a 3000 x 2000 copy (6 MP, 24 MB) keeps the preview sharp up to about 3x zoom past the fit position (preview scale 0.17 x 3 = 0.5). The original stays loaded for export (96 MB), or is decoded again at export time if memory is tight.
- Convert both images once to `Format32bppPArgb`, the pixel format GDI+ draws fastest. I expect this to help, but it must be measured.
- Draw at low interpolation quality while dragging, and redraw at high quality after the mouse stops.

### 1.2 Export runs on the UI thread

`EsportaFile` builds the bitmap, draws, encodes and saves PNG/JPEG/BMP inside the click handler. The window freezes ("Not responding" after a few seconds is possible) for the whole export. PNG encoding of a large image is the slowest step on a weak CPU. At 100% the bitmap has the frame's pixel size, for example 2000 x 3000 = 6 MP = 24 MB.

In folder mode ("save and next") the same thread then decodes the next 24 MP photo, and a modal "File Salvato." message box needs a click after **every** photo. Since the user works through each photo by hand, the waiting that hurts is the pause between pressing "save and next" and seeing the next photo ready to edit: export, then decode, then the message box, all in sequence on one thread.

What would reduce it:
- While the user edits photo N, **decode photo N+1 in the background** (one extra decoded photo, about 96 MB, kept in memory). "Save and next" then shows the next photo almost immediately. This is the most useful change for this workflow. Keep at most the current and the next photo in memory.
- Export in the background: **dropped.** You confirmed it is fine for the app to lock while it exports, so the export stays on the UI thread. It will show a wait cursor and disable the buttons until it finishes, so the window does not look frozen.
- Replace the success message box with a status line, and keep message boxes only for errors.

### 1.3 Memory growth in batch mode

`loadGiocatore` replaces `Giocatore` without disposing the previous bitmap, and `Cornice` too when reloaded. Each decoded 32-bit bitmap takes width x height x 4 bytes, which is 96 MB for a 6000 x 4000 photo. Disposal then depends on the garbage collector finalizer, which does not know how much unmanaged memory GDI+ holds, so it runs late. In a 30-photo batch the app may hold up to about 2.9 GB, on a PC with 6 GB RAM shared with Windows and other programs. Expect heavy paging, and possibly GDI+ "Out of memory" or "Parameter is not valid" errors, which surface as the generic error box. (The project is built as AnyCPU without the 32-bit preference, so it runs as a 64-bit process and the address space is not the limit. Physical RAM is.)

`Bitmap.FromFile` also keeps the source file locked while the bitmap lives.

What would reduce it: dispose the previous bitmaps when loading the next one, and load through a stream into a copy so the file is not locked.

### 1.4 Allocation churn in `paint`

Per repaint: up to 6 `SolidBrush`, up to 5 `Font`, and one `Font("Arial", 20)` for the empty-state text, none of them cached, the brushes never disposed. At mouse-move rate this creates garbage and GDI handle churn. It is a small cost compared with 1.1 but trivial to fix (cache per field and rebuild only when the font or colour changes).

`SmoothingMode.AntiAlias` is set, but the only vector drawing is an axis-aligned `FillRectangle`. Text and images are not affected by it. It costs nothing meaningful but has no benefit, so it can go.

### 1.5 Zoom and rotation speed depends on the PC speed

The zoom and rotate buttons apply a fixed step (x1.1 zoom, 1 degree) per 50 ms timer tick. If a repaint takes longer than 50 ms, ticks are delayed or merged and the effect becomes slower in proportion. The same action behaves differently on a fast and a slow PC. Using elapsed time per tick instead of a fixed step makes the speed the same everywhere. A new `Timer` is also created on every button press and never disposed.

### 1.6 Window size on small screens

The window is fixed at 844 x 696 client pixels (`FormBorderStyle.FixedSingle`, `AutoScaleMode.None`), the preview height is fixed at 672 pixels, and the left column of option boxes is itself a single stack that ends at y = 693. With the title bar the window is about 735 pixels tall. On a 1920 x 1080 screen at 150% Windows scales the window up (the app is DPI-unaware), giving about 1,100 physical pixels of height on a 1,080 pixel screen. You confirmed it does not fit.

Design target for the fix: at 150% the screen offers about 720 logical pixels. After the title bar and taskbar that leaves roughly 640 pixels of client height, so the layout needs to shrink by at least 60 pixels, and it must not be a fixed number: the preview should take its height from the screen work area. Since both the preview and the option column are tall, the options need to reflow (for example two columns or tabs for Frame/Photo, Text and Export), not only the preview. A 13 x 18 frame has a 0.72 aspect ratio, so a 560 px tall preview is only about 400 px wide, which frees horizontal space for the options.

This belongs with the PerMonitorV2 work, and it is a **layout redesign of the main window**. It changes how the app looks, so I will propose a mock-up for your approval before building it.

### 1.7 Smaller items

- `Settings.Save()` is called on every mouse release in move mode and five times on Reset. It is a small XML write, and on your SSD it is not a problem. It can stay until phase 4.
- `MeasureString` runs on every key press in the text boxes. The cost is small. It can stay.
- Photo orientation: `Bitmap.FromFile` ignores the EXIF orientation tag. Mirrorless cameras normally write this tag for portrait shots, so portrait photos probably load rotated by 90 degrees. This is a functional issue, not speed, and needs a check with a real photo.

### 1.8 Print quality of the export (found while checking the 13 x 18 cm workflow)

These are not speed problems, but they matter for the printed result and the fixes cost some CPU, so they belong in the same plan. Items 2 to 4 need checking on a real export.

1. **File resolution is saved as 96 dpi.** `EsportaFile` sets `bmp.SetResolution(96, 96)` before saving (the 1.9.0 DPI fix). **No action:** you print by scaling to the largest size that fits the paper, so the dpi tag has no effect on your result. I keep the current behaviour.
2. **JPEG quality is the GDI+ default.** `Save(path, ImageFormat.Jpeg)` has no encoder parameters. As far as I know the default quality is 75, which is low for print. A quality of about 92 to 95 would be normal.
3. **Downscaling quality.** The photo is reduced 1.9x with the default interpolation (bilinear). `InterpolationMode.HighQualityBicubic` with `PixelOffsetMode.HighQuality` gives cleaner results for a reduction. It is slower, which is acceptable for the export (done once, in the background) but not for the interactive preview.
4. **Text smoothing.** The export uses `ClearTypeGridFit`. ClearType on a bitmap that has transparent areas can leave coloured edges on the text. Grayscale anti-aliasing is safer for a printed card.

What would reduce it: split the render into two quality profiles, "interactive" (fast, low interpolation, cached proxy images) and "export" (high interpolation, original images, grayscale text smoothing).

## 2. Start-up and installation size

Self-contained is the chosen delivery. Points that matter on weak machines:

- **Start-up:** .NET Framework 4.8 compiles code at start-up too. Modern .NET does the same by default. Publishing with **ReadyToRun** ships precompiled code and shortens the first start. It makes the files larger.
- **Trimming:** not usable. Microsoft does not support trimming for Windows Forms, and the SDK blocks it ([discussion](https://github.com/dotnet/sdk/issues/22763)). So a self-contained build will be large (the whole .NET runtime plus the Windows Desktop libraries, well over 100 MB unpacked by my estimate; I will measure it when the build exists).
- **Single file vs folder:** a single `.exe` is convenient, but it may unpack native files to a temporary folder on first start, and compression makes start-up slower. On an HDD, a plain folder (zipped for distribution, or put in an installer) may start faster. I will publish both and measure.
- **Runtime switches** to test, not to adopt blindly: `System.GC.Concurrent=false` (no background GC thread) and `TieredPGO=false` (less instrumentation). Keep them only if the measurements show a gain.
- **x64 only:** all targets are 64-bit Windows, so publish `win-x64` only.
- The target PCs have an SSD, so unpacking of a single-file build is less of a concern than I first assumed. I will still compare both variants.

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
| 7 | ~~Export on a background task~~ Dropped (locking during export is acceptable). Wait cursor and disabled buttons instead. | 1.2 | Small | 3 |
| 8 | Preview sized to the work area, responsive layout | 1.6 | Medium to large | with PerMonitorV2 |
| 9 | ReadyToRun, single-file vs folder comparison, runtime switches | Section 2 | Small | 6 |
| 10 | Save settings on close or commit, not on every mouse release | 1.7 | Small | 4 |
| 11 | Window fits 1080p at 150%: preview from work area, options reflowed (needs your approval of a mock-up) | 1.6 | Medium to large | With PerMonitorV2 |
| 12 | Export quality profile: JPEG quality, bicubic downscale, grayscale text (no dpi change) | 1.8 | Small | 3 (needs a Windows check) |
| 14 | Decode the next photo in the background, keep at most current and next in memory | 1.2 | Medium | 4 |
| 13 | EXIF orientation applied on load | 1.7 | Small | 3 |

Given the interactive workflow, my priority order is: 5 and 6 (preview feels instant), 2 and 14 (no memory growth, next photo ready), 11 (window fits). The editing phase and the user interaction are the most important part, so the design of the new layout and the feel of dragging, zooming and rotating get the most care.

Items 2 to 4 are small and safe and could ship with the first modernized build. Item 5 gives the biggest visible change while editing. Items 12 and 13 change the output, so each needs a before/after check with your reference exports.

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

## 6. Answers received and open questions

Answered on 2026-12-03: photo 6000 x 4000 JPEG from a mirrorless camera; the frame file decides output size and aspect ratio; printing scales to the paper, so the dpi tag is irrelevant; target PC with 4 CPU, 6 GB RAM, 250 GB SSD, 1080p; 20 to 30 photos per folder, each checked by hand; the window does not fit at 150%; all targets are 64-bit Windows; the main window may be rearranged. See section 0.

Open questions:
1. **Frame pixel size.** What is the typical frame file size in pixels, and do you use 100% export? This sets the export cost. A rough figure (for example "about 1500 x 2100") is enough.
2. **Transparent areas in PNG.** Where the photo does not cover the frame, JPEG and BMP will now be white. Should PNG also be white, or keep transparency when no background colour is chosen? I recommend white everywhere, because you print and white areas are fine.
3. **Going back.** "Previous photo" currently reloads the photo and loses the position you set. Do you want the app to remember the placement of each photo during the session (position, zoom, rotation)? This is a new feature, so I only ask. I would not add it unless you want it.
