using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Core.Modelos;
using Negocio.MovimientosAlmacen;

namespace WindowsForms.MovimientosAlmacen
{
    public class ControladorTotales
    {
        TextBox tbTotalArticulos, tbTotalCantidad, tbSubtotal, tbIVA, tbIEPS, tbDescuento, tbTotal;
        public ControladorTotales(TextBox _tbTotalArticulos, TextBox _tbTotalCantidad, TextBox _tbDescuento, TextBox _tbSubtotal, TextBox _tbIVA, TextBox _tbIEPS, TextBox _tbTotal)
        {
            tbTotalArticulos = _tbTotalArticulos;
            tbTotalCantidad = _tbTotalCantidad;
            tbDescuento = _tbDescuento;
            tbSubtotal = _tbSubtotal;
            tbIVA = _tbIVA;
            tbIEPS = _tbIEPS;
            tbTotal = _tbTotal;
        }
        /// <summary>
        /// Calcula total de articulos, total de cantidades, subtotal, IVA, IEPS y total y los pinta en campos de totales
        /// </summary>
        /// <param name="articulos"></param>
        public void llenarTotales(List<ArticuloCantidades> articulos)
        {
            MovimientoAlmacenTotales totales = RNMovimientoAlmacenTotales.obtenerTotales(articulos);
            string formatoDecimales = "0.00##";
            tbTotalArticulos.Text = totales.totalArticulos.ToString();
            tbTotalCantidad.Text = totales.totalCantidad.ToString();
            tbSubtotal.Text = totales.subtotal.ToString("$0.00##");
            tbIVA.Text = totales.iva.ToString("$0.00##");
            tbIEPS.Text = totales.ieps.ToString("$0.00##");
            tbDescuento.Text = totales.descuento.ToString("$0.00##");
            tbTotal.Text = totales.total.ToString("$0.00##");            
        }
        public void limpiarCampos() {
            tbTotalArticulos.Text = "";
            tbSubtotal.Text = "";
            tbIVA.Text = "";
            tbIEPS.Text = "";
            tbDescuento.Text = "";
            tbTotal.Text = "";
            tbTotalCantidad.Text = "";
        }
        /// <summary>
        /// Envía los totales calculados
        /// </summary>
        /// <returns></returns>
        public MovimientoAlmacenTotales obtenerTotales()
        {
            decimal totalArticulos = Convert.ToDecimal(tbTotalArticulos.Text.Replace("$",""));
            decimal totalCantidad = Convert.ToDecimal(tbTotalCantidad.Text.Replace("$", ""));
            decimal subtotal = Convert.ToDecimal(tbSubtotal.Text.Replace("$", "").Replace("(", "").Replace(")", ""));
            decimal iva = Convert.ToDecimal(tbIVA.Text.Replace("$", ""));
            decimal ieps = Convert.ToDecimal(tbIEPS.Text.Replace("$", ""));
            decimal totalDescuento = Convert.ToDecimal(tbDescuento.Text.Replace("$", ""));
            //decimal totalDescuento = 0;
            //Decimal.TryParse(tbDescuento.Text, out totalDescuento);            
            decimal total = Convert.ToDecimal(tbTotal.Text.Replace("$", "").Replace("(", "").Replace(")", ""));
            return new MovimientoAlmacenTotales(totalArticulos, totalCantidad, subtotal, iva, ieps, totalDescuento, total);
        }
    }
}
