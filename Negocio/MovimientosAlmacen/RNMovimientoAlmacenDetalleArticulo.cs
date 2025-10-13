using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Negocio.MovimientosAlmacen
{
    public class RNMovimientoAlmacenDetalleArticulo
    {
        public static decimal obtenerPrecioCompra(MovimientoAlmacenDetalleArticulo detalle) { 
            return detalle.precioVenta * detalle.relacionVenta;
        }
        public static String obtenerExistenciaUnidadCompra(MovimientoAlmacenDetalleArticulo detalle,String formatoDecimales) {
            decimal existencia;
            if (Decimal.TryParse(detalle.existenciaActual, out existencia))
            {
                if (detalle.relacionVenta != 0)
                {
                    return (existencia / detalle.relacionVenta).ToString(formatoDecimales);
                }
                else
                {
                    return "0";
                }
                
            }
            else
            {
                return detalle.existenciaActual;
            }
            
        }
    }
}
