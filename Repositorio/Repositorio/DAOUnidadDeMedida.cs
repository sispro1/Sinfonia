using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using System.Data;
using Repositorio.Extensions.DatabaseExtensions;
using Core.Auxiliares;
using Core.Interfaces.Logger;

namespace Repositorio.Repositorio
{
    public class DAOUnidadDeMedida : IUnidadesDeMedida
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<UnidadDeMedida> consultarPorDescripcion(string descripcion)
        {
            Result<UnidadDeMedida> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaUnidadMedidaPorDescripcion", new DbParameterDefinition(DbType.String, "@descripcion", descripcion)))
                    {
                        if (reader.Read())
                        {
                            UnidadDeMedida uMedida = obtenerUnidadMedidaDelReader(reader);
                            result = new Result<UnidadDeMedida>(uMedida, null);
                        }
                        else
                        {
                            result = new Result<UnidadDeMedida>(null, new Error(Errores.SIN_RESULTADOS, "Unidad de Medida"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Unidad de medida: Consulta por descripcion", ex);
                result = new Result<UnidadDeMedida>(null, new Error(ex.Message, "Unidad de Medida"));
            }
            return result;
        }

        public Result<UnidadDeMedida> consultarPorClaveSAT(string claveSAT)
        {
            Result<UnidadDeMedida> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaUnidadMedidaPorClaveSAT", new DbParameterDefinition(DbType.String, "@claveSAT", claveSAT)))
                    {
                        if (reader.Read())
                        {
                            UnidadDeMedida uMedida = obtenerUnidadMedidaDelReader(reader);
                            result = new Result<UnidadDeMedida>(uMedida, null);
                        }
                        else
                        {
                            result = new Result<UnidadDeMedida>(null, new Error(Errores.SIN_RESULTADOS, "Unidad de Medida"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Unidad de medida: Consulta por clave SAT", ex);
                result = new Result<UnidadDeMedida>(null, new Error(ex.Message, "Unidad de Medida"));
            }
            return result;
        }

        public Result<UnidadDeMedida> consultarPorId(int id)
        {
            Result<UnidadDeMedida> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaUnidadMedidaPorId", new DbParameterDefinition(DbType.String, "@id", id)))
                    {
                        if (reader.Read())
                        {
                            UnidadDeMedida uMedida = obtenerUnidadMedidaDelReader(reader);
                            result = new Result<UnidadDeMedida>(uMedida, null);
                        }
                        else
                        {
                            result = new Result<UnidadDeMedida>(null, new Error(Errores.SIN_RESULTADOS, "Unidad de Medida"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Unidad de medida: Consulta por deidscripcion", ex);
                result = new Result<UnidadDeMedida>(null, new Error(ex.Message, "Unidad de Medida"));
            }
            return result;
        }

        public Result<List<UnidadDeMedida>> consultarCatalogoCompleto()
        {
            Result<List<UnidadDeMedida>> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaCatalogoCompletoUnidadMedida"))
                    {
                        List<UnidadDeMedida> lstUMedida = new List<UnidadDeMedida>();
                        while (reader.Read())
                        {
                            UnidadDeMedida uMedida = obtenerUnidadMedidaDelReader(reader);
                            lstUMedida.Add(uMedida);
                        }
                        if (lstUMedida.Count > 0)
                            result = new Result<List<UnidadDeMedida>>(lstUMedida, null);
                        else
                            result = new Result<List<UnidadDeMedida>>(null, new Error(Errores.SIN_RESULTADOS, "Unidad de Medida Consultar Catalogo Completo"));
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Unidad de medida: Catalogo completo", ex);
                result = new Result<List<UnidadDeMedida>>(null, new Error(ex.Message, "Unidad de Medida"));
            }
            return result;
        }

        public Result<int> guardar(UnidadDeMedida uMedida)
        {
            Result<int> result;
            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.String, "@descripcion", uMedida.descripcion),
                                                       new DbParameterDefinition(DbType.Byte, "@pesable", uMedida.pesable),
                                                       new DbParameterDefinition(DbType.String, "@claveSAT", uMedida.claveSAT)
                                                       //new DbParameterDefinition(DbType.Byte, "@esUnidadCompra", uMedida.esUnidadCompra)
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spGuardaUnidadMedida", dbParametros))
                    {
                        int _idUnidadMedida = 0;
                        while (reader.Read())
                        {
                            int ordIdUnidadMedida = reader.GetOrdinal("id_unidad_medida");
                            _idUnidadMedida = reader.GetInt32(ordIdUnidadMedida);
                        }
                        result = new Result<int>(_idUnidadMedida, null);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Unidad de medida: Guardar", ex);
                result = new Result<int>(0, new Error(ex.Message, "Unidad de Medida"));
            }
            return result;
        }

        public Result<int> actualizar(UnidadDeMedida uMedida)
        {
            Result<int> result;
            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.String, "@descripcion", uMedida.descripcion),
                                                       new DbParameterDefinition(DbType.Byte, "@pesable", uMedida.pesable),
                                                       new DbParameterDefinition(DbType.String, "@claveSAT", uMedida.claveSAT),
                                                       //new DbParameterDefinition(DbType.Byte, "@esUnidadCompra", uMedida.esUnidadCompra),
                                                       new DbParameterDefinition(DbType.Byte, "@activo", uMedida.activo)
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spActualizaUnidadMedida", dbParametros))
                    {
                        int _idUnidadMedida = 0;
                        while (reader.Read())
                        {
                            int ordIdUnidadMedida = reader.GetOrdinal("id_unidad_medida");
                            _idUnidadMedida = reader.GetInt32(ordIdUnidadMedida);
                        }
                        result = new Result<int>(_idUnidadMedida, null);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Unidad de medida: Actualizar", ex);
                result = new Result<int>(0, new Error(ex.Message, "Unidad de Medida"));
            }
            return result;
        }

        private UnidadDeMedida obtenerUnidadMedidaDelReader(IDataReader reader)
        {
            int _idUnidadMedida;
            string _descripcion;
            bool _pesable;
            string _claveSAT;
            //bool _esUnidadCompra;
            DateTime _fechaAlta;
            bool _activo;

            int ordIdUnidadMedida = reader.GetOrdinal("id_unidad_medida");
            int ordDescripcion = reader.GetOrdinal("descripcion");
            int ordPesable = reader.GetOrdinal("pesable");
            int ordClaveSAT = reader.GetOrdinal("clave_sat");
            //int ordEsUnidadCompra = reader.GetOrdinal("es_unidad_compra");
            int ordFechaAlta = reader.GetOrdinal("fecha_Alta");
            int ordActivo = reader.GetOrdinal("activo");

            _idUnidadMedida = reader.GetInt32(ordIdUnidadMedida);
            _descripcion = reader.GetString(ordDescripcion);
            _pesable = Convert.ToBoolean(reader.GetByte(ordPesable));
            _claveSAT = reader.GetString(ordClaveSAT);
            //_esUnidadCompra = Convert.ToBoolean(reader.GetByte(ordEsUnidadCompra));
            _fechaAlta = reader.GetDateTime(ordFechaAlta);
            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));

            return new UnidadDeMedida(_idUnidadMedida, _descripcion, _pesable, _claveSAT, _fechaAlta, _activo); 
        }
    }
}
