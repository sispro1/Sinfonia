using Core.Auxiliares;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsForms.PuntoDeVenta
{
    public partial class WFFolioReceta : Form
    {
        public delegate void delegadoString(Receta receta);
        public event delegadoString recetaIngresado;
        public WFFolioReceta()
        {
            InitializeComponent();
        }
        /// <summary>
        /// Se encarga de validar el texto ingresado al campo tbFolio y mandarlo a través del evento folioIngresado. Al finaliar, cierra la ventana.
        /// </summary>
        private void enviarFolio()
        {
            string mensaje = "";

            if (String.IsNullOrWhiteSpace(tbFolio.Text))
                mensaje += Errores.NO_VACIO_CAMPO.Replace(":campo", "Folio") + "\n";
            if (String.IsNullOrWhiteSpace(tbCedula.Text))
                mensaje += Errores.NO_VACIO_CAMPO.Replace(":campo", "Cédula Profesional") + "\n";

            if (mensaje.Equals(""))
            {
                Receta receta = new Receta(tbFolio.Text, tbCedula.Text, tbObservaciones.Text);
                recetaIngresado(receta);
                this.Close();
            }
            else {
                MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tbFolioKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                enviarFolio();
            }
        }

        private void tbFolioKeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            int position = tb.SelectionStart;
            String texto = tb.Text;
            texto = texto.Insert(position, "" + e.KeyChar);
            bool valido = false;

            if (Validador.esAlfanumerico(texto) || Char.IsControl(e.KeyChar))
            {
                valido = true;
            }

            if (valido)
                e.Handled = false;
            else
                e.Handled = true;
        }
    }
}
