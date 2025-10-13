using Core.Auxiliares;
using Core.Extensiones;
using Core.Interfaces.Logger;
using Core.Interfaces.MovimientoAlmacen;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Repositorio.MovimientosAlmacen
{
    public class DAOPretransferencia: IPretransferenciaABC
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<int> guardar(Pretransferencia pretransferencia)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spGuardaPretransferencia",
                        new DbParameterDefinition(DbType.Int32, "@id_sucursal", pretransferencia.id_sucursal),
                        new DbParameterDefinition(DbType.String, "@folio", pretransferencia.folio),
                        new DbParameterDefinition(DbType.String, "@observaciones", pretransferencia.observaciones),
                        new DbParameterDefinition(DbType.Decimal, "@subtotal", Herramientas.redondearSiempreArriba( pretransferencia.subtotal, 6)),
                        new DbParameterDefinition(DbType.Decimal, "@descuento", Herramientas.redondearSiempreArriba(pretransferencia.descuento.HasValue ? pretransferencia.descuento.Value : 0, 6)),
                        new DbParameterDefinition(DbType.Decimal, "@total_neto", Herramientas.redondearSiempreArriba(pretransferencia.total_neto, 6)),
                        new DbParameterDefinition(DbType.Int32, "@id_sucursal_origen", pretransferencia.id_sucursal_origen),
                        new DbParameterDefinition(DbType.DateTime, "@fecha_fin_vigencia", pretransferencia.fecha_fin_vigencia)))
                    {
                        if (reader.Read())
                        {
                            int idPretransferencia = reader.GetInt32(reader.GetOrdinal("id_pretransferencia"));
                            return new Result<int>(idPretransferencia, null);
                        }
                        else
                        {
                            return new Result<int>(0, new Error(Errores.SIN_GUARDAR, ""));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Pretransferencia: Guardar", ex);
                return new Result<int>(0, new Error(ex.Message, ""));
            }
        }

        public Result<int> actualizar(Pretransferencia pretransferencia)
        {
            throw new NotImplementedException();
        }

        public Result<Pretransferencia> consultaPorFolio(String folio)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaPretransferenciaPorFolio",
                        new DbParameterDefinition(DbType.String, "@folio", folio)))
                    {
                        if (reader.Read())
                        {
                            Pretransferencia pre = crearPretransferencia(reader);
                            return new Result<Pretransferencia>(pre, null);
                        }
                        else
                        {
                            return new Result<Pretransferencia>(null, new Error(Errores.SIN_RESULTADOS, ""));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Pretransferencia: Consultar por folio", e);
                return new Result<Pretransferencia>(null, new Error(e.Message, ""));
            }
        }

        public Result<MovimientoAlmacenEncabezado> consultarPorListaId(List<int> lstIds)
        {
            Result<MovimientoAlmacenEncabezado> res = null;
            string referencia = "";
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    foreach (int id in lstIds)
                    {
                        using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaPretransferenciaPorId",
                            new DbParameterDefinition(DbType.Int32, "@idPretransferencia", id)))
                        {
                            if (reader.Read())
                            {
                                string folio = reader.GetString(reader.GetOrdinal("folio"));
                                if (string.IsNullOrWhiteSpace(referencia))
                                {
                                    referencia = folio;
                                }
                                else
                                {
                                    referencia += ", " + folio;
                                }
                                MovimientoAlmacenEncabezado mae = crearMovimientoAlmacenEncabezado(reader, referencia);
                                res = new Result<MovimientoAlmacenEncabezado>(mae, null);
                            }
                            else
                            {
                                res = new Result<MovimientoAlmacenEncabezado>(null, new Error(Errores.SIN_RESULTADOS, ""));
                            }
                        }
                    }
                    return res;
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Pretransferencia: Consultar por ids", e);
                return new Result<MovimientoAlmacenEncabezado>(null, new Error(e.Message, ""));
            }
        }

        public Result<bool> actualizarEstado(List<ListaIDs> lstIDs, int idMovimientoAlmacen, SqlConnection sqlConn, SqlTransaction sqlTrans)
        {
            DataTable tablaIDs = CollectionHelper.ConvertTo<ListaIDs>(lstIDs);
            try
            {
                //using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
                //{
                    using (SqlCommand sqlCmd = new SqlCommand("spActualizarEstadoPretransferencia", sqlConn, sqlTrans))
                    {
                        //sqlConn.Open();
                        sqlCmd.CommandType = CommandType.StoredProcedure;
                        sqlCmd.Parameters.AddWithValue("@idMovimiento", idMovimientoAlmacen);
                        sqlCmd.Parameters.AddWithValue("@tablaIDs", tablaIDs);
                        using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
                        {
                            if (sqlDR.Read())
                            {
                                bool ok = sqlDR.GetBoolean(sqlDR.GetOrdinal("ok"));
                                return new Result<bool>(ok, null);
                            }
                            else
                            {
                                return new Result<bool>(false, new Error(Errores.SIN_GUARDAR, ""));
                            }
                        }
                    }
                //}
            }
            catch (Exception e)
            {
                iLogger.LogException("Pretransferencia: Actualizar estado", e);
                return new Result<bool>(false, new Error(e.Message, ""));
            }
        }

        private MovimientoAlmacenEncabezado crearMovimientoAlmacenEncabezado(IDataReader reader, string referencia)
        {
            DateTime fechaRegistro = reader.GetDateTime(reader.GetOrdinal("fecha_registro"));
            int idSucursalOrigen = reader.GetInt32(reader.GetOrdinal("id_sucursal_origen"));
            string observaciones = reader.GetString(reader.GetOrdinal("observaciones"));

            return new MovimientoAlmacenEncabezado(fechaRegistro, idSucursalOrigen, observaciones, referencia);
        }

        private Pretransferencia crearPretransferencia(IDataReader dr)
        {
            int id_pretransferencia = dr.GetInt32(dr.GetOrdinal("id_pretransferencia"));
            int id_sucursal = dr.GetInt32(dr.GetOrdinal("id_sucursal"));
            String folio = dr.GetString(dr.GetOrdinal("folio"));
            String observaciones = dr.GetString(dr.GetOrdinal("observaciones"));
            Decimal subtotal = dr.GetDecimal(dr.GetOrdinal("subtotal"));
            Decimal descuento = dr.GetDecimal(dr.GetOrdinal("descuento"));
            Decimal total_nuevo = dr.GetDecimal(dr.GetOrdinal("total_neto"));
            DateTime fecha_registro = dr.GetDateTime(dr.GetOrdinal("fecha_registro"));
            int id_sucursal_origen = dr.GetInt32(dr.GetOrdinal("id_sucursal_origen"));
            DateTime? fecha_cancelado = dr.IsDBNull(dr.GetOrdinal("fecha_cancelado")) ? (DateTime?)null : dr.GetDateTime(dr.GetOrdinal("fecha_cancelado"));
            DateTime? fecha_fin_vigencia = dr.IsDBNull(dr.GetOrdinal("fecha_fin_vigencia")) ? (DateTime?)null : dr.GetDateTime(dr.GetOrdinal("fecha_fin_vigencia"));
            int id_estado = dr.GetInt32(dr.GetOrdinal("id_promovimiento_almacen_estado"));
            int id_transferencia_entrada = dr.IsDBNull(dr.GetOrdinal("id_transferencia_entrada")) ? 0 : dr.GetInt32(dr.GetOrdinal("id_transferencia_entrada"));

            return new Pretransferencia(id_pretransferencia, id_sucursal, folio, observaciones, subtotal, descuento, total_nuevo, fecha_registro,
             id_sucursal_origen, fecha_cancelado, fecha_fin_vigencia, id_estado, id_transferencia_entrada);
        }
    }
}