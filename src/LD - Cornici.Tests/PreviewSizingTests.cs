using Xunit;

namespace LDCornici.Tests
{
    public class PreviewSizingTests
    {
        [Theory]
        [InlineData(6000, 4000, 3000, 2000)]
        [InlineData(4000, 6000, 2000, 3000)]
        [InlineData(5472, 3648, 3000, 2000)]
        [InlineData(3001, 3001, 3000, 3000)]
        public void FotoGrande_VieneRiottaConLeStesseProporzioni(int w, int h, int expectedW, int expectedH)
        {
            Assert.True(PreviewSizing.NeedsPreview(w, h));

            PreviewSizing.PreviewSize(w, h, out int pw, out int ph);

            Assert.Equal(expectedW, pw);
            Assert.Equal(expectedH, ph);
        }

        [Theory]
        [InlineData(3000, 2000)]
        [InlineData(1920, 1080)]
        [InlineData(100, 100)]
        public void FotoPiccola_NonHaBisognoDiCopiaRidotta(int w, int h)
        {
            Assert.False(PreviewSizing.NeedsPreview(w, h));

            PreviewSizing.PreviewSize(w, h, out int pw, out int ph);

            Assert.Equal(w, pw);
            Assert.Equal(h, ph);
        }

        [Fact]
        public void FotoMoltoAllungata_NonScendeSottoUnPixel()
        {
            PreviewSizing.PreviewSize(100000, 10, out int pw, out int ph);

            Assert.Equal(3000, pw);
            Assert.Equal(1, ph);
        }

        [Fact]
        public void ViewScale_SenzaRotazione_EIlFattoreDiZoom()
        {
            Assert.Equal(0.17, PreviewSizing.ViewScale(0.17, 0), 10);
        }

        [Fact]
        public void ViewScale_ConRotazione_NonCambia()
        {
            // rotazione di 30 gradi con zoom 0,5
            double zoom = 0.5;
            double angle = 30 * System.Math.PI / 180;
            double m11 = zoom * System.Math.Cos(angle);
            double m12 = zoom * System.Math.Sin(angle);

            Assert.Equal(zoom, PreviewSizing.ViewScale(m11, m12), 10);
        }

        [Theory]
        [InlineData(0.17, 0.5, true)]   // vista adattata: basta la copia ridotta
        [InlineData(0.5, 0.5, true)]    // limite: ancora nitida
        [InlineData(0.51, 0.5, false)]  // piu' ingrandita della copia: serve l'originale
        [InlineData(2.0, 0.5, false)]
        public void CopiaRidotta_SiUsaSoloSeNonViene_Ingrandita(double viewScale, double previewScale, bool expected)
        {
            Assert.Equal(expected, PreviewSizing.CanUsePreview(viewScale, previewScale));
        }
    }
}
