using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsForms.Recargas
{
    public partial class frmIusacell : Form
    {
        public frmIusacell()
        {
            InitializeComponent();
        }

        private void frmIusacell_Load(object sender, EventArgs e)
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

        private void btnIus20_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL708");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }

        private void btnIus30_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL709");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }

        private void btnIus50_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL702");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }

        private void btnIus100_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL703");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }

        private void btnIus200_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL705");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }

        private void btnIus300_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL706");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }

        private void btnIus500_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL707");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }
    }
}