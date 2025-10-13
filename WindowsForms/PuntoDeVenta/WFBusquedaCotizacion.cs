using Core.Auxiliares;
using Core.Interfaces.Repositorio;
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
    public partial class WFBusquedaCotizacion : Form
    {
        ICotizacion iCotizacion;
        public delegate void delegadoBusqueda(string ID);
        public event delegadoBusqueda elementoSeleccionado;

        public WFBusquedaCotizacion(ICotizacion iCotizacion)
        {
            InitializeComponent();
            this.iCotizacion = iCotizacion;
        }

        private void tbCliente_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (string.IsNullOrWhiteSpace(tbCliente.Text))
                {
                    errorCliente.SetError(tbCliente,Errores.NO_VACIO);
                }
                else
                {
                    Result<DataTable> res = iCotizacion.consultaCotizacionPorClienteDataTable(tbCliente.Text);
                    if (res.isSuccess())
                    {
                        cargarCotizaciones(res.getResult());
                    }
                    else
                    {
                        MessageBox.Show(Errores.SIN_RESULTADOS, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }                
            }
        }

        private void cargarCotizaciones(DataTable cotizaciones)
        {
            dgCotizacion.DataSource = cotizaciones;
            dgCotizacion.Columns["id_cotizacion"].Visible = false;
            dgCotizacion.Columns["nombre"].HeaderText = "CLIENTE";
            dgCotizacion.Columns["fecha_registro"].HeaderText = "FECHA REG";
            dgCotizacion.Columns["total_articulos"].HeaderText = "ARTICULOS";
            dgCotizacion.Focus();
        }

        private void WFBusquedaCotizacion_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        private void tbCliente_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            int position = tb.SelectionStart;
            String texto = tb.Text;
            texto = texto.Insert(position, "" + e.KeyChar);
            bool valido = false;

            if (Validador.esAlfanumericoConEspacio(texto) || Char.IsControl(e.KeyChar))
            {
                valido = true;
            }

            if (valido)
                e.Handled = false;
            else
                e.Handled = true;
        }

        private void enviarID()
        {
            if (dgCotizacion.Rows.Count != 0)
            {
                DataGridViewRow row = this.dgCotizacion.CurrentRow;
                DialogResult dRes = MessageBox.Show("¿Desea agregar la cotización del cliente " + row.Cells["nombre"].Value.ToString().ToUpper() + "?", "Agregar cotización", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dRes == DialogResult.Yes)
                {
                    elementoSeleccionado(row.Cells["id_cotizacion"].Value.ToString());
                    this.Close();
                }
            }           
        }

        private void dgCotizacion_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                enviarID();
            }
        }

        private void dgCotizacion_DoubleClick(object sender, EventArgs e)
        {
            enviarID();
        }

        private void tbCliente_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(tbCliente.Text))
            {
                errorCliente.SetError(tbCliente, "");
            }
        }

        private void WFBusquedaCotizacion_Load(object sender, EventArgs e)
        {
            var bmp   = new Bitmap(WindowsForms.Properties.Resources.LogoSinfonia_95X95);
            this.Icon = Icon.FromHandle(bmp.GetHicon());

            Result<DataTable> res = iCotizacion.consultaCotizacionPorDefualt();
            if (res.isSuccess())
            {
                cargarCotizaciones(res.getResult());
            }
            else
            {
                MessageBox.Show(Errores.SIN_RESULTADOS, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
