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
    public partial class formCashback3 : Form
    {

        public String signoMoneda = "";
        public String currency = "";
        public string amount = "";
        public formCashback3()
        {
            InitializeComponent();
        }

        private void formCashback3_Load(object sender, EventArgs e)
        {
            lblSigno.Text = signoMoneda;
            lblMoneda.Text = currency;

            double auxAmount = 0.0;
            double auxAmountCB = 0.0;
            double auxCost = 0.0;
            double total = 0.0;

            Double.TryParse(amount, out auxAmount);
            Double.TryParse(Terminal.amountCashback, out auxAmountCB);
            Double.TryParse(Terminal.cpIntegraEMV.dbgGetCostServiceCashBack(), out auxCost);
            total = auxAmount + auxAmountCB + auxCost;
            Importe.Text = total.ToString("N2");

            Terminal.cashBackApplied = false;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            Terminal.cashBackApplied = true;
            Terminal.amountTotalCashback = Importe.Text;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Terminal.cashBackApplied = false;
            this.Close();
        }
    }
}
