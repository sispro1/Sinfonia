using Core.Auxiliares;
using Core.Interfaces.EnlaceBanco;
using Core.Interfaces.Logger;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Repositorio.EnlaceBanco
{
    public class DAOValeDevolucionTransaccion : IValeDevolucionTransaccion
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<ValeDevolucionTransaccion> guardar(ValeDevolucionTransaccion vale, List<ListaIDs> lstIDsTransacciones, bool canceladaPorUsuario)
        {
            Result<ValeDevolucionTransaccion> result;
            DataTable tablaIDsTransacciones = CollectionHelper.ConvertTo<ListaIDs>(lstIDsTransacciones);
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
                {
                    using (SqlCommand sqlCmd = new SqlCommand("spGuardaValeDevolucionTransaccion", sqlConn))
                    {
                        sqlConn.Open();
                        sqlCmd.CommandType = CommandType.StoredProcedure;
                        sqlCmd.Parameters.AddWithValue("@idSucursal", vale.idSucursal);
                        sqlCmd.Parameters.AddWithValue("@idCaja", vale.idCaja);
                        sqlCmd.Parameters.AddWithValue("@importe", vale.importe);
                        sqlCmd.Parameters.AddWithValue("@idUsuario", vale.idUsuario);
                        sqlCmd.Parameters.AddWithValue("@tablaIDsTransacciones", tablaIDsTransacciones);
                        sqlCmd.Parameters.AddWithValue("@canceladaPorUsuario", canceladaPorUsuario);
                        using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
                        {
                            if (sqlDR.Read())
                            {
                                int idValeDevolucionTransaccion = sqlDR.GetInt32(sqlDR.GetOrdinal("id_vale_devolucion_transaccion"));
                                string folioValeDevolucionTransaccion = sqlDR.GetString(sqlDR.GetOrdinal("folio_vale_devolucion_transaccion"));
                                ValeDevolucionTransaccion vdt = new ValeDevolucionTransaccion(idValeDevolucionTransaccion, folioValeDevolucionTransaccion);
                                result = new Result<ValeDevolucionTransaccion>(vdt, null);
                            }
                            else
                                result = new Result<ValeDevolucionTransaccion>(null, new Error(Errores.SIN_GUARDAR, vale.folio));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Vale devolucion transacción: Guardar", e);
                result = new Result<ValeDevolucionTransaccion>(null, new Error(Errores.SIN_GUARDAR, vale.folio, new Error(e.Message, vale.folio)));
            }
            return result;
        }

        public Result<int> aplicarVale(string folio, decimal cantidad)
        {
            Result<int> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    DbParameterDefinition[] parametros = {
                                                             new DbParameterDefinition(DbType.String, "@folio", folio),
                                                             new DbParameterDefinition(DbType.Decimal, "@importe", cantidad)
                                                         };
                    using (IDataReader dr = conn.ExecuteProcedureReader("spAplicaValeDevolucionTransaccion", parametros))
                    {
                        if (dr.Read())
                        {
                            int idValeDevolucionTransaccion = dr.GetInt32(dr.GetOrdinal("id_vale_devolucion_transaccion"));
                            result = new Result<int>(idValeDevolucionTransaccion, null);
                        }
                        else
                            result = new Result<int>(0, new Error(Errores.SIN_CONSULTA, folio));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Vale devolucion transacción: Aplicar vale", e);
                result = new Result<int>(0, new Error(Errores.SIN_CONSULTA, folio, new Error(e.Message, folio)));
            }
            return result;
        }


        public Result<ValeDevolucionTransaccion> consultaPorFolio(string folio)
        {
            Result<ValeDevolucionTransaccion> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaValeDevolucionTransaccionPorFolio",
                        new DbParameterDefinition(DbType.String, "@folio", folio)))
                    {
                        if (reader.Read())
                        {
                            int idValeDevolucionTransaccion = reader.GetInt32(reader.GetOrdinal("id_vale_devolucion_transaccion"));
                            int idSucursal = reader.GetInt32(reader.GetOrdinal("id_sucursal"));
                            int idCaja = reader.GetInt32(reader.GetOrdinal("id_caja"));
                            string folioS = reader.GetString(reader.GetOrdinal("folio"));
                            decimal importe = reader.GetDecimal(reader.GetOrdinal("importe"));
                            DateTime fechaRegistro = reader.GetDateTime(reader.GetOrdinal("fecha_registro"));
                            int idUsuario = reader.GetInt32(reader.GetOrdinal("id_usuario"));
                            bool aplicado = reader.GetBoolean(reader.GetOrdinal("aplicado"));
                            result = new Result<ValeDevolucionTransaccion>(new ValeDevolucionTransaccion(idValeDevolucionTransaccion, idSucursal, idCaja, folio, importe, fechaRegistro, idUsuario, aplicado), null);
                        }
                        else
                            result = new Result<ValeDevolucionTransaccion>(null, new Error(Errores.SIN_RESULTADOS, "Vale devolucion: Consulta por folio"));
                        
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Vale devolucion: Consulta por folio", ex);
                result = new Result<ValeDevolucionTransaccion>(null, new Error(ex.Message, "Vale devolucion: Consulta por folio"));
            }
            return result;
        }

        public Result<bool> actualizarAplicar(string folio, bool aplicado)
        {
            Result<bool> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    int filasAfectadas = conn.ExecuteProcedureNonQuery("spActualizaAplicaValeDevolucionTransaccion",
                        new DbParameterDefinition(DbType.String, "@folio", folio),
                        new DbParameterDefinition(DbType.Boolean, "@aplicado", aplicado));
                    if (filasAfectadas > 0)
                        result = new Result<bool>(true, null);
                    else
                        result = new Result<bool>(false, new Error(Errores.SIN_ACTUALIZAR, "actualizarAplicarValeDevTran"));
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Vale devolucion transacción: Actualizr aplicar vale", e);
                result = new Result<bool>(false, new Error(e.Message, "actualizarAplicarValeDevTran"));
            }
            return result;
        }
    }
}
