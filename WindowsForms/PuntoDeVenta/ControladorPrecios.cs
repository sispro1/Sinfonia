using Core.Auxiliares;
using Core.Interfaces.Articulo;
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
    public class ControladorPrecios
    {
        IArticuloInfoGeneralABC iArticulo;
        IArticuloPrecioABC iPrecios;
        IArticuloOfertaABC iOfertas;
        IPrecioAgrupador iPreciosAgrupador;
        List<int> listaArticulosCostoClientes;
        List<ArticulosGanaGana> listaArticulosPrecioGanaGana;
        List<int> idArticulosEnOferta;
        List<int> listaArticulosCodigoBarras;

        public ControladorPrecios(IArticuloInfoGeneralABC _iArticulo, IArticuloPrecioABC _iPrecios, IArticuloOfertaABC _iOfertas, IPrecioAgrupador _iPreciosAgrupador, List<int> _listaArticulosCostoClientes, List<ArticulosGanaGana> _listaArticulosPrecioGanaGana,List<int> _listaArticulosCodigoBarras) {
            this.iArticulo = _iArticulo;
            this.iPrecios = _iPrecios;
            this.iOfertas = _iOfertas;
            this.iPreciosAgrupador = _iPreciosAgrupador;
            this.listaArticulosCostoClientes = _listaArticulosCostoClientes;
            this.listaArticulosPrecioGanaGana = _listaArticulosPrecioGanaGana;
            this.listaArticulosCodigoBarras=_listaArticulosCodigoBarras;
            idArticulosEnOferta = new List<int>();


        }

        internal void EstablecerGanaGana(List<ArticulosGanaGana> _listaArticulosPrecioGanaGana)
        {
            this.listaArticulosPrecioGanaGana = _listaArticulosPrecioGanaGana;
        }

        internal void EstablecerCodigoBarras(List<int> _listaArticulosCodigoBarras)
        {
            this.listaArticulosCodigoBarras = _listaArticulosCodigoBarras;
        }


        internal List<int> obtenerListaArticulosGananana()
        {
            return idArticulosEnOferta;
        }

        internal void limpiarListaArticulosGananana()
        {
            idArticulosEnOferta=new List<int>();
        }


        //private List<ArticuloPrecio> obtenerListaPreciosNoCliente(List<ArticuloPrecio> articuloPrecios)
        //{
        //    List<ArticuloPrecio> result = new List<ArticuloPrecio>();



        //    List<ArticuloPrecio> aux = (from con in articuloPrecios
        //                                where con.noOrden <= 3
        //                                select con).ToList();




        //    ArticuloPrecio a1 = (from art in aux
        //                         where art.noOrden == 1
        //                         select art).FirstOrDefault();


        //    ArticuloPrecio a2 = (from art in aux
        //                         where art.noOrden == 2
        //                         select art).FirstOrDefault();



        //    ArticuloPrecio a3 = (from art in aux
        //                         where art.noOrden == 3
        //                         select art).FirstOrDefault();

        //    Decimal NPrecio3 = (from art in aux
        //                        where art.noOrden == 1
        //                        select art.precioVenta).FirstOrDefault();

        //    Decimal NPrecio2 = a2.precioVenta - a3.precioVenta + NPrecio3;

        //    Decimal NPrecio1 = a1.precioVenta - a2.precioVenta + NPrecio2;




        //    a1.precioVenta = NPrecio1;
        //    a2.precioVenta = NPrecio2;
        //    a3.precioVenta = NPrecio3;

        //    result.Add(a1);
        //    result.Add(a2);
        //    result.Add(a3);
        //    //ArticuloPrecio a2 = (from art in aux
        //    //                     where art.noOrden == 2
        //    //                     select art).FirstOrDefault(); 

        //    //ArticuloPrecio contador = (from con in articuloPrecios
        //    //                           where con.claveArticulo == art.claveArticulo && con.cantidad >= art.cantidadArticulo
        //    //                select con).Count();





        //    return result;
        //}



        private List<ArticuloPrecio> obtenerListaPreciosNoClienteNUEVO(List<ArticuloPrecio> articuloPrecios,decimal porcentaje)
        
        
        {
            List<ArticuloPrecio> result = new List<ArticuloPrecio>();



            List<ArticuloPrecio> aux = (from con in articuloPrecios
                                        where con.noOrden <= 3
                                        select con).ToList();




            ArticuloPrecio a1 = (from art in aux
                                 where art.noOrden == 1
                                 select art).FirstOrDefault();


            



            ArticuloPrecio a3 = (from art in aux
                                 where art.noOrden == 3
                                 select art).FirstOrDefault();

            Decimal NPrecio3 = (from art in aux
                                where art.noOrden == 1
                                select art.precioVenta).FirstOrDefault();

          

           




            a1.precioVenta = a1.precioVenta+ (a1.precioVenta* Convert.ToDecimal((porcentaje / 100)));
            //a2.precioVenta = NPrecio2;
            a3.precioVenta = a3.precioVenta + (a3.precioVenta * Convert.ToDecimal((porcentaje / 100)));

            result.Add(a1);
            //result.Add(a2);
            result.Add(a3);
            //ArticuloPrecio a2 = (from art in aux
            //                     where art.noOrden == 2
            //                     select art).FirstOrDefault();

            //ArticuloPrecio contador = (from con in articuloPrecios
            //                           where con.claveArticulo == art.claveArticulo && con.cantidad >= art.cantidadArticulo
            //                select con).Count();





            return result;
        }





        /// <summary>
        /// Obtiene una lista con los niveles de precios del artículo solicitado
        /// </summary>
        /// <param name="idArticulo"></param>
        /// <returns></returns>
        public List<ArticuloPrecioCantidad> obtenerNivelesPrecioEnLista(int idArticulo)
        {
            List<ArticuloPrecioCantidad> listaPrecios = new List<ArticuloPrecioCantidad>();

            

            int contador = (from ac in listaArticulosCostoClientes
                            where ac == idArticulo
                            select ac).Count();

          //  bool existeArticulo = contador > 0 ? true : false;

            Result<List<ArticuloPrecio>> res = null;


            
                 res = iPrecios.consultaPrecioPorArticulo(idArticulo);
            


                if (res.isSuccess())
            {


               
                Result<Core.Modelos.Articulo> resArt = iArticulo.consultaPorId(idArticulo);
                if (resArt.isSuccess())
                {
                    Core.Modelos.Articulo art = resArt.getResult();


                    if (!VariablesGlobales.activo)
                    {
                        listaPrecios = RNPreciosArticuloPuntoDeVenta.obtenerListaPrecios(res.getResult().OrderBy(o => o.noOrden).ToList(), art.tasaIVAVenta, art.tasaIEPSVenta);
                    }
                    else
                    {
                        if (VariablesGlobales.idClienteCRM == 0)
                        {
                            List<ArticuloPrecio> lstAuxiliar = obtenerListaPreciosNoClienteNUEVO(res.getResult(),art.porcentaje);
                            listaPrecios = RNPreciosArticuloPuntoDeVenta.obtenerListaPrecios(lstAuxiliar.OrderBy(o => o.noOrden).ToList(), art.tasaIVAVenta, art.tasaIEPSVenta);
                        }
                        else
                            listaPrecios = RNPreciosArticuloPuntoDeVenta.obtenerListaPrecios(res.getResult().OrderBy(o => o.noOrden).ToList(), art.tasaIVAVenta, art.tasaIEPSVenta);
                    }


                }
                else {
                    MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Información del artículo"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else {
                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo","Niveles de precios"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return listaPrecios;
        }

        public int obtenerPrecioArticuloID(int idArticulo, decimal cant, int idUnidad, List<Core.Modelos.ArticuloAgrupadorCantidad> articulosGrid)
        {
            int precio = -1;
            decimal precios = 0;
            decimal cantidad = 0;
            Result<Core.Modelos.Articulo> resArt = iArticulo.consultaPorId(idArticulo);
            Core.Modelos.Articulo art;
            if (resArt.isSuccess())
            {
                art = resArt.getResult();
                if (idUnidad == art.idUnidadCompra)
                    cantidad = cant * art.relacionVenta;
                else
                    cantidad = cant;

                cantidad += RNPreciosArticuloPuntoDeVenta.obtenerCantidadTotalArticulo(idArticulo, articulosGrid);

                int contador = (from ac in listaArticulosCostoClientes
                                where ac == idArticulo
                                select ac).Count();
                
                bool existeArticulo = contador > 0 ? true : false;



                if (!VariablesGlobales.activo)
                {

                    Result<List<ArticuloOferta>> resOfertas = iOfertas.consultarListaPorIdArticulo(idArticulo);


                    List<ArticuloOferta> listaOfertasaux=new List<ArticuloOferta>();
                    if (VariablesGlobales.idClienteCRM != 0)
                    {
                        Result<List<ArticuloOferta>> resOfertas2 = iOfertas.consultarListaPorIdArticuloCliente(idArticulo, VariablesGlobales.idClienteCRM);

                        if (resOfertas2.isSuccess())
                        {
                            listaOfertasaux=resOfertas2.getResult();
                        }

                    }
                    if (resOfertas.isSuccess())
                    {
                        List<ArticuloOferta> listaOfertas = new List<ArticuloOferta>();
                        listaOfertas = listaOfertasaux;
                        listaOfertas.AddRange( resOfertas.getResult().OrderBy(o => o.noOrden).ToList());
                        listaOfertas = listaOfertas.OrderBy(o => o.noOrden).ToList();
                        precio = RNPreciosArticuloPuntoDeVenta.obtenerIdOfertas(listaOfertas, cantidad);
                        //if (precio == -1)
                        //{

                        //}
                        //else
                        //{
                        //    precio = precios; ;
                        //}
                    }
                    else
                    {
                        MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Ofertas"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    if (VariablesGlobales.idClienteCRM != 0 )
                    {

                       

                            Result<List<ArticuloOferta>> resOfertas = iOfertas.consultarListaPorIdArticulo(idArticulo);

                        List<ArticuloOferta> listaOfertasaux = new List<ArticuloOferta>();
                        if (VariablesGlobales.idClienteCRM != 0)
                        {
                            Result<List<ArticuloOferta>> resOfertas2 = iOfertas.consultarListaPorIdArticuloCliente(idArticulo, VariablesGlobales.idClienteCRM);

                            if (resOfertas2.isSuccess())
                            {
                                listaOfertasaux = resOfertas2.getResult();
                            }

                        }
                        if (resOfertas.isSuccess())
                        {
                            List<ArticuloOferta> listaOfertas = new List<ArticuloOferta>();
                            listaOfertas = listaOfertasaux;
                            listaOfertas.AddRange(resOfertas.getResult().OrderBy(o => o.noOrden).ToList());
                            listaOfertas = listaOfertas.OrderBy(o => o.noOrden).ToList();

                            //if (resOfertas.isSuccess())
                            //{
                            //    List<ArticuloOferta> listaOfertas = resOfertas.getResult().OrderBy(o => o.noOrden).ToList();
                                precio = RNPreciosArticuloPuntoDeVenta.obtenerIdOfertas(listaOfertas, cantidad);
                                //if (precio == -1)
                                //{

                                //}
                                //else
                                //{
                                //    precio = precios; ;
                                //}
                            }
                            else
                            {
                                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Ofertas"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        
                    }
                    else if (!existeArticulo)
                    {

                        Result<List<ArticuloOferta>> resOfertas = iOfertas.consultarListaPorIdArticulo(idArticulo);
                        List<ArticuloOferta> listaOfertasaux = new List<ArticuloOferta>();
                        if (VariablesGlobales.idClienteCRM != 0)
                        {
                            Result<List<ArticuloOferta>> resOfertas2 = iOfertas.consultarListaPorIdArticuloCliente(idArticulo, VariablesGlobales.idClienteCRM);

                            if (resOfertas2.isSuccess())
                            {
                                listaOfertasaux = resOfertas2.getResult();
                            }

                        }
                        if (resOfertas.isSuccess())
                        {
                            List<ArticuloOferta> listaOfertas = new List<ArticuloOferta>();
                            listaOfertas = listaOfertasaux;
                            listaOfertas.AddRange(resOfertas.getResult().OrderBy(o => o.noOrden).ToList());
                            listaOfertas = listaOfertas.OrderBy(o => o.noOrden).ToList();
                        //    if (resOfertas.isSuccess())
                        //{
                        //    List<ArticuloOferta> listaOfertas = resOfertas.getResult().OrderBy(o => o.noOrden).ToList();
                            precio = RNPreciosArticuloPuntoDeVenta.obtenerIdOfertas(listaOfertas, cantidad);
                            //if (precio == -1)
                            //{

                            //}
                            //else
                            //{
                            //    precio = precios; ;
                            //}
                        }
                        else
                        {
                            MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Ofertas"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }


                }



            //    if (VariablesGlobales.idClienteCRM != 0 && VariablesGlobales.activo && existeArticulo)
            //    {

            //        Result<List<ArticuloOferta>> resOfertas = iOfertas.consultarListaPorIdArticulo(idArticulo);
            //        if (resOfertas.isSuccess())
            //        {
            //            List<ArticuloOferta> listaOfertas = resOfertas.getResult().OrderBy(o => o.noOrden).ToList();
            //            precio = RNPreciosArticuloPuntoDeVenta.obtenerIdOfertas(listaOfertas, cantidad);
            //            //if (precio == -1)
            //            //{

            //            //}
            //            //else
            //            //{
            //            //    precio = precios; ;
            //            //}
            //        }
            //        else
            //        {
            //            MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Ofertas"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        }
            //    /*if (precio != -1)
            //    {
            //        if (idUnidad == art.idUnidadCompra)
            //            precioCompra = precio * art.relacionVenta;
            //    }*/
            //}
        }
            else
            {
                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Artículo"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return precio;
        }

        //public decimal obtenerPrecioArticulo(int idArticulo, decimal cant, int idUnidad, List<Core.Modelos.ArticuloAgrupadorCantidad> articulosGrid,bool agregar)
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

        //        int contador = (from ac in listaArticulosCostoClientes
        //                        where ac == idArticulo
        //                        select ac).Count();

        //        bool existeArticulo = contador > 0 ? true : false;

        //        //if (VariablesGlobales.idClienteCRM != 0)
        //        //{

        //        Result<List<ArticuloOferta>> resOfertas = iOfertas.consultarListaPorIdArticulo(idArticulo);
        //            if (resOfertas.isSuccess())
        //            {
        //                List<ArticuloOferta> listaOfertas = resOfertas.getResult().OrderBy(o => o.noOrden).ToList();



        //            if (VariablesGlobales.idClienteCRM == 0 && (VariablesGlobales.costoclientes && existeArticulo)) listaOfertas.Clear();

        //            if (listaOfertas.Count > 0)
        //            {


        //                decimal CantidadMayo = -1;


        //                if (VariablesGlobales.precioGanaGana && VariablesGlobales.idClienteCRM != 0)
        //                {
        //                    int cont = (from ac in listaArticulosPrecioGanaGana
        //                                where ac.idArticulo == idArticulo
        //                                select ac).Count();

        //                    bool existe = cont > 0 ? true : false;

        //                    if (existe)
        //                    {

        //                         CantidadMayo = (from ac in listaArticulosPrecioGanaGana
        //                                                   where ac.idArticulo == idArticulo
        //                                                   select ac.cantidadMayoreo).FirstOrDefault();
        //                    }
        //                }



        //                //    int cont = (from ac in listaArticulosPrecioGanaGana
        //                //                    where ac.idArticulo == idArticulo
        //                //                    select ac).Count();

        //                //    bool existe = cont > 0 ? true : false;

        //                //    if (existe)
        //                //    {

        //                //        decimal cantidadmayoreo = (from ac in listaArticulosPrecioGanaGana
        //                //                                   where ac.idArticulo == idArticulo
        //                //                                   select ac.cantidadMayoreo).FirstOrDefault();

        //                //        foreach (ArticuloOferta p in listaOfertas)
        //                //        {
        //                //            if (cantidad >= cantidadmayoreo)
        //                //            {

        //                //                if (p.noOrden == 3)
        //                //                {
        //                //                    precio = p.precioVenta;
        //                //                }
        //                //            }
        //                //        }
        //                //    }

        //                //    decimal precio2 = RNPreciosArticuloPuntoDeVenta.obtenerPrecioPorOfertas(listaOfertas, cantidad);



        //                //    if (precio2 <= precio )
        //                //    {
        //                //        precio = precio2;
        //                //    }


        //                //}
        //                //else
        //                //{
        //                precio = RNPreciosArticuloPuntoDeVenta.obtenerPrecioPorOfertas(listaOfertas, cantidad,VariablesGlobales.telefono, CantidadMayo);
        //                //}
        //            }
        //            else
        //            {
        //                precio = -1;
        //            }

        //                if (precio == -1)
        //                {
        //                    Result<List<PrecioAgrupador>> resAgrupador = iPreciosAgrupador.consultarCatalogoPorAgrupador(resArt.getResult().idAgrupadorArticulo);
        //                    if (resAgrupador.isSuccess())
        //                    {
        //                        List<PrecioAgrupador> listaAgrupadores = resAgrupador.getResult().OrderBy(o => o.nivelPrecio).ToList();
        //                        int nivelPrecio = RNPreciosArticuloPuntoDeVenta.obtenerNivelPrecioPorAgrupador(resAgrupador.getResult(), obtenerCantidadPorAgrupadores(art.idAgrupadorArticulo, articulosGrid));

        //                    Result<List<ArticuloPrecio>> resPrecioArt = null;

        //                    if ( !VariablesGlobales.activo)
        //                    {
        //                        resPrecioArt = iPrecios.consultaPrecioPorArticulo(idArticulo);
        //                    }
        //                    else
        //                    {
        //                        if(VariablesGlobales.idClienteCRM == 0 && existeArticulo)
        //                        {
        //                            resPrecioArt = iPrecios.consultaPrecioPorArticuloNoCliente(idArticulo);

        //                        }
        //                        else
        //                        {
        //                            resPrecioArt = iPrecios.consultaPrecioPorArticulo(idArticulo);
        //                        }

        //                    }



        //                        if (resPrecioArt.isSuccess())
        //                        {
        //                            List<ArticuloPrecio> listaPrecios = resPrecioArt.getResult().OrderBy(o => o.noOrden).ToList();


        //                        if (VariablesGlobales.idClienteCRM == 0 && (VariablesGlobales.costoclientes && existeArticulo))
        //                        {
        //                            List<ArticuloPrecio> lstAuxiliar = obtenerListaPreciosNoCliente(resPrecioArt.getResult());
        //                            listaPrecios = lstAuxiliar;
        //                            VariablesGlobales.cotizaSinCliente = true;

        //                            // foreach (ArticuloPrecio ap in listaPrecios)
        //                            //{
        //                            //    ap.precioVenta = (decimal) Ajusta(Convert.ToDouble(ap.precioVenta)); 
        //                            //}



        //                        }

        //                        if(VariablesGlobales.precioGanaGana && VariablesGlobales.idClienteCRM != 0)
        //                        {
        //                            int cont = (from ac in listaArticulosPrecioGanaGana
        //                                            where ac.idArticulo == idArticulo
        //                                            select ac).Count();

        //                            bool existe = cont > 0 ? true : false;

        //                            if (existe)
        //                            {
        //                                if ( nivelPrecio < 3 )
        //                                {
        //                                    decimal cantidadmayoreo=   (from ac in listaArticulosPrecioGanaGana
        //                                                                         where ac.idArticulo == idArticulo
        //                                                                         select ac.cantidadMayoreo).FirstOrDefault();

        //                                    nivelPrecio = cantidad >= cantidadmayoreo ? nivelPrecio = 3 : nivelPrecio;

        //                                    if(nivelPrecio==3 && agregar)
        //                                    idArticulosEnOferta.Add(idArticulo);
        //                                }
        //                            }
        //                        }


        //                        if (nivelPrecio == -1)
        //                            {
        //                                precio = RNPreciosArticuloPuntoDeVenta.obtenerPrecioArticulo(listaPrecios, cantidad);
        //                            }
        //                            else
        //                            {
        //                                foreach (ArticuloPrecio p in listaPrecios)
        //                                {
        //                                    if (nivelPrecio == p.noOrden)
        //                                    {
        //                                        precio = p.precioVenta;
        //                                    }
        //                                }


        //                            if (VariablesGlobales.precioGanaGana && VariablesGlobales.idClienteCRM != 0)
        //                            {
        //                                decimal precio2 = RNPreciosArticuloPuntoDeVenta.obtenerPrecioArticulo(listaPrecios, cantidad);
        //                                if (precio2 <= precio)
        //                                {
        //                                    precio = precio2;
        //                                }
        //                            }

        //                            if (precio == -1)
        //                                {
        //                                    precio = RNPreciosArticuloPuntoDeVenta.obtenerPrecioArticulo(listaPrecios, cantidad);
        //                                }
        //                            }
        //                        }
        //                        else
        //                        {
        //                            MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Niveles de precios"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //                        }
        //                    }
        //                    else
        //                    {
        //                        MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Precios por agrupador"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //                    }
        //                }

        //            }
        //            else
        //            {
        //                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Ofertas"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            }
        //        //}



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



        public decimal obtenerPrecioArticuloNuevo(int idArticulo, decimal cant, int idUnidad, List<Core.Modelos.ArticuloAgrupadorCantidad> articulosGrid, bool agregar)
        {
            decimal precio = -1;
            decimal cantidad = 0;
            Result<Core.Modelos.Articulo> resArt = iArticulo.consultaPorId(idArticulo);
            Core.Modelos.Articulo art;
            if (resArt.isSuccess())
            {
                art = resArt.getResult();
                if (idUnidad == art.idUnidadCompra)
                    cantidad = cant * art.relacionVenta;
                else
                    cantidad = cant;

                cantidad += RNPreciosArticuloPuntoDeVenta.obtenerCantidadTotalArticulo(idArticulo, articulosGrid);

                int contador = (from ac in listaArticulosCostoClientes
                                where ac == idArticulo
                                select ac).Count();

                //Cambio. 21/11/2025 Se colocó la región y se procede hacer cambio de la lógica para que tome primero los cupones. Y luego el resto.
                #region ofertas,Cupones, etc.

                //if (VariablesGlobales.idClienteCRM != 0)
                //{

                Result<List<ArticuloOferta>> resOfertas = iOfertas.consultarListaPorIdArticulo(idArticulo);

                List<ArticuloOferta> listaOfertasaux = new List<ArticuloOferta>();
                if (VariablesGlobales.idClienteCRM != 0)
                {
                    Result<List<ArticuloOferta>> resOfertas2 = iOfertas.consultarListaPorIdArticuloCliente(idArticulo, VariablesGlobales.idClienteCRM);

                    if (resOfertas2.isSuccess())
                    {
                        listaOfertasaux = resOfertas2.getResult();
                    }

                }
                if (resOfertas.isSuccess())
                {


                    List<ArticuloOferta> listaOfertas = new List<ArticuloOferta>();
                    listaOfertas = listaOfertasaux;
                    listaOfertas.AddRange(resOfertas.getResult().OrderBy(o => o.noOrden).ToList());
                    listaOfertas = listaOfertas.OrderBy(o => o.noOrden).ToList();
                    

                    if (listaOfertas.Count > 0)
                    {


                        decimal CantidadMayo = -1;


                        if (VariablesGlobales.precioGanaGana && VariablesGlobales.idClienteCRM != 0)
                        {
                            int cont = (from ac in listaArticulosPrecioGanaGana
                                        where ac.idArticulo == idArticulo
                                        select ac).Count();

                            bool existe = cont > 0 ? true : false;

                            if (existe)
                            {

                                CantidadMayo = (from ac in listaArticulosPrecioGanaGana
                                                where ac.idArticulo == idArticulo
                                                select ac.cantidadMayoreo).FirstOrDefault();
                            }
                        }

                        //Cambio temporal voy a forzar que el precio sea -1 para que entre en la sección de abajo.

                        precio = RNPreciosArticuloPuntoDeVenta.obtenerPrecioPorOfertas(listaOfertas, cantidad, VariablesGlobales.telefono, CantidadMayo);
                        if (VariablesGlobales.listaArticulosCodigoBarras.Count != 0)
                            precio = -1;
                    }
                    else
                    {
                        precio = -1;
                    }

                    if (precio == -1)
                    {
                        Result<List<PrecioAgrupador>> resAgrupador = iPreciosAgrupador.consultarCatalogoPorAgrupador(resArt.getResult().idAgrupadorArticulo);
                        if (resAgrupador.isSuccess())
                        {
                            List<PrecioAgrupador> listaAgrupadores = resAgrupador.getResult().OrderBy(o => o.nivelPrecio).ToList();
                            int nivelPrecio = RNPreciosArticuloPuntoDeVenta.obtenerNivelPrecioPorAgrupador(resAgrupador.getResult(), obtenerCantidadPorAgrupadores(art.idAgrupadorArticulo, articulosGrid));

                            Result<List<ArticuloPrecio>> resPrecioArt = null;



                            resPrecioArt = iPrecios.consultaPrecioPorArticulo(idArticulo);






                            if (resPrecioArt.isSuccess())
                            {
                                List<ArticuloPrecio> listaPrecios = resPrecioArt.getResult().OrderBy(o => o.noOrden).ToList();


                                if (VariablesGlobales.idClienteCRM == 0)
                                {
                                    List<ArticuloPrecio> lstAuxiliar = obtenerListaPreciosNoClienteNUEVO(resPrecioArt.getResult(), art.porcentaje);
                                    listaPrecios = lstAuxiliar;
                                    VariablesGlobales.cotizaSinCliente = true;

                                    // foreach (ArticuloPrecio ap in listaPrecios)
                                    //{
                                    //    ap.precioVenta = (decimal) Ajusta(Convert.ToDouble(ap.precioVenta)); 
                                    //}



                                }

                                if (VariablesGlobales.precioGanaGana && VariablesGlobales.idClienteCRM != 0)
                                {
                                    int cont = (from ac in listaArticulosPrecioGanaGana
                                                where ac.idArticulo == idArticulo
                                                select ac).Count();

                                    bool existe = cont > 0 ? true : false;

                                    if (existe)
                                    {
                                        
                                        if (nivelPrecio < 3)
                                        {
                                            decimal cantidadmayoreo = (from ac in listaArticulosPrecioGanaGana
                                                                       where ac.idArticulo == idArticulo
                                                                       select ac.cantidadMayoreo).FirstOrDefault();

                                            nivelPrecio = cantidad >= cantidadmayoreo ? nivelPrecio = 3 : nivelPrecio;

                                            if (nivelPrecio == 3 && agregar)
                                                idArticulosEnOferta.Add(idArticulo);
                                        }
                                    }
                                }

                                if (VariablesGlobales.idClienteCRM != 0 && VariablesGlobales.codigo != null)
                                {
                                    int cont = (from ac in VariablesGlobales.listaArticulosCodigoBarras
                                                where ac == idArticulo
                                                select ac).Count();

                                    bool existe = cont > 0 ? true : false;

                                    if (existe)
                                    {

                                        //Si la propiedad que agregue tiene valor se le aplica el porcentaje del valor al precio. Si no, continua igual


                                        if (nivelPrecio < 3)
                                        {
                                            decimal cantidadmayoreo = 1;

                                            nivelPrecio = cantidad >= cantidadmayoreo ? nivelPrecio = 3 : nivelPrecio;

                                            if (nivelPrecio == 3 && agregar)
                                                idArticulosEnOferta.Add(idArticulo);
                                        }
                                    }
                                }


                                if (nivelPrecio == -1)
                                {
                                    precio = RNPreciosArticuloPuntoDeVenta.obtenerPrecioArticulo(listaPrecios, cantidad);


                                }
                                else
                                {
                                    foreach (ArticuloPrecio p in listaPrecios)
                                    {
                                        if (nivelPrecio == p.noOrden)
                                        {
                                            precio = p.precioVenta;
                                        }
                                    }


                                    if (VariablesGlobales.precioGanaGana && VariablesGlobales.idClienteCRM != 0)
                                    {
                                        decimal precio2 = RNPreciosArticuloPuntoDeVenta.obtenerPrecioArticulo(listaPrecios, cantidad);
                                        if (precio2 <= precio)
                                        {
                                            precio = precio2;
                                        }
                                    }

                                    if (precio == -1)
                                    {
                                        precio = RNPreciosArticuloPuntoDeVenta.obtenerPrecioArticulo(listaPrecios, cantidad);
                                    }
                                }
                            }
                            else
                            {
                                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Niveles de precios"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        else
                        {
                            MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Precios por agrupador"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }



                }
                else
                {
                    MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Ofertas"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                //}
                #endregion



                /*if (precio != -1)
                {
                    if (idUnidad == art.idUnidadCompra)
                        precioCompra = precio * art.relacionVenta;
                }*/
            }
            else
            {
                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Artículo"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return precio;
        }







        public decimal obtenerPrecioArticulo3(int idArticulo, decimal cant, int idUnidad, List<Core.Modelos.ArticuloAgrupadorCantidad> articulosGrid)
        {
            decimal precio = -1;
            decimal cantidad = 0;
            Result<Core.Modelos.Articulo> resArt = iArticulo.consultaPorId(idArticulo);
            Core.Modelos.Articulo art;
            bool existeArticulo = false;
            if (resArt.isSuccess())
            {
                art = resArt.getResult();
                if (idUnidad == art.idUnidadCompra)
                    cantidad = cant * art.relacionVenta;
                else
                    cantidad = cant;

                cantidad += RNPreciosArticuloPuntoDeVenta.obtenerCantidadTotalArticulo(idArticulo, articulosGrid);

                int contador = (from ac in listaArticulosCostoClientes
                                where ac == idArticulo
                                select ac).Count();

            







                Result<List<PrecioAgrupador>> resAgrupador = iPreciosAgrupador.consultarCatalogoPorAgrupador(resArt.getResult().idAgrupadorArticulo);
                if (resAgrupador.isSuccess())
                {
                    List<PrecioAgrupador> listaAgrupadores = resAgrupador.getResult().OrderBy(o => o.nivelPrecio).ToList();
                    int nivelPrecio = RNPreciosArticuloPuntoDeVenta.obtenerNivelPrecioPorAgrupador(resAgrupador.getResult(), obtenerCantidadPorAgrupadores(art.idAgrupadorArticulo, articulosGrid));

                    Result<List<ArticuloPrecio>> resPrecioArt = null;


                        resPrecioArt = iPrecios.consultaPrecioPorArticulo(idArticulo);
                    





                    if (resPrecioArt.isSuccess())
                    {
                            List<ArticuloPrecio> listaPrecios = resPrecioArt.getResult().OrderBy(o => o.noOrden).ToList();
                            List<ArticuloPrecio> lstAuxiliar = obtenerListaPreciosNoClienteNUEVO(resPrecioArt.getResult(), art.porcentaje);

                            listaPrecios = lstAuxiliar;

                        if (VariablesGlobales.precioGanaGana && VariablesGlobales.idClienteCRM != 0)
                        {
                            nivelPrecio = nivelPrecio < 3 ? nivelPrecio = 3 : nivelPrecio;
                        }

                        if (nivelPrecio == -1)
                        {
                            precio = RNPreciosArticuloPuntoDeVenta.obtenerPrecioArticulo(listaPrecios, cantidad);
                        }
                        else
                        {
                            foreach (ArticuloPrecio p in listaPrecios)
                            {
                                if (nivelPrecio == p.noOrden)
                                {
                                    precio = p.precioVenta;
                                }
                            }
                            if (precio == -1)
                            {
                                precio = RNPreciosArticuloPuntoDeVenta.obtenerPrecioArticulo(listaPrecios, cantidad);
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Niveles de precios"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Precios por agrupador"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }



                //}



                /*if (precio != -1)
                {
                    if (idUnidad == art.idUnidadCompra)
                        precioCompra = precio * art.relacionVenta;
                }*/
            }
            else
            {
                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Artículo"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (!existeArticulo) precio = 0;

            return precio;
        }


        private double Ajusta(double Precio)
        {
            double Pre = Precio;
            double nCifra = Convert.ToDouble(Precio);
            double nEntero = Math.Truncate(nCifra);
            double nDifEnt = nCifra - nEntero;
            double nNumDec = 0;
            if (nDifEnt < 0)
            {
                nEntero = nEntero - 1;
                nDifEnt = nCifra - nEntero;
            }
            if (nEntero <= 15)
            {
                if (nDifEnt > 0.0499999 && nDifEnt <= 0.1499999) nNumDec = 0.10;
                if (nDifEnt > 0.1499999 && nDifEnt <= 0.2499999) nNumDec = 0.20;
                if (nDifEnt > 0.2499999 && nDifEnt <= 0.3499999) nNumDec = 0.30;
                if (nDifEnt > 0.3499999 && nDifEnt <= 0.4499999) nNumDec = 0.40;
                if (nDifEnt > 0.4499999 && nDifEnt <= 0.5499999) nNumDec = 0.50;
                if (nDifEnt > 0.5499999 && nDifEnt <= 0.6499999) nNumDec = 0.60;
                if (nDifEnt > 0.6499999 && nDifEnt <= 0.7499999) nNumDec = 0.70;
                if (nDifEnt > 0.7499999 && nDifEnt <= 0.8499999) nNumDec = 0.80;
                if (nDifEnt > 0.8499999 && nDifEnt < 1) nNumDec = 0.90;
            }
            else if (nEntero > 15 && nEntero <= 100)
            {
                if (nDifEnt > 0.0499999 && nDifEnt <= 0.5099999) nNumDec = 0.50;
                if (nDifEnt > 0.5099999 && nDifEnt <= 0.9099999) nNumDec = 0.90;
                if (nDifEnt > 0.9099999 && nDifEnt < 1.0) nNumDec = 1;
                if (nDifEnt > 0.97 & nDifEnt < 0.999999999) nNumDec = 0.98;
            }
            else
            {
                if (nDifEnt > 0.0499999 && nDifEnt < 1.0) nNumDec = 0.98;
            }
            return nEntero + nNumDec;
        }



        public decimal obtenerPrecioArticulo2(int idArticulo, decimal cant, int idUnidad, List<Core.Modelos.ArticuloAgrupadorCantidad> articulosGrid)
        {
            decimal precio = -1;
            decimal cantidad = 0;
            Result<Core.Modelos.Articulo> resArt = iArticulo.consultaPorId(idArticulo);
            Core.Modelos.Articulo art;
            if (resArt.isSuccess())
            {
                art = resArt.getResult();
                if (idUnidad == art.idUnidadCompra)
                    cantidad = cant * art.relacionVenta;
                else
                    cantidad = cant;

                cantidad += RNPreciosArticuloPuntoDeVenta.obtenerCantidadTotalArticulo(idArticulo, articulosGrid);

                int contador = (from ac in listaArticulosCostoClientes
                                where ac == idArticulo
                                select ac).Count();

                bool existeArticulo = contador > 0 ? true : false;

                //if (VariablesGlobales.idClienteCRM != 0)
                //{

                Result<List<ArticuloOferta>> resOfertas = iOfertas.consultarListaPorIdArticulo(idArticulo);

                List<ArticuloOferta> listaOfertasaux = new List<ArticuloOferta>();
                if (VariablesGlobales.idClienteCRM != 0)
                {
                    Result<List<ArticuloOferta>> resOfertas2 = iOfertas.consultarListaPorIdArticuloCliente(idArticulo, VariablesGlobales.idClienteCRM);

                    if (resOfertas2.isSuccess())
                    {
                        listaOfertasaux = resOfertas2.getResult();
                    }

                }
                if (resOfertas.isSuccess())
                {
                    List<ArticuloOferta> listaOfertas = new List<ArticuloOferta>();
                    listaOfertas = listaOfertasaux;
                    listaOfertas.AddRange(resOfertas.getResult().OrderBy(o => o.noOrden).ToList());
                    listaOfertas = listaOfertas.OrderBy(o => o.noOrden).ToList();
                //    if (resOfertas.isSuccess())
                //{
                //    List<ArticuloOferta> listaOfertas = resOfertas.getResult().OrderBy(o => o.noOrden).ToList();



                    
                    precio = RNPreciosArticuloPuntoDeVenta.obtenerPrecioPorOfertas(listaOfertas, cantidad,VariablesGlobales.telefono,-1);
                    if (precio == -1)
                    {
                        Result<List<PrecioAgrupador>> resAgrupador = iPreciosAgrupador.consultarCatalogoPorAgrupador(resArt.getResult().idAgrupadorArticulo);
                        if (resAgrupador.isSuccess())
                        {
                            List<PrecioAgrupador> listaAgrupadores = resAgrupador.getResult().OrderBy(o => o.nivelPrecio).ToList();
                            int nivelPrecio = RNPreciosArticuloPuntoDeVenta.obtenerNivelPrecioPorAgrupador(resAgrupador.getResult(), obtenerCantidadPorAgrupadores(art.idAgrupadorArticulo, articulosGrid));

                            Result<List<ArticuloPrecio>> resPrecioArt = null;

                           
                                resPrecioArt = iPrecios.consultaPrecioPorArticulo(idArticulo);
                            
                           



                            if (resPrecioArt.isSuccess())
                            {
                                List<ArticuloPrecio> listaPrecios = resPrecioArt.getResult().OrderBy(o => o.noOrden).ToList();


                                if (VariablesGlobales.precioGanaGana && VariablesGlobales.idClienteCRM != 0)
                                {
                                    nivelPrecio = nivelPrecio < 3 ? nivelPrecio = 3 : nivelPrecio;
                                }

                                if (nivelPrecio == -1)
                                {
                                    precio = RNPreciosArticuloPuntoDeVenta.obtenerPrecioArticulo(listaPrecios, cantidad);
                                }
                                else
                                {
                                    foreach (ArticuloPrecio p in listaPrecios)
                                    {
                                        if (nivelPrecio == p.noOrden)
                                        {
                                            precio = p.precioVenta;
                                        }
                                    }
                                    if (precio == -1)
                                    {
                                        precio = RNPreciosArticuloPuntoDeVenta.obtenerPrecioArticulo(listaPrecios, cantidad);
                                    }
                                }
                            }
                            else
                            {
                                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Niveles de precios"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        else
                        {
                            MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Precios por agrupador"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Ofertas"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                //}



                /*if (precio != -1)
                {
                    if (idUnidad == art.idUnidadCompra)
                        precioCompra = precio * art.relacionVenta;
                }*/
            }
            else
            {
                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Artículo"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return precio;
        }

        private decimal obtenerCantidadPorAgrupadores(int idAgrupador, List<ArticuloAgrupadorCantidad> articulos) { 
            decimal cantidad = 0;
            foreach(ArticuloAgrupadorCantidad a in articulos){
                if (a.idAgrupadorArticulo == idAgrupador)
                    cantidad += a.cantidad;
            }
            return cantidad;
        }
        
    }
}
