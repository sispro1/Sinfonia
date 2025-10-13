using Core.Extensiones;
using Core.Modelos;
using Negocio.PuntoDeVenta;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Negocio.Articulo
{
    public class RNArticuloInfoGeneral
    {
        public static List<ArticuloPrecio> convertirAVenta(List<ArticuloPrecio> lstArtPrecios, Core.Modelos.Articulo art, string tipoRedondeo)
        {
            List<ArticuloPrecio> lventa = new List<ArticuloPrecio>();
            ArticuloPrecio artPrecio;
            for (int x = 0; x < lstArtPrecios.Count(); x++)
            {
                //decimal cantidad = Math.Round((lstArtPrecios[x].cantidad * art.relacionCompra) / art.relacionVenta, 2);
                //decimal cantidad = Math.Truncate(((lstArtPrecios[x].cantidad * art.relacionCompra) / art.relacionVenta)*100)/100;
                //decimal precioVenta = Math.Truncate(((lstArtPrecios[x].precioVenta *art.relacionVenta)/ art.relacionCompra)*100)/100;
                decimal cantidad = Math.Round((lstArtPrecios[x].cantidad * art.relacionCompra) / art.relacionVenta, 2);
                decimal precioVenta = Math.Round((lstArtPrecios[x].precioVenta * art.relacionVenta) / art.relacionCompra, 2);
                if(!art.cuota)
                precioVenta = precioVenta + (precioVenta * (art.tasaIEPSVenta / 100));
                    else
                        precioVenta = precioVenta + ((art.contenido*art.relacionVenta) * art.tasaIEPSVenta);
                precioVenta = precioVenta + (precioVenta * (art.tasaIVAVenta / 100));
                //precioVenta = RNPuntoDeVenta.manejoRedondeo(precioVenta + (precioVenta * (art.tasaIVAVenta / 100)) + (precioVenta * (art.tasaIEPSVenta / 100)), tipoRedondeo);
                //decimal utilidad = Math.Truncate(((lstArtPrecios[x].utilidad * art.relacionVenta) / art.relacionCompra)*100)/100;
                //decimal margen = Math.Truncate(((lstArtPrecios[x].margenUtilidad))*100)/100;
                decimal utilidad = Math.Round((lstArtPrecios[x].utilidad * art.relacionVenta) / art.relacionCompra, 2);
                decimal margen = Math.Round((lstArtPrecios[x].margenUtilidad), 2);
                artPrecio = new ArticuloPrecio((int)lstArtPrecios[x].idArticuloPrecio, (int)lstArtPrecios[x].idArticulo, (int)lstArtPrecios[x].noOrden, margen, precioVenta,(Decimal) cantidad, utilidad, (DateTime)lstArtPrecios[x].fechaModificacion, lstArtPrecios[x].fechaAlta);
                lventa.Add(artPrecio);
            }
            return lventa;
        }
        public static List<ArticuloPrecio> preciosConImpuestos(List<ArticuloPrecio> lstArtPrecios, Core.Modelos.Articulo art, string tipoRedondeo)
        {
            List<ArticuloPrecio> lventa = new List<ArticuloPrecio>();
            ArticuloPrecio artPrecio;
            for (int x = 0; x < lstArtPrecios.Count(); x++)
            {
                decimal precioVenta = lstArtPrecios[x].precioVenta;
                decimal precioConImpuestos = 0;
                if (!art.cuota)
                    precioConImpuestos = precioVenta + (precioVenta * (art.tasaIEPSVenta / 100));
                else
                    precioConImpuestos = precioVenta + (art.contenido * art.tasaIEPSVenta);
                precioConImpuestos = precioConImpuestos + (precioConImpuestos * (art.tasaIVAVenta / 100));

                //precioVenta = RNPuntoDeVenta.manejoRedondeo(precioVenta + (precioVenta * (art.tasaIVAVenta / 100)) + (precioVenta * (art.tasaIEPSVenta / 100)), tipoRedondeo);
                precioVenta = RNPuntoDeVenta.manejoRedondeo(precioConImpuestos, tipoRedondeo);

                artPrecio = new ArticuloPrecio((int)lstArtPrecios[x].idArticuloPrecio, (int)lstArtPrecios[x].idArticulo, (int)lstArtPrecios[x].noOrden, lstArtPrecios[x].margenUtilidad, precioVenta, lstArtPrecios[x].cantidad, lstArtPrecios[x].utilidad, (DateTime)lstArtPrecios[x].fechaModificacion, lstArtPrecios[x].fechaAlta);
                lventa.Add(artPrecio);
            }
            return lventa;
        }
        public static List<ArticuloPrecio> convertirPrecioYCantidadACompra(List<ArticuloPrecio> lstArtPrecios, Core.Modelos.Articulo art) {
            List<ArticuloPrecio> lventa = new List<ArticuloPrecio>();
            ArticuloPrecio artPrecio;
            for (int x = 0; x < lstArtPrecios.Count(); x++)
            {
                decimal cantidad = Herramientas.truncar((lstArtPrecios[x].cantidad * art.relacionCompra) / art.relacionVenta, 2);
                decimal precio = Herramientas.truncar(lstArtPrecios[x].precioVenta * art.relacionVenta,4);
                decimal utilidad = Herramientas.truncar(lstArtPrecios[x].utilidad * art.relacionVenta, 2);
                artPrecio = new ArticuloPrecio((int)lstArtPrecios[x].idArticuloPrecio, (int)lstArtPrecios[x].idArticulo, (int)lstArtPrecios[x].noOrden, lstArtPrecios[x].margenUtilidad, precio, (Decimal)cantidad, utilidad, (DateTime)lstArtPrecios[x].fechaModificacion, lstArtPrecios[x].fechaAlta);
                lventa.Add(artPrecio);
            }
            return lventa;
        }
        public static ArticuloPrecio convertirAVentaArticulo(ArticuloPrecio artPrecio, Core.Modelos.Articulo art)
        {
            ArticuloPrecio articulo;
            decimal cantidad = Herramientas.truncar((artPrecio.cantidad * art.relacionVenta) / art.relacionCompra, 2);
            decimal precio = Herramientas.redondearSiempreArriba((artPrecio.precioVenta / art.relacionVenta), 4);
            decimal utilidad = Herramientas.truncar((artPrecio.utilidad / art.relacionVenta), 2);
            articulo = new ArticuloPrecio((int)artPrecio.idArticuloPrecio, (int)artPrecio.idArticulo, (int)artPrecio.noOrden, artPrecio.margenUtilidad, precio, (Decimal)cantidad, utilidad);
            return articulo;
        }

        public static ArticuloPrecio quitarImpuestosAPrecio(ArticuloPrecio artPrecio, Core.Modelos.Articulo art)
        {
            ArticuloPrecio articuloNuevo;
            decimal precioSinImpuesto = artPrecio.precioVenta / (1+((art.tasaIEPSVenta/100) + (art.tasaIVAVenta/100)));
            precioSinImpuesto = Herramientas.redondearSiempreArriba(precioSinImpuesto, 6);
            articuloNuevo = new ArticuloPrecio(artPrecio.idArticuloPrecio, artPrecio.idArticulo, artPrecio.noOrden, artPrecio.margenUtilidad, precioSinImpuesto, artPrecio.cantidad, artPrecio.utilidad, artPrecio.fechaModificacion, artPrecio.fechaAlta);
            return articuloNuevo;
        }

        public static ArticuloPrecio ponerImpuestosAPrecio(ArticuloPrecio artPrecio, Core.Modelos.Articulo art) {
            ArticuloPrecio articuloNuevo;
          //  decimal precioSinImpuesto = Herramientas.truncar(artPrecio.precioVenta * (1 + ((art.tasaIEPSVenta / 100) + (art.tasaIVAVenta / 100))), 4);
           // decimal precioSinImpuesto2 = Herramientas.truncar((artPrecio.precioVenta+(artPrecio.precioVenta *  (1+art.tasaIEPSVenta / 100))) * (art.tasaIVAVenta / 100), 4);

            decimal precioSinImpuesto = artPrecio.precioVenta * (1+art.tasaIEPSVenta / 100);

            precioSinImpuesto = precioSinImpuesto + precioSinImpuesto * (art.tasaIVAVenta / 100);

            articuloNuevo = new ArticuloPrecio(artPrecio.idArticuloPrecio, artPrecio.idArticulo, artPrecio.noOrden, artPrecio.margenUtilidad, precioSinImpuesto, artPrecio.cantidad, artPrecio.utilidad, artPrecio.fechaModificacion, artPrecio.fechaAlta);
            return articuloNuevo;
        }
    }
}
