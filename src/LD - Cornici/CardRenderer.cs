using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace LDCornici
{
    /// <summary>
    /// Tutto quello che serve per disegnare la figurina. Non legge nessun controllo della finestra,
    /// cosi' il disegno e' indipendente dall'interfaccia e si puo' riusare per anteprima ed esportazione.
    /// Gli oggetti (immagini, font, matrice) appartengono alla finestra: il renderer non li libera.
    /// </summary>
    internal sealed class CardRenderState
    {
        public Color Sfondo;

        public Bitmap Cornice;
        public float RatioCornice;

        public Bitmap Giocatore;
        //copia ridotta della foto, solo per l'anteprima (puo' essere null)
        public Bitmap GiocatoreAnteprima;
        public Matrix WorldToView;
        public Point PosizioneGiocatore;

        public bool NomeAttivo;
        public bool StatisticheAttive;

        public string Nome;
        public string Squadra;
        public string DataNascita;
        public string Peso;
        public string Altezza;

        public Font FontNome;
        public Font FontStatistiche;
        public Font FontSquadra;
        public Font FontPeso;
        public Font FontAltezza;

        public Color ColoreNome;
        //bordo di tutti i testi: spessore in pixel (0 = nessun bordo)
        public float BordoNomeSpessore;
        public Color ColoreBordoNome;
        public Color ColoreStatistiche;

        //posizioni riferite al centro del testo (in alto)
        public PointF PosizioneNome;
        public PointF PosizioneDataNascita;
        public PointF PosizioneSquadra;
        public PointF PosizionePeso;
        public PointF PosizioneAltezza;

        public SizeF DimNome;
        public SizeF DimDataNascita;
        public SizeF DimSquadra;
        public SizeF DimPeso;
        public SizeF DimAltezza;
    }

    internal static class CardRenderer
    {
        //FONT IN PIXEL: la dimensione in punti viene convertita a 96 DPI fissi, cosi' il testo ha la stessa
        //dimensione rispetto alla cornice qualunque sia la scala di Windows (100%, 125%, 150%...)
        public static Font FontPx(Font f)
        {
            return new Font(f.FontFamily, f.SizeInPoints * 96.0f / 72.0f, f.Style, GraphicsUnit.Pixel);
        }

        /// <param name="preview">true per l'anteprima nella finestra, false per l'esportazione.</param>
        /// <param name="areaDisegno">dimensione dell'area da riempire con lo sfondo.</param>
        /// <param name="startMatrix">trasformazione iniziale (identita' per l'anteprima, scala per l'esportazione).</param>
        public static void Paint(Graphics g, CardRenderState s, bool preview, Size areaDisegno, Matrix startMatrix)
        {
            g.Transform = startMatrix;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (preview)
            {
                //anteprima: disegno veloce
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            }
            else
            {
                //esportazione per la stampa: riduzione della foto di qualita' e testo con sfumatura a grigi
                //(il ClearType lascia bordi colorati su un'immagine con zone trasparenti).
                //AntiAliasGridFit ha le stesse misure del ClearTypeGridFit usato per posizionare i testi.
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            }

            //colore di sfondo
            using (SolidBrush sfondo = new SolidBrush(s.Sfondo))
                g.FillRectangle(sfondo, new Rectangle(-1, -1, areaDisegno.Width + 2, areaDisegno.Height + 2));

            //se non c'è ne un sfondo, ne una cornice e è un evento di disegno della finestra
            if (preview && s.Cornice == null && s.Giocatore == null)
            {
                using (Font fontMessaggio = new Font("Arial", 20))
                using (SolidBrush coloreMessaggio = new SolidBrush(ColorInstrument.ContrastColor(s.Sfondo)))
                    g.DrawString("Aggiungere una foto e una cornice", fontMessaggio, coloreMessaggio, new PointF(0f, 0f));
            }

            //se c'è uno sfondo la disegno
            if (s.Giocatore != null)
            {
                using (Matrix m = startMatrix.Clone())
                {
                    m.Multiply(s.WorldToView);

                    g.Transform = m;

                    if (UsaCopiaRidotta(s, preview))
                    {
                        //la copia ridotta occupa lo stesso spazio della foto originale
                        Rectangle destinazione = new Rectangle(s.PosizioneGiocatore, s.Giocatore.Size);
                        g.DrawImage(s.GiocatoreAnteprima, destinazione, 0, 0, s.GiocatoreAnteprima.Width, s.GiocatoreAnteprima.Height, GraphicsUnit.Pixel);
                    }
                    else
                    {
                        g.DrawImage(s.Giocatore, s.PosizioneGiocatore);
                    }
                }
            }

            //se c'è una cornice la disegno
            if (s.Cornice != null)
            {
                g.Transform = startMatrix;
                g.ScaleTransform(s.RatioCornice, s.RatioCornice);
                g.DrawImage(s.Cornice, new Point(0, 0));
            }

            g.Transform = startMatrix;

            //se devo scrivere il nome del giocatore
            if (s.NomeAttivo)
                DisegnaTesto(g, s.Nome, s.FontNome, s.ColoreNome, s.PosizioneNome, s.BordoNomeSpessore, s.ColoreBordoNome);

            //se devo scrivere le statistiche del giocatore
            if (s.StatisticheAttive)
            {
                DisegnaTesto(g, s.DataNascita, s.FontStatistiche, s.ColoreStatistiche, s.PosizioneDataNascita, s.BordoNomeSpessore, s.ColoreBordoNome);
                DisegnaTesto(g, s.Squadra, s.FontSquadra, s.ColoreStatistiche, s.PosizioneSquadra, s.BordoNomeSpessore, s.ColoreBordoNome);
                DisegnaTesto(g, s.Peso, s.FontPeso, s.ColoreStatistiche, s.PosizionePeso, s.BordoNomeSpessore, s.ColoreBordoNome);
                DisegnaTesto(g, s.Altezza, s.FontAltezza, s.ColoreStatistiche, s.PosizioneAltezza, s.BordoNomeSpessore, s.ColoreBordoNome);
            }
        }

        //solo l'anteprima usa la copia ridotta, e solo finche' la foto non e' mostrata piu' grande della copia
        private static bool UsaCopiaRidotta(CardRenderState s, bool preview)
        {
            if (!preview || s.GiocatoreAnteprima == null)
                return false;

            float[] m = s.WorldToView.Elements;
            double viewScale = PreviewSizing.ViewScale(m[0], m[1]);
            double previewScale = (double)s.GiocatoreAnteprima.Width / s.Giocatore.Width;
            return PreviewSizing.CanUsePreview(viewScale, previewScale);
        }

        //la posizione e' il centro del testo, in orizzontale e in verticale; il testo e' allineato al centro
        //se spessoreBordo e' maggiore di zero il testo ha un contorno esterno di quello spessore (in pixel) e del colore indicato
        private static void DisegnaTesto(Graphics g, string testo, Font font, Color colore, PointF posizione, float spessoreBordo = 0f, Color coloreBordo = default(Color))
        {
            //se il nome del file non ha il formato giusto il testo di errore resta nella casella ma non va sulla foto
            if (testo == FileNameParser.FormatError)
                return;
            using (Font fp = FontPx(font))
            using (SolidBrush br = new SolidBrush(colore))
            using (StringFormat sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                if (spessoreBordo > 0f && !string.IsNullOrEmpty(testo))
                {
                    DisegnaTestoConBordo(g, testo, fp, br, posizione, sf, spessoreBordo, coloreBordo);
                    return;
                }
                g.DrawString(testo, fp, br, posizione, sf);
            }
        }

        //il contorno e' una linea centrata sul bordo delle lettere: disegnata con spessore doppio e poi coperta dal riempimento,
        //resta visibile solo la parte esterna, larga esattamente spessoreBordo
        private static void DisegnaTestoConBordo(Graphics g, string testo, Font fp, Brush riempimento, PointF posizione, StringFormat sf, float spessoreBordo, Color coloreBordo)
        {
            //rettangolo molto grande centrato sulla posizione: con allineamento al centro il testo resta centrato sul punto
            RectangleF area = new RectangleF(posizione.X - 5000f, posizione.Y - 5000f, 10000f, 10000f);
            using (GraphicsPath path = new GraphicsPath())
            using (Pen penna = new Pen(coloreBordo, spessoreBordo * 2f))
            {
                path.AddString(testo, fp.FontFamily, (int)fp.Style, fp.Size, area, sf);
                penna.LineJoin = LineJoin.Round;
                g.DrawPath(penna, path);
                g.FillPath(riempimento, path);
            }
        }
    }
}
