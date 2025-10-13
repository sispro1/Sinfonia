using Core.Interfaces.Repositorio;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Repositorio.Extensions.DatabaseExtensions;
using System.Data.SqlClient;
using Core.Modelos;
using Core;
using Core.Auxiliares;
using Core.Interfaces.Logger;

namespace Repositorio.Repositorio
{
    public class DAOFamilia : IFamilia
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();    
        public Result<Familia> consultarPorClave(string clave)
        {
            Result<Familia> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_buscarFamiliasPorClave",
                        new DbParameterDefinition(DbType.String, "@clave", clave)))
                    {

                        Error error = new Error(Errores.SIN_RESULTADOS, clave);
                        int _idFamilia;
                        string _clave;
                        string _descripcion;
                        DateTime _fechaAlta;
                        bool _activo;

                        int ordIdFamilia = reader.GetOrdinal("id_familia");
                        int ordClave = reader.GetOrdinal("clave");
                        int ordDescripcion = reader.GetOrdinal("descripcion");
                        int ordFechaAlta = reader.GetOrdinal("fecha_alta");
                        int ordActivo = reader.GetOrdinal("activo");

                        Familia fam = null;
                        while (reader.Read())
                        {
                            _idFamilia = reader.GetInt32(ordIdFamilia);
                            _clave = reader.GetString(ordClave);
                            _descripcion = reader.GetString(ordDescripcion);
                            _fechaAlta = reader.GetDateTime(ordFechaAlta);
                            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));
                            fam = new Familia(_idFamilia,_clave,_descripcion,_fechaAlta,_activo);
                            error = null;
                        }
                        result = new Result<Familia>(fam, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Familia: Consulta por clave", ex);
                result = new Result<Familia>(null, new Error(ex.Message, clave));
            }
            return result;
        }

        public Result<Familia> consultarPorDescripcion(string descripcion)
        {
            Result<Familia> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_buscarFamiliasPorDescripcion",
                        new DbParameterDefinition(DbType.String, "@descripcion", descripcion)))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, descripcion);
                        int _idFamilia;
                        string _clave;
                        string _descripcion;
                        DateTime _fechaAlta;
                        bool _activo;

                        int ordIdFamilia = reader.GetOrdinal("id_familia");
                        int ordClave = reader.GetOrdinal("clave");
                        int ordDescripcion = reader.GetOrdinal("descripcion");
                        int ordFechaAlta = reader.GetOrdinal("fecha_alta");
                        int ordActivo = reader.GetOrdinal("activo");

                        Familia fam = null;
                        while (reader.Read())
                        {
                            _idFamilia = reader.GetInt32(ordIdFamilia);
                            _clave = reader.GetString(ordClave);
                            _descripcion = reader.GetString(ordDescripcion);
                            _fechaAlta = reader.GetDateTime(ordFechaAlta);
                            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));
                            fam = new Familia(_idFamilia, _clave, _descripcion, _fechaAlta, _activo);
                            error = null;
                        }
                        result = new Result<Familia>(fam, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Familia: Consulta por descripcion", ex);
                result = new Result<Familia>(null, new Error(ex.Message, descripcion));
            }
            return result;
        }

        public Result<Familia> consultarPorId(int id)
        {
            Result<Familia> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_buscarFamiliasPorId",
                        new DbParameterDefinition(DbType.Int32, "@id", id)))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, "" + id);
                        int _idFamilia;
                        string _clave;
                        string _descripcion;
                        DateTime _fechaAlta;
                        bool _activo;

                        int ordIdFamilia = reader.GetOrdinal("id_familia");
                        int ordClave = reader.GetOrdinal("clave");
                        int ordDescripcion = reader.GetOrdinal("descripcion");
                        int ordFechaAlta = reader.GetOrdinal("fecha_alta");
                        int ordActivo = reader.GetOrdinal("activo");

                        Familia fam = null;
                        while (reader.Read())
                        {
                            _idFamilia = reader.GetInt32(ordIdFamilia);
                            _clave = reader.GetString(ordClave);
                            _descripcion = reader.GetString(ordDescripcion);
                            _fechaAlta = reader.GetDateTime(ordFechaAlta);
                            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));
                            fam = new Familia(_idFamilia, _clave, _descripcion, _fechaAlta, _activo);
                            error = null;
                        }
                        result = new Result<Familia>(fam, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Familia: Consulta por id", ex);
                result = new Result<Familia>(null, new Error(ex.Message, "Marca: " + id));
            }
            return result;
        }

        public Result<List<Familia>> consultarCatalogoCompleto()
        {
            Result<List<Familia>> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_consultarCatalogoFamilias"))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, "");
                        int _idFamilia;
                        string _clave;
                        string _descripcion;
                        DateTime _fechaAlta;
                        bool _activo;

                        int ordIdFamilia = reader.GetOrdinal("id_familia");
                        int ordClave = reader.GetOrdinal("clave");
                        int ordDescripcion = reader.GetOrdinal("descripcion");
                        int ordFechaAlta = reader.GetOrdinal("fecha_alta");
                        int ordActivo = reader.GetOrdinal("activo");

                        List<Familia> lstFam = new List<Familia>();
                        while (reader.Read())
                        {
                            Familia fam;
                            _idFamilia = reader.GetInt32(ordIdFamilia);
                            _clave = reader.GetString(ordClave);
                            _descripcion = reader.GetString(ordDescripcion);
                            _fechaAlta = reader.GetDateTime(ordFechaAlta);
                            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));
                            fam = new Familia(_idFamilia, _clave, _descripcion, _fechaAlta, _activo);
                            error = null;
                            lstFam.Add(fam);
                        }
                        if (lstFam.Count > 0)
                            result = new Result<List<Familia>>(lstFam, error);
                        else
                            result = new Result<List<Familia>>(null, new Error(Errores.SIN_RESULTADOS, "FamiliaConsultarCatalogoCompleto"));
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Familia: Catalogo completo", ex);
                result = new Result<List<Familia>>(null, new Error(ex.Message, "Familia"));
            }
            return result;
        }

        public Result<int> guardar(Familia f)
        {
            Result<int> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_guardarFamilia",
                        new DbParameterDefinition(DbType.String, "@clave", f.Clave),
                        new DbParameterDefinition(DbType.String, "@descripcion", f.Descripcion)))
                    {
                        while (reader.Read())
                        {
                            int _idFamilia;
                            int ordIdFamilia = reader.GetOrdinal("id_familia");
                            _idFamilia = reader.GetInt32(ordIdFamilia);
                            result = new Result<int>(_idFamilia, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Familia: Catalogo completo", ex);
                result = new Result<int>(0, new Error(ex.Message, "Familia"));
            }
            return result;
        }

        public Result<int> actualizar(Familia f, int idFamilia)
        {
            Result<int> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_actualizarFamilia",
                        new DbParameterDefinition(DbType.String, "@id", idFamilia),
                        new DbParameterDefinition(DbType.String, "@clave", f.Clave),
                        new DbParameterDefinition(DbType.String, "@descripcion", f.Descripcion),
                        new DbParameterDefinition(DbType.Byte, "@activo", f.Activo)))
                    {
                        while (reader.Read())
                        {
                            int _idFamilia;
                            int ordIdFamilia = reader.GetOrdinal("id_familia");
                            _idFamilia = reader.GetInt32(ordIdFamilia);
                            result = new Result<int>(_idFamilia, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Familia: Actualizar", ex);
                result = new Result<int>(0, new Error(ex.Message, "Familia"));
            }
            return result;
        }
    }
}
