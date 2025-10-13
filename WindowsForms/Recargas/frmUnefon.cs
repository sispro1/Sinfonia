using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsForms.Recargas
{
    public partial class frmUnefon : Form
    {
        public frmUnefon()
        {
            InitializeComponent();
        }

        private void frmUnefon_Load(object sender, EventArgs e)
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

        private void btnUne20_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL658");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }

        private void btnUne30_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL659");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }

        private void btnUne50_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL652");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }

        private void btnUne150_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL654");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }

        private void btnUne200_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL655");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }

        private void btnUne300_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL656");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }

        private void btnUne500_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNumero num     = new frmNumero("TEL657");
            num.StartPosition = FormStartPosition.CenterScreen;
            num.ShowDialog();
            this.Close();
        }
    }
}