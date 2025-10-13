using Core.Auxiliares;
using Core.Interfaces.Articulo;
using Core.Interfaces.Premio;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Negocio.PuntoDeVenta;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using WindowsForms.Modelos;

namespace WindowsForms.PuntoDeVenta
{
    public class ControladorPremios
    {
        //IArticuloInfoGeneralABC iArticulo;
        //IArticuloPrecioABC iPrecios;
        IPremio iPremio;
        //IArticuloOfertaABC iOfertas;
        //IPrecioAgrupador iPreciosAgrupador;

        public ControladorPremios(IPremio _iPremio) {
            //this.iArticulo = _iArticulo;
           this.iPremio = _iPremio;
            //this.iOfertas = _iOfertas;
            //this.iPreciosAgrupador = _iPreciosAgrupador;
        }
        /// <summary>
        /// Obtiene una lista con los niveles de precios del artículo solicitado
        /// </summary>
        /// <param name="idArticulo"></param>
        /// <returns></returns>
        public List<ArticuloPremioCantidad> obtenerNivelesPremioEnLista(int id_concurso)
        {
            List<ArticuloPremioCantidad> listaPremios = new List<ArticuloPremioCantidad>();
            Result<List<ArticuloPremioCantidad>> res = iPremio.consultaPremioCantidad(id_concurso);
            if (res.isSuccess())
            {

                //// Result<Core.Modelos.Articulo> resArt = iArticulo.consultaPorId(idPromocion);
                // if (res.)
                // {
                //     Core.Modelos.Articulo art = resArt.getResult();
                //     listaPrecios = RNPreciosArticuloPuntoDeVenta.obtenerListaPrecios(res.getResult().OrderBy(o => o.noOrden).ToList(),art.tasaIVAVenta , art.tasaIEPSVenta);
                // }
                // else {
                //     MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Información del artículo"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // }
                listaPremios = res.getResult().OrderBy(o => o.noOrden).ToList();
            }
            else {
                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo","Niveles de premios"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return listaPremios;
        }



        public ConcursoDetalle obtenerDetalleConcurso(int id_concurso)
        {
            ConcursoDetalle objConcurso = new ConcursoDetalle();
            Result<ConcursoDetalle> res = iPremio.consultaDetalleConcurso(id_concurso);
            if (res.isSuccess())
            {
                objConcurso = res.getResult();
                //// Result<Core.Modelos.Articulo> resArt = iArticulo.consultaPorId(idPromocion);
                // if (res.)
                // {
                //     Core.Modelos.Articulo art = resArt.getResult();
                //     listaPrecios = RNPreciosArticuloPuntoDeVenta.obtenerListaPrecios(res.getResult().OrderBy(o => o.noOrden).ToList(),art.tasaIVAVenta , art.tasaIEPSVenta);
                // }
                // else {
                //     MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Información del artículo"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // }

            }
            else
            {
                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Niveles de premios"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return objConcurso;
        }


        public decimal obtenerTotalVendido(int id_lineaNegocio, int id_usuario)
        {
            List<ArticuloPremioCantidad> listaPremios = new List<ArticuloPremioCantidad>();
            Result<decimal> res = iPremio.consultaTotalVendidoLineaNegocio(id_lineaNegocio, id_usuario);

            decimal total = 0;

            if (res.isSuccess())
            {
                
                total = res.getResult();

                //// Result<Core.Modelos.Articulo> resArt = iArticulo.consultaPorId(idPromocion);
                // if (res.)
                // {
                //     Core.Modelos.Articulo art = resArt.getResult();
                //     listaPrecios = RNPreciosArticuloPuntoDeVenta.obtenerListaPrecios(res.getResult().OrderBy(o => o.noOrden).ToList(),art.tasaIVAVenta , art.tasaIEPSVenta);
                // }
                // else {
                //     MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Información del artículo"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // }
               // listaPremios = res.getResult().OrderBy(o => o.noOrden).ToList();
            }
            else
            {
                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Niveles de premios"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return total;
        }

        public List<TipVenta> obtenerTipVenta()
        {
            List<TipVenta> listaTips = new List<TipVenta>();
            Result<List<TipVenta>> res = iPremio.consultaTipVenta();

            //TipVenta objConcurso = new TipVenta();
            //Result<TipVenta> res = iPremio.consultaTipVenta();
            if (res.isSuccess())
            {
                listaTips = res.getResult();
                

            }
            else
            {
                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Niveles de premios"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return listaTips;
        }



        //public decimal obtenerPrecioArticulo(int idArticulo, decimal cant, int idUnidad, List<Core.Modelos.ArticuloAgrupadorCantidad> articulosGrid)
        //{
        //    decimal precio = -1;
        //    decimal cantidad = 0;
        //    Result<Core.Modelos.Articulo> resArt = iArticulo.consultaPorId(idArticulo);
        //    Core.Modelos.Articulo art;
        //    if (resArt.isSuccess())
        //    {
        //        art = resArt.getResult();
        //        if (idUnidad == art.idUnidadCompra)
        //            cantidad = cant * art.relacionVenta;
        //        else
        //            cantidad = cant;

        //        cantidad += RNPreciosArticuloPuntoDeVenta.obtenerCantidadTotalArticulo(idArticulo, articulosGrid);

        //        Result<List<ArticuloOferta>> resOfertas = iOfertas.consultarListaPorIdArticulo(idArticulo);
        //        if (resOfertas.isSuccess())
        //        {
        //            List<ArticuloOferta> listaOfertas = resOfertas.getResult().OrderBy(o => o.noOrden).ToList();
        //            precio = RNPreciosArticuloPuntoDeVenta.obtenerPrecioPorOfertas(listaOfertas, cantidad);
        //            if (precio == -1)
        //            {
        //                Result<List<PrecioAgrupador>> resAgrupador = iPreciosAgrupador.consultarCatalogoPorAgrupador(resArt.getResult().idAgrupadorArticulo);
        //                if (resAgrupador.isSuccess())
        //                {
        //                    List<PrecioAgrupador> listaAgrupadores = resAgrupador.getResult().OrderBy(o => o.nivelPrecio).ToList();
        //                    int nivelPrecio = RNPreciosArticuloPuntoDeVenta.obtenerNivelPrecioPorAgrupador(resAgrupador.getResult(), obtenerCantidadPorAgrupadores(art.idAgrupadorArticulo, articulosGrid));
        //                    Result<List<ArticuloPrecio>> resPrecioArt = iPrecios.consultaPrecioPorArticulo(idArticulo);
        //                    if (resPrecioArt.isSuccess())
        //                    {
        //                        List<ArticuloPrecio> listaPrecios = resPrecioArt.getResult().OrderBy(o => o.noOrden).ToList();
        //                        if (nivelPrecio == -1)
        //                        {
        //                            precio = RNPreciosArticuloPuntoDeVenta.obtenerPrecioArticulo(listaPrecios, cantidad);
        //                        }
        //                        else
        //                        {
        //                            foreach (ArticuloPrecio p in listaPrecios)
        //                            {
        //                                if (nivelPrecio == p.noOrden)
        //                                {
        //                                    precio = p.precioVenta;
        //                                }
        //                            }
        //                            if (precio == -1)
        //                            {
        //                                precio = RNPreciosArticuloPuntoDeVenta.obtenerPrecioArticulo(listaPrecios, cantidad);
        //                            }
        //                        }
        //                    }
        //                    else
        //                    {
        //                        MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Niveles de precios"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //                    }
        //                }
        //                else
        //                {
        //                    MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Precios por agrupador"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //                }
        //            }
        //        }
        //        else
        //        {
        //            MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Ofertas"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        }
        //        /*if (precio != -1)
        //        {
        //            if (idUnidad == art.idUnidadCompra)
        //                precioCompra = precio * art.relacionVenta;
        //        }*/
        //    }
        //    else {
        //        MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Artículo"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //    return precio;
        //}

        //private decimal obtenerCantidadPorAgrupadores(int idAgrupador, List<ArticuloAgrupadorCantidad> articulos) { 
        //    decimal cantidad = 0;
        //    foreach(ArticuloAgrupadorCantidad a in articulos){
        //        if (a.idAgrupadorArticulo == idAgrupador)
        //            cantidad += a.cantidad;
        //    }
        //    return cantidad;
        //}

    }
}
