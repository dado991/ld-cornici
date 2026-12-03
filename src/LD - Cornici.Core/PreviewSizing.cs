using System;

namespace LDCornici
{
    /// <summary>
    /// Regole per l'immagine ridotta usata nell'anteprima. Durante lo spostamento e lo zoom
    /// si disegna una copia piu' piccola della foto, molto piu' veloce da ridisegnare;
    /// l'esportazione usa sempre la foto originale.
    /// </summary>
    public static class PreviewSizing
    {
        /// <summary>Lato maggiore, in pixel, dell'immagine ridotta (una foto 6000 x 4000 diventa 3000 x 2000).</summary>
        public const int MaxLongEdge = 3000;

        /// <summary>True se la foto e' abbastanza grande da meritare una copia ridotta.</summary>
        public static bool NeedsPreview(int width, int height)
        {
            return Math.Max(width, height) > MaxLongEdge;
        }

        /// <summary>Dimensioni dell'immagine ridotta, con le stesse proporzioni della foto.</summary>
        public static void PreviewSize(int width, int height, out int previewWidth, out int previewHeight)
        {
            if (!NeedsPreview(width, height))
            {
                previewWidth = width;
                previewHeight = height;
                return;
            }

            double scale = (double)MaxLongEdge / Math.Max(width, height);
            previewWidth = Math.Max(1, (int)Math.Round(width * scale));
            previewHeight = Math.Max(1, (int)Math.Round(height * scale));
        }

        /// <summary>
        /// Pixel dell'anteprima per ogni pixel della foto originale, dato che
        /// la matrice mondo-vista contiene rotazione e zoom uniforme.
        /// </summary>
        public static double ViewScale(double m11, double m12)
        {
            return Math.Sqrt(m11 * m11 + m12 * m12);
        }

        /// <summary>
        /// La copia ridotta si puo' usare finche' non viene ingrandita: se la foto e' mostrata
        /// piu' grande della copia, serve l'originale per restare nitidi.
        /// </summary>
        public static bool CanUsePreview(double viewScale, double previewScale)
        {
            return viewScale <= previewScale;
        }
    }
}
