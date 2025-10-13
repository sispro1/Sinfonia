using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsForms.Recargas
{
    public partial class frmTelcel : Form
    {
        public frmTelcel()
        {
            InitializeComponent();
        }

        private void frmTelcel_Load(object sender, EventArgs e)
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

        private void btnTel10_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL010");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }

        private void btnTel20_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL020");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }

        private void btnTel30_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL030");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }

        private void btnTel50_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL050");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }

        private void btnTel100_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL100");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }

        private void btnTel150_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL150");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }

        private void btnTel200_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL200");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }

        private void btnTel300_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL300");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }

        private void btnTel500_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL500");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }
    }
}