using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsForms.Recargas
{
    public partial class frmASL : Form
    {
        public frmASL()
        {
            InitializeComponent();
        }

        private void frmASL_Load(object sender, EventArgs e)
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

        private void btnASL20_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL102");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }

        private void btnASL30_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL103");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }

        private void btnASL50_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL105");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }

        private void btnASL100_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL106");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }

        private void btnASL150_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL107");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }

        private void btnASL200_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL108");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }

        private void btnASL300_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL109");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }

        private void btnASL500_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL110");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }
    }
}