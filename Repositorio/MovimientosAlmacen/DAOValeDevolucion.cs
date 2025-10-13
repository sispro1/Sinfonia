using Core.Auxiliares;
using Core.Interfaces.Logger;
using Core.Interfaces.MovimientoAlmacen;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Repositorio.MovimientosAlmacen
{
    public class DAOValeDevolucion : IValeDevolucion
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<int> guardar(ValeDevolucion vale)
        {
            IDataReader dr = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    dr = conn.ExecuteProcedureReader("spGuardaValeDevolucion",
                        new DbParameterDefinition(DbType.Int32, "@id_Sucursal", vale.idSucursal),
                        new DbParameterDefinition(DbType.Int32, "@id_caja", vale.idCaja),
                        new DbParameterDefinition(DbType.Int32, "@id_devolucion", vale.idDevolucion),
                        new DbParameterDefinition(DbType.String, "@folio", vale.folio),
                        new DbParameterDefinition(DbType.Decimal, "@monto", vale.monto),
                        new DbParameterDefinition(DbType.Int32, "@id_cliente", vale.idClient),
                        new DbParameterDefinition(DbType.Int32, "@id_usuario_logueado", vale.idUsuarioLogueado),
                        new DbParameterDefinition(DbType.Int32, "@id_usuario_autorizo", vale.idUsuarioAutorizo));

                    if (dr.Read())
                    {
                        int idDevolucion = dr.GetInt32(dr.GetOrdinal("id_vale_devolucion"));
                        return new Result<int>(idDevolucion, null);
                    }
                    else
                    {
                        return new Result<int>(0, new Error(Errores.SIN_GUARDAR, vale.folio));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Vale devolucion: Guardar", e);
                return new Result<int>(0, new Error(Errores.SIN_GUARDAR, vale.folio, new Error(e.Message, vale.folio)));
            }
        }

        public Result<int> aplicarVale(string folio, decimal cantidad)
        {
            IDataReader dr = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    dr = conn.ExecuteProcedureReader("spAplicaValeDevolucion",
                        new DbParameterDefinition(DbType.String, "@folio", folio),
                        new DbParameterDefinition(DbType.Decimal, "@monto", cantidad));

                    if (dr.Read())
                    {
                        int idDevolucion = dr.GetInt32(dr.GetOrdinal("id_vale_devolucion"));
                        return new Result<int>(idDevolucion, null);
                    }
                    else
                    {
                        return new Result<int>(0, new Error(Errores.SIN_CONSULTA, folio));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Vale devolucion: Aplicar vale", e);
                return new Result<int>(0, new Error(Errores.SIN_CONSULTA, folio, new Error(e.Message, folio)));
            }
        }


        public Result<ValeDevolucion> consultaPorFolio(string folio)
        {
            Result<ValeDevolucion> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaValeDevolucionPorFolio",
                        new DbParameterDefinition(DbType.String, "@folio", folio)))
                    {
                        if (reader.Read())
                        {
                            int idValeDevolucion = reader.GetInt32(reader.GetOrdinal("id_vale_devolucion"));
                            int idSucursal = reader.GetInt32(reader.GetOrdinal("id_sucursal"));
                            int idCaja = reader.GetInt32(reader.GetOrdinal("id_caja"));
                            int idDevolucion = reader.GetInt32(reader.GetOrdinal("id_devolucion"));
                            string folioS = reader.GetString(reader.GetOrdinal("folio"));
                            decimal monto = reader.GetDecimal(reader.GetOrdinal("monto"));
                            bool aplicado = reader.GetBoolean(reader.GetOrdinal("aplicado"));
                            int idCliente = reader.GetInt32(reader.GetOrdinal("id_cliente"));
                            DateTime fechaRegistro = reader.GetDateTime(reader.GetOrdinal("fecha_registro"));
                            int idUsuarioLogueado = reader.GetInt32(reader.GetOrdinal("id_usuario_logueado"));
                            int idUsuarioAutorizo = reader.GetInt32(reader.GetOrdinal("id_usuario_autorizo"));
                            result = new Result<ValeDevolucion>(new ValeDevolucion(idValeDevolucion, idSucursal, idCaja, idDevolucion, folioS, monto, aplicado, idCliente, fechaRegistro, idUsuarioLogueado, idUsuarioAutorizo) ,null);
                        }
                        else
                        {
                            result = new Result<ValeDevolucion>(null, new Error(Errores.SIN_RESULTADOS, ""));
                        }
                        
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Vale devolucion: Consulta por folio", ex);
                result = new Result<ValeDevolucion>(null, new Error(ex.Message, ""));
            }
            return result;
        }


        public Result<ValeDevolucion> consultaPorFolioEfectivo(string folio)
        {
            Result<ValeDevolucion> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaValeEfectivo",
                        new DbParameterDefinition(DbType.String, "@folio", folio)))
                    {
                        if (reader.Read())
                        {
                            int idValeDevolucion = reader.GetInt32(reader.GetOrdinal("id_vale"));
                            decimal monto = reader.GetDecimal(reader.GetOrdinal("monto"));
                            bool aplicado = reader.GetBoolean(reader.GetOrdinal("aplicado"));

                            result = new Result<ValeDevolucion>(new ValeDevolucion(idValeDevolucion, 0, 0, 0, "", monto, aplicado, 0, DateTime.Now, 0, 0), null);
                        }
                        else
                        {
                            result = new Result<ValeDevolucion>(null, new Error(Errores.SIN_RESULTADOS, ""));
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Vale devolucion: Consulta por folio", ex);
                result = new Result<ValeDevolucion>(null, new Error(ex.Message, ""));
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
                    int filasAfectadas = conn.ExecuteProcedureNonQuery("spActualizaAplicaValeDevolucion",
                        new DbParameterDefinition(DbType.String, "@folio", folio),
                        new DbParameterDefinition(DbType.Boolean, "@aplicado", aplicado));
                    if (filasAfectadas > 0)
                        result = new Result<bool>(true, null);
                    else
                        result = new Result<bool>(false, new Error(Errores.SIN_ACTUALIZAR, "actualizarAplicarValeDev"));
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Vale devolucion: Actualizr aplicar vale", e);
                result = new Result<bool>(false, new Error(e.Message, "actualizarAplicarValeDev"));
            }
            return result;
        }
    }
}
