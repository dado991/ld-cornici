# Modernization assessment

Date: 2026-12-03. Branch: `modernization/assessment`. Baseline: version 1.9.0 (.NET Framework 4.8, WinForms).

Goal: stay on C# and Windows Forms, move to the current .NET platform, and make the code maintainable for the next several years. No language or UI framework change.

## 1. Current state

| Area | Finding |
|---|---|
| Runtime | .NET Framework 4.8. Still ships with Windows, but gets no new features. |
| Project format | Old-style `.csproj` (ToolsVersion 12, VS 2013 solution), every file listed by hand, `System.Deployment` and other legacy references. |
| Code size | 2,406 lines of C# in total. `InserimentoCornice_Form.cs` is 1,444 lines and holds UI events, drawing, hit-testing, export, settings and file-name parsing. |
| Dependencies | None (no NuGet packages). This makes the migration much simpler. |
| Settings | `Settings.settings` with 19 user settings (Float, Bool, `Color`, `Font`), defaults in `app.config`. |
| DPI | App is DPI-unaware (the `dpiAware` entry in `app.manifest` is commented out, `AutoScaleMode.None`). Windows bitmap-scales the window, so it is blurry on scaled displays. The 1.9.0 export fix depends on this and on `Graphics.DpiX`. |
| Manifest | Contains an obsolete Code Access Security `PermissionSet` block and a commented-out `supportedOS` list. |
| Tests / CI | None. No `.editorconfig`, no analyzers, no pinned SDK. |
| Packaging | ClickOnce was removed. There is currently no installer or publish profile. |

## 2. What I verified

I copied the sources to a scratch folder (outside the repo, since deleted), replaced the `.csproj` with a minimal SDK-style one targeting `net9.0-windows` with `UseWindowsForms`, and built it on the sandbox's .NET 9 SDK.

- Result: build succeeded with the C# code **unchanged**. No compile errors.
- The only warnings were CA1416 (platform analyzer). I did not investigate them. They appeared because the build ran on Linux, and I excluded them from the second run, which was then clean.
- The generated `Settings` and `Resources` classes, the form designer and the `resx` files all compiled.

What this does not show: the sandbox is Linux, so I could not start the app, so no runtime behaviour (rendering, DPI, settings loading) has been verified. Runtime checks need a Windows machine.

The sandbox has .NET 8 and 9 SDKs only. .NET 10 and 11 were not tested here.

## 3. Target platform

Sources: [.NET support policy](https://dotnet.microsoft.com/platform/support/policy/), [lifecycle summary](https://www.techtimes.com/articles/330449/20261111/microsoft-net-11-ships-two-year-support-not-long-term-support-net-8-net-9-lose-patches.htm).

| Option | Support end | Comment |
|---|---|---|
| .NET 10 (LTS, released Nov 2025) | 14 Nov 2028 | Recommended. Current LTS, default C# 14. |
| .NET 11 (STS, released 10 Nov 2026) | about Nov 2028 | Same end date as .NET 10 with less time in the field. No gain for this app. |
| .NET 8 (LTS) | Nov 2026 | Out of support or at the end of it. Do not choose. |

**Recommendation: `net10.0-windows`.** Because the app has no dependencies, a later bump to the next LTS is a one-line change in the project file plus a regression check. I suggest staying on LTS releases only.

## 4. Findings in the code

Ordered by impact. None of these are being fixed in this branch yet; they are inputs to the plan.

### 4.1 Probable bugs

1. **File-name parsing uses the full path.** `calculateSquadra`, `calculateDataNascita`, `calculatePeso` and `calculateAltezza` run `pathGiocatore.Split('_')` on the whole path. A folder name containing `_` shifts every field. (`calculateNomeGiocatore` correctly uses only the file name.)
2. **Hit-test uses the wrong width.** In `HitTest_CampiStatistiche` the weight and height rectangles are positioned with `dimSquadra.Width` instead of `dimPeso.Width` and `dimAltezza.Width`. Dragging those fields is off when the texts differ in width.
3. **`transformPoint(Matrix m, ...)` ignores `m`** and always uses `v2w`. It works only because every caller passes `v2w`.
4. **Error dialogs have swapped arguments** in the font handlers: `MessageBox.Show("Errore", ex.Message, ...)` shows the message as the title.
5. **JPEG and BMP export with a transparent background.** The default background is fully transparent (alpha 0). These formats have no alpha, so the result is probably black behind the photo. Needs a check on Windows. Decision: fill white.
7. **Export quality for print** (see performance assessment, 1.8): default JPEG quality, default interpolation, ClearType text on a bitmap with transparency. Also probably no EXIF orientation handling for mirrorless portrait shots. The 96 dpi file tag stays as it is, because printing scales to the paper.
6. **Photo file stays locked.** `Bitmap.FromFile` keeps the file open until the bitmap is disposed, and the previous bitmap is never disposed when the next photo is loaded. In batch mode this also leaks GDI memory.

### 4.2 Resource handling

- Never disposed: `SolidBrush` (created in every `paint`), `Graphics` from `CreateGraphics()` in `loadCornice` and `loadGiocatore`, `OpenFileDialog`, `SaveFileDialog`, `ColorDialog`, `FontDialog`, `ToolTip`, `Matrix`, and a new `Timer` on every zoom/rotate button press.
- `paint` runs on every mouse move and allocates fonts and brushes each time.

### 4.3 Structure

- Five text fields (name, birth date, team, weight, height) are implemented by copy and paste: five position variables, five font variables, five reset methods, five `Settings` pairs, five hit-test branches, five font handlers, five `Move*` switch branches. This is about 40% of the form code and the main maintenance cost.
- `paint()` is shared by the preview and the export. This is a good seed for a separate renderer that has no dependency on the form.
- Swallowed errors: bare `catch` returns the string `"filename format ERROR"`, which then gets drawn on the card.
- Naming mixes Italian and English, and uses Hungarian-style prefixes on controls (`BTN_`, `TBX_`). I would keep this: the UI and domain terms are Italian and changing them has no value.

### 4.4 Project and tooling

- Old project format, manual file lists, `System.Deployment` reference, no language version pinned.
- `Properties/AssemblyInfo.cs` duplicates information that SDK-style projects take from the project file.
- No analyzers, no `.editorconfig`, no nullable annotations, no CI.

### 4.5 Risks specific to the move

- **User settings do not migrate automatically.** .NET Framework and modern .NET store `user.config` in different folders, and `Settings.Upgrade()` does not look across them. Users would lose saved text positions, fonts and colours on first start. Accepted: users start from the defaults (decision 4).
- **`Font` in settings.** Stored as text (for example `Arial Narrow, 24pt`) through a type converter. Supported on modern .NET, but this must be checked at runtime because it is the most likely place for a silent difference.
- **Rendering differences.** `System.Drawing` is Windows-only on modern .NET but uses the same GDI+ underneath. I expect identical output, but text measurement and `DrawImage` with DPI handling should be compared against 1.9.0 output.
- **Designer.** The Visual Studio WinForms designer needs a recent Visual Studio version for .NET 10 projects. The designer file compiled unchanged in my test.

## 5. Proposed plan

Each phase leaves the app working and can be released on its own.

| # | Phase | Content | Risk |
|---|---|---|---|
| 0 | Safety net | Tag `v1.9.0`. On Windows, export 5 or 6 reference images (single, batch, each format, 100% and 150% scaling, with and without background colour). These become the before/after comparison. | None |
| 1 | Platform move | SDK-style `.csproj`, `net10.0-windows`, `UseWindowsForms`, `ImplicitUsings`/`Nullable` off for now, assembly info into the project file, `Properties/app.manifest` cleaned (remove CAS block), `global.json`, `.editorconfig`. **No C# code change.** No settings import (decision 4). | Low |
| 2 | App start-up | Replace `EnableVisualStyles`/`SetCompatibleTextRenderingDefault` with `ApplicationConfiguration.Initialize()`. Decide DPI mode (see 6). | Low to medium |
| 3 | Fix correctness | Items 4.1 and 4.2 above, plus the small performance and print-quality items 2, 3, 4, 12 and 13 of the performance assessment, each as its own small commit with a before/after check. | Low |
| 4 | Structure | Extract: file-name parser, a `TextField` model (replaces the five copies), a renderer used by preview and export, a settings wrapper. Form shrinks to UI wiring. | Medium |
| 5 | C# modernization | File-scoped namespaces, `using` declarations, pattern matching and switch expressions, string interpolation, nullable reference types enabled, analyzers at `latest-recommended`. Mostly mechanical once phase 4 is done. | Low |
| 6 | Build and delivery | Local publish script (no CI): self-contained `win-x64`, ReadyToRun. Compare single-file against a plain folder for start-up time on a low-end laptop. Optional installer or zip. | Low |
| 7 | Tests | xUnit for the parser, the layout maths and renderer output against the reference images from phase 0. | Low |
| P | Performance | See [performance-assessment.md](performance-assessment.md). Measurement build first, then the fixes, most of them inside phases 3 and 4. | Low to medium |

Suggested order: 0, 1, 3, 2, 4, 5, 6. Phases 0 and 1 give the main "future-proof" result quickly. Phase 4 is the largest and can be postponed without blocking anything else.

## 6. Decisions (answered 2026-12-03)

1. **Target:** .NET 10 LTS (`net10.0-windows`).
2. **DPI mode:** PerMonitorV2. Phase 1 keeps today's DPI-unaware behaviour, PerMonitorV2 comes after phase 4 (the renderer no longer reads `Graphics.DpiX`).
3. **Delivery:** self-contained. Target machines are Windows 10 and newer only.
4. **Settings:** no import. Users start with default settings. The phase 1 import step is dropped.
5. **JPEG/BMP with transparent background:** fill white.
6. **Tests:** yes (xUnit). **CI:** no. Build, test and publish are run locally by script.
7. **Windows machine for reference images:** yes, but not available yet. Phase 0 and every runtime check wait for it. Until then, work is limited to what can be compiled.

Performance on low-end laptops is assessed separately in [performance-assessment.md](performance-assessment.md) and adds items to the plan.

## 7. Explicitly not proposed

- Moving to WPF, WinUI, MAUI or a web UI. Out of scope per your request, and no feature needs it.
- Replacing `System.Drawing` with SkiaSharp or ImageSharp. It works on Windows and the app is Windows-only. It could be revisited if the app ever needs to be cross-platform.
- Renaming Italian identifiers or translating the UI.
- Adding NuGet packages. None are needed.
