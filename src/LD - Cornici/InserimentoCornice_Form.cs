using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.IO;
using System.Drawing.Text;
using System.Text.RegularExpressions;

namespace LDCornici
{
    public partial class InserimentoCornice_Form : Form
    {
        private string pathCornice;
        private string pathGiocatore;
        private string[] elencoPathGiocatori = new string[0];
        private int selectedGiocatore;
        private Bitmap Cornice;
        private Bitmap Giocatore;
        private Color coloreSfondo;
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

            CBX_FormatoEsportazioneBatch.SelectedIndex = 0;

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
            tp.SetToolTip(BTN_CancellaSfondo, "Ripristina lo sfondo bianco");
            tp.SetToolTip(BTN_ColoreNome, "Scegli il colore del nome del giocatore");
            tp.SetToolTip(BTN_FontNome, "Scegli il font del nome del giocatore");
            tp.SetToolTip(BTN_MoveNome, "Abilita la modalità di spostamento del nome, disabilitarla per muovere la foto del giocatore");
            tp.SetToolTip(NUD_PercentualeEsportazione, "Specifica la dimensione di esportazione in percentuale sulla dimensione della cornice di partenza");
            tp.SetToolTip(BTN_Avanti, "Passa alla prossima foto senza salvare");
            tp.SetToolTip(BTN_SalvaEAvanti, "Salva la foto corrente e passa alla successiva");
            tp.SetToolTip(TBX_Peso, "Peso del giocatore");
            tp.SetToolTip(TBX_Altezza, "Altezza del giocatore");
            tp.SetToolTip(TBX_Squadra, "Squadra del giocatore");
            tp.SetToolTip(TBX_DataNascita, "Data di nascita del giocatore");

            posizioneDataNascita = new PointF(Properties.Settings.Default.PosizioneDataNascitaX, Properties.Settings.Default.PosizioneDataNascitaY);
            posizionePeso = new PointF(Properties.Settings.Default.PosizionePesoX, Properties.Settings.Default.PosizionePesoY);
            posizioneAltezza = new PointF(Properties.Settings.Default.PosizioneAltezzaX, Properties.Settings.Default.PosizioneAltezzaY);
            posizioneSquadra = new PointF(Properties.Settings.Default.PosizioneSquadraX, Properties.Settings.Default.PosizioneSquadraY);
            posizioneNome = new PointF(Properties.Settings.Default.PosizioneNomeX, Properties.Settings.Default.PosizioneNomeY);
            fontNome = Properties.Settings.Default.FontNome;
            fontStatistiche = Properties.Settings.Default.FontStatistiche;
            fontPeso = Properties.Settings.Default.FontPeso;
            fontAltezza = Properties.Settings.Default.FontAltezza;
            fontSquadra = Properties.Settings.Default.FontSquadra;
            coloreNome = Properties.Settings.Default.ColoreNome;
            coloreStatistiche = Properties.Settings.Default.ColoreStatistiche;
            if(Properties.Settings.Default.PrimaConfigurazione)
            {
                coloreSfondo = Color.White;
                Properties.Settings.Default.ColoreSfondo = Color.White;
                Properties.Settings.Default.PrimaConfigurazione = false;
                Properties.Settings.Default.Save();
            }
            else
                coloreSfondo = Properties.Settings.Default.ColoreSfondo;

            //lo sfondo e' sempre un colore pieno: dove la foto non copre la cornice l'esportazione e' bianca
            //(PNG compreso). Un colore trasparente salvato da una versione precedente diventa bianco.
            if (coloreSfondo.A == 0)
                coloreSfondo = Color.White;
        }

        //CARICAMENTO CORNICE E GIOCATORE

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

        private void BTN_FileGiocatore_Click(object sender, EventArgs e)
        {
            if (RDB_Singola.Checked)
            {
                try
                {
                    OpenFileDialog ofd = new OpenFileDialog();
                    ofd.CheckFileExists = true;
                    ofd.CheckPathExists = true;
                    ofd.Multiselect = false;
                    ofd.Title = "Seleziona la foto del giocatore";
                    ofd.Filter = "file immagine|*.jpg; *.jpeg; *.png; *.gif; *.tiff;";

                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        pathGiocatore = ofd.FileName;
                        TBX_FileGiocatore.Text = ofd.FileName;
                        loadGiocatore(ofd.FileName);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace, "Errore [BTN_FileSfondo_Click]", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            
            if(RDB_Cartella.Checked)
            {
                try
                {
                    OpenFileDialog ofd = new OpenFileDialog();
                    ofd.CheckFileExists = true;
                    ofd.CheckPathExists = true;
                    ofd.Multiselect = true;
                    ofd.Title = "Seleziona più foto dei giocatori";
                    ofd.Filter = "file immagine|*.jpg; *.jpeg; *.png; *.gif; *.tiff;";

                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        elencoPathGiocatori = ofd.FileNames;
                        if (elencoPathGiocatori.Length > 0)
                        {
                            selectedGiocatore = 0;
                            TBX_FileGiocatore.Text = elencoPathGiocatori[0];
                            loadGiocatore(elencoPathGiocatori[0]);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace, "Errore [BTN_FileSfondo_Click]", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void loadCornice()
        {
            try
            {
                //carico la cornice in memoria, cosi' il file non resta bloccato, e libero quella precedente
                Bitmap nuovaCornice = ImageFiles.Load(pathCornice, false);
                using (Graphics g = this.CreateGraphics())
                    nuovaCornice.SetResolution(g.DpiX, g.DpiY);
                if (Cornice != null)
                    Cornice.Dispose();
                Cornice = nuovaCornice;

                ratioCornice = (Convert.ToSingle(PictBox.Height) / Convert.ToSingle(Cornice.Height));

                //proporzione senza considerare i dpi
                double ratioVista = (Convert.ToDouble(PictBox.Height) / Convert.ToDouble(Cornice.Height));

                //adatto la form alla cornice
                int deltaX = Convert.ToInt32(PictBox.Width - Cornice.Width * ratioVista);
                PictBox.Width = Convert.ToInt32(Cornice.Width * ratioVista);

                this.Width -= deltaX;

                CalcoloDimensioniEsportazione();

                GBX_Giocatore.Enabled = true;

                //aggiorno la picturebox
                PictBox.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace, "Errore [loadCornice]", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void loadGiocatore(string path)
        {
            try
            {             
                //carico la foto in memoria (con l'orientamento EXIF), cosi' il file non resta bloccato, e libero quella precedente
                Bitmap nuovoGiocatore = ImageFiles.Load(path, true);
                using (Graphics g = this.CreateGraphics())
                    nuovoGiocatore.SetResolution(g.DpiX, g.DpiY);
                if (Giocatore != null)
                    Giocatore.Dispose();
                Giocatore = nuovoGiocatore;

                pathGiocatore = path;

                //estraggo il nome del file
                TBX_NomeGiocatore.Text = calculateNomeGiocatore(pathGiocatore);
                TBX_Altezza.Text = calculateAltezza(pathGiocatore);
                TBX_Peso.Text = calculatePeso(pathGiocatore);
                TBX_DataNascita.Text = calculateDataNascita(pathGiocatore);
                TBX_Squadra.Text = calculateSquadra(pathGiocatore);

                //imposto la posizione e lo zoom del giocatore per farlo stare perfettamente nel riquadro
                resetPosizioneGiocatore();

                //aggiorno la picturebox
                PictBox.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace, "Errore [loadGiocatore]", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void centraGiocatore()
        {
            if (Giocatore != null)
            {
                float ratioX =  Convert.ToSingle(PictBox.Width) / Convert.ToSingle(Giocatore.Width);
                float ratioY = Convert.ToSingle(PictBox.Height) / Convert.ToSingle(Giocatore.Height);
                //scelgo il maggiore
                float finalRatio = Math.Max(ratioX, ratioY);

                //imposto le matrici di trasformazione con lo zoom appropriato            
                v2w.Scale(1.0f / finalRatio, 1.0f / finalRatio);
                w2v.Scale(finalRatio, finalRatio, MatrixOrder.Append);

                //sposto il giocatore nel centro
                PointF pt = new PointF(PictBox.Width, PictBox.Height);
                pt = transformPoint(v2w, pt);

                posizioneGiocatore = new Point(Convert.ToInt32((pt.X - Convert.ToSingle(Giocatore.Width)) / 2.0f), Convert.ToInt32((pt.Y - Convert.ToSingle(Giocatore.Height)) / 2.0f));
            }
        }

        //FONT IN PIXEL: la dimensione in punti viene convertita a 96 DPI fissi, cosi' il testo ha la stessa
        //dimensione rispetto alla cornice qualunque sia la scala di Windows (100%, 125%, 150%...)
        private static Font FontPx(Font f)
        {
            return new Font(f.FontFamily, f.SizeInPoints * 96.0f / 72.0f, f.Style, GraphicsUnit.Pixel);
        }

        //GESTIONE FINESTRA DI DISEGNO

        private Matrix w2v = new Matrix();
        private Matrix v2w = new Matrix();
        private Point posizioneGiocatore = new Point(0, 0);
        private Point mousePosition = new Point();
        private bool mouseDown = false;
        private tipoMovimentoMouse tipoSpostamento = tipoMovimentoMouse.SpostaGiocatore;

        private const float zoomRatio = 1.1f;
        private const float rotationRatio = 1.0f;

        private void PictBox_Paint(object sender, PaintEventArgs e)
        {
            paint(e.Graphics, true, PictBox.Size, new Matrix());
        }

        private void paint(Graphics g, bool paintEvent, Size areaDisegno, Matrix startMatrix)
        {
            g.Transform = startMatrix;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (paintEvent)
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
            using (SolidBrush sfondo = new SolidBrush(coloreSfondo))
                g.FillRectangle(sfondo, new Rectangle(-1, -1, areaDisegno.Width + 2, areaDisegno.Height + 2));

            //se non c'è ne un sfondo, ne una cornice e è un evento di disegno della finestra
            if (paintEvent && Cornice == null && Giocatore == null)
            {
                using (Font fontMessaggio = new Font("Arial", 20))
                using (SolidBrush coloreMessaggio = new SolidBrush(ColorInstrument.ContrastColor(coloreSfondo)))
                    g.DrawString("Aggiungere una foto e una cornice", fontMessaggio, coloreMessaggio, new PointF(0f, 0f));
            }

            //se c'è uno sfondo la disegno
            if (Giocatore != null)
            {
                using (Matrix m = startMatrix.Clone())
                {
                    m.Multiply(w2v);

                    g.Transform = m;

                    g.DrawImage(Giocatore, posizioneGiocatore);
                }
            }

            //se c'è una cornice la disegno
            if (Cornice != null)
            {
                g.Transform = startMatrix;
                g.ScaleTransform(Convert.ToSingle(ratioCornice), Convert.ToSingle(ratioCornice));
                g.DrawImage(Cornice, new Point(0, 0));
            }           
 
            //se devo scrivere il nome del giocatore
            if(CBX_NomeGiocatore.Checked)
            {
                g.Transform = startMatrix;
                //calcolo la posizione in alto a sinistra del testo, la variabile posizioneNome è riferita al centro del testo                
                PointF p = new PointF(posizioneNome.X - dimNome.Width / 2.0f, posizioneNome.Y);
                using (Font fp = FontPx(fontNome))
                using (SolidBrush br = new SolidBrush(coloreNome))
                    g.DrawString(TBX_NomeGiocatore.Text, fp, br, p);
            }

            //se devo scrivere le statistiche del giocatore
            if(CBX_Statistiche.Checked)
            {
                //DATA DI NASCITA
                g.Transform = startMatrix;
                //ruoto la matrice per scrivere in verticale
                //g.TranslateTransform(posizioneStatistiche.X, posizioneStatistiche.Y );
                //g.RotateTransform(-90);
                //g.TranslateTransform(-posizioneStatistiche.X, -posizioneStatistiche.Y);
                //calcolo la posizione in alto a sinistra del testo, la variabile posizioneNome è riferita al centro del testo                
                PointF pst = new PointF(posizioneDataNascita.X - dimDataNascita.Width / 2.0f, posizioneDataNascita.Y);
                using (Font fp = FontPx(fontStatistiche))
                using (SolidBrush br = new SolidBrush(coloreStatistiche))
                    g.DrawString(TBX_DataNascita.Text, fp, br, pst);

                //SQUADRA
                g.Transform = startMatrix;
                //ruoto la matrice per scrivere in verticale
                //g.TranslateTransform(posizioneSquadra.X, posizioneSquadra.Y);
                //g.RotateTransform(-90);
                //g.TranslateTransform(-posizioneSquadra.X, -posizioneSquadra.Y);
                //calcolo la posizione in alto a sinistra del testo, la variabile posizioneNome è riferita al centro del testo                
                PointF psq = new PointF(posizioneSquadra.X - dimSquadra.Width / 2.0f, posizioneSquadra.Y);
                using (Font fp = FontPx(fontSquadra))
                using (SolidBrush br = new SolidBrush(coloreStatistiche))
                    g.DrawString(TBX_Squadra.Text, fp, br, psq);

                //PESO
                g.Transform = startMatrix;          
                PointF pps = new PointF(posizionePeso.X - dimPeso.Width / 2.0f, posizionePeso.Y);
                using (Font fp = FontPx(fontPeso))
                using (SolidBrush br = new SolidBrush(coloreStatistiche))
                    g.DrawString(TBX_Peso.Text, fp, br, pps);

                //ALTEZZA
                g.Transform = startMatrix;           
                PointF pal = new PointF(posizioneAltezza.X - dimAltezza.Width / 2.0f, posizioneAltezza.Y);
                using (Font fp = FontPx(fontAltezza))
                using (SolidBrush br = new SolidBrush(coloreStatistiche))
                    g.DrawString(TBX_Altezza.Text, fp, br, pal);
            }
        }

        //SPOSTAMENTO GIOCATORE O NOME

        private void PictBox_MouseDown(object sender, MouseEventArgs e)
        {
            Point p;
            Rectangle r;
            switch (tipoSpostamento)
            {
                case tipoMovimentoMouse.SpostaGiocatore:
                        mouseDown = true;
                        mousePosition = transformPoint(v2w, e.Location);
                    break;

                case tipoMovimentoMouse.SpostaNome:
                        //hit test del nome
                        p = e.Location;
                        r = new Rectangle(new Point(Convert.ToInt32(posizioneNome.X - dimNome.Width / 2.0f), Convert.ToInt32(posizioneNome.Y)), dimNome.ToSize());
                        if (r.Contains(p))
                        {
                            mouseDown = true;
                            mousePosition = p;
                        }
                    break;

                case tipoMovimentoMouse.SpostaDataNascita:
                        HitTest_CampiStatistiche(e, out p, out r);
                    break;

                case tipoMovimentoMouse.SpostaSquadra:
                        HitTest_CampiStatistiche(e, out p, out r);
                    break;

                case tipoMovimentoMouse.SpostaAltezza:
                    HitTest_CampiStatistiche(e, out p, out r);
                    break;

                case tipoMovimentoMouse.SpostaPeso:
                    HitTest_CampiStatistiche(e, out p, out r);
                    break;
            }
        }

        private void HitTest_CampiStatistiche(MouseEventArgs e, out Point p, out Rectangle r)
        {
            //hit test delle statistiche
            p = e.Location;
            r = new Rectangle(new Point(Convert.ToInt32(posizioneDataNascita.X - dimDataNascita.Width / 2.0f), Convert.ToInt32(posizioneDataNascita.Y)), new Size(dimDataNascita.ToSize().Width, dimDataNascita.ToSize().Height));
            if (r.Contains(p))
            {
                tipoSpostamento = tipoMovimentoMouse.SpostaDataNascita;
                mouseDown = true;
                mousePosition = p;
            }
            else
            {
                //hit test della squadra
                r = new Rectangle(new Point(Convert.ToInt32(posizioneSquadra.X - dimSquadra.Width / 2.0f), Convert.ToInt32(posizioneSquadra.Y)), new Size(dimSquadra.ToSize().Width, dimSquadra.ToSize().Height));
                if (r.Contains(p))
                {
                    tipoSpostamento = tipoMovimentoMouse.SpostaSquadra;
                    mouseDown = true;
                    mousePosition = p;
                }
                else
                {
                    //hit test del peso
                    r = new Rectangle(new Point(Convert.ToInt32(posizionePeso.X - dimPeso.Width / 2.0f), Convert.ToInt32(posizionePeso.Y)), new Size(dimPeso.ToSize().Width, dimPeso.ToSize().Height));
                    if (r.Contains(p))
                    {
                        tipoSpostamento = tipoMovimentoMouse.SpostaPeso;
                        mouseDown = true;
                        mousePosition = p;
                    }
                    else
                    {
                        //hit test dell'altezza
                        r = new Rectangle(new Point(Convert.ToInt32(posizioneAltezza.X - dimAltezza.Width / 2.0f), Convert.ToInt32(posizioneAltezza.Y)), new Size(dimAltezza.ToSize().Width, dimAltezza.ToSize().Height));
                        if (r.Contains(p))
                        {
                            tipoSpostamento = tipoMovimentoMouse.SpostaAltezza;
                            mouseDown = true;
                            mousePosition = p;
                        }
                    }
                }
            }
        }

        private void PictBox_MouseUp(object sender, MouseEventArgs e)
        {         
            switch (tipoSpostamento)
            {
                case tipoMovimentoMouse.SpostaGiocatore:
                    break;

                case tipoMovimentoMouse.SpostaNome:
                    if (mouseDown)
                    {
                        Properties.Settings.Default.PosizioneNomeX = posizioneNome.X;
                        Properties.Settings.Default.PosizioneNomeY = posizioneNome.Y;
                        Properties.Settings.Default.Save();
                    }
                    break;

                case tipoMovimentoMouse.SpostaDataNascita:
                    if (mouseDown)
                    {
                        Properties.Settings.Default.PosizioneDataNascitaX = posizioneDataNascita.X;
                        Properties.Settings.Default.PosizioneDataNascitaY = posizioneDataNascita.Y;
                        Properties.Settings.Default.Save();
                    }
                    break;

                case tipoMovimentoMouse.SpostaSquadra:
                    if (mouseDown)
                    {
                        Properties.Settings.Default.PosizioneSquadraX = posizioneSquadra.X;
                        Properties.Settings.Default.PosizioneSquadraY = posizioneSquadra.Y;
                        Properties.Settings.Default.Save();
                    }
                    break;

                case tipoMovimentoMouse.SpostaAltezza:
                    if (mouseDown)
                    {
                        Properties.Settings.Default.PosizioneAltezzaX = posizioneAltezza.X;
                        Properties.Settings.Default.PosizioneAltezzaY = posizioneAltezza.Y;
                        Properties.Settings.Default.Save();
                    }
                    break;

                case tipoMovimentoMouse.SpostaPeso:
                    if (mouseDown)
                    {
                        Properties.Settings.Default.PosizionePesoX = posizionePeso.X;
                        Properties.Settings.Default.PosizionePesoY = posizionePeso.Y;
                        Properties.Settings.Default.Save();
                    }
                    break;
            }

            mouseDown = false;
        }

        private void PictBox_MouseMove(object sender, MouseEventArgs e)
        {
            switch (tipoSpostamento)
            {
                case tipoMovimentoMouse.SpostaGiocatore:
                        if (mouseDown)
                        {
                            Point p = transformPoint(v2w, e.Location);

                            posizioneGiocatore.X += p.X - mousePosition.X;
                            posizioneGiocatore.Y += p.Y - mousePosition.Y;

                            mousePosition = p;

                            PictBox.Invalidate();
                        }
                    break;

                case tipoMovimentoMouse.SpostaNome:
                        if (mouseDown)
                        {
                            Point p = e.Location;

                            posizioneNome.X += p.X - mousePosition.X;
                            posizioneNome.Y += p.Y - mousePosition.Y;

                            mousePosition = p;

                            PictBox.Invalidate();
                        }
                    break;

                case tipoMovimentoMouse.SpostaDataNascita:
                        if (mouseDown)
                        {
                            Point p = e.Location;

                            posizioneDataNascita.X += p.X - mousePosition.X;
                            posizioneDataNascita.Y += p.Y - mousePosition.Y;

                            mousePosition = p;

                            PictBox.Invalidate();
                        }
                    break;

                case tipoMovimentoMouse.SpostaSquadra:
                        if (mouseDown)
                        {
                            Point p = e.Location;

                            posizioneSquadra.X += p.X - mousePosition.X;
                            posizioneSquadra.Y += p.Y - mousePosition.Y;

                            mousePosition = p;

                            PictBox.Invalidate();
                        }
                    break;

                case tipoMovimentoMouse.SpostaPeso:
                    if (mouseDown)
                    {
                        Point p = e.Location;

                        posizionePeso.X += p.X - mousePosition.X;
                        posizionePeso.Y += p.Y - mousePosition.Y;

                        mousePosition = p;

                        PictBox.Invalidate();
                    }
                    break;

                case tipoMovimentoMouse.SpostaAltezza:
                    if (mouseDown)
                    {
                        Point p = e.Location;

                        posizioneAltezza.X += p.X - mousePosition.X;
                        posizioneAltezza.Y += p.Y - mousePosition.Y;

                        mousePosition = p;

                        PictBox.Invalidate();
                    }
                    break;
            }            
        }

        //GESTIONE PULSANTI ZOOM E ROTAZIONE

        private void BTN_ZoomOut_MouseDown(object sender, MouseEventArgs e)
        {
            startTimer(() => {
                ZoomCentrato(1.0f / zoomRatio);
            }); 
        }

        private void BTN_ZoomOut_MouseUp(object sender, MouseEventArgs e)
        {
            stopTimer();
        }

        private void BTN_ZoomIN_MouseDown(object sender, MouseEventArgs e)
        {
            startTimer(() =>
            {
                ZoomCentrato(zoomRatio);                
            }); 
        }

        private void BTN_ZoomIN_MouseUp(object sender, MouseEventArgs e)
        {
            stopTimer();
        }

        private void ZoomCentrato(float ratio)
        {
            if (Giocatore != null)
            {
                //centro del centro dell'immagine del giocatore nel mondo
                PointF p = new PointF(PictBox.Width / 2, PictBox.Height / 2);

                //trovo il punto della vista che corrisponde al centro dell'immagine
                PointF p1 = transformPoint(v2w, p);

                //zoom
                v2w.Scale(1.0f / ratio, 1.0f / ratio);
                w2v.Scale(ratio, ratio, MatrixOrder.Append);

                //trovo il punto del mondo in cui deve essere spostato il centro dell'immagine
                PointF p2 = transformPoint(v2w, p);

                float deltaX = p1.X - p2.X;
                float deltaY = p1.Y - p2.Y;

                PointF[] vect = { new PointF(deltaX, deltaY) };

                w2v.TransformVectors(vect);

                v2w.Translate(vect[0].X, vect[0].Y);
                w2v.Translate(-vect[0].X, -vect[0].Y, MatrixOrder.Append);

                PictBox.Invalidate();
            }
        }

        private void BTN_Orario_MouseDown(object sender, MouseEventArgs e)
        {
            startTimer(() => {
                if (Giocatore != null)
                {
                    w2v.Translate(posizioneGiocatore.X + Giocatore.Width / 2, posizioneGiocatore.Y + Giocatore.Height / 2);
                    w2v.Rotate(rotationRatio);
                    w2v.Translate(-(posizioneGiocatore.X + Giocatore.Width / 2), -(posizioneGiocatore.Y + Giocatore.Height / 2));
                    PictBox.Invalidate();
                }
            });            
        }

        private void BTN_Orario_MouseUp(object sender, MouseEventArgs e)
        {
            stopTimer();
        }

        private void BTN_Antiorario_MouseDown(object sender, MouseEventArgs e)
        {
            startTimer(() => {
                if (Giocatore != null)
                {
                    w2v.Translate(posizioneGiocatore.X + Giocatore.Width / 2, posizioneGiocatore.Y + Giocatore.Height / 2);
                    w2v.Rotate(-rotationRatio);
                    w2v.Translate(-(posizioneGiocatore.X + Giocatore.Width / 2), -(posizioneGiocatore.Y + Giocatore.Height / 2));
                    PictBox.Invalidate();
                }
            });
        }

        private void BTN_Antiorario_MouseUp(object sender, MouseEventArgs e)
        {
            stopTimer();
        }

        //UTILITA' PER LAVORO SU MATRICI

        private Point transformPoint(Matrix m, Point pt)
        {
            Point[] p = new Point[] { new Point(pt.X, pt.Y) };
            m.TransformPoints(p);
            return p[0];
        }

        private PointF transformPoint(Matrix m, PointF pt)
        {
            PointF[] p = new PointF[] { new PointF(pt.X, pt.Y) };
            m.TransformPoints(p);
            return p[0];
        }

        //COLORE SFONDO

        private void BTN_CancellaSfondo_Click(object sender, EventArgs e)
        {
            coloreSfondo = Color.White;
            Properties.Settings.Default.ColoreSfondo = coloreSfondo;
            Properties.Settings.Default.Save();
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
                Properties.Settings.Default.ColoreSfondo = coloreSfondo;
                Properties.Settings.Default.Save();
            }
        }

        //RESET FOTO GIOCATORE

        private void BTN_Reset_Click(object sender, EventArgs e)
        {
            if(Giocatore != null)
                resetPosizioneGiocatore();
            resetPosizioneNome();
            resetPosizioneDataNascita();
            resetPosizioneSquadra();
            resetPosizioneAltezza();
            resetPosizionePeso();
        }

        private void resetPosizioneGiocatore()
        {
            w2v = new Matrix();
            v2w = new Matrix();
            centraGiocatore();
            PictBox.Invalidate();
            stopTimer();
        }

        //ESPORTAZIONE

        private void BTN_Esporta_Click(object sender, EventArgs e)
        {
            if (Giocatore != null && Cornice != null)
            {
                try
                {
                    SaveFileDialog sfd = new SaveFileDialog();

                    sfd.AddExtension = true;
                    sfd.DefaultExt = "png";
                    sfd.OverwritePrompt = true;
                    sfd.Filter = "PNG (*.png)|*.png|JPEG (*.jpg)|*.jpg|BMP (*.bmp)|*.bmp";

                    string pathSalvataggio = CalcolaNomeFile(pathGiocatore, TBX_AggiuntaNomeFile.Text);

                    sfd.FileName = Path.GetFileName(pathSalvataggio);
                    sfd.InitialDirectory = Path.GetDirectoryName(pathSalvataggio);

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        switch (sfd.FilterIndex)
                        {
                            case 1: EsportaFile(sfd.FileName, ImageFormat.Png);
                                break;
                            case 2: EsportaFile(sfd.FileName, ImageFormat.Jpeg);
                                break;
                            case 3: EsportaFile(sfd.FileName, ImageFormat.Bmp);
                                break;
                            default: EsportaFile(sfd.FileName, ImageFormat.Png);
                                break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace, "Errore [BTN_Esporta_Click]", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void EsportaFile(String path, ImageFormat imgForm)
        {
            try
            { 
                //l'esportazione blocca la finestra: mostro il cursore di attesa
                Cursor.Current = Cursors.WaitCursor;

                //uso gli stessi DPI della finestra (e quindi di immagini e font dell'anteprima),
                //altrimenti con scala schermo > 100% cornice, foto e testi vengono esportati in scala ridotta
                float dpiX, dpiY;
                using (Graphics gv = this.CreateGraphics())
                {
                    dpiX = gv.DpiX;
                    dpiY = gv.DpiY;
                }

                using (Bitmap bmp = new Bitmap(dimensioneEsportazione.Width, dimensioneEsportazione.Height))
                {
                    bmp.SetResolution(dpiX, dpiY);

                    using (Graphics g = Graphics.FromImage(bmp))
                    using (Matrix m = new Matrix())
                    {
                        m.Scale(ratioEsportazione / ratioCornice, ratioEsportazione / ratioCornice);
                        paint(g, false, dimensioneEsportazione, m);
                    }

                    //solo metadati del file: i pixel non cambiano
                    bmp.SetResolution(96.0f, 96.0f);
                    ImageFiles.Save(bmp, path, imgForm);
                }

                Cursor.Current = Cursors.Default;
                MessageBox.Show("File Salvato.", "Successo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Cursor.Current = Cursors.Default;
                MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace, "Errore [EsportaFile]", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        //TIMER PER AZIONI RIPETUTE

        private void startTimer(Action my_tick)
        {
            //un solo timer alla volta: quello precedente viene fermato e liberato
            if (t != null)
            {
                t.Stop();
                t.Dispose();
            }
            t = new Timer();
            t.Interval = 50;
            t.Tick += (s, e) => my_tick();
            t.Start();
            //ESEGUO IL TICK SUBITO LA PRIMA VOLTA
            my_tick();
        }

        private void stopTimer()
        {
            if(t != null)
                t.Stop();
        }

        //GESTIONE NOME GICATORE

        private Font fontNome = new Font("Arial", 24);
        private Color coloreNome = Color.Black;
        private PointF posizioneNome = new PointF();
        SizeF dimNome = new SizeF();

        private void BTN_FontNome_Click(object sender, EventArgs e)
        {
            try
            {
                FontDialog fd = new FontDialog();
                fd.Font = fontNome;
                if (fd.ShowDialog() == DialogResult.OK)
                {
                    fontNome = fd.Font;
                    calcolaDimTesto();
                    PictBox.Invalidate();
                    Properties.Settings.Default.FontNome = fontNome;
                    Properties.Settings.Default.Save();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BTN_MoveNome_Click(object sender, EventArgs e)
        {
            //ABILITA O DISABILITA LO SPOSTAMENTO DEL NOME
            switch (tipoSpostamento)
            {
                case tipoMovimentoMouse.SpostaGiocatore:
                        BTN_MoveNome.BackColor = Color.Lime;
                        tipoSpostamento = tipoMovimentoMouse.SpostaNome;
                    break;

                case tipoMovimentoMouse.SpostaNome:
                        BTN_MoveNome.BackColor = SystemColors.Control;
                        tipoSpostamento = tipoMovimentoMouse.SpostaGiocatore;
                    break;

                case tipoMovimentoMouse.SpostaDataNascita:
                        BTN_MoveNome.BackColor = Color.Lime;
                        tipoSpostamento = tipoMovimentoMouse.SpostaNome;
                        BTN_MoveStatistiche.BackColor = SystemColors.Control;
                    break;

                case tipoMovimentoMouse.SpostaSquadra:
                        BTN_MoveNome.BackColor = Color.Lime;
                        tipoSpostamento = tipoMovimentoMouse.SpostaNome;
                        BTN_MoveStatistiche.BackColor = SystemColors.Control;
                    break;

                case tipoMovimentoMouse.SpostaAltezza:
                    BTN_MoveNome.BackColor = Color.Lime;
                    tipoSpostamento = tipoMovimentoMouse.SpostaNome;
                    BTN_MoveStatistiche.BackColor = SystemColors.Control;
                    break;

                case tipoMovimentoMouse.SpostaPeso:
                    BTN_MoveNome.BackColor = Color.Lime;
                    tipoSpostamento = tipoMovimentoMouse.SpostaNome;
                    BTN_MoveStatistiche.BackColor = SystemColors.Control;
                    break;
            }   
        }

        private void BTN_ColoreNome_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();
            cd.Color = coloreNome;
            if(cd.ShowDialog() == DialogResult.OK)
            {
                coloreNome = cd.Color;
                BTN_ColoreNome.BackColor = cd.Color;
                PictBox.Invalidate();
                Properties.Settings.Default.ColoreNome = coloreNome;
                Properties.Settings.Default.Save();
            }
        }

        private void RBN_NomeGiocatoreFile_CheckedChanged(object sender, EventArgs e)
        {
            //selezionato il nome del giocatore in base al nome del file
            if(RDB_NomeGiocatoreFile.Checked)
            {
                if (Giocatore != null)
                    TBX_NomeGiocatore.Text = calculateNomeGiocatore(pathGiocatore);
                else
                    TBX_NomeGiocatore.Text = "";
                TBX_NomeGiocatore.ReadOnly = true;
            }
            //selezionato il nome del giocatore personalizzato
            if(RDB_NomeGiocatorePersonalizzato.Checked)
            {
                TBX_NomeGiocatore.ReadOnly = false;
            }
        }

        private void CBX_NomeGiocatore_CheckedChanged(object sender, EventArgs e)
        {
            PictBox.Invalidate();
        }

        private void resetPosizioneNome()
        {
            calcolaDimTesto();
            posizioneNome = new Point(PictBox.Width / 2, (PictBox.Height - Convert.ToInt32(dimNome.Height) * 2));
            Properties.Settings.Default.PosizioneNomeX = posizioneNome.X;
            Properties.Settings.Default.PosizioneNomeY = posizioneNome.Y;
            Properties.Settings.Default.Save();
        }

        private void calcolaDimTesto()
        {
            using (Graphics gv = this.CreateGraphics())
            using (Font fp = FontPx(fontNome))
                dimNome = gv.MeasureString(TBX_NomeGiocatore.Text, fp);
        }

        private string calculateNomeGiocatore(string filename)
        {
            return FileNameParser.Nome(filename);
        }

        private void TBX_NomeGiocatore_TextChanged(object sender, EventArgs e)
        {
            calcolaDimTesto();
            PictBox.Invalidate();            
        }

        //GESTIONE MODALITA' BATCH

        private void CBX_Singola_CheckedChanged(object sender, EventArgs e)
        {
            if(RDB_Singola.Checked)
                elencoPathGiocatori = new string[0];

            BTN_Esporta.Visible = RDB_Singola.Checked;                
            BTN_Avanti.Visible = RDB_Cartella.Checked;
            BTN_Indietro.Visible = RDB_Cartella.Checked;
            BTN_SalvaEAvanti.Visible = RDB_Cartella.Checked;
            CBX_FormatoEsportazioneBatch.Visible = RDB_Cartella.Checked;
            LBL_FormatoEsportazione.Visible = RDB_Cartella.Checked;

            RDB_NonAggiungere.Enabled = RDB_Singola.Checked;
            if (RDB_NonAggiungere.Checked && RDB_Cartella.Checked)
                RDB_Prima.Checked = true;
        }

        private void BTN_Avanti_Click(object sender, EventArgs e)
        {
            ProssimoGiocatore();
        }

        private void BTN_SalvaEAvanti_Click(object sender, EventArgs e)
        {
            if (selectedGiocatore < elencoPathGiocatori.Length)
            {
                if (TBX_AggiuntaNomeFile.Text.Length == 0)
                    MessageBox.Show("Nessun testo da aggiungere al nome del file esportato", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                {
                    //path di salvataggio
                    string pathSalvataggio = CalcolaNomeFile(elencoPathGiocatori[selectedGiocatore], TBX_AggiuntaNomeFile.Text);

                    //salvo il file nel formato scelto
                    switch (CBX_FormatoEsportazioneBatch.SelectedIndex)
                    {
                        case 0: EsportaFile(pathSalvataggio + ".png", ImageFormat.Png);
                            break;
                        case 1: EsportaFile(pathSalvataggio + ".jpg", ImageFormat.Jpeg);
                            break;
                        case 2: EsportaFile(pathSalvataggio + ".bmp", ImageFormat.Bmp);
                            break;
                        default: EsportaFile(pathSalvataggio + ".png", ImageFormat.Png);
                            break;
                    }

                    //vado al prossimo giocatore
                    ProssimoGiocatore();
                }
            }         
            else
                MessageBox.Show("Nessun file ancora da modificare", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BTN_Indietro_Click(object sender, EventArgs e)
        {
            PrecedenteGiocatore();
        }

        private void ProssimoGiocatore()
        {
            if (elencoPathGiocatori.Length > 0)
            {
                if(selectedGiocatore == elencoPathGiocatori.Length -1)
                    MessageBox.Show("Lista terminata, riparto dal primo elemento", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Information);
                selectedGiocatore = (selectedGiocatore + 1) % elencoPathGiocatori.Length;
                loadGiocatore(elencoPathGiocatori[selectedGiocatore]);
            }
        }

        private void PrecedenteGiocatore()
        {
            if (elencoPathGiocatori.Length > 0)
            {
                selectedGiocatore = (selectedGiocatore == 0) ? elencoPathGiocatori.Length - 1 : selectedGiocatore - 1 ;

                loadGiocatore(elencoPathGiocatori[selectedGiocatore]);
            }
        }

        private string CalcolaNomeFile(string path, string aggiunta)
        {
            //path di salvataggio
            string pathSalvataggio = Path.GetDirectoryName(path) + "\\";

            string nomeFile = Path.GetFileNameWithoutExtension(path);

            //tolgo i caratteri illegali dalla parte aggiunta dall'utente
            string regexSearch = new string(Path.GetInvalidFileNameChars()) + new string(Path.GetInvalidPathChars());
            Regex r = new Regex(string.Format("[{0}]", Regex.Escape(regexSearch)));
            aggiunta = r.Replace(aggiunta, "_");

            //inserisco prima
            if (RDB_Prima.Checked)
                return pathSalvataggio + aggiunta + nomeFile;

            if (RDB_Dopo.Checked)
                return pathSalvataggio + nomeFile + aggiunta;

            return path;
        }

        //GESTIONE STATISTICHE GIOCATORE

        private Font fontStatistiche = new Font("Arial", 12);
        private Font fontPeso = new Font("Arial", 12);
        private Font fontAltezza = new Font("Arial", 12);
        private Font fontSquadra = new Font("Arial", 12);
        private Color coloreStatistiche = Color.Black;
        private PointF posizioneDataNascita = new PointF();
        private PointF posizioneAltezza = new PointF();
        private PointF posizionePeso = new PointF();
        private PointF posizioneSquadra = new PointF();
        private SizeF dimDataNascita = new SizeF();
        private SizeF dimSquadra = new SizeF();
        private SizeF dimPeso = new SizeF();
        private SizeF dimAltezza = new SizeF();

        private void BTN_MoveStatistiche_Click(object sender, EventArgs e)
        {
            //ABILITA O DISABILITA LO SPOSTAMENTO DELLE STATISTICHE
            switch (tipoSpostamento)
            {
                case tipoMovimentoMouse.SpostaGiocatore:
                    BTN_MoveStatistiche.BackColor = Color.Lime;
                    tipoSpostamento = tipoMovimentoMouse.SpostaDataNascita;
                    break;

                case tipoMovimentoMouse.SpostaDataNascita:
                    BTN_MoveStatistiche.BackColor = SystemColors.Control;
                    tipoSpostamento = tipoMovimentoMouse.SpostaGiocatore;
                    break;

                case tipoMovimentoMouse.SpostaPeso:
                    BTN_MoveStatistiche.BackColor = SystemColors.Control;
                    tipoSpostamento = tipoMovimentoMouse.SpostaGiocatore;
                    break;

                case tipoMovimentoMouse.SpostaAltezza:
                    BTN_MoveStatistiche.BackColor = SystemColors.Control;
                    tipoSpostamento = tipoMovimentoMouse.SpostaGiocatore;
                    break;

                case tipoMovimentoMouse.SpostaSquadra:
                    BTN_MoveStatistiche.BackColor = SystemColors.Control;
                    tipoSpostamento = tipoMovimentoMouse.SpostaGiocatore;
                    break;

                case tipoMovimentoMouse.SpostaNome:
                    BTN_MoveStatistiche.BackColor = Color.Lime;
                    tipoSpostamento = tipoMovimentoMouse.SpostaDataNascita;
                    BTN_MoveNome.BackColor = SystemColors.Control;
                    break;
            }   
        }

        private void BTN_FontStatistiche_Click(object sender, EventArgs e)
        {
            try
            {
                FontDialog fd = new FontDialog();
                fd.Font = fontStatistiche;
                if (fd.ShowDialog() == DialogResult.OK)
                {
                    fontStatistiche = fd.Font;
                    calcolaDimStatistiche();
                    PictBox.Invalidate();
                    Properties.Settings.Default.FontStatistiche = fontStatistiche;
                    Properties.Settings.Default.Save();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BTN_Peso_Click(object sender, EventArgs e)
        {
            try
            {
                FontDialog fd = new FontDialog();
                fd.Font = fontPeso;
                if (fd.ShowDialog() == DialogResult.OK)
                {
                    fontPeso = fd.Font;
                    calcolaDimStatistiche();
                    PictBox.Invalidate();
                    Properties.Settings.Default.FontPeso = fontPeso;
                    Properties.Settings.Default.Save();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BTN_Altezza_Click(object sender, EventArgs e)
        {
            try
            {
                FontDialog fd = new FontDialog();
                fd.Font = fontAltezza;
                if (fd.ShowDialog() == DialogResult.OK)
                {
                    fontAltezza = fd.Font;
                    calcolaDimStatistiche();
                    PictBox.Invalidate();
                    Properties.Settings.Default.FontAltezza = fontAltezza;
                    Properties.Settings.Default.Save();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BTN_FontSquadra_Click(object sender, EventArgs e)
        {
            try
            {
                FontDialog fd = new FontDialog();
                fd.Font = fontSquadra;
                if (fd.ShowDialog() == DialogResult.OK)
                {
                    fontSquadra = fd.Font;
                    calcolaDimStatistiche();
                    PictBox.Invalidate();
                    Properties.Settings.Default.FontSquadra = fontSquadra;
                    Properties.Settings.Default.Save();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BTN_ColoreStatistiche_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();
            cd.Color = coloreStatistiche;
            if (cd.ShowDialog() == DialogResult.OK)
            {
                coloreStatistiche = cd.Color;
                BTN_ColoreStatistiche.BackColor = cd.Color;
                PictBox.Invalidate();
                Properties.Settings.Default.ColoreStatistiche = coloreStatistiche;
                Properties.Settings.Default.Save();
            }
        }

        private void calcolaDimStatistiche()
        {
            using (Graphics gv = this.CreateGraphics())
            {
                using (Font fp = FontPx(fontStatistiche)) dimDataNascita = gv.MeasureString(TBX_DataNascita.Text, fp);
                using (Font fp = FontPx(fontPeso)) dimPeso = gv.MeasureString(TBX_Peso.Text, fp);
                using (Font fp = FontPx(fontAltezza)) dimAltezza = gv.MeasureString(TBX_Altezza.Text, fp);
                using (Font fp = FontPx(fontSquadra)) dimSquadra = gv.MeasureString(TBX_Squadra.Text, fp);
            }
        }

        private void resetPosizioneDataNascita()
        {
            calcolaDimStatistiche();
            posizioneDataNascita = new Point(10 + Convert.ToInt32(dimDataNascita.Width / 2.0f), PictBox.Height / 2);
            Properties.Settings.Default.PosizioneDataNascitaX = posizioneDataNascita.X;
            Properties.Settings.Default.PosizioneDataNascitaY = posizioneDataNascita.Y;
            Properties.Settings.Default.Save();
        }

        private void resetPosizioneSquadra()
        {
            calcolaDimStatistiche();
            posizioneSquadra = new Point(10 + Convert.ToInt32(dimSquadra.Width / 2.0f), PictBox.Height / 2);
            Properties.Settings.Default.PosizioneSquadraX = posizioneSquadra.X;
            Properties.Settings.Default.PosizioneSquadraY = posizioneSquadra.Y;
            Properties.Settings.Default.Save();
        }

        private void resetPosizionePeso()
        {
            calcolaDimStatistiche();
            posizionePeso = new Point(10 + Convert.ToInt32(dimPeso.Width / 2.0f), PictBox.Height / 2);
            Properties.Settings.Default.PosizionePesoX = posizionePeso.X;
            Properties.Settings.Default.PosizionePesoY = posizionePeso.Y;
            Properties.Settings.Default.Save();
        }

        private void resetPosizioneAltezza()
        {
            calcolaDimStatistiche();
            posizioneAltezza = new Point(10 + Convert.ToInt32(dimAltezza.Width / 2.0f), PictBox.Height / 2);
            Properties.Settings.Default.PosizioneAltezzaX = posizioneAltezza.X;
            Properties.Settings.Default.PosizioneAltezzaY = posizioneAltezza.Y;
            Properties.Settings.Default.Save();
        }

        private string calculateDataNascita(string pathGiocatore)
        {
            return FileNameParser.DataNascita(pathGiocatore);
        }

        private string calculateSquadra(string pathGiocatore)
        {
            return FileNameParser.Squadra(pathGiocatore);
        }

        private string calculatePeso(string pathGiocatore)
        {
            return FileNameParser.Peso(pathGiocatore);
        }

        private string calculateAltezza(string pathGiocatore)
        {
            return FileNameParser.Altezza(pathGiocatore);
        }

        private void TBX_Statistiche_TextChanged(object sender, EventArgs e)
        {
            calcolaDimStatistiche();
            PictBox.Invalidate();
        }

        private void CBX_Statistiche_CheckedChanged(object sender, EventArgs e)
        {
            PictBox.Invalidate();
        }

        private void RDB_StatisticheFile_CheckedChanged(object sender, EventArgs e)
        {
            //selezionato le statistiche del giocatore in base al nome del file
            if (RDB_StatisticheFile.Checked)
            {
                if (Giocatore != null)
                {
                    TBX_Altezza.Text = calculateAltezza(pathGiocatore);
                    TBX_Peso.Text = calculatePeso(pathGiocatore);
                    TBX_DataNascita.Text = calculateDataNascita(pathGiocatore);
                    TBX_Squadra.Text = calculateSquadra(pathGiocatore);
                }
                else
                {
                    TBX_Altezza.Text = "";
                    TBX_Peso.Text = "";
                    TBX_DataNascita.Text = "";
                    TBX_Squadra.Text = "";
                }
                TBX_Altezza.ReadOnly = true;
                TBX_Peso.ReadOnly = true;
                TBX_DataNascita.ReadOnly = true;
                TBX_Squadra.ReadOnly = true;
            }
            //selezionato le statistiche del giocatore personalizzate
            if (RDB_StatistichePersonalizzate.Checked)
            {
                TBX_DataNascita.ReadOnly = false;
                TBX_Squadra.ReadOnly = false;
                TBX_Altezza.ReadOnly = false;
                TBX_Peso.ReadOnly = false;
            }
        }

        private void TBX_Squadra_TextChanged(object sender, EventArgs e)
        {
            calcolaDimStatistiche();
            PictBox.Invalidate();
        }

        private void TBX_Peso_TextChanged(object sender, EventArgs e)
        {
            calcolaDimStatistiche();
            PictBox.Invalidate();
        }

        private void TBX_Altezza_TextChanged(object sender, EventArgs e)
        {
            calcolaDimStatistiche();
            PictBox.Invalidate();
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

    enum tipoMovimentoMouse
    {
        SpostaGiocatore, SpostaNome, SpostaDataNascita, SpostaSquadra, SpostaPeso, SpostaAltezza
    }
}
