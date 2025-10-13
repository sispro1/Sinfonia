using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsForms.Recargas
{
    public partial class frmATT : Form
    {
        public frmATT()
        {
            InitializeComponent();
        }

        private void frmATT_Load(object sender, EventArgs e)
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

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmRecargas rec   = new frmRecargas();
            rec.StartPosition = FormStartPosition.CenterScreen;
            rec.ShowDialog();
            this.Close();
        }

        private void btnATT20_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL722");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }

        private void btnATT30_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL723");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }

        private void btnATT50_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL725");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }

        private void btnATT100_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL726");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }

        private void btnATT200_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL728");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }

        private void btnATT150_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL727");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }

        private void btnATT300_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL729");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }

        private void btnATT500_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL740");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }
    }
}