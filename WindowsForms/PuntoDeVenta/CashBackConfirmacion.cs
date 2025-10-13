using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsForms.PuntoDeVenta
{
    public partial class CashBackConfirmacion : Form
    {

        public String signoMoneda = "";
        public String currency = "";
        public string amount = "";
        public CashBackConfirmacion()
        {
            InitializeComponent();
        }

        private void CashBackConfirmacion_Load(object sender, EventArgs e)
        {
            lblSigno.Text = signoMoneda;
            lblMoneda.Text = currency;

            double auxAmount = 0.0;
            double auxAmountCB = 0.0;
            double auxCost = 0.0;
            double total = 0.0;

            Double.TryParse(amount, out auxAmount);
            Double.TryParse(Banamex.amountCashback, out auxAmountCB);
            //Double.TryParse(Banamex.cpIntegraEMV.dbgGetCostServiceCashBack(), out auxCost);
            total = auxAmount + auxAmountCB + auxCost;
            Importe.Text = total.ToString("N2");

            Banamex.cashBackApplied = false;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            Banamex.cashBackApplied = true;
            Banamex.amountTotalCashback = Importe.Text;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Banamex.cashBackApplied = false;
            this.Close();
        }
    }
}
