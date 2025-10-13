using Core.Interfaces.Repositorio;
using Core.Modelos;
using System;
using Core;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using Repositorio.Extensions.DatabaseExtensions;
using System.Data;
using Core.Auxiliares;
using Core.Interfaces.Logger;

namespace Repositorio.Repositorio
{
    public class DAOSubmarca : ISubmarca
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<Submarca> consultarPorClave(string clave)
        {
            Result<Submarca> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_buscarSubMarcaPorClave",
                        new DbParameterDefinition(DbType.String, "@clave", clave)))
                    {

                        Error error = new Error(Errores.SIN_RESULTADOS, clave);
                        int _idSubMarca;
                        int _idMarca;
                        string _clave;
                        string _descripcion;
                        DateTime _fechaAlta;
                        bool _activo;

                        int ordIdSubMarca = reader.GetOrdinal("id_submarca");
                        int ordIdMarca = reader.GetOrdinal("id_marca");
                        int ordClave = reader.GetOrdinal("clave");
                        int ordDescripcion = reader.GetOrdinal("descripcion");
                        int ordFechaAlta = reader.GetOrdinal("fecha_alta");
                        int ordActivo = reader.GetOrdinal("activo");

                        Submarca submar = null;
                        while (reader.Read())
                        {
                            _idSubMarca = reader.GetInt32(ordIdSubMarca);
                            _idMarca = reader.GetInt32(ordIdMarca);
                            _clave = reader.GetString(ordClave);
                            _descripcion = reader.GetString(ordDescripcion);
                            _fechaAlta = reader.GetDateTime(ordFechaAlta);
                            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));
                            submar = new Submarca(_idSubMarca, _idMarca, _clave, _descripcion, _fechaAlta, _activo);
                            error = null;
                        }
                        result = new Result<Submarca>(submar, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Submarca: Consulta por clave", ex);
                result = new Result<Submarca>(null, new Error(ex.Message, clave));
            }
            return result;
        }

        public Result<Submarca> consultarPorDescripcion(string descripcion)
        {
            Result<Submarca> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_buscarSubMarcaPorDescripcion",
                        new DbParameterDefinition(DbType.String, "@descripcion", descripcion)))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, descripcion);
                        int _idSubMarca;
                        int _idMarca;
                        string _clave;
                        string _descripcion;
                        DateTime _fechaAlta;
                        bool _activo;

                        int ordIdSubMarca = reader.GetOrdinal("id_submarca");
                        int ordIdMarca = reader.GetOrdinal("id_marca");
                        int ordClave = reader.GetOrdinal("clave");
                        int ordDescripcion = reader.GetOrdinal("descripcion");
                        int ordFechaAlta = reader.GetOrdinal("fecha_alta");
                        int ordActivo = reader.GetOrdinal("activo");

                        Submarca submar = null;
                        while (reader.Read())
                        {
                            _idSubMarca = reader.GetInt32(ordIdSubMarca);
                            _idMarca = reader.GetInt32(ordIdMarca);
                            _clave = reader.GetString(ordClave);
                            _descripcion = reader.GetString(ordDescripcion);
                            _fechaAlta = reader.GetDateTime(ordFechaAlta);
                            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));
                            submar = new Submarca(_idSubMarca, _idMarca, _clave, _descripcion, _fechaAlta, _activo);
                            error = null;
                        }
                        result = new Result<Submarca>(submar, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Submarca: Consulta por descripcion", ex);
                result = new Result<Submarca>(null, new Error(ex.Message, descripcion));
            }
            return result;
        }

        public Result<Submarca> consultarPorId(int id)
        {
            Result<Submarca> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_buscarSubMarcaPorId",
                        new DbParameterDefinition(DbType.String, "@id", id)))
                    {
                        Error error = new Error("No se encontraron registros.", "" + id);
                        int _idSubMarca;
                        int _idMarca;
                        string _clave;
                        string _descripcion;
                        DateTime _fechaAlta;
                        bool _activo;

                        int ordIdSubMarca = reader.GetOrdinal("id_submarca");
                        int ordIdMarca = reader.GetOrdinal("id_marca");
                        int ordClave = reader.GetOrdinal("clave");
                        int ordDescripcion = reader.GetOrdinal("descripcion");
                        int ordFechaAlta = reader.GetOrdinal("fecha_alta");
                        int ordActivo = reader.GetOrdinal("activo");

                        Submarca submar = null;
                        while (reader.Read())
                        {
                            _idSubMarca = reader.GetInt32(ordIdSubMarca);
                            _idMarca = reader.GetInt32(ordIdMarca);
                            _clave = reader.GetString(ordClave);
                            _descripcion = reader.GetString(ordDescripcion);
                            _fechaAlta = reader.GetDateTime(ordFechaAlta);
                            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));
                            submar = new Submarca(_idSubMarca, _idMarca, _clave, _descripcion, _fechaAlta, _activo);
                            error = null;
                        }
                        result = new Result<Submarca>(submar, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Submarca: Consulta por id", ex);
                result = new Result<Submarca>(null, new Error(ex.Message, "Marca: " + id));
            }
            return result;   
        }

        public Result<List<Submarca>> consultarCatalogoCompleto()
        {
            Result<List<Submarca>> result = null;
            List<Submarca> lm = new List<Submarca>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_consultarCatalogoSubMarca"))
                    {

                        Error error = new Error("No se encontraron registros.", "");
                        int _idMarca;
                        int _idSubMarca;
                        string _clave;
                        string _descripcion;
                        DateTime _fechaAlta;
                        bool _activo;

                        int ordIdMarca = reader.GetOrdinal("id_marca");
                        int ordIdSubMarca = reader.GetOrdinal("id_submarca");
                        int ordClave = reader.GetOrdinal("clave");
                        int ordDescripcion = reader.GetOrdinal("descripcion");  
                        int ordFechaAlta = reader.GetOrdinal("fecha_alta");
                        int ordActivo = reader.GetOrdinal("activo");
                        
                        while (reader.Read())
                        {
                            Submarca submar;
                            _idSubMarca = reader.GetInt32(ordIdSubMarca);
                            _idMarca = reader.GetInt32(ordIdMarca);
                            _clave = reader.GetString(ordClave);
                            _descripcion = reader.GetString(ordDescripcion);
                            _fechaAlta = reader.GetDateTime(ordFechaAlta);
                            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));
                            error = null;
                            submar = new Submarca(_idSubMarca, _idMarca, _clave, _descripcion, _fechaAlta, _activo);
                            lm.Add(submar);
                        }
                        result = new Result<List<Submarca>>(lm, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Submarca: Catalogo completo", ex);
                result = new Result<List<Submarca>>(null, new Error(ex.Message, "SumMarca"));
            }
            return result;
        }

        public Result<int> guardar(Submarca submarca)
        {

            Result<int> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_guardarSubMarca",
                        new DbParameterDefinition(DbType.String, "@clave", submarca.Clave),
                        new DbParameterDefinition(DbType.String, "@descripcion", submarca.Descripcion),
                        new DbParameterDefinition(DbType.Int32, "@idMarca", submarca.IdMarca)))
                    {
                        while (reader.Read())
                        {
                            int _idSubMarca;
                            int ordIdSubMarca = reader.GetOrdinal("id_SubMarca");
                            _idSubMarca = reader.GetInt32(ordIdSubMarca);
                            result = new Result<int>(_idSubMarca, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Submarca: Guardar", ex);
                result = new Result<int>(0, new Error(ex.Message, "Marca"));
            }
            return result;
        }

        public Result<int> actualizar(Submarca submarca, int idSubMarca)
        {
            Result<int> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_actualizarSubMarca",
                        new DbParameterDefinition(DbType.Int32, "@id", idSubMarca),
                        new DbParameterDefinition(DbType.String, "@clave", submarca.Clave),
                        new DbParameterDefinition(DbType.String, "@descripcion", submarca.Descripcion),
                        new DbParameterDefinition(DbType.Int32, "@idMarca", submarca.IdMarca),
                        new DbParameterDefinition(DbType.Byte, "@activo", submarca.Activo)))
                    {
                        while (reader.Read())
                        {
                            int _idSubMarca;
                            int ordIdSubMarca = reader.GetOrdinal("id_submarca");
                            _idSubMarca = reader.GetInt32(ordIdSubMarca);
                            result = new Result<int>(_idSubMarca, null);
                             
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Submarca: Actualizar", ex);
                result = new Result<int>(0, new Error(ex.Message, "Marca"));
            }
            return result;
        }

        public Result<List<Submarca>> consultaPorMarca(int idMarca)
        {
            Result<List<Submarca>> result = null;
            List<Submarca> list = new List<Submarca>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_buscarSubMarcaPorIdMarca",
                        new DbParameterDefinition(DbType.String, "@id", idMarca)))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, "" + idMarca);
                        int _idSubMarca;
                        int _idMarca;
                        string _clave;
                        string _descripcion;
                        DateTime _fechaAlta;
                        bool _activo;

                        int ordIdSubMarca = reader.GetOrdinal("id_submarca");
                        int ordIdMarca = reader.GetOrdinal("id_marca");
                        int ordClave = reader.GetOrdinal("clave");
                        int ordDescripcion = reader.GetOrdinal("descripcion");
                        int ordFechaAlta = reader.GetOrdinal("fecha_alta");
                        int ordActivo = reader.GetOrdinal("activo");

                        Submarca submar = null;
                        while (reader.Read())
                        {
                            _idSubMarca = reader.GetInt32(ordIdSubMarca);
                            _idMarca = reader.GetInt32(ordIdMarca);
                            _clave = reader.GetString(ordClave);
                            _descripcion = reader.GetString(ordDescripcion);
                            _fechaAlta = reader.GetDateTime(ordFechaAlta);
                            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));
                            list.Add(new Submarca(_idSubMarca, _idMarca, _clave, _descripcion, _fechaAlta, _activo));
                            error = null;
                        }
                        result = new Result<List<Submarca>>(list, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Submarca: Consulta por marca", ex);
                result = new Result<List<Submarca>>(null, new Error(ex.Message, "Marca: " + idMarca.ToString()));
            }
            return result;   
        }
    }
}
