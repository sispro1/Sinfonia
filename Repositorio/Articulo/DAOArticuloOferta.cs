using Core.Auxiliares;
using Core.Interfaces.Articulo;
using Core.Interfaces.Logger;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Repositorio.Articulo
{
    public class DAOArticuloOferta: IArticuloOfertaABC
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<int> guardar(ArticuloOferta articuloOferta, int idArticulo)
        {
            Result<int> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spGuardaOferta",
                        new DbParameterDefinition(DbType.Int32, "@IdArticulo", idArticulo),
                        new DbParameterDefinition(DbType.Int32, "@noOrden", articuloOferta.noOrden),
                        new DbParameterDefinition(DbType.Decimal, "@MargenUtilidad", articuloOferta.margenUtilidad),
                        new DbParameterDefinition(DbType.Decimal, "@PrecioVenta", articuloOferta.precioVenta),
                        new DbParameterDefinition(DbType.Decimal, "@CantidadMin", articuloOferta.cantidadMinima),
                        new DbParameterDefinition(DbType.Decimal, "@CantidadMax", articuloOferta.cantidadMaxima),
                        new DbParameterDefinition(DbType.Decimal, "@Utilidad", articuloOferta.utilidad),
                        new DbParameterDefinition(DbType.DateTime, "@FechaInicio", articuloOferta.fechaInicio ),
                        new DbParameterDefinition(DbType.Int32, "@tipo", articuloOferta.tipo),
                        new DbParameterDefinition(DbType.DateTime, "@FechaTermino", articuloOferta.fechaTermino)))
                    {
                        while (reader.Read())
                        {
                            int _idArticuloOferta;
                            int ordIdArticuloOferta = reader.GetOrdinal("id_articulo_oferta");
                            _idArticuloOferta = reader.GetInt32(ordIdArticuloOferta);
                            result = new Result<int>(_idArticuloOferta, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Articulo Oferta: Guardar", ex);
                result = new Result<int>(0, new Error(ex.Message, "Articulo Oferta"));
            }
            return result;
        }

        public Result<int> actualizar(ArticuloOferta articuloOferta, int idArticuloOferta)
        {
            Result<int> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spActualizarOferta",
                        new DbParameterDefinition(DbType.Int32, "@IdArticuloOferta", idArticuloOferta),
                        new DbParameterDefinition(DbType.Decimal, "@MargenUtilidad", articuloOferta.margenUtilidad),
                        new DbParameterDefinition(DbType.Decimal, "@PrecioVenta", articuloOferta.precioVenta),
                        new DbParameterDefinition(DbType.Decimal, "@CantidadMin", articuloOferta.cantidadMinima),
                        new DbParameterDefinition(DbType.Decimal, "@CantidadMax", articuloOferta.cantidadMaxima),
                        new DbParameterDefinition(DbType.Decimal, "@Utilidad", articuloOferta.utilidad),
                        new DbParameterDefinition(DbType.Int32, "@tipo", articuloOferta.tipo),
                        new DbParameterDefinition(DbType.Int32, "@noOrden", articuloOferta.noOrden),
                        new DbParameterDefinition(DbType.DateTime, "@FechaInicio", articuloOferta.fechaInicio),
                        new DbParameterDefinition(DbType.DateTime, "@FechaTermino", articuloOferta.fechaTermino)))
                    {
                        while (reader.Read())
                        {
                            int _idArticuloOferta;
                            int ordIdArticuloOferta = reader.GetOrdinal("id_articulo_oferta");
                            _idArticuloOferta = reader.GetInt32(ordIdArticuloOferta);
                            result = new Result<int>(_idArticuloOferta, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Articulo Oferta: Actualizar", ex);
                result = new Result<int>(0, new Error(ex.Message, "Articulo Oferta"));
            }
            return result;
        }

        public Result<bool> eliminar(int idArticuloOferta)
        {
            int res = 0;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    res = conn.ExecuteProcedureNonQuery("spEliminarArticuloOferta",
                        new DbParameterDefinition(DbType.Int16, "@idArtOferta", idArticuloOferta));
                }

                return new Result<bool>(res == 1, null);
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo Oferta: Eliminar", e);
                return new Result<bool>(false, new Error("No se ha podido eliminar la oferta", idArticuloOferta.ToString(), new Error(e.Message, idArticuloOferta.ToString())));
            } 
        }

        public Result<DataTable> consultarPorIdArticulo(int id) {
            Result<DataTable> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (DataTable dt = conn.ExecuteProcedureDataTable("spConsultaArticuloOferta", new DbParameterDefinition(DbType.Int32, "@idArticulo", id)))
                    {
                        result = new Result<DataTable>(dt, null);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Articulo Oferta: Consultar por id articulo", ex);
                result = new Result<DataTable>(null, new Error(ex.Message, "Artículo Oferta"));
            }
            return result;
        }
        public Result<int> consultaOrdenMaxima(int idArticulo, int tipo)
        {
            IDataReader dr = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    dr = conn.ExecuteProcedureReader("spConsultaOrdenMaxima",
                        new DbParameterDefinition(DbType.Int16, "@idArticulo", idArticulo),
                         new DbParameterDefinition(DbType.Int16, "@idTipo", tipo));
                    if (dr.Read())
                    {
                        return new Result<int>((int)dr.GetValue(dr.GetOrdinal("orden")), null);
                    }
                    else
                    {
                        return new Result<int>(0, new Error("Error al consultar prioridad maxima", idArticulo.ToString(), null));
                    }

                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo Oferta: Consultar orden maxima", e);
                return new Result<int>(0, new Error("Error al consultar prioridad maxima", idArticulo.ToString(), new Error(e.Message, idArticulo.ToString(), null)));
            }    
        }


        public Result<List<ArticuloOferta>> consultarListaPorIdArticulo(int id)
        {
            Result<List<ArticuloOferta>> result;
            List<ArticuloOferta> lista = new List<ArticuloOferta>();
            ArticuloOferta oferta;
            //try
            //{
            //    using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
            //    {
            //        using (IDataReader dr = conn.ExecuteProcedureReader("spConsultaArticuloOferta", new DbParameterDefinition(DbType.Int32, "@idArticulo", id)))
            //        {
            //            while (dr.Read())
            //            {
            //                int idArticuloOferta = dr.GetInt32(dr.GetOrdinal("id_articulo_oferta"));
            //                int idArticulo = dr.GetInt32(dr.GetOrdinal("id_articulo"));
            //                int noOrden = dr.GetInt32(dr.GetOrdinal("No"));
            //                Decimal margenUtilidad = dr.GetDecimal(dr.GetOrdinal("% MU"));
            //                Decimal precioVenta = dr.GetDecimal(dr.GetOrdinal("PVenta"));
            //                Decimal cantidadMin = Math.Truncate(dr.GetDecimal(dr.GetOrdinal("Cant Min")));
            //                Decimal cantidadMax = Math.Truncate(dr.GetDecimal(dr.GetOrdinal("Cant Max")));
            //                Decimal utilidad = dr.GetDecimal(dr.GetOrdinal("Utilidad"));
            //                DateTime fechaInicial = dr.GetDateTime(dr.GetOrdinal("fecha_inicio"));
            //                DateTime fechaFinal = dr.GetDateTime(dr.GetOrdinal("fecha_termino"));
            //                DateTime fechaModificacion = dr.GetDateTime(dr.GetOrdinal("fecha_modificacion"));
            //                DateTime fechaAlta = dr.GetDateTime(dr.GetOrdinal("fecha_alta"));
            //                int activo = dr.GetByte(dr.GetOrdinal("activo"));
            //                int tipo = dr.GetInt32(dr.GetOrdinal("id_Oferta_Tipo"));

            //                oferta = new ArticuloOferta(
            //                        idArticuloOferta,
            //                        idArticulo,
            //                        noOrden,
            //                        margenUtilidad,
            //                        precioVenta,
            //                        cantidadMin,
            //                        cantidadMax,
            //                        utilidad,
            //                        fechaInicial,
            //                        fechaFinal,
            //                        fechaModificacion,
            //                        fechaAlta,
            //                        ((activo == 1) ? true:false),
            //                        tipo
            //                    );
            //                lista.Add(oferta);
            //            }
            //            result = new Result<List<ArticuloOferta>>(lista, null);
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    iLogger.LogException("Articulo Oferta: Consultar lista por articulo", ex);
            //    result = new Result<List<ArticuloOferta>>(null, new Error(ex.Message, "Artículo Oferta"));
            //}


            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader dr = conn.ExecuteProcedureReader("spConsultaArticuloOferta", new DbParameterDefinition(DbType.Int32, "@idArticulo", id)))
                    {
                        while (dr.Read())
                        {
                            int idArticuloOferta = dr.GetInt32(dr.GetOrdinal("id_articulo_oferta"));
                            int idArticulo = dr.GetInt32(dr.GetOrdinal("id_articulo"));
                            int noOrden = dr.GetInt32(dr.GetOrdinal("No"));
                            Decimal margenUtilidad = dr.GetDecimal(dr.GetOrdinal("% MU"));
                            Decimal precioVenta = dr.GetDecimal(dr.GetOrdinal("PVenta"));
                            Decimal cantidadMin = Math.Truncate(dr.GetDecimal(dr.GetOrdinal("Cant Min")));
                            Decimal cantidadMax = Math.Truncate(dr.GetDecimal(dr.GetOrdinal("Cant Max")));
                            Decimal utilidad = dr.GetDecimal(dr.GetOrdinal("Utilidad"));
                            DateTime fechaInicial = dr.GetDateTime(dr.GetOrdinal("fecha_inicio"));
                            DateTime fechaFinal = dr.GetDateTime(dr.GetOrdinal("fecha_termino"));
                            DateTime fechaModificacion = dr.GetDateTime(dr.GetOrdinal("fecha_modificacion"));
                            DateTime fechaAlta = dr.GetDateTime(dr.GetOrdinal("fecha_alta"));
                            int activo = dr.GetByte(dr.GetOrdinal("activo"));
                            int tipo = dr.GetInt32(dr.GetOrdinal("id_Oferta_Tipo"));
                            //string telefono= dr.GetString(dr.GetOrdinal("telefono_cliente"));
                            string telefono = "";

                            oferta = new ArticuloOferta(
                                    idArticuloOferta,
                                    idArticulo,
                                    noOrden,
                                    margenUtilidad,
                                    precioVenta,
                                    cantidadMin,
                                    cantidadMax,
                                    utilidad,
                                    fechaInicial,
                                    fechaFinal,
                                    fechaModificacion,
                                    fechaAlta,
                                    ((activo == 1) ? true : false),
                                    tipo,
                                    telefono
                                );
                            lista.Add(oferta);
                        }
                        result = new Result<List<ArticuloOferta>>(lista, null);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Articulo Oferta: Consultar lista por articulo", ex);
                result = new Result<List<ArticuloOferta>>(null, new Error(ex.Message, "Artículo Oferta"));
            }
            return result;
        }


        public Result<List<ArticuloOferta>> consultarListaPorIdArticuloCliente(int idArt,int idCliente)
        {
            Result<List<ArticuloOferta>> result;
            List<ArticuloOferta> lista = new List<ArticuloOferta>();
            ArticuloOferta oferta;
           

            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader dr = conn.ExecuteProcedureReader("spConsultaArticuloOfertaCliente", new DbParameterDefinition(DbType.Int32, "@idArticulo", idArt), new DbParameterDefinition(DbType.Int32, "@idClienteCRM", idCliente)))
                    {
                        while (dr.Read())
                        {
                            int idArticuloOferta = dr.GetInt32(dr.GetOrdinal("id_articulo_oferta"));
                            int idArticulo = dr.GetInt32(dr.GetOrdinal("id_articulo"));
                            int noOrden = dr.GetInt32(dr.GetOrdinal("No"));
                            Decimal margenUtilidad = dr.GetDecimal(dr.GetOrdinal("% MU"));
                            Decimal precioVenta = dr.GetDecimal(dr.GetOrdinal("PVenta"));
                            Decimal cantidadMin = Math.Truncate(dr.GetDecimal(dr.GetOrdinal("Cant Min")));
                            Decimal cantidadMax = Math.Truncate(dr.GetDecimal(dr.GetOrdinal("Cant Max")));
                            Decimal utilidad = dr.GetDecimal(dr.GetOrdinal("Utilidad"));
                            DateTime fechaInicial = dr.GetDateTime(dr.GetOrdinal("fecha_inicio"));
                            DateTime fechaFinal = dr.GetDateTime(dr.GetOrdinal("fecha_termino"));
                            fechaFinal=fechaFinal.AddHours(23);
                            DateTime fechaModificacion = dr.GetDateTime(dr.GetOrdinal("fecha_modificacion"));
                            DateTime fechaAlta = dr.GetDateTime(dr.GetOrdinal("fecha_alta"));
                            int activo = dr.GetByte(dr.GetOrdinal("activo"));
                            int tipo = dr.GetInt32(dr.GetOrdinal("id_Oferta_Tipo"));
                            //string telefono= dr.GetString(dr.GetOrdinal("telefono_cliente"));
                            string telefono = "";

                            oferta = new ArticuloOferta(
                                    idArticuloOferta,
                                    idArticulo,
                                    noOrden,
                                    margenUtilidad,
                                    precioVenta,
                                    cantidadMin,
                                    cantidadMax,
                                    utilidad,
                                    fechaInicial,
                                    fechaFinal,
                                    fechaModificacion,
                                    fechaAlta,
                                    ((activo == 1) ? true : false),
                                    tipo,
                                    telefono
                                );
                            lista.Add(oferta);
                        }
                        result = new Result<List<ArticuloOferta>>(lista, null);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Articulo Oferta: Consultar lista por articulo", ex);
                result = new Result<List<ArticuloOferta>>(null, new Error(ex.Message, "Artículo Oferta"));
            }
            return result;
        }

        public Result<int> actualizarPrioridad(ArticuloOferta oferta)
        {
            Result<int> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spActualizarPrioridadOferta",
                        new DbParameterDefinition(DbType.Int32, "@IdArticuloOferta", oferta.idArticuloOferta),
                        new DbParameterDefinition(DbType.Int32, "@prioridad", oferta.noOrden)))
                    {
                        while (reader.Read())
                        {
                            int _idArticuloOferta;
                            int ordIdArticuloOferta = reader.GetOrdinal("id_articulo_oferta");
                            _idArticuloOferta = reader.GetInt32(ordIdArticuloOferta);
                            result = new Result<int>(_idArticuloOferta, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Articulo Oferta: Actualizar prioridad", ex);
                result = new Result<int>(0, new Error(ex.Message, "Articulo Oferta"));
            }
            return result;
        }
        public Result<List<TipoOferta>> consultarListaTipoOferta()
        {
            Result<List<TipoOferta>> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaCatalogoTipoOferta"))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, "");
                        int _idOferta;
                        string _descripcion;
                        int ordIdOferta = reader.GetOrdinal("id_oferta_tipo");
                        int ordDescripcion = reader.GetOrdinal("descripcion");
                        List<TipoOferta> lstOferta = new List<TipoOferta>();
                        while (reader.Read())
                        {
                            TipoOferta tpOferta;
                            _idOferta = reader.GetInt32(ordIdOferta);
                            _descripcion = reader.GetString(ordDescripcion);
                            tpOferta = new TipoOferta(_idOferta, _descripcion);
                            error = null;
                            lstOferta.Add(tpOferta);
                        }
                        result = new Result<List<TipoOferta>>(lstOferta, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Articulo Oferta: Consultar lista tipo oferta", ex);
                result = new Result<List<TipoOferta>>(null, new Error(ex.Message, "Tipo Oferta"));
            }
            return result;
        }
        public Result<int> guardarOfertaVolanteBanda(ArticuloOferta artOferta, int idArticulo)
        {
            Result<int> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spGuardaOfertaVolanteBanda",
                        new DbParameterDefinition(DbType.Decimal, "@precio", artOferta.precioVenta),
                        new DbParameterDefinition(DbType.Decimal, "@cantidadMin", artOferta.cantidadMinima),
                        new DbParameterDefinition(DbType.Decimal, "@cantidadMax", artOferta.cantidadMaxima),
                        new DbParameterDefinition(DbType.Decimal, "@tipo", artOferta.tipo),
                        new DbParameterDefinition(DbType.Decimal, "@noOrden", artOferta.noOrden),
                        new DbParameterDefinition(DbType.Decimal, "@margen", artOferta.margenUtilidad),
                        new DbParameterDefinition(DbType.Decimal, "@utilidad", artOferta.utilidad),
                         new DbParameterDefinition(DbType.DateTime, "@FechaInicio", artOferta.fechaInicio),
                        new DbParameterDefinition(DbType.DateTime, "@FechaTermino", artOferta.fechaTermino),
                        new DbParameterDefinition(DbType.Decimal, "@idArticulo", idArticulo)))
                    {
                        while (reader.Read())
                        {
                            int _idArticuloOferta;
                            int ordIdArticuloOferta = reader.GetOrdinal("id_articulo_oferta");
                            _idArticuloOferta = reader.GetInt32(ordIdArticuloOferta);
                            result = new Result<int>(_idArticuloOferta, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Articulo Oferta: Guardar oferta volante banda", ex);
                result = new Result<int>(0, new Error(ex.Message, "Articulo Oferta"));
            }
            return result;
        }
        public Result<int> eliminarOfertaVolanteBanda(ArticuloOferta artOferta, int idArticulo)
        {
            Result<int> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spEliminarOfertaVolanteBanda",
                        new DbParameterDefinition(DbType.Decimal, "@noOrden", artOferta.noOrden),
                        new DbParameterDefinition(DbType.Decimal, "@tipo", artOferta.tipo),
                        new DbParameterDefinition(DbType.Decimal, "@idArticulo", idArticulo)))
                    {
                        while (reader.Read())
                        {
                            int _idArticuloOferta;
                            int ordIdArticuloOferta = reader.GetOrdinal("id_articulo_oferta");
                            _idArticuloOferta = reader.GetInt32(ordIdArticuloOferta);
                            result = new Result<int>(_idArticuloOferta, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Articulo Oferta: Eliminar oferta volante banda", ex);
                result = new Result<int>(0, new Error(ex.Message, "Articulo Oferta"));
            }
            return result;
        }

    }
}
