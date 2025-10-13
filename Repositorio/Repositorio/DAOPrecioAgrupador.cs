using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Modelos;
using Core.Interfaces.Repositorio;
using System.Data;
using Repositorio.Extensions.DatabaseExtensions;
using Core.Auxiliares;
using Core.Interfaces.Logger;

namespace Repositorio.Repositorio
{
    public class DAOPrecioAgrupador : IPrecioAgrupador
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<PrecioAgrupador> consultarPorId(int id)
        {
            Result<PrecioAgrupador> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaPrecioAgrupadorPorId", new DbParameterDefinition(DbType.Int32, "@id", id)))
                    {
                        if (reader.Read())
                        {
                            PrecioAgrupador precioAgrupador = obtenerPrecioAgrupadorDelReader(reader);
                            result = new Result<PrecioAgrupador>(precioAgrupador, null);
                        }
                        else
                        {
                            result = new Result<PrecioAgrupador>(null, new Error(Errores.SIN_RESULTADOS, "Precio Agrupador"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Precio agrupador: Consulta por id", ex);
                result = new Result<PrecioAgrupador>(null, new Error(ex.Message, "Precio Agrupador"));
            }
            return result;
        }

        public Result<PrecioAgrupador> consultarPorNivel(int idAgrupadorArticulo, int nivel)
        {
            Result<PrecioAgrupador> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.Int32, "@idAgrupadorArticulo", idAgrupadorArticulo),
                                                       new DbParameterDefinition(DbType.Int32, "@nivelPrecio", nivel)
                                                   };
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaPrecioAgrupadorPorNivel", dbParametros))
                    {
                        if (reader.Read())
                        {
                            PrecioAgrupador precioAgrupador = obtenerPrecioAgrupadorDelReader(reader);
                            result = new Result<PrecioAgrupador>(precioAgrupador, null);
                        }
                        else
                        {
                            result = new Result<PrecioAgrupador>(null, new Error(Errores.SIN_RESULTADOS, "Precio Agrupador"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Precio agrupador: Consulta por nivel", ex);
                result = new Result<PrecioAgrupador>(null, new Error(ex.Message, "Precio Agrupador"));
            }
            return result;
        }

        public Result<DataTable> consultarCatalogoCompleto()
        {
            Result<DataTable> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (DataTable dt = conn.ExecuteProcedureDataTable("spConsultaCatalogoCompletoPrecioAgrupador"))
                    {
                        result = new Result<DataTable>(dt, null);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Precio agrupador: Catalogo completo", ex);
                result = new Result<DataTable>(null, new Error(ex.Message, "Precio Agrupador"));
            }
            return result;
        }

        public Result<int> guardar(PrecioAgrupador precioAgrupador)
        {
            Result<int> result = null;
            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.Int32, "@idAgrupadorArticulo", precioAgrupador.idAgrupadorArticulo),
                                                       new DbParameterDefinition(DbType.Int32, "@nivelPrecio", precioAgrupador.nivelPrecio),
                                                       new DbParameterDefinition(DbType.Int32, "@cantidad", precioAgrupador.cantidad)
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spGuardaPrecioAgrupador", dbParametros))
                    {
                        if (reader.Read())
                        {
                            int _idPrecioAgrupador = 0;
                            int ordIdPrecioAgrupador = reader.GetOrdinal("id_precio_agrupador");
                            _idPrecioAgrupador = reader.GetInt32(ordIdPrecioAgrupador);
                            result = new Result<int>(_idPrecioAgrupador, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Precio agrupador: Guardar", ex);
                result = new Result<int>(0, new Error(ex.Message, "Precio Agrupador"));
            }
            return result;
        }

        public Result<int> actualizar(PrecioAgrupador precioAgrupador)
        {
            Result<int> result = null;
            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.Int32, "@idAgrupadorArticulo", precioAgrupador.idAgrupadorArticulo),
                                                       new DbParameterDefinition(DbType.Int32, "@nivelPrecio", precioAgrupador.nivelPrecio),
                                                       new DbParameterDefinition(DbType.Int32, "@cantidad", precioAgrupador.cantidad),
                                                       new DbParameterDefinition(DbType.Byte, "@activo", precioAgrupador.activo)
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spActualizaPrecioAgrupador", dbParametros))
                    {
                        if (reader.Read())
                        {
                            int _idPrecioAgrupador = 0;
                            int ordIdPrecioAgrupador = reader.GetOrdinal("id_precio_agrupador");
                            _idPrecioAgrupador = reader.GetInt32(ordIdPrecioAgrupador);
                            result = new Result<int>(_idPrecioAgrupador, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Precio agrupador: Actualizar", ex);
                result = new Result<int>(0, new Error(ex.Message, "Precio Agrupador"));
            }
            return result;
        }

        public Result<int> eliminar(int id)
        {
            Result<int> result;
            DbParameterDefinition[] dbParametros = {
                                                       
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    int res = conn.ExecuteProcedureNonQuery("spEliminaPrecioAgrupador", new DbParameterDefinition(DbType.Int32, "@id", id));
                    result = new Result<int>(res, null);
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Precio agrupador: Eliminar", ex);
                result = new Result<int>(0, new Error(ex.Message, "Precio Agrupador"));
            }
            return result;
        }

        private PrecioAgrupador obtenerPrecioAgrupadorDelReader(IDataReader reader)
        {
            int _idPrecioAgrupador;
            int _idAgrupadorArticulo;
            //string _clave;
            //string _nombre;
            int _nivelPrecio;
            int _cantidad;
            DateTime _fechaAlta;
            bool _activo;

            int ordIdPrecioAgrupador = reader.GetOrdinal("id_precio_agrupador");
            int ordIdAgrupadorArticulo = reader.GetOrdinal("id_agrupador_articulo");
            //int ordClave = reader.GetOrdinal("clave");
            //int ordNombre = reader.GetOrdinal("nombre");
            int ordNivelPrecio = reader.GetOrdinal("nivel_precio");
            int ordCantidad = reader.GetOrdinal("cantidad");
            int ordFechaAlta = reader.GetOrdinal("fecha_Alta");
            int ordActivo = reader.GetOrdinal("activo");

            _idPrecioAgrupador = reader.GetInt32(ordIdPrecioAgrupador);
            _idAgrupadorArticulo = reader.GetInt32(ordIdAgrupadorArticulo);
            //_clave = reader.GetString(ordClave);
            //_nombre = reader.GetString(ordNombre);
            _nivelPrecio = reader.GetInt32(ordNivelPrecio);
            _cantidad = reader.GetInt32(ordCantidad);
            _fechaAlta = reader.GetDateTime(ordFechaAlta);
            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));

            return new PrecioAgrupador(_idPrecioAgrupador, _idAgrupadorArticulo, _nivelPrecio, _cantidad, _fechaAlta, _activo);
        }


        public Result<List<PrecioAgrupador>> consultarCatalogoPorAgrupador(int idAgrupadorArticulo)
        {
            Result<List<PrecioAgrupador>> result = null;
            List<PrecioAgrupador> lista = new List<PrecioAgrupador>();
            PrecioAgrupador pa;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaCatalogoPrecioAgrupadorPorAgrupador", new DbParameterDefinition(DbType.Int32, "@idAgrupadorArticulo", idAgrupadorArticulo)))
                    {
                        while (reader.Read())
                        {
                            int _idPrecioAgrupador = 0;
                            int _nivel = 0;
                            int _cantidad = 0;

                            int ordIdPrecioAgrupador = reader.GetOrdinal("idPrecioAgrupador");
                            int ordNivel = reader.GetOrdinal("Nivel");
                            int ordCantidad = reader.GetOrdinal("Cantidad");

                            _idPrecioAgrupador = reader.GetInt32(ordIdPrecioAgrupador);
                            _nivel = reader.GetInt32(ordNivel);
                            _cantidad = reader.GetInt32(ordCantidad);

                            pa = new PrecioAgrupador(_idPrecioAgrupador, _nivel, _cantidad, true);
                            lista.Add(pa); 
                        }
                        result = new Result<List<PrecioAgrupador>>(lista, null);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Precio agrupador: Consulta por agrupador", ex);
                result = new Result<List<PrecioAgrupador>>(null, new Error(ex.Message, "Precio Agrupador"));
            }
            return result;
        }
    }
}
