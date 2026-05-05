using Core.Auxiliares;
using Core.Interfaces.Articulo;
using Core.Interfaces.Logger;
using Core.Interfaces.MovimientoAlmacen;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Repositorio.MovimientosAlmacen
{
    public class DAOMovimientoAlmacen : IGuardarMovimientoAlmacen
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<Tuple<int, string>> guardar(MovimientoAlmacen ma, List<ListaIDs> lstIDsArtsPre, List<ListaIDs> lstIDsOri, IMovimientoAlmacenEncabezado iMAE, IArticuloExistenciaABC iAE, IMovimientoAlmacenDetalle iMAD, IArticuloInfoGeneralABC iA, IOrdenCompraDetalle iOCD, IOrdenCompraABC iOC, IPretransferenciaABC iP, IFolioFiscal iFF, ICajaRepositorio iCaja, List<int> lstOrigenes, int idFolioFiscal, IArticuloProveedorABC iArticuloProveedor)
        {
            using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
            {
                sqlConn.Open();
                SqlTransaction sqlTrans = sqlConn.BeginTransaction();
                try
                {
                    int idMovimientoAlmacen = 0;
                    String folio = "";
                    Result<Tuple<int, string>> resE = iMAE.guardar(ma.mae, ma.mae.idMovimientoAlmacenTipo, ma.mae.idReferencia, sqlConn, sqlTrans);
                    Result<bool> residCompraOrdenes;
                    if (resE.isSuccess())
                    {
                        Tuple<int, string> tupla = resE.getResult();
                        idMovimientoAlmacen = tupla.Item1;
                        folio = tupla.Item2;
                    }
                    //Lista ID's para revisar si existe existencia
                    List<ListaIDsCantidad> lstIDsArtsCant = new List<ListaIDsCantidad>();
                    //Lista de articulos y proveedor para actualizar el costo de articulo_proveedor
                    List<ArticuloProveedorCosto> lstrticuloProveedorCosto = new List<ArticuloProveedorCosto>();
                    foreach (MovimientoAlmacenDetalle detalle in ma.mad) {
                        lstIDsArtsCant.Add(new ListaIDsCantidad(detalle.idArticulo, detalle.cantidadExistencia));
                        lstrticuloProveedorCosto.Add(new ArticuloProveedorCosto(detalle.idArticulo, ma.mae.idProveedor, detalle.costoUnitario));
                    }
                    



                    Result<bool> resAE = iAE.validarYAgregarExistencia(lstIDsArtsCant, ma.mae.idAlmacen, sqlConn, sqlTrans);
                    Result<bool> resD = iMAD.guardar(ma.mad, idMovimientoAlmacen, sqlConn, sqlTrans);
                    Result<bool> resAPC = null;
                    if (ma.mae.idMovimientoAlmacenTipo.Equals(Convert.ToInt32(EsquemaMovimientosAlmacen.Compra)))
                    {
                        resAPC = iArticuloProveedor.actualizarCostosPorCompra(lstrticuloProveedorCosto, sqlConn, sqlTrans);//Actualiza costo. Aquí se actualizan los costos cuando se hace una recepción
                        residCompraOrdenes = iMAE.guardarIdCompraEnOrdenCompra(idMovimientoAlmacen, lstOrigenes, sqlConn, sqlTrans);
                    }
                    else {
                        residCompraOrdenes = new Result<bool>(true, null);
                    }
                    Result<bool> resA = new Result<bool>(true, null);
                    Result<List<ListaIDs>> resOCDG = new Result<List<ListaIDs>>(lstIDsArtsPre,null);
                    Result<bool> resOCD = new Result<bool>(true, null);
                    Result<bool> resOC = new Result<bool>(true, null);
                    Result<bool> resFF = new Result<bool>(true, null);
                    Result<bool> resP = new Result<bool>(true, null);
                    Result<bool> resFechasDev = new Result<bool>(true, null);
                    Result<bool> resDev = new Result<bool>(true, null);
                    bool actualizoFolio = true;
                    Caja caja = Caja.crearCajaConFolio((EsquemaMovimientosAlmacen)ma.mae.idMovimientoAlmacenTipo,Sesion.usuario.idCaja,folio, ma.mae.totalNeto);
                    if (caja != null)
                    {
                        Result<int> resCaja = iCaja.actualizarFolio(caja,sqlConn,sqlTrans);
                        if(!resCaja.isSuccess()){
                            actualizoFolio = false;
                        }
                    }

                    if (ma.mae.idMovimientoAlmacenTipo.Equals(Convert.ToInt32(EsquemaMovimientosAlmacen.Compra)))
                    {
                        //Lista ID's artículos de todo el grid
                        List<ListaIDs> lstIDsArtsGrid = new List<ListaIDs>();
                        foreach (MovimientoAlmacenDetalle detalle in ma.mad)
                            lstIDsArtsGrid.Add(new ListaIDs(detalle.idArticulo));
                        resA = iA.actualizarFechaUltimaCompra(lstIDsArtsGrid, sqlConn, sqlTrans);

                        resOCDG = iOCD.cotejar(lstIDsArtsPre,lstIDsArtsGrid,lstIDsArtsCant);
                        resOCD = iOCD.actualizarIngresado(resOCDG.getResult(), idMovimientoAlmacen, sqlConn, sqlTrans);
                        //resOC = iOC.actualizarEstado(lstIDsOri, sqlConn, sqlTrans);
                        resFF = iFF.actualizarRegistrada(idFolioFiscal, sqlConn, sqlTrans);

                    }
                    else if (ma.mae.idMovimientoAlmacenTipo.Equals(Convert.ToInt32(EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada)))
                        resP = iP.actualizarEstado(lstIDsOri, idMovimientoAlmacen, sqlConn, sqlTrans);
                    else if (ma.mae.idMovimientoAlmacenTipo.Equals(Convert.ToInt32(EsquemaMovimientosAlmacen.DevolucionProveedor)) || ma.mae.idMovimientoAlmacenTipo.Equals(Convert.ToInt32(EsquemaMovimientosAlmacen.DevolucionCliente)))
                    {
                        //Lista para fecha devolución
                        List<ArticuloPorMovimiento> lstArtMov = new List<ArticuloPorMovimiento>();
                        foreach (MovimientoAlmacenDetalle detalle in ma.mad)
                            lstArtMov.Add(new ArticuloPorMovimiento(detalle.idMovimientoAlmacenDetalle, detalle.idArticulo));
                        resFechasDev = iMAD.actualizarFechaDevoluciones(lstArtMov, sqlConn, sqlTrans);
                        resDev = iMAE.actualizaDevuelto(lstOrigenes, sqlConn, sqlTrans);
                    }
                    if (resE.isSuccess() && resAE.isSuccess() && resD.isSuccess() && resA.isSuccess() && resOCD.isSuccess() && resOC.isSuccess() && resP.isSuccess()  && actualizoFolio && residCompraOrdenes.isSuccess())
                    {
                        if (ma.mae.idMovimientoAlmacenTipo.Equals(Convert.ToInt32(EsquemaMovimientosAlmacen.Compra)))
                        {
                            if (resAPC.isSuccess())
                            {
                                sqlTrans.Commit();



                                using (SqlConnection sqlConn2 = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
                                {

                                    sqlConn2.Open();
                                    SqlTransaction sqlTrans2 = sqlConn.BeginTransaction();
                                    try
                                    {
                                        Result<bool> resOC2 = new Result<bool>(true, null);
                                        resOC2 = iOC.actualizarEstado(lstIDsOri, sqlConn, sqlTrans);

                                        if (resOC.isSuccess())
                                        {
                                            if (ma.mae.idMovimientoAlmacenTipo.Equals(Convert.ToInt32(EsquemaMovimientosAlmacen.Compra)))
                                            {
                                                sqlTrans2.Commit();


                                            }
                                            else
                                            {
                                                sqlTrans2.Commit();

                                            }
                                        }
                                        else
                                        {
                                            sqlTrans2.Rollback();
                                            //return new Result<Tuple<int, string>>(null, new Error(Errores.SIN_GUARDAR, ""));
                                        }




                                    }
                                    catch (Exception e)
                                    {
                                        sqlTrans.Rollback();
                                        iLogger.LogException("Movimiento almacen: Guardar", e);
                                        return new Result<Tuple<int, string>>(null, new Error(e.Message, ""));
                                    }
                                }







                                return resE;

                            }
                            else {
                                sqlTrans.Rollback();
                                return new Result<Tuple<int, string>>(null, new Error(Errores.SIN_GUARDAR, ""));
                            }
                        }
                        else {
                            sqlTrans.Commit();
                            return resE;
                        }
                    }
                    else
                    {
                        sqlTrans.Rollback();
                        return new Result<Tuple<int, string>>(null, new Error(Errores.SIN_GUARDAR, ""));
                    }


                   

                }
                catch (Exception e)
                {
                    sqlTrans.Rollback();
                    iLogger.LogException("Movimiento almacen: Guardar", e);
                    return new Result<Tuple<int, string>>(null, new Error(e.Message, ""));
                }
            }


         


        }


        public Result<Tuple<int, string>> guardarPremovimiento(MovimientoAlmacen ma, List<ListaIDs> lstIDsArtsPre, List<ListaIDs> lstIDsOri, IMovimientoAlmacenEncabezado iMAE, IArticuloExistenciaABC iAE, IMovimientoAlmacenDetalle iMAD, IArticuloInfoGeneralABC iA, IOrdenCompraDetalle iOCD, IOrdenCompraABC iOC, IPretransferenciaABC iP, IFolioFiscal iFF, ICajaRepositorio iCaja, List<int> lstOrigenes, int idFolioFiscal, IArticuloProveedorABC iArticuloProveedor)
        {
            using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
            {
                sqlConn.Open();
                SqlTransaction sqlTrans = sqlConn.BeginTransaction();
                try
                {
                    int idMovimientoAlmacen = 0;
                    String folio = "";
                    Result<Tuple<int, string>> resE = iMAE.guardarPremovimiento(ma.mae, ma.mae.idMovimientoAlmacenTipo, ma.mae.idReferencia, sqlConn, sqlTrans);
                    Result<bool> residCompraOrdenes;
                    if (resE.isSuccess())
                    {
                        Tuple<int, string> tupla = resE.getResult();
                        idMovimientoAlmacen = tupla.Item1;
                        folio = tupla.Item2;
                    }
                    //Lista ID's para revisar si existe existencia
                    List<ListaIDsCantidad> lstIDsArtsCant = new List<ListaIDsCantidad>();
                    //Lista de articulos y proveedor para actualizar el costo de articulo_proveedor
                    List<ArticuloProveedorCosto> lstrticuloProveedorCosto = new List<ArticuloProveedorCosto>();
                    foreach (MovimientoAlmacenDetalle detalle in ma.mad)
                    {
                        lstIDsArtsCant.Add(new ListaIDsCantidad(detalle.idArticulo, detalle.cantidadExistencia));
                        lstrticuloProveedorCosto.Add(new ArticuloProveedorCosto(detalle.idArticulo, ma.mae.idProveedor, detalle.costoUnitario));
                    }

                    Result<bool> resAE = iAE.validarYAgregarExistencia(lstIDsArtsCant, ma.mae.idAlmacen, sqlConn, sqlTrans);
                    Result<bool> resD = iMAD.guardarPremovimiento(ma.mad, idMovimientoAlmacen, sqlConn, sqlTrans);
                    Result<bool> resAPC = null;
                    if (ma.mae.idMovimientoAlmacenTipo.Equals(Convert.ToInt32(EsquemaMovimientosAlmacen.Compra)))
                    {
                        resAPC = iArticuloProveedor.actualizarCostosPorCompra(lstrticuloProveedorCosto, sqlConn, sqlTrans);
                        residCompraOrdenes = iMAE.guardarIdCompraEnOrdenCompra(idMovimientoAlmacen, lstOrigenes, sqlConn, sqlTrans);
                    }
                    else
                    {
                        residCompraOrdenes = new Result<bool>(true, null);
                    }
                    Result<bool> resA = new Result<bool>(true, null);
                    Result<bool> resOCD = new Result<bool>(true, null);
                    Result<bool> resOC = new Result<bool>(true, null);
                    Result<bool> resFF = new Result<bool>(true, null);
                    Result<bool> resP = new Result<bool>(true, null);
                    Result<bool> resFechasDev = new Result<bool>(true, null);
                    Result<bool> resDev = new Result<bool>(true, null);
                    bool actualizoFolio = true;
                    Caja caja = Caja.crearCajaConFolio((EsquemaMovimientosAlmacen)ma.mae.idMovimientoAlmacenTipo, Sesion.usuario.idCaja, folio, ma.mae.totalNeto);
                    if (caja != null)
                    {
                        Result<int> resCaja = iCaja.actualizarFolio(caja, sqlConn, sqlTrans);
                        if (!resCaja.isSuccess())
                        {
                            actualizoFolio = false;
                        }
                    }

                    if (ma.mae.idMovimientoAlmacenTipo.Equals(Convert.ToInt32(EsquemaMovimientosAlmacen.Compra)))
                    {
                        //Lista ID's artículos de todo el grid
                        List<ListaIDs> lstIDsArtsGrid = new List<ListaIDs>();
                        foreach (MovimientoAlmacenDetalle detalle in ma.mad)
                            lstIDsArtsGrid.Add(new ListaIDs(detalle.idArticulo));
                        resA = iA.actualizarFechaUltimaCompra(lstIDsArtsGrid, sqlConn, sqlTrans);
                        resOCD = iOCD.actualizarIngresado(lstIDsArtsPre, idMovimientoAlmacen, sqlConn, sqlTrans);
                        resOC = iOC.actualizarEstado(lstIDsOri, sqlConn, sqlTrans);
                        resFF = iFF.actualizarRegistrada(idFolioFiscal, sqlConn, sqlTrans);
                    }
                    else if (ma.mae.idMovimientoAlmacenTipo.Equals(Convert.ToInt32(EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada)))
                        resP = iP.actualizarEstado(lstIDsOri, idMovimientoAlmacen, sqlConn, sqlTrans);
                    else if (ma.mae.idMovimientoAlmacenTipo.Equals(Convert.ToInt32(EsquemaMovimientosAlmacen.DevolucionProveedor)) || ma.mae.idMovimientoAlmacenTipo.Equals(Convert.ToInt32(EsquemaMovimientosAlmacen.DevolucionCliente)))
                    {
                        //Lista para fecha devolución
                        List<ArticuloPorMovimiento> lstArtMov = new List<ArticuloPorMovimiento>();
                        foreach (MovimientoAlmacenDetalle detalle in ma.mad)
                            lstArtMov.Add(new ArticuloPorMovimiento(detalle.idMovimientoAlmacenDetalle, detalle.idArticulo));
                        resFechasDev = iMAD.actualizarFechaDevoluciones(lstArtMov, sqlConn, sqlTrans);
                        resDev = iMAE.actualizaDevuelto(lstOrigenes, sqlConn, sqlTrans);
                    }
                    if (resE.isSuccess() && resAE.isSuccess() && resD.isSuccess() && resA.isSuccess() && resOCD.isSuccess() && resOC.isSuccess() && resP.isSuccess() && resFechasDev.isSuccess() && actualizoFolio && residCompraOrdenes.isSuccess())
                    {
                        if (ma.mae.idMovimientoAlmacenTipo.Equals(Convert.ToInt32(EsquemaMovimientosAlmacen.Compra)))
                        {
                            if (resAPC.isSuccess())
                            {
                                sqlTrans.Commit();
                                return resE;
                            }
                            else
                            {
                                sqlTrans.Rollback();
                                return new Result<Tuple<int, string>>(null, new Error(Errores.SIN_GUARDAR, ""));
                            }
                        }
                        else
                        {
                            sqlTrans.Commit();
                            return resE;
                        }
                    }
                    else
                    {
                        sqlTrans.Rollback();
                        return new Result<Tuple<int, string>>(null, new Error(Errores.SIN_GUARDAR, ""));
                    }
                }
                catch (Exception e)
                {
                    sqlTrans.Rollback();
                    iLogger.LogException("Movimiento almacen: Guardar", e);
                    return new Result<Tuple<int, string>>(null, new Error(e.Message, ""));
                }
            }
        }
        public Result<Tuple<int, string, List<Tuple<int, int>>>> guardarVenta(Core.Modelos.MovimientoAlmacen ma, IMovimientoAlmacenEncabezado iMAE, IMovimientoAlmacenDetalle iMAD, SqlConnection sqlConn, SqlTransaction sqlTrans)
        {
            try
            {
                int idMovimientoAlmacen = 0;
                //Guardar encabezado
                Result<Tuple<int, string>> resE = iMAE.guardar(ma.mae, ma.mae.idMovimientoAlmacenTipo, ma.mae.idReferencia, sqlConn, sqlTrans);
                if (resE.isSuccess())
                {
                    Tuple<int, string> tupla = resE.getResult();
                    //Obtener id del encabezado
                    idMovimientoAlmacen = tupla.Item1;
                }
                //Lista ID's para revisar si existe existencia
                List<ListaIDsCantidad> lstIDsArtsCant = new List<ListaIDsCantidad>();
                //Crear lista de artículo con su cantidad
                foreach (MovimientoAlmacenDetalleCombo detalle in ma.madc)
                    lstIDsArtsCant.Add(new ListaIDsCantidad(detalle.idArticulo, detalle.cantidadExistencia));
                //Guardar detalles
                Result<List<Tuple<int, int>>> resD = iMAD.guardarVentaPV(ma.madc, idMovimientoAlmacen, sqlConn, sqlTrans);
                if (resE.isSuccess() && resD.isSuccess())
                {
                    Tuple<int, string, List<Tuple<int, int>>> tupla = new Tuple<int, string, List<Tuple<int, int>>>(resE.getResult().Item1, resE.getResult().Item2, resD.getResult());
                    return new Result<Tuple<int, string, List<Tuple<int, int>>>>(tupla, null);
                }
                else
                    return new Result<Tuple<int, string, List<Tuple<int, int>>>>(null, new Error(Errores.SIN_GUARDAR, ""));
            }
            catch (Exception e)
            {
                iLogger.LogException("Movimiento almacen: Guardar venta", e);
                return new Result<Tuple<int, string, List<Tuple<int, int>>>>(null, new Error(e.Message, ""));
            }
        }
        public Result<Tuple<int, string>> guardarAuditoria(Core.Modelos.MovimientoAlmacen ma, IMovimientoAlmacenEncabezado iMAE, IMovimientoAlmacenDetalle iMAD)
        {
            Result<Tuple<int, string>> result = null;
            using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
            {
                sqlConn.Open();
                SqlTransaction sqlTrans = sqlConn.BeginTransaction();
                try
                {
                    int idMovimientoAlmacen = 0;
                    String folio = "";
                    Result<Tuple<int, string>> resE = iMAE.guardar(ma.mae, ma.mae.idMovimientoAlmacenTipo, ma.mae.idReferencia, sqlConn, sqlTrans);
                    if (resE.isSuccess())
                    {
                        Tuple<int, string> tupla = resE.getResult();
                        idMovimientoAlmacen = tupla.Item1;
                        folio = tupla.Item2;
                    }

                    Result<bool> resD = iMAD.guardar(ma.mad, idMovimientoAlmacen, sqlConn, sqlTrans);
                    
                    if (resE.isSuccess() && resD.isSuccess())
                    {
                        sqlTrans.Commit();
                        return resE;
                    }
                    else
                    {
                        sqlTrans.Rollback();
                        result = new Result<Tuple<int, string>>(null, new Error(Errores.SIN_GUARDAR, "guardarAuditoria"));
                    }
                }
                catch (Exception e)
                {
                    sqlTrans.Rollback();
                    iLogger.LogException("Movimiento almacen: Guardar Auditoría", e);
                    return new Result<Tuple<int, string>>(null, new Error(e.Message, "guardarAuditoria"));
                }
            }
            return result;
        }
    }
}
