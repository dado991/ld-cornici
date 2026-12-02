# Design: .NET 4.8 retarget and DPI export fix

## Retarget (Requirement 1)
- `LD - Cornici.csproj`: `TargetFrameworkVersion` v4.0 to v4.8. Remove the ClickOnce properties (`PublishUrl`, `Install`, `Update*`, `ApplicationRevision`, `ApplicationVersion`, `PublishWizardCompleted`, `BootstrapperEnabled`, `IsWebBootstrapper`, `MapFileExtensions`, `UseApplicationTrust`, `CreateDesktopShortcut`, `GenerateManifests`, `SignManifests`, `TargetZone`) and the `BootstrapperPackage` items. Keep `ApplicationManifest`.
- `app.config`: add `<startup><supportedRuntime version="v4.0" sku=".NETFramework,Version=v4.8"/></startup>`. The `System, Version=4.0.0.0` references in `configSections` stay valid for 4.8.
- Building needs the 4.8 reference assemblies (.NET Framework 4.8 Developer Pack). Without it, MSBuild reports MSB3644. This machine has only the runtime.

## DPI fix (Requirement 2): smallest change
Root cause in `InserimentoCornice_Form.cs`:
- `loadCornice` and `loadGiocatore` call `SetResolution(g.DpiX, g.DpiY)` with the screen DPI (144 at 150% when the app is DPI-aware).
- `paint` uses `DrawImage(img, Point)`, which sizes images by image DPI relative to the `Graphics` DPI, and draws text with point-sized fonts, which also depend on the `Graphics` DPI.
- `EsportaFile` uses `bmp.SetResolution(96, 96)`. So on export, the images and the fonts are drawn at 96/144 = 2/3 of the preview size.

Fix: make the export bitmap use the same DPI as the preview, so everything is scaled the same way, then restore 96 DPI before saving.

```csharp
private void EsportaFile(String path, ImageFormat imgForm)
{
    // DPI della finestra: gli stessi usati per anteprima, immagini e misura dei testi
    float dpiX, dpiY;
    using (Graphics gv = this.CreateGraphics()) { dpiX = gv.DpiX; dpiY = gv.DpiY; }

    using (Bitmap bmp = new Bitmap(dimensioneEsportazione.Width, dimensioneEsportazione.Height))
    {
        bmp.SetResolution(dpiX, dpiY);   // stessa scala dell'anteprima
        using (Graphics g = Graphics.FromImage(bmp))
        {
            Matrix m = new Matrix();
            m.Scale(ratioEsportazione / ratioCornice, ratioEsportazione / ratioCornice);
            paint(g, false, dimensioneEsportazione, m);
        }
        bmp.SetResolution(96.0f, 96.0f); // metadati del file a 96 DPI, i pixel non cambiano
        bmp.Save(path, imgForm);
    }
    MessageBox.Show(...); // as before
}
```

The existing try/catch and message box stay as they are. No other method changes.

Why this works: with the bitmap at the screen DPI, `DrawImage` gives scale 1 for both images (as in the preview) and fonts get the same pixel size as on screen. The existing scale `ratioEsportazione / ratioCornice` already maps preview pixels to export pixels.

`SetResolution` after drawing changes only the metadata, not the pixels. (To be verified with the reference export, see tasks.)

### Trade-off
A card made at 150% scale has text sized for 144 DPI, so the same font looks relatively bigger on a 96 DPI machine's preview. The export always matches the preview of the same machine. This is the intended minimal behavior. A fully DPI-independent drawing would need the larger refactor that we decided to skip.

### Not changed (deferred)
`transformPoint` ignoring its matrix argument, the weight/height hit-test using `dimSquadra.Width`, undisposed `Graphics`/`Bitmap`/`Font`, and manifest DPI awareness.
