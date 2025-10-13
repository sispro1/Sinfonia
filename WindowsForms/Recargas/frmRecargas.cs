using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsForms.Recargas
{
    public partial class frmRecargas : Form
    {
        public frmRecargas()
        {
            InitializeComponent();
        }

        private void frmRecargas_Load(object sender, EventArgs e)
        {
            var bmp   = new Bitmap(WindowsForms.Properties.Resources.LogoSinfonia_95X95);
            this.Icon = Icon.FromHandle(bmp.GetHicon());
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                this.Close();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void btnTelcel_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmTelcel tel     = new frmTelcel();
            tel.StartPosition = FormStartPosition.CenterScreen;
            tel.ShowDialog();
            this.Close();
        }

        private void btnMovistar_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmMovistar mov   = new frmMovistar();
            mov.StartPosition = FormStartPosition.CenterScreen;
            mov.ShowDialog();
            this.Close();
        }

        private void btnASL_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmASL asl        = new frmASL();
            asl.StartPosition = FormStartPosition.CenterScreen;
            asl.ShowDialog();
            this.Close();
        }

        private void btnVirgin_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmVirgin vir     = new frmVirgin();
            vir.StartPosition = FormStartPosition.CenterScreen;
            vir.ShowDialog();
            this.Close();
        }

        private void btnATT_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmATT att        = new frmATT();
            att.StartPosition = FormStartPosition.CenterScreen;
            att.ShowDialog();
            this.Close();
        }

        private void btIusacell_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmIusacell ius   = new frmIusacell();
            ius.StartPosition = FormStartPosition.CenterScreen;
            ius.ShowDialog();
            this.Close();
        }

        private void btnUnefon_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmUnefon une     = new frmUnefon();
            une.StartPosition = FormStartPosition.CenterScreen;
            une.ShowDialog();
            this.Close();
        }
    }
}