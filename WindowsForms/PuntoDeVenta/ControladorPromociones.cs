using Core.Interfaces.Articulo;
using Core.Interfaces.Promocion;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Negocio.PuntoDeVenta;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace WindowsForms.PuntoDeVenta
{
    public class ControladorPromociones
    {
        int idAlmacenSuper;
        public bool errorCargar    = false;
        public string mensajeError = "";
        int idCotizacion;
        IPromocion iPromocion;
        IArticuloExistenciaABC iArtExistencia;
        IArticuloProveedorABC iArtProveedor;
        IAlmacenABC iAlmacen;
        List<Core.Modelos.Promocion> lstPromociones            = new List<Core.Modelos.Promocion>();
        List<PromocionCompra> lstPromocionesCompra             = new List<PromocionCompra>();
        List<PromocionCompra> lstPromocionesRegalo             = new List<PromocionCompra>();
        List<ArticulosPromoTiempo> lstPromoTiempo = new List<ArticulosPromoTiempo>();
        List<ArticuloPuntoVenta> lstArticulosPromocion         = new List<ArticuloPuntoVenta>();
        List<Tuple<PromocionCompra, decimal>> lstPromocionEntregar = new List<Tuple<PromocionCompra, decimal>>();
        List<ArticuloPuntoVenta> lstAPAux                      = new List<ArticuloPuntoVenta>();
        List<string> listaPromocionMensaje                     = new List<string>();
        List<string> listaPromocionMensaje2 = new List<string>();
        List<string> listaPromocionMensaje3 = new List<string>();

        List<pAplicadas> listaP = new List<pAplicadas>();

        public ControladorPromociones(IPromocion _iPromocion, IArticuloExistenciaABC _iArtExistencia, IArticuloProveedorABC _iArtProveedor, IAlmacenABC _iAlmacen, List<ArticuloPuntoVenta> _lstArticulosPromocion, List<ArticulosPromoTiempo> _listaArticulosPromoTiempo)
        {
            iPromocion            = _iPromocion;
            iArtExistencia        = _iArtExistencia;
            iArtProveedor         = _iArtProveedor;
            iAlmacen              = _iAlmacen;
            lstArticulosPromocion = _lstArticulosPromocion;
            lstPromoTiempo = _listaArticulosPromoTiempo;
            obtenerAlmacenSuper();
            obtenerListaPromocionesActivas();
            obtenerListaPromocionesCompraActivas();
            obtenerListaPromocionesRegaloActivas();
            listaPromocionMensaje = new List<string>();
            listaPromocionMensaje2 = new List<string>();
        }


        private void ActualizarPromociones()
        {

            //lstArticulosPromocion = _lstArticulosPromocion;
            obtenerAlmacenSuper();
            obtenerListaPromocionesActivas();
            obtenerListaPromocionesCompraActivas();
            obtenerListaPromocionesRegaloActivas();
            listaPromocionMensaje = new List<string>();
            listaPromocionMensaje2 = new List<string>();
        }

        private void obtenerAlmacenSuper()
        {
            if (Sesion.usuario.idSucursal == 3)
            {
                Result<Almacen> res = iAlmacen.consultarPorCaja(Sesion.usuario.idCaja);
                if (res.isSuccess())
                {
                    idAlmacenSuper = res.getResult().IdAlmacen == 1 ? 1: res.getResult().IdAlmacen == 2 ? 1 : 5;
                }
            }
            else if (Sesion.usuario.idTipoCaja==6|| Sesion.usuario.idTipoCaja==7)
            {
                idAlmacenSuper = 4;
            }
            else
            {
                Result<Almacen> res = iAlmacen.consultarAlmacenSuperSucursal(Sesion.usuario.idSucursal);

                if (res.isSuccess())
                {
                    idAlmacenSuper = res.getResult().IdAlmacen;
                }
            }

           
                
        }

        private void obtenerListaPromocionesRegaloActivas()
        {
            Result<List<PromocionCompra>> res = iPromocion.consultaListaPromocionesRegaloActivas(Sesion.usuario.idSucursal);

            if (res.isSuccess())
            {
                lstPromocionesRegalo = res.getResult();
            }
        }

        private void obtenerListaPromocionesCompraActivas()
        {
            Result<List<PromocionCompra>> res = iPromocion.consultaListaPromocionesCompraActivas(Sesion.usuario.idSucursal);

            if (res.isSuccess())
            {
                lstPromocionesCompra = res.getResult();
            }
        }

        private void obtenerListaPromocionesActivas()
        {
            Result<List<Core.Modelos.Promocion>> res = iPromocion.consultaListaPromocionesActivas(Sesion.usuario.idSucursal);

            if (res.isSuccess())
            {
                lstPromociones = res.getResult();
            }
        }

        public List<Tuple<PromocionCompra, decimal>> llenarListaArticulosPromocion(List<ArticuloPuntoVenta> lstArticulosSuper, List<ArticuloPuntoVenta> lstArticulosMayoreo, int _idCotizacion)
        {
            idCotizacion = _idCotizacion;
            lstAPAux.Clear();
            //lstArticulosPromocion.Clear();
            //lstPromocionEntregar.Clear();
            List<ArticuloPuntoVenta> lstArticulos = RNPromocionesPuntoDeVenta.juntarListas(lstArticulosSuper, lstArticulosMayoreo);
            existenciaPromociones();
            lstPromocionEntregar.Clear();
            //lstPromoTiempo.Clear();
            lstArticulosPromocion.Clear();
            recorrerPromociones(lstArticulos);
            exitenciaAVenta();
            idCotizacion = 0;

            return lstPromocionEntregar;
        }

        private void recorrerPromociones(List<ArticuloPuntoVenta> lstArticulos)
        {
            List<PromocionCompra> lstPromoDetalle             = new List<PromocionCompra>();
            List<Tuple<PromocionCompra, int>> lstArtsEntregar = new List<Tuple<PromocionCompra, int>>();
            List<Tuple<string, int, decimal>> lstCumple       = new List<Tuple<string, int, decimal>>();

            

            foreach (Core.Modelos.Promocion promocion in lstPromociones)
            {
                //Obtener promociones compra de cada promoción
                lstPromoDetalle = lstPromocionesCompra.FindAll(x => x.idPromocion == promocion.idPromocion).ToList();

                switch (promocion.idPromocionTipo)
                {
                    //Artículo
                    case 1:
                        //Condición (A y B)
                        if (promocion.idPromocionCondicion == 1)
                        {
                            //Verificar si existen los artículos de venta para satisfacer la promoción
                            IEnumerable<string> clavesEncontradas = lstPromoDetalle.Select(x => x.clave).Intersect(lstArticulos.Select(y => y.claveArticulo));

                            if (clavesEncontradas.Count() == lstPromoDetalle.Count)
                            {
                                /* RECORRER ARTÍCULOS Y DETALLE DE LA PROMOCIÓN */
                                //Recorrer el detalle de la promoción
                                List<PromocionCompra> promociones = verificarArticuloEnVenta(lstPromoDetalle, clavesEncontradas, lstCumple, lstArticulos);
                                /* VERIFICAR CUANTAS PROMOS SE VAN A ENTREGAR */
                                //Verificar que se cumpla la condición (A o B)
                                if (promociones.Count == lstPromoDetalle.Count)
                                {
                                    //Obtener cuantas promos se van a entregar
                                    int minPromos = lstCumple.Min(x => x.Item2);
                                    procesosExistenciaYAcumulable(promocion, minPromos, lstCumple, lstArticulos, lstArtsEntregar);
                                }
                            }
                        }
                        //Condición (A o B)
                        else if (promocion.idPromocionCondicion == 2)
                        {
                            //Verificar si existen los artículos de venta para satisfacer la promoción
                            IEnumerable<string> clavesEncontradas = lstPromoDetalle.Select(x => x.clave).Intersect(lstArticulos.Select(y => y.claveArticulo));

                            if (clavesEncontradas.Count() > 0)
                            {
                                /* RECORRER ARTÍCULOS Y DETALLE DE LA PROMOCIÓN */
                                //Recorrer el detalle de la promoción
                                List<PromocionCompra> promociones = verificarArticuloEnVenta(lstPromoDetalle, clavesEncontradas, lstCumple, lstArticulos);
                                /* VERIFICAR CUANTAS PROMOS SE VAN A ENTREGAR */
                                //Verificar que se cumpla la condición (A o B)
                                if (promociones.Count > 0)
                                {
                                    //Obtener cuantas promos se van a entregar
                                    int minPromos = lstCumple.Sum(x => x.Item2);
                                    procesosExistenciaYAcumulable(promocion, minPromos, lstCumple, lstArticulos, lstArtsEntregar);
                                }
                            }
                        }
                        break;

                    //Agrupador Artículo
                    case 2:
                    //Familia
                    case 3:
                    //Proveedor
                    case 4:
                    //Línea de Negocio
                    case 5:
                        //Condición (A y B)
                        if (promocion.idPromocionCondicion == 1)
                        {
                            //Verificar si hay artículos que puedan cumplir la pormoción
                            lstCumple = verificarCumplePromoY(promocion, lstPromoDetalle, lstArticulos);
                            //Si se cumple la promoción
                            if (lstCumple.Count == lstPromoDetalle.Count)
                            {
                                //Obtener el máximo de promociones que se cumplen
                                int minPromos = lstCumple.Min(x => x.Item2);
                                //Verificar número de promos que se pueden entragr, existencia de los artíulos de regalo y si la promoción es acumulable
                                procesosExistenciaYAcumulable(promocion, minPromos, lstCumple, lstArticulos, lstArtsEntregar);
                            }
                        }
                        //Condición (A o B)
                        else
                        {
                            //Verificar si hay artículos que puedan cumplir la pormoción
                            lstCumple = verificarCumplePromoO(promocion, lstPromoDetalle, lstArticulos);
                            //Si se cumple la promoción
                            if (lstCumple.Count > 0)
                            {
                                //Obtener total de promociones que cumplen
                                int minPromos = lstCumple.Sum(x => x.Item2);
                                //Verificar número de promos que se pueden entragr, existencia de los artíulos de regalo y si la promoción es acumulable
                                procesosExistenciaYAcumulable(promocion, minPromos, lstCumple, lstArticulos, lstArtsEntregar);
                            }
                        }
                        break;

                    //Artículo Combinación
                    case 6:
                        //Verificar si existen los artículos de venta para satisfacer la promoción
                        IEnumerable<string> claves = lstPromoDetalle.Select(x => x.clave).Intersect(lstArticulos.Select(y => y.claveArticulo));

                        if (claves.Count() > 0)
                        {
                            
                            /* RECORRER ARTÍCULOS */
                            ArticuloPuntoVenta artPV;
                            int minPromos = 0;
                            decimal relacionVenta = 1;

                            //Si es por cantidad
                            if (promocion.idPromocionAplicacion == 1)
                            {
                                decimal totalArticulos = 0;
                                ArticulosPromoTiempo articulosPromoTiempo = new ArticulosPromoTiempo();




                                //Obtener suma de artículos
                                foreach (string clave in claves)
                                {
                                    ArticulosPromoTiempo articulosPromoTiempo2 = new ArticulosPromoTiempo();

                                    articulosPromoTiempo2=(from apt in lstPromoTiempo
                                                           where apt.claveArticulo== clave && apt.idPromocion==promocion.idPromocion
                                                           select apt).FirstOrDefault();

                                    lstPromoTiempo.Remove(articulosPromoTiempo2);



                                    artPV = lstArticulos.Find(a => a.claveArticulo == clave);
                                    lstCumple.Add(new Tuple<string, int, decimal>(artPV.claveArticulo, 0, 0));
                                    if (VariablesGlobales.idClienteCRM != null && VariablesGlobales.idClienteCRM > 0)
                                        totalArticulos += obtenerCantidadAlmacenada(promocion.vigenciaInicio, clave, VariablesGlobales.idClienteCRM);
                                    totalArticulos += artPV.cantidad;
                                    relacionVenta = artPV.relacionVenta;
                                    articulosPromoTiempo.claveArticulo = clave;
                                    articulosPromoTiempo.Articulo = artPV.nombreArticulo;
                                    articulosPromoTiempo.umCompre = artPV.unidad;
                                }
                                //Obtener cuantas promos se van a entregar
                                decimal pCantidad = promocion.cantidad;
                                if (lstPromoDetalle[0].esMayoreo)
                                {

                                    pCantidad = promocion.cantidad * relacionVenta;
                                    articulosPromoTiempo.relacionVenta = relacionVenta;
                                    articulosPromoTiempo.esMayoreo = true;
                                }
                                else
                                {
                                    articulosPromoTiempo.relacionVenta = 1;
                                    articulosPromoTiempo.esMayoreo = false;
                                }
                                minPromos = Convert.ToInt32(Decimal.Truncate(totalArticulos / pCantidad));

                                articulosPromoTiempo.idPromocion = promocion.idPromocion;
                                articulosPromoTiempo.cantidadComprada = totalArticulos;
                                articulosPromoTiempo.cantidadPromo = pCantidad;
                                articulosPromoTiempo.cantidadEntregar = minPromos;
                                articulosPromoTiempo.vigencia = promocion.vigenciaFin;
                                articulosPromoTiempo.vigenciaInicio = promocion.vigenciaInicio;

                                lstPromoTiempo.Add(articulosPromoTiempo);


                            }
                            //Por monto
                            else if (promocion.idPromocionAplicacion == 2)
                            {
                                decimal totalMonto = 0;
                                //Obtener suma de artículos
                                foreach (string clave in claves)
                                {
                                    artPV = lstArticulos.Find(a => a.claveArticulo == clave);
                                    lstCumple.Add(new Tuple<string, int, decimal>(artPV.claveArticulo, 0, 0));
                                    totalMonto += artPV.importe;
                                    relacionVenta = artPV.relacionVenta;
                                }
                                //Obtener cuantas promos se van a entregar
                                decimal pMonto = promocion.cantidad;
                                minPromos = Convert.ToInt32(Decimal.Truncate(totalMonto / pMonto));
                            }
                            /* VERIFICAR CUANTAS PROMOS SE VAN A ENTREGAR */
                            //Verificar que se cumpla la condición (A o B)
                            if (minPromos > 0)
                            {
                                procesosExistenciaYAcumulable(promocion, minPromos, lstCumple, lstArticulos, lstArtsEntregar);
                               
                            }
                        }
                        break;

                    default:
                        break;
                }
                //Limpiar listas
                lstCumple.Clear();
                lstArtsEntregar.Clear();
            }
        }

        private decimal obtenerCantidadAlmacenada(DateTime vigenciaInicio, string clave, int idClienteCRM)
        {
            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "select isnull(sum(isnull(usadoOferta,0)),0) from movimiento_almacen_detalle mad inner join movimiento_almacen ma on mad.id_movimiento_almacen=ma.id_movimiento_almacen inner join articulo art on mad.id_articulo=art.id_articulo where ma.id_movimiento_almacen_tipo=12 and ma.idClienteCRM=" + idClienteCRM+" and fecha_registro>='"+vigenciaInicio.ToString("dd/MM/yyyy")+"' and art.clave='"+clave+"' and mad.importe>0 ";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);
                decimal cantidad = 0;
                while (dr.Read())
                {
                    cantidad = Convert.ToDecimal(dr[0].ToString());
                    
                }

                bd.Cerrar();


                return cantidad;


            }
            catch (Exception)
            {
                return 0;
            }
        }

        private List<PromocionCompra> verificarArticuloCombinacion(List<PromocionCompra> lstPromoDetalle, IEnumerable<string> claves, List<Tuple<string, int, int>> lstCumple, List<ArticuloPuntoVenta> lstArticulos, int cantidad)
        {
            return claves
                .Select(c => lstPromoDetalle.First(pD => pD.clave == c))
                .Where(pD =>
                {
                    var art = lstArticulos.Find(a => a.claveArticulo == pD.clave);
                    int numPromos = 0;
                    //Si es por monto
                    if (pD.unidad == 0)
                        numPromos = Convert.ToInt32(Decimal.Truncate(art.importe / cantidad));
                    //Si es por unidad
                    else
                        numPromos = Convert.ToInt32(Decimal.Truncate(art.cantidad / cantidad));
                    if (numPromos > 0)
                        lstCumple.Add(new Tuple<string, int, int>(art.claveArticulo, numPromos, cantidad));
                    return numPromos > 0;
                }).ToList();
        }

        private List<Tuple<string, int, decimal>> verificarCumplePromoY(Core.Modelos.Promocion promocion, List<PromocionCompra> lstPromoDetalle, List<ArticuloPuntoVenta> lstArticulos)
        {
            List<Tuple<string, int, decimal>> lstCumple = new List<Tuple<string, int, decimal>>();
            int interseccion = 0;

            switch (promocion.idPromocionTipo)
            {
                //Agrupador Artículo
                case 2:
                    //Verificar si existen los artículos de venta para satisfacer la promoción
                    interseccion = lstPromoDetalle.Select(x => x.clave).Intersect(lstArticulos.Select(y => y.claveAgrupador)).Count();
                    //Si hay artículos que puedan cumplir la promoción
                    if (interseccion == lstPromoDetalle.Count)
                    {
                        //Recorrer el detalle de la promoción
                        foreach (PromocionCompra promoC in lstPromoDetalle)
                        {
                            List<ArticuloPuntoVenta> lstArtsGrupo = lstArticulos.FindAll(a => a.claveAgrupador == promoC.clave);
                            int numPromos = calcularNumPromosCumplen(promocion, lstArtsGrupo, promoC);
                            if (numPromos > 0)
                                //Agregar el detalle a lista que cumple
                                lstCumple.Add(new Tuple<string, int, decimal>(promoC.clave, numPromos, promoC.cantidad));
                            else
                                //Salir ya que no se va a cumplir la condición 'Y'
                                break;
                        }
                    }
                    break;

                //Familia
                case 3:
                    //Verificar si existen los artículos de venta para satisfacer la promoción
                    interseccion = lstPromoDetalle.Select(x => x.clave).Intersect(lstArticulos.Select(y => y.claveFamilia)).Count();
                    //Si hay artículos que puedan cumplir la promoción
                    if (interseccion == lstPromoDetalle.Count)
                    {
                        //Recorrer el detalle de la promoción
                        foreach (PromocionCompra promoC in lstPromoDetalle)
                        {
                            List<ArticuloPuntoVenta> lstArtsGrupo = lstArticulos.FindAll(a => a.claveFamilia == promoC.clave);
                            int numPromos = calcularNumPromosCumplen(promocion, lstArtsGrupo, promoC);
                            if (numPromos > 0)
                                //Agregar el detalle a lista que cumple
                                lstCumple.Add(new Tuple<string, int, decimal>(promoC.clave, numPromos, promoC.cantidad));
                            else
                                //Salir ya que no se va a cumplir la condición 'Y'
                                break;
                        }
                    }
                    break;

                //Proveedor
                case 4:
                    List<Tuple<ArticuloPuntoVenta, PromocionCompra>> lstArtsProvCumplen = new List<Tuple<ArticuloPuntoVenta, PromocionCompra>>();
                    //Obtener los proveedores de cada artículo
                    foreach (ArticuloPuntoVenta art in lstArticulos)
                    {
                        Result<List<ArticuloProveedor>> res = iArtProveedor.consultaPorArticulo(art.idArticulo);
                        if (res.isSuccess())
                        {
                            List<ArticuloProveedor> lstArtProv = res.getResult();
                            //Recorrer lista de proveedores
                            foreach (ArticuloProveedor artProv in lstArtProv)
                            {
                                //Buscar si el proveedor cumple algún detalle de la promoción
                                PromocionCompra promoC = lstPromoDetalle.FirstOrDefault(pD => pD.clave == artProv.clave);
                                if (promoC != null)
                                {
                                    //Agregar clave del proveedor al artículo
                                    art.claveProveedor = promoC.clave;
                                    //Agregar el artículo con el detalle que cumple
                                    lstArtsProvCumplen.Add(new Tuple<ArticuloPuntoVenta, PromocionCompra>(art, promoC));
                                }
                            }
                        }
                    }
                    //Obtener claves distintas para verificar si se cumple condición "Y"
                    IEnumerable<string> clavesProveedores = (from lspc in lstArtsProvCumplen select lspc.Item2.clave).Distinct();
                    //Si hay artículos que puedan cumplir la promoción
                    if (clavesProveedores.Count() == lstPromoDetalle.Count)
                    {
                        //Recorrer el detalle de la promoción
                        foreach (PromocionCompra promoC in lstPromoDetalle)
                        {
                            //Obtener los artículos que cumplen con el detalle
                            List<ArticuloPuntoVenta> lstArtsGrupo = (from lapc in lstArtsProvCumplen
                                                                     where lapc.Item2.clave == promoC.clave
                                                                     select lapc.Item1).ToList();
                            int numPromos = calcularNumPromosCumplen(promocion, lstArtsGrupo, promoC);
                            if (numPromos > 0)
                                //Agregar el agrupador a lista que cumple
                                lstCumple.Add(new Tuple<string, int, decimal>(promoC.clave, numPromos, promoC.cantidad));
                            else
                                //Salir ya que no se va a cumplir la condición 'Y'
                                break;
                        }
                    }
                    break;

                //Línea de Negocio
                case 5:
                    //Verificar si existen los artículos de venta para satisfacer la promoción
                    interseccion = lstPromoDetalle.Select(x => x.clave).Intersect(lstArticulos.Select(y => y.claveLineaNegocio)).Count();
                    //Si hay artículos que puedan cumplir la promoción
                    if (interseccion == lstPromoDetalle.Count)
                    {
                        //Recorrer el detalle de la promoción
                        foreach (PromocionCompra promoC in lstPromoDetalle)
                        {
                            List<ArticuloPuntoVenta> lstArtsGrupo = lstArticulos.FindAll(a => a.claveLineaNegocio == promoC.clave);
                            int numPromos = calcularNumPromosCumplen(promocion, lstArtsGrupo, promoC);
                            if (numPromos > 0)
                                //Agregar el detalle a lista que cumple
                                lstCumple.Add(new Tuple<string, int, decimal>(promoC.clave, numPromos, promoC.cantidad));
                            else
                                //Salir ya que no se va a cumplir la condición 'Y'
                                break;
                        }
                    }
                    break;

                default:
                    break;
            }

            return lstCumple;
        }

        private int calcularNumPromosCumplen(Core.Modelos.Promocion promocion, List<ArticuloPuntoVenta> lstArtsGrupo, PromocionCompra promoC)
        {
            decimal suma = 0;

            //Promoción por monto
            if (promocion.idPromocionAplicacion == 2)
            {
                //Sumar importes
                suma = lstArtsGrupo.Sum(a => a.importe);
            }

            //Promoción por unidades
            else
            {
                //Si promoción es de mayoreo, se cambia de venta a mayoreo y se suman los artículos
                if (promoC.esMayoreo)
                {
                    suma = lstArtsGrupo.Sum(a => a.cantidad / a.relacionVenta);
                }
                else
                {
                    suma = lstArtsGrupo.Sum(a => a.cantidad);
                }
            }
                
            //Calcular número de promos con los que cumplen por grupo
            return Convert.ToInt32(Decimal.Truncate(suma / promoC.cantidad));
        }

        private List<Tuple<string, int, decimal>> verificarCumplePromoO(Core.Modelos.Promocion promocion, List<PromocionCompra> lstPromoDetalle, List<ArticuloPuntoVenta> lstArticulos)
        {
            List<Tuple<string, int, decimal>> lstCumple = new List<Tuple<string, int, decimal>>();
            int interseccion = 0;

            switch (promocion.idPromocionTipo)
            {
                //Agrupador Artículo
                case 2:
                    //Verificar si existen los artículos de venta para satisfacer la promoción
                    interseccion = lstPromoDetalle.Select(x => x.clave).Intersect(lstArticulos.Select(y => y.claveAgrupador)).Count();
                    //Si hay artículos que puedan cumplir la promoción
                    if (interseccion > 0)
                    {
                        //Recorrer el detalle de la promoción
                        foreach (PromocionCompra promoC in lstPromoDetalle)
                        {
                            //Obtener artículos por agrupador
                            List<ArticuloPuntoVenta> lstArtsGrupo = lstArticulos.FindAll(a => a.claveAgrupador == promoC.clave);
                            int numPromos = calcularNumPromosCumplen(promocion, lstArtsGrupo, promoC);
                            if (numPromos > 0)
                                //Agregar el detalle a lista que cumple
                                lstCumple.Add(new Tuple<string, int, decimal>(promoC.clave, numPromos, promoC.cantidad));
                            else
                                break;
                        }
                    }
                    break;

                //Familia
                case 3:
                    //Verificar si existen los artículos de venta para satisfacer la promoción
                    interseccion = lstPromoDetalle.Select(x => x.clave).Intersect(lstArticulos.Select(y => y.claveFamilia)).Count();
                    //Si hay artículos que puedan cumplir la promoción
                    if (interseccion > 0)
                    {
                        //Recorrer el detalle de la promoción
                        foreach (PromocionCompra promoC in lstPromoDetalle)
                        {
                            //Obtener artículos por agrupador
                            List<ArticuloPuntoVenta> lstArtsGrupo = lstArticulos.FindAll(a => a.claveFamilia == promoC.clave);
                            int numPromos = calcularNumPromosCumplen(promocion, lstArtsGrupo, promoC);
                            if (numPromos > 0)
                                //Agregar el detalle a lista que cumple
                                lstCumple.Add(new Tuple<string, int, decimal>(promoC.clave, numPromos, promoC.cantidad));
                            else
                                break;
                        }
                    }
                    break;

                //Proveedor
                case 4:
                    List<Tuple<ArticuloPuntoVenta, PromocionCompra>> lstArtsProvCumplen = new List<Tuple<ArticuloPuntoVenta, PromocionCompra>>();
                    //Obtener los proveedores de cada artículo
                    foreach (ArticuloPuntoVenta art in lstArticulos)
                    {
                        Result<List<ArticuloProveedor>> res = iArtProveedor.consultaPorArticulo(art.idArticulo);
                        if (res.isSuccess())
                        {
                            List<ArticuloProveedor> lstArtProv = res.getResult();
                            //Recorrer lista de proveedores
                            foreach (ArticuloProveedor artProv in lstArtProv)
                            {
                                //Buscar si el proveedor cumple algún detalle de la promoción
                                PromocionCompra promoC = lstPromoDetalle.Find(pD => pD.clave == artProv.clave);
                                if (promoC != null)
                                {
                                    //Agregar clave del proveedor al artículo
                                    art.claveProveedor = promoC.clave;
                                    //Agregar el artículo con el detalle que cumple
                                    lstArtsProvCumplen.Add(new Tuple<ArticuloPuntoVenta, PromocionCompra>(art, promoC));
                                }
                            }
                        }
                    }
                    //Si hay artículos que puedan cumplir la promoción
                    if (lstArtsProvCumplen.Count > 0)
                    {
                        //Recorrer el detalle de la promoción
                        foreach (PromocionCompra promoC in lstPromoDetalle)
                        {
                            //Obtener los artículos que cumplen con el detalle
                            List<ArticuloPuntoVenta> lstArtsGrupo = (from lapc in lstArtsProvCumplen
                                                                     where lapc.Item2.clave == promoC.clave
                                                                     select lapc.Item1).ToList();
                            int numPromos = calcularNumPromosCumplen(promocion, lstArtsGrupo, promoC);
                            if (numPromos > 0)
                                //Agregar el agrupador a lista que cumple
                                lstCumple.Add(new Tuple<string, int, decimal>(promoC.clave, numPromos, promoC.cantidad));
                            else
                                //Salir ya que no se va a cumplir la condición 'Y'
                                break;
                        }
                    }
                    break;

                //Línea de Negocio
                case 5:
                    //Verificar si existen los artículos de venta para satisfacer la promoción
                    interseccion = lstPromoDetalle.Select(x => x.clave).Intersect(lstArticulos.Select(y => y.claveLineaNegocio)).Count();
                    //Si hay artículos que puedan cumplir la promoción
                    if (interseccion > 0)
                    {
                        //Recorrer el detalle de la promoción
                        foreach (PromocionCompra promoC in lstPromoDetalle)
                        {
                            //Obtener artículos por agrupador
                            List<ArticuloPuntoVenta> lstArtsGrupo = lstArticulos.FindAll(a => a.claveLineaNegocio == promoC.clave);
                            int numPromos = calcularNumPromosCumplen(promocion, lstArtsGrupo, promoC);
                            if (numPromos > 0)
                                //Agregar el detalle a lista que cumple
                                lstCumple.Add(new Tuple<string, int, decimal>(promoC.clave, numPromos, promoC.cantidad));
                            else
                                break;
                        }
                    }
                    break;

                default:
                    break;
            }

            return lstCumple;
        }

        private void procesosExistenciaYAcumulable(Core.Modelos.Promocion promocion, int minPromos, List<Tuple<string, int, decimal>> lstCumple, List<ArticuloPuntoVenta> lstArticulos, List<Tuple<PromocionCompra, int>> lstArtsEntregar)
        {
            int promosEntregar = promosAEntregar(promocion, minPromos);

            if (promocion.limiteTicket > 0)
            {
                if (promosEntregar > promocion.limiteTicket)
                {
                    if (!listaPromocionMensaje3.Contains(promocion.clave.ToString().Trim()))
                    {
                        System.Windows.Forms.MessageBox.Show("Solo se pueden otorgar " + promocion.limiteTicket.ToString() + " artículos de regalo de los " + promosEntregar.ToString() + " correspondientes a la promoción " + promocion.clave.ToString() + " del artículo " + lstArticulos[0].nombreArticulo.ToString() + " ya que está oferta tiene un limite por ticket.", "Aviso De Promoción Parcial", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                        listaPromocionMensaje3.Add(promocion.clave.ToString().Trim());
                    }
                    promosEntregar = promocion.limiteTicket;

                }
            }


            decimal existencia     = revisarExistencia(promocion, promosEntregar,Sesion.usuario.idCaja);

            /* VERIFICAR EXISTENCIA DEL ARTÍCULO DE REGALO */
            if (existencia > 0)
            {
                bool limitoOferta = false;

                if (promocion.limiteTicket > 0)
                {
                    if (promosEntregar > promocion.limiteTicket)
                    {
                        if (!listaPromocionMensaje3.Contains(promocion.clave.ToString().Trim()))
                        {
                            System.Windows.Forms.MessageBox.Show("Solo se pueden otorgar " + promocion.limiteTicket.ToString() + " artículos de regalo de los " + promosEntregar.ToString() + " correspondientes a la promoción " + promocion.clave.ToString() + " del artículo " + lstArticulos[0].nombreArticulo.ToString() + " ya que está oferta tiene un limite por ticket.", "Aviso De Promoción Parcial", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                            listaPromocionMensaje3.Add(promocion.clave.ToString().Trim());
                        }

                        limitoOferta = true;
                        promosEntregar = promocion.limiteTicket;

                    }
                }


                

                    /* Solo si la promocion no se puede entregar completa se muestra el aviso al cajero */
                    if (promosEntregar != existencia)
                    {
                        if (!listaPromocionMensaje.Contains(promocion.clave.ToString().Trim()))
                        {
                            System.Windows.Forms.MessageBox.Show("Solo se pueden otorgar " + existencia.ToString() + " artículos de regalo de los " + promosEntregar.ToString() + " correspondientes a la promoción " + promocion.clave.ToString() + " del artículo " + lstArticulos[0].nombreArticulo.ToString() + " por falta de existencias.", "Aviso De Promoción Parcial", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                            listaPromocionMensaje.Add(promocion.clave.ToString().Trim());
                        }
                    }
               

                /* VERIFICAR SI LA PROMOCION ES ACUMULABLE*/
                promocionAcumulable(promocion, lstCumple, lstArticulos, lstArtsEntregar, existencia);
            }
            else
            {
                //Result<Tuple<bool, int>> res = iArtExistencia.consultarExistenciaAlmacenPVPromocion(promocion.clave, idAlmacenSuper, Sesion.usuario.idSucursal, idCotizacion, minPromos, Sesion.usuario.idCaja, Sesion.usuario.idUsuario, 1);



                if (!listaPromocionMensaje2.Contains(promocion.clave.ToString().Trim()))
                {
                    System.Windows.Forms.MessageBox.Show("La promoción " + promocion.clave.ToString() + " del artículo " + lstArticulos[0].nombreArticulo.ToString() + " no cuenta con existencias para regalo.", "Aviso De Promoción Sin Existencias", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
                    /* System.Windows.Forms.MessageBox.Show(Errores.SIN_EXISTENCIA_SUFICIENTE_CANTIDAD_ARTICULO.Replace(":articulo", "de regalo"), "Aviso De Promoción", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Asterisk); */
                    listaPromocionMensaje2.Add(promocion.clave.ToString().Trim());
                }
            }
        }
        private void promocionAcumulable(Core.Modelos.Promocion promocion, List<Tuple<string, int, decimal>> lstCumplen, List<ArticuloPuntoVenta> lstArticulos, List<Tuple<PromocionCompra, int>> lstArtsEntregar, decimal promosEntregar)
        {
            if (!promocion.acumulable)
            {
                switch (promocion.idPromocionTipo)
                {
                    //Artículo
                    case 1:
                        //Si la promoción es por monto
                        if (promocion.idPromocionAplicacion == 2)
                        {
                            //Recorrer artículos que cumplen la promoción
                            foreach (Tuple<string, int, decimal> art in lstCumplen)
                            {
                                //Obtener el artículo de la lista de venta
                                ArticuloPuntoVenta artPV = lstArticulos.Find(x => x.claveArticulo == art.Item1);
                                //Calcular el importe para restar
                                decimal totalCantidadQuitar = art.Item3 * promosEntregar;
                                //Restar importe
                                artPV.importe -= totalCantidadQuitar;
                                //Si el importe es 0 se quita el artículo de la lista para no hacer cálculos de más en las promociones siguientes
                                if (artPV.importe == 0)
                                    //Quitar artículo de la lista de venta
                                    lstArticulos.Remove(artPV);
                                //Si sobra importe se resta también a la cantidad
                                else
                                {
                                    //Calcular la cantidad a restar
                                    int cantArtQuitar = Convert.ToInt32(totalCantidadQuitar / artPV.precioUnitario);
                                    //Restar cantidad
                                    artPV.cantidad -= cantArtQuitar;
                                }
                            }
                        }
                        //Si la promoción es por cantidad
                        else
                        {
                            //Recorrer artículos que cumplen la promoción
                            foreach (Tuple<string, int, decimal> art in lstCumplen)
                            {
                                //Obtener el artículo de la lista de venta
                                ArticuloPuntoVenta artPV = lstArticulos.Find(x => x.claveArticulo == art.Item1);
                                //Calcular la cantidad a restar
                                artPV.cantidad -= art.Item3 * promosEntregar;
                                //Si la cantidad es 0 se quita el artículo de la lista para no hacer cálculos de más en las promociones siguientes
                                if (artPV.cantidad == 0)
                                    //Quitar artículo de la lista de venta
                                    lstArticulos.Remove(artPV);
                                //Si sobra cantidad se resta también a la cantidad
                                else
                                {
                                    //Calcular el importe para restar
                                    decimal importeArtQuitar = promosEntregar * artPV.precioUnitario;
                                    //Restar importe
                                    artPV.importe -= importeArtQuitar;
                                }
                            }
                        }
                        break;

                    //Agrupador Artículo
                    case 2:
                        //Si la promoción es por monto
                        if (promocion.idPromocionAplicacion == 2)
                            quitarCantidadMonto(lstCumplen, lstArticulos, promosEntregar);
                        //Si la promoción es por unidades
                        else
                            quitarCantidadUnidades(lstCumplen, lstArticulos, promosEntregar);
                        break;

                    //Familia
                    case 3:
                        //Si la promoción es por monto
                        if (promocion.idPromocionAplicacion == 2)
                        {
                            foreach (Tuple<string, int, decimal> art in lstCumplen)
                            {
                                //Obtener artículos con el agrupador de la promoción
                                List<ArticuloPuntoVenta> lstArtsPV = lstArticulos.FindAll(x => x.claveFamilia == art.Item1);
                                //Calcular cantidad a restar
                                decimal totalCantidadQuitar = art.Item3 * promosEntregar;
                                //Recorrer artículos del mismo agrupador
                                foreach (ArticuloPuntoVenta artPV in lstArtsPV)
                                {
                                    //Si la cantidad es menor a la cantidad a quitar se quita el artículo de la lista para no hacer cálculos de más en las promociones siguientes
                                    if (artPV.cantidad <= totalCantidadQuitar)
                                    {
                                        totalCantidadQuitar -= artPV.cantidad;
                                        lstArticulos.Remove(artPV);
                                    }
                                    else
                                    {
                                        //FALTA REVISAR SI EL ARTÍCULO ES PESABLE
                                        int importeArtQuitar = Convert.ToInt32(totalCantidadQuitar * artPV.precioUnitario);
                                        artPV.cantidad -= totalCantidadQuitar;
                                        artPV.importe -= importeArtQuitar;
                                        break;
                                    }
                                }
                            }
                        }
                        //Si la promoción es por unidades
                        else
                        {
                            foreach (Tuple<string, int, decimal> art in lstCumplen)
                            {
                                //Obtener artículos con el agrupador de la promoción
                                List<ArticuloPuntoVenta> lstArtsPV = lstArticulos.FindAll(x => x.claveFamilia == art.Item1);
                                //Calcular cantidad a restar
                                decimal totalCantidadQuitar = art.Item3 * promosEntregar;
                                //Recorrer artículos del mismo agrupador
                                foreach (ArticuloPuntoVenta artPV in lstArtsPV)
                                {
                                    //Si la cantidad es menor a la cantidad a quitar se quita el artículo de la lista para no hacer cálculos de más en las promociones siguientes
                                    if (artPV.cantidad <= totalCantidadQuitar)
                                    {
                                        totalCantidadQuitar -= artPV.cantidad;
                                        lstArticulos.Remove(artPV);
                                    }
                                    else
                                    {
                                        //FALTA REVISAR SI EL ARTÍCULO ES PESABLE
                                        int importeArtQuitar = Convert.ToInt32(totalCantidadQuitar * artPV.precioUnitario);
                                        artPV.cantidad -= totalCantidadQuitar;
                                        artPV.importe -= importeArtQuitar;
                                        break;
                                    }
                                }
                            }
                        }
                        break;

                    //Proveedor
                    case 4:
                        if (promocion.idPromocionAplicacion == 2)
                        {
                            foreach (Tuple<string, int, decimal> art in lstCumplen)
                            {
                                //Obtener artículos con el agrupador de la promoción
                                List<ArticuloPuntoVenta> lstArtsPV = lstArticulos.FindAll(x => x.claveLineaNegocio == art.Item1);
                                //Calcular cantidad a restar
                                decimal totalCantidadQuitar = art.Item3 * promosEntregar;
                                //Recorrer artículos del mismo agrupador
                                foreach (ArticuloPuntoVenta artPV in lstArtsPV)
                                {
                                    //Si la cantidad es menor a la cantidad a quitar se quita el artículo de la lista para no hacer cálculos de más en las promociones siguientes
                                    if (artPV.cantidad <= totalCantidadQuitar)
                                    {
                                        totalCantidadQuitar -= artPV.cantidad;
                                        lstArticulos.Remove(artPV);
                                    }
                                    else
                                    {
                                        //FALTA REVISAR SI EL ARTÍCULO ES PESABLE
                                        int importeArtQuitar = Convert.ToInt32(totalCantidadQuitar * artPV.precioUnitario);
                                        artPV.cantidad -= totalCantidadQuitar;
                                        artPV.importe -= importeArtQuitar;
                                        break;
                                    }
                                }
                            }
                        }
                        //Si la promoción es por unidades
                        else
                        {
                            foreach (Tuple<string, int, decimal> art in lstCumplen)
                            {
                                //Obtener artículos con el agrupador de la promoción
                                List<ArticuloPuntoVenta> lstArtsPV = lstArticulos.FindAll(x => x.claveProveedor == art.Item1);
                                //Calcular cantidad a restar
                                decimal totalCantidadQuitar = art.Item3 * promosEntregar;
                                //Recorrer artículos del mismo agrupador
                                foreach (ArticuloPuntoVenta artPV in lstArtsPV)
                                {
                                    //Si la cantidad es menor a la cantidad a quitar se quita el artículo de la lista para no hacer cálculos de más en las promociones siguientes
                                    if (artPV.cantidad <= totalCantidadQuitar)
                                    {
                                        totalCantidadQuitar -= artPV.cantidad;
                                        lstArticulos.Remove(artPV);
                                    }
                                    else
                                    {
                                        //FALTA REVISAR SI EL ARTÍCULO ES PESABLE
                                        int importeArtQuitar = Convert.ToInt32(totalCantidadQuitar * artPV.precioUnitario);
                                        artPV.cantidad -= totalCantidadQuitar;
                                        artPV.importe -= importeArtQuitar;
                                        break;
                                    }
                                }
                            }
                        }
                        break;

                    //Línea de Negocio
                    case 5:
                        //Si la promoción es por monto
                        if (promocion.idPromocionAplicacion == 2)
                        {
                            foreach (Tuple<string, int, decimal> art in lstCumplen)
                            {
                                //Obtener artículos con el agrupador de la promoción
                                List<ArticuloPuntoVenta> lstArtsPV = lstArticulos.FindAll(x => x.claveLineaNegocio == art.Item1);
                                //Calcular cantidad a restar
                                decimal totalCantidadQuitar = art.Item3 * promosEntregar;
                                //Recorrer artículos del mismo agrupador
                                foreach (ArticuloPuntoVenta artPV in lstArtsPV)
                                {
                                    //Si la cantidad es menor a la cantidad a quitar se quita el artículo de la lista para no hacer cálculos de más en las promociones siguientes
                                    if (artPV.cantidad <= totalCantidadQuitar)
                                    {
                                        totalCantidadQuitar -= artPV.cantidad;
                                        lstArticulos.Remove(artPV);
                                    }
                                    else
                                    {
                                        //FALTA REVISAR SI EL ARTÍCULO ES PESABLE
                                        int importeArtQuitar = Convert.ToInt32(totalCantidadQuitar * artPV.precioUnitario);
                                        artPV.cantidad -= totalCantidadQuitar;
                                        artPV.importe -= importeArtQuitar;
                                        break;
                                    }
                                }
                            }
                        }
                        //Si la promoción es por unidades
                        else
                        {
                            foreach (Tuple<string, int, decimal> art in lstCumplen)
                            {
                                //Obtener artículos con el agrupador de la promoción
                                List<ArticuloPuntoVenta> lstArtsPV = lstArticulos.FindAll(x => x.claveLineaNegocio == art.Item1);
                                //Calcular cantidad a restar
                                decimal totalCantidadQuitar = art.Item3 * promosEntregar;
                                //Recorrer artículos del mismo agrupador
                                foreach (ArticuloPuntoVenta artPV in lstArtsPV)
                                {
                                    //Si la cantidad es menor a la cantidad a quitar se quita el artículo de la lista para no hacer cálculos de más en las promociones siguientes
                                    if (artPV.cantidad <= totalCantidadQuitar)
                                    {
                                        totalCantidadQuitar -= artPV.cantidad;
                                        lstArticulos.Remove(artPV);
                                    }
                                    else
                                    {
                                        //FALTA REVISAR SI EL ARTÍCULO ES PESABLE
                                        int importeArtQuitar = Convert.ToInt32(totalCantidadQuitar * artPV.precioUnitario);
                                        artPV.cantidad -= totalCantidadQuitar;
                                        artPV.importe -= importeArtQuitar;
                                        break;
                                    }
                                }
                            }
                        }
                        break;

                    //Artículo Combinación
                    case 6:
                        //Si la promoción es por monto
                        if (promocion.idPromocionAplicacion == 2)
                        {
                            foreach (Tuple<string, int, decimal> art in lstCumplen)
                            {
                                //Obtener artículo
                                ArticuloPuntoVenta artPV = lstArticulos.Find(x => x.claveArticulo == art.Item1);
                                //Calcular cantidad a restar
                                decimal totalCantidadQuitar = art.Item3 * promosEntregar;
                                //Recorrer artículos del mismo agrupador
                                if (artPV != null)
                                {
                                    //Si la cantidad es menor a la cantidad a quitar se quita el artículo de la lista para no hacer cálculos de más en las promociones siguientes
                                    if (artPV.cantidad <= totalCantidadQuitar)
                                    {
                                        totalCantidadQuitar -= artPV.cantidad;
                                        lstArticulos.Remove(artPV);
                                    }
                                    else
                                    {
                                        //FALTA REVISAR SI EL ARTÍCULO ES PESABLE
                                        int importeArtQuitar = Convert.ToInt32(totalCantidadQuitar * artPV.precioUnitario);
                                        artPV.cantidad -= totalCantidadQuitar;
                                        artPV.importe -= importeArtQuitar;
                                        break;
                                    }
                                }
                            }
                        }
                        else
                        {
                            //Obtener total de artículos a quitar
                            decimal totalArticulosQuitar = promocion.cantidad * promosEntregar;
                            //Recorrer artículos que cumplen la promoción
                            foreach (Tuple<string, int, decimal> art in lstCumplen)
                            {
                                //Obtener el artículo de la lista de venta
                                ArticuloPuntoVenta artPV = lstArticulos.Find(x => x.claveArticulo == art.Item1);
                                //Quitar del total a quitar lo que tenga este artículo (artPV)
                                totalArticulosQuitar -= Convert.ToInt32(Decimal.Truncate(artPV.cantidad));
                                //Si la cantidad es menor a 0, solo se restan los artículos faltantes de las promociones a entregar
                                if (totalArticulosQuitar < 0)
                                {
                                    decimal artsQuitar = totalArticulosQuitar + artPV.cantidad;
                                    artPV.cantidad -= artsQuitar;
                                    artPV.importe -= artsQuitar * artPV.precioUnitario;
                                    break;
                                }
                                //Si la cantidad es mayor o igual a 0 se quita el artículo de la lista para no hacer cálculos de más en las promociones siguientes
                                else
                                {
                                    lstArticulos.Remove(artPV);
                                    if (totalArticulosQuitar == 0)
                                        break;
                                }
                            }
                        }
                        break;

                    default:
                        break;
                }
            }

            //Obtener artículos de regalo a entregar
            List<PromocionCompra> lstArtsRegalo = lstPromocionesRegalo.FindAll(x => x.idPromocion == promocion.idPromocion);
            //Agregar los artículos de regalo a la lista que se va a regresar
            foreach (PromocionCompra artRegalo in lstArtsRegalo)
            {
                if (artRegalo.activo)
                { 
                    decimal cantidad = artRegalo.cantidad * promosEntregar;
                    //Verificar si el artículo ya existe en la lista que se va a regresar
                    ArticuloPuntoVenta artPV = lstAPAux.Find(a => a.claveArticulo == artRegalo.clave);
                    ArticuloPuntoVenta artPVEntregar;

                    if (artPV != null)
                    {
                        artPV.cantidad += cantidad;
                        artPV.cantidadRegalo += promosEntregar;
                    }
                    //artPVEntregar = new ArticuloPuntoVenta(artRegalo.idArticulo, artRegalo.clave, artRegalo.descSuper, cantidad + artPV.cantidad, artRegalo.sUnidad, artRegalo.unidad, 0, 0, 0, 0, 0, 0, true, null, "", "", "", 0, false, promosEntregar + artPV.cantidadRegalo, false, 0);
                    else
                    {
                        artPVEntregar = new ArticuloPuntoVenta(artRegalo.idArticulo, artRegalo.clave, artRegalo.descSuper, cantidad, artRegalo.sUnidad, artRegalo.unidad, 0, 0, 0, 0, 0, 0, true, null, "", "", "", 0, false, promosEntregar, false, 0,idAlmacenSuper,0,false,0);
                        lstAPAux.Add(artPVEntregar);
                    }
                }
            }

            PromocionCompra pC = new PromocionCompra(promocion.idPromocion, lstArtsRegalo[0].idArticulo, lstArtsRegalo[0].clave, lstArtsRegalo[0].descSuper, lstArtsRegalo[0].cantidad, lstArtsRegalo[0].unidad);
            lstPromocionEntregar.Add(new Tuple<PromocionCompra, decimal>(pC, promosEntregar));
        }

        private void quitarCantidadUnidades(List<Tuple<string, int, decimal>> lstCumplen, List<ArticuloPuntoVenta> lstArticulos, decimal promosEntregar)
        {
            foreach (Tuple<string, int, decimal> art in lstCumplen)
            {
                //Obtener artículos con el agrupador de la promoción
                List<ArticuloPuntoVenta> lstArtsPV = lstArticulos.FindAll(x => x.claveAgrupador == art.Item1);
                //Calcular cantidad a restar
                decimal totalCantidadQuitar = art.Item3 * promosEntregar;

                //Recorrer artículos del mismo agrupador
                foreach (ArticuloPuntoVenta artPV in lstArtsPV)
                {
                    //Si la cantidad es menor a la cantidad a quitar se quita el artículo de la lista para no hacer cálculos de más en las promociones siguientes
                    if (artPV.cantidad <= totalCantidadQuitar)
                    {
                        totalCantidadQuitar -= artPV.cantidad;
                        lstArticulos.Remove(artPV);
                    }
                    else
                    {
                        //FALTA REVISAR SI EL ARTÍCULO ES PESABLE
                        int importeArtQuitar = Convert.ToInt32(totalCantidadQuitar * artPV.precioUnitario);
                        artPV.cantidad -= totalCantidadQuitar;
                        artPV.importe -= importeArtQuitar;
                        break;
                    }
                }
            }
        }

        private void quitarCantidadMonto(List<Tuple<string, int, decimal>> lstCumplen, List<ArticuloPuntoVenta> lstArticulos, decimal promosEntregar)
        {
            foreach (Tuple<string, int, decimal> art in lstCumplen)
            {
                //Obtener artículos con el agrupador de la promoción
                List<ArticuloPuntoVenta> lstArtsPV = lstArticulos.FindAll(x => x.claveAgrupador == art.Item1);
                //Calcular cantidad a restar
                decimal totalCantidadQuitar = art.Item3 * promosEntregar;

                //Recorrer artículos del mismo agrupador
                foreach (ArticuloPuntoVenta artPV in lstArtsPV)
                {
                    //Si el importe es menor a la cantidad a quitar se quita el artículo de la lista para no hacer cálculos de más en las promociones siguientes
                    if (artPV.importe <= totalCantidadQuitar)
                    {
                        //Se resta el importe del artículo a la cantidad a quitar
                        totalCantidadQuitar -= artPV.importe;
                        //Quitar artículo de la lista de venta
                        lstArticulos.Remove(artPV);
                    }
                    //Si el importe es mayor a la cantidad a quitar ser resta la cantidad de artículos del importe
                    else
                    {
                        //FALTA REVISAR SI EL ARTÍCULO ES PESABLE
                        //Calcular cantidad de artículos a restar
                        int cantArtQuitar = Convert.ToInt32(totalCantidadQuitar / artPV.precioUnitario);
                        //Restar cantidad
                        artPV.cantidad -= cantArtQuitar;
                        //Restar lo que falta de quitar al importe
                        artPV.importe -= totalCantidadQuitar;
                        //Salir del ciclo ya que la cantidad a quitar es 0
                        break;
                    }
                }
            }
        }

        private decimal revisarExistencia(Core.Modelos.Promocion promocion, int promosEntregar, int idcaja)
        {
            bool entregarPromo = false;
            decimal existencia     = 0;
            
            //Obtener artículos de regalo para revisar existencia
            List<PromocionCompra> lstArtsRegalo = lstPromocionesRegalo.FindAll(x => x.idPromocion == promocion.idPromocion);

            foreach (PromocionCompra artRegalo in lstArtsRegalo)
             {
                if (artRegalo.activo)
                {
                    //Obtener existencia del artículo de regalo
                    Result<decimal> res = null;
                    if (Sesion.usuario.idSucursal != 3)
                    {
                        res = iArtExistencia.buscarElementosExistenteAlmacenPorSucursal(artRegalo.clave, Sesion.usuario.idSucursal);

                       // res = iArtExistencia.buscarElementosExistenteAlmacenPorSucursalAlmacenMascotas(artRegalo.clave, Sesion.usuario.idSucursal, idcaja);
                    }
                    else
                    {
                        res = iArtExistencia.buscarElementosExistenteAlmacenPorSucursalAlmacen(artRegalo.clave, Sesion.usuario.idSucursal, idcaja);
                    }
                    decimal existenciaArtRegalo = 0;

                    if (res.isSuccess())
                    {
                        existenciaArtRegalo = res.getResult();
                    }

                    decimal cantidad = 0;

                    //Ciclo para verificar la existencia y saber para cuantas promos alcanza
                    for (int i = promosEntregar; i > 0; i--)
                    {
                        cantidad = artRegalo.cantidad * i;

                        if (cantidad <= existenciaArtRegalo)
                        {
                            //Si hay existencia del artículo de regalo se entrega la promo
                            entregarPromo = true;
                            //Actualizar promos a entregar
                            existencia = i;
                            //Salir del ciclo porque si hay existencia
                            break;
                        }
                        else
                        {
                            //Si no hay existencia del artículo de regalo no se entrega la promo
                            entregarPromo = false;
                            existencia    = 0;
                        }
                    }
                }
            }

            return existencia;
        }

       

        private int promosAEntregar(Core.Modelos.Promocion promocion, int minPromos)
        {
            int promosEntregar = 0;
            //Si las promocianes a entregar son iliitadas
            if (promocion.limiteSucursal != 0)
            {
                actualizarPromosVendidas(promocion);
                //Si las promos a entregar exceden el límite de ventas por sucursal
                int promosQuedan = promocion.limiteSucursal - promocion.promosVendidas;

                //Si las promos a entregar no exceden el límite de ventas por sucursal
                if (promocion.promosPorVenta != 0)
                {
                    //Si las prommos a entregar exceden las promos a entregar por venta
                    if (promocion.promosPorVenta < minPromos)
                    {
                        //Se entregan solo las promos a entregar por venta
                        minPromos = promosEntregar = promocion.promosPorVenta;
                    }
                    //Si las prommos a entregar no exceden las promos a entregar por venta
                    else
                    {
                        //Se entrega el número de promos cumplidas
                        promosEntregar = minPromos;
                    }
                }
                if (promosQuedan < minPromos)
                {
                    //Se entregan las promociones restantes para cumplir el límite de ventas por sucursal
                    promosEntregar = promosQuedan;
                }
                else
                {
                    promosEntregar = minPromos;
                }
            }
            //Si las promos a entregar no exceden el límite de ventas por sucursal
            else if (promocion.promosPorVenta != 0)
            {
                //Si las prommos a entregar exceden las promos a entregar por venta
                if (promocion.promosPorVenta < minPromos)
                {
                    //Se entregan solo las promos a entregar por venta
                    promosEntregar = promocion.promosPorVenta;
                }
                //Si las prommos a entregar no exceden las promos a entregar por venta
                else
                {
                    //Se entrega el número de promos cumplidas
                    promosEntregar = minPromos;
                }
            }
            else
            {
                promosEntregar = minPromos;
            }

            return promosEntregar;
        }

        private void actualizarPromosVendidas(Core.Modelos.Promocion promocion)
        {
            Result<int> res = iPromocion.consultarPromocionesAplicadas(promocion.idPromocion);

            if (res.isSuccess())
            {
                promocion.promosVendidas = res.getResult();
            }
        }

        private List<PromocionCompra> verificarArticuloEnVenta(List<PromocionCompra> lstPromoDetalle, IEnumerable<string> clavesEncontradas, List<Tuple<string, int, decimal>> lstArtsCumplen, List<ArticuloPuntoVenta> lstArticulos)
        {
            return clavesEncontradas

            .Select(c => lstPromoDetalle.First(p => p.clave == c))
            .Where(p =>
            {
                var art       = lstArticulos.Find(a => a.claveArticulo == p.clave);
                int numPromos = 0;

                if (p.unidad == 0)
                {
                    numPromos = Convert.ToInt32(Decimal.Truncate(art.importe / p.cantidad));
                }
                    
                else
                {
                    numPromos = Convert.ToInt32(Decimal.Truncate(art.cantidad / p.cantidad));
                }
                    
                if (numPromos > 0)
                {
                    lstArtsCumplen.Add(new Tuple<string, int, decimal>(art.claveArticulo, numPromos, p.cantidad));
                }

                return numPromos > 0;
            }).ToList();
        }

        
        private void exitenciaAVenta()
        {
            
            
            //pAplicadas objApli=new pAplicadas();

            foreach (ArticuloPuntoVenta artPV in lstArticulosPromocion)
            {
                ArticuloPuntoVenta aPV = lstAPAux.Find(ap => ap.idArticulo == artPV.idArticulo);

                if (aPV == null)
                {
                    
                        //objApli.id_art = artPV.claveArticulo;
                        //objApli.cantAp = artPV.cantidad;
                        //listaP.Add(objApli);
                    

                    
                        //decimal cantTot = (from x in listaP where x.id_art == artPV.claveArticulo select x.cantAp).Sum();
                        //artPV.cantidad =  cantTot;
                    
                    iArtExistencia.consultarExistenciaAlmacenPVPromocion(artPV.claveArticulo, idAlmacenSuper, Sesion.usuario.idSucursal, idCotizacion, artPV.cantidad * -1, Sesion.usuario.idCaja, Sesion.usuario.idUsuario, 1);
                    
                    //iArtExistencia.consultarExistenciaAlmacenPV(artPV.idArticulo, idAlmacenSuper, Sesion.usuario.idSucursal, idCotizacion, artPV.cantidad, artPV.cantidad, Sesion.usuario.idCaja, Sesion.usuario.idUsuario, 1);
                }
            }

            foreach (ArticuloPuntoVenta artPV in lstAPAux)
            {
                ArticuloPuntoVenta aPV = lstArticulosPromocion.Find(ap => ap.idArticulo == artPV.idArticulo);

                if (aPV != null)
                {
                    decimal cant = artPV.cantidad - aPV.cantidad;

                    if (cant != 0)
                    {
                        //objApli.id_art = artPV.claveArticulo;
                        //objApli.cantAp = cant;
                        //listaP.Add(objApli);



                        //decimal cantTot = (from x in listaP where x.id_art == artPV.claveArticulo select x.cantAp).Sum();
                        //cant =  cantTot;
                        Result<Tuple<bool, int>> res = iArtExistencia.consultarExistenciaAlmacenPVPromocion(artPV.claveArticulo, idAlmacenSuper, Sesion.usuario.idSucursal, idCotizacion, cant, Sesion.usuario.idCaja, Sesion.usuario.idUsuario, 1);
                        //Result<Tuple<bool, int>> res = iArtExistencia.consultarExistenciaAlmacenPV(artPV.idArticulo, idAlmacenSuper, Sesion.usuario.idSucursal, idCotizacion, cant, 0, Sesion.usuario.idCaja, Sesion.usuario.idUsuario, 1);

                        if (res.isSuccess())
                        {
                            artPV.idAlmacen = res.getResult().Item2;
                        }
                    }
                    else
                    {
                        artPV.idAlmacen = aPV.idAlmacen;
                    }
                }
                else
                {
                    //objApli.id_art = artPV.claveArticulo;
                    //objApli.cantAp = artPV.cantidad;
                    //listaP.Add(objApli);



                    //decimal cantTot = (from x in listaP where x.id_art == artPV.claveArticulo select x.cantAp).Sum();
                    //artPV.cantidad =  cantTot;
                    Result<Tuple<bool, int>> res = iArtExistencia.consultarExistenciaAlmacenPVPromocion(artPV.claveArticulo, idAlmacenSuper, Sesion.usuario.idSucursal, idCotizacion, artPV.cantidad, Sesion.usuario.idCaja, Sesion.usuario.idUsuario, 1);
                    //Result<Tuple<bool, int>> res = iArtExistencia.consultarExistenciaAlmacenPV(artPV.idArticulo, idAlmacenSuper, Sesion.usuario.idSucursal, idCotizacion, artPV.cantidad, artPV.cantidad, Sesion.usuario.idCaja, Sesion.usuario.idUsuario, 1);

                    if (res.isSuccess())
                    {
                        artPV.idAlmacen = res.getResult().Item2;
                    }
                }
            }

            lstArticulosPromocion.Clear();
            lstArticulosPromocion.AddRange(lstAPAux);
        }


        private void existenciaPromociones()
        {
            foreach (ArticuloPuntoVenta artPV in lstArticulosPromocion)
            {
                ArticuloPuntoVenta aPV = lstAPAux.Find(ap => ap.idArticulo == artPV.idArticulo);

                if (aPV == null)
                {
                    iArtExistencia.consultarExistenciaAlmacenPV(artPV.idArticulo, idAlmacenSuper, Sesion.usuario.idSucursal, idCotizacion, artPV.cantidad * -1, Sesion.usuario.idCaja, Sesion.usuario.idUsuario, 1);
                    //iArtExistencia.consultarExistenciaAlmacenPV(artPV.idArticulo, idAlmacenSuper, Sesion.usuario.idSucursal, idCotizacion, artPV.cantidad, artPV.cantidad, Sesion.usuario.idCaja, Sesion.usuario.idUsuario, 1);
                }
            }

            foreach (ArticuloPuntoVenta artPV in lstAPAux)
            {
                ArticuloPuntoVenta aPV = lstArticulosPromocion.Find(ap => ap.idArticulo == artPV.idArticulo);

                if (aPV != null)
                {
                    decimal cant = artPV.cantidad - aPV.cantidad;

                    if (cant != 0)
                    {
                        Result<Tuple<bool, int>> res = iArtExistencia.consultarExistenciaAlmacenPV(artPV.idArticulo, idAlmacenSuper, Sesion.usuario.idSucursal, idCotizacion, cant, Sesion.usuario.idCaja, Sesion.usuario.idUsuario, 1);
                        //Result<Tuple<bool, int>> res = iArtExistencia.consultarExistenciaAlmacenPV(artPV.idArticulo, idAlmacenSuper, Sesion.usuario.idSucursal, idCotizacion, cant, 0, Sesion.usuario.idCaja, Sesion.usuario.idUsuario, 1);

                        if (res.isSuccess())
                        {
                            artPV.idAlmacen = res.getResult().Item2;
                        }
                    }

                    else
                    {
                        artPV.idAlmacen = aPV.idAlmacen;
                    }
                }
                else
                {
                    Result<Tuple<bool, int>> res = iArtExistencia.consultarExistenciaAlmacenPV(artPV.idArticulo, idAlmacenSuper, Sesion.usuario.idSucursal, idCotizacion, artPV.cantidad, Sesion.usuario.idCaja, Sesion.usuario.idUsuario, 1);
                    //Result<Tuple<bool, int>> res = iArtExistencia.consultarExistenciaAlmacenPV(artPV.idArticulo, idAlmacenSuper, Sesion.usuario.idSucursal, idCotizacion, artPV.cantidad, artPV.cantidad, Sesion.usuario.idCaja, Sesion.usuario.idUsuario, 1);

                    if (res.isSuccess())
                    {
                        artPV.idAlmacen = res.getResult().Item2;
                    }
                }
            }

            lstArticulosPromocion.Clear();
            lstArticulosPromocion.AddRange(lstAPAux);
        }

        internal void ActualizaPromociones()
        {
            obtenerAlmacenSuper();
            obtenerListaPromocionesActivas();
            obtenerListaPromocionesCompraActivas();
            obtenerListaPromocionesRegaloActivas();
            listaPromocionMensaje = new List<string>();
            listaPromocionMensaje2 = new List<string>();
        }

        internal void EstablecerPromoTiempo(List<ArticulosPromoTiempo> _listaArticulosPromoTiempo)
        {
            this.lstPromoTiempo = _listaArticulosPromoTiempo;
        }
    }


    partial class pAplicadas
    {
        public string id_art { get; set; }
        public Decimal cantAp { get; set; }
    }
}