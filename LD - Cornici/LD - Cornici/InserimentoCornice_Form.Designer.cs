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
            this.BTN_FileSfondo = new System.Windows.Forms.Button();
            this.TBX_FileSfondo = new System.Windows.Forms.TextBox();
            this.Esporta = new System.Windows.Forms.GroupBox();
            this.numericUpDown2 = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.BTN_Esporta = new System.Windows.Forms.Button();
            this.BTN_Antiorario = new System.Windows.Forms.Button();
            this.BTN_Orario = new System.Windows.Forms.Button();
            this.BTN_ZoomOut = new System.Windows.Forms.Button();
            this.BTN_ZoomIN = new System.Windows.Forms.Button();
            this.PictBox = new System.Windows.Forms.PictureBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.Esporta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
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
            this.TBX_FileCornice.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TBX_FileCornice.Location = new System.Drawing.Point(6, 17);
            this.TBX_FileCornice.Name = "TBX_FileCornice";
            this.TBX_FileCornice.ReadOnly = true;
            this.TBX_FileCornice.Size = new System.Drawing.Size(152, 22);
            this.TBX_FileCornice.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.BTN_FileSfondo);
            this.groupBox2.Controls.Add(this.TBX_FileSfondo);
            this.groupBox2.Location = new System.Drawing.Point(12, 65);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(200, 47);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Foto di Sfondo";
            // 
            // BTN_FileSfondo
            // 
            this.BTN_FileSfondo.Location = new System.Drawing.Point(164, 17);
            this.BTN_FileSfondo.Name = "BTN_FileSfondo";
            this.BTN_FileSfondo.Size = new System.Drawing.Size(30, 23);
            this.BTN_FileSfondo.TabIndex = 1;
            this.BTN_FileSfondo.Text = "...";
            this.BTN_FileSfondo.UseVisualStyleBackColor = true;
            this.BTN_FileSfondo.Click += new System.EventHandler(this.BTN_FileSfondo_Click);
            // 
            // TBX_FileSfondo
            // 
            this.TBX_FileSfondo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TBX_FileSfondo.Location = new System.Drawing.Point(6, 17);
            this.TBX_FileSfondo.Name = "TBX_FileSfondo";
            this.TBX_FileSfondo.ReadOnly = true;
            this.TBX_FileSfondo.Size = new System.Drawing.Size(152, 22);
            this.TBX_FileSfondo.TabIndex = 0;
            // 
            // Esporta
            // 
            this.Esporta.Controls.Add(this.numericUpDown2);
            this.Esporta.Controls.Add(this.numericUpDown1);
            this.Esporta.Controls.Add(this.comboBox1);
            this.Esporta.Controls.Add(this.BTN_Esporta);
            this.Esporta.Location = new System.Drawing.Point(12, 449);
            this.Esporta.Name = "Esporta";
            this.Esporta.Size = new System.Drawing.Size(200, 100);
            this.Esporta.TabIndex = 3;
            this.Esporta.TabStop = false;
            this.Esporta.Text = "Esporta Immagine";
            // 
            // numericUpDown2
            // 
            this.numericUpDown2.Location = new System.Drawing.Point(6, 45);
            this.numericUpDown2.Name = "numericUpDown2";
            this.numericUpDown2.Size = new System.Drawing.Size(107, 20);
            this.numericUpDown2.TabIndex = 3;
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Location = new System.Drawing.Point(6, 19);
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(107, 20);
            this.numericUpDown1.TabIndex = 2;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(6, 71);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(107, 21);
            this.comboBox1.TabIndex = 1;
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
            // 
            // BTN_Antiorario
            // 
            this.BTN_Antiorario.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BTN_Antiorario.BackgroundImage")));
            this.BTN_Antiorario.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.BTN_Antiorario.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_Antiorario.Location = new System.Drawing.Point(18, 174);
            this.BTN_Antiorario.Name = "BTN_Antiorario";
            this.BTN_Antiorario.Size = new System.Drawing.Size(50, 50);
            this.BTN_Antiorario.TabIndex = 7;
            this.BTN_Antiorario.UseVisualStyleBackColor = true;
            this.BTN_Antiorario.Click += new System.EventHandler(this.BTN_Antiorario_Click);
            // 
            // BTN_Orario
            // 
            this.BTN_Orario.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BTN_Orario.BackgroundImage")));
            this.BTN_Orario.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.BTN_Orario.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_Orario.Location = new System.Drawing.Point(18, 118);
            this.BTN_Orario.Name = "BTN_Orario";
            this.BTN_Orario.Size = new System.Drawing.Size(50, 50);
            this.BTN_Orario.TabIndex = 6;
            this.BTN_Orario.UseVisualStyleBackColor = true;
            this.BTN_Orario.Click += new System.EventHandler(this.BTN_Orario_Click);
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
            this.BTN_ZoomOut.Click += new System.EventHandler(this.BTN_ZoomOut_Click);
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
            this.BTN_ZoomIN.Click += new System.EventHandler(this.BTN_ZoomIN_Click);
            // 
            // PictBox
            // 
            this.PictBox.BackColor = System.Drawing.SystemColors.Window;
            this.PictBox.BackgroundImage = global::LDCornici.Properties.Resources.squares;
            this.PictBox.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.PictBox.InitialImage = null;
            this.PictBox.Location = new System.Drawing.Point(218, 12);
            this.PictBox.Name = "PictBox";
            this.PictBox.Size = new System.Drawing.Size(554, 537);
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
            this.ClientSize = new System.Drawing.Size(784, 561);
            this.Controls.Add(this.BTN_Antiorario);
            this.Controls.Add(this.BTN_Orario);
            this.Controls.Add(this.BTN_ZoomOut);
            this.Controls.Add(this.BTN_ZoomIN);
            this.Controls.Add(this.Esporta);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.PictBox);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "InserimentoCornice_Form";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Inserimento Cornice";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.Esporta.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PictBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox PictBox;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button BTN_FileCornice;
        private System.Windows.Forms.TextBox TBX_FileCornice;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button BTN_FileSfondo;
        private System.Windows.Forms.TextBox TBX_FileSfondo;
        private System.Windows.Forms.GroupBox Esporta;
        private System.Windows.Forms.NumericUpDown numericUpDown2;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Button BTN_Esporta;
        private System.Windows.Forms.Button BTN_ZoomIN;
        private System.Windows.Forms.Button BTN_ZoomOut;
        private System.Windows.Forms.Button BTN_Antiorario;
        private System.Windows.Forms.Button BTN_Orario;
    }
}

