using Core.Interfaces.Repositorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Modelos;
using System.Data;
using System.Data.SqlClient;
using Repositorio.Extensions.DatabaseExtensions;
using Core.Auxiliares;
using Core.Interfaces.Logger;

namespace Repositorio.Repositorio
{
    public class DAOPerfil : IPerfilRepositorio
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<List<PerfilModuloPermiso>> consultarPermisosPerfil(int idPerfil)
        {
            Result<List<PerfilModuloPermiso>> result = null;
            List<PerfilModuloPermiso> lPermisosPerfil = new List<PerfilModuloPermiso>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaPermisosPerfil",
                        new DbParameterDefinition(DbType.String, "@idPerfil", idPerfil)))
                    {
                        Error error = new Error("No se encontraron registros.", "Perfil modulo permiso");
                        int _idPerfilModuloPermiso;
                        int _idModulo;
                        string _nombreModulo;
                        int _idPermiso;
                        string _nombrePermiso;
                        int _tipo;

                        int ordIdPerfilModuloPermiso = reader.GetOrdinal("idPerfilModuloPermiso");
                        int ordIdModulo = reader.GetOrdinal("idModulo");
                        int ordNombreModulo = reader.GetOrdinal("descripcionModulo");
                        int ordIdPermiso = reader.GetOrdinal("idPermiso");
                        int ordNombrePermiso = reader.GetOrdinal("descripcionPermiso");
                        int ordTipo = reader.GetOrdinal("tipo");

                        PerfilModuloPermiso pmp = null;
                        while (reader.Read())
                        {
                            _idPerfilModuloPermiso = reader.GetInt32(ordIdPerfilModuloPermiso);
                            _idModulo = reader.GetInt32(ordIdModulo);
                            _nombreModulo = reader.GetString(ordNombreModulo);
                            _idPermiso = reader.GetInt32(ordIdPermiso);
                            _nombrePermiso = reader.GetString(ordNombrePermiso);
                            _tipo = reader.GetInt32(ordTipo);

                            pmp = new PerfilModuloPermiso(_idModulo, _nombreModulo, _idPermiso, _nombrePermiso, _tipo);
                            lPermisosPerfil.Add(pmp);
                            error = null;
                        }
                        result = new Result<List<PerfilModuloPermiso>>(lPermisosPerfil, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Perfil: Consulta por permiso", ex);
                result = new Result<List<PerfilModuloPermiso>>(null, new Error(ex.Message, "Perfil modulo permiso"));
            }
            return result;
        }
        public Result<int> consultarIDPerfil(string nombre) {
            Result<int> result = null;
            int idPerfil = 0;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaIdPerfilPorNombre",
                        new DbParameterDefinition(DbType.String, "@nombre", nombre)))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, "ID perfil por nombre");

                        int ordIdPerfil = reader.GetOrdinal("id_perfil");

                        while (reader.Read())
                        {
                            idPerfil = reader.GetInt32(ordIdPerfil);
                            error = null;
                        }
                        result = new Result<int>(idPerfil, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Perfil: Consulta por id", ex);
                result = new Result<int>(-1, new Error(ex.Message, "Perfil modulo permiso"));
            }
            return result;
        }


        public Result<List<Perfil>> consultarCatalogoCompleto()
        {
            Result<List<Perfil>> result = null;
            List<Perfil> lPerfiles = new List<Perfil>();
            Perfil perfil;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaCatalogoCompletoPerfil"))
                    {
                        Error error = new Error("No se encontraron registros.", "Catalogo Perfil Completo");

                        int ordIdPerfil = reader.GetOrdinal("id_perfil");
                        int ordNombre = reader.GetOrdinal("nombre");

                        int idPerfil;
                        string nombre;

                        while (reader.Read())
                        {
                            idPerfil = reader.GetInt32(ordIdPerfil);
                            nombre = reader.GetString(ordNombre);
                            perfil = new Perfil(idPerfil, nombre);
                            lPerfiles.Add(perfil);
                            error = null;
                        }
                        result = new Result<List<Perfil>>(lPerfiles, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Perfil: Catalogo completo", ex);
                result = new Result<List<Perfil>>(null, new Error(ex.Message, "Catalogo Perfil Completo"));
            }
            return result;
        }


        public Result<Perfil> consultarPerfilPorID(int id)
        {
            Result<Perfil> result = null;
            Perfil perfil;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaPerfilPorId",
                        new DbParameterDefinition(DbType.String, "@idPerfil", id)))
                    {

                        int ordIdPerfil = reader.GetOrdinal("id_perfil");
                        int ordNombre = reader.GetOrdinal("nombre");

                        int idPerfil;
                        string nombre;

                        if (reader.Read())
                        {
                            idPerfil = reader.GetInt32(ordIdPerfil);
                            nombre = reader.GetString(ordNombre);
                            perfil = new Perfil(idPerfil, nombre);
                            result = new Result<Perfil>(perfil, null);
                        }
                        else {
                            result = new Result<Perfil>(null, new Error("No se encontraron registros.", "ID perfil por nombre"));
                        }
                        
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Perfil: Consulta por id", ex);
                result = new Result<Perfil>(null, new Error(ex.Message, "Perfil modulo permiso"));
            }
            return result;
        }
        /// <summary>
        /// Guardar perfil.
        /// </summary>
        /// <param name="nombre"></param>
        /// <returns></returns>
        public Result<int> guardarPerfil(string nombre)
        {
            Result<int> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spGuardarPerfil",
                        new DbParameterDefinition(DbType.String, "@nombre", nombre)))
                    {
                        if (reader.Read())
                        {
                            int idPerfil = reader.GetInt32(reader.GetOrdinal("id_perfil"));
                            result = new Result<int>(idPerfil, null);
                        }
                        else
                            result = new Result<int>(0, new Error(Errores.SIN_GUARDAR, "Guardar Perfil"));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Perfil: Gaurdar", e);
                result = new Result<int>(0, new Error(e.Message, "Guardar Perfil"));
            }
            return result;
        }
    }
}
