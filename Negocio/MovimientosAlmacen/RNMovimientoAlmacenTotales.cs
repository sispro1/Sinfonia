using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Modelos;

namespace Negocio.MovimientosAlmacen
{
    public class RNMovimientoAlmacenTotales
    {
        public static MovimientoAlmacenTotales obtenerTotales(List<ArticuloCantidades> articulos)
        {
            decimal subtotal = 0, iva = 0, ieps = 0, descuento = 0, total = 0;
            int totalArticulos = 0, totalCantidad = 0;

            totalArticulos = articulos.Count;
            foreach(ArticuloCantidades ac in articulos){
                totalCantidad += ac.cantidad;
                subtotal += ac.costo;
                iva += ac.iva;
                ieps += ac.ieps;
                descuento += ac.descuento;
                //total += ac.importe;
            }
            if (subtotal < 0)
                subtotal *= -1;
            subtotal -= descuento;
            total = subtotal + iva + ieps;
            return new MovimientoAlmacenTotales(totalArticulos, totalCantidad, subtotal, iva, ieps, descuento, total);
        }
    }
}
