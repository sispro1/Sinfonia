using Core;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using Repositorio.Extensions.DatabaseExtensions;
using Core.Interfaces.Repositorio;
using Core.Auxiliares;
using Core.Interfaces.Logger;

namespace Repositorio.Repositorio
{
    public class DAODenominacion : IDenominacion
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<Denominacion> consultarPorDescripcion(string descripcion)
        {
            Result<Denominacion> result;
            string mensaje;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaDenominacionPorDescripcion", new DbParameterDefinition(DbType.String, "@descripcion", descripcion)))
                    {
                        if (reader.Read())
                        {
                            Denominacion denominacion;
                            int _idDenominacion;
                            string _descripcion;
                            int _monto;
                            DateTime _fechaAlta;
                            bool _activo;

                            int ordIdDenominacion = reader.GetOrdinal("id_denominacion");
                            int ordDescripcion = reader.GetOrdinal("descripcion");
                            int ordMonto = reader.GetOrdinal("monto");
                            int ordFechaAlta = reader.GetOrdinal("fecha_Alta");
                            int ordActivo = reader.GetOrdinal("activo");

                            _idDenominacion = reader.GetInt32(ordIdDenominacion);
                            _descripcion = reader.GetString(ordDescripcion);
                            _monto = reader.GetInt32(ordMonto);
                            _fechaAlta = reader.GetDateTime(ordFechaAlta);
                            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));

                            denominacion = new Denominacion(_idDenominacion, _descripcion, _monto, _fechaAlta, _activo);
                            result = new Result<Denominacion>(denominacion, null);
                        }
                        else
                        {
                            result = new Result<Denominacion>(null, new Error(Errores.SIN_RESULTADOS, "Denominación"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Denominacion: Consulta por descripcion", ex);
                mensaje = ex.Message;
                result = new Result<Denominacion>(null, new Error(mensaje, "Denominación"));
            }
            return result;
        }

        public Result<Denominacion> consultarPorId(int id)
        {
            Result<Denominacion> result;
            string mensaje;            
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaDenominacionPorId", new DbParameterDefinition(DbType.Int32, "@id", id)))
                    {
                        if (reader.Read())
                        {
                            Denominacion denominacion;
                            int _idDenominacion;
                            string _descripcion;
                            int _monto;
                            DateTime _fechaAlta;
                            bool _activo;

                            int ordIdDenominacion = reader.GetOrdinal("id_denominacion");
                            int ordDescripcion = reader.GetOrdinal("descripcion");
                            int ordMonto = reader.GetOrdinal("monto");
                            int ordFechaAlta = reader.GetOrdinal("fecha_Alta");
                            int ordActivo = reader.GetOrdinal("activo");

                            _idDenominacion = reader.GetInt32(ordIdDenominacion);
                            _descripcion = reader.GetString(ordDescripcion);
                            _monto = reader.GetInt32(ordMonto);
                            _fechaAlta = reader.GetDateTime(ordFechaAlta);
                            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));

                            denominacion = new Denominacion(_idDenominacion, _descripcion, _monto, _fechaAlta, _activo);
                            result = new Result<Denominacion>(denominacion, null);
                        }
                        else
                        {
                            result = new Result<Denominacion>(null, new Error(Errores.SIN_RESULTADOS, "Denominación"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Denominacion: Consulta por id", ex);
                mensaje = ex.Message;
                result = new Result<Denominacion>(null, new Error(mensaje, "Denominación"));
            }
            return result;
        }

        public Result<List<Denominacion>> consultarCatalogoCompleto()
        {
            Result<List<Denominacion>> result;
            string mensaje;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaCatalogoCompletoDenominacion"))
                    {
                        List<Denominacion> lstDenominacion = new List<Denominacion>();
                        Denominacion denominacion;
                        int _idDenominacion;
                        string _descripcion;
                        int _monto;
                        DateTime _fechaAlta;
                        bool _activo;
                        while (reader.Read())
                        {
                            int ordIdDenominacion = reader.GetOrdinal("id_denominacion");
                            int ordDescripcion = reader.GetOrdinal("descripcion");
                            int ordMonto = reader.GetOrdinal("monto");
                            int ordFechaAlta = reader.GetOrdinal("fecha_Alta");
                            int ordActivo = reader.GetOrdinal("activo");

                            _idDenominacion = reader.GetInt32(ordIdDenominacion);
                            _descripcion = reader.GetString(ordDescripcion);
                            _monto = reader.GetInt32(ordMonto);
                            _fechaAlta = reader.GetDateTime(ordFechaAlta);
                            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));

                            denominacion = new Denominacion(_idDenominacion, _descripcion, _monto, _fechaAlta, _activo);
                            lstDenominacion.Add(denominacion);
                        }
                        if (lstDenominacion.Count == 0)
                        {
                            result = new Result<List<Denominacion>>(null, new Error(Errores.SIN_RESULTADOS, "Denominación"));
                        }
                        else
                        {
                            lstDenominacion = lstDenominacion.OrderByDescending(d => d.monto).ToList();
                            result = new Result<List<Denominacion>>(lstDenominacion, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Denominacion: Catalogo completo", ex);
                mensaje = ex.Message;
                result = new Result<List<Denominacion>>(null, new Error(mensaje, "Denominación"));
            }
            return result;
        }

        public Result<int> guardar(Denominacion denominacion)
        {
            Result<int> result = null;
            string mensaje;
            int idDenominacion;
            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.String, "@descripcion", denominacion.descripcion),
                                                       new DbParameterDefinition(DbType.Int32, "@monto", denominacion.monto)
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spGuardaDenominacion", dbParametros))
                    {
                        if (reader.Read())
                        {
                            idDenominacion = obetenerIdDenominacionDelReader(reader);
                            result = new Result<int>(idDenominacion, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Denominacion: Catalogo completo", ex);
                mensaje = ex.Message;
                result = new Result<int>(0, new Error(mensaje, "Denominación"));
            }
            return result;
        }

        public Result<int> actualizar(Denominacion denominacion)
        {
            Result<int> result = null;
            string mensaje;
            int idDenominacion;
            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.String, "@descripcion", denominacion.descripcion),
                                                       new DbParameterDefinition(DbType.Int32, "@monto", denominacion.monto),
                                                       new DbParameterDefinition(DbType.Byte, "@activo", denominacion.activo)
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spActualizaDenominacion", dbParametros))
                    {
                        if (reader.Read())
                        {
                            idDenominacion = obetenerIdDenominacionDelReader(reader);
                            result = new Result<int>(idDenominacion, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Denominacion: Actualizar", ex);
                mensaje = ex.Message;
                result = new Result<int>(0, new Error(mensaje, "Denominación"));
            }
            return result;
        }

        private int obetenerIdDenominacionDelReader(IDataReader reader)
        {
            int _idDenominacion = 0;
            while (reader.Read())
            {
                int ordIdDenominacion = reader.GetOrdinal("id_denominacion");
                _idDenominacion = reader.GetInt32(ordIdDenominacion);
            }
            return _idDenominacion;
        }
    }
}
