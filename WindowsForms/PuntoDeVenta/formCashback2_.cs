using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Input;
using WindowsForms.PuntoDeVenta;
//using TestEMV_6_1_5;

namespace TestEMV_NET
{
    public partial class formCashback2_ : Form
    {
        public String signo = "";
        public String currency = "";

        public formCashback2_()
        {
            InitializeComponent();

            Importe.SelectionStart = 0;
            Importe.Focus();
            //Importe.PreviewLostKeyboardFocus += new KeyboardFocusChangedEventHandler(Importe_PreviewLostKeyboardFocus);
            Importe.MaxLength = 9;

            //System.Windows.Input.InputManager.Current.PreNotifyInput += new NotifyInputEventHandler(PreNotifyInput);
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Terminal.cashBackApplied = false;
            this.Close();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if(String.IsNullOrEmpty(Importe.Text))
            {
                MessageBox.Show("El importe no debe ir vacío.");
                Importe.Focus();
                return;
            }

            Double valor = 0;
            Double.TryParse(Importe.Text, out valor);
            if (valor == 0)
            {
                MessageBox.Show("Importe incorrecto.");
                Importe.Focus();
                return;
            }

            //Valida que el monto a retirar sea menor al monto maximo para cashback
            double tempMax = 0;
            Double.TryParse(Terminal.cpIntegraEMV.dbgGetMaxAmountCashBack(), out tempMax);
            if (valor > tempMax)
            {
                MessageBox.Show("El importe a retirar no debe ser mayor\r\n al importe máximo permitido para retiro");
                Importe.Focus();
                return;
            }

            Terminal.cashBackApplied = true;
            Terminal.amountCashback = Importe.Text;
            this.Close();
        }

        private void formCashback2_Load(object sender, EventArgs e)
        {
            lblSigno.Text = signo;
            lblMoneda.Text = currency;

            double temp = 0;
            Double.TryParse(Terminal.cpIntegraEMV.dbgGetMaxAmountCashBack(), out temp);

            maximo.Text = lblSigno.Text + " " + temp.ToString("N2");
            costo.Text = lblSigno.Text + " " + Terminal.cpIntegraEMV.dbgGetCostServiceCashBack();

            if (!string.IsNullOrEmpty(Terminal.amountCashback))
            {
                Importe.Text = Terminal.amountCashback;
                Importe.SelectionStart = Importe.Text.Length;
            }

            Importe.Focus();
        }

        private void btnUno_Click(object sender, EventArgs e)
        {
            if (Importe.Text.Length >= 9)
                return;

            if (Importe.Text.Contains('.'))
                Importe.Text = Importe.Text.Split('.')[0];

            Button button = (Button)sender;
            Importe.AppendText(button.Text);

            if (!Importe.Text.Equals(""))
                Importe.Text = Tools.FormatoMonedaCashback(Importe.Text);

            //Importe.SelectionStart = Importe.Text.Length;
            Importe.Select(Importe.Text.Length, 0);
            Importe.Focus();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (Importe.Text.Length == 0)
                return;

            if (Importe.Text.Contains('.'))
                Importe.Text = Importe.Text.Split('.')[0];

            Importe.Text = Importe.Text.Remove(Importe.Text.Length - 1);

            if (!Importe.Text.Equals(""))
                Importe.Text = Tools.FormatoMonedaCashback(Importe.Text);

            //Importe.SelectionStart = Importe.Text.Length;
            Importe.Select(Importe.Text.Length, 0);
            Importe.Focus();
        }

        private void Importe_KeyUp(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (Importe.Text.Contains('.'))
                Importe.Text = Importe.Text.Split('.')[0];

            if (!Importe.Text.Equals(""))
                Importe.Text = Tools.FormatoMonedaCashback(Importe.Text);


            //Importe.SelectionStart = Importe.Text.Length;
            Importe.Select(Importe.Text.Length, 0);
            Importe.Focus(); 
        }

        private void Importe_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 46)
                e.Handled = true;
            else
               e.Handled = Tools.isAmount(e, Importe.Text);
        }
    }
}
