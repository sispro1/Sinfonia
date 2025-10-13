using Core.Auxiliares;
using Core.Interfaces.Logger;
using Core.Interfaces.Monitoreo;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Repositorio.Monitoreo
{
    public class DAOEvMon: IEvMon
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<int> iniciarEvMon(EvMon evMon)
        {
            Result<int> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spIniciarEvMon",
                        new DbParameterDefinition(DbType.Int32, "@idSucursal", evMon.idSucursal),
                        new DbParameterDefinition(DbType.Int32, "@idCaja", evMon.idCaja),
                        new DbParameterDefinition(DbType.Int32, "@idModulo", evMon.idModulo),
                        new DbParameterDefinition(DbType.Int32, "@idNivelSeguridad", evMon.idNivelSeguridad),
                        new DbParameterDefinition(DbType.Int32, "@intervalo", evMon.intervalo),
                        new DbParameterDefinition(DbType.Int32, "@idUsuarioLogueado", evMon.idUsuarioLogueado)))
                    {
                        while (reader.Read())
                        {
                            int id = reader.GetInt32(reader.GetOrdinal("id_ev_mon"));
                            result = new Result<int>(id, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Evmon: Iniciar", ex);
                result = new Result<int>(-1, new Error(ex.Message, "Evmon"));
            }
            return result;
        }

        public Result<bool> finalizarEvMon(int idEvMon)
        {
            Result<bool> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spTerminarEvMon",
                        new DbParameterDefinition(DbType.Int32, "@idEvMon", idEvMon)))
                    {
                        result = new Result<bool>(true, null);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Evmon: Terminar", ex);
                result = new Result<bool>(false, new Error(ex.Message, "Evmon"));
            }
            return result;
        }

        public Result<List<EvMon>> obtenerListaConFiltros(int idModulo, int idCaja, DateTime fechaInicio, DateTime fechaFin)
        {
            Result<List<EvMon>> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    DbParameterDefinition[] parametros = {
                                                             new DbParameterDefinition(DbType.Int32, "@idModulo", idModulo),
                                                             new DbParameterDefinition(DbType.Int32, "@idCaja", idCaja),
                                                             new DbParameterDefinition(DbType.DateTime, "@fInicio", fechaInicio),
                                                             new DbParameterDefinition(DbType.DateTime, "@fFin", fechaFin)
                                                         };

                    using (IDataReader reader = conn.ExecuteProcedureReader("spObtenerListaEvMonsFiltros", parametros))
                    {
                        List<EvMon> lEvMons = new List<EvMon>();

                        while (reader.Read())
                        {
                            EvMon em = new EvMon();
                            em.idEvMon = reader.GetInt32(reader.GetOrdinal("id_evmoni"));
                            em.idSucursal = reader.GetInt32(reader.GetOrdinal("id_sucursal"));
                            em.idCaja = reader.GetInt32(reader.GetOrdinal("id_caja"));
                            em.idModulo = reader.GetInt32(reader.GetOrdinal("id_modulo"));
                            em.idNivelSeguridad = reader.GetInt32(reader.GetOrdinal("id_nivel_seguridad"));
                            em.intervalo = reader.GetInt32(reader.GetOrdinal("intervalo"));
                            em.idUsuarioLogueado = reader.GetInt32(reader.GetOrdinal("id_usuario_logueado"));
                            em.fechaInicio = reader.GetDateTime(reader.GetOrdinal("fecha_inicio"));
                            em.fechaFin = reader.GetDateTime(reader.GetOrdinal("fecha_fin"));
                            em.moduloNombre = reader.GetString(reader.GetOrdinal("descripcion"));
                            em.nivelSegNombre = reader.GetString(reader.GetOrdinal("nom_ns"));
                            em.usuarioNombre = reader.GetString(reader.GetOrdinal("nom_usu"));
                            em.numMons = reader.GetInt32(reader.GetOrdinal("num_mons"));

                            lEvMons.Add(em);
                        }

                        if (lEvMons.Count > 0)
                            result = new Result<List<EvMon>>(lEvMons, null);
                        else
                            result = new Result<List<EvMon>>(null, new Error(Errores.SIN_RESULTADOS, "Evmon: ListaFiltros"));
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Evmon: ListaFiltros", ex);
                result = new Result<List<EvMon>>(null, new Error(ex.Message, "Evmon: ListaFiltros"));
            }
            return result;
        }


        public Result<bool> eliminarMonitoreosPorMaxDias(int idSucursal, string origen)
        {
            Result<bool> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spEliminarMonitoreos",
                        new DbParameterDefinition(DbType.Int32, "@idSucursal", idSucursal),
                        new DbParameterDefinition(DbType.String, "@origen", origen)))
                    {
                        result = new Result<bool>(true, null);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Evmon: Eliminar", ex);
                result = new Result<bool>(false, new Error(ex.Message, "Evmon"));
            }
            return result;
        }
    }
}
