using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Negocio.PuntoDeVenta
{
    public class RNPromocionesPuntoDeVenta
    {
        /// <summary>
        /// Crear una sola lista de una lista de super y una lista de mayoreo
        /// </summary>
        /// <param name="lstArticulosSuper"></param>
        /// <param name="lstArticulosMayoreo"></param>
        /// <returns></returns>
        public static List<ArticuloPuntoVenta> juntarListas(List<ArticuloPuntoVenta> lstArticulosSuper, List<ArticuloPuntoVenta> lstArticulosMayoreo)
        {
            //Las listas no pueden ser nulas
            if (lstArticulosSuper == null || lstArticulosMayoreo == null)
                return new List<ArticuloPuntoVenta>();
            //Agregar los artículos de super a la lista venta (general)
            //List<ArticuloPuntoVenta> lstArticulosVenta = lstArticulosSuper.ToList();
            List<ArticuloPuntoVenta> lstArticulosVenta = new List<ArticuloPuntoVenta>();
            foreach (ArticuloPuntoVenta artPVS in lstArticulosSuper)
            {
                //Buscar si el artículo está repetido
                ArticuloPuntoVenta art = lstArticulosVenta.Find(a => a.claveArticulo == artPVS.claveArticulo);
                //Si el artículo no está repetido
                if (art == null)
                {
                    ArticuloPuntoVenta artSR = new ArticuloPuntoVenta(artPVS);
                    if (artSR.esUnidadCompra)
                        //Multiplicar la cantidad de mayoreo por la relación de venta para que todo esté en valores de venta
                        artSR.cantidad = artSR.cantidad * artSR.relacionVenta;
                    //Agregar el nuevo artículo
                    lstArticulosVenta.Add(artSR);
                }
                //Si el artículo está repetido
                else
                {
                    //Sumar cantidades
                    if (artPVS.esUnidadCompra)
                        //Multiplicar la cantidad de mayoreo por la relación de venta para que todo esté en valores de venta
                        art.cantidad += artPVS.cantidad * artPVS.relacionVenta;
                    else
                        art.cantidad += artPVS.cantidad;
                    //Sumar importes
                    art.importe += artPVS.importe;
                }
            }
            foreach (ArticuloPuntoVenta artPVM in lstArticulosMayoreo)
            {
                //Buscar si el artículo ya existe en la lista para no duplicar
                ArticuloPuntoVenta artRepetido = lstArticulosVenta.Find(x => x.claveArticulo == artPVM.claveArticulo);
                if (artRepetido != null)
                {
                    //Multiplicar la cantidad de mayoreo por la relación de venta para que todo esté en valores de venta
                    artRepetido.cantidad += artPVM.cantidad * artPVM.relacionVenta;
                    //Sumar los importes
                    artRepetido.importe += artPVM.importe;
                }
                else
                {
                    ArticuloPuntoVenta artSR = new ArticuloPuntoVenta(artPVM);
                    //Multiplicar la cantidad de mayoreo por la relación de venta para que todo esté en valores de venta
                    artSR.cantidad = artPVM.cantidad * artPVM.relacionVenta;
                    //Agregar el nuevo artículo
                    lstArticulosVenta.Add(artSR);
                }
            }
            return lstArticulosVenta;
        }
        public static List<ArticuloPuntoVenta> juntarListaArticulosConPromociones(List<ArticuloPuntoVenta> lstArticulos, List<ArticuloPuntoVenta> lstArticulosPromocion)
        {
            //Las listas no pueden ser nulas
            if (lstArticulos == null || lstArticulosPromocion == null)
                return new List<ArticuloPuntoVenta>();
            //Agregar los artículos de promoción a la lista de artículos general
            foreach (ArticuloPuntoVenta artPVP in lstArticulosPromocion)
            {
                //Buscar si el artículo está repetido
                ArticuloPuntoVenta art = lstArticulos.Find(a => a.claveArticulo == artPVP.claveArticulo);
                //Si el artículo no está repetido
                if (art == null)
                {
                    ArticuloPuntoVenta artSR = new ArticuloPuntoVenta(artPVP);
                    if (artSR.esUnidadCompra)
                        //Multiplicar la cantidad de mayoreo por la relación de venta para que todo esté en valores de venta
                        artSR.cantidad = artSR.cantidad * artSR.relacionVenta;
                    //Agregar el nuevo artículo
                    lstArticulos.Add(artSR);
                }
                //Si el artículo está repetido
                else
                {
                    //Sumar cantidades
                    if (artPVP.esUnidadCompra)
                        //Multiplicar la cantidad de mayoreo por la relación de venta para que todo esté en valores de venta
                        art.cantidad += artPVP.cantidad * artPVP.relacionVenta;
                    else
                        art.cantidad += artPVP.cantidad;
                    //Sumar importes
                    art.importe += artPVP.importe;
                }
            }
            return lstArticulos;
        }
    }
}
