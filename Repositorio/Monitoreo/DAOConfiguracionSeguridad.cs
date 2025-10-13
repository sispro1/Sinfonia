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
    public class DAOConfiguracionSeguridad: IConfiguracionSeguridad
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<ConfiguracionSeguridad> obtenerConfiguracionSeguridad(int idSucursal)
        {
            Result<ConfiguracionSeguridad> result = null;
            ConfiguracionSeguridad configuracion;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultarConfiguracionSeguridad",
                        new DbParameterDefinition(DbType.Int32, "@idSucursal", idSucursal)))
                    {
                        if (reader.Read())
                        {
                            configuracion = new ConfiguracionSeguridad();
                            configuracion.idConfiguracionSeguridad = reader.GetInt32(reader.GetOrdinal("id_configuracion_seguridad"));
                            configuracion.idSucursal = reader.GetInt32(reader.GetOrdinal("id_sucursal"));
                            configuracion.monitoreoActivo = reader.GetBoolean(reader.GetOrdinal("monitoreo_activo"));
                            configuracion.forzarModulos = reader.GetBoolean(reader.GetOrdinal("forzar_modulos"));
                            configuracion.formatoMonitoreo = reader.GetString(reader.GetOrdinal("formato_monitoreo"));
                            configuracion.maxDiasAlmacenados = reader.GetInt32(reader.GetOrdinal("max_dias_almacenados"));
                            configuracion.ultimaModificacion = reader.GetDateTime(reader.GetOrdinal("ultima_modificacion"));
                            configuracion.modificadoPor = reader.GetInt32(reader.GetOrdinal("modificado_por"));

                            result = new Result<ConfiguracionSeguridad>(configuracion, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("ConsifuracionSeguridad: Consultar", ex);
                result = new Result<ConfiguracionSeguridad>(null, new Error(ex.Message, "ConsifuracionSeguridad"));
            }
            return result;
        }

        public Result<int> upsertConfiguracionSeguridad(ConfiguracionSeguridad config) {
            Result<int> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spUpsertConfiguracionSeguridad",
                        new DbParameterDefinition(DbType.Int32, "@idConfiguracionSeguridad", config.idConfiguracionSeguridad),
                        new DbParameterDefinition(DbType.Int32, "@idSucursal", config.idSucursal),
                        new DbParameterDefinition(DbType.Boolean, "@monitoreoActivo", config.monitoreoActivo),
                        new DbParameterDefinition(DbType.Boolean, "@forzarModulos", config.forzarModulos),
                        new DbParameterDefinition(DbType.String, "@formatoMonitoreo", config.formatoMonitoreo),
                        new DbParameterDefinition(DbType.Int32, "@maxDiasAlmacenados", config.maxDiasAlmacenados),
                        new DbParameterDefinition(DbType.Int32, "@modificadoPor", config.modificadoPor)))
                    {
                        if (reader.Read())
                        {
                            int id = reader.GetInt32(reader.GetOrdinal("id_configuracion_seguridad"));

                            result = new Result<int>(id, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("ConsifuracionSeguridad: Consultar", ex);
                result = new Result<int>(0, new Error(ex.Message, "ConsifuracionSeguridad"));
            }
            return result;
        }
    }
}
