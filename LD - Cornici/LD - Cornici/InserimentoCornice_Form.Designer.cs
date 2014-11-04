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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.BTN_FileCornice = new System.Windows.Forms.Button();
            this.TBX_FileCornice = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.BTN_FileGiocatore = new System.Windows.Forms.Button();
            this.TBX_FileGiocatore = new System.Windows.Forms.TextBox();
            this.Esporta = new System.Windows.Forms.GroupBox();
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
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.Esporta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NUD_PercentualeEsportazione)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PictBox)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.BTN_FileCornice);
            this.groupBox1.Controls.Add(this.TBX_FileCornice);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 47);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Cornice";
            // 
            // BTN_FileCornice
            // 
            this.BTN_FileCornice.Location = new System.Drawing.Point(164, 17);
            this.BTN_FileCornice.Name = "BTN_FileCornice";
            this.BTN_FileCornice.Size = new System.Drawing.Size(30, 23);
            this.BTN_FileCornice.TabIndex = 1;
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
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.BTN_FileGiocatore);
            this.groupBox2.Controls.Add(this.TBX_FileGiocatore);
            this.groupBox2.Location = new System.Drawing.Point(12, 65);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(200, 47);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Foto Giocatore";
            // 
            // BTN_FileGiocatore
            // 
            this.BTN_FileGiocatore.Location = new System.Drawing.Point(164, 17);
            this.BTN_FileGiocatore.Name = "BTN_FileGiocatore";
            this.BTN_FileGiocatore.Size = new System.Drawing.Size(30, 23);
            this.BTN_FileGiocatore.TabIndex = 1;
            this.BTN_FileGiocatore.Text = "...";
            this.BTN_FileGiocatore.UseVisualStyleBackColor = true;
            this.BTN_FileGiocatore.Click += new System.EventHandler(this.BTN_FileSfondo_Click);
            // 
            // TBX_FileGiocatore
            // 
            this.TBX_FileGiocatore.BackColor = System.Drawing.SystemColors.Window;
            this.TBX_FileGiocatore.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TBX_FileGiocatore.Location = new System.Drawing.Point(6, 17);
            this.TBX_FileGiocatore.Name = "TBX_FileGiocatore";
            this.TBX_FileGiocatore.ReadOnly = true;
            this.TBX_FileGiocatore.Size = new System.Drawing.Size(152, 22);
            this.TBX_FileGiocatore.TabIndex = 0;
            // 
            // Esporta
            // 
            this.Esporta.Controls.Add(this.LBL_Larghezza);
            this.Esporta.Controls.Add(this.LBL_Altezza);
            this.Esporta.Controls.Add(this.label1);
            this.Esporta.Controls.Add(this.NUD_PercentualeEsportazione);
            this.Esporta.Controls.Add(this.BTN_Esporta);
            this.Esporta.Location = new System.Drawing.Point(12, 549);
            this.Esporta.Name = "Esporta";
            this.Esporta.Size = new System.Drawing.Size(200, 100);
            this.Esporta.TabIndex = 3;
            this.Esporta.TabStop = false;
            this.Esporta.Text = "Esporta Immagine";
            // 
            // LBL_Larghezza
            // 
            this.LBL_Larghezza.AutoSize = true;
            this.LBL_Larghezza.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBL_Larghezza.Location = new System.Drawing.Point(6, 76);
            this.LBL_Larghezza.Name = "LBL_Larghezza";
            this.LBL_Larghezza.Size = new System.Drawing.Size(73, 16);
            this.LBL_Larghezza.TabIndex = 5;
            this.LBL_Larghezza.Text = "Larghezza:";
            // 
            // LBL_Altezza
            // 
            this.LBL_Altezza.AutoSize = true;
            this.LBL_Altezza.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBL_Altezza.Location = new System.Drawing.Point(6, 60);
            this.LBL_Altezza.Name = "LBL_Altezza";
            this.LBL_Altezza.Size = new System.Drawing.Size(54, 16);
            this.LBL_Altezza.TabIndex = 4;
            this.LBL_Altezza.Text = "Altezza:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(89, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(24, 20);
            this.label1.TabIndex = 3;
            this.label1.Text = "%";
            // 
            // NUD_PercentualeEsportazione
            // 
            this.NUD_PercentualeEsportazione.DecimalPlaces = 1;
            this.NUD_PercentualeEsportazione.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NUD_PercentualeEsportazione.Location = new System.Drawing.Point(6, 19);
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
            this.BTN_Esporta.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_Esporta.Location = new System.Drawing.Point(119, 19);
            this.BTN_Esporta.Name = "BTN_Esporta";
            this.BTN_Esporta.Size = new System.Drawing.Size(75, 73);
            this.BTN_Esporta.TabIndex = 0;
            this.BTN_Esporta.Text = "Esporta\r\nImmagine";
            this.BTN_Esporta.UseVisualStyleBackColor = false;
            this.BTN_Esporta.Click += new System.EventHandler(this.BTN_Esporta_Click);
            // 
            // BTN_ColoreSfondo
            // 
            this.BTN_ColoreSfondo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_ColoreSfondo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_ColoreSfondo.Location = new System.Drawing.Point(12, 118);
            this.BTN_ColoreSfondo.Name = "BTN_ColoreSfondo";
            this.BTN_ColoreSfondo.Size = new System.Drawing.Size(138, 50);
            this.BTN_ColoreSfondo.TabIndex = 8;
            this.BTN_ColoreSfondo.Text = "Colore Sfondo";
            this.BTN_ColoreSfondo.UseVisualStyleBackColor = true;
            this.BTN_ColoreSfondo.Click += new System.EventHandler(this.BTN_ColoreSfondo_Click);
            // 
            // BTN_Reset
            // 
            this.BTN_Reset.BackgroundImage = global::LDCornici.Properties.Resources.reset;
            this.BTN_Reset.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.BTN_Reset.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_Reset.Location = new System.Drawing.Point(156, 342);
            this.BTN_Reset.Name = "BTN_Reset";
            this.BTN_Reset.Size = new System.Drawing.Size(50, 50);
            this.BTN_Reset.TabIndex = 10;
            this.BTN_Reset.UseVisualStyleBackColor = true;
            this.BTN_Reset.Click += new System.EventHandler(this.BTN_Reset_Click);
            // 
            // BTN_CancellaSfondo
            // 
            this.BTN_CancellaSfondo.BackgroundImage = global::LDCornici.Properties.Resources.squares;
            this.BTN_CancellaSfondo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_CancellaSfondo.ForeColor = System.Drawing.SystemColors.ControlText;
            this.BTN_CancellaSfondo.Location = new System.Drawing.Point(12, 174);
            this.BTN_CancellaSfondo.Name = "BTN_CancellaSfondo";
            this.BTN_CancellaSfondo.Size = new System.Drawing.Size(138, 50);
            this.BTN_CancellaSfondo.TabIndex = 9;
            this.BTN_CancellaSfondo.Text = "Nessuno Sfondo";
            this.BTN_CancellaSfondo.UseVisualStyleBackColor = true;
            this.BTN_CancellaSfondo.Click += new System.EventHandler(this.BTN_CancellaSfondo_Click);
            // 
            // BTN_Antiorario
            // 
            this.BTN_Antiorario.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BTN_Antiorario.BackgroundImage")));
            this.BTN_Antiorario.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.BTN_Antiorario.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_Antiorario.Location = new System.Drawing.Point(156, 286);
            this.BTN_Antiorario.Name = "BTN_Antiorario";
            this.BTN_Antiorario.Size = new System.Drawing.Size(50, 50);
            this.BTN_Antiorario.TabIndex = 7;
            this.BTN_Antiorario.UseVisualStyleBackColor = true;
            this.BTN_Antiorario.MouseDown += new System.Windows.Forms.MouseEventHandler(this.BTN_Antiorario_MouseDown);
            this.BTN_Antiorario.MouseUp += new System.Windows.Forms.MouseEventHandler(this.BTN_Antiorario_MouseUp);
            // 
            // BTN_Orario
            // 
            this.BTN_Orario.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BTN_Orario.BackgroundImage")));
            this.BTN_Orario.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.BTN_Orario.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_Orario.Location = new System.Drawing.Point(156, 230);
            this.BTN_Orario.Name = "BTN_Orario";
            this.BTN_Orario.Size = new System.Drawing.Size(50, 50);
            this.BTN_Orario.TabIndex = 6;
            this.BTN_Orario.UseVisualStyleBackColor = true;
            this.BTN_Orario.MouseDown += new System.Windows.Forms.MouseEventHandler(this.BTN_Orario_MouseDown);
            this.BTN_Orario.MouseUp += new System.Windows.Forms.MouseEventHandler(this.BTN_Orario_MouseUp);
            // 
            // BTN_ZoomOut
            // 
            this.BTN_ZoomOut.BackgroundImage = global::LDCornici.Properties.Resources.OUT;
            this.BTN_ZoomOut.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.BTN_ZoomOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_ZoomOut.Location = new System.Drawing.Point(156, 174);
            this.BTN_ZoomOut.Name = "BTN_ZoomOut";
            this.BTN_ZoomOut.Size = new System.Drawing.Size(50, 50);
            this.BTN_ZoomOut.TabIndex = 5;
            this.BTN_ZoomOut.UseVisualStyleBackColor = true;
            this.BTN_ZoomOut.MouseDown += new System.Windows.Forms.MouseEventHandler(this.BTN_ZoomOut_MouseDown);
            this.BTN_ZoomOut.MouseUp += new System.Windows.Forms.MouseEventHandler(this.BTN_ZoomOut_MouseUp);
            // 
            // BTN_ZoomIN
            // 
            this.BTN_ZoomIN.BackgroundImage = global::LDCornici.Properties.Resources.IN;
            this.BTN_ZoomIN.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.BTN_ZoomIN.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_ZoomIN.Location = new System.Drawing.Point(156, 118);
            this.BTN_ZoomIN.Name = "BTN_ZoomIN";
            this.BTN_ZoomIN.Size = new System.Drawing.Size(50, 50);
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
            this.PictBox.InitialImage = null;
            this.PictBox.Location = new System.Drawing.Point(218, 12);
            this.PictBox.Name = "PictBox";
            this.PictBox.Size = new System.Drawing.Size(554, 637);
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
            this.ClientSize = new System.Drawing.Size(784, 661);
            this.Controls.Add(this.BTN_Reset);
            this.Controls.Add(this.BTN_CancellaSfondo);
            this.Controls.Add(this.BTN_ColoreSfondo);
            this.Controls.Add(this.BTN_Antiorario);
            this.Controls.Add(this.BTN_Orario);
            this.Controls.Add(this.BTN_ZoomOut);
            this.Controls.Add(this.BTN_ZoomIN);
            this.Controls.Add(this.Esporta);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.PictBox);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "InserimentoCornice_Form";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LD - Cornici";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.Esporta.ResumeLayout(false);
            this.Esporta.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NUD_PercentualeEsportazione)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PictBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox PictBox;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button BTN_FileCornice;
        private System.Windows.Forms.TextBox TBX_FileCornice;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button BTN_FileGiocatore;
        private System.Windows.Forms.TextBox TBX_FileGiocatore;
        private System.Windows.Forms.GroupBox Esporta;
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
    }
}

