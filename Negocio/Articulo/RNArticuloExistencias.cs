using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Negocio.Articulo
{
    public class RNArticuloExistencias
    {
        public  static ArticulosExistencia convertirACompra(ArticulosExistencia artExist,Core.Modelos.Articulo a){
            Decimal existenciaIni = Math.Round((artExist.existenciaIni * a.relacionCompra) / a.relacionVenta,2);
            Decimal existenciaVenta = Math.Round((artExist.existenciaVenta * a.relacionCompra) / a.relacionVenta,2);
            Decimal stockMinimo = Math.Round((artExist.stockMinimo * a.relacionCompra) / a.relacionVenta,2);
            Decimal stockMaximo = Math.Round((artExist.stockMaximo * a.relacionCompra) / a.relacionVenta,2);
            Decimal totalEntradas = Math.Round((artExist.totalEntradas * a.relacionCompra) / a.relacionVenta,2);
            Decimal existenciaApartado = Math.Round((artExist.existenciaApartado * a.relacionCompra) / a.relacionVenta,2);
            Decimal existenciaActual = Math.Round((artExist.existenciaActual * a.relacionCompra) / a.relacionVenta,2);
            Decimal totalSalidas = Math.Round((artExist.totalSalidas * a.relacionCompra) / a.relacionVenta,2);
            Decimal costoPromedio = Math.Round((artExist.costoPromedio * a.relacionCompra) / a.relacionVenta,2);
            Decimal costoUltimo = Math.Round((artExist.costoUltimo * a.relacionCompra) / a.relacionVenta, 2);
            ArticulosExistencia result = new ArticulosExistencia(artExist.idArticulo,artExist.idAlmacen,artExist.idArticuloExistencia,totalEntradas,totalSalidas,existenciaActual,existenciaApartado,existenciaVenta,existenciaIni,costoPromedio,costoUltimo, artExist.ubicacion,stockMinimo,stockMaximo,artExist.fechaUltimaCompra, artExist.fechaUltimaVenta);
            return result;
        }
        public static ArticulosExistencia convertirAVenta(ArticulosExistencia artExist, Core.Modelos.Articulo a) {
            Decimal existenciaIni = Math.Round((artExist.existenciaIni * a.relacionVenta) / a.relacionCompra, 2);
            Decimal stockMinimo = Math.Round((artExist.stockMinimo * a.relacionVenta) / a.relacionCompra, 2);
            Decimal stockMaximo = Math.Round((artExist.stockMaximo * a.relacionVenta) / a.relacionCompra, 2);
            ArticulosExistencia result = new ArticulosExistencia(existenciaIni, stockMinimo, stockMaximo, artExist.ubicacion);
            return result;
        }
    }
}
