using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Negocio.PuntoDeVenta
{
    public class RNPreciosArticuloPuntoDeVenta
    {
        /// <summary>
        /// Regresa la lista de precios de articulos con las reglas necesarias
        /// </summary>
        /// <param name="listaArticulos"></param>
        /// <returns></returns>
        public static List<ArticuloPrecioCantidad> obtenerListaPrecios(List<ArticuloPrecio> listaArticulos, decimal iva, decimal ieps)
        {
            List<ArticuloPrecioCantidad> articulos = new List<ArticuloPrecioCantidad>();
            decimal precio,PrecioIepsSinIVA = 0;
            foreach (ArticuloPrecio obj in listaArticulos)
            {
                PrecioIepsSinIVA = obj.precioVenta * (1 + ieps / 100);
                precio = PrecioIepsSinIVA + PrecioIepsSinIVA*(iva / 100);
                //articulos.Add(new ArticuloPrecioCantidad(Math.Round(precio,2), obj.cantidad));
                //articulos.Add(new ArticuloPrecioCantidad(Math.Truncate(precio*100)/100, obj.cantidad));
                articulos.Add(new ArticuloPrecioCantidad(Math.Round(precio, 2), obj.cantidad));

            }

            //listaArticulos.ForEach(a => articulos.Add(new ArticuloPrecioCantidad(a.precioVenta + (a.precioVenta * (iva / 100)) + (a.precioVenta * (ieps / 100)), a.cantidad)));

            //listaArticulos.ForEach(a => articulos.Add(new ArticuloPrecioCantidad((a.precioVenta + (a.precioVenta * (ieps / 100))) * (a.precioVenta * (iva / 100)), a.cantidad)));
            return articulos;
        }
        /// <summary>
        /// Devuelve el precio que aplica dentro de las ofertas que recibe como parametro.
        /// Devuelve -1 si no aplica ningun precio.
        /// </summary>
        /// <param name="listaOfertas"></param>
        /// <param name="cantidad"></param>
        public static decimal obtenerPrecioPorOfertas(List<ArticuloOferta> listaOfertas, decimal cantidad,string telefono,decimal cantidadMayo){
            DateTime hoy = DateTime.Now;
            List<ArticuloOferta> ofertasEspeciales = new List<ArticuloOferta>();
            List<ArticuloOferta> ofertasVolante = new List<ArticuloOferta>();
            List<ArticuloOferta> ofertasBandas = new List<ArticuloOferta>();

            if (listaOfertas != null) {
                foreach (ArticuloOferta o in listaOfertas)
                {
                    if (o.activo)
                    {
                        switch (o.tipo)
                        {
                            case 1:
                                ofertasBandas.Add(o);
                                break;
                            case 2:
                                ofertasVolante.Add(o);
                                break;
                            case 3:
                                ofertasEspeciales.Add(o);
                                break;
                        }
                    }
                    ///Despensa

                    //if (!o.activo)
                    //{
                    //    switch (o.tipo)
                    //    {
                    //        case 1:
                    //            ofertasBandas.Add(o);
                    //            break;
                    //        case 2:
                    //            ofertasVolante.Add(o);
                    //            break;
                    //        case 3:
                    //            ofertasEspeciales.Add(o);
                    //            break;
                    //    }
                    //}
                }

                foreach (ArticuloOferta o in ofertasEspeciales)
                {

                    //if (o.telefono != "")
                    //{
                    //    if ((o.fechaInicio <= hoy && hoy <= o.fechaTermino) && o.telefono==telefono)
                    //    {
                    //        if ((o.cantidadMinima <= cantidad && cantidad <= o.cantidadMaxima) || (o.cantidadMinima <= cantidad && o.cantidadMaxima == 0))
                    //        {
                    //            return o.precioVenta;
                    //        }
                    //    }
                    //}



                    if (o.fechaInicio <= hoy && hoy <= o.fechaTermino)
                    {

                        if ((o.cantidadMinima <= cantidad && cantidad <= o.cantidadMaxima) || (o.cantidadMinima <= cantidad && o.cantidadMaxima == 0))
                        {
                            return o.precioVenta;
                        }
                    }
                }

                foreach (ArticuloOferta o in ofertasVolante)
                {
                    if (o.fechaInicio <= hoy && hoy <= o.fechaTermino)
                    {
                        if ((o.cantidadMinima <= cantidad && cantidad <= o.cantidadMaxima) || (o.cantidadMinima <= cantidad && o.cantidadMaxima == 0))
                        {
                            return o.precioVenta;
                        }
                    }
                }

                if (cantidadMayo>0 &&(cantidad >= cantidadMayo))
                {

                    foreach (ArticuloOferta o in ofertasBandas)
                    {



                        if (o.fechaInicio <= hoy && hoy <= o.fechaTermino)
                        {
                            if (o.noOrden == 3)
                            {
                                return o.precioVenta;
                                
                            }
                        }
                    }


                }
            

                foreach (ArticuloOferta o in ofertasBandas)
                {


                  

                    if (o.fechaInicio <= hoy && hoy <= o.fechaTermino)
                    {
                        if ((o.cantidadMinima <= cantidad && cantidad <= o.cantidadMaxima) || (o.cantidadMinima <= cantidad && o.cantidadMaxima == 0))
                        {
                            return o.precioVenta;
                        }
                    }
                    //Despensas


                    //if ((o.cantidadMinima <= cantidad && cantidad <= o.cantidadMaxima) || (o.cantidadMinima <= cantidad && o.cantidadMaxima == 0))
                    //{
                    //    return o.precioVenta;
                    //}

                }
            }
            return -1;
        }
        /// <summary>
        /// Devuelve el nivel precio que aplica dentro de los precios por agrupador que recibe como parametro.
        /// Devuelve -1 si no aplica ningun nivel de precio.
        /// </summary>
        /// <param name="listaPreciosAgrupador"></param>
        /// <param name="cantidad">La cantidad deberá ser la suma de cantidades de articulos que tengan el mismo agrupador</param>
        /// <returns></returns>
        public static int obtenerNivelPrecioPorAgrupador(List<PrecioAgrupador> listaPreciosAgrupador, decimal cantidad) { 
            int nivelPrecio = -1;
            if(listaPreciosAgrupador != null){
                foreach(PrecioAgrupador pa in listaPreciosAgrupador){
                    if(pa.activo){
                        if (cantidad >= pa.cantidad) {
                            nivelPrecio = pa.nivelPrecio;
                        }
                    }
                }
            }
            return nivelPrecio;
        }
        /// <summary>
        /// Devuelve el precio de acuerdo a lo niveles de precio del articulo.
        /// Devuelve -1 si la lista está vacía o es nula.
        /// </summary>
        /// <param name="listaPrecios"></param>
        /// <param name="cantidad"></param>
        /// <returns></returns>
        public static decimal obtenerPrecioArticulo(List<ArticuloPrecio> listaPrecios, decimal cantidad) {
            decimal precio = -1;
            if (listaPrecios != null) { 
                foreach(ArticuloPrecio ap in listaPrecios){
                    if (cantidad >= ap.cantidad) {
                        precio = ap.precioVenta;
                    }
                }
            }
            return precio;
        }

        public static int obtenerIdOfertas(List<ArticuloOferta> listaOfertas, decimal cantidad)
        {
            DateTime hoy = DateTime.Now;
            List<ArticuloOferta> ofertasEspeciales = new List<ArticuloOferta>();

            if (listaOfertas != null)
            {
                foreach (ArticuloOferta o in listaOfertas)
                {
                    if (o.activo)
                    {
                        switch (o.tipo)
                        {

                            case 3:
                                ofertasEspeciales.Add(o);
                                break;
                        }
                    }
                }

                foreach (ArticuloOferta o in ofertasEspeciales)
                {
                    if (o.fechaInicio <= hoy && hoy <= o.fechaTermino)
                    {
                        if ((o.cantidadMinima <= cantidad && cantidad <= o.cantidadMaxima) || (o.cantidadMinima <= cantidad && o.cantidadMaxima == 0))
                        {
                            return o.idArticuloOferta;
                        }
                    }
                }
            }

            return -1;

        }

        public static decimal obtenerCantidadTotalArticulo(int idArticulo, List<ArticuloAgrupadorCantidad> articulosGrid)
        {
            decimal cantidad = 0;
            foreach (ArticuloAgrupadorCantidad a in articulosGrid) {
                if (a.idArticulo == idArticulo)
                    cantidad += a.cantidad;
            }
            return cantidad;
        }
    }
}
