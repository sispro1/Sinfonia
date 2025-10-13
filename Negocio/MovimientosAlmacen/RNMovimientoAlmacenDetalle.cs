using Core.Auxiliares;
using Core.Interfaces.Articulo;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Negocio.MovimientosAlmacen
{
    public class RNMovimientoAlmacenDetalle
    {

        //CONSTANTES PARA TABLA ARTICULOS
        int _ivaTasa = 0;
        int _iepsTasa = 1;
        const int _IdArticulo = 2;
        const int _IdUnidadMedida = 3;
        const int _Consecutivo = 4;
        const int _Clave = 5;
        const int _Nombre = 6;
        const int _Cantidad = 7;
        const int _Unidad = 8;
        const int _Costo = 9;
        const int _Subtotal = 10;
        const int _IVA_CALCULADO = 11;
        const int _IEPS_CALCULADO = 12;
        const int _Importe = 13;
        const int _IdMovimientoAlmacenDetalle = 14;
        const int _esUnidadCompra = 15;
        const int _relacionVenta = 16;
        const int _idProveedor = 17;
        const int _claveFamilia = 17;
        const int _claveAgrupador = 18;
        const int _claveLinea = 19;

        public static List<MovimientoAlmacenDetalle> obtenerListaConConfiguracion(DataTable articulos, EsquemaMovimientosAlmacen movimiento, int idMovimientoAlmacen, int idAlmacen, MovimientoAlmacenReglas reglas, IArticuloAdicionalesABC iArtAdc) {
            List<MovimientoAlmacenDetalle> detalles = new List<MovimientoAlmacenDetalle>();
            MovimientoAlmacenDetalle detalle;
            decimal cantidad, costo, cantidadExistencia, relacionVenta, subtotal, iva, ieps, descuento;
            int entradaArticulo = reglas.entradaArticulo;
            int salidaArticulo = reglas.salidaArticulo;
            int entradaArticuloExistencia = reglas.entradaArticuloExistencia;
            int salidaArticuloExistencia = reglas.salidaArticuloExistencia;

            //generarConfiguracion(movimiento);
            foreach (DataRow r in articulos.Rows) {
                int idArticulo = Convert.ToInt32(r[_IdArticulo]);
                bool vendeSinEx = false;
                Result<ArticuloAdicionales> resAdicionales = iArtAdc.consultaPorIdArticulo(idArticulo);
                if (resAdicionales.isSuccess())
                    vendeSinEx = resAdicionales.getResult().vendeSinExistencia;

                relacionVenta = Convert.ToDecimal(r[_relacionVenta]);
                costo = Convert.ToDecimal(r[_Costo]);
                if (Convert.ToInt32(r[_esUnidadCompra]) == 1)
                {
                    cantidad = Convert.ToDecimal(r[_Cantidad]) * relacionVenta;
                    cantidadExistencia = cantidad;
                }
                else
                {
                    cantidad = Convert.ToDecimal(r[_Cantidad]);
                    cantidadExistencia = cantidad;
                }

                subtotal = Convert.ToDecimal(r[_Subtotal]);
                iva = Convert.ToDecimal(r[_IVA_CALCULADO]);
                ieps = Convert.ToDecimal(r[_IEPS_CALCULADO]);
                descuento = Convert.ToDecimal(r["DESCUENTO"]);
                    
                //if (movimiento == EsquemaMovimientosAlmacen.AjusteInventario)
                //{
                //    if (cantidad < 0)
                //    {
                //        entradaArticulo = 0;
                //        salidaArticulo = 1;
                //        entradaArticuloExistencia = 0;
                //        salidaArticuloExistencia = 1;
                //    }
                //    else
                //    {
                //        entradaArticulo = 1;
                //        salidaArticulo = 0;
                //        entradaArticuloExistencia = 1;
                //        salidaArticuloExistencia = 0;
                //    }
                //}
                //else {
                //    cantidadExistencia = cantidadExistencia * reglas.factor;
                //}
                if (movimiento != EsquemaMovimientosAlmacen.AjusteInventario)
                {
                    cantidad = cantidad * reglas.factor;
                    cantidadExistencia = cantidadExistencia * reglas.factor;
                }
                costo = costo * reglas.factor;

                int idMAD = 0;
                if (movimiento.Equals(EsquemaMovimientosAlmacen.DevolucionCliente) || movimiento.Equals(EsquemaMovimientosAlmacen.DevolucionProveedor))
                    int.TryParse(r[_IdMovimientoAlmacenDetalle].ToString(), out idMAD);
                detalle = new MovimientoAlmacenDetalle(
                    idMAD,
                    idMovimientoAlmacen,
                    idAlmacen,
                    idArticulo,
                    Convert.ToInt32(r[_Consecutivo]),
                    cantidad,
                    costo,
                    Convert.ToInt32(r[_IdUnidadMedida]),
                    descuento, //descuento
                    Convert.ToDecimal(r[_Importe]),
                    entradaArticulo,
                    salidaArticulo,
                    entradaArticuloExistencia,
                    salidaArticuloExistencia,
                    reglas.afectaCostoUltimo,
                    reglas.afectaCostoPromedio,
                    cantidadExistencia,
                    vendeSinEx,
                    subtotal,
                    iva,
                    ieps);

                detalles.Add(detalle);
                
            }
            return detalles;
        }

        public static void cambiarCantidadesUnidadVenta(DataTable articulos)
        {
            foreach (DataRow r in articulos.Rows)
            {
                bool esUnidadCompra = Convert.ToInt32(r[_esUnidadCompra]) == 1;
                if (esUnidadCompra) { 
                    decimal cantidadUnidadVenta = Convert.ToDecimal(r[_Cantidad]) * Convert.ToDecimal(r[_relacionVenta]);
                    r[_Cantidad] = cantidadUnidadVenta;
                }
            }
        }
        public static void cambiarCantidadesUnidadCompra(DataTable articulos)
        {
            foreach (DataRow r in articulos.Rows)
            {
                bool esUnidadCompra = Convert.ToInt32(r[_esUnidadCompra]) == 1;
                if (esUnidadCompra)
                {
                    decimal relacionVenta = Convert.ToDecimal(r[_relacionVenta]);
                    decimal cantidadUnidadCompra;
                    if (relacionVenta != 0)
                    {
                        cantidadUnidadCompra = Convert.ToDecimal(r[_Cantidad]) / relacionVenta;
                    }
                    else {
                        cantidadUnidadCompra = 0;
                    }
                    
                    r[_Cantidad] = cantidadUnidadCompra;
                }
            }
        }
    }
}
