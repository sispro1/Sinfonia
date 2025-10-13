using Core.Auxiliares;
using Core.Interfaces.Logger;
using Core.Interfaces.Permisos;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Repositorio.Permisos
{
    public class DAOPermisos : IPermisos
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<int> guardarPermiso(int modulo, int permiso, int perfil)
        {
            Result<int> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spGuardarPermiso",
                        new DbParameterDefinition(DbType.String, "@idModulo", modulo),
                        new DbParameterDefinition(DbType.String, "@idPermiso", permiso),
                        new DbParameterDefinition(DbType.String, "@idPerfil", perfil)))
                    {
                        Error error = new Error("No se encontraron registros.", "");
                        int _idPermiso_perfil_modulo;

                        int ordIdPermiso_perfil_modulo = reader.GetOrdinal("id_perfil_modulo_permiso");

                        while (reader.Read())
                        {
                            _idPermiso_perfil_modulo = reader.GetInt32(ordIdPermiso_perfil_modulo);
                            result = new Result<int>(_idPermiso_perfil_modulo, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Permisos: Guardar permiso", ex);
                result = new Result<int>(0, new Error(ex.Message, "Permisos"));
            }
            return result;
        }
        public Result<int> guardarPermisoDesdePerfil(string modulo, string permiso, int perfil)
        {
            Result<int> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spGuardarPermisoDesdePerfil",
                        new DbParameterDefinition(DbType.String, "@descripcionModulo", modulo),
                        new DbParameterDefinition(DbType.String, "@descripcionPermiso", permiso),
                        new DbParameterDefinition(DbType.Int32, "@idPerfil", perfil)))
                    {
                        Error error = new Error("No se encontraron registros.", "");
                        int _idPermiso_perfil_modulo;

                        int ordIdPermiso_perfil_modulo = reader.GetOrdinal("id_perfil_modulo_permiso");

                        while (reader.Read())
                        {
                            _idPermiso_perfil_modulo = reader.GetInt32(ordIdPermiso_perfil_modulo);
                            result = new Result<int>(_idPermiso_perfil_modulo, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Permisos: Guardar permiso desde perfil", ex);
                result = new Result<int>(0, new Error(ex.Message, "Permisos"));
            }
            return result;
        }
        public Result<bool> eliminarPermiso(string descripcionModulo, string descripcionPermiso, int idPerfil)
        {
            Result<bool> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    int filasAfectadas = conn.ExecuteProcedureNonQuery("spEliminarPermiso",
                        new DbParameterDefinition(DbType.String, "@descripcionModulo", descripcionModulo),
                        new DbParameterDefinition(DbType.String, "@descripcionPermiso", descripcionPermiso),
                        new DbParameterDefinition(DbType.Int32, "@idPerfil", idPerfil));
                    if (filasAfectadas > 0)
                        result = new Result<bool>(true, null);
                    else
                        result = new Result<bool>(false, new Error(Errores.SIN_ACTUALIZAR, "EliminarPermiso"));
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Permisos: Eliminar permiso", ex);
                result = new Result<bool>(false, new Error(ex.Message, "EliminarPermiso"));
            }
            return result;
        }
    }
}
