using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.IO;
using System.Linq;
using System.Drawing.Text;
using System.Text.RegularExpressions;
using System.Diagnostics;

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
        private Bitmap GiocatoreAnteprima;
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
            tp.SetToolTip(BTN_Adatta, "Adatta la foto alla cornice: azzera rotazione, zoom e posizione della foto");
            tp.SetToolTip(BTN_CentraOrizzontale, "Centra in orizzontale, nella cornice, l'ultimo testo toccato (all'inizio il nome)");
            tp.SetToolTip(BTN_CentraVerticale, "Centra in verticale, nella cornice, l'ultimo testo toccato (all'inizio il nome)");
            tp.SetToolTip(BTN_BloccaFoto, "Blocca la foto: non si può più spostare, ingrandire o ruotare. I testi si possono ancora spostare");
            tp.SetToolTip(BTN_PosizioniTesti, "Riporta nome e statistiche nelle posizioni predefinite");
            tp.SetToolTip(BTN_Esporta, "Esporta il file immagine così composto");
            tp.SetToolTip(BTN_ColoreSfondo, "Inserisce un colore di sfondo");
            tp.SetToolTip(BTN_CancellaSfondo, "Ripristina lo sfondo bianco");
            tp.SetToolTip(BTN_ColoreNome, "Scegli il colore del nome del giocatore");
            tp.SetToolTip(BTN_FontNome, "Scegli il font del nome del giocatore");
            tp.SetToolTip(NUD_BordoNome, "Spessore del bordo di tutti i testi in pixel (0 = nessun bordo)");
            tp.SetToolTip(BTN_ColoreBordoNome, "Scegli il colore del bordo di tutti i testi");
            tp.SetToolTip(NUD_PercentualeEsportazione, "Specifica la dimensione di esportazione in percentuale sulla dimensione della cornice di partenza");
            tp.SetToolTip(BTN_Avanti, "Passa alla prossima foto senza salvare");
            tp.SetToolTip(BTN_SalvaEAvanti, "Salva la foto corrente e passa alla successiva");
            tp.SetToolTip(BTN_GuidaNomeFile, "Come scrivere il nome del file della foto");
            tp.SetToolTip(TBX_Peso, "Peso del giocatore");
            tp.SetToolTip(TBX_Altezza, "Altezza del giocatore");
            tp.SetToolTip(TBX_Squadra, "Squadra del giocatore");
            tp.SetToolTip(TBX_DataNascita, "Data di nascita del giocatore");

            //il testo "Verrà salvato come" segue le opzioni del nome del file
            TBX_AggiuntaNomeFile.TextChanged += (s, e) => AggiornaInfoFoto();
            RDB_Prima.CheckedChanged += (s, e) => AggiornaInfoFoto();
            RDB_Dopo.CheckedChanged += (s, e) => AggiornaInfoFoto();
            RDB_NonAggiungere.CheckedChanged += (s, e) => AggiornaInfoFoto();
            CBX_FormatoEsportazioneBatch.SelectedIndexChanged += (s, e) => AggiornaInfoFoto();

            //la rotella del mouse sull'anteprima ingrandisce la foto
            filtroRotella = new FiltroRotellaMouse(this);
            Application.AddMessageFilter(filtroRotella);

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
            bordoNomeSpessore = Properties.Settings.Default.BordoNomeSpessore;
            coloreBordoNome = Properties.Settings.Default.ColoreBordoNome;
            coloreStatistiche = Properties.Settings.Default.ColoreStatistiche;
            foreach (TextBox tb in new[] { TBX_NomeGiocatore, TBX_Squadra, TBX_DataNascita, TBX_Peso, TBX_Altezza })
            {
                tb.TextChanged += (s, e) => EvidenziaErrore((TextBox)s);
                EvidenziaErrore(tb);
            }
            CBX_NomeGiocatore.Checked = Properties.Settings.Default.NomeAttivo;
            CBX_Statistiche.Checked = Properties.Settings.Default.StatisticheAttive;
            //i pulsanti dei colori mostrano i colori salvati
            BTN_ColoreNome.BackColor = coloreNome;
            BTN_ColoreBordoNome.BackColor = coloreBordoNome;
            NUD_BordoNome.Value = (decimal)Math.Min(Math.Max(bordoNomeSpessore, (float)NUD_BordoNome.Minimum), (float)NUD_BordoNome.Maximum);
            BTN_ColoreStatistiche.BackColor = coloreStatistiche;
            if(Properties.Settings.Default.PrimaConfigurazione)
            {
                coloreSfondo = Color.White;
                Properties.Settings.Default.ColoreSfondo = Color.White;

                //primo avvio: i testi sono tutti a zero, si mettono nelle posizioni predefinite con la prima foto
                posizioniTestiDaImpostare = true;
            }
            else
                coloreSfondo = Properties.Settings.Default.ColoreSfondo;
            //posizioni salvate tutte a zero (un avvio precedente senza foto): come al primo avvio
            if (posizioneNome.IsEmpty && posizioneSquadra.IsEmpty && posizioneDataNascita.IsEmpty && posizionePeso.IsEmpty && posizioneAltezza.IsEmpty)
                posizioniTestiDaImpostare = true;

            //lo sfondo e' sempre un colore pieno: dove la foto non copre la cornice l'esportazione e' bianca
            //(PNG compreso). Un colore trasparente salvato da una versione precedente diventa bianco.
            if (coloreSfondo.A == 0)
                coloreSfondo = Color.White;
            AggiornaPulsanteSfondo();
        }

        //sfondo rosso nella casella che contiene l'errore del nome del file
        private static void EvidenziaErrore(TextBox tb)
        {
            if (tb.Text == FileNameParser.FormatError)
                tb.BackColor = Color.FromArgb(255, 160, 160);
            else
                tb.ResetBackColor();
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
                    using (FolderBrowserDialog fbd = new FolderBrowserDialog())
                    {
                        fbd.Description = "Seleziona la cartella con le foto dei giocatori";
                        if (!string.IsNullOrEmpty(TBX_FileGiocatore.Text))
                        {
                            string cartella = Path.GetDirectoryName(TBX_FileGiocatore.Text);
                            if (!string.IsNullOrEmpty(cartella) && Directory.Exists(cartella))
                                fbd.SelectedPath = cartella;
                        }
                        if (fbd.ShowDialog() == DialogResult.OK)
                        {
                            string[] estensioni = { ".jpg", ".jpeg", ".png", ".gif", ".tif", ".tiff" };
                            string[] files = Directory.GetFiles(fbd.SelectedPath)
                                .Where(p => estensioni.Contains(Path.GetExtension(p), StringComparer.OrdinalIgnoreCase))
                                .OrderBy(p => p, StringComparer.CurrentCultureIgnoreCase)
                                .ToArray();
                            if (files.Length == 0)
                            {
                                MessageBox.Show("La cartella non contiene foto (jpg, png, gif, tiff).", "Cartella vuota", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }
                            elencoPathGiocatori = files;
                            selectedGiocatore = 0;
                            TBX_FileGiocatore.Text = elencoPathGiocatori[0];
                            loadGiocatore(elencoPathGiocatori[0]);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace, "Errore [BTN_FileGiocatore_Click]", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void BTN_GuidaNomeFile_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Il nome, la squadra e le statistiche vengono letti dal NOME DEL FILE della foto (non dalla cartella).\r\n\r\n" +
                "Formato:\r\n    Nome_Squadra_DataNascita_Peso_Altezza.jpg\r\n\r\n" +
                "Esempio:\r\n    Mario Rossi_Lions_15-03-2008_72_178.jpg\r\n\r\n" +
                "Regole:\r\n" +
                " - i 5 campi sono separati dal carattere underscore ( _ )\r\n" +
                " - dentro un campo non usare l'underscore; gli spazi vanno bene\r\n" +
                " - l'ordine è sempre: nome, squadra, data di nascita, peso, altezza\r\n" +
                " - l'estensione (.jpg, .png, ...) non fa parte dell'ultimo campo\r\n\r\n" +
                "Se il nome del file non ha underscore, tutto il nome viene usato come nome del giocatore.\r\n" +
                "Se un altro campo manca, al suo posto compare \"" + FileNameParser.FormatError + "\". " +
                "In alternativa scegli \"Personalizzato\" e scrivi il testo a mano.",
                "Come nominare i file delle foto", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }        private void loadCornice()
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

                //se c'e' gia' una foto ne ricordo l'inquadratura: l'anteprima cambia dimensione con la cornice
                PhotoPlacement? inquadratura = CatturaInquadratura();

                //adatto la finestra alla cornice
                AdattaAnteprimaAllaCornice();

                ratioCornice = (Convert.ToSingle(PictBox.Height) / Convert.ToSingle(Cornice.Height));

                if (inquadratura.HasValue)
                    ApplicaInquadratura(inquadratura.Value);
                //primo avvio: la cornice da' la dimensione all'anteprima, quindi i testi vanno al centro adesso
                if (posizioniTestiDaImpostare)
                {
                    posizioniTestiDaImpostare = false;
                    ImpostaPosizioniPredefiniteTesti();
                }

                CalcoloDimensioniEsportazione();

                GBX_Giocatore.Enabled = true;

                AggiornaInfoFoto();

                //aggiorno la picturebox
                PictBox.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace, "Errore [loadCornice]", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool loadGiocatore(string path)
        {
            try
            {             
                //la foto viene letta in memoria (con l'orientamento EXIF), cosi' il file non resta bloccato.
                //se la foto e' gia' stata preparata in background la uso subito, altrimenti la carico adesso;
                //la foto precedente viene liberata
                LoadedPhoto foto = precaricamento.Take(path);
                if (foto == null)
                {
                    float dpiX, dpiY;
                    LeggiDpi(out dpiX, out dpiY);
                    foto = PhotoLoader.Load(path, dpiX, dpiY);
                }
                Bitmap nuovoGiocatore = foto.Original;
                Bitmap nuovaAnteprima = foto.Preview;

                //ricordo posizione e zoom della foto attuale: di solito vanno bene anche per la successiva
                PhotoPlacement? inquadratura = CatturaInquadratura();

                if (Giocatore != null)
                    Giocatore.Dispose();
                if (GiocatoreAnteprima != null)
                    GiocatoreAnteprima.Dispose();
                Giocatore = nuovoGiocatore;
                GiocatoreAnteprima = nuovaAnteprima;

                pathGiocatore = path;

                //estraggo il nome del file
                TBX_NomeGiocatore.Text = calculateNomeGiocatore(pathGiocatore);
                TBX_Altezza.Text = calculateAltezza(pathGiocatore);
                TBX_Peso.Text = calculatePeso(pathGiocatore);
                TBX_DataNascita.Text = calculateDataNascita(pathGiocatore);
                TBX_Squadra.Text = calculateSquadra(pathGiocatore);

                //primo avvio: ora che i testi sono noti li metto nelle posizioni predefinite
                if (posizioniTestiDaImpostare)
                {
                    posizioniTestiDaImpostare = false;
                    ImpostaPosizioniPredefiniteTesti();
                }

                //imposto la posizione e lo zoom del giocatore per farlo stare perfettamente nel riquadro,
                //poi riporto l'inquadratura della foto precedente (la rotazione torna a zero)
                resetPosizioneGiocatore();
                if (inquadratura.HasValue)
                    ApplicaInquadratura(inquadratura.Value);

                AggiornaInfoFoto();

                //aggiorno la picturebox
                PictBox.Invalidate();

                //in modalita' cartella preparo in background la foto successiva
                AvviaPrecaricamento();
                return true;
            }
            catch (Exception ex) when (ex is FileNotFoundException || ex is DirectoryNotFoundException)
            {
                //il file e' stato spostato o cancellato dopo aver scelto la cartella
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace, "Errore [loadGiocatore]", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        //PRECARICAMENTO DELLA FOTO SUCCESSIVA

        //se il precaricamento dovesse dare problemi basta metterlo a false: le foto si caricano al momento
        private const bool PrecaricamentoAttivo = true;

        private readonly PhotoPrefetcher precaricamento = new PhotoPrefetcher();

        private void AvviaPrecaricamento()
        {
            if (!PrecaricamentoAttivo || elencoPathGiocatori.Length < 2)
            {
                precaricamento.Discard();
                return;
            }

            string prossimo = elencoPathGiocatori[(selectedGiocatore + 1) % elencoPathGiocatori.Length];
            float dpiX, dpiY;
            LeggiDpi(out dpiX, out dpiY);
            precaricamento.Start(prossimo, dpiX, dpiY);
        }

        private void LeggiDpi(out float dpiX, out float dpiY)
        {
            using (Graphics g = this.CreateGraphics())
            {
                dpiX = g.DpiX;
                dpiY = g.DpiY;
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            Application.RemoveMessageFilter(filtroRotella);
            precaricamento.Dispose();
            base.OnFormClosed(e);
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

        //GESTIONE FINESTRA DI DISEGNO

        private Matrix w2v = new Matrix();
        private Matrix v2w = new Matrix();
        private Point posizioneGiocatore = new Point(0, 0);
        private Point mousePosition = new Point();
        private bool mouseDown = false;
        private tipoMovimentoMouse tipoSpostamento = tipoMovimentoMouse.SpostaGiocatore;

        private const float zoomRatio = 1.05f;
        private const float rotationRatio = 1.0f;

        private void PictBox_Paint(object sender, PaintEventArgs e)
        {
            paint(e.Graphics, true, PictBox.Size, new Matrix());
        }

        private void paint(Graphics g, bool paintEvent, Size areaDisegno, Matrix startMatrix)
        {
            CardRenderer.Paint(g, CreaStatoDisegno(), paintEvent, areaDisegno, startMatrix);
        }

        //raccoglie dalla finestra tutto quello che serve per disegnare la figurina
        private CardRenderState CreaStatoDisegno()
        {
            return new CardRenderState
            {
                Sfondo = coloreSfondo,
                Cornice = Cornice,
                RatioCornice = ratioCornice,
                Giocatore = Giocatore,
                GiocatoreAnteprima = GiocatoreAnteprima,
                WorldToView = w2v,
                PosizioneGiocatore = posizioneGiocatore,
                NomeAttivo = CBX_NomeGiocatore.Checked,
                StatisticheAttive = CBX_Statistiche.Checked,
                Nome = TBX_NomeGiocatore.Text,
                Squadra = TBX_Squadra.Text,
                DataNascita = TBX_DataNascita.Text,
                Peso = TBX_Peso.Text,
                Altezza = TBX_Altezza.Text,
                FontNome = fontNome,
                FontStatistiche = fontStatistiche,
                FontSquadra = fontSquadra,
                FontPeso = fontPeso,
                FontAltezza = fontAltezza,
                ColoreNome = coloreNome,
                BordoNomeSpessore = bordoNomeSpessore,
                ColoreBordoNome = coloreBordoNome,
                ColoreStatistiche = coloreStatistiche,
                PosizioneNome = posizioneNome,
                PosizioneDataNascita = posizioneDataNascita,
                PosizioneSquadra = posizioneSquadra,
                PosizionePeso = posizionePeso,
                PosizioneAltezza = posizioneAltezza,
                DimNome = dimNome,
                DimDataNascita = dimDataNascita,
                DimSquadra = dimSquadra,
                DimPeso = dimPeso,
                DimAltezza = dimAltezza
            };
        }

        //SPOSTAMENTO GIOCATORE O NOME

        //Si trascina quello che c'e' sotto il mouse: un testo, oppure la foto (se non e' bloccata).
        private void PictBox_MouseDown(object sender, MouseEventArgs e)
        {
            tipoSpostamento = TipoSottoIlMouse(e.Location);
            if (tipoSpostamento != tipoMovimentoMouse.SpostaGiocatore)
                ultimoTestoSelezionato = tipoSpostamento;
            if (tipoSpostamento == tipoMovimentoMouse.SpostaGiocatore)
            {
                if (Giocatore != null && !fotoBloccata)
                {
                    mouseDown = true;
                    mousePosition = transformPoint(v2w, e.Location);
                }
            }
            else
            {
                //i testi si spostano in coordinate dell'anteprima
                mouseDown = true;
                mousePosition = e.Location;
            }
        }

        private static Rectangle RettangoloTesto(PointF posizione, SizeF dimensione)
        {
            return new Rectangle(new Point(Convert.ToInt32(posizione.X - dimensione.Width / 2.0f), Convert.ToInt32(posizione.Y - dimensione.Height / 2.0f)), dimensione.ToSize());
        }

        //quale testo e' sotto il punto (solo i testi attivi); se nessuno, SpostaGiocatore.
        //Si parte dall'ultimo disegnato, cioe' quello che si vede sopra gli altri.
        private tipoMovimentoMouse TipoSottoIlMouse(Point p)
        {
            if (CBX_Statistiche.Checked)
            {
                if (RettangoloTesto(posizioneAltezza, dimAltezza).Contains(p))
                    return tipoMovimentoMouse.SpostaAltezza;
                if (RettangoloTesto(posizionePeso, dimPeso).Contains(p))
                    return tipoMovimentoMouse.SpostaPeso;
                if (RettangoloTesto(posizioneSquadra, dimSquadra).Contains(p))
                    return tipoMovimentoMouse.SpostaSquadra;
                if (RettangoloTesto(posizioneDataNascita, dimDataNascita).Contains(p))
                    return tipoMovimentoMouse.SpostaDataNascita;
            }

            if (CBX_NomeGiocatore.Checked && RettangoloTesto(posizioneNome, dimNome).Contains(p))
                return tipoMovimentoMouse.SpostaNome;

            return tipoMovimentoMouse.SpostaGiocatore;
        }

        //il cursore dice cosa si sposterebbe: mano sui testi, croce sulla foto, normale se la foto e' bloccata
        private void AggiornaCursore(Point p)
        {
            Cursor cursore;
            if (TipoSottoIlMouse(p) != tipoMovimentoMouse.SpostaGiocatore)
                cursore = Cursors.Hand;
            else if (Giocatore == null || fotoBloccata)
                cursore = Cursors.Default;
            else
                cursore = Cursors.SizeAll;

            if (PictBox.Cursor != cursore)
                PictBox.Cursor = cursore;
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
            //senza pulsante premuto si cambia solo il cursore
            if (!mouseDown)
            {
                AggiornaCursore(e.Location);
                return;
            }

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

        private void BTN_ZoomOut_Click(object sender, EventArgs e)
        {
            ZoomCentrato(1.0f / zoomRatio);
        }
        private void BTN_ZoomIN_Click(object sender, EventArgs e)
        {
            ZoomCentrato(zoomRatio);
        }
        private void ZoomCentrato(float ratio)
        {
            ZoomSu(new PointF(PictBox.Width / 2, PictBox.Height / 2), ratio);
        }

        //ROTELLA DEL MOUSE


        private readonly FiltroRotellaMouse filtroRotella;

        //Intercetta la rotella: i messaggi vanno al controllo con il fuoco, e l'anteprima non lo prende
        //(altrimenti toglierebbe il fuoco alle caselle di testo solo passandoci sopra).
        private sealed class FiltroRotellaMouse : IMessageFilter
        {
            private const int WM_MOUSEWHEEL = 0x020A;
            private readonly InserimentoCornice_Form finestra;

            public FiltroRotellaMouse(InserimentoCornice_Form finestra)
            {
                this.finestra = finestra;
            }

            public bool PreFilterMessage(ref Message m)
            {
                if (m.Msg != WM_MOUSEWHEEL)
                    return false;

                long lp = m.LParam.ToInt64();
                long wp = m.WParam.ToInt64();
                int x = (short)(lp & 0xFFFF);
                int y = (short)((lp >> 16) & 0xFFFF);
                int delta = (short)((wp >> 16) & 0xFFFF);
                return finestra.GestisciRotella(new Point(x, y), delta);
            }
        }

        //true se la rotella e' stata usata sull'anteprima
        private bool GestisciRotella(Point posizioneSchermo, int delta)
        {
            //solo se questa finestra e' quella attiva (non una finestra di dialogo) e il mouse e' sull'anteprima
            if (Form.ActiveForm != this || !PictBox.RectangleToScreen(PictBox.ClientRectangle).Contains(posizioneSchermo))
                return false;

            if (Giocatore != null && !fotoBloccata && delta != 0)
            {
                double scatti = delta / 120.0;
                Point puntoVista = PictBox.PointToClient(posizioneSchermo);
                ZoomSu(new PointF(puntoVista.X, puntoVista.Y), Convert.ToSingle(Math.Pow(zoomRatio, scatti)));
            }
            return true;
        }

        //ingrandisce la foto tenendo fermo il punto p dell'anteprima
        private void ZoomSu(PointF p, float ratio)
        {
            if (Giocatore != null && !fotoBloccata)
            {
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
            startTimer(passi => {
                if (Giocatore != null)
                {
                    w2v.Translate(posizioneGiocatore.X + Giocatore.Width / 2, posizioneGiocatore.Y + Giocatore.Height / 2);
                    w2v.Rotate(rotationRatio * passi);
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
            startTimer(passi => {
                if (Giocatore != null)
                {
                    w2v.Translate(posizioneGiocatore.X + Giocatore.Width / 2, posizioneGiocatore.Y + Giocatore.Height / 2);
                    w2v.Rotate(-rotationRatio * passi);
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

        //CENTRATURA DEL TESTO NELLA CORNICE
        //Agisce sull'ultimo testo toccato col mouse (all'inizio il nome). La posizione e' il centro del testo.
        private tipoMovimentoMouse ultimoTestoSelezionato = tipoMovimentoMouse.SpostaNome;
        private void CentraTesto(bool orizzontale, bool verticale)
        {
            tipoMovimentoMouse t = ultimoTestoSelezionato;
            if (t != tipoMovimentoMouse.SpostaNome && !CBX_Statistiche.Checked)
                t = tipoMovimentoMouse.SpostaNome;
            float cx = PictBox.Width / 2.0f;
            float cy = PictBox.Height / 2.0f;
            switch (t)
            {
                case tipoMovimentoMouse.SpostaDataNascita: posizioneDataNascita = Centrato(posizioneDataNascita, cx, cy, orizzontale, verticale); break;
                case tipoMovimentoMouse.SpostaSquadra: posizioneSquadra = Centrato(posizioneSquadra, cx, cy, orizzontale, verticale); break;
                case tipoMovimentoMouse.SpostaPeso: posizionePeso = Centrato(posizionePeso, cx, cy, orizzontale, verticale); break;
                case tipoMovimentoMouse.SpostaAltezza: posizioneAltezza = Centrato(posizioneAltezza, cx, cy, orizzontale, verticale); break;
                default: posizioneNome = Centrato(posizioneNome, cx, cy, orizzontale, verticale); break;
            }
            SalvaPosizioniTesti();
            PictBox.Invalidate();
        }
        private static PointF Centrato(PointF p, float cx, float cy, bool orizzontale, bool verticale)
        {
            return new PointF(orizzontale ? cx : p.X, verticale ? cy : p.Y);
        }
        private void SalvaPosizioniTesti()
        {
            Properties.Settings.Default.PosizioneNomeX = posizioneNome.X;
            Properties.Settings.Default.PosizioneNomeY = posizioneNome.Y;
            Properties.Settings.Default.PosizioneDataNascitaX = posizioneDataNascita.X;
            Properties.Settings.Default.PosizioneDataNascitaY = posizioneDataNascita.Y;
            Properties.Settings.Default.PosizioneSquadraX = posizioneSquadra.X;
            Properties.Settings.Default.PosizioneSquadraY = posizioneSquadra.Y;
            Properties.Settings.Default.PosizioneAltezzaX = posizioneAltezza.X;
            Properties.Settings.Default.PosizioneAltezzaY = posizioneAltezza.Y;
            Properties.Settings.Default.PosizionePesoX = posizionePeso.X;
            Properties.Settings.Default.PosizionePesoY = posizionePeso.Y;
            Properties.Settings.Default.Save();
        }
        private void BTN_CentraOrizzontale_Click(object sender, EventArgs e)
        {
            CentraTesto(true, false);
        }
        private void BTN_CentraVerticale_Click(object sender, EventArgs e)
        {
            CentraTesto(false, true);
        }
        //COLORE SFONDO
        //il pulsante mostra il colore di sfondo in uso, come quelli del nome e delle statistiche
        private void AggiornaPulsanteSfondo()
        {
            BTN_ColoreSfondo.BackColor = coloreSfondo;
        }

        private void BTN_CancellaSfondo_Click(object sender, EventArgs e)
        {
            coloreSfondo = Color.White;
            AggiornaPulsanteSfondo();
            Properties.Settings.Default.ColoreSfondo = coloreSfondo;
            Properties.Settings.Default.Save();
            PictBox.Invalidate();
        }

        private void BTN_ColoreSfondo_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();
            cd.Color = coloreSfondo;
            if(cd.ShowDialog() == DialogResult.OK)
            {
                coloreSfondo = cd.Color;
                AggiornaPulsanteSfondo();
                PictBox.Invalidate();
                Properties.Settings.Default.ColoreSfondo = coloreSfondo;
                Properties.Settings.Default.Save();
            }
        }

        //RESET FOTO GIOCATORE

        //adatta la foto alla cornice: i testi non si toccano
        private void BTN_Adatta_Click(object sender, EventArgs e)
        {
            if (Giocatore != null && !fotoBloccata)
                resetPosizioneGiocatore();
        }

        //riporta i testi nelle posizioni predefinite (e le salva): la foto non si tocca
        private void BTN_PosizioniTesti_Click(object sender, EventArgs e)
        {
            DialogResult risposta = MessageBox.Show("Ripristinare le posizioni predefinite dei testi?\r\nLe posizioni attuali di nome e statistiche andranno perse.",
                "Posizioni testi", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (risposta != DialogResult.Yes)
                return;

            ImpostaPosizioniPredefiniteTesti();
        }

        //true al primo avvio, finche' i testi non hanno una posizione
        private bool posizioniTestiDaImpostare = false;

        private void ImpostaPosizioniPredefiniteTesti()
        {
            resetPosizioneNome();
            resetPosizioneDataNascita();
            resetPosizioneSquadra();
            resetPosizioneAltezza();
            resetPosizionePeso();
            Properties.Settings.Default.PrimaConfigurazione = false;
            Properties.Settings.Default.Save();
            PictBox.Invalidate();
        }

        //BLOCCO DELLA FOTO

        private bool fotoBloccata = false;

        private void BTN_BloccaFoto_CheckedChanged(object sender, EventArgs e)
        {
            fotoBloccata = BTN_BloccaFoto.Checked;
            BTN_BloccaFoto.Text = fotoBloccata ? "\uE72E" : "\uE785";
            //foto bloccata: pulsante rosso, cosi' si vede subito
            if (fotoBloccata)
            {
                BTN_BloccaFoto.BackColor = Color.IndianRed;
                BTN_BloccaFoto.ForeColor = Color.White;
            }
            else
            {
                BTN_BloccaFoto.BackColor = Color.FromArgb(253, 236, 214);
                BTN_BloccaFoto.ForeColor = Color.FromArgb(0, 84, 166);
            }
            stopTimer();

            //con la foto bloccata zoom, rotazione e adattamento non servono
            BTN_ZoomIN.Enabled = !fotoBloccata;
            BTN_ZoomOut.Enabled = !fotoBloccata;
            BTN_Antiorario.Enabled = !fotoBloccata;
            BTN_Orario.Enabled = !fotoBloccata;
            BTN_Adatta.Enabled = !fotoBloccata;

            LBL_Stato.Text = fotoBloccata
                ? "Foto bloccata: si possono spostare solo i testi."
                : "Trascina i testi sull'anteprima per spostarli.";
        }

        //INQUADRATURA DELLA FOTO

        //posizione e zoom attuali della foto, relativi all'anteprima (null se non c'e' una foto)
        private PhotoPlacement? CatturaInquadratura()
        {
            if (Giocatore == null || PictBox.Width <= 0 || PictBox.Height <= 0)
                return null;

            float[] m = w2v.Elements;
            double scala = PreviewSizing.ViewScale(m[0], m[1]);

            //centro della foto, dal mondo alla vista
            PointF[] centro = { new PointF(posizioneGiocatore.X + Giocatore.Width / 2.0f, posizioneGiocatore.Y + Giocatore.Height / 2.0f) };
            w2v.TransformPoints(centro);

            return PhotoPlacement.Registra(scala, centro[0].X, centro[0].Y, PictBox.Width, PictBox.Height, Giocatore.Width, Giocatore.Height);
        }

        //mette la foto attuale nell'inquadratura data, senza rotazione
        private void ApplicaInquadratura(PhotoPlacement inquadratura)
        {
            if (Giocatore == null || PictBox.Width <= 0 || PictBox.Height <= 0)
                return;

            double scala, centroX, centroY;
            inquadratura.Applica(PictBox.Width, PictBox.Height, Giocatore.Width, Giocatore.Height, out scala, out centroX, out centroY);

            float s = Convert.ToSingle(scala);
            w2v.Dispose();
            v2w.Dispose();
            w2v = new Matrix();
            v2w = new Matrix();
            w2v.Scale(s, s);
            v2w.Scale(1.0f / s, 1.0f / s);

            //il centro della foto, dalla vista al mondo
            posizioneGiocatore = new Point(
                Convert.ToInt32(centroX / scala - Giocatore.Width / 2.0),
                Convert.ToInt32(centroY / scala - Giocatore.Height / 2.0));

            PictBox.Invalidate();
        }

        //ANTEPRIMA

        //l'anteprima ha la stessa proporzione della cornice e la finestra si adatta alla sua larghezza
        private void AdattaAnteprimaAllaCornice()
        {
            int altezzaDisponibile = pnlAnteprima.ClientSize.Height;

            //la finestra non deve uscire dallo schermo: in quel caso si riduce anche l'altezza dell'anteprima
            int bordiFinestra = this.Width - this.ClientSize.Width;
            Rectangle areaLavoro = Screen.FromControl(this).WorkingArea;
            int larghezzaMassima = areaLavoro.Width - bordiFinestra - pnlStrumenti.Width - pnlLaterale.Width;

            double proporzione = Convert.ToDouble(Cornice.Width) / Convert.ToDouble(Cornice.Height);
            int altezza = altezzaDisponibile;
            int larghezza = Convert.ToInt32(altezza * proporzione);
            if (larghezza > larghezzaMassima)
            {
                larghezza = larghezzaMassima;
                altezza = Convert.ToInt32(larghezza / proporzione);
            }
            larghezza = Math.Max(larghezza, 100);
            altezza = Math.Max(altezza, 100);

            this.ClientSize = new Size(pnlStrumenti.Width + larghezza + pnlLaterale.Width, this.ClientSize.Height);
            PictBox.Size = new Size(larghezza, altezza);
            PictBox.Location = new Point(0, (altezzaDisponibile - altezza) / 2);

            //se la finestra e' piu' larga di prima, tengo il bordo destro dentro lo schermo
            if (this.Right > areaLavoro.Right)
                this.Left = Math.Max(areaLavoro.Left, areaLavoro.Right - this.Width);
        }

        //testi sotto la finestra: foto corrente, nome del file che verra' salvato, misure di cornice e foto
        private void AggiornaInfoFoto()
        {
            if (Cornice != null && Giocatore != null)
                LBL_InfoImmagini.Text = "Cornice " + Cornice.Width + " x " + Cornice.Height + " px   |   Foto " + Giocatore.Width + " x " + Giocatore.Height + " px";
            else if (Cornice != null)
                LBL_InfoImmagini.Text = "Cornice " + Cornice.Width + " x " + Cornice.Height + " px";
            else
                LBL_InfoImmagini.Text = "";

            if (Giocatore == null || string.IsNullOrEmpty(pathGiocatore))
            {
                LBL_NumeroFoto.Text = "";
                LBL_FileFoto.Text = "";
                LBL_NomeSalvataggio.Text = "";
                return;
            }

            LBL_NumeroFoto.Text = elencoPathGiocatori.Length > 0
                ? "Foto " + (selectedGiocatore + 1) + " di " + elencoPathGiocatori.Length
                : "Foto singola";
            LBL_FileFoto.Text = Path.GetFileName(pathGiocatore);

            //in modalita' cartella il formato e' quello scelto; in modalita' singola lo sceglie la finestra di salvataggio
            string nome = Path.GetFileNameWithoutExtension(CalcolaNomeFile(pathGiocatore, TBX_AggiuntaNomeFile.Text));
            if (RDB_Cartella.Checked)
            {
                string[] estensioni = { ".png", ".jpg", ".bmp" };
                int i = CBX_FormatoEsportazioneBatch.SelectedIndex;
                nome += estensioni[(i >= 0 && i < estensioni.Length) ? i : 0];
            }
            LBL_NomeSalvataggio.Text = "Verrà salvato come: " + nome;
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
                //nessuna finestra da chiudere dopo ogni foto: l'esito si legge nella barra sotto la finestra
                LBL_Stato.Text = "Salvato: " + Path.GetFileName(path);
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

        private const int intervalloTimer = 50;
        private const int ritardoRipetizione = 400;

        //my_tick riceve il numero di "passi": 1 e' il passo normale (un intervallo del timer).
        //Se il PC e' lento e il disegno richiede piu' tempo, il passo e' piu' grande (fino a un massimo),
        //cosi' zoom e rotazione hanno la stessa velocita' su ogni computer.
        private void startTimer(Action<float> my_tick)
        {
            //un solo timer alla volta: quello precedente viene fermato e liberato
            if (t != null)
            {
                t.Stop();
                t.Dispose();
            }
            t = new Timer();
            //la ripetizione parte solo se il pulsante resta premuto: un clic normale fa un solo passo
            t.Interval = ritardoRipetizione;

            Stopwatch cronometro = Stopwatch.StartNew();
            double ultimoTick = 0;
            t.Tick += (s, e) =>
            {
                if (t.Interval != intervalloTimer)
                {
                    //finito il ritardo: da qui si ripete a passo regolare
                    t.Interval = intervalloTimer;
                    cronometro.Restart();
                    ultimoTick = 0;
                    return;
                }
                double adesso = cronometro.Elapsed.TotalMilliseconds;
                float passi = (float)Math.Min(4.0, Math.Max(0.0, (adesso - ultimoTick) / intervalloTimer));
                ultimoTick = adesso;
                my_tick(passi);
            };
            t.Start();
            //ESEGUO IL TICK SUBITO LA PRIMA VOLTA
            my_tick(1.0f);
        }

        private void stopTimer()
        {
            if(t != null)
                t.Stop();
        }

        //GESTIONE NOME GICATORE

        private Font fontNome = new Font("Arial", 24);
        private Color coloreNome = Color.Black;
        private float bordoNomeSpessore = 0f;
        private Color coloreBordoNome = Color.White;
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

        private void NUD_BordoNome_ValueChanged(object sender, EventArgs e)
        {
            bordoNomeSpessore = (float)NUD_BordoNome.Value;
            Properties.Settings.Default.BordoNomeSpessore = bordoNomeSpessore;
            Properties.Settings.Default.Save();
            PictBox.Invalidate();
        }
        private void BTN_ColoreBordoNome_Click(object sender, EventArgs e)
        {
            using (ColorDialog cd = new ColorDialog())
            {
                cd.Color = coloreBordoNome;
                if (cd.ShowDialog() == DialogResult.OK)
                {
                    coloreBordoNome = cd.Color;
                    BTN_ColoreBordoNome.BackColor = cd.Color;
                    PictBox.Invalidate();
                    Properties.Settings.Default.ColoreBordoNome = coloreBordoNome;
                    Properties.Settings.Default.Save();
                }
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
            Properties.Settings.Default.NomeAttivo = CBX_NomeGiocatore.Checked;
            Properties.Settings.Default.Save();
            PictBox.Invalidate();
        }

        private void resetPosizioneNome()
        {
            calcolaDimTesto();
            posizioneNome = new Point(PictBox.Width / 2, PictBox.Height / 2);
            Properties.Settings.Default.PosizioneNomeX = posizioneNome.X;
            Properties.Settings.Default.PosizioneNomeY = posizioneNome.Y;
            Properties.Settings.Default.Save();
        }

        private void calcolaDimTesto()
        {
            using (Graphics gv = this.CreateGraphics())
            using (Font fp = CardRenderer.FontPx(fontNome))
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

            AggiornaInfoFoto();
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
                CaricaDallaLista(1);
            }
        }
        private void PrecedenteGiocatore()
        {
            if (elencoPathGiocatori.Length > 0)
            {
                selectedGiocatore = (selectedGiocatore == 0) ? elencoPathGiocatori.Length - 1 : selectedGiocatore - 1 ;
                CaricaDallaLista(-1);
            }
        }
        //Carica la foto selezionata. Se il file non esiste piu' (cancellato o spostato dopo la scelta della cartella)
        //lo toglie dall'elenco e passa alla foto vicina nella direzione indicata (1 avanti, -1 indietro).
        private void CaricaDallaLista(int direzione)
        {
            int saltate = 0;
            while (elencoPathGiocatori.Length > 0)
            {
                if (selectedGiocatore >= elencoPathGiocatori.Length)
                    selectedGiocatore = 0;
                string path = elencoPathGiocatori[selectedGiocatore];
                if (File.Exists(path) && loadGiocatore(path))
                    break;
                if (File.Exists(path))
                    break; //errore diverso da "file mancante": gia' segnalato all'utente
                //tolgo il file mancante dall'elenco
                elencoPathGiocatori = elencoPathGiocatori.Where((p, i) => i != selectedGiocatore).ToArray();
                saltate++;
                if (direzione < 0)
                    selectedGiocatore = (selectedGiocatore == 0) ? elencoPathGiocatori.Length - 1 : selectedGiocatore - 1;
                //in avanti l'indice punta gia' alla foto seguente
            }
            if (elencoPathGiocatori.Length == 0 && saltate > 0)
                MessageBox.Show("Le foto della cartella non esistono più. Scegli di nuovo la cartella.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else if (saltate > 0)
                MessageBox.Show(saltate + " foto non trovate (cancellate o spostate): tolte dall'elenco.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Information);
            AggiornaInfoFoto();
        }        private string CalcolaNomeFile(string path, string aggiunta)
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
                using (Font fp = CardRenderer.FontPx(fontStatistiche)) dimDataNascita = gv.MeasureString(TBX_DataNascita.Text, fp);
                using (Font fp = CardRenderer.FontPx(fontPeso)) dimPeso = gv.MeasureString(TBX_Peso.Text, fp);
                using (Font fp = CardRenderer.FontPx(fontAltezza)) dimAltezza = gv.MeasureString(TBX_Altezza.Text, fp);
                using (Font fp = CardRenderer.FontPx(fontSquadra)) dimSquadra = gv.MeasureString(TBX_Squadra.Text, fp);
            }
        }

        //posizioni predefinite: nome al centro della cornice, statistiche centrate e una sotto l'altra sotto il nome (squadra, data, peso, altezza)
        private int YStatistica(int riga)
        {
            calcolaDimTesto();
            float altezzaRiga = dimSquadra.Height;
            return Convert.ToInt32(PictBox.Height / 2.0f + dimNome.Height / 2.0f + altezzaRiga * (riga + 0.5f));
        }
        private void resetPosizioneDataNascita()
        {
            calcolaDimStatistiche();
            posizioneDataNascita = new Point(PictBox.Width / 2, YStatistica(1));
            Properties.Settings.Default.PosizioneDataNascitaX = posizioneDataNascita.X;
            Properties.Settings.Default.PosizioneDataNascitaY = posizioneDataNascita.Y;
            Properties.Settings.Default.Save();
        }

        private void resetPosizioneSquadra()
        {
            calcolaDimStatistiche();
            posizioneSquadra = new Point(PictBox.Width / 2, YStatistica(0));
            Properties.Settings.Default.PosizioneSquadraX = posizioneSquadra.X;
            Properties.Settings.Default.PosizioneSquadraY = posizioneSquadra.Y;
            Properties.Settings.Default.Save();
        }

        private void resetPosizionePeso()
        {
            calcolaDimStatistiche();
            posizionePeso = new Point(PictBox.Width / 2, YStatistica(2));
            Properties.Settings.Default.PosizionePesoX = posizionePeso.X;
            Properties.Settings.Default.PosizionePesoY = posizionePeso.Y;
            Properties.Settings.Default.Save();
        }

        private void resetPosizioneAltezza()
        {
            calcolaDimStatistiche();
            posizioneAltezza = new Point(PictBox.Width / 2, YStatistica(3));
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
            Properties.Settings.Default.StatisticheAttive = CBX_Statistiche.Checked;
            Properties.Settings.Default.Save();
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
