using Core.Interfaces.Logger;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Repositorio.Repositorio
{
    public class DAOImpuesto : IImpuestoRespositorio
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<Impuesto> consultarPorDescripcion(string descripcion)
        {
            Result<Impuesto> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_buscarImpuestosPorDescripcion",
                        new DbParameterDefinition(DbType.String, "@descripcion", descripcion)))
                    {
                        Error error = new Error("No se encontraron registros.", descripcion);
                        int _idImpuesto;
                        string _descripcion;
                        Decimal _tasa;
                        DateTime _fechaAlta;
                        bool _activo;
                        string _claveSAT;

                        int ordIdImpuesto = reader.GetOrdinal("id_impuesto");
                        int ordDescripcion = reader.GetOrdinal("descripcion");
                        int ordTasa = reader.GetOrdinal("tasa");
                        int ordFechaAlta = reader.GetOrdinal("fecha_alta");
                        int ordActivo = reader.GetOrdinal("activo");
                        int ordClaveSAT = reader.GetOrdinal("clave_sat");

                        Impuesto impuesto = null;
                        while (reader.Read())
                        {
                            _idImpuesto = reader.GetInt32(ordIdImpuesto);
                            _descripcion = reader.GetString(ordDescripcion);
                            _fechaAlta = reader.GetDateTime(ordFechaAlta);
                            _tasa = reader.GetDecimal(ordTasa);
                            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));
                            _claveSAT = reader.GetString(ordClaveSAT);
                            impuesto = new Impuesto(_idImpuesto, _descripcion, _tasa, _fechaAlta, _activo, _claveSAT);
                            error = null;
                        }
                        result = new Result<Impuesto>(impuesto, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Impuesto: Consulta por descripcion", ex);
                result = new Result<Impuesto>(null, new Error(ex.Message, descripcion));
            }
            return result;
        }

        public Result<Impuesto> consultarPorId(int id)
        {
            Result<Impuesto> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_buscarImpuestosPorId",
                        new DbParameterDefinition(DbType.Int32, "@id", id)))
                    {
                        Error error = new Error("No se encontraron registros.", ""+id);
                        int _idImpuesto;
                        string _descripcion;
                        Decimal _tasa;
                        DateTime _fechaAlta;
                        bool _activo;
                        string _claveSAT;

                        int ordIdImpuesto = reader.GetOrdinal("id_impuesto");
                        int ordDescripcion = reader.GetOrdinal("descripcion");
                        int ordTasa = reader.GetOrdinal("tasa");
                        int ordFechaAlta = reader.GetOrdinal("fecha_alta");
                        int ordActivo = reader.GetOrdinal("activo");
                        int ordClaveSAT = reader.GetOrdinal("clave_sat");

                        Impuesto impuesto = null;
                        while (reader.Read())
                        {
                            _idImpuesto = reader.GetInt32(ordIdImpuesto);
                            _descripcion = reader.GetString(ordDescripcion);
                            _fechaAlta = reader.GetDateTime(ordFechaAlta);
                            _tasa = reader.GetDecimal(ordTasa);
                            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));
                            _claveSAT = reader.GetString(ordClaveSAT);
                            impuesto = new Impuesto(_idImpuesto, _descripcion, _tasa, _fechaAlta, _activo, _claveSAT);
                            error = null;
                        }
                        result = new Result<Impuesto>(impuesto, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Impuesto: Consulta por id", ex);
                result = new Result<Impuesto>(null, new Error(ex.Message, ""+id));
            }
            return result;
        }

        public Result<List<Impuesto>> consultarCatalogoCompleto()
        {
            Result<List<Impuesto>> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_consultarCatalogoImpuesto"))
                    {
                        Error error = new Error("No se encontraron registros.", "");
                        int _idImpuesto;
                        string _descripcion;
                        Decimal _tasa;
                        DateTime _fechaAlta;
                        bool _activo;
                        string _claveSAT;

                        int ordIdImpuesto = reader.GetOrdinal("id_impuesto");
                        int ordDescripcion = reader.GetOrdinal("descripcion");
                        int ordTasa = reader.GetOrdinal("tasa");
                        int ordFechaAlta = reader.GetOrdinal("fecha_alta");
                        int ordActivo = reader.GetOrdinal("activo");
                        int ordClaveSAT = reader.GetOrdinal("clave_sat");

                        List<Impuesto> lImpuestos= new List<Impuesto>();
                        while (reader.Read())
                        {
                            Impuesto impuesto;
                            _idImpuesto = reader.GetInt32(ordIdImpuesto);
                            _descripcion = reader.GetString(ordDescripcion);
                            _fechaAlta = reader.GetDateTime(ordFechaAlta);
                            _tasa = reader.GetDecimal(ordTasa);
                            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));
                            _claveSAT = reader.GetString(ordClaveSAT);
                            impuesto = new Impuesto(_idImpuesto, _descripcion, _tasa, _fechaAlta, _activo, _claveSAT);
                            error = null;
                            lImpuestos.Add(impuesto);
                        }
                        result = new Result<List<Impuesto>>(lImpuestos, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Impuesto: Catalogo completo", ex);
                result = new Result<List<Impuesto>>(null, new Error(ex.Message, "Impuesto"));
            }
            return result;
        }

        public Result<int> guardar(Impuesto impuesto)
        {
            Result<int> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_guardarImpuesto",
                        new DbParameterDefinition(DbType.String, "@descripcion", impuesto.Descripcion),
                        new DbParameterDefinition(DbType.Decimal, "@tasa", impuesto.Tasa),
                        new DbParameterDefinition(DbType.String, "@claveSAT", impuesto.ClaveSAT)))
                    {
                        while (reader.Read())
                        {
                            int _idImpuesto;
                            int ordIdImpuesto = reader.GetOrdinal("id_impuesto");
                            _idImpuesto = reader.GetInt32(ordIdImpuesto);
                            result = new Result<int>(_idImpuesto, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Impuesto: Guardar", ex);
                result = new Result<int>(0, new Error(ex.Message, "Impuesto"));
            }
            return result;
        }

        public Result<int> actualizar(Impuesto impuesto)
        {
            Result<int> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_actualizarImpuesto",
                        new DbParameterDefinition(DbType.String, "@descripcion", impuesto.Descripcion),
                        new DbParameterDefinition(DbType.Decimal, "@tasa", impuesto.Tasa),
                        new DbParameterDefinition(DbType.Byte, "@activo", impuesto.Activo),
                        new DbParameterDefinition(DbType.String, "@claveSAT", impuesto.ClaveSAT)))
                    {
                        while (reader.Read())
                        {
                            int _idImpuesto;
                            int ordIdImpuesto = reader.GetOrdinal("id_impuesto");
                            _idImpuesto = reader.GetInt32(ordIdImpuesto);
                            result = new Result<int>(_idImpuesto, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Impuesto: Actualizar", ex);
                result = new Result<int>(0, new Error(ex.Message, "Impuesto"));
            }
            return result;
        }

        public Result<bool> existeDescripcion(string descripcion)
        {
            Result<bool> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaImpuestoExisteDescripcion",
                        new DbParameterDefinition(DbType.String, "@descripcion", descripcion)))
                    {
                        if (reader.Read())
                        {
                            result = new Result<bool>(true, null);
                        }
                        else
                        {
                            result = new Result<bool>(false, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Impuesto: Eiste descripcion", ex);
                result = new Result<bool>(true, new Error(ex.Message, "" + descripcion));
            }
            return result;
        }
    }
}
