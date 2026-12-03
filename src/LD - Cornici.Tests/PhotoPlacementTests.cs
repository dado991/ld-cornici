using Xunit;

namespace LDCornici.Tests
{
    public class PhotoPlacementTests
    {
        private const double VistaL = 445;
        private const double VistaA = 618;

        [Fact]
        public void ScalaAdattata_FotoOrizzontale_CopreL_Altezza()
        {
            // 6000 x 4000 in una vista 445 x 618: conta l'altezza (618 / 4000)
            Assert.Equal(618.0 / 4000.0, PhotoPlacement.ScalaAdattata(VistaL, VistaA, 6000, 4000), 12);
        }

        [Fact]
        public void ScalaAdattata_FotoVerticale_CopreLaLarghezza()
        {
            // 4000 x 6000 in una vista 445 x 618: conta la larghezza (445 / 4000)
            Assert.Equal(445.0 / 4000.0, PhotoPlacement.ScalaAdattata(VistaL, VistaA, 4000, 6000), 12);
        }

        [Fact]
        public void FotoAdattataECentrata_HaZoomUnoESpostamentoZero()
        {
            double scala = PhotoPlacement.ScalaAdattata(VistaL, VistaA, 6000, 4000);

            PhotoPlacement p = PhotoPlacement.Registra(scala, VistaL / 2, VistaA / 2, VistaL, VistaA, 6000, 4000);

            Assert.Equal(1.0, p.ZoomRelativo, 12);
            Assert.Equal(0.0, p.SpostamentoX, 12);
            Assert.Equal(0.0, p.SpostamentoY, 12);
        }

        [Fact]
        public void StessaFoto_RegistraEApplica_DaLoStessoRisultato()
        {
            double scala = 0.35;
            double centroX = 300;
            double centroY = 250;

            PhotoPlacement p = PhotoPlacement.Registra(scala, centroX, centroY, VistaL, VistaA, 6000, 4000);
            p.Applica(VistaL, VistaA, 6000, 4000, out double s, out double cx, out double cy);

            Assert.Equal(scala, s, 12);
            Assert.Equal(centroX, cx, 9);
            Assert.Equal(centroY, cy, 9);
        }

        [Fact]
        public void FotoDiDimensioneDiversa_MantieneLoZoomRelativoAllaFotoAdattata()
        {
            // inquadratura con zoom 1,5 volte la foto adattata
            double scalaAdattata = PhotoPlacement.ScalaAdattata(VistaL, VistaA, 6000, 4000);
            PhotoPlacement p = PhotoPlacement.Registra(1.5 * scalaAdattata, VistaL / 2, VistaA / 2, VistaL, VistaA, 6000, 4000);

            // la foto successiva e' piu' piccola (3000 x 2000)
            p.Applica(VistaL, VistaA, 3000, 2000, out double s, out double cx, out double cy);

            Assert.Equal(1.5 * PhotoPlacement.ScalaAdattata(VistaL, VistaA, 3000, 2000), s, 12);
            Assert.Equal(VistaL / 2, cx, 9);
            Assert.Equal(VistaA / 2, cy, 9);
        }

        [Fact]
        public void SpostamentoViene_MantenutoInFrazioneDellaVista()
        {
            // centro spostato di un decimo della larghezza a destra e un quinto dell'altezza in alto
            PhotoPlacement p = PhotoPlacement.Registra(0.2, VistaL / 2 + VistaL / 10, VistaA / 2 - VistaA / 5, VistaL, VistaA, 6000, 4000);

            Assert.Equal(0.1, p.SpostamentoX, 12);
            Assert.Equal(-0.2, p.SpostamentoY, 12);

            // stessa inquadratura su una vista piu' piccola: lo spostamento si ridimensiona
            p.Applica(300, 400, 6000, 4000, out _, out double cx, out double cy);
            Assert.Equal(150 + 30, cx, 9);
            Assert.Equal(200 - 80, cy, 9);
        }
    }
}
