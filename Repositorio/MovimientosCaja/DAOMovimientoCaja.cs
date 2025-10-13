using Core.Auxiliares;
using Core.Interfaces.Logger;
using Core.Interfaces.MovimientoCaja;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Repositorio.MovimientosCaja
{
    public class DAOMovimientoCaja : IGuardarMovimientoCaja
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        SqlConnection sqlConn;
        SqlTransaction sqlTrans;
        Result<Tuple<int, string>> res;
        Result<int> resInt       = new Result<int>(0, null);
        Result<int> resManiobra = new Result<int>(0, null);
        Result<int> resDesglose  = new Result<int>(0, null);
        Result<int> resFolioCaja = new Result<int>(0, null);
        Result<decimal> resDecimal = new Result<decimal>(0, null);
        Result<string> resString = new Result<string>("", null);
        //MovimientoDesgloce movDesglose;

        public Result<Tuple<int, string>> guardar(Core.Modelos.MovimientoCaja _movCaja, List<Core.Modelos.MovimientoDesgloce> _lMovDesglose, ICajaRepositorio iCaja, SqlConnection _sqlConn, SqlTransaction _sqlTrans)
        {
            if (_sqlConn == null)
            {
                sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion());
                sqlConn.Open();
                sqlTrans = sqlConn.BeginTransaction();
            }
            else
            {
                sqlConn  = _sqlConn;
                sqlTrans = _sqlTrans;
            }
            
            try
            {
                using (SqlCommand sqlCmd = new SqlCommand("spGuardarMovimientoCaja", sqlConn, sqlTrans))
                {
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@idSucursal", _movCaja.idSucursal);
                    sqlCmd.Parameters.AddWithValue("@idCaja", _movCaja.idCaja);
                    sqlCmd.Parameters.AddWithValue("@idFormaPago", _movCaja.idFormaPago);
                    sqlCmd.Parameters.AddWithValue("@idMovCajaT", _movCaja.idMovimientoCajaTipo);
                    sqlCmd.Parameters.AddWithValue("@idMovCajaC", _movCaja.idMovimientoCajaConcepto);
                    sqlCmd.Parameters.AddWithValue("@importeTotal", _movCaja.importeTotal);
                    sqlCmd.Parameters.AddWithValue("@dotacionInicial", _movCaja.dotacionInicial);
                    sqlCmd.Parameters.AddWithValue("@folio", _movCaja.folio);
                    sqlCmd.Parameters.AddWithValue("@idUsuLogueado", _movCaja.idUsuarioLogueado);
                    sqlCmd.Parameters.AddWithValue("@idUsuAutorizo", _movCaja.idUsuarioAutorizo);
                    sqlCmd.Parameters.AddWithValue("@observaciones", _movCaja.observaciones);
                    sqlCmd.Parameters.AddWithValue("@referencia", _movCaja.referencia != null ? _movCaja.referencia : "");

                    using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
                    {
                        if (sqlDR.Read())
                        {
                            string FMovimientoCaja   = Convert.ToString(sqlDR.GetValue(sqlDR.GetOrdinal("FolioMovimientoCaja")));
                            int idMovimientoCaja     = sqlDR.GetInt32(sqlDR.GetOrdinal("idMovimientoCaja"));
                            Tuple<int, string> tupla = new Tuple<int, string>(idMovimientoCaja, FMovimientoCaja);
                            res                      = new Result<Tuple<int, string>>(tupla, null);
                        }
                        else
                        {
                            Tuple<int, string> tupla = new Tuple<int, string>(0, "");
                            res                      = new Result<Tuple<int, string>>(tupla, new Error(Errores.SIN_GUARDAR, ""));
                        }
                    }

                    if(Convert.ToInt32(res.getResult().Item1) != 0)
                    {
                        Caja caja = Caja.crearCajaConFolio((EsquemaMovimientoCajaTipo)_movCaja.idMovimientoCajaTipo,Sesion.usuario.idCaja,res.getResult().Item2);

                        if (caja != null)
                        {
                            resFolioCaja = iCaja.actualizarFolio(caja, sqlConn, sqlTrans);
                        }
                        
                        if (_lMovDesglose != null)
                        {
                            foreach (MovimientoDesgloce md in _lMovDesglose)
                            {
                                guardarDesglose(Convert.ToInt32(res.getResult().Item1), md, sqlConn, sqlTrans);

                                if (!resDesglose.isSuccess())
                                {
                                    break;
                                }
                            }
                        }
                    }
                }

                if (res.isSuccess() && resDesglose.isSuccess() && resFolioCaja.isSuccess())
                {
                    if (_sqlConn == null)
                    {
                        sqlTrans.Commit();
                    }

                    return res;
                }

                else
                {
                    if (_sqlConn == null)
                    {
                        sqlTrans.Rollback();
                    }
                        
                    Tuple<int, string> tupla = new Tuple<int, string>(0, "");

                    return new Result<Tuple<int, string>>(tupla, new Error(Errores.SIN_GUARDAR, ""));
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Movimiento Caja: Guardar", e);

                if (_sqlConn == null)
                {
                    sqlTrans.Rollback();
                }
                    
                Tuple<int, string> tupla = new Tuple<int, string>(0, "");

                return new Result<Tuple<int, string>>(tupla, new Error(e.Message, ""));
            }
        }

        public Result<Tuple<int, string>> guardarGasto(Core.Modelos.MovimientoCaja _movCaja, List<Core.Modelos.MovimientoDesgloce> _lMovDesglose, ICajaRepositorio iCaja, SqlConnection _sqlConn, SqlTransaction _sqlTrans)
        {
            if (_sqlConn == null)
            {
                sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion());
                sqlConn.Open();
                sqlTrans = sqlConn.BeginTransaction();
            }
            else
            {
                sqlConn = _sqlConn;
                sqlTrans = _sqlTrans;
            }

            try
            {
                using (SqlCommand sqlCmd = new SqlCommand("spGuardarMovimientoCajaGasto2", sqlConn, sqlTrans))
                {
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@idSucursal", _movCaja.idSucursal);
                    sqlCmd.Parameters.AddWithValue("@idCaja", _movCaja.idCaja);
                    sqlCmd.Parameters.AddWithValue("@idFormaPago", _movCaja.idFormaPago);
                    sqlCmd.Parameters.AddWithValue("@idMovCajaT", _movCaja.idMovimientoCajaTipo);
                    sqlCmd.Parameters.AddWithValue("@idMovCajaC", _movCaja.idMovimientoCajaConcepto);
                    sqlCmd.Parameters.AddWithValue("@importeTotal", _movCaja.importeTotal);
                    sqlCmd.Parameters.AddWithValue("@dotacionInicial", _movCaja.dotacionInicial);
                    sqlCmd.Parameters.AddWithValue("@codigoAutorizacion", _movCaja.codigoAutorizacion);
                    sqlCmd.Parameters.AddWithValue("@folio", _movCaja.folio);
                    sqlCmd.Parameters.AddWithValue("@idUsuLogueado", _movCaja.idUsuarioLogueado);
                    sqlCmd.Parameters.AddWithValue("@idUsuAutorizo", _movCaja.idUsuarioAutorizo);
                    sqlCmd.Parameters.AddWithValue("@observaciones", _movCaja.observaciones);
                    sqlCmd.Parameters.AddWithValue("@referencia", _movCaja.referencia != null ? _movCaja.referencia : "");
                    sqlCmd.Parameters.AddWithValue("@corporativo", _movCaja.corporativo);
                    sqlCmd.Parameters.AddWithValue("@deducible", _movCaja.deducible);

                    using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
                    {
                        if (sqlDR.Read())
                        {
                            string FMovimientoCaja = Convert.ToString(sqlDR.GetValue(sqlDR.GetOrdinal("FolioMovimientoCaja")));
                            int idMovimientoCaja = sqlDR.GetInt32(sqlDR.GetOrdinal("idMovimientoCaja"));
                            Tuple<int, string> tupla = new Tuple<int, string>(idMovimientoCaja, FMovimientoCaja);
                            res = new Result<Tuple<int, string>>(tupla, null);
                        }
                        else
                        {
                            Tuple<int, string> tupla = new Tuple<int, string>(0, "");
                            res = new Result<Tuple<int, string>>(tupla, new Error(Errores.SIN_GUARDAR, ""));
                        }
                    }

                    if (Convert.ToInt32(res.getResult().Item1) != 0)
                    {
                        Caja caja = Caja.crearCajaConFolio((EsquemaMovimientoCajaTipo)_movCaja.idMovimientoCajaTipo, Sesion.usuario.idCaja, res.getResult().Item2);

                        if (caja != null)
                        {
                            resFolioCaja = iCaja.actualizarFolio(caja, sqlConn, sqlTrans);
                        }

                        if (_lMovDesglose != null)
                        {
                            foreach (MovimientoDesgloce md in _lMovDesglose)
                            {
                                guardarDesglose(Convert.ToInt32(res.getResult().Item1), md, sqlConn, sqlTrans);

                                if (!resDesglose.isSuccess())
                                {
                                    break;
                                }
                            }
                        }
                    }
                }

                if (res.isSuccess() && resDesglose.isSuccess() && resFolioCaja.isSuccess())
                {
                    if (_sqlConn == null)
                    {
                        sqlTrans.Commit();
                    }

                    return res;
                }

                else
                {
                    if (_sqlConn == null)
                    {
                        sqlTrans.Rollback();
                    }

                    Tuple<int, string> tupla = new Tuple<int, string>(0, "");

                    return new Result<Tuple<int, string>>(tupla, new Error(Errores.SIN_GUARDAR, ""));
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Movimiento Caja: Guardar", e);

                if (_sqlConn == null)
                {
                    sqlTrans.Rollback();
                }

                Tuple<int, string> tupla = new Tuple<int, string>(0, "");

                return new Result<Tuple<int, string>>(tupla, new Error(e.Message, ""));
            }
        }

        private Result<int> guardarDesglose(int idMovimientoCaja, MovimientoDesgloce _movDesgloce, SqlConnection sqlConn, SqlTransaction sqlTrans)
        {
            try
            {
                using (SqlCommand sqlCmd = new SqlCommand("spGuardarMovimientoDesglose", sqlConn, sqlTrans))
                {
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@idDenominacion", _movDesgloce.idDenominacion);
                    sqlCmd.Parameters.AddWithValue("@cantidad", _movDesgloce.cantidad);
                    sqlCmd.Parameters.AddWithValue("@idMovimientoCaja", idMovimientoCaja);

                    using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
                    {
                        if (sqlDR.Read())
                        {
                            int idMovimientoDesglose = sqlDR.GetInt32(sqlDR.GetOrdinal("idMovimientoDesglose"));
                            resDesglose              = new Result<int>(idMovimientoDesglose, null);
                        }
                        else
                        {
                            resDesglose = new Result<int>(0, new Error(Errores.SIN_GUARDAR, ""));
                        }
                    }
                }

                if (res.isSuccess())
                {
                    return resDesglose;
                }

                else
                {
                    sqlTrans.Rollback();
                    return new Result<int>(0, new Error(Errores.SIN_GUARDAR, ""));
                }
                
            }
            catch (Exception e)
            {
                sqlTrans.Rollback();
                iLogger.LogException("Movimiento Caja: Guardar desgloce", e);
                return new Result<int>(-1, new Error(Errores.SIN_GUARDAR, ""));
            }
        }

        public Result<int> habilitarCaja(int idCaja)
        {
            Result<int> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spHabilitaCaja", new DbParameterDefinition(DbType.String, "@idCaja", idCaja)))
                    {
                        if (reader.Read())
                        {
                            int idCajaH = reader.GetOrdinal("id_Caja");
                            result      = new Result<int>(idCajaH, null);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                iLogger.LogException("Movimiento Caja: Habilitar caga", ex);
                result = new Result<int>(0, new Error(ex.Message, "Habilitacion Caja"));
            }
            return result;
        }


        public Result<int> consolida(int idCaja)
        {
            Result<int> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spconsolidaHabilitar"))
                    {
                        if (reader.Read())
                        {
                            int idCajaH = Convert.ToInt32(reader[0].ToString());
                            result = new Result<int>(idCajaH, null);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                iLogger.LogException("Movimiento Caja: Habilitar caga", ex);
                result = new Result<int>(0, new Error(ex.Message, "Habilitacion Caja"));
            }
            return result;
        }

        public Result<int> guardarArqueo(Arqueo _arqueo, List<ArqueoDesgloce> _lArqueoDesglose, SqlConnection _sqlConn, SqlTransaction _sqlTrans)
        {
            if (_sqlConn == null)
            {
                sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion());
                sqlConn.Open();
                sqlTrans = sqlConn.BeginTransaction();
            }
            else
            {
                sqlConn = _sqlConn;
                sqlTrans = _sqlTrans;
            }

            try
            {
                using (SqlCommand sqlCmd = new SqlCommand("spGuardarMovimientoArqueo", sqlConn, sqlTrans))
                {
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@idSucursal", _arqueo.idSucursal);
                    sqlCmd.Parameters.AddWithValue("@idCaja", _arqueo.idCaja);
                    sqlCmd.Parameters.AddWithValue("@montoSistema", _arqueo.montoSistema);
                    sqlCmd.Parameters.AddWithValue("@montoReal", _arqueo.montoReal);
                    sqlCmd.Parameters.AddWithValue("@idUsuLogueado", _arqueo.idUsuarioLogueado);
                    sqlCmd.Parameters.AddWithValue("@idUsuAutorizo", _arqueo.idUsuarioAutorizo);

                    using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
                    {
                        if (sqlDR.Read())
                        {
                            int idMovimientoCaja = sqlDR.GetInt32(sqlDR.GetOrdinal("idArqueo"));
                            resInt               = new Result<int>(idMovimientoCaja, null);
                        }
                        else
                        {
                            resInt = new Result<int>(0, new Error(Errores.SIN_GUARDAR, "Arqueo"));
                        }
                    }

                    if (Convert.ToInt32(resInt.getResult()) != 0)
                    {
                        if (_lArqueoDesglose != null)
                        {
                            foreach (ArqueoDesgloce md in _lArqueoDesglose)
                            {
                                guardarArqueoDesglose(Convert.ToInt32(resInt.getResult()), md, sqlConn, sqlTrans);

                                if (!resDesglose.isSuccess())
                                {
                                    break;
                                }
                            }
                        }
                    }
                }

                if (resInt.isSuccess() && resDesglose.isSuccess())
                {
                    sqlTrans.Commit();
                    return resInt;
                }

                else
                {
                    sqlTrans.Rollback();
                    resInt = new Result<int>(0, new Error(Errores.SIN_GUARDAR, "Arqueo"));
                    return resInt;
                }

            }
            catch (Exception e)
            {
                sqlTrans.Rollback();
                iLogger.LogException("Movimiento Caja: Guardar Arqueo", e);
                resInt = new Result<int>(0, new Error(e.Message, "Arqueo"));
                return resInt;
            }
        }

        private Result<int> guardarArqueoDesglose(int idMovimientoArqueo, ArqueoDesgloce _movDesgloce, SqlConnection sqlConn, SqlTransaction sqlTrans)
        {
            try
            {
                using (SqlCommand sqlCmd = new SqlCommand("spGuardarMovimientoArqueoDesglose", sqlConn, sqlTrans))
                {
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@idDenominacion", _movDesgloce.idDenominacion);
                    sqlCmd.Parameters.AddWithValue("@cantidad", _movDesgloce.cantidad);
                    sqlCmd.Parameters.AddWithValue("@idMovimientoArqueo", idMovimientoArqueo);

                    using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
                    {
                        if (sqlDR.Read())
                        {
                            int idMovimientoDesglose = sqlDR.GetInt32(sqlDR.GetOrdinal("idMovimientoDesglose"));
                            resDesglose              = new Result<int>(idMovimientoDesglose, null);
                        }
                        else
                        {
                            resDesglose = new Result<int>(0, new Error(Errores.SIN_GUARDAR, ""));
                        }
                    }
                }

                if (resInt.isSuccess())
                {
                    return resDesglose;
                }
                else
                {
                    sqlTrans.Rollback();
                    return new Result<int>(0, new Error(Errores.SIN_GUARDAR, ""));
                }
            }
            catch (Exception e)
            {
                sqlTrans.Rollback();
                iLogger.LogException("Movimiento Caja: Guardar Arqueo desgloce", e);
                return new Result<int>(-1, new Error(Errores.SIN_GUARDAR, ""));
            }
        }

        public Result<bool> guardarListaPV(List<Core.Modelos.MovimientoCaja> lstMovsCaja, SqlConnection sqlConn, SqlTransaction sqlTrans)
        {
            DataTable tablaMovsCaja = CollectionHelper.ConvertTo<Core.Modelos.MovimientoCaja>(lstMovsCaja);

            try
            {
                using (SqlCommand sqlCmd = new SqlCommand("spGuardarListaMovimientoCaja2", sqlConn, sqlTrans))
                {
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@tablaMovsCaja", tablaMovsCaja);
                    int filasAfectadas = sqlCmd.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        return new Result<bool>(true, null);
                    }
                    else
                    {
                        return new Result<bool>(false, new Error(Errores.SIN_GUARDAR, "guardarListaPV"));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Movimiento Caja: Guardar lista PV", e);
                return new Result<bool>(false, new Error(e.Message, "guardarListaPV"));
            }
        }

        public Result<string> guardarListaCredito(List<Core.Modelos.MovimientoCaja> lstMovsCaja, SqlConnection sqlConn, SqlTransaction sqlTrans)
        {
            DataTable tablaMovsCaja = CollectionHelper.ConvertTo<Core.Modelos.MovimientoCaja>(lstMovsCaja);

            try
            {
                //using (SqlCommand sqlCmd = new SqlCommand("spGuardarListaMovimientoCaja", sqlConn, sqlTrans))
                //{
                //    sqlCmd.CommandType = CommandType.StoredProcedure;
                //    sqlCmd.Parameters.AddWithValue("@tablaMovsCaja", tablaMovsCaja);
                //    int filasAfectadas = sqlCmd.ExecuteNonQuery();

                //    if (filasAfectadas > 0)
                //    {
                //        return new Result<bool>(true, null);
                //    }
                //    else
                //    {
                //        return new Result<bool>(false, new Error(Errores.SIN_GUARDAR, "guardarListaPV"));
                //    }
                //}

                using (SqlCommand sqlCmd = new SqlCommand("spGuardarListaMovimientoCajaCredito", sqlConn, sqlTrans))
                {
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                       sqlCmd.Parameters.AddWithValue("@tablaMovsCaja", tablaMovsCaja);

                    using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
                    {
                        if (sqlDR.Read())
                        {
                            string idMovimientoDesglose = sqlDR.GetString(sqlDR.GetOrdinal("id"));
                            resString = new Result<string>(idMovimientoDesglose, null);
                        }
                        else
                        {
                            resString = new Result<string>("", new Error(Errores.SIN_GUARDAR, ""));
                        }
                    }
                }

                if (resInt.isSuccess())
                {
                    return resString;
                    
                }
                else
                {
                    sqlTrans.Rollback();
                    return new Result<string>("", new Error(Errores.SIN_GUARDAR, ""));
                }

            }
            catch (Exception e)
            {
                iLogger.LogException("Movimiento Caja: Guardar lista PV", e);
                return new Result<string>("", new Error(e.Message, "guardarListaPV"));
            }
        }

        public Result<DataTable> consultarRetirosPendientes(int idSucursal)
        {
            Result<DataTable> result = null;

            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (DataTable dt = conn.ExecuteProcedureDataTable("spConsultaRetirosPendientes", 
                    new DbParameterDefinition(DbType.Int32, "@id_sucursal", idSucursal),
                    new DbParameterDefinition(DbType.Int32, "@id_movimiento_caja_tipo", EsquemaMovimientoCajaTipo.Retiro),
                    new DbParameterDefinition(DbType.Int32, "@id_movimiento_caja_concepto", EsquemaMovimientoCajaConcepto.RetiroDeBillete)))
                    {
                        result = new Result<DataTable>(dt, null);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Movimiento Caja: Consultar Retiros pendientes", ex);
                result = new Result<DataTable>(null, new Error(ex.Message, idSucursal.ToString()));
            }
            return result;
        }

        public Result<int> actualizaRetirosRealizados(int idSucursal, int idTiraBanco, SqlConnection sqlConn, SqlTransaction sqlTrans)
        {
            Result<int> result = new Result<int>(0, null);

            try
            {
                using (SqlCommand sqlCmd = new SqlCommand("spActualizaRetirosRealizados", sqlConn, sqlTrans))
                {
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@id_sucursal", idSucursal);
                    sqlCmd.Parameters.AddWithValue("@id_tira_banco", idTiraBanco);
                    sqlCmd.Parameters.AddWithValue("@id_movimiento_caja_tipo", EsquemaMovimientoCajaTipo.Retiro);
                    sqlCmd.Parameters.AddWithValue("@id_movimiento_caja_concepto", EsquemaMovimientoCajaConcepto.RetiroDeBillete);

                    int res = sqlCmd.ExecuteNonQuery();

                    if (res > 0)
                    {
                        result = new Result<int>(res, null);
                    }
                    else
                    {
                        result = new Result<int>(0, new Error(Errores.SIN_GUARDAR, ""));
                    }

                    return result;
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Movimiento Caja: Actualizar retiros realizados", e);
                return new Result<int>(0, new Error(Errores.SIN_GUARDAR, ""));
            }
        }

        /// <summary>
        /// Obtener un listado de movimientos de ajuste de caja con un limite 
        /// </summary>
        /// <param name="idSucursal"></param>
        /// <param name="numRetiros"></param>
        /// <param name="tipoMovimiento"></param>
        /// <returns></returns>
        public Result<DataTable> consultarAjustesConLimite(int idSucursal, int numRetiros, int tipoMovimiento)
        {
            Result<DataTable> result = null;

            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (DataTable dt = conn.ExecuteProcedureDataTable("spConsultaAjustesConLimite",
                    new DbParameterDefinition(DbType.Int32, "@id_sucursal", idSucursal),
                    new DbParameterDefinition(DbType.Int32, "@id_movimiento_caja_tipo", tipoMovimiento),
                    new DbParameterDefinition(DbType.Int32, "@limite", numRetiros)))
                    {
                        result = new Result<DataTable>(dt, null);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Movimiento Caja: Consultar ajustes con limite", ex);
                result = new Result<DataTable>(null, new Error(ex.Message, idSucursal.ToString()));
            }
            return result;
        }

        /// <summary>
        /// Consulta la informacion necesaria para crear el modelo FormatoAjuste
        /// </summary>
        /// <param name="folio"></param>
        /// <param name="tipoMovimiento"></param>
        /// <returns></returns>
        public Result<FormatoAjuste> consultaInfoFormatoAjuste(string folio, EsquemaMovimientoCajaTipo tipoMovimiento)
        {
            FormatoAjuste formato = null;

            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader dr = conn.ExecuteProcedureReader("spConsultaInfoFormatoAjusteCaja",
                    new DbParameterDefinition(DbType.String, "@folio", folio),
                    new DbParameterDefinition(DbType.Int32, "@tipoMovimiento", tipoMovimiento)))
                    {
                        if (dr.Read())
                        {
                            formato = crearFormatoAjuste(dr);
                            return new Result<FormatoAjuste>(formato, null);
                        }
                        else
                        {
                            return new Result<FormatoAjuste>(formato, new Error(Errores.SIN_RESULTADOS, folio));
                        }
                    }

                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Movimiento Caja: Consulta info formato ajuste", e);
                return new Result<FormatoAjuste>(formato, new Error(Errores.SIN_RESULTADOS, folio, new Error(e.Message, folio)));
            };
        }

        /// <summary>
        /// Crea un modelo Formato Ajuste
        /// </summary>
        /// <param name="dr"></param>
        /// <returns></returns>
        private FormatoAjuste crearFormatoAjuste(IDataReader dr)
        {
            int tipoMovimiento       = dr.GetInt32(dr.GetOrdinal("id_movimiento_caja_tipo"));
            decimal total            = dr.GetDecimal(dr.GetOrdinal("importe_total"));
            FormatoAjuste formato    = new FormatoAjuste();
            formato.idMovimientoCaja = dr.GetInt32(dr.GetOrdinal("id_movimiento_caja"));
            formato.modulo           = tipoMovimiento == (int)EsquemaMovimientoCajaTipo.Retiro ? EsquemaModulos.retiro : EsquemaModulos.incremento;
            formato.tipoMov          = tipoMovimiento;
            formato.concepto         = dr.GetInt32(dr.GetOrdinal("id_movimiento_caja_concepto"));
            formato.sucursal         = dr.GetString(dr.GetOrdinal("sucursal"));
            formato.cajero           = dr.GetString(dr.GetOrdinal("cajero"));
            formato.fecha            = dr.GetDateTime(dr.GetOrdinal("fecha_registro"));
            formato.caja             = dr.GetInt32(dr.GetOrdinal("no_caja"));
            formato.autorizo         = dr.GetString(dr.GetOrdinal("autorizo"));
            formato.folio            = dr.GetString(dr.GetOrdinal("folio"));
            formato.total            = total < 0 ? total * -1 : total;
            formato.observaciones    = dr.GetString(dr.GetOrdinal("observaciones"));

            switch ((EsquemaMovimientoCajaConcepto)formato.concepto)
            {
                case EsquemaMovimientoCajaConcepto.RetiroDeBillete:
                    formato.descripcion = "Retiro en Billetes";
                    break;

                case EsquemaMovimientoCajaConcepto.RetiroDeMorralla:
                    formato.descripcion = "Retiro en Morralla";
                    break;

                case EsquemaMovimientoCajaConcepto.IncrementoConBillete:
                    formato.descripcion = "Incremento en Billetes";
                    break;

                case EsquemaMovimientoCajaConcepto.IncrementoConMorralla:
                    formato.descripcion = "Incremento en Morralla";
                    break;
            }

            return formato;
        }

        /// <summary>
        /// Crea un modelo de FormatoDesgloce
        /// </summary>
        /// <param name="dr"></param>
        /// <returns></returns>
        private FormatoDesgloce crearFormatoDesgloce(IDataReader dr)
        {
            FormatoDesgloce desgloce = new FormatoDesgloce();

            try
            {
                desgloce.denominacion = dr.GetString(dr.GetOrdinal("denominacion"));
                desgloce.cantidad     = dr.GetInt32(dr.GetOrdinal("cantidad"));
                desgloce.total        = dr.GetInt32(dr.GetOrdinal("total"));
            }
            catch(Exception)
            {
                
                desgloce.denominacion = dr.GetString(dr.GetOrdinal("denominacion"));
                desgloce.cantidad     = dr.GetDecimal(dr.GetOrdinal("cantidad"));
                desgloce.total        = dr.GetDecimal(dr.GetOrdinal("total"));
            }

            return desgloce;
        }

        /// <summary>
        /// Consulta la informacion necesaria para crear un listado de modelos FormatoDesgloce
        /// </summary>
        /// <param name="idMovimientoCaja"></param>
        /// <returns></returns>
        public Result<List<FormatoDesgloce>> consultaInfoFormatoDesgloce(int idMovimientoCaja)
        {
            List<FormatoDesgloce> list = new List<FormatoDesgloce>();

            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader dr = conn.ExecuteProcedureReader("spConsultaInfoFormatoDesgloce",
                    new DbParameterDefinition(DbType.Int32, "@idMovimientoCaja", idMovimientoCaja)))
                    {
                        while (dr.Read())
                        {
                            list.Add(crearFormatoDesgloce(dr));
                        }

                        if(list.Count > 0)
                        {
                            return new Result<List<FormatoDesgloce>>(list, null);
                        }
                        else
                        {
                            return new Result<List<FormatoDesgloce>>(list, new Error(Errores.SIN_RESULTADOS, idMovimientoCaja.ToString()));
                        }
                    }

                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Movimiento Caja: Consulta info formato ajuste desgloce", e);
                return new Result<List<FormatoDesgloce>>(list, new Error(Errores.SIN_RESULTADOS, idMovimientoCaja.ToString(), new Error(e.Message, idMovimientoCaja.ToString())));
            };
        }

        /// <summary>
        /// Se consultan los movimientos para generar el corte de caja.
        /// </summary>
        /// <param name="idCaja"></param>
        /// <returns></returns>
        public Result<List<ResumenCorte>> consultarCorte(int idCaja)
        {
            Result<List<ResumenCorte>> result;

            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader dr = conn.ExecuteProcedureReader("spConsultarMovimientosCajaCorteCashback",new DbParameterDefinition(DbType.Int32, "@idCaja", idCaja)))
                    {
                        List<ResumenCorte> lstResumenesCorte = new List<ResumenCorte>();

                        while (dr.Read())
                        {
                            int idFormaPago = dr.GetInt32(dr.GetOrdinal("id_forma_pago"));
                            string nombreFormaPago = dr.GetString(dr.GetOrdinal("nombre_forma_pago"));
                            decimal DIEfectivo = dr.GetDecimal(dr.GetOrdinal("dotacion_inicial"));
                            decimal RCEfectivo = dr.GetDecimal(dr.GetOrdinal("recibido"));
                            decimal IEfectivo = dr.GetDecimal(dr.GetOrdinal("incrementos"));
                            decimal RIEfectivo = dr.GetDecimal(dr.GetOrdinal("retInc"));
                            decimal RVEfectivo = dr.GetDecimal(dr.GetOrdinal("retVen"));
                            decimal CEfectivo = dr.GetDecimal(dr.GetOrdinal("cambio"));
                            decimal GEfectivo = dr.GetDecimal(dr.GetOrdinal("gastos"));
                            decimal SEfectivo = dr.GetDecimal(dr.GetOrdinal("subtotal"));
                            decimal TEfectivo = dr.GetDecimal(dr.GetOrdinal("total"));
                            decimal CCashback = dr.GetDecimal(dr.GetOrdinal("Cashback"));
                            decimal CComision = dr.GetDecimal(dr.GetOrdinal("Comision"));
                            string descRes         = dr.GetString(dr.GetOrdinal("descripcion"));

                            ResumenCorte resumenCorte = new ResumenCorte(idFormaPago, nombreFormaPago, DIEfectivo, RCEfectivo, IEfectivo, RIEfectivo, RVEfectivo, CEfectivo, GEfectivo, SEfectivo, TEfectivo,CCashback, descRes,CComision);//CAMBIAR

                            lstResumenesCorte.Add(resumenCorte);
                        }

                        if (lstResumenesCorte.Count > 0)
                        {
                            result = new Result<List<ResumenCorte>>(lstResumenesCorte, null);
                        }
                        else
                        {
                            result = new Result<List<ResumenCorte>>(null, new Error(Errores.SIN_RESULTADOS, "MovimientosCajaConsultarCorte"));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                result = new Result<List<ResumenCorte>>(null, new Error(e.Message, "MovimientosCajaConsultarCorte"));
            }

            return result;
        }

        public Result<List<Tuple<string, decimal>>> consultaFormasPagoTicket(string folio)
        {
            List<Tuple<String, Decimal>> list = new List<Tuple<string, decimal>>();

            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader dr = conn.ExecuteProcedureReader("spConsultaFormasPagoTicket",
                    new DbParameterDefinition(DbType.String, "@folio", folio)))
                    {
                        while (dr.Read())
                        {
                            decimal importe  = dr.GetDecimal(dr.GetOrdinal("importe"));
                            string formaPago = dr.GetString(dr.GetOrdinal("formaPago"));

                            list.Add(new Tuple<String, Decimal>(formaPago, importe));
                        }

                        if (list.Count > 0)
                        {
                            return new Result<List<Tuple<String, Decimal>>>(list, null);
                        }
                        else
                        {
                            return new Result<List<Tuple<String, Decimal>>>(null, new Error(Errores.SIN_RESULTADOS, "MovimientosCajaConsultarFormasPago"));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                return new Result<List<Tuple<String, Decimal>>>(null, new Error(e.Message, "MovimientosCajaConsultarFormasPago"));
            }
        }

        public Result<List<ResumenCorte>> consultarUltimoCorte(int idCaja)
        {
            Result<List<ResumenCorte>> result;

            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader dr = conn.ExecuteProcedureReader("spConsultarMovimientosCajaUltimoCorte",
                    new DbParameterDefinition(DbType.Int32, "@idCaja", idCaja)))
                    {
                        List<ResumenCorte> lstResumenesCorte = new List<ResumenCorte>();

                        while (dr.Read())
                        {
                            //int idFormaPago        = dr.GetInt32(dr.GetOrdinal("id_forma_pago"));
                            //string nombreFormaPago = dr.GetString(dr.GetOrdinal("nombre_forma_pago"));
                            //decimal DIEfectivo     = dr.GetDecimal(dr.GetOrdinal("dotacion_inicial_efectivo"));
                            //decimal RCEfectivo     = dr.GetDecimal(dr.GetOrdinal("recibido"));
                            //decimal IEfectivo      = dr.GetDecimal(dr.GetOrdinal("incrementos"));
                            //decimal RIEfectivo     = dr.GetDecimal(dr.GetOrdinal("retInc"));
                            //decimal RVEfectivo     = dr.GetDecimal(dr.GetOrdinal("retVen"));
                            //decimal CEfectivo      = dr.GetDecimal(dr.GetOrdinal("cambio"));
                            //decimal GEfectivo      = dr.GetDecimal(dr.GetOrdinal("gastos"));
                            //decimal SEfectivo      = dr.GetDecimal(dr.GetOrdinal("subtotal"));
                            //decimal TEfectivo      = dr.GetDecimal(dr.GetOrdinal("total"));
                            //string descRes         = dr.GetString(dr.GetOrdinal("descripcion"));
                            ////int idFormaPago = dr.GetInt32(dr.GetOrdinal("id_forma_pago"));
                            ////string nombreFormaPago = dr.GetString(dr.GetOrdinal("nombre_forma_pago"));
                            ////decimal DIEfectivo = dr.GetDecimal(dr.GetOrdinal("dotacion_inicial_efectivo"));
                            ////decimal IEfectivo = dr.GetDecimal(dr.GetOrdinal("incrementos_efectivo"));
                            ////decimal REfectivo = dr.GetDecimal(dr.GetOrdinal("retiros_efectivo"));
                            ////decimal CEfectivo = dr.GetDecimal(dr.GetOrdinal("cambio_efectivo"));
                            ////decimal GEfectivo = dr.GetDecimal(dr.GetOrdinal("gastos_efectivo"));
                            ////decimal TEfectivo = dr.GetDecimal(dr.GetOrdinal("total_efectivo"));
                            ////string descRes = dr.GetString(dr.GetOrdinal("descripcion_resumen"));

                            // ResumenCorte resumenCorte = new ResumenCorte(idFormaPago, nombreFormaPago, DIEfectivo, RCEfectivo, IEfectivo, RIEfectivo, RVEfectivo, CEfectivo, GEfectivo, SEfectivo, TEfectivo, descRes);

                            ////ResumenCorte resumenCorte = new ResumenCorte(idFormaPago, nombreFormaPago, DIEfectivo, 0, IEfectivo, 0, 0, CEfectivo, GEfectivo, 0, TEfectivo, descRes);
                            int idFormaPago = dr.GetInt32(dr.GetOrdinal("id_forma_pago"));
                            string nombreFormaPago = dr.GetString(dr.GetOrdinal("nombre_forma_pago"));
                            decimal DIEfectivo = dr.GetDecimal(dr.GetOrdinal("dotacion_inicial"));
                            decimal RCEfectivo = dr.GetDecimal(dr.GetOrdinal("recibido"));
                            decimal IEfectivo = dr.GetDecimal(dr.GetOrdinal("incrementos"));
                            decimal RIEfectivo = dr.GetDecimal(dr.GetOrdinal("retInc"));
                            decimal RVEfectivo = dr.GetDecimal(dr.GetOrdinal("retVen"));
                            decimal CEfectivo = dr.GetDecimal(dr.GetOrdinal("cambio"));
                            decimal GEfectivo = dr.GetDecimal(dr.GetOrdinal("gastos"));
                            decimal SEfectivo = dr.GetDecimal(dr.GetOrdinal("subtotal"));
                            decimal TEfectivo = dr.GetDecimal(dr.GetOrdinal("total"));
                            decimal CCashback = dr.GetDecimal(dr.GetOrdinal("cashback"));
                            string descRes = dr.GetString(dr.GetOrdinal("descripcion"));

                            ResumenCorte resumenCorte = new ResumenCorte(idFormaPago, nombreFormaPago, DIEfectivo, RCEfectivo, IEfectivo, RIEfectivo, RVEfectivo, CEfectivo, GEfectivo, SEfectivo, TEfectivo, CCashback,descRes,0);//CAMBIOS


                            lstResumenesCorte.Add(resumenCorte);
                        }

                        if (lstResumenesCorte.Count > 0)
                        {
                            result = new Result<List<ResumenCorte>>(lstResumenesCorte, null);
                        }
                        else
                        {
                            result = new Result<List<ResumenCorte>>(null, new Error(Errores.SIN_RESULTADOS, "MovimientosCajaConsultarUltimoCorte"));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                result = new Result<List<ResumenCorte>>(null, new Error(e.Message, "MovimientosCajaConsultarUltimoCorte"));
            }

            return result;
        }

        public Result<int> guardarManiobra(int idMovimientoCaja, int idProveedor, SqlConnection _sqlConn, SqlTransaction _sqlTrans)
        {
            if (_sqlConn == null)
            {
                sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion());
                sqlConn.Open();
                sqlTrans = sqlConn.BeginTransaction();
            }
            else
            {
                sqlConn = _sqlConn;
                sqlTrans = _sqlTrans;
            }

            try
            {
                using (SqlCommand sqlCmd = new SqlCommand("spAgregarManiobra", sqlConn, sqlTrans))
                {
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@idProveedor", idProveedor);
                    sqlCmd.Parameters.AddWithValue("@idMovimientoCaja",idMovimientoCaja);

                    using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
                    {
                        if (sqlDR.Read())
                        {
                            //string FMovimientoCaja = Convert.ToString(sqlDR.GetValue(sqlDR.GetOrdinal("FolioMovimientoCaja")));
                            int idManiobra = sqlDR.GetInt32(sqlDR.GetOrdinal("idManiobra"));
                            //Tuple<int> tupla = new Tuple<int>(idMovimientoCaja);
                            resManiobra = new Result<int>(idManiobra, null);
                        }
                        else
                        {
                            //Tuple<int, string> tupla = new Tuple<int, string>(0, "");
                            resManiobra = new Result<int>(0, new Error(Errores.SIN_GUARDAR, ""));
                        }
                    }

                    //if (Convert.ToInt32(res.getResult().Item1) != 0)
                    //{
                    //    Caja caja = Caja.crearCajaConFolio((EsquemaMovimientoCajaTipo)_movCaja.idMovimientoCajaTipo, Sesion.usuario.idCaja, res.getResult().Item2);

                    //    if (caja != null)
                    //    {
                    //        resFolioCaja = iCaja.actualizarFolio(caja, sqlConn, sqlTrans);
                    //    }

                    //    if (_lMovDesglose != null)
                    //    {
                    //        foreach (MovimientoDesgloce md in _lMovDesglose)
                    //        {
                    //            guardarDesglose(Convert.ToInt32(res.getResult().Item1), md, sqlConn, sqlTrans);

                    //            if (!resDesglose.isSuccess())
                    //            {
                    //                break;
                    //            }
                    //        }
                    //    }
                    //}
                }

                if (res.isSuccess() && resDesglose.isSuccess() && resFolioCaja.isSuccess())
                {
                    if (_sqlConn == null)
                    {
                        sqlTrans.Commit();
                    }

                    return resManiobra;
                }

                else
                {
                    if (_sqlConn == null)
                    {
                        sqlTrans.Rollback();
                    }

                    //Tuple<int, string> tupla = new Tuple<int, string>(0, "");

                    return new Result<int>(0, new Error(Errores.SIN_GUARDAR, ""));
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Movimiento Caja: Guardar", e);

                if (_sqlConn == null)
                {
                    sqlTrans.Rollback();
                }

                //Tuple<int, string> tupla = new Tuple<int, string>(0, "");

                return new Result<int>(0, new Error(e.Message, ""));
            }
        }

        public Result<decimal> guardarCreditoPago(int idCliente, int idMovCaja,decimal monto, SqlConnection sqlConn, SqlTransaction sqlTrans)
        {
            try
            {
                using (SqlCommand sqlCmd = new SqlCommand("spGuardarPagoCredito", sqlConn, sqlTrans))
                {
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@idCliente", idCliente);
                    sqlCmd.Parameters.AddWithValue("@idMovimiento_caja", idMovCaja);
                    sqlCmd.Parameters.AddWithValue("@monto", monto);


                    using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
                    {
                        if (sqlDR.Read())
                        {
                            decimal idMovimientoDesglose = sqlDR.GetDecimal(sqlDR.GetOrdinal("balance"));
                            resDecimal = new Result<decimal>(idMovimientoDesglose, null);
                        }
                        else
                        {
                            resDecimal = new Result<decimal>(-1, new Error(Errores.SIN_GUARDAR, ""));
                        }
                    }
                }

                if (resInt.isSuccess())
                {
                    return resDecimal;
                }
                else
                {
                    sqlTrans.Rollback();
                    return new Result<decimal>(0, new Error(Errores.SIN_GUARDAR, ""));
                }
            }
            catch (Exception e)
            {
                sqlTrans.Rollback();
                iLogger.LogException("Movimiento Caja: Guardar Arqueo desgloce", e);
                return new Result<decimal>(-1, new Error(Errores.SIN_GUARDAR, ""));
            }
        }
    }
}