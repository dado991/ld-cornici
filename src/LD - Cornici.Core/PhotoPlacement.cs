using System;

namespace LDCornici
{
    /// <summary>
    /// Posizione e zoom della foto rispetto all'anteprima, indipendenti dalla foto e dalla sua dimensione.
    /// Serve per passare alla foto successiva mantenendo la stessa inquadratura.
    /// </summary>
    public struct PhotoPlacement
    {
        /// <summary>Zoom rispetto alla foto "adattata" alla cornice (1 = foto adattata).</summary>
        public double ZoomRelativo;

        /// <summary>Spostamento del centro della foto rispetto al centro dell'anteprima, in frazioni della larghezza dell'anteprima.</summary>
        public double SpostamentoX;

        /// <summary>Spostamento del centro della foto rispetto al centro dell'anteprima, in frazioni dell'altezza dell'anteprima.</summary>
        public double SpostamentoY;

        /// <summary>
        /// Scala (pixel dell'anteprima per pixel della foto) che fa coprire tutta l'anteprima alla foto.
        /// </summary>
        public static double ScalaAdattata(double vistaLarghezza, double vistaAltezza, double fotoLarghezza, double fotoAltezza)
        {
            return Math.Max(vistaLarghezza / fotoLarghezza, vistaAltezza / fotoAltezza);
        }

        /// <summary>
        /// Registra l'inquadratura attuale: <paramref name="scala"/> e centro della foto (<paramref name="centroX"/>,
        /// <paramref name="centroY"/>) sono in pixel dell'anteprima.
        /// </summary>
        public static PhotoPlacement Registra(double scala, double centroX, double centroY,
            double vistaLarghezza, double vistaAltezza, double fotoLarghezza, double fotoAltezza)
        {
            double adattata = ScalaAdattata(vistaLarghezza, vistaAltezza, fotoLarghezza, fotoAltezza);
            return new PhotoPlacement
            {
                ZoomRelativo = scala / adattata,
                SpostamentoX = (centroX - vistaLarghezza / 2.0) / vistaLarghezza,
                SpostamentoY = (centroY - vistaAltezza / 2.0) / vistaAltezza
            };
        }

        /// <summary>
        /// Calcola scala e centro (in pixel dell'anteprima) che danno la stessa inquadratura a una nuova foto.
        /// </summary>
        public void Applica(double vistaLarghezza, double vistaAltezza, double fotoLarghezza, double fotoAltezza,
            out double scala, out double centroX, out double centroY)
        {
            scala = ZoomRelativo * ScalaAdattata(vistaLarghezza, vistaAltezza, fotoLarghezza, fotoAltezza);
            centroX = vistaLarghezza / 2.0 + SpostamentoX * vistaLarghezza;
            centroY = vistaAltezza / 2.0 + SpostamentoY * vistaAltezza;
        }
    }
}
