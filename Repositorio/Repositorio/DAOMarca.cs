using Core;
using Core.Modelos;
using System.Data.SqlClient;
using System.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Interfaces.Repositorio;
using Repositorio.Extensions.DatabaseExtensions;
using Core.Auxiliares;
using Core.Interfaces.Logger;


namespace Repositorio.Repositorio
{
    public class DAOMarca : IMarca
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<Marca> consultarPorClave(string clave)
        {
            Result<Marca> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_buscarMarcaPorClave",
                        new DbParameterDefinition(DbType.String, "@clave", clave)))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, clave);
                        int _idMarca;
                        string _clave;
                        string _descripcion;
                        DateTime _fechaAlta;
                        bool _activo;

                        int ordIdMarca = reader.GetOrdinal("id_marca");
                        int ordClave = reader.GetOrdinal("clave");
                        int ordDescripcion = reader.GetOrdinal("descripcion");
                        int ordFechaAlta = reader.GetOrdinal("fecha_alta");
                        int ordActivo = reader.GetOrdinal("activo");

                        Marca mar = null;
                        while (reader.Read())
                        {                            
                            _idMarca = reader.GetInt32(ordIdMarca);
                            _clave = reader.GetString(ordClave);
                            _descripcion = reader.GetString(ordDescripcion);
                            _fechaAlta = reader.GetDateTime(ordFechaAlta);
                            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));
                            mar = new Marca(_idMarca, _clave, _descripcion, _activo, _fechaAlta);
                            error = null;
                        }
                        result = new Result<Marca>(mar, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Marca: Consulta por clave", ex);
                result = new Result<Marca>(null, new Error(ex.Message, clave));
            }
            return result;
        }

        public Result<Marca> consultarPorDescripcion(string descripcion)
        {
            Result<Marca> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_buscarMarcaPorDescripcion",
                        new DbParameterDefinition(DbType.String, "@descripcion", descripcion)))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, descripcion);
                        int _idMarca;
                        string _clave;
                        string _descripcion;
                        DateTime _fechaAlta;
                        bool _activo;

                        int ordIdMarca = reader.GetOrdinal("id_marca");
                        int ordClave = reader.GetOrdinal("clave");
                        int ordDescripcion = reader.GetOrdinal("descripcion");
                        int ordFechaAlta = reader.GetOrdinal("fecha_alta");
                        int ordActivo = reader.GetOrdinal("activo");

                        Marca mar = null;
                        while (reader.Read())
                        {
                            _idMarca = reader.GetInt32(ordIdMarca);
                            _clave = reader.GetString(ordClave);
                            _descripcion = reader.GetString(ordDescripcion);
                            _fechaAlta = reader.GetDateTime(ordFechaAlta);
                            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));
                            mar = new Marca(_idMarca, _clave, _descripcion, _activo, _fechaAlta);
                            error = null;
                        }
                        result = new Result<Marca>(mar, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Marca: Consulta por descripcion", ex);
                result = new Result<Marca>(null, new Error(ex.Message, descripcion));
            }
            return result;
        }

        public Result<Marca> buscarPorId(int id)
        {
            Result<Marca> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_buscarMarcaPorId",
                        new DbParameterDefinition(DbType.String, "@id", id)))
                    {

                        Error error = new Error(Errores.SIN_RESULTADOS, "" + id);
                        int _idMarca;
                        string _clave;
                        string _descripcion;
                        DateTime _fechaAlta;
                        bool _activo;

                        int ordIdMarca = reader.GetOrdinal("id_marca");
                        int ordClave = reader.GetOrdinal("clave");
                        int ordDescripcion = reader.GetOrdinal("descripcion");
                        int ordFechaAlta = reader.GetOrdinal("fecha_alta");
                        int ordActivo = reader.GetOrdinal("activo");

                        Marca mar = null;

                        while (reader.Read())
                        {
                            _idMarca = reader.GetInt32(ordIdMarca);
                            _clave = reader.GetString(ordClave);
                            _descripcion = reader.GetString(ordDescripcion);
                            _fechaAlta = reader.GetDateTime(ordFechaAlta);
                            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));
                            mar = new Marca(_idMarca, _clave, _descripcion, _activo, _fechaAlta);
                            error = null;
                        }
                        result = new Result<Marca>(mar, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Marca: Consulta por id", ex);
                result = new Result<Marca>(null, new Error(ex.Message, "Marca: " + id));
            }
            return result;
        }

        public Result<List<Marca>> consultarCatalogoCompleto()
        {
            Result<List<Marca>> result = null;
            List<Marca> lm = new List<Marca>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_consultarCatalogoMarca"))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, "");
                        int _idMarca;
                        string _clave;
                        string _descripcion;
                        DateTime _fechaAlta;
                        bool _activo;

                        int ordIdMarca = reader.GetOrdinal("id_marca");
                        int ordClave = reader.GetOrdinal("clave");
                        int ordDescripcion = reader.GetOrdinal("descripcion");
                        int ordFechaAlta = reader.GetOrdinal("fecha_alta");
                        int ordActivo = reader.GetOrdinal("activo");

                        Marca mar = null;

                        while (reader.Read())
                        {
                            _idMarca = reader.GetInt32(ordIdMarca);
                            _clave = reader.GetString(ordClave);
                            _descripcion = reader.GetString(ordDescripcion);
                            _fechaAlta = reader.GetDateTime(ordFechaAlta);
                            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));
                            mar = new Marca(_idMarca, _clave, _descripcion, _activo, _fechaAlta);
                            error = null;
                            lm.Add(mar);
                        }
                        if (lm.Count > 0)
                            result = new Result<List<Marca>>(lm,error);
                        else
                            result = new Result<List<Marca>>(null, new Error(Errores.SIN_RESULTADOS, "MarcaConsultarCatalogoCompleto"));
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Marca: Catalogo completo", ex);
                result = new Result<List<Marca>>(null, new Error(ex.Message, "Marca" ));
            }
            return result;
        }

        public Result<int> guardar(Marca m)
        {
            Result<int> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_guardarMarca",
                        new DbParameterDefinition(DbType.String, "@clave", m.Clave),
                        new DbParameterDefinition(DbType.String, "@descripcion", m.Descripcion)))
                    {
                        while (reader.Read())
                        {
                            int _idMarca;
                            int ordIdMarca = reader.GetOrdinal("id_marca");
                            _idMarca = reader.GetInt32(ordIdMarca);
                            result = new Result<int>(_idMarca, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Marca: Guardar", ex);
                result = new Result<int>(0, new Error(ex.Message, "Marca"));
            }
            return result;
        }

        public Result<int> actualizar(Marca m, int idMarca)
        {
            Result<int> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_actualizarMarca",
                        new DbParameterDefinition(DbType.Int32, "@Id", idMarca),
                        new DbParameterDefinition(DbType.String, "@clave", m.Clave),
                        new DbParameterDefinition(DbType.String, "@descripcion", m.Descripcion),
                        new DbParameterDefinition(DbType.Byte, "@activo", m.Activo)))
                    {
                        while (reader.Read())
                        {
                            int _idMarca;
                            int ordIdMarca = reader.GetOrdinal("id_marca");
                            _idMarca = reader.GetInt32(ordIdMarca);
                            result = new Result<int>(_idMarca, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Marca: Actualizar", ex);
                result = new Result<int>(0, new Error(ex.Message, "Marca"));
            }
            return result;
        }
    }
}
