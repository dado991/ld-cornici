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
            this.GBX_Cornice = new System.Windows.Forms.GroupBox();
            this.BTN_FileCornice = new System.Windows.Forms.Button();
            this.TBX_FileCornice = new System.Windows.Forms.TextBox();
            this.GBX_Giocatore = new System.Windows.Forms.GroupBox();
            this.BTN_FileGiocatore = new System.Windows.Forms.Button();
            this.TBX_FileGiocatore = new System.Windows.Forms.TextBox();
            this.GBX_Esporta = new System.Windows.Forms.GroupBox();
            this.LBL_Larghezza = new System.Windows.Forms.Label();
            this.LBL_Altezza = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.NUD_PercentualeEsportazione = new System.Windows.Forms.NumericUpDown();
            this.BTN_Esporta = new System.Windows.Forms.Button();
            this.BTN_ColoreSfondo = new System.Windows.Forms.Button();
            this.BTN_Reset = new System.Windows.Forms.Button();
            this.BTN_CancellaSfondo = new System.Windows.Forms.Button();
            this.BTN_Antiorario = new System.Windows.Forms.Button();
            this.BTN_Orario = new System.Windows.Forms.Button();
            this.BTN_ZoomOut = new System.Windows.Forms.Button();
            this.BTN_ZoomIN = new System.Windows.Forms.Button();
            this.PictBox = new System.Windows.Forms.PictureBox();
            this.GBX_NomeGiocatore = new System.Windows.Forms.GroupBox();
            this.TBX_NomeGiocatore = new System.Windows.Forms.TextBox();
            this.BTN_ColoreNome = new System.Windows.Forms.Button();
            this.BTN_MoveNome = new System.Windows.Forms.Button();
            this.BTN_FontNome = new System.Windows.Forms.Button();
            this.RBN_NomeGiocatorePersonalizzato = new System.Windows.Forms.RadioButton();
            this.RBN_NomeGiocatoreFile = new System.Windows.Forms.RadioButton();
            this.CBX_NomeGiocatore = new System.Windows.Forms.CheckBox();
            this.GBX_Cornice.SuspendLayout();
            this.GBX_Giocatore.SuspendLayout();
            this.GBX_Esporta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NUD_PercentualeEsportazione)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PictBox)).BeginInit();
            this.GBX_NomeGiocatore.SuspendLayout();
            this.SuspendLayout();
            // 
            // GBX_Cornice
            // 
            this.GBX_Cornice.Controls.Add(this.BTN_FileCornice);
            this.GBX_Cornice.Controls.Add(this.TBX_FileCornice);
            this.GBX_Cornice.Location = new System.Drawing.Point(16, 15);
            this.GBX_Cornice.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.GBX_Cornice.Name = "GBX_Cornice";
            this.GBX_Cornice.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.GBX_Cornice.Size = new System.Drawing.Size(267, 58);
            this.GBX_Cornice.TabIndex = 1;
            this.GBX_Cornice.TabStop = false;
            this.GBX_Cornice.Text = "Cornice";
            // 
            // BTN_FileCornice
            // 
            this.BTN_FileCornice.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_FileCornice.Location = new System.Drawing.Point(219, 21);
            this.BTN_FileCornice.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.BTN_FileCornice.Name = "BTN_FileCornice";
            this.BTN_FileCornice.Size = new System.Drawing.Size(40, 28);
            this.BTN_FileCornice.TabIndex = 1;
            this.BTN_FileCornice.Text = "...";
            this.BTN_FileCornice.UseVisualStyleBackColor = true;
            this.BTN_FileCornice.Click += new System.EventHandler(this.BTN_FileCornice_Click);
            // 
            // TBX_FileCornice
            // 
            this.TBX_FileCornice.BackColor = System.Drawing.SystemColors.Window;
            this.TBX_FileCornice.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TBX_FileCornice.Location = new System.Drawing.Point(8, 21);
            this.TBX_FileCornice.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.TBX_FileCornice.Name = "TBX_FileCornice";
            this.TBX_FileCornice.ReadOnly = true;
            this.TBX_FileCornice.Size = new System.Drawing.Size(201, 26);
            this.TBX_FileCornice.TabIndex = 0;
            // 
            // GBX_Giocatore
            // 
            this.GBX_Giocatore.Controls.Add(this.BTN_FileGiocatore);
            this.GBX_Giocatore.Controls.Add(this.TBX_FileGiocatore);
            this.GBX_Giocatore.Enabled = false;
            this.GBX_Giocatore.Location = new System.Drawing.Point(16, 80);
            this.GBX_Giocatore.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.GBX_Giocatore.Name = "GBX_Giocatore";
            this.GBX_Giocatore.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.GBX_Giocatore.Size = new System.Drawing.Size(267, 58);
            this.GBX_Giocatore.TabIndex = 2;
            this.GBX_Giocatore.TabStop = false;
            this.GBX_Giocatore.Text = "Foto Giocatore";
            // 
            // BTN_FileGiocatore
            // 
            this.BTN_FileGiocatore.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_FileGiocatore.Location = new System.Drawing.Point(219, 21);
            this.BTN_FileGiocatore.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.BTN_FileGiocatore.Name = "BTN_FileGiocatore";
            this.BTN_FileGiocatore.Size = new System.Drawing.Size(40, 28);
            this.BTN_FileGiocatore.TabIndex = 1;
            this.BTN_FileGiocatore.Text = "...";
            this.BTN_FileGiocatore.UseVisualStyleBackColor = true;
            this.BTN_FileGiocatore.Click += new System.EventHandler(this.BTN_FileGiocatore_Click);
            // 
            // TBX_FileGiocatore
            // 
            this.TBX_FileGiocatore.BackColor = System.Drawing.SystemColors.Window;
            this.TBX_FileGiocatore.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TBX_FileGiocatore.Location = new System.Drawing.Point(8, 21);
            this.TBX_FileGiocatore.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.TBX_FileGiocatore.Name = "TBX_FileGiocatore";
            this.TBX_FileGiocatore.ReadOnly = true;
            this.TBX_FileGiocatore.Size = new System.Drawing.Size(201, 26);
            this.TBX_FileGiocatore.TabIndex = 0;
            // 
            // GBX_Esporta
            // 
            this.GBX_Esporta.Controls.Add(this.LBL_Larghezza);
            this.GBX_Esporta.Controls.Add(this.LBL_Altezza);
            this.GBX_Esporta.Controls.Add(this.label1);
            this.GBX_Esporta.Controls.Add(this.NUD_PercentualeEsportazione);
            this.GBX_Esporta.Controls.Add(this.BTN_Esporta);
            this.GBX_Esporta.Location = new System.Drawing.Point(16, 676);
            this.GBX_Esporta.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.GBX_Esporta.Name = "GBX_Esporta";
            this.GBX_Esporta.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.GBX_Esporta.Size = new System.Drawing.Size(267, 123);
            this.GBX_Esporta.TabIndex = 3;
            this.GBX_Esporta.TabStop = false;
            this.GBX_Esporta.Text = "Esporta Immagine";
            // 
            // LBL_Larghezza
            // 
            this.LBL_Larghezza.AutoSize = true;
            this.LBL_Larghezza.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBL_Larghezza.Location = new System.Drawing.Point(8, 94);
            this.LBL_Larghezza.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LBL_Larghezza.Name = "LBL_Larghezza";
            this.LBL_Larghezza.Size = new System.Drawing.Size(93, 20);
            this.LBL_Larghezza.TabIndex = 5;
            this.LBL_Larghezza.Text = "Larghezza:";
            // 
            // LBL_Altezza
            // 
            this.LBL_Altezza.AutoSize = true;
            this.LBL_Altezza.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBL_Altezza.Location = new System.Drawing.Point(8, 74);
            this.LBL_Altezza.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LBL_Altezza.Name = "LBL_Altezza";
            this.LBL_Altezza.Size = new System.Drawing.Size(70, 20);
            this.LBL_Altezza.TabIndex = 4;
            this.LBL_Altezza.Text = "Altezza:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(119, 26);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(31, 25);
            this.label1.TabIndex = 3;
            this.label1.Text = "%";
            // 
            // NUD_PercentualeEsportazione
            // 
            this.NUD_PercentualeEsportazione.Cursor = System.Windows.Forms.Cursors.Hand;
            this.NUD_PercentualeEsportazione.DecimalPlaces = 1;
            this.NUD_PercentualeEsportazione.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NUD_PercentualeEsportazione.Location = new System.Drawing.Point(8, 23);
            this.NUD_PercentualeEsportazione.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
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
            this.NUD_PercentualeEsportazione.Size = new System.Drawing.Size(108, 30);
            this.NUD_PercentualeEsportazione.TabIndex = 2;
            this.NUD_PercentualeEsportazione.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.NUD_PercentualeEsportazione.UpDownAlign = System.Windows.Forms.LeftRightAlignment.Left;
            this.NUD_PercentualeEsportazione.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.NUD_PercentualeEsportazione.ValueChanged += new System.EventHandler(this.NUD_PercentualeEsportazione_ValueChanged);
            // 
            // BTN_Esporta
            // 
            this.BTN_Esporta.BackColor = System.Drawing.Color.Lime;
            this.BTN_Esporta.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_Esporta.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_Esporta.Location = new System.Drawing.Point(159, 23);
            this.BTN_Esporta.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.BTN_Esporta.Name = "BTN_Esporta";
            this.BTN_Esporta.Size = new System.Drawing.Size(100, 90);
            this.BTN_Esporta.TabIndex = 0;
            this.BTN_Esporta.Text = "Esporta\r\nImmagine";
            this.BTN_Esporta.UseVisualStyleBackColor = false;
            this.BTN_Esporta.Click += new System.EventHandler(this.BTN_Esporta_Click);
            // 
            // BTN_ColoreSfondo
            // 
            this.BTN_ColoreSfondo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_ColoreSfondo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_ColoreSfondo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_ColoreSfondo.Location = new System.Drawing.Point(24, 145);
            this.BTN_ColoreSfondo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.BTN_ColoreSfondo.Name = "BTN_ColoreSfondo";
            this.BTN_ColoreSfondo.Size = new System.Drawing.Size(176, 62);
            this.BTN_ColoreSfondo.TabIndex = 8;
            this.BTN_ColoreSfondo.Text = "Colore Sfondo";
            this.BTN_ColoreSfondo.UseVisualStyleBackColor = true;
            this.BTN_ColoreSfondo.Click += new System.EventHandler(this.BTN_ColoreSfondo_Click);
            // 
            // BTN_Reset
            // 
            this.BTN_Reset.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BTN_Reset.BackgroundImage")));
            this.BTN_Reset.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.BTN_Reset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_Reset.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_Reset.Location = new System.Drawing.Point(24, 421);
            this.BTN_Reset.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.BTN_Reset.Name = "BTN_Reset";
            this.BTN_Reset.Size = new System.Drawing.Size(67, 62);
            this.BTN_Reset.TabIndex = 10;
            this.BTN_Reset.UseVisualStyleBackColor = true;
            this.BTN_Reset.Click += new System.EventHandler(this.BTN_Reset_Click);
            // 
            // BTN_CancellaSfondo
            // 
            this.BTN_CancellaSfondo.BackgroundImage = global::LDCornici.Properties.Resources.squares;
            this.BTN_CancellaSfondo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_CancellaSfondo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_CancellaSfondo.ForeColor = System.Drawing.SystemColors.ControlText;
            this.BTN_CancellaSfondo.Location = new System.Drawing.Point(208, 145);
            this.BTN_CancellaSfondo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.BTN_CancellaSfondo.Name = "BTN_CancellaSfondo";
            this.BTN_CancellaSfondo.Size = new System.Drawing.Size(67, 62);
            this.BTN_CancellaSfondo.TabIndex = 9;
            this.BTN_CancellaSfondo.Text = "No Back";
            this.BTN_CancellaSfondo.UseVisualStyleBackColor = true;
            this.BTN_CancellaSfondo.Click += new System.EventHandler(this.BTN_CancellaSfondo_Click);
            // 
            // BTN_Antiorario
            // 
            this.BTN_Antiorario.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BTN_Antiorario.BackgroundImage")));
            this.BTN_Antiorario.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.BTN_Antiorario.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_Antiorario.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_Antiorario.Location = new System.Drawing.Point(208, 421);
            this.BTN_Antiorario.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.BTN_Antiorario.Name = "BTN_Antiorario";
            this.BTN_Antiorario.Size = new System.Drawing.Size(67, 62);
            this.BTN_Antiorario.TabIndex = 7;
            this.BTN_Antiorario.UseVisualStyleBackColor = true;
            this.BTN_Antiorario.MouseDown += new System.Windows.Forms.MouseEventHandler(this.BTN_Antiorario_MouseDown);
            this.BTN_Antiorario.MouseUp += new System.Windows.Forms.MouseEventHandler(this.BTN_Antiorario_MouseUp);
            // 
            // BTN_Orario
            // 
            this.BTN_Orario.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BTN_Orario.BackgroundImage")));
            this.BTN_Orario.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.BTN_Orario.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_Orario.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_Orario.Location = new System.Drawing.Point(208, 352);
            this.BTN_Orario.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.BTN_Orario.Name = "BTN_Orario";
            this.BTN_Orario.Size = new System.Drawing.Size(67, 62);
            this.BTN_Orario.TabIndex = 6;
            this.BTN_Orario.UseVisualStyleBackColor = true;
            this.BTN_Orario.MouseDown += new System.Windows.Forms.MouseEventHandler(this.BTN_Orario_MouseDown);
            this.BTN_Orario.MouseUp += new System.Windows.Forms.MouseEventHandler(this.BTN_Orario_MouseUp);
            // 
            // BTN_ZoomOut
            // 
            this.BTN_ZoomOut.BackgroundImage = global::LDCornici.Properties.Resources._out;
            this.BTN_ZoomOut.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.BTN_ZoomOut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_ZoomOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_ZoomOut.Location = new System.Drawing.Point(208, 283);
            this.BTN_ZoomOut.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.BTN_ZoomOut.Name = "BTN_ZoomOut";
            this.BTN_ZoomOut.Size = new System.Drawing.Size(67, 62);
            this.BTN_ZoomOut.TabIndex = 5;
            this.BTN_ZoomOut.UseVisualStyleBackColor = true;
            this.BTN_ZoomOut.MouseDown += new System.Windows.Forms.MouseEventHandler(this.BTN_ZoomOut_MouseDown);
            this.BTN_ZoomOut.MouseUp += new System.Windows.Forms.MouseEventHandler(this.BTN_ZoomOut_MouseUp);
            // 
            // BTN_ZoomIN
            // 
            this.BTN_ZoomIN.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BTN_ZoomIN.BackgroundImage")));
            this.BTN_ZoomIN.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.BTN_ZoomIN.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_ZoomIN.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_ZoomIN.Location = new System.Drawing.Point(208, 214);
            this.BTN_ZoomIN.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.BTN_ZoomIN.Name = "BTN_ZoomIN";
            this.BTN_ZoomIN.Size = new System.Drawing.Size(67, 62);
            this.BTN_ZoomIN.TabIndex = 4;
            this.BTN_ZoomIN.UseVisualStyleBackColor = true;
            this.BTN_ZoomIN.MouseDown += new System.Windows.Forms.MouseEventHandler(this.BTN_ZoomIN_MouseDown);
            this.BTN_ZoomIN.MouseUp += new System.Windows.Forms.MouseEventHandler(this.BTN_ZoomIN_MouseUp);
            // 
            // PictBox
            // 
            this.PictBox.BackColor = System.Drawing.SystemColors.Window;
            this.PictBox.BackgroundImage = global::LDCornici.Properties.Resources.squares;
            this.PictBox.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.PictBox.Cursor = System.Windows.Forms.Cursors.SizeAll;
            this.PictBox.InitialImage = null;
            this.PictBox.Location = new System.Drawing.Point(291, 15);
            this.PictBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.PictBox.Name = "PictBox";
            this.PictBox.Size = new System.Drawing.Size(737, 783);
            this.PictBox.TabIndex = 0;
            this.PictBox.TabStop = false;
            this.PictBox.Paint += new System.Windows.Forms.PaintEventHandler(this.PictBox_Paint);
            this.PictBox.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PictBox_MouseDown);
            this.PictBox.MouseMove += new System.Windows.Forms.MouseEventHandler(this.PictBox_MouseMove);
            this.PictBox.MouseUp += new System.Windows.Forms.MouseEventHandler(this.PictBox_MouseUp);
            // 
            // GBX_NomeGiocatore
            // 
            this.GBX_NomeGiocatore.Controls.Add(this.TBX_NomeGiocatore);
            this.GBX_NomeGiocatore.Controls.Add(this.BTN_ColoreNome);
            this.GBX_NomeGiocatore.Controls.Add(this.BTN_MoveNome);
            this.GBX_NomeGiocatore.Controls.Add(this.BTN_FontNome);
            this.GBX_NomeGiocatore.Controls.Add(this.RBN_NomeGiocatorePersonalizzato);
            this.GBX_NomeGiocatore.Controls.Add(this.RBN_NomeGiocatoreFile);
            this.GBX_NomeGiocatore.Controls.Add(this.CBX_NomeGiocatore);
            this.GBX_NomeGiocatore.Location = new System.Drawing.Point(16, 506);
            this.GBX_NomeGiocatore.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.GBX_NomeGiocatore.Name = "GBX_NomeGiocatore";
            this.GBX_NomeGiocatore.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.GBX_NomeGiocatore.Size = new System.Drawing.Size(267, 162);
            this.GBX_NomeGiocatore.TabIndex = 11;
            this.GBX_NomeGiocatore.TabStop = false;
            this.GBX_NomeGiocatore.Text = "Nome Giocatore";
            // 
            // TBX_NomeGiocatore
            // 
            this.TBX_NomeGiocatore.Location = new System.Drawing.Point(8, 122);
            this.TBX_NomeGiocatore.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.TBX_NomeGiocatore.Name = "TBX_NomeGiocatore";
            this.TBX_NomeGiocatore.ReadOnly = true;
            this.TBX_NomeGiocatore.Size = new System.Drawing.Size(175, 22);
            this.TBX_NomeGiocatore.TabIndex = 15;
            this.TBX_NomeGiocatore.TextChanged += new System.EventHandler(this.TBX_NomeGiocatore_TextChanged);
            // 
            // BTN_ColoreNome
            // 
            this.BTN_ColoreNome.BackColor = System.Drawing.Color.Black;
            this.BTN_ColoreNome.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.BTN_ColoreNome.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_ColoreNome.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_ColoreNome.Location = new System.Drawing.Point(117, 23);
            this.BTN_ColoreNome.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.BTN_ColoreNome.Name = "BTN_ColoreNome";
            this.BTN_ColoreNome.Size = new System.Drawing.Size(67, 62);
            this.BTN_ColoreNome.TabIndex = 14;
            this.BTN_ColoreNome.UseVisualStyleBackColor = false;
            this.BTN_ColoreNome.Click += new System.EventHandler(this.BTN_ColoreNome_Click);
            // 
            // BTN_MoveNome
            // 
            this.BTN_MoveNome.BackgroundImage = global::LDCornici.Properties.Resources.drag;
            this.BTN_MoveNome.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.BTN_MoveNome.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_MoveNome.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_MoveNome.Location = new System.Drawing.Point(192, 92);
            this.BTN_MoveNome.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.BTN_MoveNome.Name = "BTN_MoveNome";
            this.BTN_MoveNome.Size = new System.Drawing.Size(67, 62);
            this.BTN_MoveNome.TabIndex = 13;
            this.BTN_MoveNome.UseVisualStyleBackColor = true;
            this.BTN_MoveNome.Click += new System.EventHandler(this.BTN_MoveNome_Click);
            // 
            // BTN_FontNome
            // 
            this.BTN_FontNome.BackgroundImage = global::LDCornici.Properties.Resources.font;
            this.BTN_FontNome.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.BTN_FontNome.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_FontNome.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_FontNome.Location = new System.Drawing.Point(192, 23);
            this.BTN_FontNome.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.BTN_FontNome.Name = "BTN_FontNome";
            this.BTN_FontNome.Size = new System.Drawing.Size(67, 62);
            this.BTN_FontNome.TabIndex = 12;
            this.BTN_FontNome.UseVisualStyleBackColor = true;
            this.BTN_FontNome.Click += new System.EventHandler(this.BTN_FontNome_Click);
            // 
            // RBN_NomeGiocatorePersonalizzato
            // 
            this.RBN_NomeGiocatorePersonalizzato.AutoSize = true;
            this.RBN_NomeGiocatorePersonalizzato.Cursor = System.Windows.Forms.Cursors.Hand;
            this.RBN_NomeGiocatorePersonalizzato.Location = new System.Drawing.Point(8, 92);
            this.RBN_NomeGiocatorePersonalizzato.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.RBN_NomeGiocatorePersonalizzato.Name = "RBN_NomeGiocatorePersonalizzato";
            this.RBN_NomeGiocatorePersonalizzato.Size = new System.Drawing.Size(122, 21);
            this.RBN_NomeGiocatorePersonalizzato.TabIndex = 12;
            this.RBN_NomeGiocatorePersonalizzato.Text = "Personalizzato";
            this.RBN_NomeGiocatorePersonalizzato.UseVisualStyleBackColor = true;
            // 
            // RBN_NomeGiocatoreFile
            // 
            this.RBN_NomeGiocatoreFile.AutoSize = true;
            this.RBN_NomeGiocatoreFile.Checked = true;
            this.RBN_NomeGiocatoreFile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.RBN_NomeGiocatoreFile.Location = new System.Drawing.Point(8, 64);
            this.RBN_NomeGiocatoreFile.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.RBN_NomeGiocatoreFile.Name = "RBN_NomeGiocatoreFile";
            this.RBN_NomeGiocatoreFile.Size = new System.Drawing.Size(92, 21);
            this.RBN_NomeGiocatoreFile.TabIndex = 2;
            this.RBN_NomeGiocatoreFile.TabStop = true;
            this.RBN_NomeGiocatoreFile.Text = "Nome File";
            this.RBN_NomeGiocatoreFile.UseVisualStyleBackColor = true;
            this.RBN_NomeGiocatoreFile.CheckedChanged += new System.EventHandler(this.RBN_NomeGiocatoreFile_CheckedChanged);
            // 
            // CBX_NomeGiocatore
            // 
            this.CBX_NomeGiocatore.AutoSize = true;
            this.CBX_NomeGiocatore.Checked = true;
            this.CBX_NomeGiocatore.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CBX_NomeGiocatore.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CBX_NomeGiocatore.Location = new System.Drawing.Point(8, 23);
            this.CBX_NomeGiocatore.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.CBX_NomeGiocatore.Name = "CBX_NomeGiocatore";
            this.CBX_NomeGiocatore.Size = new System.Drawing.Size(65, 21);
            this.CBX_NomeGiocatore.TabIndex = 1;
            this.CBX_NomeGiocatore.Text = "Attiva";
            this.CBX_NomeGiocatore.UseVisualStyleBackColor = true;
            this.CBX_NomeGiocatore.CheckedChanged += new System.EventHandler(this.CBX_NomeGiocatore_CheckedChanged);
            // 
            // InserimentoCornice_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1045, 814);
            this.Controls.Add(this.GBX_NomeGiocatore);
            this.Controls.Add(this.BTN_Reset);
            this.Controls.Add(this.BTN_CancellaSfondo);
            this.Controls.Add(this.BTN_ColoreSfondo);
            this.Controls.Add(this.BTN_Antiorario);
            this.Controls.Add(this.BTN_Orario);
            this.Controls.Add(this.BTN_ZoomOut);
            this.Controls.Add(this.BTN_ZoomIN);
            this.Controls.Add(this.GBX_Esporta);
            this.Controls.Add(this.GBX_Giocatore);
            this.Controls.Add(this.GBX_Cornice);
            this.Controls.Add(this.PictBox);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "InserimentoCornice_Form";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LD - Cornici";
            this.GBX_Cornice.ResumeLayout(false);
            this.GBX_Cornice.PerformLayout();
            this.GBX_Giocatore.ResumeLayout(false);
            this.GBX_Giocatore.PerformLayout();
            this.GBX_Esporta.ResumeLayout(false);
            this.GBX_Esporta.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NUD_PercentualeEsportazione)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PictBox)).EndInit();
            this.GBX_NomeGiocatore.ResumeLayout(false);
            this.GBX_NomeGiocatore.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox PictBox;
        private System.Windows.Forms.GroupBox GBX_Cornice;
        private System.Windows.Forms.Button BTN_FileCornice;
        private System.Windows.Forms.TextBox TBX_FileCornice;
        private System.Windows.Forms.GroupBox GBX_Giocatore;
        private System.Windows.Forms.Button BTN_FileGiocatore;
        private System.Windows.Forms.TextBox TBX_FileGiocatore;
        private System.Windows.Forms.GroupBox GBX_Esporta;
        private System.Windows.Forms.NumericUpDown NUD_PercentualeEsportazione;
        private System.Windows.Forms.Button BTN_Esporta;
        private System.Windows.Forms.Button BTN_ZoomIN;
        private System.Windows.Forms.Button BTN_ZoomOut;
        private System.Windows.Forms.Button BTN_Antiorario;
        private System.Windows.Forms.Button BTN_Orario;
        private System.Windows.Forms.Button BTN_ColoreSfondo;
        private System.Windows.Forms.Button BTN_CancellaSfondo;
        private System.Windows.Forms.Button BTN_Reset;
        private System.Windows.Forms.Label LBL_Larghezza;
        private System.Windows.Forms.Label LBL_Altezza;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox GBX_NomeGiocatore;
        private System.Windows.Forms.RadioButton RBN_NomeGiocatorePersonalizzato;
        private System.Windows.Forms.RadioButton RBN_NomeGiocatoreFile;
        private System.Windows.Forms.CheckBox CBX_NomeGiocatore;
        private System.Windows.Forms.TextBox TBX_NomeGiocatore;
        private System.Windows.Forms.Button BTN_ColoreNome;
        private System.Windows.Forms.Button BTN_MoveNome;
        private System.Windows.Forms.Button BTN_FontNome;
    }
}

