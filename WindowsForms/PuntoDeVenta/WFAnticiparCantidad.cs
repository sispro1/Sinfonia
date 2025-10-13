using Core.Auxiliares;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace WindowsForms.PuntoDeVenta
{
    public partial class WFAnticiparCantidad : Form
    {

        public delegate void delegadoCantidad(Decimal cantidad);
        public event delegadoCantidad cantidadAnticipada;

        public WFAnticiparCantidad()
        {
            InitializeComponent();
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                decimal de;
                if (Decimal.TryParse(tbCantidad.Text, out de)){
                    enviarCantidad();
                }
                else {
                    MessageBox.Show(Errores.NO_DECIMAL__POSITIVO_CAMPO.Replace(":campo", "cantidad"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void enviarCantidad()
        {
            if (!string.IsNullOrWhiteSpace(tbCantidad.Text))
            {
                Decimal cantidad = Convert.ToDecimal(tbCantidad.Text);
                if (cantidad > 0)
                {
                    errorAnticipa.SetError(tbCantidad, "");
                    cantidadAnticipada(cantidad);
                    this.Close();
                }
                else
                {
                    errorAnticipa.SetError(tbCantidad, Errores.NO_DECIMAL_POSITIVO);
                }                
            }
            else
            {
                errorAnticipa.SetError(tbCantidad, Errores.NO_VACIO);
            }
            
        }

        private void tbCantidad_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            int position = tb.SelectionStart;
            String texto = tb.Text;
            texto = texto.Insert(position, "" + e.KeyChar);
            bool valido = false;
            var val = new Regex(@"^(([.][0-9]{0,2})|([0-9]{0,9}([.][0-9]{0,2})?))$");
            if (val.IsMatch(texto) || Char.IsControl(e.KeyChar))
            {
                valido = true;
            }
            /*
            if (Validador.esDecimal(texto,false,0,0) || Char.IsControl(e.KeyChar))
            {
                valido = true;
            }*/

            if (valido)
                e.Handled = false;
            else
                e.Handled = true;
        }

        private void tbCantidad_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(tbCantidad.Text))
            {
                errorAnticipa.SetError(tbCantidad, "");
            }
        }

        private void WFAnticiparCantidad_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }
    }
}
