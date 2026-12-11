using System.Drawing;
using System.Windows.Forms;

namespace LDCornici
{
    partial class InserimentoCornice_Form
    {
        /// <summary>
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione Windows Form

        /// <summary>
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InserimentoCornice_Form));
            this.pnlAnteprima = new Panel();
            this.PictBox = new PictureBox();
            this.pnlLaterale = new Panel();
            this.tabControl = new TabControl();
            this.tabTesto = new TabPage();
            this.GBX_NomeGiocatore = new GroupBox();
            this.CBX_NomeGiocatore = new CheckBox();
            this.RDB_NomeGiocatoreFile = new RadioButton();
            this.RDB_NomeGiocatorePersonalizzato = new RadioButton();
            this.BTN_ColoreNome = new Button();
            this.TBX_NomeGiocatore = new TextBox();
            this.BTN_FontNome = new Button();
            this.LBL_BordoNome = new Label();
            this.NUD_BordoNome = new NumericUpDown();
            this.BTN_ColoreBordoNome = new Button();
            this.GBX_Statistiche = new GroupBox();
            this.CBX_Statistiche = new CheckBox();
            this.RDB_StatisticheFile = new RadioButton();
            this.RDB_StatistichePersonalizzate = new RadioButton();
            this.BTN_ColoreStatistiche = new Button();
            this.LBL_CampoSquadra = new Label();
            this.TBX_Squadra = new TextBox();
            this.BTN_FontSquadra = new Button();
            this.LBL_CampoNascita = new Label();
            this.TBX_DataNascita = new TextBox();
            this.BTN_FontDataNascita = new Button();
            this.LBL_CampoPeso = new Label();
            this.TBX_Peso = new TextBox();
            this.BTN_Peso = new Button();
            this.LBL_CampoAltezza = new Label();
            this.TBX_Altezza = new TextBox();
            this.BTN_Altezza = new Button();
            this.BTN_PosizioniTesti = new Button();
            this.label3 = new Label();
        this.BTN_GuidaNomeFile = new Button();
            this.tabEsporta = new TabPage();
            this.GBX_Dimensione = new GroupBox();
            this.NUD_PercentualeEsportazione = new NumericUpDown();
            this.label1 = new Label();
            this.LBL_Larghezza = new Label();
            this.LBL_Altezza = new Label();
            this.LBL_FormatoEsportazione = new Label();
            this.CBX_FormatoEsportazioneBatch = new ComboBox();
            this.GBX_OpzioniNomeFile = new GroupBox();
            this.RDB_Prima = new RadioButton();
            this.RDB_Dopo = new RadioButton();
            this.RDB_NonAggiungere = new RadioButton();
            this.TBX_AggiuntaNomeFile = new TextBox();
            this.pnlAzioni = new Panel();
            this.BTN_Indietro = new Button();
            this.BTN_Avanti = new Button();
            this.LBL_NumeroFoto = new Label();
            this.LBL_FileFoto = new Label();
            this.LBL_NomeSalvataggio = new Label();
            this.BTN_SalvaEAvanti = new Button();
            this.BTN_Esporta = new Button();
            this.pnlFile = new Panel();
            this.GBX_Cornice = new GroupBox();
            this.TBX_FileCornice = new TextBox();
            this.BTN_FileCornice = new Button();
            this.GBX_Giocatore = new GroupBox();
            this.RDB_Singola = new RadioButton();
            this.RDB_Cartella = new RadioButton();
            this.TBX_FileGiocatore = new TextBox();
            this.BTN_FileGiocatore = new Button();
            this.GBX_Sfondo = new GroupBox();
            this.LBL_Sfondo = new Label();
            this.SEP_Strumenti1 = new Label();
            this.SEP_Strumenti2 = new Label();
            this.BTN_ColoreSfondo = new Button();
            this.BTN_CancellaSfondo = new Button();
            this.pnlStrumenti = new Panel();
            this.BTN_ZoomIN = new Button();
            this.BTN_CentraOrizzontale = new Button();
            this.BTN_CentraVerticale = new Button();
            this.BTN_ZoomOut = new Button();
            this.BTN_Antiorario = new Button();
            this.BTN_Orario = new Button();
            this.BTN_Adatta = new Button();
            this.BTN_BloccaFoto = new CheckBox();
            this.statusStrip = new StatusStrip();
            this.LBL_Stato = new ToolStripStatusLabel();
            this.LBL_InfoImmagini = new ToolStripStatusLabel();
            this.pnlAnteprima.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PictBox)).BeginInit();
            this.pnlLaterale.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.tabTesto.SuspendLayout();
            this.GBX_NomeGiocatore.SuspendLayout();
            this.GBX_Statistiche.SuspendLayout();
            this.tabEsporta.SuspendLayout();
            this.GBX_Dimensione.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NUD_PercentualeEsportazione)).BeginInit();
            this.GBX_OpzioniNomeFile.SuspendLayout();
            this.pnlAzioni.SuspendLayout();
            this.pnlFile.SuspendLayout();
            this.GBX_Cornice.SuspendLayout();
            this.GBX_Giocatore.SuspendLayout();
            this.pnlStrumenti.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlAnteprima
            // 
            this.pnlAnteprima.BackColor = Color.Gainsboro;
            this.pnlAnteprima.Controls.Add(this.PictBox);
            this.pnlAnteprima.Dock = DockStyle.Fill;
            this.pnlAnteprima.Name = "pnlAnteprima";
            this.pnlAnteprima.TabIndex = 0;
            // 
            // PictBox
            // 
            this.PictBox.BackColor = SystemColors.Window;
            this.PictBox.BorderStyle = BorderStyle.None;
            this.PictBox.Cursor = Cursors.SizeAll;
            this.PictBox.InitialImage = null;
            this.PictBox.Location = new Point(0, 0);
            this.PictBox.Name = "PictBox";
            this.PictBox.Size = new Size(445, 618);
            this.PictBox.TabIndex = 0;
            this.PictBox.TabStop = false;
            this.PictBox.Paint += new PaintEventHandler(this.PictBox_Paint);
            this.PictBox.MouseDown += new MouseEventHandler(this.PictBox_MouseDown);
            this.PictBox.MouseMove += new MouseEventHandler(this.PictBox_MouseMove);
            this.PictBox.MouseUp += new MouseEventHandler(this.PictBox_MouseUp);
            // 
            // pnlLaterale
            // 
            this.pnlLaterale.Controls.Add(this.tabControl);
            this.pnlLaterale.Controls.Add(this.pnlAzioni);
            this.pnlLaterale.Controls.Add(this.pnlFile);
            this.pnlLaterale.Dock = DockStyle.Right;
            this.pnlLaterale.Name = "pnlLaterale";
            this.pnlLaterale.Padding = new Padding(8, 4, 8, 4);
            this.pnlLaterale.Size = new Size(380, 618);
            this.pnlLaterale.TabIndex = 1;
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabTesto);
            this.tabControl.Controls.Add(this.tabEsporta);
            this.tabControl.Dock = DockStyle.Fill;
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.TabIndex = 2;
            // 
            // tabTesto
            // 
            this.tabTesto.Controls.Add(this.GBX_NomeGiocatore);
            this.tabTesto.Controls.Add(this.GBX_Statistiche);
            this.tabTesto.Controls.Add(this.BTN_PosizioniTesti);
            this.tabTesto.Controls.Add(this.label3);
            this.tabTesto.Controls.Add(this.BTN_GuidaNomeFile);
            this.tabTesto.Name = "tabTesto";
            this.tabTesto.Padding = new Padding(3);
            this.tabTesto.TabIndex = 0;
            this.tabTesto.Text = "Testo";
            this.tabTesto.UseVisualStyleBackColor = true;
            // 
            // GBX_NomeGiocatore
            // 
            this.GBX_NomeGiocatore.Controls.Add(this.CBX_NomeGiocatore);
            this.GBX_NomeGiocatore.Controls.Add(this.RDB_NomeGiocatoreFile);
            this.GBX_NomeGiocatore.Controls.Add(this.RDB_NomeGiocatorePersonalizzato);
            this.GBX_NomeGiocatore.Controls.Add(this.BTN_ColoreNome);
            this.GBX_NomeGiocatore.Controls.Add(this.TBX_NomeGiocatore);
            this.GBX_NomeGiocatore.Controls.Add(this.BTN_FontNome);
            this.GBX_NomeGiocatore.Controls.Add(this.LBL_BordoNome);
            this.GBX_NomeGiocatore.Controls.Add(this.NUD_BordoNome);
            this.GBX_NomeGiocatore.Controls.Add(this.BTN_ColoreBordoNome);
            this.GBX_NomeGiocatore.Location = new Point(4, 4);
            this.GBX_NomeGiocatore.Name = "GBX_NomeGiocatore";
            this.GBX_NomeGiocatore.Size = new Size(338, 100);
            this.GBX_NomeGiocatore.TabIndex = 0;
            this.GBX_NomeGiocatore.TabStop = false;
            this.GBX_NomeGiocatore.Text = "Nome Giocatore";
            // 
            // CBX_NomeGiocatore
            // 
            this.CBX_NomeGiocatore.AutoSize = true;
            this.CBX_NomeGiocatore.Checked = true;
            this.CBX_NomeGiocatore.CheckState = CheckState.Checked;
            this.CBX_NomeGiocatore.Cursor = Cursors.Hand;
            this.CBX_NomeGiocatore.Location = new Point(8, 18);
            this.CBX_NomeGiocatore.Name = "CBX_NomeGiocatore";
            this.CBX_NomeGiocatore.Size = new Size(53, 17);
            this.CBX_NomeGiocatore.TabIndex = 0;
            this.CBX_NomeGiocatore.TabStop = false;
            this.CBX_NomeGiocatore.Text = "Attiva";
            this.CBX_NomeGiocatore.UseVisualStyleBackColor = true;
            this.CBX_NomeGiocatore.CheckedChanged += new System.EventHandler(this.CBX_NomeGiocatore_CheckedChanged);
            // 
            // RDB_NomeGiocatoreFile
            // 
            this.RDB_NomeGiocatoreFile.AutoSize = true;
            this.RDB_NomeGiocatoreFile.Checked = true;
            this.RDB_NomeGiocatoreFile.Cursor = Cursors.Hand;
            this.RDB_NomeGiocatoreFile.Location = new Point(78, 18);
            this.RDB_NomeGiocatoreFile.Name = "RDB_NomeGiocatoreFile";
            this.RDB_NomeGiocatoreFile.Size = new Size(60, 17);
            this.RDB_NomeGiocatoreFile.TabIndex = 1;
            this.RDB_NomeGiocatoreFile.TabStop = true;
            this.RDB_NomeGiocatoreFile.Text = "Dal File";
            this.RDB_NomeGiocatoreFile.UseVisualStyleBackColor = true;
            this.RDB_NomeGiocatoreFile.CheckedChanged += new System.EventHandler(this.RBN_NomeGiocatoreFile_CheckedChanged);
            // 
            // RDB_NomeGiocatorePersonalizzato
            // 
            this.RDB_NomeGiocatorePersonalizzato.AutoSize = true;
            this.RDB_NomeGiocatorePersonalizzato.Cursor = Cursors.Hand;
            this.RDB_NomeGiocatorePersonalizzato.Location = new Point(150, 18);
            this.RDB_NomeGiocatorePersonalizzato.Name = "RDB_NomeGiocatorePersonalizzato";
            this.RDB_NomeGiocatorePersonalizzato.Size = new Size(93, 17);
            this.RDB_NomeGiocatorePersonalizzato.TabIndex = 2;
            this.RDB_NomeGiocatorePersonalizzato.Text = "Personalizzato";
            this.RDB_NomeGiocatorePersonalizzato.UseVisualStyleBackColor = true;
            // 
            // BTN_ColoreNome
            // 
            this.BTN_ColoreNome.BackColor = Color.Black;
            this.BTN_ColoreNome.Cursor = Cursors.Hand;
            this.BTN_ColoreNome.Location = new Point(296, 14);
            this.BTN_ColoreNome.Name = "BTN_ColoreNome";
            this.BTN_ColoreNome.Size = new Size(34, 24);
            this.BTN_ColoreNome.TabIndex = 3;
            this.BTN_ColoreNome.TabStop = false;
            this.BTN_ColoreNome.UseVisualStyleBackColor = false;
            this.BTN_ColoreNome.Click += new System.EventHandler(this.BTN_ColoreNome_Click);
            // 
            // TBX_NomeGiocatore
            // 
            this.TBX_NomeGiocatore.Location = new Point(8, 46);
            this.TBX_NomeGiocatore.Name = "TBX_NomeGiocatore";
            this.TBX_NomeGiocatore.ReadOnly = true;
            this.TBX_NomeGiocatore.Size = new Size(252, 20);
            this.TBX_NomeGiocatore.TabIndex = 4;
            this.TBX_NomeGiocatore.TabStop = false;
            this.TBX_NomeGiocatore.TextChanged += new System.EventHandler(this.TBX_NomeGiocatore_TextChanged);
            // 
            // BTN_FontNome
            // 
            this.BTN_FontNome.Cursor = Cursors.Hand;
            this.BTN_FontNome.Location = new Point(268, 44);
            this.BTN_FontNome.Name = "BTN_FontNome";
            this.BTN_FontNome.Size = new Size(62, 24);
            this.BTN_FontNome.TabIndex = 5;
            this.BTN_FontNome.TabStop = false;
            this.BTN_FontNome.Text = "Font...";
            this.BTN_FontNome.UseVisualStyleBackColor = true;
            this.BTN_FontNome.Click += new System.EventHandler(this.BTN_FontNome_Click);
            // 
            // LBL_BordoNome
            // 
            this.LBL_BordoNome.AutoSize = true;
            this.LBL_BordoNome.Location = new Point(8, 76);
            this.LBL_BordoNome.Name = "LBL_BordoNome";
            this.LBL_BordoNome.Size = new Size(70, 13);
            this.LBL_BordoNome.TabIndex = 6;
            this.LBL_BordoNome.Text = "Bordo testi (px):";
            // 
            // NUD_BordoNome
            // 
            this.NUD_BordoNome.DecimalPlaces = 1;
            this.NUD_BordoNome.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            this.NUD_BordoNome.Location = new Point(106, 72);
            this.NUD_BordoNome.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            this.NUD_BordoNome.Name = "NUD_BordoNome";
            this.NUD_BordoNome.Size = new Size(60, 20);
            this.NUD_BordoNome.TabIndex = 7;
            this.NUD_BordoNome.TabStop = false;
            this.NUD_BordoNome.ValueChanged += new System.EventHandler(this.NUD_BordoNome_ValueChanged);
            // 
            // BTN_ColoreBordoNome
            // 
            this.BTN_ColoreBordoNome.BackColor = Color.White;
            this.BTN_ColoreBordoNome.Cursor = Cursors.Hand;
            this.BTN_ColoreBordoNome.Location = new Point(174, 70);
            this.BTN_ColoreBordoNome.Name = "BTN_ColoreBordoNome";
            this.BTN_ColoreBordoNome.Size = new Size(34, 24);
            this.BTN_ColoreBordoNome.TabIndex = 8;
            this.BTN_ColoreBordoNome.TabStop = false;
            this.BTN_ColoreBordoNome.UseVisualStyleBackColor = false;
            this.BTN_ColoreBordoNome.Click += new System.EventHandler(this.BTN_ColoreBordoNome_Click);
            // 
            // GBX_Statistiche
            // 
            this.GBX_Statistiche.Controls.Add(this.CBX_Statistiche);
            this.GBX_Statistiche.Controls.Add(this.RDB_StatisticheFile);
            this.GBX_Statistiche.Controls.Add(this.RDB_StatistichePersonalizzate);
            this.GBX_Statistiche.Controls.Add(this.BTN_ColoreStatistiche);
            this.GBX_Statistiche.Controls.Add(this.LBL_CampoSquadra);
            this.GBX_Statistiche.Controls.Add(this.TBX_Squadra);
            this.GBX_Statistiche.Controls.Add(this.BTN_FontSquadra);
            this.GBX_Statistiche.Controls.Add(this.LBL_CampoNascita);
            this.GBX_Statistiche.Controls.Add(this.TBX_DataNascita);
            this.GBX_Statistiche.Controls.Add(this.BTN_FontDataNascita);
            this.GBX_Statistiche.Controls.Add(this.LBL_CampoPeso);
            this.GBX_Statistiche.Controls.Add(this.TBX_Peso);
            this.GBX_Statistiche.Controls.Add(this.BTN_Peso);
            this.GBX_Statistiche.Controls.Add(this.LBL_CampoAltezza);
            this.GBX_Statistiche.Controls.Add(this.TBX_Altezza);
            this.GBX_Statistiche.Controls.Add(this.BTN_Altezza);
            this.GBX_Statistiche.Location = new Point(4, 108);
            this.GBX_Statistiche.Name = "GBX_Statistiche";
            this.GBX_Statistiche.Size = new Size(338, 148);
            this.GBX_Statistiche.TabIndex = 1;
            this.GBX_Statistiche.TabStop = false;
            this.GBX_Statistiche.Text = "Statistiche e Squadra";
            // 
            // CBX_Statistiche
            // 
            this.CBX_Statistiche.AutoSize = true;
            this.CBX_Statistiche.Cursor = Cursors.Hand;
            this.CBX_Statistiche.Location = new Point(8, 18);
            this.CBX_Statistiche.Name = "CBX_Statistiche";
            this.CBX_Statistiche.Size = new Size(53, 17);
            this.CBX_Statistiche.TabIndex = 0;
            this.CBX_Statistiche.TabStop = false;
            this.CBX_Statistiche.Text = "Attiva";
            this.CBX_Statistiche.UseVisualStyleBackColor = true;
            this.CBX_Statistiche.CheckedChanged += new System.EventHandler(this.CBX_Statistiche_CheckedChanged);
            // 
            // RDB_StatisticheFile
            // 
            this.RDB_StatisticheFile.AutoSize = true;
            this.RDB_StatisticheFile.Checked = true;
            this.RDB_StatisticheFile.Cursor = Cursors.Hand;
            this.RDB_StatisticheFile.Location = new Point(78, 18);
            this.RDB_StatisticheFile.Name = "RDB_StatisticheFile";
            this.RDB_StatisticheFile.Size = new Size(60, 17);
            this.RDB_StatisticheFile.TabIndex = 1;
            this.RDB_StatisticheFile.TabStop = true;
            this.RDB_StatisticheFile.Text = "Dal File";
            this.RDB_StatisticheFile.UseVisualStyleBackColor = true;
            this.RDB_StatisticheFile.CheckedChanged += new System.EventHandler(this.RDB_StatisticheFile_CheckedChanged);
            // 
            // RDB_StatistichePersonalizzate
            // 
            this.RDB_StatistichePersonalizzate.AutoSize = true;
            this.RDB_StatistichePersonalizzate.Cursor = Cursors.Hand;
            this.RDB_StatistichePersonalizzate.Location = new Point(150, 18);
            this.RDB_StatistichePersonalizzate.Name = "RDB_StatistichePersonalizzate";
            this.RDB_StatistichePersonalizzate.Size = new Size(93, 17);
            this.RDB_StatistichePersonalizzate.TabIndex = 2;
            this.RDB_StatistichePersonalizzate.Text = "Personalizzato";
            this.RDB_StatistichePersonalizzate.UseVisualStyleBackColor = true;
            // 
            // BTN_ColoreStatistiche
            // 
            this.BTN_ColoreStatistiche.BackColor = Color.Black;
            this.BTN_ColoreStatistiche.Cursor = Cursors.Hand;
            this.BTN_ColoreStatistiche.Location = new Point(296, 14);
            this.BTN_ColoreStatistiche.Name = "BTN_ColoreStatistiche";
            this.BTN_ColoreStatistiche.Size = new Size(34, 24);
            this.BTN_ColoreStatistiche.TabIndex = 3;
            this.BTN_ColoreStatistiche.TabStop = false;
            this.BTN_ColoreStatistiche.UseVisualStyleBackColor = false;
            this.BTN_ColoreStatistiche.Click += new System.EventHandler(this.BTN_ColoreStatistiche_Click);
            // 
            // LBL_CampoSquadra
            // 
            this.LBL_CampoSquadra.AutoSize = true;
            this.LBL_CampoSquadra.Location = new Point(8, 51);
            this.LBL_CampoSquadra.Name = "LBL_CampoSquadra";
            this.LBL_CampoSquadra.TabIndex = 4;
            this.LBL_CampoSquadra.Text = "Squadra";
            // 
            // TBX_Squadra
            // 
            this.TBX_Squadra.Location = new Point(66, 48);
            this.TBX_Squadra.Name = "TBX_Squadra";
            this.TBX_Squadra.ReadOnly = true;
            this.TBX_Squadra.Size = new Size(198, 20);
            this.TBX_Squadra.TabIndex = 5;
            this.TBX_Squadra.TabStop = false;
            this.TBX_Squadra.TextChanged += new System.EventHandler(this.TBX_Squadra_TextChanged);
            // 
            // BTN_FontSquadra
            // 
            this.BTN_FontSquadra.Cursor = Cursors.Hand;
            this.BTN_FontSquadra.Location = new Point(270, 46);
            this.BTN_FontSquadra.Name = "BTN_FontSquadra";
            this.BTN_FontSquadra.Size = new Size(60, 24);
            this.BTN_FontSquadra.TabIndex = 6;
            this.BTN_FontSquadra.TabStop = false;
            this.BTN_FontSquadra.Text = "Font...";
            this.BTN_FontSquadra.UseVisualStyleBackColor = true;
            this.BTN_FontSquadra.Click += new System.EventHandler(this.BTN_FontSquadra_Click);
            // 
            // LBL_CampoNascita
            // 
            this.LBL_CampoNascita.AutoSize = true;
            this.LBL_CampoNascita.Location = new Point(8, 75);
            this.LBL_CampoNascita.Name = "LBL_CampoNascita";
            this.LBL_CampoNascita.TabIndex = 7;
            this.LBL_CampoNascita.Text = "Nascita";
            // 
            // TBX_DataNascita
            // 
            this.TBX_DataNascita.Location = new Point(66, 72);
            this.TBX_DataNascita.Name = "TBX_DataNascita";
            this.TBX_DataNascita.ReadOnly = true;
            this.TBX_DataNascita.Size = new Size(198, 20);
            this.TBX_DataNascita.TabIndex = 8;
            this.TBX_DataNascita.TabStop = false;
            this.TBX_DataNascita.TextChanged += new System.EventHandler(this.TBX_Statistiche_TextChanged);
            // 
            // BTN_FontDataNascita
            // 
            this.BTN_FontDataNascita.Cursor = Cursors.Hand;
            this.BTN_FontDataNascita.Location = new Point(270, 70);
            this.BTN_FontDataNascita.Name = "BTN_FontDataNascita";
            this.BTN_FontDataNascita.Size = new Size(60, 24);
            this.BTN_FontDataNascita.TabIndex = 9;
            this.BTN_FontDataNascita.TabStop = false;
            this.BTN_FontDataNascita.Text = "Font...";
            this.BTN_FontDataNascita.UseVisualStyleBackColor = true;
            this.BTN_FontDataNascita.Click += new System.EventHandler(this.BTN_FontStatistiche_Click);
            // 
            // LBL_CampoPeso
            // 
            this.LBL_CampoPeso.AutoSize = true;
            this.LBL_CampoPeso.Location = new Point(8, 99);
            this.LBL_CampoPeso.Name = "LBL_CampoPeso";
            this.LBL_CampoPeso.TabIndex = 10;
            this.LBL_CampoPeso.Text = "Peso";
            // 
            // TBX_Peso
            // 
            this.TBX_Peso.Location = new Point(66, 96);
            this.TBX_Peso.Name = "TBX_Peso";
            this.TBX_Peso.ReadOnly = true;
            this.TBX_Peso.Size = new Size(198, 20);
            this.TBX_Peso.TabIndex = 11;
            this.TBX_Peso.TabStop = false;
            this.TBX_Peso.TextChanged += new System.EventHandler(this.TBX_Peso_TextChanged);
            // 
            // BTN_Peso
            // 
            this.BTN_Peso.Cursor = Cursors.Hand;
            this.BTN_Peso.Location = new Point(270, 94);
            this.BTN_Peso.Name = "BTN_Peso";
            this.BTN_Peso.Size = new Size(60, 24);
            this.BTN_Peso.TabIndex = 12;
            this.BTN_Peso.TabStop = false;
            this.BTN_Peso.Text = "Font...";
            this.BTN_Peso.UseVisualStyleBackColor = true;
            this.BTN_Peso.Click += new System.EventHandler(this.BTN_Peso_Click);
            // 
            // LBL_CampoAltezza
            // 
            this.LBL_CampoAltezza.AutoSize = true;
            this.LBL_CampoAltezza.Location = new Point(8, 123);
            this.LBL_CampoAltezza.Name = "LBL_CampoAltezza";
            this.LBL_CampoAltezza.TabIndex = 13;
            this.LBL_CampoAltezza.Text = "Altezza";
            // 
            // TBX_Altezza
            // 
            this.TBX_Altezza.Location = new Point(66, 120);
            this.TBX_Altezza.Name = "TBX_Altezza";
            this.TBX_Altezza.ReadOnly = true;
            this.TBX_Altezza.Size = new Size(198, 20);
            this.TBX_Altezza.TabIndex = 14;
            this.TBX_Altezza.TabStop = false;
            this.TBX_Altezza.TextChanged += new System.EventHandler(this.TBX_Altezza_TextChanged);
            // 
            // BTN_Altezza
            // 
            this.BTN_Altezza.Cursor = Cursors.Hand;
            this.BTN_Altezza.Location = new Point(270, 118);
            this.BTN_Altezza.Name = "BTN_Altezza";
            this.BTN_Altezza.Size = new Size(60, 24);
            this.BTN_Altezza.TabIndex = 15;
            this.BTN_Altezza.TabStop = false;
            this.BTN_Altezza.Text = "Font...";
            this.BTN_Altezza.UseVisualStyleBackColor = true;
            this.BTN_Altezza.Click += new System.EventHandler(this.BTN_Altezza_Click);
            // 
            // BTN_PosizioniTesti
            // 
            this.BTN_PosizioniTesti.Cursor = Cursors.Hand;
            this.BTN_PosizioniTesti.Location = new Point(4, 262);
            this.BTN_PosizioniTesti.Name = "BTN_PosizioniTesti";
            this.BTN_PosizioniTesti.Size = new Size(190, 26);
            this.BTN_PosizioniTesti.TabIndex = 2;
            this.BTN_PosizioniTesti.TabStop = false;
            this.BTN_PosizioniTesti.Text = "Posizioni testi predefinite";
            this.BTN_PosizioniTesti.UseVisualStyleBackColor = true;
            this.BTN_PosizioniTesti.Click += new System.EventHandler(this.BTN_PosizioniTesti_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new Point(4, 292);
            this.label3.Name = "label3";
            this.label3.Size = new Size(279, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "<Nome>_<Squadra>_<Data Nascita>_<Peso>_<Altezza>";
            // 
            // BTN_GuidaNomeFile
            // 
            this.BTN_GuidaNomeFile.Cursor = Cursors.Hand;
            this.BTN_GuidaNomeFile.Location = new Point(200, 261);
            this.BTN_GuidaNomeFile.Name = "BTN_GuidaNomeFile";
            this.BTN_GuidaNomeFile.Size = new Size(24, 24);
            this.BTN_GuidaNomeFile.TabIndex = 4;
            this.BTN_GuidaNomeFile.Text = "?";
            this.BTN_GuidaNomeFile.UseVisualStyleBackColor = true;
            this.BTN_GuidaNomeFile.Click += new System.EventHandler(this.BTN_GuidaNomeFile_Click);
            // 
            // tabEsporta
            // 
            this.tabEsporta.Controls.Add(this.GBX_Dimensione);
            this.tabEsporta.Controls.Add(this.LBL_FormatoEsportazione);
            this.tabEsporta.Controls.Add(this.CBX_FormatoEsportazioneBatch);
            this.tabEsporta.Controls.Add(this.GBX_OpzioniNomeFile);
            this.tabEsporta.Name = "tabEsporta";
            this.tabEsporta.Padding = new Padding(3);
            this.tabEsporta.TabIndex = 1;
            this.tabEsporta.Text = "Esporta";
            this.tabEsporta.UseVisualStyleBackColor = true;
            // 
            // GBX_Dimensione
            // 
            this.GBX_Dimensione.Controls.Add(this.NUD_PercentualeEsportazione);
            this.GBX_Dimensione.Controls.Add(this.label1);
            this.GBX_Dimensione.Controls.Add(this.LBL_Larghezza);
            this.GBX_Dimensione.Controls.Add(this.LBL_Altezza);
            this.GBX_Dimensione.Location = new Point(4, 4);
            this.GBX_Dimensione.Name = "GBX_Dimensione";
            this.GBX_Dimensione.Size = new Size(338, 64);
            this.GBX_Dimensione.TabIndex = 0;
            this.GBX_Dimensione.TabStop = false;
            this.GBX_Dimensione.Text = "Dimensione";
            // 
            // NUD_PercentualeEsportazione
            // 
            this.NUD_PercentualeEsportazione.Cursor = Cursors.Hand;
            this.NUD_PercentualeEsportazione.DecimalPlaces = 1;
            this.NUD_PercentualeEsportazione.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            this.NUD_PercentualeEsportazione.Location = new Point(10, 24);
            this.NUD_PercentualeEsportazione.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.NUD_PercentualeEsportazione.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.NUD_PercentualeEsportazione.Name = "NUD_PercentualeEsportazione";
            this.NUD_PercentualeEsportazione.Size = new Size(84, 25);
            this.NUD_PercentualeEsportazione.TabIndex = 0;
            this.NUD_PercentualeEsportazione.TabStop = false;
            this.NUD_PercentualeEsportazione.TextAlign = HorizontalAlignment.Center;
            this.NUD_PercentualeEsportazione.UpDownAlign = LeftRightAlignment.Left;
            this.NUD_PercentualeEsportazione.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.NUD_PercentualeEsportazione.ValueChanged += new System.EventHandler(this.NUD_PercentualeEsportazione_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new Point(98, 27);
            this.label1.Name = "label1";
            this.label1.Size = new Size(22, 18);
            this.label1.TabIndex = 1;
            this.label1.Text = "%";
            // 
            // LBL_Larghezza
            // 
            this.LBL_Larghezza.AutoSize = true;
            this.LBL_Larghezza.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            this.LBL_Larghezza.Location = new Point(150, 16);
            this.LBL_Larghezza.Name = "LBL_Larghezza";
            this.LBL_Larghezza.Size = new Size(73, 16);
            this.LBL_Larghezza.TabIndex = 2;
            this.LBL_Larghezza.Text = "Larghezza:";
            // 
            // LBL_Altezza
            // 
            this.LBL_Altezza.AutoSize = true;
            this.LBL_Altezza.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            this.LBL_Altezza.Location = new Point(150, 36);
            this.LBL_Altezza.Name = "LBL_Altezza";
            this.LBL_Altezza.Size = new Size(54, 16);
            this.LBL_Altezza.TabIndex = 3;
            this.LBL_Altezza.Text = "Altezza:";
            // 
            // LBL_FormatoEsportazione
            // 
            this.LBL_FormatoEsportazione.AutoSize = true;
            this.LBL_FormatoEsportazione.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            this.LBL_FormatoEsportazione.Location = new Point(8, 84);
            this.LBL_FormatoEsportazione.Name = "LBL_FormatoEsportazione";
            this.LBL_FormatoEsportazione.Size = new Size(65, 16);
            this.LBL_FormatoEsportazione.TabIndex = 1;
            this.LBL_FormatoEsportazione.Text = "Formato";
            this.LBL_FormatoEsportazione.Visible = false;
            // 
            // CBX_FormatoEsportazioneBatch
            // 
            this.CBX_FormatoEsportazioneBatch.Cursor = Cursors.Hand;
            this.CBX_FormatoEsportazioneBatch.DropDownStyle = ComboBoxStyle.DropDownList;
            this.CBX_FormatoEsportazioneBatch.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            this.CBX_FormatoEsportazioneBatch.FormattingEnabled = true;
            this.CBX_FormatoEsportazioneBatch.Items.AddRange(new object[] {
            "png",
            "jpeg",
            "bmp"});
            this.CBX_FormatoEsportazioneBatch.Location = new Point(80, 80);
            this.CBX_FormatoEsportazioneBatch.Name = "CBX_FormatoEsportazioneBatch";
            this.CBX_FormatoEsportazioneBatch.Size = new Size(150, 24);
            this.CBX_FormatoEsportazioneBatch.TabIndex = 2;
            this.CBX_FormatoEsportazioneBatch.TabStop = false;
            this.CBX_FormatoEsportazioneBatch.Visible = false;
            // 
            // GBX_OpzioniNomeFile
            // 
            this.GBX_OpzioniNomeFile.Controls.Add(this.RDB_Prima);
            this.GBX_OpzioniNomeFile.Controls.Add(this.RDB_Dopo);
            this.GBX_OpzioniNomeFile.Controls.Add(this.RDB_NonAggiungere);
            this.GBX_OpzioniNomeFile.Controls.Add(this.TBX_AggiuntaNomeFile);
            this.GBX_OpzioniNomeFile.Location = new Point(4, 114);
            this.GBX_OpzioniNomeFile.Name = "GBX_OpzioniNomeFile";
            this.GBX_OpzioniNomeFile.Size = new Size(338, 72);
            this.GBX_OpzioniNomeFile.TabIndex = 3;
            this.GBX_OpzioniNomeFile.TabStop = false;
            this.GBX_OpzioniNomeFile.Text = "Opzioni Nome File";
            // 
            // RDB_Prima
            // 
            this.RDB_Prima.AutoSize = true;
            this.RDB_Prima.Checked = true;
            this.RDB_Prima.Location = new Point(8, 18);
            this.RDB_Prima.Name = "RDB_Prima";
            this.RDB_Prima.Size = new Size(51, 17);
            this.RDB_Prima.TabIndex = 0;
            this.RDB_Prima.TabStop = true;
            this.RDB_Prima.Text = "Prima";
            this.RDB_Prima.UseVisualStyleBackColor = true;
            // 
            // RDB_Dopo
            // 
            this.RDB_Dopo.AutoSize = true;
            this.RDB_Dopo.Location = new Point(70, 18);
            this.RDB_Dopo.Name = "RDB_Dopo";
            this.RDB_Dopo.Size = new Size(51, 17);
            this.RDB_Dopo.TabIndex = 1;
            this.RDB_Dopo.Text = "Dopo";
            this.RDB_Dopo.UseVisualStyleBackColor = true;
            // 
            // RDB_NonAggiungere
            // 
            this.RDB_NonAggiungere.AutoSize = true;
            this.RDB_NonAggiungere.Location = new Point(132, 18);
            this.RDB_NonAggiungere.Name = "RDB_NonAggiungere";
            this.RDB_NonAggiungere.Size = new Size(102, 17);
            this.RDB_NonAggiungere.TabIndex = 2;
            this.RDB_NonAggiungere.Text = "Non Aggiungere";
            this.RDB_NonAggiungere.UseVisualStyleBackColor = true;
            // 
            // TBX_AggiuntaNomeFile
            // 
            this.TBX_AggiuntaNomeFile.Location = new Point(8, 42);
            this.TBX_AggiuntaNomeFile.Name = "TBX_AggiuntaNomeFile";
            this.TBX_AggiuntaNomeFile.Size = new Size(320, 20);
            this.TBX_AggiuntaNomeFile.TabIndex = 3;
            this.TBX_AggiuntaNomeFile.Text = "FIGURINA-";
            // 
            // pnlAzioni
            // 
            this.pnlAzioni.Controls.Add(this.BTN_Indietro);
            this.pnlAzioni.Controls.Add(this.BTN_Avanti);
            this.pnlAzioni.Controls.Add(this.LBL_NumeroFoto);
            this.pnlAzioni.Controls.Add(this.LBL_FileFoto);
            this.pnlAzioni.Controls.Add(this.LBL_NomeSalvataggio);
            this.pnlAzioni.Controls.Add(this.BTN_SalvaEAvanti);
            this.pnlAzioni.Controls.Add(this.BTN_Esporta);
            this.pnlAzioni.Dock = DockStyle.Bottom;
            this.pnlAzioni.Name = "pnlAzioni";
            this.pnlAzioni.Size = new Size(364, 110);
            this.pnlAzioni.TabIndex = 1;
            // 
            // BTN_Indietro
            // 
            this.BTN_Indietro.BackColor = SystemColors.Control;
            this.BTN_Indietro.BackgroundImage = global::LDCornici.Properties.Resources.indietro;
            this.BTN_Indietro.BackgroundImageLayout = ImageLayout.Zoom;
            this.BTN_Indietro.Cursor = Cursors.Hand;
            this.BTN_Indietro.Location = new Point(0, 8);
            this.BTN_Indietro.Name = "BTN_Indietro";
            this.BTN_Indietro.Size = new Size(36, 36);
            this.BTN_Indietro.TabIndex = 0;
            this.BTN_Indietro.TabStop = false;
            this.BTN_Indietro.UseVisualStyleBackColor = false;
            this.BTN_Indietro.Visible = false;
            this.BTN_Indietro.Click += new System.EventHandler(this.BTN_Indietro_Click);
            // 
            // BTN_Avanti
            // 
            this.BTN_Avanti.BackColor = SystemColors.Control;
            this.BTN_Avanti.BackgroundImage = global::LDCornici.Properties.Resources.avanti;
            this.BTN_Avanti.BackgroundImageLayout = ImageLayout.Zoom;
            this.BTN_Avanti.Cursor = Cursors.Hand;
            this.BTN_Avanti.Location = new Point(42, 8);
            this.BTN_Avanti.Name = "BTN_Avanti";
            this.BTN_Avanti.Size = new Size(36, 36);
            this.BTN_Avanti.TabIndex = 1;
            this.BTN_Avanti.TabStop = false;
            this.BTN_Avanti.UseVisualStyleBackColor = false;
            this.BTN_Avanti.Visible = false;
            this.BTN_Avanti.Click += new System.EventHandler(this.BTN_Avanti_Click);
            // 
            // LBL_NumeroFoto
            // 
            this.LBL_NumeroFoto.AutoEllipsis = true;
            this.LBL_NumeroFoto.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            this.LBL_NumeroFoto.Location = new Point(86, 7);
            this.LBL_NumeroFoto.Name = "LBL_NumeroFoto";
            this.LBL_NumeroFoto.Size = new Size(276, 18);
            this.LBL_NumeroFoto.TabIndex = 2;
            // 
            // LBL_FileFoto
            // 
            this.LBL_FileFoto.AutoEllipsis = true;
            this.LBL_FileFoto.ForeColor = SystemColors.GrayText;
            this.LBL_FileFoto.Location = new Point(86, 26);
            this.LBL_FileFoto.Name = "LBL_FileFoto";
            this.LBL_FileFoto.Size = new Size(276, 16);
            this.LBL_FileFoto.TabIndex = 3;
            // 
            // LBL_NomeSalvataggio
            // 
            this.LBL_NomeSalvataggio.AutoEllipsis = true;
            this.LBL_NomeSalvataggio.Location = new Point(0, 48);
            this.LBL_NomeSalvataggio.Name = "LBL_NomeSalvataggio";
            this.LBL_NomeSalvataggio.Size = new Size(364, 16);
            this.LBL_NomeSalvataggio.TabIndex = 4;
            // 
            // BTN_SalvaEAvanti
            // 
            this.BTN_SalvaEAvanti.BackColor = SystemColors.Control;
            this.BTN_SalvaEAvanti.Cursor = Cursors.Hand;
            this.BTN_SalvaEAvanti.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            this.BTN_SalvaEAvanti.Location = new Point(0, 66);
            this.BTN_SalvaEAvanti.Name = "BTN_SalvaEAvanti";
            this.BTN_SalvaEAvanti.Size = new Size(364, 42);
            this.BTN_SalvaEAvanti.TabIndex = 5;
            this.BTN_SalvaEAvanti.TabStop = false;
            this.BTN_SalvaEAvanti.Text = "Salva e avanti";
            this.BTN_SalvaEAvanti.UseVisualStyleBackColor = false;
            this.BTN_SalvaEAvanti.Visible = false;
            this.BTN_SalvaEAvanti.Click += new System.EventHandler(this.BTN_SalvaEAvanti_Click);
            // 
            // BTN_Esporta
            // 
            this.BTN_Esporta.BackColor = SystemColors.Control;
            this.BTN_Esporta.Cursor = Cursors.Hand;
            this.BTN_Esporta.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            this.BTN_Esporta.Location = new Point(0, 66);
            this.BTN_Esporta.Name = "BTN_Esporta";
            this.BTN_Esporta.Size = new Size(364, 42);
            this.BTN_Esporta.TabIndex = 6;
            this.BTN_Esporta.TabStop = false;
            this.BTN_Esporta.Text = "Esporta...";
            this.BTN_Esporta.UseVisualStyleBackColor = false;
            this.BTN_Esporta.Click += new System.EventHandler(this.BTN_Esporta_Click);
            // 
            // pnlFile
            // 
            this.pnlFile.Controls.Add(this.GBX_Cornice);
            this.pnlFile.Controls.Add(this.GBX_Giocatore);
            this.pnlFile.Controls.Add(this.GBX_Sfondo);
            this.pnlFile.Dock = DockStyle.Top;
            this.pnlFile.Name = "pnlFile";
            this.pnlFile.Size = new Size(364, 188);
            this.pnlFile.TabIndex = 0;
            // 
            // GBX_Cornice
            // 
            this.GBX_Cornice.Controls.Add(this.TBX_FileCornice);
            this.GBX_Cornice.Controls.Add(this.BTN_FileCornice);
            this.GBX_Cornice.Location = new Point(0, 0);
            this.GBX_Cornice.Name = "GBX_Cornice";
            this.GBX_Cornice.Size = new Size(364, 58);
            this.GBX_Cornice.TabIndex = 0;
            this.GBX_Cornice.TabStop = false;
            this.GBX_Cornice.Text = "Cornice";
            // 
            // TBX_FileCornice
            // 
            this.TBX_FileCornice.BackColor = SystemColors.Window;
            this.TBX_FileCornice.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            this.TBX_FileCornice.Location = new Point(8, 21);
            this.TBX_FileCornice.Name = "TBX_FileCornice";
            this.TBX_FileCornice.ReadOnly = true;
            this.TBX_FileCornice.Size = new Size(296, 25);
            this.TBX_FileCornice.TabIndex = 0;
            this.TBX_FileCornice.TabStop = false;
            // 
            // BTN_FileCornice
            // 
            this.BTN_FileCornice.Cursor = Cursors.Hand;
            this.BTN_FileCornice.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            this.BTN_FileCornice.Location = new Point(310, 19);
            this.BTN_FileCornice.Name = "BTN_FileCornice";
            this.BTN_FileCornice.Size = new Size(46, 29);
            this.BTN_FileCornice.TabIndex = 1;
            this.BTN_FileCornice.TabStop = false;
            this.BTN_FileCornice.Text = "...";
            this.BTN_FileCornice.UseVisualStyleBackColor = true;
            this.BTN_FileCornice.Click += new System.EventHandler(this.BTN_FileCornice_Click);
            // 
            // GBX_Giocatore
            // 
            this.GBX_Giocatore.Controls.Add(this.RDB_Singola);
            this.GBX_Giocatore.Controls.Add(this.RDB_Cartella);
            this.GBX_Giocatore.Controls.Add(this.TBX_FileGiocatore);
            this.GBX_Giocatore.Controls.Add(this.BTN_FileGiocatore);
            this.GBX_Giocatore.Enabled = false;
            this.GBX_Giocatore.Location = new Point(0, 60);
            this.GBX_Giocatore.Name = "GBX_Giocatore";
            this.GBX_Giocatore.Size = new Size(364, 84);
            this.GBX_Giocatore.TabIndex = 1;
            this.GBX_Giocatore.TabStop = false;
            this.GBX_Giocatore.Text = "Foto Giocatore";
            // 
            // RDB_Singola
            // 
            this.RDB_Singola.AutoSize = true;
            this.RDB_Singola.Checked = true;
            this.RDB_Singola.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            this.RDB_Singola.Location = new Point(8, 18);
            this.RDB_Singola.Name = "RDB_Singola";
            this.RDB_Singola.Size = new Size(60, 17);
            this.RDB_Singola.TabIndex = 0;
            this.RDB_Singola.TabStop = true;
            this.RDB_Singola.Text = "Singola";
            this.RDB_Singola.UseVisualStyleBackColor = true;
            this.RDB_Singola.CheckedChanged += new System.EventHandler(this.CBX_Singola_CheckedChanged);
            // 
            // RDB_Cartella
            // 
            this.RDB_Cartella.AutoSize = true;
            this.RDB_Cartella.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            this.RDB_Cartella.Location = new Point(100, 18);
            this.RDB_Cartella.Name = "RDB_Cartella";
            this.RDB_Cartella.Size = new Size(97, 17);
            this.RDB_Cartella.TabIndex = 1;
            this.RDB_Cartella.Text = "Cartella [Batch]";
            this.RDB_Cartella.UseVisualStyleBackColor = true;
            // 
            // TBX_FileGiocatore
            // 
            this.TBX_FileGiocatore.BackColor = SystemColors.Window;
            this.TBX_FileGiocatore.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            this.TBX_FileGiocatore.Location = new Point(8, 48);
            this.TBX_FileGiocatore.Name = "TBX_FileGiocatore";
            this.TBX_FileGiocatore.ReadOnly = true;
            this.TBX_FileGiocatore.Size = new Size(296, 25);
            this.TBX_FileGiocatore.TabIndex = 2;
            this.TBX_FileGiocatore.TabStop = false;
            // 
            // BTN_FileGiocatore
            // 
            this.BTN_FileGiocatore.Cursor = Cursors.Hand;
            this.BTN_FileGiocatore.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            this.BTN_FileGiocatore.Location = new Point(310, 46);
            this.BTN_FileGiocatore.Name = "BTN_FileGiocatore";
            this.BTN_FileGiocatore.Size = new Size(46, 29);
            this.BTN_FileGiocatore.TabIndex = 3;
            this.BTN_FileGiocatore.TabStop = false;
            this.BTN_FileGiocatore.Text = "...";
            this.BTN_FileGiocatore.UseVisualStyleBackColor = true;
            this.BTN_FileGiocatore.Click += new System.EventHandler(this.BTN_FileGiocatore_Click);
            // 
            // GBX_Sfondo
            // 
            this.GBX_Sfondo.Controls.Add(this.LBL_Sfondo);
            this.GBX_Sfondo.Controls.Add(this.BTN_CancellaSfondo);
            this.GBX_Sfondo.Controls.Add(this.BTN_ColoreSfondo);
            this.GBX_Sfondo.Location = new Point(0, 146);
            this.GBX_Sfondo.Name = "GBX_Sfondo";
            this.GBX_Sfondo.Size = new Size(364, 40);
            this.GBX_Sfondo.TabIndex = 2;
            this.GBX_Sfondo.TabStop = false;
            this.GBX_Sfondo.Text = "Sfondo";
            // 
            // LBL_Sfondo
            // 
            this.LBL_Sfondo.AutoSize = true;
            this.LBL_Sfondo.Location = new Point(8, 18);
            this.LBL_Sfondo.Name = "LBL_Sfondo";
            this.LBL_Sfondo.Text = "Colore dello sfondo dietro la foto";
            // 
            // BTN_ColoreSfondo
            // 
            this.BTN_ColoreSfondo.BackColor = Color.White;
            this.BTN_ColoreSfondo.Cursor = Cursors.Hand;
            this.BTN_ColoreSfondo.Location = new Point(322, 12);
            this.BTN_ColoreSfondo.Name = "BTN_ColoreSfondo";
            this.BTN_ColoreSfondo.Size = new Size(34, 24);
            this.BTN_ColoreSfondo.TabIndex = 1;
            this.BTN_ColoreSfondo.TabStop = false;
            this.BTN_ColoreSfondo.UseVisualStyleBackColor = false;
            this.BTN_ColoreSfondo.Click += new System.EventHandler(this.BTN_ColoreSfondo_Click);
            // 
            // BTN_CancellaSfondo
            // 
            this.BTN_CancellaSfondo.Cursor = Cursors.Hand;
            this.BTN_CancellaSfondo.Location = new Point(246, 12);
            this.BTN_CancellaSfondo.Name = "BTN_CancellaSfondo";
            this.BTN_CancellaSfondo.Size = new Size(70, 24);
            this.BTN_CancellaSfondo.TabIndex = 2;
            this.BTN_CancellaSfondo.TabStop = false;
            this.BTN_CancellaSfondo.Text = "Bianco";
            this.BTN_CancellaSfondo.UseVisualStyleBackColor = true;
            this.BTN_CancellaSfondo.Click += new System.EventHandler(this.BTN_CancellaSfondo_Click);            // 
            // pnlStrumenti
            // 
            this.pnlStrumenti.BackColor = SystemColors.ControlLight;
            this.pnlStrumenti.Controls.Add(this.SEP_Strumenti1);
            this.pnlStrumenti.Controls.Add(this.SEP_Strumenti2);
            this.pnlStrumenti.Controls.Add(this.BTN_ZoomIN);
            this.pnlStrumenti.Controls.Add(this.BTN_ZoomOut);
            this.pnlStrumenti.Controls.Add(this.BTN_Antiorario);
            this.pnlStrumenti.Controls.Add(this.BTN_Orario);
            this.pnlStrumenti.Controls.Add(this.BTN_Adatta);
            this.pnlStrumenti.Controls.Add(this.BTN_BloccaFoto);
            this.pnlStrumenti.Controls.Add(this.BTN_CentraOrizzontale);
            this.pnlStrumenti.Controls.Add(this.BTN_CentraVerticale);
            this.pnlStrumenti.Dock = DockStyle.Left;
            this.pnlStrumenti.Name = "pnlStrumenti";
            this.pnlStrumenti.Size = new Size(60, 618);
            this.pnlStrumenti.TabIndex = 2;
            // 
            // SEP_Strumenti1
            // 
            this.SEP_Strumenti1.BorderStyle = BorderStyle.Fixed3D;
            this.SEP_Strumenti1.Location = new Point(7, 219);
            this.SEP_Strumenti1.Name = "SEP_Strumenti1";
            this.SEP_Strumenti1.Size = new Size(45, 2);
            this.SEP_Strumenti1.TabIndex = 8;
            // 
            // SEP_Strumenti2
            // 
            this.SEP_Strumenti2.BorderStyle = BorderStyle.Fixed3D;
            this.SEP_Strumenti2.Location = new Point(7, 337);
            this.SEP_Strumenti2.Name = "SEP_Strumenti2";
            this.SEP_Strumenti2.Size = new Size(45, 2);
            this.SEP_Strumenti2.TabIndex = 8;
            // 
            // BTN_ZoomIN
            // 
            this.BTN_ZoomIN.BackColor = Color.FromArgb(222, 235, 247);
            this.BTN_ZoomIN.Cursor = Cursors.Hand;
            this.BTN_ZoomIN.Font = new Font("Segoe MDL2 Assets", 20F, FontStyle.Regular, GraphicsUnit.Point);
            this.BTN_ZoomIN.ForeColor = Color.FromArgb(0, 84, 166);
            this.BTN_ZoomIN.Text = "\uE8A3";
            this.BTN_ZoomIN.Location = new Point(7, 10);
            this.BTN_ZoomIN.Name = "BTN_ZoomIN";
            this.BTN_ZoomIN.Size = new Size(45, 45);
            this.BTN_ZoomIN.TabIndex = 0;
            this.BTN_ZoomIN.TabStop = false;
            this.BTN_ZoomIN.UseVisualStyleBackColor = false;
            this.BTN_ZoomIN.Click += new System.EventHandler(this.BTN_ZoomIN_Click);
            // 
            // BTN_ZoomOut
            // 
            this.BTN_ZoomOut.BackColor = Color.FromArgb(222, 235, 247);
            this.BTN_ZoomOut.Cursor = Cursors.Hand;
            this.BTN_ZoomOut.Font = new Font("Segoe MDL2 Assets", 20F, FontStyle.Regular, GraphicsUnit.Point);
            this.BTN_ZoomOut.ForeColor = Color.FromArgb(0, 84, 166);
            this.BTN_ZoomOut.Text = "\uE71F";
            this.BTN_ZoomOut.Location = new Point(7, 61);
            this.BTN_ZoomOut.Name = "BTN_ZoomOut";
            this.BTN_ZoomOut.Size = new Size(45, 45);
            this.BTN_ZoomOut.TabIndex = 1;
            this.BTN_ZoomOut.TabStop = false;
            this.BTN_ZoomOut.UseVisualStyleBackColor = false;
            this.BTN_ZoomOut.Click += new System.EventHandler(this.BTN_ZoomOut_Click);
            // 
            // BTN_Antiorario
            // 
            this.BTN_Antiorario.BackColor = Color.FromArgb(222, 235, 247);
            this.BTN_Antiorario.Cursor = Cursors.Hand;
            this.BTN_Antiorario.Font = new Font("Segoe UI Symbol", 22F, FontStyle.Regular, GraphicsUnit.Point);
            this.BTN_Antiorario.ForeColor = Color.FromArgb(0, 84, 166);
            this.BTN_Antiorario.Text = "\u21BA";
            this.BTN_Antiorario.Location = new Point(7, 112);
            this.BTN_Antiorario.Name = "BTN_Antiorario";
            this.BTN_Antiorario.Size = new Size(45, 45);
            this.BTN_Antiorario.TabIndex = 2;
            this.BTN_Antiorario.TabStop = false;
            this.BTN_Antiorario.UseVisualStyleBackColor = false;
            this.BTN_Antiorario.MouseDown += new MouseEventHandler(this.BTN_Antiorario_MouseDown);
            this.BTN_Antiorario.MouseUp += new MouseEventHandler(this.BTN_Antiorario_MouseUp);
            // 
            // BTN_Orario
            // 
            this.BTN_Orario.BackColor = Color.FromArgb(222, 235, 247);
            this.BTN_Orario.Cursor = Cursors.Hand;
            this.BTN_Orario.Font = new Font("Segoe UI Symbol", 22F, FontStyle.Regular, GraphicsUnit.Point);
            this.BTN_Orario.ForeColor = Color.FromArgb(0, 84, 166);
            this.BTN_Orario.Text = "\u21BB";
            this.BTN_Orario.Location = new Point(7, 163);
            this.BTN_Orario.Name = "BTN_Orario";
            this.BTN_Orario.Size = new Size(45, 45);
            this.BTN_Orario.TabIndex = 3;
            this.BTN_Orario.TabStop = false;
            this.BTN_Orario.UseVisualStyleBackColor = false;
            this.BTN_Orario.MouseDown += new MouseEventHandler(this.BTN_Orario_MouseDown);
            this.BTN_Orario.MouseUp += new MouseEventHandler(this.BTN_Orario_MouseUp);
            // 
            // BTN_Adatta
            // 
            this.BTN_Adatta.BackColor = Color.FromArgb(253, 236, 214);
            this.BTN_Adatta.Cursor = Cursors.Hand;
            this.BTN_Adatta.Font = new Font("Segoe MDL2 Assets", 20F, FontStyle.Regular, GraphicsUnit.Point);
            this.BTN_Adatta.ForeColor = Color.FromArgb(0, 84, 166);
            this.BTN_Adatta.Text = "\uE740";
            this.BTN_Adatta.Location = new Point(7, 230);
            this.BTN_Adatta.Name = "BTN_Adatta";
            this.BTN_Adatta.Size = new Size(45, 45);
            this.BTN_Adatta.TabIndex = 4;
            this.BTN_Adatta.TabStop = false;
            this.BTN_Adatta.UseVisualStyleBackColor = false;
            this.BTN_Adatta.Click += new System.EventHandler(this.BTN_Adatta_Click);
            // 
            // BTN_BloccaFoto
            // 
            this.BTN_BloccaFoto.Appearance = Appearance.Button;
            this.BTN_BloccaFoto.BackColor = Color.FromArgb(253, 236, 214);
            this.BTN_BloccaFoto.Cursor = Cursors.Hand;
            this.BTN_BloccaFoto.Font = new Font("Segoe MDL2 Assets", 20F, FontStyle.Regular, GraphicsUnit.Point);
            this.BTN_BloccaFoto.ForeColor = Color.FromArgb(0, 84, 166);
            this.BTN_BloccaFoto.Location = new Point(7, 281);
            this.BTN_BloccaFoto.Name = "BTN_BloccaFoto";
            this.BTN_BloccaFoto.Size = new Size(45, 45);
            this.BTN_BloccaFoto.TabIndex = 5;
            this.BTN_BloccaFoto.TabStop = false;
            this.BTN_BloccaFoto.Text = "\uE785";
            this.BTN_BloccaFoto.TextAlign = ContentAlignment.MiddleCenter;
            this.BTN_BloccaFoto.UseVisualStyleBackColor = false;
            this.BTN_BloccaFoto.CheckedChanged += new System.EventHandler(this.BTN_BloccaFoto_CheckedChanged);
            // 
            // BTN_CentraOrizzontale
            // 
            this.BTN_CentraOrizzontale.BackColor = Color.FromArgb(226, 240, 217);
            this.BTN_CentraOrizzontale.Cursor = Cursors.Hand;
            this.BTN_CentraOrizzontale.Font = new Font("Segoe UI Symbol", 20F, FontStyle.Regular, GraphicsUnit.Point);
            this.BTN_CentraOrizzontale.ForeColor = Color.FromArgb(0, 84, 166);
            this.BTN_CentraOrizzontale.Location = new Point(7, 348);
            this.BTN_CentraOrizzontale.Name = "BTN_CentraOrizzontale";
            this.BTN_CentraOrizzontale.Size = new Size(45, 45);
            this.BTN_CentraOrizzontale.TabIndex = 6;
            this.BTN_CentraOrizzontale.TabStop = false;
            this.BTN_CentraOrizzontale.Text = "\u2194";
            this.BTN_CentraOrizzontale.UseVisualStyleBackColor = false;
            this.BTN_CentraOrizzontale.Click += new System.EventHandler(this.BTN_CentraOrizzontale_Click);
            // 
            // BTN_CentraVerticale
            // 
            this.BTN_CentraVerticale.BackColor = Color.FromArgb(226, 240, 217);
            this.BTN_CentraVerticale.Cursor = Cursors.Hand;
            this.BTN_CentraVerticale.Font = new Font("Segoe UI Symbol", 20F, FontStyle.Regular, GraphicsUnit.Point);
            this.BTN_CentraVerticale.ForeColor = Color.FromArgb(0, 84, 166);
            this.BTN_CentraVerticale.Location = new Point(7, 399);
            this.BTN_CentraVerticale.Name = "BTN_CentraVerticale";
            this.BTN_CentraVerticale.Size = new Size(45, 45);
            this.BTN_CentraVerticale.TabIndex = 7;
            this.BTN_CentraVerticale.TabStop = false;
            this.BTN_CentraVerticale.Text = "\u2195";
            this.BTN_CentraVerticale.UseVisualStyleBackColor = false;
            this.BTN_CentraVerticale.Click += new System.EventHandler(this.BTN_CentraVerticale_Click);
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new ToolStripItem[] {
            this.LBL_Stato,
            this.LBL_InfoImmagini});
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.SizingGrip = false;
            this.statusStrip.TabIndex = 3;
            // 
            // LBL_Stato
            // 
            this.LBL_Stato.Name = "LBL_Stato";
            this.LBL_Stato.Spring = true;
            this.LBL_Stato.Text = "Trascina i testi sull'anteprima per spostarli.";
            this.LBL_Stato.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // LBL_InfoImmagini
            // 
            this.LBL_InfoImmagini.Name = "LBL_InfoImmagini";
            // 
            // InserimentoCornice_Form
            // 
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(885, 640);
            this.Controls.Add(this.pnlAnteprima);
            this.Controls.Add(this.pnlLaterale);
            this.Controls.Add(this.pnlStrumenti);
            this.Controls.Add(this.statusStrip);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.Icon = ((Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = true;
            this.Name = "InserimentoCornice_Form";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "LD - Cornici";
            this.pnlAnteprima.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.PictBox)).EndInit();
            this.pnlLaterale.ResumeLayout(false);
            this.tabControl.ResumeLayout(false);
            this.tabTesto.ResumeLayout(false);
            this.tabTesto.PerformLayout();
            this.GBX_NomeGiocatore.ResumeLayout(false);
            this.GBX_NomeGiocatore.PerformLayout();
            this.GBX_Statistiche.ResumeLayout(false);
            this.GBX_Statistiche.PerformLayout();
            this.tabEsporta.ResumeLayout(false);
            this.tabEsporta.PerformLayout();
            this.GBX_Dimensione.ResumeLayout(false);
            this.GBX_Dimensione.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NUD_PercentualeEsportazione)).EndInit();
            this.GBX_OpzioniNomeFile.ResumeLayout(false);
            this.GBX_OpzioniNomeFile.PerformLayout();
            this.pnlAzioni.ResumeLayout(false);
            this.pnlFile.ResumeLayout(false);
            this.GBX_Cornice.ResumeLayout(false);
            this.GBX_Cornice.PerformLayout();
            this.GBX_Giocatore.ResumeLayout(false);
            this.GBX_Giocatore.PerformLayout();
            this.pnlStrumenti.ResumeLayout(false);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Panel pnlAnteprima;
        private PictureBox PictBox;
        private Panel pnlLaterale;
        private TabControl tabControl;
        private TabPage tabTesto;
        private TabPage tabEsporta;
        private Panel pnlAzioni;
        private Panel pnlFile;
        private Panel pnlStrumenti;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel LBL_Stato;
        private ToolStripStatusLabel LBL_InfoImmagini;

        private GroupBox GBX_Cornice;
        private Button BTN_FileCornice;
        private TextBox TBX_FileCornice;
        private GroupBox GBX_Giocatore;
        private RadioButton RDB_Cartella;
        private RadioButton RDB_Singola;
        private Button BTN_FileGiocatore;
        private TextBox TBX_FileGiocatore;
        private GroupBox GBX_Sfondo;
        private Label LBL_Sfondo;
        private Label SEP_Strumenti1;
        private Label SEP_Strumenti2;
        private Button BTN_ColoreSfondo;
        private Button BTN_CancellaSfondo;

        private Button BTN_ZoomIN;
        private Button BTN_CentraOrizzontale;
        private Button BTN_CentraVerticale;
        private Button BTN_ZoomOut;
        private Button BTN_Antiorario;
        private Button BTN_Orario;
        private Button BTN_Adatta;
        private CheckBox BTN_BloccaFoto;

        private GroupBox GBX_NomeGiocatore;
        private CheckBox CBX_NomeGiocatore;
        private RadioButton RDB_NomeGiocatoreFile;
        private RadioButton RDB_NomeGiocatorePersonalizzato;
        private TextBox TBX_NomeGiocatore;
        private Button BTN_ColoreNome;
        private Button BTN_FontNome;
        private Label LBL_BordoNome;
        private NumericUpDown NUD_BordoNome;
        private Button BTN_ColoreBordoNome;

        private GroupBox GBX_Statistiche;
        private CheckBox CBX_Statistiche;
        private RadioButton RDB_StatisticheFile;
        private RadioButton RDB_StatistichePersonalizzate;
        private Button BTN_ColoreStatistiche;
        private Label LBL_CampoSquadra;
        private TextBox TBX_Squadra;
        private Button BTN_FontSquadra;
        private Label LBL_CampoNascita;
        private TextBox TBX_DataNascita;
        private Button BTN_FontDataNascita;
        private Label LBL_CampoPeso;
        private TextBox TBX_Peso;
        private Button BTN_Peso;
        private Label LBL_CampoAltezza;
        private TextBox TBX_Altezza;
        private Button BTN_Altezza;
        private Button BTN_PosizioniTesti;
        private Label label3;
        private Button BTN_GuidaNomeFile;

        private GroupBox GBX_Dimensione;
        private NumericUpDown NUD_PercentualeEsportazione;
        private Label label1;
        private Label LBL_Larghezza;
        private Label LBL_Altezza;
        private Label LBL_FormatoEsportazione;
        private ComboBox CBX_FormatoEsportazioneBatch;
        private GroupBox GBX_OpzioniNomeFile;
        private RadioButton RDB_Prima;
        private RadioButton RDB_Dopo;
        private RadioButton RDB_NonAggiungere;
        private TextBox TBX_AggiuntaNomeFile;

        private Button BTN_Indietro;
        private Button BTN_Avanti;
        private Label LBL_NumeroFoto;
        private Label LBL_FileFoto;
        private Label LBL_NomeSalvataggio;
        private Button BTN_SalvaEAvanti;
        private Button BTN_Esporta;
    }
}
