using Core.Auxiliares;
using Core.Interfaces.Articulo;
using Core.Interfaces.Logger;
using Core.Interfaces.MovimientoAlmacen;
using Core.Interfaces.MovimientoCaja;
using Core.Interfaces.PuntoDeVenta;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Repositorio.PuntoDeVenta
{
    public class DAOVenta : IVenta
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        /// <summary>
        /// Se guardan todos los movimientos necesarios para la venta.
        /// </summary>
        /// <param name="lstMovsCaja"></param>
        /// <param name="lstArticulos"></param>
        /// <param name="lstPromosEntregar"></param>
        /// <param name="idAlmacen"></param>
        /// <param name="idCliente"></param>
        /// <param name="iGMC"></param>
        /// <param name="iRV"></param>
        /// <param name="iMA"></param>
        /// <param name="iMAE"></param>
        /// <param name="iMAD"></param>
        /// <param name="iAlmacen"></param>
        /// <returns></returns>
        public Result<string> guardarVenta(decimal subtotal, decimal descuento, decimal total, decimal totalIVA, decimal totalIEPS, List<Core.Modelos.MovimientoCaja> lstMovsCaja, List<ArticuloPuntoVenta> lstArticulos, List<Tuple<PromocionCompra, decimal>> lstPromosEntregar, int idAlmacen, int idCliente, List<ListaIDs> lstIDsTransacciones, IGuardarMovimientoCaja iGMC, IRecetaVenta iRV, IGuardarMovimientoAlmacen iMA, IMovimientoAlmacenEncabezado iMAE, IMovimientoAlmacenDetalle iMAD, IAlmacenABC iAlmacen, string observaciones)
        {
            SqlTransaction sqlTrans = null;
            using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
            {

                try
                {
                    sqlConn.Open();
                    sqlTrans = sqlConn.BeginTransaction();
                    //Crear movimientos almacén encabezado
                    MovimientoAlmacenEncabezado mae = new MovimientoAlmacenEncabezado((int)EsquemaMovimientosAlmacen.Venta, EsquemaMovimientosAlmacen.Venta.ToString(), Sesion.usuario.idSucursal, idAlmacen, Sesion.usuario.idCaja, "", observaciones, subtotal, descuento, total, Sesion.usuario.idUsuario, 1, "", "", "", "", 0, 0, 0, 0, idCliente, totalIVA, totalIEPS,0);
                    //Crear movimientos almacén detalle
                    List<MovimientoAlmacenDetalleCombo> lstMAD = new List<MovimientoAlmacenDetalleCombo>();
                    //Lista de ID's para actualizar campos venta
                    List<ListaIDs> lstIDsArticulos = new List<ListaIDs>();
                    int consec = 1;
                    foreach (ArticuloPuntoVenta artPV in lstArticulos)
                    {
                        //decimal precio = 0;

                        //if (artPV.tasaIEPS == 0 && artPV.tasaIVA == 0)
                        //{
                        //    precio = artPV.precioUnitarioUI;
                        //}
                        //else
                        //{
                        //    precio = artPV.precioUnitarioSinImpuestosVenta;
                        //}
                        MovimientoAlmacenDetalleCombo mad = null;
                        if (!artPV.cuota)
                         mad = new MovimientoAlmacenDetalleCombo(0, 0, artPV.idAlmacen, artPV.idArticulo, consec, artPV.cantidad, artPV.precioUnitarioSinImpuestosVenta, artPV.idUnidad, 0, artPV.importe, 0, 1, 0, 1, false, false, -artPV.cantidad, artPV.vendeSinExistencia, (artPV.precioUnitarioSinImpuestosVenta * artPV.cantidad), (artPV.cantidad * artPV.ivaCalculadoVenta), (artPV.cantidad * artPV.iepsCalculadoVenta),artPV.idCombo);
                        else
                            mad = new MovimientoAlmacenDetalleCombo(0, 0, artPV.idAlmacen, artPV.idArticulo, consec, artPV.cantidad, artPV.precioUnitarioSinImpuestosVenta, artPV.idUnidad, 0, artPV.importe, 0, 1, 0, 1, false, false, -artPV.cantidad, artPV.vendeSinExistencia, (artPV.precioUnitarioSinImpuestosVenta * artPV.cantidad), (artPV.cantidad * artPV.ivaCalculadoVenta),  artPV.iepsCalculadoVenta, artPV.idCombo);


                        lstMAD.Add(mad);
                        consec++;
                        //Agregar a la lista de ID's
                        lstIDsArticulos.Add(new ListaIDs(artPV.idArticulo));
                    }
                    //Crear lista de promociones a guardar
                    List<PromocionVenta> lstPromociones = new List<PromocionVenta>();
                    int idAlmacenSuper = 0;

                    if (Sesion.usuario.idSucursal == 3)
                    {
                        Result<Almacen> res = iAlmacen.consultarPorCaja(Sesion.usuario.idCaja);
                        if (res.isSuccess())
                        {
                            idAlmacenSuper = res.getResult().IdAlmacen == 1 ? 1 : res.getResult().IdAlmacen == 2 ? 1 : 5;
                        }
                    }
                    else if (Sesion.usuario.idTipoCaja == 6 || Sesion.usuario.idTipoCaja == 7)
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

                    //Result<Almacen> res = iAlmacen.consultarAlmacenSuperSucursal(Sesion.usuario.idSucursal);
                    //if (res.isSuccess())
                    //    idAlmacenSuper = res.getResult().IdAlmacen;
                    foreach (Tuple<PromocionCompra, decimal> promoEntregar in lstPromosEntregar)
                    {
                        decimal articuloPromoEntregados = promoEntregar.Item1.cantidad * promoEntregar.Item2;
                        MovimientoAlmacenDetalleCombo mad = new MovimientoAlmacenDetalleCombo(0, 0, idAlmacenSuper, promoEntregar.Item1.idArticulo, consec, articuloPromoEntregados, 0, promoEntregar.Item1.unidad, 0, 0, 0, 0, 0, 0, false, false, 0, false, 0, 0, 0,0);
                        lstMAD.Add(mad);
                        consec++;
                        lstPromociones.Add(new PromocionVenta(promoEntregar.Item1.idPromocion, promoEntregar.Item1.idArticulo, promoEntregar.Item1.cantidad, promoEntregar.Item2));
                    }
                    //Crear movimientos almacén para guardar movimiento almacén
                    MovimientoAlmacen ma = new MovimientoAlmacen(mae, lstMAD);
                    int idMovimientoAlmacen = 0;
                    string folio = "";
                    Result<Tuple<int, string, List<Tuple<int, int>>>> resMA = iMA.guardarVenta(ma, iMAE, iMAD, sqlConn, sqlTrans);



                    bool exitoso = true;
                    string error = "";

                    if (resMA.isSuccess())
                    {
                        //Obtener id del movimiento guardado
                        idMovimientoAlmacen = resMA.getResult().Item1;
                        //Obtener folio del movimiento guardado
                        folio = resMA.getResult().Item2;

                        //Guardar movimientos de caja
                        foreach (Core.Modelos.MovimientoCaja mC in lstMovsCaja)
                        {
                            mC.idVenta = idMovimientoAlmacen;
                            mC.folioVenta = folio;
                        }
                        Result<bool> resGMC = iGMC.guardarListaPV(lstMovsCaja, sqlConn, sqlTrans);

                        if (resGMC.isSuccess())
                        {

                            //Crear lista de recetas
                            ////////////List<RecetaVentaType> lstRecetas = new List<RecetaVentaType>();
                            ////////////foreach (Tuple<int, int> artMAD in resMA.getResult().Item3)
                            ////////////{
                            ////////////    ArticuloPuntoVenta artPV = lstArticulos.Find(x => x.idArticulo == artMAD.Item1);
                            ////////////    //Agregar a la lista de recetas
                            ////////////    lstRecetas.Add(new RecetaVentaType(Sesion.usuario.idSucursal, artMAD.Item2, idMovimientoAlmacen, artMAD.Item1, artPV.receta.folio, artPV.receta.cedulaProfesional, artPV.receta.observaciones, Sesion.usuario.idUsuario));
                            ////////////}
                            //////////////Guardar recetas
                            ////////////Result<bool> resRV = iRV.guardarRecetas(lstRecetas, sqlConn, sqlTrans);
                            //Obtener id's de cotización
                            List<int> lstArtsCotizacion = lstArticulos.Select(a => a.idCotizacion).Distinct().ToList();
                            List<ListaIDs> lstIDsCotizaciones = new List<ListaIDs>();
                            foreach (int idCotizacion in lstArtsCotizacion)
                            {
                                lstIDsCotizaciones.Add(new ListaIDs(idCotizacion));
                            }
                            //Actualizar campos venta
                            
                            Result<bool> resActualizar = actualizarCamposVenta(idMovimientoAlmacen, folio, lstIDsArticulos, lstIDsCotizaciones, idCliente,
                                lstIDsTransacciones, lstPromociones, sqlConn, sqlTrans);
                            if (!resActualizar.isSuccess())
                            {
                                exitoso = false;
                                error = "ERR: Guardar Movimiento Caja" +resActualizar.getError();
                            }

                        }
                        else
                        {
                            exitoso = false;
                            error = "ERR: Guardar Movimiento Caja" + resGMC.getError();
                        }

                    }
                    else
                    {
                        exitoso = false;
                        error = "ERR: Guardar Movimiento Almacen" + resMA.getError(); ;
                    }
                    //Si todo se guardo sin errores
                    if (resMA.isSuccess() && exitoso)
                    {
                        //Guardar cambios
                        sqlTrans.Commit();
                        return new Result<string>(folio, null);
                    }
                    //Si hubo algún error
                    else
                    {
                        //Eliminar cambios
                        sqlTrans.Rollback();
                        return new Result<string>(null, new Error(Errores.SIN_GUARDAR, "guardarVenta Controlada"+" "+error));
                    }
                }
                //Si hubo algún error
                catch (Exception e)
                {
                    //Eliminar cambios
                    if (sqlTrans != null)
                    {
                        sqlTrans.Rollback();
                        MessageBox.Show(e.Message + "Se hizo RollBack");
                    }
                    MessageBox.Show(e.Message);
                    iLogger.LogException("Venta: Guardar", e);
                    return new Result<string>(null, new Error(e.Message, "guardarVenta No controlada")); ;
                }
            }
        }


        public Result<decimal> guardarPagoCredito(List<Core.Modelos.MovimientoCaja> lstMovsCaja, IGuardarMovimientoCaja iGMC, int idCliente)
        {
            SqlTransaction sqlTrans = null;
            using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
            {

                try
                {
                    sqlConn.Open();
                    sqlTrans = sqlConn.BeginTransaction();
                    //Crear movimientos almacén encabezado
                    //MovimientoAlmacenEncabezado mae = new MovimientoAlmacenEncabezado((int)EsquemaMovimientosAlmacen.Venta, EsquemaMovimientosAlmacen.Venta.ToString(), Sesion.usuario.idSucursal, idAlmacen, Sesion.usuario.idCaja, "", observaciones, subtotal, descuento, total, Sesion.usuario.idUsuario, 1, "", "", "", "", 0, 0, 0, 0, idCliente, totalIVA, totalIEPS, 0);
                    ////Crear movimientos almacén detalle
                    //List<MovimientoAlmacenDetalle> lstMAD = new List<MovimientoAlmacenDetalle>();
                    ////Lista de ID's para actualizar campos venta
                    //List<ListaIDs> lstIDsArticulos = new List<ListaIDs>();
                    //int consec = 1;
                    //foreach (ArticuloPuntoVenta artPV in lstArticulos)
                    //{
                    //    //decimal precio = 0;

                    //    //if (artPV.tasaIEPS == 0 && artPV.tasaIVA == 0)
                    //    //{
                    //    //    precio = artPV.precioUnitarioUI;
                    //    //}
                    //    //else
                    //    //{
                    //    //    precio = artPV.precioUnitarioSinImpuestosVenta;
                    //    //}
                    //    MovimientoAlmacenDetalle mad = new MovimientoAlmacenDetalle(0, 0, artPV.idAlmacen, artPV.idArticulo, consec, artPV.cantidad, artPV.precioUnitarioSinImpuestosVenta, artPV.idUnidad, 0, artPV.importe, 0, 1, 0, 1, false, false, -artPV.cantidad, artPV.vendeSinExistencia, (artPV.precioUnitarioSinImpuestosVenta * artPV.cantidad), (artPV.cantidad * artPV.ivaCalculadoVenta), (artPV.cantidad * artPV.iepsCalculadoVenta));
                    //    lstMAD.Add(mad);
                    //    consec++;
                    //    //Agregar a la lista de ID's
                    //    lstIDsArticulos.Add(new ListaIDs(artPV.idArticulo));
                    //}
                    ////Crear lista de promociones a guardar
                    //List<PromocionVenta> lstPromociones = new List<PromocionVenta>();
                    //int idAlmacenSuper = 0;

                    //if (Sesion.usuario.idSucursal == 3)
                    //{
                    //    Result<Almacen> res = iAlmacen.consultarPorCaja(Sesion.usuario.idCaja);
                    //    if (res.isSuccess())
                    //    {
                    //        idAlmacenSuper = res.getResult().IdAlmacen == 1 ? 1 : res.getResult().IdAlmacen == 2 ? 1 : 5;
                    //    }
                    //}
                    //else if (Sesion.usuario.idTipoCaja == 6 || Sesion.usuario.idTipoCaja == 7)
                    //{
                    //    idAlmacenSuper = 4;
                    //}
                    //else
                    //{
                    //    Result<Almacen> res = iAlmacen.consultarAlmacenSuperSucursal(Sesion.usuario.idSucursal);

                    //    if (res.isSuccess())
                    //    {
                    //        idAlmacenSuper = res.getResult().IdAlmacen;
                    //    }
                    //}

                    ////Result<Almacen> res = iAlmacen.consultarAlmacenSuperSucursal(Sesion.usuario.idSucursal);
                    ////if (res.isSuccess())
                    ////    idAlmacenSuper = res.getResult().IdAlmacen;
                    //foreach (Tuple<PromocionCompra, int> promoEntregar in lstPromosEntregar)
                    //{
                    //    decimal articuloPromoEntregados = promoEntregar.Item1.cantidad * promoEntregar.Item2;
                    //    MovimientoAlmacenDetalle mad = new MovimientoAlmacenDetalle(0, 0, idAlmacenSuper, promoEntregar.Item1.idArticulo, consec, articuloPromoEntregados, 0, promoEntregar.Item1.unidad, 0, 0, 0, 0, 0, 0, false, false, 0, false, 0, 0, 0);
                    //    lstMAD.Add(mad);
                    //    consec++;
                    //    lstPromociones.Add(new PromocionVenta(promoEntregar.Item1.idPromocion, promoEntregar.Item1.idArticulo, promoEntregar.Item1.cantidad, promoEntregar.Item2));
                    //}
                    ////Crear movimientos almacén para guardar movimiento almacén
                    //MovimientoAlmacen ma = new MovimientoAlmacen(mae, lstMAD);
                    //int idMovimientoAlmacen = 0;
                    //string folio = "";
                    //Result<Tuple<int, string, List<Tuple<int, int>>>> resMA = iMA.guardarVenta(ma, iMAE, iMAD, sqlConn, sqlTrans);



                    bool exitoso = true;
                    string error = "";

                    decimal result = 0;


                        ////Obtener id del movimiento guardado
                        //idMovimientoAlmacen = resMA.getResult().Item1;
                        ////Obtener folio del movimiento guardado
                        //folio = resMA.getResult().Item2;

                    ////Guardar movimientos de caja
                    //foreach (Core.Modelos.MovimientoCaja mC in lstMovsCaja)
                    //{
                    //    mC.idVenta = idMovimientoAlmacen;
                    //    mC.folioVenta = folio;
                    //}
                    Result<string> resGMC = iGMC.guardarListaCredito(lstMovsCaja, sqlConn, sqlTrans);


                    decimal monto = 0;

                    foreach (MovimientoCaja item in lstMovsCaja)
                    {


                        //if (item.idMovimientoCajaConcepto == 52)
                        //{
                            monto = monto + item.importeTotal;
                        //}



                    }

                        if (resGMC.isSuccess())
                        {


                        

                        string[] res = resGMC.getResult().Split('|');

                        foreach (string s in res)
                        {

                            if (!s.Equals(""))
                            {
                                int idMovCaja = Convert.ToInt32(s.Replace("|", ""));

                                Result<decimal> resGC = iGMC.guardarCreditoPago(idCliente, idMovCaja,monto, sqlConn, sqlTrans);

                                if (resGMC.isSuccess())
                                {
                                    result = resGC.getResult();
                                }
                                else
                                {
                                    exitoso = false;
                                    error = "ERR: Guardar Movimiento Caja" + resGMC.getError();
                                }
                            }

                        }

                    }



                       

                    
                    //Si todo se guardo sin errores
                    if ( exitoso)
                    {
                        //Guardar cambios
                        sqlTrans.Commit();
                        return new Result<decimal>(result, null);
                    }
                    //Si hubo algún error
                    else
                    {
                        //Eliminar cambios
                        sqlTrans.Rollback();
                        return new Result<decimal>(0, new Error(Errores.SIN_GUARDAR, "guardarVenta Controlada" + " " + error));
                    }
                }
                //Si hubo algún error
                catch (Exception e)
                {
                    //Eliminar cambios
                    if (sqlTrans != null) sqlTrans.Rollback();
                    iLogger.LogException("Venta: Guardar", e);
                    return new Result<decimal>(0, new Error(e.Message, "guardarVenta No controlada")); ;
                }
            }
        }


        /// <summary>
        /// Se actualizan los diferentes campos de diferentes tablas que afecta una venta.
        /// </summary>
        /// <param name="idMovimientoAlamcen"></param>
        /// <param name="lstIDsArticulos"></param>
        /// <param name="lstIDsCotizacion"></param>
        /// <param name="idCliente"></param>
        /// <param name="lstPromociones"></param>
        /// <param name="sqlConn"></param>
        /// <param name="sqlTrans"></param>
        /// <returns></returns>
        private Result<bool> actualizarCamposVenta(int idMovimientoAlamcen, string folioVenta, List<ListaIDs> lstIDsArticulos, List<ListaIDs> lstIDsCotizacion, int idCliente, List<ListaIDs> lstIDsTransacciones, List<PromocionVenta> lstPromociones, SqlConnection sqlConn, SqlTransaction sqlTrans)
        {
            DataTable tablaArticulos = CollectionHelper.ConvertTo<ListaIDs>(lstIDsArticulos);
            DataTable tablaCotizaciones = CollectionHelper.ConvertTo<ListaIDs>(lstIDsCotizacion);
            DataTable tablaPromociones = CollectionHelper.ConvertTo<PromocionVenta>(lstPromociones);
            DataTable tablaTransacciones = CollectionHelper.ConvertTo<ListaIDs>(lstIDsTransacciones);
            try
            {
                using (SqlCommand sqlCmd = new SqlCommand("spActualizarCamposVenta", sqlConn, sqlTrans))
                {
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@idMovimientoAlmacen", idMovimientoAlamcen);
                    sqlCmd.Parameters.AddWithValue("@idCaja", Sesion.usuario.idCaja);
                    sqlCmd.Parameters.AddWithValue("@tablaArticulos", tablaArticulos);
                    sqlCmd.Parameters.AddWithValue("@tablaCotizaciones", tablaCotizaciones);
                    sqlCmd.Parameters.AddWithValue("@idCliente", idCliente);
                    sqlCmd.Parameters.AddWithValue("@tablaPromociones", tablaPromociones);
                    sqlCmd.Parameters.AddWithValue("@folioVenta", folioVenta);
                    sqlCmd.Parameters.AddWithValue("@tablaTransacciones", tablaTransacciones);

                    int filasAfectadas = sqlCmd.ExecuteNonQuery();
                    if (filasAfectadas != -1)
                        return new Result<bool>(true, null);
                    else
                        return new Result<bool>(false, new Error(Errores.SIN_ACTUALIZAR, "actualizarCamposVenta"));
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Venta: Actualizar", e);
                return new Result<bool>(false, new Error(e.Message, "actualizarCamposVenta"));
            }
        }






        public Result<bool> guardarTicketLocalBD(int idCliente,string numeroTicket, string claveSucursal, string region, int saldo,int oportunidades, decimal monto, DateTime fecha,string telefono,int idUsuario,int esRegistrado, SqlConnection sqlConn, SqlTransaction sqlTrans)
        {
            try
            {
                using (SqlCommand sqlCmd = new SqlCommand("spGuardaTicketRegistro", sqlConn, sqlTrans))
                {




                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@idCliente", idCliente);
                    sqlCmd.Parameters.AddWithValue("@numeroTicket", numeroTicket);
                    sqlCmd.Parameters.AddWithValue("@claveSucursal", claveSucursal);
                    sqlCmd.Parameters.AddWithValue("@region", region);
                    sqlCmd.Parameters.AddWithValue("@saldo", saldo);
                    sqlCmd.Parameters.AddWithValue("@oportunidades", oportunidades);
                    
                    sqlCmd.Parameters.AddWithValue("@monto", monto);
                    sqlCmd.Parameters.AddWithValue("@fecha", fecha);
                    sqlCmd.Parameters.AddWithValue("@telefono", telefono);
                    sqlCmd.Parameters.AddWithValue("@idUsuario", idUsuario);
                    sqlCmd.Parameters.AddWithValue("@estaRegistrado", esRegistrado);

                    using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
                    {
                        if (sqlDR.Read())
                        {
                            int count = sqlDR.GetInt32(sqlDR.GetOrdinal("contador"));
                            bool guardoRegistro = count > 0 ? true : false;
                            return new Result<bool>(guardoRegistro, null);
                        }
                        else
                        {
                            return new Result<bool>(false, new Error(Errores.SIN_GUARDAR, ""));
                            //return new Result<Tuple<int, string>>(null, new Error(Errores.SIN_GUARDAR, ""));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Guardar ticket sin venta", ex);
                return new Result<bool>(false, new Error(ex.Message, ""));

            }
        }

        bool IVenta.guardarTicketLocal(int idCliente,string sFolioVenta, string cveSucursal, string region, int saldo,int totalIntentos,decimal totalConcurso, DateTime fechaTicket,string Telefono,int idUsuario,int esRegistrado)
        {
            SqlTransaction sqlTrans = null;

            bool resp = false;
            using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
            {

                try
                {
                    sqlConn.Open();
                    sqlTrans = sqlConn.BeginTransaction();

                    Result<bool> resG = guardarTicketLocalBD(idCliente,sFolioVenta, cveSucursal, region, saldo, totalIntentos,totalConcurso, fechaTicket,Telefono,idUsuario,esRegistrado, sqlConn, sqlTrans);

                    if (!resG.isSuccess())
                    {
                        resp = false;
                        sqlTrans.Rollback();
                    }

                    else
                    {
                        sqlTrans.Commit();
                        resp = true;
                    }

                }

                catch (Exception ex)
                {
                    return resp;
                    
                }

            }

            return resp;



        }



        public void actualizarTiempoVenta(string folio, int segundos)
        {
            try
            {
                SqlTransaction sqlTrans = null;

                using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
                {

                    try
                    {
                        sqlConn.Open();
                        sqlTrans = sqlConn.BeginTransaction();




                        using (SqlCommand sqlCmd = new SqlCommand("update movimiento_almacen set tiempo_espera=" + segundos + " where folio='" + folio+"'", sqlConn, sqlTrans))
                        {




                            sqlCmd.CommandType = CommandType.Text;


                            using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
                            {

                            }

                            sqlTrans.Commit();
                        }

                        sqlConn.Close();

                    }

                    catch (Exception ex)
                    {
                        string error = ex.Message;

                    }

                }





            }
            catch (Exception ex)
            {


            }
        }


        

             public void ActualizarEstatusVenta(string folio)
        {
            try
            {
                SqlTransaction sqlTrans = null;

                using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
                {

                    try
                    {
                        sqlConn.Open();
                        sqlTrans = sqlConn.BeginTransaction();




                        using (SqlCommand sqlCmd = new SqlCommand("update movimiento_almacen set enviadoCRM=1 where folio='" + folio + "'", sqlConn, sqlTrans))
                        {




                            sqlCmd.CommandType = CommandType.Text;


                            using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
                            {

                            }

                            sqlTrans.Commit();
                        }

                        sqlConn.Close();

                    }

                    catch (Exception ex)
                    {
                        string error = ex.Message;

                    }

                }





            }
            catch (Exception ex)
            {


            }
        }

        public void actualizarClienteSucursal(string folio, int idCliente)
        {
            try
            {
                SqlTransaction sqlTrans = null;

                using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
                {

                    try
                    {
                        sqlConn.Open();
                        sqlTrans = sqlConn.BeginTransaction();




                        using (SqlCommand sqlCmd = new SqlCommand("update movimiento_almacen set idClienteCRM=" + idCliente + " where folio='" + folio + "'", sqlConn, sqlTrans))
                        {




                            sqlCmd.CommandType = CommandType.Text;


                            using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
                            {

                            }

                            sqlTrans.Commit();
                        }

                        sqlConn.Close();

                    }

                    catch (Exception ex)
                    {
                        string error = ex.Message;

                    }

                }





            }
            catch (Exception ex)
            {


            }
        }

        public void actualizarCantidadOfertas(string folio)
        {
            try
            {
                SqlTransaction sqlTrans = null;

                using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
                {

                    try
                    {
                        sqlConn.Open();
                        sqlTrans = sqlConn.BeginTransaction();




                        using (SqlCommand sqlCmd = new SqlCommand("update movimiento_almacen_detalle set usadoOferta=cantidad where id_movimiento_almacen=(select id_movimiento_almacen from movimiento_almacen where folio='" + folio + "')", sqlConn, sqlTrans))
                        {




                            sqlCmd.CommandType = CommandType.Text;


                            using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
                            {

                            }

                            sqlTrans.Commit();
                        }

                        sqlConn.Close();

                    }

                    catch (Exception ex)
                    {
                        string error = ex.Message;

                    }

                }





            }
            catch (Exception ex)
            {


            }
        }


        public Result<int> guardarCredito(string folioVenta)
        {
            Result<int> result = null;
            DbParameterDefinition[] dbParametros = {

                                                       new DbParameterDefinition(DbType.String, "@folioVenta", folioVenta)
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spGuardarCredito", dbParametros))
                    {
                        if (reader.Read())
                        {
                            int _idCredito;
                            int ordIdCaja = reader.GetOrdinal("id_credito");
                            _idCredito = reader.GetInt32(ordIdCaja);
                            result = new Result<int>(_idCredito, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Caja: Guardar", ex);
                result = new Result<int>(0, new Error(ex.Message, "Caja"));
            }
            return result;
        }
        //ConsultarMontoCredito

        public Result<decimal> ConsultarMontoCredito(int idCliente)
        {
            Result<decimal> result = null;
            DbParameterDefinition[] dbParametros = {

                                                       new DbParameterDefinition(DbType.Int32, "@idCliente", idCliente)
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultarMontoCredito", dbParametros))
                    {
                        if (reader.Read())
                        {
                            decimal _nontoCredito;
                            int ordIdCaja = reader.GetOrdinal("montoCredito");
                            _nontoCredito = reader.GetDecimal(ordIdCaja);
                            result = new Result<decimal>(_nontoCredito, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Caja: Guardar", ex);
                result = new Result<decimal>(0, new Error(ex.Message, "Caja"));
            }
            return result;
        }



        public Result<decimal> guardarDevolucionCredito(int id_movimiento_almacen)
        {

            Result<decimal> result = null;
            DbParameterDefinition[] dbParametros = {

                                                       new DbParameterDefinition(DbType.String, "@idMovimiento", id_movimiento_almacen)
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spActualizarDevolucionCredito", dbParametros))
                    {
                        if (reader.Read())
                        {
                            decimal _idCredito;
                            int ordIdCaja = reader.GetOrdinal("monto");
                            _idCredito = reader.GetDecimal(ordIdCaja);
                            result = new Result<decimal>(_idCredito, null);
                        }

                        else
                        {
                            result = new Result<decimal>(0, null);
                        }
                    }
                }

                return result;

               
            }
            catch (Exception ex)
            {
                iLogger.LogException("Caja: Guardar", ex);
                return new Result<decimal>(-1, new Error(ex.Message, "Caja"));
            }


            //try
            //{
            //    Result<decimal> res=null; ;

            //    SqlTransaction sqlTrans = null;


            //    using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
            //    {


            //        try
            //        {
            //            sqlConn.Open();
            //            sqlTrans = sqlConn.BeginTransaction();
            //            using (SqlCommand sqlCmd = new SqlCommand("spActualizarDevolucionCredito", sqlConn, sqlTrans))
            //            {




            //                sqlCmd.CommandType = CommandType.StoredProcedure;
            //                sqlCmd.Parameters.AddWithValue("@idMovimiento", id_movimiento_almacen);


            //                using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
            //                {
            //                    if (sqlDR.Read())
            //                    {
            //                        decimal count = sqlDR.GetDecimal(sqlDR.GetOrdinal("monto"));
            //                        //bool guardoRegistro = count > 0 ? true : false;

            //                        sqlTrans.Commit();
            //                        res= new Result<decimal>(count, null);

            //                    }
            //                    else
            //                    {
            //                        sqlTrans.Rollback();
            //                        res= new Result<decimal>(0, new Error(Errores.SIN_GUARDAR, ""));
            //                        //return new Result<Tuple<int, string>>(null, new Error(Errores.SIN_GUARDAR, ""));
            //                    }
            //                }


            //            }

            //            sqlConn.Close();

            //            return res;
            //        }
            //        catch (Exception ex)
            //        {
            //            sqlConn.Close();
            //            return new Result<decimal>(0, new Error(Errores.SIN_GUARDAR, ""));
            //        }
            //    }
            //}
            //catch (Exception a){
            //    return new Result<decimal>(0, new Error(Errores.SIN_GUARDAR, ""));
            //}
        }



    }
}
