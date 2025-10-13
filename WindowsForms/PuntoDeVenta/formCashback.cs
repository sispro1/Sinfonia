using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//using TestEMV_6_1_5;
using WindowsForms.PuntoDeVenta;

namespace TestEMV_NET
{
    public partial class formCashback : Form
    {
        public formCashback()
        {
            InitializeComponent();
        }

        private void btnYes_Click(object sender, EventArgs e)
        {
            Terminal.aplicaCashBack = true;
            this.Close();
        }

        private void btnNo_Click(object sender, EventArgs e)
        {
            Terminal.aplicaCashBack = false;
            this.Close();
        }
    }
}
