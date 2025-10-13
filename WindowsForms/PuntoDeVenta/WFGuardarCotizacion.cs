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
    public partial class WFGuardarCotizacion : Form
    {
        ICotizacion iCotizacion;
        Cotizacion cotizacion;
        List<CotizacionDetalle> lstCotizacionDetalle;
        public delegate void delegadoString(string mensaje);
        public event delegadoString guardarCotizacion;
        public WFGuardarCotizacion(ICotizacion _iCotizacion, Cotizacion _cotizacion, List<CotizacionDetalle> _lstCotizacionDetalle)
        {
            iCotizacion = _iCotizacion;
            cotizacion = _cotizacion;
            lstCotizacionDetalle = _lstCotizacionDetalle;
            InitializeComponent();
            if (cotizacion.idCliente != 0)
            {
                tbNombreCliente.Text = cotizacion.nombreCliente;
                tbNombreCliente.Enabled = false;
            }
        }
        private void btnGuardarClic(object sender, EventArgs e)
        { guardar(); }
        private void WFGuardarCotizacionKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
            else if (e.KeyCode == Keys.Enter)
                guardar();
        }
        private void guardar()
        {
            if (!string.IsNullOrWhiteSpace(tbNombreCliente.Text))
            {
                if (Validador.esAlfanumericoConEspacio(tbNombreCliente.Text))
                {
                    cotizacion.nombreCliente = tbNombreCliente.Text;
                    cotizacion.observaciones = tbObservaciones.Text;
                    Result<int> res = iCotizacion.guardarCotizacion(cotizacion, lstCotizacionDetalle);
                    if (res.isSuccess())
                    {
                        MessageBox.Show("Guardado exitoso.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        guardarCotizacion(res.getResult().ToString());
                    }
                    else
                    {
                        MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        guardarCotizacion(Errores.SIN_GUARDAR);
                    }
                    this.Close();
                }
                else
                    MessageBox.Show(Errores.NO_ALFANUMERICO_CON_ESPACIO_CAMPO.Replace(":campo", "Nombre Cliente"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
                MessageBox.Show(Errores.NO_VACIO_CAMPO.Replace(":campo", "Nombre Cliente"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        private void tbKeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsPunctuation(e.KeyChar) || char.IsSymbol(e.KeyChar))
                e.Handled = true;
        }
    }
}
