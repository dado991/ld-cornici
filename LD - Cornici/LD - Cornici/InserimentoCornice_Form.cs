using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace LDCornici
{
    public partial class InserimentoCornice_Form : Form
    {
        private string pathCornice;
        private string pathSfondo;
        private Image Cornice;
        private Image Sfondo;


        public InserimentoCornice_Form()
        {
            InitializeComponent();
            Cornice = null;
            Sfondo = null;
            pathCornice = "";
            pathSfondo = "";
        }

        private void BTN_FileCornice_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.CheckFileExists = true;
                ofd.CheckPathExists = true;
                ofd.Multiselect = false;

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

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    pathSfondo = ofd.FileName;
                    TBX_FileSfondo.Text = ofd.FileName;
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
                Cornice = Image.FromFile(pathCornice);                

                //adatto la form alla cornice
                int deltaX = PictBox.Width - Cornice.Width;
                int deltaY = PictBox.Height - Cornice.Height;

                this.Width -= deltaX;
                this.Height -= deltaY;

                PictBox.Width -= deltaX;
                PictBox.Height -= deltaY;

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
                Sfondo = Image.FromFile(pathSfondo);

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
        private Point posizioneSfondo = new Point(0, 0);
        private Point mousePosition = new Point();
        private bool mouseDown = false;

        private void PictBox_Paint(object sender, PaintEventArgs e)
        {
            Graphics GEnv = e.Graphics;
            GraphicsState s = GEnv.Save();
            //se non c'è ne un sfondo, ne una cornice
            if(Cornice == null && Sfondo == null)
            {
                GEnv.DrawString("Aggiungere una foto e una cornice", this.Font, Brushes.Black, new PointF(0f, 0f));
            }

            //se c'è uno sfondo la disegno
            if (Sfondo != null)
            {
                GEnv.Transform = w2v;

                GEnv.DrawImage(Sfondo, posizioneSfondo);

                GEnv.Restore(s);
            }

            //se c'è una cornice la disegno
            if (Cornice != null)
            {
                GEnv.DrawImage(Cornice, new Point(0, 0));
            }            
        }

        private void PictBox_MouseDown(object sender, MouseEventArgs e)
        {
            mouseDown = true;

            Point p = transformPoint(v2w,e.Location);

            mousePosition.X = p.X - posizioneSfondo.X;
            mousePosition.Y = p.Y - posizioneSfondo.Y;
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

                posizioneSfondo.X = p.X - mousePosition.X;
                posizioneSfondo.Y = p.Y - mousePosition.Y;
                PictBox.Invalidate();
            }
        }

        private Point transformPoint(Matrix m, Point pt)
        {
            Point[] p = new Point[] { pt };
            v2w.TransformPoints(p);
            return p[0];
        }

        private void BTN_Orario_Click(object sender, EventArgs e)
        {         
            v2w.RotateAt(-1, new PointF(posizioneSfondo.X + Sfondo.Width / 2, posizioneSfondo.Y + Sfondo.Height / 2));
            w2v.RotateAt(1, new PointF(posizioneSfondo.X + Sfondo.Width / 2, posizioneSfondo.Y + Sfondo.Height / 2));
            PictBox.Invalidate();
        }

        private void BTN_Antiorario_Click(object sender, EventArgs e)
        {
            v2w.RotateAt(1, new PointF(posizioneSfondo.X + Sfondo.Width / 2, posizioneSfondo.Y + Sfondo.Height / 2));
            w2v.RotateAt(-1, new PointF(posizioneSfondo.X + Sfondo.Width / 2, posizioneSfondo.Y + Sfondo.Height / 2));
            PictBox.Invalidate();
        }

        private void BTN_ZoomIN_Click(object sender, EventArgs e)
        {
            v2w.Scale(0.8f, 0.8f);
            w2v.Scale(1.25f, 1.25f);
            PictBox.Invalidate();
        }

        private void BTN_ZoomOut_Click(object sender, EventArgs e)
        {
            v2w.Scale(1.25f, 1.25f);
            w2v.Scale(0.8f, 0.8f);
            PictBox.Invalidate();            
        }
    }
}
