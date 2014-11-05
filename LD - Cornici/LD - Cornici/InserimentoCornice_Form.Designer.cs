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
            this.RDB_Cartella = new System.Windows.Forms.RadioButton();
            this.RDB_Singola = new System.Windows.Forms.RadioButton();
            this.BTN_FileGiocatore = new System.Windows.Forms.Button();
            this.TBX_FileGiocatore = new System.Windows.Forms.TextBox();
            this.BTN_ColoreSfondo = new System.Windows.Forms.Button();
            this.GBX_NomeGiocatore = new System.Windows.Forms.GroupBox();
            this.TBX_NomeGiocatore = new System.Windows.Forms.TextBox();
            this.BTN_ColoreNome = new System.Windows.Forms.Button();
            this.RDB_NomeGiocatorePersonalizzato = new System.Windows.Forms.RadioButton();
            this.RDB_NomeGiocatoreFile = new System.Windows.Forms.RadioButton();
            this.CBX_NomeGiocatore = new System.Windows.Forms.CheckBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.LBL_Larghezza = new System.Windows.Forms.Label();
            this.LBL_Altezza = new System.Windows.Forms.Label();
            this.NUD_PercentualeEsportazione = new System.Windows.Forms.NumericUpDown();
            this.GBX_OpzioniBatch = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.CBX_FormatoEsportazioneBatch = new System.Windows.Forms.ComboBox();
            this.RDB_Dopo = new System.Windows.Forms.RadioButton();
            this.RDB_Prima = new System.Windows.Forms.RadioButton();
            this.TBX_AggiuntaNomeFile = new System.Windows.Forms.TextBox();
            this.BTN_Indietro = new System.Windows.Forms.Button();
            this.BTN_SalvaEAvanti = new System.Windows.Forms.Button();
            this.BTN_Avanti = new System.Windows.Forms.Button();
            this.BTN_Esporta = new System.Windows.Forms.Button();
            this.BTN_MoveNome = new System.Windows.Forms.Button();
            this.BTN_FontNome = new System.Windows.Forms.Button();
            this.BTN_Reset = new System.Windows.Forms.Button();
            this.BTN_CancellaSfondo = new System.Windows.Forms.Button();
            this.BTN_Antiorario = new System.Windows.Forms.Button();
            this.BTN_Orario = new System.Windows.Forms.Button();
            this.BTN_ZoomOut = new System.Windows.Forms.Button();
            this.BTN_ZoomIN = new System.Windows.Forms.Button();
            this.PictBox = new System.Windows.Forms.PictureBox();
            this.GBX_Cornice.SuspendLayout();
            this.GBX_Giocatore.SuspendLayout();
            this.GBX_NomeGiocatore.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NUD_PercentualeEsportazione)).BeginInit();
            this.GBX_OpzioniBatch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PictBox)).BeginInit();
            this.SuspendLayout();
            // 
            // GBX_Cornice
            // 
            this.GBX_Cornice.Controls.Add(this.BTN_FileCornice);
            this.GBX_Cornice.Controls.Add(this.TBX_FileCornice);
            this.GBX_Cornice.Location = new System.Drawing.Point(12, 12);
            this.GBX_Cornice.Name = "GBX_Cornice";
            this.GBX_Cornice.Size = new System.Drawing.Size(200, 47);
            this.GBX_Cornice.TabIndex = 1;
            this.GBX_Cornice.TabStop = false;
            this.GBX_Cornice.Text = "Cornice";
            // 
            // BTN_FileCornice
            // 
            this.BTN_FileCornice.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_FileCornice.Location = new System.Drawing.Point(164, 17);
            this.BTN_FileCornice.Name = "BTN_FileCornice";
            this.BTN_FileCornice.Size = new System.Drawing.Size(30, 23);
            this.BTN_FileCornice.TabIndex = 1;
            this.BTN_FileCornice.TabStop = false;
            this.BTN_FileCornice.Text = "...";
            this.BTN_FileCornice.UseVisualStyleBackColor = true;
            this.BTN_FileCornice.Click += new System.EventHandler(this.BTN_FileCornice_Click);
            // 
            // TBX_FileCornice
            // 
            this.TBX_FileCornice.BackColor = System.Drawing.SystemColors.Window;
            this.TBX_FileCornice.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TBX_FileCornice.Location = new System.Drawing.Point(6, 17);
            this.TBX_FileCornice.Name = "TBX_FileCornice";
            this.TBX_FileCornice.ReadOnly = true;
            this.TBX_FileCornice.Size = new System.Drawing.Size(152, 22);
            this.TBX_FileCornice.TabIndex = 0;
            this.TBX_FileCornice.TabStop = false;
            // 
            // GBX_Giocatore
            // 
            this.GBX_Giocatore.Controls.Add(this.RDB_Cartella);
            this.GBX_Giocatore.Controls.Add(this.RDB_Singola);
            this.GBX_Giocatore.Controls.Add(this.BTN_FileGiocatore);
            this.GBX_Giocatore.Controls.Add(this.TBX_FileGiocatore);
            this.GBX_Giocatore.Enabled = false;
            this.GBX_Giocatore.Location = new System.Drawing.Point(12, 65);
            this.GBX_Giocatore.Name = "GBX_Giocatore";
            this.GBX_Giocatore.Size = new System.Drawing.Size(200, 73);
            this.GBX_Giocatore.TabIndex = 2;
            this.GBX_Giocatore.TabStop = false;
            this.GBX_Giocatore.Text = "Foto Giocatore";
            // 
            // RDB_Cartella
            // 
            this.RDB_Cartella.AutoSize = true;
            this.RDB_Cartella.Location = new System.Drawing.Point(72, 19);
            this.RDB_Cartella.Name = "RDB_Cartella";
            this.RDB_Cartella.Size = new System.Drawing.Size(97, 17);
            this.RDB_Cartella.TabIndex = 3;
            this.RDB_Cartella.Text = "Cartella [Batch]";
            this.RDB_Cartella.UseVisualStyleBackColor = true;
            // 
            // RDB_Singola
            // 
            this.RDB_Singola.AutoSize = true;
            this.RDB_Singola.Checked = true;
            this.RDB_Singola.Location = new System.Drawing.Point(6, 19);
            this.RDB_Singola.Name = "RDB_Singola";
            this.RDB_Singola.Size = new System.Drawing.Size(60, 17);
            this.RDB_Singola.TabIndex = 2;
            this.RDB_Singola.TabStop = true;
            this.RDB_Singola.Text = "Singola";
            this.RDB_Singola.UseVisualStyleBackColor = true;
            this.RDB_Singola.CheckedChanged += new System.EventHandler(this.CBX_Singola_CheckedChanged);
            // 
            // BTN_FileGiocatore
            // 
            this.BTN_FileGiocatore.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_FileGiocatore.Location = new System.Drawing.Point(163, 41);
            this.BTN_FileGiocatore.Name = "BTN_FileGiocatore";
            this.BTN_FileGiocatore.Size = new System.Drawing.Size(30, 23);
            this.BTN_FileGiocatore.TabIndex = 1;
            this.BTN_FileGiocatore.TabStop = false;
            this.BTN_FileGiocatore.Text = "...";
            this.BTN_FileGiocatore.UseVisualStyleBackColor = true;
            this.BTN_FileGiocatore.Click += new System.EventHandler(this.BTN_FileGiocatore_Click);
            // 
            // TBX_FileGiocatore
            // 
            this.TBX_FileGiocatore.BackColor = System.Drawing.SystemColors.Window;
            this.TBX_FileGiocatore.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TBX_FileGiocatore.Location = new System.Drawing.Point(6, 42);
            this.TBX_FileGiocatore.Name = "TBX_FileGiocatore";
            this.TBX_FileGiocatore.ReadOnly = true;
            this.TBX_FileGiocatore.Size = new System.Drawing.Size(152, 22);
            this.TBX_FileGiocatore.TabIndex = 0;
            this.TBX_FileGiocatore.TabStop = false;
            // 
            // BTN_ColoreSfondo
            // 
            this.BTN_ColoreSfondo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_ColoreSfondo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_ColoreSfondo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_ColoreSfondo.Location = new System.Drawing.Point(18, 143);
            this.BTN_ColoreSfondo.Name = "BTN_ColoreSfondo";
            this.BTN_ColoreSfondo.Size = new System.Drawing.Size(132, 50);
            this.BTN_ColoreSfondo.TabIndex = 8;
            this.BTN_ColoreSfondo.TabStop = false;
            this.BTN_ColoreSfondo.Text = "Colore Sfondo";
            this.BTN_ColoreSfondo.UseVisualStyleBackColor = true;
            this.BTN_ColoreSfondo.Click += new System.EventHandler(this.BTN_ColoreSfondo_Click);
            // 
            // GBX_NomeGiocatore
            // 
            this.GBX_NomeGiocatore.Controls.Add(this.TBX_NomeGiocatore);
            this.GBX_NomeGiocatore.Controls.Add(this.BTN_ColoreNome);
            this.GBX_NomeGiocatore.Controls.Add(this.BTN_MoveNome);
            this.GBX_NomeGiocatore.Controls.Add(this.BTN_FontNome);
            this.GBX_NomeGiocatore.Controls.Add(this.RDB_NomeGiocatorePersonalizzato);
            this.GBX_NomeGiocatore.Controls.Add(this.RDB_NomeGiocatoreFile);
            this.GBX_NomeGiocatore.Controls.Add(this.CBX_NomeGiocatore);
            this.GBX_NomeGiocatore.Location = new System.Drawing.Point(12, 311);
            this.GBX_NomeGiocatore.Name = "GBX_NomeGiocatore";
            this.GBX_NomeGiocatore.Size = new System.Drawing.Size(200, 132);
            this.GBX_NomeGiocatore.TabIndex = 11;
            this.GBX_NomeGiocatore.TabStop = false;
            this.GBX_NomeGiocatore.Text = "Nome Giocatore";
            // 
            // TBX_NomeGiocatore
            // 
            this.TBX_NomeGiocatore.Location = new System.Drawing.Point(6, 99);
            this.TBX_NomeGiocatore.Name = "TBX_NomeGiocatore";
            this.TBX_NomeGiocatore.ReadOnly = true;
            this.TBX_NomeGiocatore.Size = new System.Drawing.Size(132, 20);
            this.TBX_NomeGiocatore.TabIndex = 15;
            this.TBX_NomeGiocatore.TabStop = false;
            this.TBX_NomeGiocatore.TextChanged += new System.EventHandler(this.TBX_NomeGiocatore_TextChanged);
            // 
            // BTN_ColoreNome
            // 
            this.BTN_ColoreNome.BackColor = System.Drawing.Color.Black;
            this.BTN_ColoreNome.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.BTN_ColoreNome.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_ColoreNome.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_ColoreNome.Location = new System.Drawing.Point(88, 19);
            this.BTN_ColoreNome.Name = "BTN_ColoreNome";
            this.BTN_ColoreNome.Size = new System.Drawing.Size(50, 50);
            this.BTN_ColoreNome.TabIndex = 14;
            this.BTN_ColoreNome.TabStop = false;
            this.BTN_ColoreNome.UseVisualStyleBackColor = false;
            this.BTN_ColoreNome.Click += new System.EventHandler(this.BTN_ColoreNome_Click);
            // 
            // RDB_NomeGiocatorePersonalizzato
            // 
            this.RDB_NomeGiocatorePersonalizzato.AutoSize = true;
            this.RDB_NomeGiocatorePersonalizzato.Cursor = System.Windows.Forms.Cursors.Hand;
            this.RDB_NomeGiocatorePersonalizzato.Location = new System.Drawing.Point(6, 75);
            this.RDB_NomeGiocatorePersonalizzato.Name = "RDB_NomeGiocatorePersonalizzato";
            this.RDB_NomeGiocatorePersonalizzato.Size = new System.Drawing.Size(93, 17);
            this.RDB_NomeGiocatorePersonalizzato.TabIndex = 12;
            this.RDB_NomeGiocatorePersonalizzato.Text = "Personalizzato";
            this.RDB_NomeGiocatorePersonalizzato.UseVisualStyleBackColor = true;
            // 
            // RDB_NomeGiocatoreFile
            // 
            this.RDB_NomeGiocatoreFile.AutoSize = true;
            this.RDB_NomeGiocatoreFile.Checked = true;
            this.RDB_NomeGiocatoreFile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.RDB_NomeGiocatoreFile.Location = new System.Drawing.Point(6, 52);
            this.RDB_NomeGiocatoreFile.Name = "RDB_NomeGiocatoreFile";
            this.RDB_NomeGiocatoreFile.Size = new System.Drawing.Size(72, 17);
            this.RDB_NomeGiocatoreFile.TabIndex = 2;
            this.RDB_NomeGiocatoreFile.TabStop = true;
            this.RDB_NomeGiocatoreFile.Text = "Nome File";
            this.RDB_NomeGiocatoreFile.UseVisualStyleBackColor = true;
            this.RDB_NomeGiocatoreFile.CheckedChanged += new System.EventHandler(this.RBN_NomeGiocatoreFile_CheckedChanged);
            // 
            // CBX_NomeGiocatore
            // 
            this.CBX_NomeGiocatore.AutoSize = true;
            this.CBX_NomeGiocatore.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CBX_NomeGiocatore.Location = new System.Drawing.Point(6, 19);
            this.CBX_NomeGiocatore.Name = "CBX_NomeGiocatore";
            this.CBX_NomeGiocatore.Size = new System.Drawing.Size(53, 17);
            this.CBX_NomeGiocatore.TabIndex = 1;
            this.CBX_NomeGiocatore.TabStop = false;
            this.CBX_NomeGiocatore.Text = "Attiva";
            this.CBX_NomeGiocatore.UseVisualStyleBackColor = true;
            this.CBX_NomeGiocatore.CheckedChanged += new System.EventHandler(this.CBX_NomeGiocatore_CheckedChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.BTN_Indietro);
            this.groupBox1.Controls.Add(this.BTN_SalvaEAvanti);
            this.groupBox1.Controls.Add(this.BTN_Avanti);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.LBL_Larghezza);
            this.groupBox1.Controls.Add(this.LBL_Altezza);
            this.groupBox1.Controls.Add(this.NUD_PercentualeEsportazione);
            this.groupBox1.Controls.Add(this.BTN_Esporta);
            this.groupBox1.Location = new System.Drawing.Point(12, 566);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 133);
            this.groupBox1.TabIndex = 12;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Esporta";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(144, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(24, 20);
            this.label1.TabIndex = 8;
            this.label1.Text = "%";
            // 
            // LBL_Larghezza
            // 
            this.LBL_Larghezza.AutoSize = true;
            this.LBL_Larghezza.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBL_Larghezza.Location = new System.Drawing.Point(6, 63);
            this.LBL_Larghezza.Name = "LBL_Larghezza";
            this.LBL_Larghezza.Size = new System.Drawing.Size(73, 16);
            this.LBL_Larghezza.TabIndex = 10;
            this.LBL_Larghezza.Text = "Larghezza:";
            // 
            // LBL_Altezza
            // 
            this.LBL_Altezza.AutoSize = true;
            this.LBL_Altezza.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBL_Altezza.Location = new System.Drawing.Point(6, 47);
            this.LBL_Altezza.Name = "LBL_Altezza";
            this.LBL_Altezza.Size = new System.Drawing.Size(54, 16);
            this.LBL_Altezza.TabIndex = 9;
            this.LBL_Altezza.Text = "Altezza:";
            // 
            // NUD_PercentualeEsportazione
            // 
            this.NUD_PercentualeEsportazione.Cursor = System.Windows.Forms.Cursors.Hand;
            this.NUD_PercentualeEsportazione.DecimalPlaces = 1;
            this.NUD_PercentualeEsportazione.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NUD_PercentualeEsportazione.Location = new System.Drawing.Point(57, 18);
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
            this.NUD_PercentualeEsportazione.Size = new System.Drawing.Size(81, 26);
            this.NUD_PercentualeEsportazione.TabIndex = 7;
            this.NUD_PercentualeEsportazione.TabStop = false;
            this.NUD_PercentualeEsportazione.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.NUD_PercentualeEsportazione.UpDownAlign = System.Windows.Forms.LeftRightAlignment.Left;
            this.NUD_PercentualeEsportazione.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.NUD_PercentualeEsportazione.ValueChanged += new System.EventHandler(this.NUD_PercentualeEsportazione_ValueChanged);
            // 
            // GBX_OpzioniBatch
            // 
            this.GBX_OpzioniBatch.Controls.Add(this.label2);
            this.GBX_OpzioniBatch.Controls.Add(this.CBX_FormatoEsportazioneBatch);
            this.GBX_OpzioniBatch.Controls.Add(this.RDB_Dopo);
            this.GBX_OpzioniBatch.Controls.Add(this.RDB_Prima);
            this.GBX_OpzioniBatch.Controls.Add(this.TBX_AggiuntaNomeFile);
            this.GBX_OpzioniBatch.Enabled = false;
            this.GBX_OpzioniBatch.Location = new System.Drawing.Point(12, 463);
            this.GBX_OpzioniBatch.Name = "GBX_OpzioniBatch";
            this.GBX_OpzioniBatch.Size = new System.Drawing.Size(200, 97);
            this.GBX_OpzioniBatch.TabIndex = 13;
            this.GBX_OpzioniBatch.TabStop = false;
            this.GBX_OpzioniBatch.Text = "Opzioni Batch";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(6, 69);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 16);
            this.label2.TabIndex = 4;
            this.label2.Text = "Formato";
            // 
            // CBX_FormatoEsportazioneBatch
            // 
            this.CBX_FormatoEsportazioneBatch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CBX_FormatoEsportazioneBatch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CBX_FormatoEsportazioneBatch.FormattingEnabled = true;
            this.CBX_FormatoEsportazioneBatch.Items.AddRange(new object[] {
            "png",
            "jpeg",
            "bmp"});
            this.CBX_FormatoEsportazioneBatch.Location = new System.Drawing.Point(77, 68);
            this.CBX_FormatoEsportazioneBatch.Name = "CBX_FormatoEsportazioneBatch";
            this.CBX_FormatoEsportazioneBatch.Size = new System.Drawing.Size(100, 24);
            this.CBX_FormatoEsportazioneBatch.TabIndex = 3;
            this.CBX_FormatoEsportazioneBatch.TabStop = false;
            // 
            // RDB_Dopo
            // 
            this.RDB_Dopo.AutoSize = true;
            this.RDB_Dopo.Location = new System.Drawing.Point(99, 19);
            this.RDB_Dopo.Name = "RDB_Dopo";
            this.RDB_Dopo.Size = new System.Drawing.Size(95, 17);
            this.RDB_Dopo.TabIndex = 2;
            this.RDB_Dopo.Text = "Aggiungi Dopo";
            this.RDB_Dopo.UseVisualStyleBackColor = true;
            // 
            // RDB_Prima
            // 
            this.RDB_Prima.AutoSize = true;
            this.RDB_Prima.Checked = true;
            this.RDB_Prima.Location = new System.Drawing.Point(6, 19);
            this.RDB_Prima.Name = "RDB_Prima";
            this.RDB_Prima.Size = new System.Drawing.Size(95, 17);
            this.RDB_Prima.TabIndex = 1;
            this.RDB_Prima.TabStop = true;
            this.RDB_Prima.Text = "Aggiungi Prima";
            this.RDB_Prima.UseVisualStyleBackColor = true;
            // 
            // TBX_AggiuntaNomeFile
            // 
            this.TBX_AggiuntaNomeFile.Location = new System.Drawing.Point(6, 42);
            this.TBX_AggiuntaNomeFile.Name = "TBX_AggiuntaNomeFile";
            this.TBX_AggiuntaNomeFile.Size = new System.Drawing.Size(188, 20);
            this.TBX_AggiuntaNomeFile.TabIndex = 0;
            this.TBX_AggiuntaNomeFile.Text = "FRAMED_";
            // 
            // BTN_Indietro
            // 
            this.BTN_Indietro.BackColor = System.Drawing.SystemColors.Control;
            this.BTN_Indietro.BackgroundImage = global::LDCornici.Properties.Resources.indietro;
            this.BTN_Indietro.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.BTN_Indietro.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_Indietro.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_Indietro.Location = new System.Drawing.Point(6, 82);
            this.BTN_Indietro.Name = "BTN_Indietro";
            this.BTN_Indietro.Size = new System.Drawing.Size(43, 43);
            this.BTN_Indietro.TabIndex = 13;
            this.BTN_Indietro.TabStop = false;
            this.BTN_Indietro.UseVisualStyleBackColor = false;
            this.BTN_Indietro.Visible = false;
            this.BTN_Indietro.Click += new System.EventHandler(this.BTN_Indietro_Click);
            // 
            // BTN_SalvaEAvanti
            // 
            this.BTN_SalvaEAvanti.BackColor = System.Drawing.SystemColors.Control;
            this.BTN_SalvaEAvanti.BackgroundImage = global::LDCornici.Properties.Resources.salva_e_avanti;
            this.BTN_SalvaEAvanti.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.BTN_SalvaEAvanti.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_SalvaEAvanti.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_SalvaEAvanti.Location = new System.Drawing.Point(108, 82);
            this.BTN_SalvaEAvanti.Name = "BTN_SalvaEAvanti";
            this.BTN_SalvaEAvanti.Size = new System.Drawing.Size(85, 43);
            this.BTN_SalvaEAvanti.TabIndex = 12;
            this.BTN_SalvaEAvanti.TabStop = false;
            this.BTN_SalvaEAvanti.UseVisualStyleBackColor = false;
            this.BTN_SalvaEAvanti.Visible = false;
            this.BTN_SalvaEAvanti.Click += new System.EventHandler(this.BTN_SalvaEAvanti_Click);
            // 
            // BTN_Avanti
            // 
            this.BTN_Avanti.BackColor = System.Drawing.SystemColors.Control;
            this.BTN_Avanti.BackgroundImage = global::LDCornici.Properties.Resources.avanti;
            this.BTN_Avanti.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.BTN_Avanti.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_Avanti.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_Avanti.Location = new System.Drawing.Point(55, 82);
            this.BTN_Avanti.Name = "BTN_Avanti";
            this.BTN_Avanti.Size = new System.Drawing.Size(43, 43);
            this.BTN_Avanti.TabIndex = 11;
            this.BTN_Avanti.TabStop = false;
            this.BTN_Avanti.UseVisualStyleBackColor = false;
            this.BTN_Avanti.Visible = false;
            this.BTN_Avanti.Click += new System.EventHandler(this.BTN_Avanti_Click);
            // 
            // BTN_Esporta
            // 
            this.BTN_Esporta.BackColor = System.Drawing.SystemColors.Control;
            this.BTN_Esporta.BackgroundImage = global::LDCornici.Properties.Resources.save;
            this.BTN_Esporta.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.BTN_Esporta.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_Esporta.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_Esporta.Location = new System.Drawing.Point(6, 82);
            this.BTN_Esporta.Name = "BTN_Esporta";
            this.BTN_Esporta.Size = new System.Drawing.Size(187, 43);
            this.BTN_Esporta.TabIndex = 6;
            this.BTN_Esporta.TabStop = false;
            this.BTN_Esporta.UseVisualStyleBackColor = false;
            this.BTN_Esporta.Click += new System.EventHandler(this.BTN_Esporta_Click);
            // 
            // BTN_MoveNome
            // 
            this.BTN_MoveNome.BackgroundImage = global::LDCornici.Properties.Resources.drag;
            this.BTN_MoveNome.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.BTN_MoveNome.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_MoveNome.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_MoveNome.Location = new System.Drawing.Point(144, 75);
            this.BTN_MoveNome.Name = "BTN_MoveNome";
            this.BTN_MoveNome.Size = new System.Drawing.Size(50, 50);
            this.BTN_MoveNome.TabIndex = 13;
            this.BTN_MoveNome.TabStop = false;
            this.BTN_MoveNome.UseVisualStyleBackColor = true;
            this.BTN_MoveNome.Click += new System.EventHandler(this.BTN_MoveNome_Click);
            // 
            // BTN_FontNome
            // 
            this.BTN_FontNome.BackgroundImage = global::LDCornici.Properties.Resources.font;
            this.BTN_FontNome.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.BTN_FontNome.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_FontNome.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_FontNome.Location = new System.Drawing.Point(144, 19);
            this.BTN_FontNome.Name = "BTN_FontNome";
            this.BTN_FontNome.Size = new System.Drawing.Size(50, 50);
            this.BTN_FontNome.TabIndex = 12;
            this.BTN_FontNome.TabStop = false;
            this.BTN_FontNome.UseVisualStyleBackColor = true;
            this.BTN_FontNome.Click += new System.EventHandler(this.BTN_FontNome_Click);
            // 
            // BTN_Reset
            // 
            this.BTN_Reset.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BTN_Reset.BackgroundImage")));
            this.BTN_Reset.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.BTN_Reset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_Reset.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_Reset.Location = new System.Drawing.Point(18, 255);
            this.BTN_Reset.Name = "BTN_Reset";
            this.BTN_Reset.Size = new System.Drawing.Size(50, 50);
            this.BTN_Reset.TabIndex = 10;
            this.BTN_Reset.TabStop = false;
            this.BTN_Reset.UseVisualStyleBackColor = true;
            this.BTN_Reset.Click += new System.EventHandler(this.BTN_Reset_Click);
            // 
            // BTN_CancellaSfondo
            // 
            this.BTN_CancellaSfondo.BackgroundImage = global::LDCornici.Properties.Resources.squares;
            this.BTN_CancellaSfondo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTN_CancellaSfondo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_CancellaSfondo.ForeColor = System.Drawing.SystemColors.ControlText;
            this.BTN_CancellaSfondo.Location = new System.Drawing.Point(156, 143);
            this.BTN_CancellaSfondo.Name = "BTN_CancellaSfondo";
            this.BTN_CancellaSfondo.Size = new System.Drawing.Size(50, 50);
            this.BTN_CancellaSfondo.TabIndex = 9;
            this.BTN_CancellaSfondo.TabStop = false;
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
            this.BTN_Antiorario.Location = new System.Drawing.Point(100, 255);
            this.BTN_Antiorario.Name = "BTN_Antiorario";
            this.BTN_Antiorario.Size = new System.Drawing.Size(50, 50);
            this.BTN_Antiorario.TabIndex = 7;
            this.BTN_Antiorario.TabStop = false;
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
            this.BTN_Orario.Location = new System.Drawing.Point(100, 199);
            this.BTN_Orario.Name = "BTN_Orario";
            this.BTN_Orario.Size = new System.Drawing.Size(50, 50);
            this.BTN_Orario.TabIndex = 6;
            this.BTN_Orario.TabStop = false;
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
            this.BTN_ZoomOut.Location = new System.Drawing.Point(156, 255);
            this.BTN_ZoomOut.Name = "BTN_ZoomOut";
            this.BTN_ZoomOut.Size = new System.Drawing.Size(50, 50);
            this.BTN_ZoomOut.TabIndex = 5;
            this.BTN_ZoomOut.TabStop = false;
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
            this.BTN_ZoomIN.Location = new System.Drawing.Point(156, 199);
            this.BTN_ZoomIN.Name = "BTN_ZoomIN";
            this.BTN_ZoomIN.Size = new System.Drawing.Size(50, 50);
            this.BTN_ZoomIN.TabIndex = 4;
            this.BTN_ZoomIN.TabStop = false;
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
            this.PictBox.Location = new System.Drawing.Point(218, 12);
            this.PictBox.Name = "PictBox";
            this.PictBox.Size = new System.Drawing.Size(554, 687);
            this.PictBox.TabIndex = 0;
            this.PictBox.TabStop = false;
            this.PictBox.Paint += new System.Windows.Forms.PaintEventHandler(this.PictBox_Paint);
            this.PictBox.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PictBox_MouseDown);
            this.PictBox.MouseMove += new System.Windows.Forms.MouseEventHandler(this.PictBox_MouseMove);
            this.PictBox.MouseUp += new System.Windows.Forms.MouseEventHandler(this.PictBox_MouseUp);
            // 
            // InserimentoCornice_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 711);
            this.Controls.Add(this.GBX_OpzioniBatch);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.GBX_NomeGiocatore);
            this.Controls.Add(this.BTN_Reset);
            this.Controls.Add(this.BTN_CancellaSfondo);
            this.Controls.Add(this.BTN_ColoreSfondo);
            this.Controls.Add(this.BTN_Antiorario);
            this.Controls.Add(this.BTN_Orario);
            this.Controls.Add(this.BTN_ZoomOut);
            this.Controls.Add(this.BTN_ZoomIN);
            this.Controls.Add(this.GBX_Giocatore);
            this.Controls.Add(this.GBX_Cornice);
            this.Controls.Add(this.PictBox);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "InserimentoCornice_Form";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LD - Cornici";
            this.GBX_Cornice.ResumeLayout(false);
            this.GBX_Cornice.PerformLayout();
            this.GBX_Giocatore.ResumeLayout(false);
            this.GBX_Giocatore.PerformLayout();
            this.GBX_NomeGiocatore.ResumeLayout(false);
            this.GBX_NomeGiocatore.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NUD_PercentualeEsportazione)).EndInit();
            this.GBX_OpzioniBatch.ResumeLayout(false);
            this.GBX_OpzioniBatch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PictBox)).EndInit();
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
        private System.Windows.Forms.Button BTN_ZoomIN;
        private System.Windows.Forms.Button BTN_ZoomOut;
        private System.Windows.Forms.Button BTN_Antiorario;
        private System.Windows.Forms.Button BTN_Orario;
        private System.Windows.Forms.Button BTN_ColoreSfondo;
        private System.Windows.Forms.Button BTN_CancellaSfondo;
        private System.Windows.Forms.Button BTN_Reset;
        private System.Windows.Forms.GroupBox GBX_NomeGiocatore;
        private System.Windows.Forms.RadioButton RDB_NomeGiocatorePersonalizzato;
        private System.Windows.Forms.RadioButton RDB_NomeGiocatoreFile;
        private System.Windows.Forms.CheckBox CBX_NomeGiocatore;
        private System.Windows.Forms.TextBox TBX_NomeGiocatore;
        private System.Windows.Forms.Button BTN_ColoreNome;
        private System.Windows.Forms.Button BTN_MoveNome;
        private System.Windows.Forms.Button BTN_FontNome;
        private System.Windows.Forms.RadioButton RDB_Cartella;
        private System.Windows.Forms.RadioButton RDB_Singola;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button BTN_SalvaEAvanti;
        private System.Windows.Forms.Button BTN_Avanti;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label LBL_Larghezza;
        private System.Windows.Forms.Button BTN_Esporta;
        private System.Windows.Forms.Label LBL_Altezza;
        private System.Windows.Forms.NumericUpDown NUD_PercentualeEsportazione;
        private System.Windows.Forms.GroupBox GBX_OpzioniBatch;
        private System.Windows.Forms.RadioButton RDB_Dopo;
        private System.Windows.Forms.RadioButton RDB_Prima;
        private System.Windows.Forms.TextBox TBX_AggiuntaNomeFile;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox CBX_FormatoEsportazioneBatch;
        private System.Windows.Forms.Button BTN_Indietro;
    }
}

