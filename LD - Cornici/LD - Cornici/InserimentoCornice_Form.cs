using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LDCornici
{
    public partial class InserimentoCornice_Form : Form
    {
        private string pathCornice;
        private string pathGiocatore;
        private Bitmap Cornice;
        private Bitmap Giocatore;
        private Color coloreSfondo = Color.FromArgb(0,Color.White);
        private float ratioCornice = 1.0f;
        private float ratioEsportazione = 1.0f;
        private Size dimensioneEsportazione = new Size();
        private Timer t;

        public InserimentoCornice_Form()
        {
            InitializeComponent();

            this.Text += " - v." + Application.ProductVersion;

            Cornice = null;
            Giocatore = null;
            pathCornice = "";
            pathGiocatore = "";

            ToolTip tp = new ToolTip();
            tp.SetToolTip(BTN_FileCornice, "Selezione il file da usare come cornice");
            tp.SetToolTip(BTN_FileGiocatore, "Seleziona il file con la foto del giocatore");
            tp.SetToolTip(BTN_Antiorario, "Ruota la foto del giocatore in senso antiorario");
            tp.SetToolTip(BTN_Orario, "Ruota la foto del giocatore in senso orario");
            tp.SetToolTip(BTN_ZoomIN, "Avvicina la foto del giocatore");
            tp.SetToolTip(BTN_ZoomOut, "Allontana la foto del giocatore");
            tp.SetToolTip(BTN_Reset, "Azzera tutte le impostazioni di rotazione, zoom e posizione");
            tp.SetToolTip(BTN_Esporta, "Esporta il file immagine così composto");
            tp.SetToolTip(BTN_ColoreSfondo, "Inserisce un colore di sfondo");
            tp.SetToolTip(BTN_CancellaSfondo, "Toglie il colore di sfondo");
        }

        private void BTN_FileCornice_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.CheckFileExists = true;
                ofd.CheckPathExists = true;
                ofd.Multiselect = false;
                ofd.Filter = "file immagine|*.png; *.gif;";

                if(ofd.ShowDialog() == DialogResult.OK)
                {
                    pathCornice = ofd.FileName;
                    TBX_FileCornice.Text = ofd.FileName;
                    loadCornice();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace, "Errore [BTN_FileCornice_Click]", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BTN_FileSfondo_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.CheckFileExists = true;
                ofd.CheckPathExists = true;
                ofd.Multiselect = false;
                ofd.Filter = "file immagine|*.jpg; *.jpeg; *.png; *.gif; *.tiff;";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    pathGiocatore = ofd.FileName;
                    TBX_FileGiocatore.Text = ofd.FileName;
                    reset();
                    loadSfondo();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace, "Errore [BTN_FileSfondo_Click]", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void loadCornice()
        {
            try
            {
                Cornice = (Bitmap)Bitmap.FromFile(pathCornice);
                Cornice.SetResolution(96.0f, 96.0f);

                ratioCornice = (Convert.ToSingle(PictBox.Height) / Convert.ToSingle(Cornice.Height));

                //proporzione senza considerare i dpi
                double ratioVista = (Convert.ToDouble(PictBox.Height) / Convert.ToDouble(Cornice.Height));

                //adatto la form alla cornice
                int deltaX = Convert.ToInt32(PictBox.Width - Cornice.Width * ratioVista);
                PictBox.Width = Convert.ToInt32(Cornice.Width * ratioVista);

                this.Width -= deltaX;

                CalcoloDimensioniEsportazione();

                //aggiorno la picturebox
                PictBox.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace, "Errore [loadCornice]", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void loadSfondo()
        {
            try
            {
                Giocatore = (Bitmap)Bitmap.FromFile(pathGiocatore);
                Giocatore.SetResolution(96.0f, 96.0f);

                //aggiorno la picturebox
                PictBox.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace, "Errore [loadCornice]", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //GESTIONE FINESTRA DI DISEGNO

        private Matrix w2v = new Matrix();
        private Matrix v2w = new Matrix();
        private Point posizioneGiocatore = new Point(0, 0);
        private Point mousePosition = new Point();
        private bool mouseDown = false;

        private const float zoomRatio = 1.1f;
        private const float rotationRatio = 1.0f;

        private void PictBox_Paint(object sender, PaintEventArgs e)
        {
            paint(e.Graphics, true, PictBox.Size, new Matrix());
        }

        private void paint(Graphics g, bool paintEvent, Size areaDisegno, Matrix startMatrix)
        {
            g.Transform = startMatrix;
            GraphicsState s = g.Save();            
            g.SmoothingMode = SmoothingMode.AntiAlias;

            //colore di sfondo
            g.FillRectangle(new SolidBrush(coloreSfondo), new Rectangle(0, 0, areaDisegno.Width, areaDisegno.Height));

            //se non c'è ne un sfondo, ne una cornice e è un evento di disegno della finestra
            if (paintEvent && Cornice == null && Giocatore == null)
            {
                g.DrawString("Aggiungere una foto e una cornice", new Font("Arial", 20), Brushes.Black, new PointF(0f, 0f));
            }

            //se c'è uno sfondo la disegno
            if (Giocatore != null)
            {
                Matrix m = g.Transform.Clone();
                m.Multiply(w2v);

                g.Transform = m;

                g.DrawImage(Giocatore, posizioneGiocatore);

                g.Restore(s);
            }

            //se c'è una cornice la disegno
            if (Cornice != null)
            {
                g.ScaleTransform(Convert.ToSingle(ratioCornice), Convert.ToSingle(ratioCornice));
                g.DrawImage(Cornice, new Point(0, 0));
                g.Restore(s);
            }           
        }

        private void PictBox_MouseDown(object sender, MouseEventArgs e)
        {
            mouseDown = true;

            Point p = transformPoint(v2w,e.Location);

            mousePosition.X = p.X - posizioneGiocatore.X;
            mousePosition.Y = p.Y - posizioneGiocatore.Y;
        }

        private void PictBox_MouseUp(object sender, MouseEventArgs e)
        {
            mouseDown = false;
        }

        private void PictBox_MouseMove(object sender, MouseEventArgs e)
        {
            if(mouseDown)
            {
                Point p = transformPoint(v2w, e.Location);

                posizioneGiocatore.X = p.X - mousePosition.X;
                posizioneGiocatore.Y = p.Y - mousePosition.Y;
                PictBox.Invalidate();
            }
        }

        //GESTIONE PULSANTI ZOOM E ROTAZIONE

        private void BTN_ZoomOut_MouseDown(object sender, MouseEventArgs e)
        {
            startTimer(() => {
                //centro del box immagine
                PointF p = new PointF(PictBox.Width / 2, PictBox.Height / 2);

                PointF p1 = transformPoint(v2w, p);

                //zoom
                v2w.Scale(zoomRatio, zoomRatio);
                w2v.Scale(1.0f / zoomRatio, 1.0f / zoomRatio, MatrixOrder.Append);

                PointF p2 = transformPoint(v2w, p);

                float deltaX = p1.X - p2.X;
                float deltaY = p1.Y - p2.Y;

                //v2w.Translate(deltaX, deltaY);
                //w2v.Translate(-deltaX, -deltaY, MatrixOrder.Append);

                PictBox.Invalidate();       
            }); 
        }

        private void BTN_ZoomOut_MouseUp(object sender, MouseEventArgs e)
        {
            stopTimer();
        }

        private void BTN_ZoomIN_MouseDown(object sender, MouseEventArgs e)
        {
            startTimer(() => {
                //centro del box immagine
                PointF p = new PointF(PictBox.Width / 2, PictBox.Height / 2);

                PointF p1 = transformPoint(v2w, p);

                //zoom
                v2w.Scale(1.0f / zoomRatio, 1.0f / zoomRatio);
                w2v.Scale(zoomRatio, zoomRatio, MatrixOrder.Append);

                PointF p2 = transformPoint(v2w, p);

                float deltaX = p1.X - p2.X;
                float deltaY = p1.Y - p2.Y;

                //v2w.Translate(deltaX, deltaY);
                //w2v.Translate(-deltaX, -deltaY, MatrixOrder.Append);

                PictBox.Invalidate();
            }); 
        }

        private void BTN_ZoomIN_MouseUp(object sender, MouseEventArgs e)
        {
            stopTimer();
        }

        private void BTN_Orario_MouseDown(object sender, MouseEventArgs e)
        {
            startTimer(() => {
                w2v.Translate(posizioneGiocatore.X + Giocatore.Width / 2, posizioneGiocatore.Y + Giocatore.Height / 2);
                w2v.Rotate(rotationRatio);
                w2v.Translate(-(posizioneGiocatore.X + Giocatore.Width / 2), -(posizioneGiocatore.Y + Giocatore.Height / 2));
                PictBox.Invalidate();
            });            
        }

        private void BTN_Orario_MouseUp(object sender, MouseEventArgs e)
        {
            stopTimer();
        }

        private void BTN_Antiorario_MouseDown(object sender, MouseEventArgs e)
        {
            startTimer(() => {
                w2v.Translate(posizioneGiocatore.X + Giocatore.Width / 2, posizioneGiocatore.Y + Giocatore.Height / 2);
                w2v.Rotate(-rotationRatio);
                w2v.Translate(-(posizioneGiocatore.X + Giocatore.Width / 2), -(posizioneGiocatore.Y + Giocatore.Height / 2));
                PictBox.Invalidate();
            });
        }

        private void BTN_Antiorario_MouseUp(object sender, MouseEventArgs e)
        {
            stopTimer();
        }

        private Point transformPoint(Matrix m, Point pt)
        {
            Point[] p = new Point[] { new Point(pt.X, pt.Y) };
            v2w.TransformPoints(p);
            return p[0];
        }

        private PointF transformPoint(Matrix m, PointF pt)
        {
            PointF[] p = new PointF[] { new PointF(pt.X, pt.Y) };
            v2w.TransformPoints(p);
            return p[0];
        }

        private void BTN_CancellaSfondo_Click(object sender, EventArgs e)
        {
            coloreSfondo = Color.FromArgb(0,Color.White);
            PictBox.Invalidate();
        }

        private void BTN_ColoreSfondo_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();
            if(cd.ShowDialog() == DialogResult.OK)
            {
                BTN_ColoreSfondo.BackColor = cd.Color;
                BTN_ColoreSfondo.ForeColor = ColorInstrument.ContrastColor(cd.Color);
                coloreSfondo = cd.Color;
                PictBox.Invalidate();
            }
        }

        private void BTN_Reset_Click(object sender, EventArgs e)
        {
            reset();
        }

        private void reset()
        {
            w2v = new Matrix();
            v2w = new Matrix();
            posizioneGiocatore = new Point(0, 0);
            PictBox.Invalidate();
        }

        private void BTN_Esporta_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog sfd = new SaveFileDialog();

                sfd.AddExtension = true;
                sfd.DefaultExt = "png";
                sfd.OverwritePrompt = true;
                sfd.Filter = "PNG (*.png)|*.png|JPEG (*.jpg)|*.jpg|BMP (*.bmp)|*.bmp";
               
                if(sfd.ShowDialog() == DialogResult.OK)
                {
                    Bitmap bmp = new Bitmap(dimensioneEsportazione.Width, dimensioneEsportazione.Height);
                    bmp.SetResolution(96.0f, 96.0f);
                    Graphics g = Graphics.FromImage(bmp);

                    Matrix m = new Matrix();
                    m.Scale(ratioEsportazione / ratioCornice,ratioEsportazione / ratioCornice);

                    paint(g, false, dimensioneEsportazione, m);

                    switch(sfd.FilterIndex)
                    {
                        case 1: bmp.Save(sfd.FileName, ImageFormat.Png);
                            break;
                        case 2: bmp.Save(sfd.FileName, ImageFormat.Jpeg);
                            break;
                        case 3: bmp.Save(sfd.FileName, ImageFormat.Bmp);
                            break;
                        default: bmp.Save(sfd.FileName, ImageFormat.Png);
                            break;
                    }                    
                }                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace, "Errore [BTN_Esporta_Click]", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void NUD_PercentualeEsportazione_ValueChanged(object sender, EventArgs e)
        {
            CalcoloDimensioniEsportazione();
        }

        private void CalcoloDimensioniEsportazione()
        {
            if(Cornice != null)
            {
                ratioEsportazione = (Convert.ToSingle(NUD_PercentualeEsportazione.Value) / 100.0f);
                dimensioneEsportazione = new Size(Convert.ToInt32(Convert.ToSingle(Cornice.Width) * ratioEsportazione), Convert.ToInt32(Convert.ToSingle(Cornice.Height) * ratioEsportazione));
                LBL_Altezza.Text = "Altezza: " + dimensioneEsportazione.Height;
                LBL_Larghezza.Text = "Larghezza: " + dimensioneEsportazione.Width;
            }
            else
            {
                LBL_Altezza.Text = "Altezza:";
                LBL_Larghezza.Text = "Larghezza:";
            }
        }

        private void startTimer(Action my_tick)
        {
            t = new Timer();
            t.Interval = 50;
            t.Tick += (s, e) => my_tick();
            t.Start();
            //ESEGUO IL TICK SUBITO LA PRIMA VOLTA
            my_tick();
        }

        private void stopTimer()
        {
            t.Stop();
        }
    }

    class ColorInstrument
    {

        static public Color ContrastColor(Color color)
        {
            int d = 0;

            // Counting the perceptive luminance - human eye favors green color... 
            double a = 1 - (0.299 * color.R + 0.587 * color.G + 0.114 * color.B) / 255;

            if (a < 0.5)
                d = 0; // bright colors - black font
            else
                d = 255; // dark colors - white font

            return Color.FromArgb(d, d, d);
        }
    }
}
