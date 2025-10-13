using Core.Interfaces.MovimientoAlmacen;
using Core.Modelos;
using Negocio.MovimientosAlmacen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsForms.MovimientosAlmacen
{
    public class ControladorDetalleArticulo
    {
        public delegate void delegadoPreciosCostosUC(bool pcUC);
        public event delegadoPreciosCostosUC cambioCheckPreciosCostosUC;

        TextBox tbRelacionCompraVenta, tbExistenciaActual, tbPrecioVenta;
        CheckBox chkPreciosCostosUC;
        Label lblPrecio;
        IMovimientoAlmacenDetalleArticulo iDetalleArticulo;
        int idArticuloActual;
        int idAlmacenActual = 0;
        public ControladorDetalleArticulo(TextBox _tbRelacionCompraVenta, TextBox _tbExistenciaActual, TextBox _tbPrecioVenta, CheckBox _chkPreciosCostosUC, IMovimientoAlmacenDetalleArticulo _iDetalleArticulo, Label _lblPrecio) {
            iDetalleArticulo = _iDetalleArticulo;
            tbRelacionCompraVenta = _tbRelacionCompraVenta;
            tbExistenciaActual = _tbExistenciaActual;
            tbPrecioVenta = _tbPrecioVenta;
            lblPrecio = _lblPrecio;
            chkPreciosCostosUC = _chkPreciosCostosUC;
            chkPreciosCostosUC.CheckedChanged += new System.EventHandler(chkPrecioCostoUCCheckChanged);
        }
        /// <summary>
        /// Consulta la relacion compra venta, el precio de venta y la existencia actual del artículo y los pinta en campos
        /// </summary>
        /// <param name="idArticulo"></param>
        public void llenarDetalleArticulo(int idArticulo) {
            idArticuloActual = idArticulo;
            string formatoDecimales = "0.##";
            Result<MovimientoAlmacenDetalleArticulo> result = iDetalleArticulo.obtenerDetalleArticulo(idArticulo, idAlmacenActual);
            if (result.isSuccess()) {
                MovimientoAlmacenDetalleArticulo detalle = result.getResult();
                tbRelacionCompraVenta.Text = detalle.relacionCompra.ToString(formatoDecimales) + " " + detalle.unidadCompra + "/" + detalle.relacionVenta.ToString(formatoDecimales) + " " + detalle.unidadVenta;
               
                if (chkPreciosCostosUC.Checked)
                {
                    tbExistenciaActual.Text = RNMovimientoAlmacenDetalleArticulo.obtenerExistenciaUnidadCompra(detalle, formatoDecimales) + " " + detalle.unidadCompra;
                    tbPrecioVenta.Text = "" + RNMovimientoAlmacenDetalleArticulo.obtenerPrecioCompra(detalle).ToString(formatoDecimales);
                }
                else {
                    decimal existenciaActual;
                    if (Decimal.TryParse(detalle.existenciaActual, out existenciaActual))
                    {
                        tbExistenciaActual.Text = existenciaActual.ToString(formatoDecimales) + " " + detalle.unidadVenta;
                    }
                    else {
                        tbExistenciaActual.Text = detalle.existenciaActual;
                    }
                    
                    tbPrecioVenta.Text = detalle.precioVenta.ToString("C");
                }
                    
            }
        }
        /// <summary>
        /// Cambia el label del checkbox "Precios"
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void chkPrecioCostoUCCheckChanged(object sender, EventArgs e) {
            if (chkPreciosCostosUC.Checked)
                lblPrecio.Text = "PRECIO A UNIDAD COMPRA";
            else
                lblPrecio.Text = "PRECIO A UNIDAD VENTA";
            if (idArticuloActual != 0) {
                llenarDetalleArticulo(idArticuloActual);
                cambioCheckPreciosCostosUC(chkPreciosCostosUC.Checked);
            }
        }
        public void limpiarDetalleArticulo() {
            idArticuloActual = 0;
            tbExistenciaActual.Text = "";
            tbPrecioVenta.Text = "";
            tbRelacionCompraVenta.Text = "";
        }
        public void establecerIdAlmacenActual(int idAlmacen) {
            idAlmacenActual = idAlmacen;
            llenarDetalleArticulo(idArticuloActual);
        }
    }
}
