using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Facturacion
{
    public partial class WFFacturacionGlobalNueva : Form
    {
        public WFFacturacionGlobalNueva()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text = "Generando la factura, espere por favor.....";


            button1.Enabled = false;


            FacturacionGlobalNueva facturacionGlobalNueva = new FacturacionGlobalNueva(dateTimePicker1.Value);

            string resp = facturacionGlobalNueva.facturarGlobal();

            textBox1.Text = resp;

        }
    }
}
