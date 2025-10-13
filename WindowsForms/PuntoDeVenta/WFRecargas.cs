using Core.Auxiliares;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Recargas.Servicios;
using Repositorio.Configuraciones;
using Repositorio.Repositorio;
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
    public partial class WFRecargas : Form
    {
        IProductoRecargas iPR;
        public ProductoRecargas producto;
        public String celular;
        public delegate void delegadoRecarga(String celular);
        public event delegadoRecarga celularGuardado;
        RecargasServicios recargas;
        List<ProductoRecargas> productos;

        public WFRecargas(RecargasServicios recargas)
        {
            InitializeComponent();

            this.recargas = recargas;
            var list      = new List<ProductoRecargas>(recargas.productos);

            this.productos = list.OrderBy(p => {
                if (p == null || String.IsNullOrEmpty(p.name)) return "";
                return p.name.TrimStart().ToLowerInvariant();
            }).ToList();

            llenarProductos();
        }

        /// <summary>
        /// Llenar el combo de productos de recargas
        /// </summary>
        private void llenarProductos()
        {
            ProductoRecargas pr = new ProductoRecargas();
            pr.name             = "Seleccione una opción";

            productos.Insert(0, pr);

            cbProductos.DataSource    = productos;
            cbProductos.DisplayMember = "name";
            cbProductos.ValueMember   = "opid";
            cbProductos.SelectedIndex = 0;
        }

        private void habilitarBoton(Button btn, bool habilitar)
        {
            btn.Enabled = habilitar;

            if (habilitar)
            {
                btn.BackColor                  = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
                btn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            }
            else
            {
                btn.BackColor                  = System.Drawing.SystemColors.ControlLight;
                btn.FlatAppearance.BorderColor = System.Drawing.SystemColors.ScrollBar;
            }
        }

        private void cbProductos_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool flag = cbProductos.SelectedIndex != 0;

            habilitarBoton(btnAceptar, flag);

            tbCelular.Enabled      = flag;
            tbConfirmacion.Enabled = flag;
            lbMonto.Text           = flag ? ((ProductoRecargas)cbProductos.SelectedItem).monto.ToString("N") : "0.00";
            tbCelular.Text         = flag ? tbCelular.Text : "";
            tbConfirmacion.Text    = flag ? tbConfirmacion.Text : "";
        }

        private void tbCelular_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb   = (TextBox)sender;
            int position = tb.SelectionStart;
            String texto = tb.Text.Trim();
            texto        = texto.Insert(position, "" + e.KeyChar);
            bool valido  = false;

            if (Validador.esNumerico(texto, 13) || Char.IsControl(e.KeyChar))
            {
                if (Char.IsControl(e.KeyChar) && e.KeyChar == 22)
                {
                    valido = false;
                }
                else
                {
                    valido = true;
                    errorRecarga.SetError(tb, "");
                }
            }

            if (valido)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (validateRecarga())
            {
                producto = (ProductoRecargas)cbProductos.SelectedItem;
                celular  = tbConfirmacion.Text;

                celularGuardado(celular);

                this.Close();
            }
            else
            {
                MessageBox.Show("Números de celular invalidos");
            } 
        }

        /// <summary>
        /// Validacion del numero celular y el producto elegido
        /// </summary>
        /// <returns></returns>
        private bool validateRecarga()
        {
            bool valido = true;

            if (!string.IsNullOrWhiteSpace(tbCelular.Text) && !string.IsNullOrWhiteSpace(tbConfirmacion.Text))
            {
                if (!Validador.esNumerico(tbCelular.Text, 13))
                {
                    errorRecarga.SetError(tbCelular, Errores.NO_NUMERICO_CAMPO.Replace(":campo", "celular"));
                    valido = false;
                }
                else
                {
                    errorRecarga.SetError(tbCelular, "");
                }

                if (!Validador.esNumerico(tbConfirmacion.Text, 13))
                {
                    errorRecarga.SetError(tbConfirmacion, Errores.NO_NUMERICO_CAMPO.Replace(":campo", "confirmación"));
                    valido = false;
                }
                else
                {
                    errorRecarga.SetError(tbCelular, "");
                }

                if (!tbCelular.Text.Equals(tbConfirmacion.Text))
                {
                    valido = false;
                }
                else if(tbCelular.Text.Length != 10)
                {
                    valido = false;
                }
            }

            return valido;
        }

        private void WFRecargas_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.G)
            {
                if (btnAceptar.Enabled)
                {
                    btnAceptar_Click(sender,e);
                }
            }
            else if(e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }
    }    
}