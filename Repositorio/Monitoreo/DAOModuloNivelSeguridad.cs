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
using System.Threading;

namespace Repositorio.Monitoreo
{
    public class DAOModuloNivelSeguridad: IModuloNivelSeguridad
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<ModuloNivelSeguridad> obtenerModuloNivelSeguridad(int idModulo)
        {
            Result<ModuloNivelSeguridad> result = new Result<ModuloNivelSeguridad>(null, new Error(Errores.SIN_RESULTADOS, "Obtener Modulo nivel seguridad"));
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaModuloNivelSeguridad",
                        new DbParameterDefinition(DbType.Int32, "@idModulo", idModulo)))
                    {
                        if (reader.Read())
                        {
                            ModuloNivelSeguridad mod = new ModuloNivelSeguridad();
                            mod.idNivelSeguridad = reader.GetInt32(reader.GetOrdinal("id_nivel_seguridad"));
                            mod.idModulo = reader.GetInt32(reader.GetOrdinal("id_modulo"));
                            mod.segundosPorFoto = reader.GetInt32(reader.GetOrdinal("intervalo_toma"));
                            result = new Result<ModuloNivelSeguridad>(mod, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("ModuloNivelSeguridad: Cosnultar", ex);
                result = new Result<ModuloNivelSeguridad>(null, new Error(ex.Message, "ModuloNivelSeguridad"));
            }
            return result;
        }

        public Result<List<ModuloNivelSeguridad>> obtenerListaModuloNivelSeguridad(int idSucursal)
        {
            Result<List<ModuloNivelSeguridad>> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spObtenerListaModuloNivelSeguridad",
                        new DbParameterDefinition(DbType.Int32, "@idSucursal", idSucursal)))
                    {
                        List<ModuloNivelSeguridad> lMNs = new List<ModuloNivelSeguridad>();

                        while (reader.Read())
                        {
                            ModuloNivelSeguridad mod = new ModuloNivelSeguridad();
                            mod.idNivelSeguridad = reader.GetInt32(reader.GetOrdinal("id_nivel_seguridad"));
                            mod.idModulo = reader.GetInt32(reader.GetOrdinal("id_modulo"));
                            mod.descripcion = reader.GetString(reader.GetOrdinal("descripcion"));

                            lMNs.Add(mod);
                        }

                        if (lMNs.Count > 0)
                            result = new Result<List<ModuloNivelSeguridad>>(lMNs, null);
                        else
                            result = new Result<List<ModuloNivelSeguridad>>(null, new Error(Errores.SIN_RESULTADOS, "ModuloNivelSeguridad: CosnultarLista"));
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("ModuloNivelSeguridad: CosnultarLista", ex);
                result = new Result<List<ModuloNivelSeguridad>>(null, new Error(ex.Message, "ModuloNivelSeguridad: CosnultarLista"));
            }
            return result;
        }

        public Result<bool> actualizarModuloNivelSeguridad(int idModulo, int idNivelSeguridad, int idSucursal)
        {
            Result<bool> result = new Result<bool>(false, new Error(Errores.SIN_RESULTADOS, "Actualizar Modulo nivel seguridad"));
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    DbParameterDefinition[] parametros = {
                                                             new DbParameterDefinition(DbType.Int32, "@idMod", idModulo),
                                                             new DbParameterDefinition(DbType.Int32, "@idNivSeg", idNivelSeguridad),
                                                             new DbParameterDefinition(DbType.Int32, "@idSucursal", idSucursal)
                                                         };
                    int filasAfectadas = conn.ExecuteProcedureNonQuery("spActualizarModuloNivelSeguridad", parametros);
                    if (filasAfectadas > 0)
                        result = new Result<bool>(true, null);
                    else
                        result = new Result<bool>(false, new Error(Errores.SIN_ACTUALIZAR, "ModuloNivelSeguridad: Actualizar"));
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("ModuloNivelSeguridad: Actualizar", ex);
                result = new Result<bool>(false, new Error(ex.Message, "ModuloNivelSeguridad: Actualizar"));
            }
            return result;
        }
    }
}
