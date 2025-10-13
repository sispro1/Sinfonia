using Core;
using Core.Modelos;
using Core.Interfaces.Autorizaciones;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using Core.Interfaces.Repositorio;
using Core.Auxiliares;
using Core.Interfaces.Logger;

namespace Repositorio.Repositorio
{
    public class DAOAgrupadorArticulo : IAgrupadorArticulo
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<AgrupadorArticulo> consultarPorClave(string clave)
        {

            Result<AgrupadorArticulo> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_buscarAgrupadoArticuloPorClave",
                        new DbParameterDefinition(DbType.String, "@clave", clave)))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, clave);
                        int _idAgrupadorArticulo;
                        int _idFamilia;
                        string _clave;
                        string _descripcion;
                        DateTime _fechaAlta;
                        bool _alta;

                        int ordIdAgrupadorArticulo = reader.GetOrdinal("id_agrupador_articulo");
                        int ordIdFamilia = reader.GetOrdinal("id_familia");
                        int ordClave = reader.GetOrdinal("clave");
                        int ordDescripcion = reader.GetOrdinal("descripcion");
                        int ordFechaAlta = reader.GetOrdinal("fecha_alta");
                        int ordActivo = reader.GetOrdinal("alta");

                        AgrupadorArticulo agrArt = null;
                        while (reader.Read())
                        {
                            _idAgrupadorArticulo = reader.GetInt32(ordIdAgrupadorArticulo);
                            _idFamilia = reader.GetInt32(ordIdFamilia);
                            _clave = reader.GetString(ordClave);
                            _descripcion = reader.GetString(ordDescripcion);
                            _fechaAlta = reader.GetDateTime(ordFechaAlta);
                            _alta = Convert.ToBoolean(reader.GetByte(ordActivo));
                            agrArt = new AgrupadorArticulo(_idAgrupadorArticulo, _idFamilia, _clave, _descripcion, _fechaAlta, _alta);
                            error = null;
                        }
                        result = new Result<AgrupadorArticulo>(agrArt, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Agrupador Articulo: Consulta por clave", ex);
                result = new Result<AgrupadorArticulo>(null, new Error(ex.Message, clave));
            }
            return result;
        }

        public Result<AgrupadorArticulo> consultarPorDescripcion(string descripcion)
        {
            Result<AgrupadorArticulo> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_buscarAgrupadoArticuloPorDescripcion",
                        new DbParameterDefinition(DbType.String, "@descripcion", descripcion)))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, descripcion);
                        int _idAgrupadorArticulo;
                        int _idFamilia;
                        string _clave;
                        string _descripcion;
                        DateTime _fechaAlta;
                        bool _alta;

                        int ordIdAgrupadorArticulo = reader.GetOrdinal("id_agrupador_articulo");
                        int ordIdFamilia = reader.GetOrdinal("id_familia");
                        int ordClave = reader.GetOrdinal("clave");
                        int ordDescripcion = reader.GetOrdinal("descripcion");
                        int ordFechaAlta = reader.GetOrdinal("fecha_alta");
                        int ordActivo = reader.GetOrdinal("alta");

                        AgrupadorArticulo agrArt = null;
                        while (reader.Read())
                        {
                            _idAgrupadorArticulo = reader.GetInt32(ordIdAgrupadorArticulo);
                            _idFamilia = reader.GetInt32(ordIdFamilia);
                            _clave = reader.GetString(ordClave);
                            _descripcion = reader.GetString(ordDescripcion);
                            _fechaAlta = reader.GetDateTime(ordFechaAlta);
                            _alta = Convert.ToBoolean(reader.GetByte(ordActivo));
                            agrArt = new AgrupadorArticulo(_idAgrupadorArticulo, _idFamilia, _clave, _descripcion, _fechaAlta, _alta);
                            error = null;
                        }
                        result = new Result<AgrupadorArticulo>(agrArt, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Agrupador Articulo: Consulta por descripcion", ex);
                result = new Result<AgrupadorArticulo>(null, new Error(ex.Message, descripcion));
            }
            return result;
        }

        public Result<AgrupadorArticulo> consultarPorId(int id)
        {
            Result<AgrupadorArticulo> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_buscarAgrupadoArticuloPorID",
                        new DbParameterDefinition(DbType.String, "@id", id)))
                    {

                        Error error = new Error(Errores.SIN_RESULTADOS, "" + id);
                        int _idAgrupadorArticulo;
                        int _idFamilia;
                        string _clave;
                        string _descripcion;
                        DateTime _fechaAlta;
                        bool _alta;

                        int ordIdAgrupadorArticulo = reader.GetOrdinal("id_agrupador_articulo");
                        int ordIdFamilia = reader.GetOrdinal("id_familia");
                        int ordClave = reader.GetOrdinal("clave");
                        int ordDescripcion = reader.GetOrdinal("descripcion");
                        int ordFechaAlta = reader.GetOrdinal("fecha_alta");
                        int ordActivo = reader.GetOrdinal("alta");

                        AgrupadorArticulo agrArt = null;
                        while (reader.Read())
                        {
                            _idAgrupadorArticulo = reader.GetInt32(ordIdAgrupadorArticulo);
                            _idFamilia = reader.GetInt32(ordIdFamilia);
                            _clave = reader.GetString(ordClave);
                            _descripcion = reader.GetString(ordDescripcion);
                            _fechaAlta = reader.GetDateTime(ordFechaAlta);
                            _alta = Convert.ToBoolean(reader.GetByte(ordActivo));
                            agrArt = new AgrupadorArticulo(_idAgrupadorArticulo, _idFamilia, _clave, _descripcion, _fechaAlta, _alta);
                            error = null;

                        }
                        result = new Result<AgrupadorArticulo>(agrArt, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Agrupador Articulo: Consulta por id", ex);
                result = new Result<AgrupadorArticulo>(null, new Error(ex.Message, "Agrupador: " + id));
            }
            return result;
        }

        public Result<List<AgrupadorArticulo>> consultarCatalogoCompleto()
        {
            Result<List<AgrupadorArticulo>> result = null;
            List<AgrupadorArticulo> lm = new List<AgrupadorArticulo>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_ConsultarCatalogoAgrupadorArticulo"))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, "");
                        int _idAgrupadorArticulo;
                        int _idFamilia;
                        string _clave;
                        string _descripcion;
                        DateTime _fechaAlta;
                        bool _alta;

                        int ordIdAgrupadorArticulo = reader.GetOrdinal("id_agrupador_articulo");
                        int ordIdFamilia = reader.GetOrdinal("id_familia");
                        int ordClave = reader.GetOrdinal("clave");
                        int ordDescripcion = reader.GetOrdinal("descripcion");
                        int ordFechaAlta = reader.GetOrdinal("fecha_alta");
                        int ordActivo = reader.GetOrdinal("alta");


                        while (reader.Read())
                        {
                            AgrupadorArticulo agrArt;
                            _idAgrupadorArticulo = reader.GetInt32(ordIdAgrupadorArticulo);
                            _idFamilia = reader.GetInt32(ordIdFamilia);
                            _clave = reader.GetString(ordClave);
                            _descripcion = reader.GetString(ordDescripcion);
                            _fechaAlta = reader.GetDateTime(ordFechaAlta);
                            _alta = Convert.ToBoolean(reader.GetByte(ordActivo));
                            error = null;
                            agrArt = new AgrupadorArticulo(_idAgrupadorArticulo, _idFamilia, _clave, _descripcion, _fechaAlta, _alta);
                            lm.Add(agrArt);
                        }
                        result = new Result<List<AgrupadorArticulo>>(lm, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Agrupador Articulo: Catalogo completo", ex);
                result = new Result<List<AgrupadorArticulo>>(null, new Error(ex.Message, "Agrupador Articulo"));
            }
            return result;
        }

        public Result<int> guardar(AgrupadorArticulo art)
        {
            Result<int> result = null;
            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.Int32, "@idFamilia", art.IdFamilia),
                                                       new DbParameterDefinition(DbType.String, "@clave", art.Clave),
                                                       new DbParameterDefinition(DbType.String, "@descripcion", art.Descripcion)
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_guardarAgrupadorArticulo", dbParametros))
                    {
                        while (reader.Read())
                        {
                            int _idAgrupadorArticulo;
                            int ordIdAgrupadorArticulo = reader.GetOrdinal("id_agrupador_articulo");
                            _idAgrupadorArticulo = reader.GetInt32(ordIdAgrupadorArticulo);
                            result = new Result<int>(_idAgrupadorArticulo, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Agrupador Articulo: Guardar", ex);
                result = new Result<int>(0, new Error(ex.Message, "Agrupador Articulo"));
            }
            return result;
        }

        public Result<int> actualizar(AgrupadorArticulo art, int idAgrupador)
        {
            Result<int> result = null;
            DbParameterDefinition[] dbParametros = {   new DbParameterDefinition(DbType.Int32, "@id", idAgrupador),
                                                       new DbParameterDefinition(DbType.String, "@clave", art.Clave),
                                                       new DbParameterDefinition(DbType.String, "@descripcion", art.Descripcion),
                                                       new DbParameterDefinition(DbType.Int32, "@idFamilia", art.IdFamilia),
                                                       new DbParameterDefinition(DbType.Int32, "@alta", art.Alta)
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_actualizaAgrupadorArticulo", dbParametros))
                    {
                        while (reader.Read())
                        {
                            int _idAgrupadorArticulo;
                            int ordIdAgrupadorArticulo = reader.GetOrdinal("id_agrupador_articulo");
                            _idAgrupadorArticulo = reader.GetInt32(ordIdAgrupadorArticulo);
                            result = new Result<int>(_idAgrupadorArticulo, null);

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Agrupador Articulo: Actualizar", ex);
                result = new Result<int>(0, new Error(ex.Message, "Agrupador Articulo"));
            }
            return result;
        }
        public Result<List<AgrupadorArticulo>> consultarCatalogoPorFamilia(int idFamilia)
        {
            Result<List<AgrupadorArticulo>> result = null;
            List<AgrupadorArticulo> lm = new List<AgrupadorArticulo>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_buscarAgrupadoArticuloPorFamilia",
                        new DbParameterDefinition(DbType.Int32, "@id", idFamilia)))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, "");
                        int _idAgrupadorArticulo;
                        int _idFamilia;
                        string _clave;
                        string _descripcion;
                        DateTime _fechaAlta;
                        bool _alta;

                        int ordIdAgrupadorArticulo = reader.GetOrdinal("id_agrupador_articulo");
                        int ordIdFamilia = reader.GetOrdinal("id_familia");
                        int ordClave = reader.GetOrdinal("clave");
                        int ordDescripcion = reader.GetOrdinal("descripcion");
                        int ordFechaAlta = reader.GetOrdinal("fecha_alta");
                        int ordActivo = reader.GetOrdinal("alta");


                        while (reader.Read())
                        {
                            AgrupadorArticulo agrArt;
                            _idAgrupadorArticulo = reader.GetInt32(ordIdAgrupadorArticulo);
                            _idFamilia = reader.GetInt32(ordIdFamilia);
                            _clave = reader.GetString(ordClave);
                            _descripcion = reader.GetString(ordDescripcion);
                            _fechaAlta = reader.GetDateTime(ordFechaAlta);
                            _alta = Convert.ToBoolean(reader.GetByte(ordActivo));
                            error = null;
                            agrArt = new AgrupadorArticulo(_idAgrupadorArticulo, _idFamilia, _clave, _descripcion, _fechaAlta, _alta);
                            lm.Add(agrArt);
                        }
                        result = new Result<List<AgrupadorArticulo>>(lm, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Agrupador Articulo: Catalogo completo", ex);
                result = new Result<List<AgrupadorArticulo>>(null, new Error(ex.Message, "Agrupador Articulo"));
            }
            return result;
        }
    }
}
