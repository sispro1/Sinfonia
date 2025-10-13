using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Modelos;
using Core.Interfaces.Articulo;
using System.Data;
using Repositorio.Extensions.DatabaseExtensions;
using Core.Auxiliares;
using Core.Interfaces.Logger;

namespace Repositorio.Articulo
{
    public class DAOArticuloCodigoEquivalente : IArticuloCodigoEquivalente
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();

        public Result<ArticuloCodigoEquivalente> consultarPorIdArticuloEquivalente(int id)
        {
            Result<ArticuloCodigoEquivalente> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaArtCodEqPorIdArtEq", new DbParameterDefinition(DbType.Int32, "@idArtEq", id)))
                    {
                        if (reader.Read())
                        {
                            ArticuloCodigoEquivalente artCodEq = obtenerArtCodEqDelReader(reader);
                            result = new Result<ArticuloCodigoEquivalente>(artCodEq, null);
                        }
                        else
                        {
                            result = new Result<ArticuloCodigoEquivalente>(null, new Error("No se encontraron registros.", "Artículo Código Equivalente"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Articulo Codigo Equivalente: Consultar por Id", ex);
                result = new Result<ArticuloCodigoEquivalente>(null, new Error(ex.Message, "Artículo Código Equivalente"));
            }
            return result;
        }

        public Result<DataTable> consultarPorIdArticulo(int id)
        {
            Result<DataTable> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (DataTable dt = conn.ExecuteProcedureDataTable("spConsultaArtCodEqPorIdArt",
                        new DbParameterDefinition(DbType.Int32, "@idArticulo", id)))
                    {
                        result = new Result<DataTable>(dt, null);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Articulo Codigo Equivalente: Consultar por Id Articulo", ex);
                result = new Result<DataTable>(null, new Error(ex.Message, "Artículo Código Equivalente"));
            }
            return result;
        }

        public Result<ArticuloCodigoEquivalente> consultarPorCodigoEquivalente(string codigoBarras)
        {
            Result<ArticuloCodigoEquivalente> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaArtCodEqPorCodBarras", new DbParameterDefinition(DbType.String, "@codigoBarras", codigoBarras)))
                    {
                        if (reader.Read())
                        {
                            ArticuloCodigoEquivalente artCodEq = obtenerArtCodEqDelReader(reader);
                            result = new Result<ArticuloCodigoEquivalente>(artCodEq, null);
                        }
                        else
                        {
                            result = new Result<ArticuloCodigoEquivalente>(null, new Error(Errores.SIN_RESULTADOS, "Artículo Código Equivalente"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Articulo Codigo Equivalente: Consultar por Codigo Equivalente", ex);
                result = new Result<ArticuloCodigoEquivalente>(null, new Error(ex.Message, "Artículo Código Equivalente"));
            }
            return result;
        }

        public Result<int> guardar(ArticuloCodigoEquivalente artCodEq)
        {
            Result<int> result = null;
            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.Int32, "@idArticulo", artCodEq.idArticulo),
                                                       new DbParameterDefinition(DbType.String, "@codigoBarras", artCodEq.codigoBarras),
                                                       new DbParameterDefinition(DbType.Decimal, "@cantidadVenta", artCodEq.cantidadVenta)
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spGuardaArtCodEq", dbParametros))
                    {
                        if (reader.Read())
                        {
                            int _idArtCodEq = 0;
                            int ordIdArtCodEq = reader.GetOrdinal("id_articulo_equivalente");
                            _idArtCodEq = reader.GetInt32(ordIdArtCodEq);
                            result = new Result<int>(_idArtCodEq, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Articulo Codigo Equivalente: Guardar", ex);
                result = new Result<int>(0, new Error(ex.Message, "Artículo Código Equivalente"));
            }
            return result;
        }

        public Result<int> actualizar(ArticuloCodigoEquivalente artCodEq)
        {
            Result<int> result = null;
            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.Int32, "@idArtEq", artCodEq.idArticuloEquivalente),
                                                       new DbParameterDefinition(DbType.Int32, "@idArticulo", artCodEq.idArticulo),
                                                       new DbParameterDefinition(DbType.String, "@codigoBarras", artCodEq.codigoBarras),
                                                       new DbParameterDefinition(DbType.Decimal, "@cantidadVenta", artCodEq.cantidadVenta),
                                                       new DbParameterDefinition(DbType.Byte, "@activo", artCodEq.activo)
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spActualizaArtCodEq", dbParametros))
                    {
                        if (reader.Read())
                        {
                            int _idArtCodEq = 0;
                            int ordIdArtCodEq = reader.GetOrdinal("id_articulo_equivalente");
                            _idArtCodEq = reader.GetInt32(ordIdArtCodEq);
                            result = new Result<int>(_idArtCodEq, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Articulo Codigo Equivalente: Actualizar", ex);
                result = new Result<int>(0, new Error(ex.Message, "Artículo Código Equivalente"));
            }
            return result;
        }

        public Result<int> eliminar(int idArticuloEquivalente)
        {
            Result<int> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    int res = conn.ExecuteProcedureNonQuery("spEliminarArtEq", new DbParameterDefinition(DbType.Int32, "@idArtEq", idArticuloEquivalente));
                    result = new Result<int>(res, null);
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Articulo Codigo Equivalente: Eliminar", ex);
                result = new Result<int>(0, new Error(ex.Message, "Artículo Código Equivalente"));
            }
            return result;
        }

        private ArticuloCodigoEquivalente obtenerArtCodEqDelReader(IDataReader reader)
        {
            int _idArticuloEquivalente;
            int _idArticulo;
            long _numero;
            string _codigoBarras;
            decimal _cantidadVenta;
            DateTime _fechaAlta;
            bool _activo;

            int ordIdArticuloEquivalente = reader.GetOrdinal("id_articulo_equivalente");
            int ordIdArticulo = reader.GetOrdinal("id_articulo");
            int ordNumero = reader.GetOrdinal("numero");
            int ordCodigoBarras = reader.GetOrdinal("codigo_barras");
            int ordCantidadVenta = reader.GetOrdinal("cantidad_venta");
            int ordFechaAlta = reader.GetOrdinal("fecha_Alta");
            int ordActivo = reader.GetOrdinal("activo");

            _idArticuloEquivalente = reader.GetInt32(ordIdArticuloEquivalente);
            var a = reader.GetFieldType(ordNumero);
            _idArticulo = reader.GetInt32(ordIdArticulo);
            _numero = reader.GetInt64(ordNumero);
            _codigoBarras = reader.GetString(ordCodigoBarras);
            _cantidadVenta = reader.GetDecimal(ordCantidadVenta);
            _fechaAlta = reader.GetDateTime(ordFechaAlta);
            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));

            return new ArticuloCodigoEquivalente(_numero, _idArticuloEquivalente, _idArticulo, _codigoBarras, _cantidadVenta, _fechaAlta, _activo);
        }


        public Result<bool> buscaCodigoEnArticulo(string codigoBarras)
        {
            Result<bool> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaCodigoEquivalenteEnCodigoArticulo", new DbParameterDefinition(DbType.String, "@codigoBarras", codigoBarras)))
                    {
                        if (reader.Read())
                        {
                            int existeInt = reader.GetInt32(reader.GetOrdinal("existe"));
                            bool existe;
                            if(existeInt == 0)
                                existe = false;
                            else
                                existe = true;
                            result = new Result<bool>(existe, null);
                        }
                        else
                        {
                            result = new Result<bool>(false, new Error(Errores.SIN_RESULTADOS, "Artículo Código Equivalente"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Articulo Codigo Equivalente: Buscar Codigo en Articulo", ex);
                result = new Result<bool>(false, new Error(ex.Message, "Artículo Código Equivalente"));
            }
            return result;
        }
    }
}
