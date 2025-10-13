using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Repositorio.Extensions.DatabaseExtensions;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Core.Auxiliares;
using Core.Interfaces.Logger;

namespace Repositorio.Repositorio
{
    public class DAOCategoria : ICategoriaRepositorio
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<Categoria> consultarPorClave(string clave)
        {
            Result<Categoria> result;
            string mensaje;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaCategoriaPorClave", new DbParameterDefinition(DbType.String, "@clave", clave)))
                    {
                        if (reader.Read())
                        {
                            Categoria categoria;
                            int _idCategoria;
                            string _clave;
                            string _descripcion;
                            DateTime _fechaAlta;
                            bool _activo;

                            int ordIdCategoria = reader.GetOrdinal("id_categoria");
                            int ordClave = reader.GetOrdinal("clave");
                            int ordDescripcion = reader.GetOrdinal("descripcion");
                            int ordFechaAlta = reader.GetOrdinal("fecha_Alta");
                            int ordActivo = reader.GetOrdinal("activo");

                            _idCategoria = reader.GetInt32(ordIdCategoria);
                            _clave = reader.GetString(ordClave);
                            _descripcion = reader.GetString(ordDescripcion);
                            _fechaAlta = reader.GetDateTime(ordFechaAlta);
                            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));

                            categoria = new Categoria(_idCategoria, _clave, _descripcion, _fechaAlta, _activo);
                            result = new Result<Categoria>(categoria, null);
                        }
                        else
                        {
                            mensaje = Errores.SIN_RESULTADOS;
                            result = new Result<Categoria>(null, new Error(mensaje, "Categoria"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Categoria: Consulta por clave", ex);
                mensaje = ex.Message;
                result = new Result<Categoria>(null, new Error(mensaje, "Categoria"));
            }
            return result;
        }

        public Result<Categoria> consultarPorDescripcion(string descripcion)
        {
            Result<Categoria> result;
            string mensaje;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaCategoriaPorDescripcion", new DbParameterDefinition(DbType.String, "@descripcion", descripcion)))
                    {
                        if (reader.Read())
                        {
                            Categoria categoria;
                            int _idCategoria;
                            string _clave;
                            string _descripcion;
                            DateTime _fechaAlta;
                            bool _activo;

                            int ordIdCategoria = reader.GetOrdinal("id_categoria");
                            int ordClave = reader.GetOrdinal("clave");
                            int ordDescripcion = reader.GetOrdinal("descripcion");
                            int ordFechaAlta = reader.GetOrdinal("fecha_Alta");
                            int ordActivo = reader.GetOrdinal("activo");

                            _idCategoria = reader.GetInt32(ordIdCategoria);
                            _clave = reader.GetString(ordClave);
                            _descripcion = reader.GetString(ordDescripcion);
                            _fechaAlta = reader.GetDateTime(ordFechaAlta);
                            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));

                            categoria = new Categoria(_idCategoria, _clave, _descripcion, _fechaAlta, _activo);
                            result = new Result<Categoria>(categoria, null);
                        }
                        else
                        {
                            mensaje = Errores.SIN_RESULTADOS;
                            result = new Result<Categoria>(null, new Error(mensaje, "Categoria"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Categoria: Consulta por descripcion", ex);
                mensaje = ex.Message;
                result = new Result<Categoria>(null, new Error(mensaje, "Categoria"));
            }
            return result;
        }

        public Result<Categoria> consultarPorId(int id)
        {
            Result<Categoria> result;
            string mensaje;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaCategoriaPorId", new DbParameterDefinition(DbType.Int32, "@id", id)))
                    {
                        if (reader.Read())
                        {
                            Categoria categoria;
                            int _idCategoria;
                            string _clave;
                            string _descripcion;
                            DateTime _fechaAlta;
                            bool _activo;

                            int ordIdCategoria = reader.GetOrdinal("id_categoria");
                            int ordClave = reader.GetOrdinal("clave");
                            int ordDescripcion = reader.GetOrdinal("descripcion");
                            int ordFechaAlta = reader.GetOrdinal("fecha_Alta");
                            int ordActivo = reader.GetOrdinal("activo");

                            _idCategoria = reader.GetInt32(ordIdCategoria);
                            _clave = reader.GetString(ordClave);
                            _descripcion = reader.GetString(ordDescripcion);
                            _fechaAlta = reader.GetDateTime(ordFechaAlta);
                            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));

                            categoria = new Categoria(_idCategoria, _clave, _descripcion, _fechaAlta, _activo);
                            result = new Result<Categoria>(categoria, null);
                        }
                        else
                        {
                            mensaje = Errores.SIN_RESULTADOS;
                            result = new Result<Categoria>(null, new Error(mensaje, "Categoria"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Categoria: Consulta por id", ex);
                mensaje = ex.Message;
                result = new Result<Categoria>(null, new Error(mensaje, "Categoria"));
            }
            return result;
        }

        public Result<List<Categoria>> consultarCatalogoCompleto()
        {
            Result<List<Categoria>> result;
            string mensaje;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaCatalogoCompletoCategoria"))
                    {
                        List<Categoria> lstCategorias = new List<Categoria>();
                        Categoria categoria;
                        int _idCategoria;
                        string _clave;
                        string _descripcion;
                        DateTime _fechaAlta;
                        bool _activo;
                        while (reader.Read())
                        {
                            int ordIdCategoria = reader.GetOrdinal("id_categoria");
                            int ordClave = reader.GetOrdinal("clave");
                            int ordDescripcion = reader.GetOrdinal("descripcion");
                            int ordFechaAlta = reader.GetOrdinal("fecha_Alta");
                            int ordActivo = reader.GetOrdinal("activo");

                            _idCategoria = reader.GetInt32(ordIdCategoria);
                            _clave = reader.GetString(ordClave);
                            _descripcion = reader.GetString(ordDescripcion);
                            _fechaAlta = reader.GetDateTime(ordFechaAlta);
                            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));

                            categoria = new Categoria(_idCategoria, _clave, _descripcion, _fechaAlta, _activo);
                            lstCategorias.Add(categoria);
                        }
                        if (lstCategorias.Count > 0)
                            result = new Result<List<Categoria>>(lstCategorias, null);
                        else
                            result = new Result<List<Categoria>>(null, new Error(Errores.SIN_RESULTADOS, "CategoríaConsultarCatalogoCompleto"));
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Categoria: Catalogo completo", ex);
                mensaje = ex.Message;
                result = new Result<List<Categoria>>(null, new Error(mensaje, "Categoria"));
            }
            return result;
        }

        public Result<int> guardar(Categoria categoria)
        {
            Result<int> result = null;
            string mensaje;
            int idCategoria;
            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.String, "@clave", categoria.clave),
                                                       new DbParameterDefinition(DbType.String, "@descripcion", categoria.descripcion)
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spGuardaCategoria", dbParametros))
                    {
                        if (reader.Read())
                        {
                            idCategoria = obetenerIdCategoriaDelReader(reader);
                            result = new Result<int>(idCategoria, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Categoria: Guardar", ex);
                mensaje = ex.Message;
                result = new Result<int>(0, new Error(mensaje, "Categoria"));
            }
            return result;
        }

        public Result<int> actualizar(Categoria categoria , int _idCategoria)
        {
            Result<int> result = null;
            string mensaje;
            int idCategoria;
            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.Int32, "@id", _idCategoria),
                                                       new DbParameterDefinition(DbType.String, "@clave", categoria.clave),
                                                       new DbParameterDefinition(DbType.String, "@descripcion", categoria.descripcion),
                                                       new DbParameterDefinition(DbType.Boolean, "@activo", categoria.activo)
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spActualizaCategoria", dbParametros))
                    {
                        if (reader.Read())
                        {
                            idCategoria = obetenerIdCategoriaDelReader(reader);
                            result = new Result<int>(idCategoria, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Categoria: Actualizar", ex);
                mensaje = ex.Message;
                result = new Result<int>(0, new Error(mensaje, "Categoria"));
            }
            return result;
        }

        private int obetenerIdCategoriaDelReader(IDataReader reader)
        {
            int _idCategoria = 0;
            while (reader.Read())
            {
                int ordIdCategoria = reader.GetOrdinal("id_categoria");
                _idCategoria = reader.GetInt32(ordIdCategoria);
            }
            return _idCategoria;
        }
    }
}
