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
    public class DAOArticuloPrecio: IArticuloPrecioABC
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Core.Modelos.Result<List<ArticuloPrecio>> consultaPrecioPorArticulo(int idArticulo)
        {
            List<ArticuloPrecio> list = new List<ArticuloPrecio>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaArticuloPrecioPorArticulo", new DbParameterDefinition(DbType.Int16, "@idArticulo", idArticulo));
                    while (dr.Read())
                    {
                        list.Add(crearArticuloPrecio(dr));
                        
                    }
                    if (list.Count != 0)
                    {
                        return new Result<List<ArticuloPrecio>>(list, null);
                    }
                    else
                    {
                        return new Result<List<ArticuloPrecio>>(null, new Error(Errores.SIN_RESULTADOS, idArticulo.ToString(), null));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo Precio: Consultar por articulo", e);
                return new Result<List<ArticuloPrecio>>(null, new Error(Errores.SIN_RESULTADOS, idArticulo.ToString(), new Error(e.Message, idArticulo.ToString())));
            }           
        }


        public Core.Modelos.Result<List<ArticuloPrecio>> consultaPrecioPorArticuloNoCliente(int idArticulo)
        {
            List<ArticuloPrecio> list = new List<ArticuloPrecio>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaArticuloPrecioPorArticuloNoCliente", new DbParameterDefinition(DbType.Int16, "@idArticulo", idArticulo));
                    while (dr.Read())
                    {
                        list.Add(crearArticuloPrecio(dr));

                    }
                    if (list.Count != 0)
                    {
                        return new Result<List<ArticuloPrecio>>(list, null);
                    }
                    else
                    {
                        return new Result<List<ArticuloPrecio>>(null, new Error(Errores.SIN_RESULTADOS, idArticulo.ToString(), null));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo Precio: Consultar por articulo", e);
                return new Result<List<ArticuloPrecio>>(null, new Error(Errores.SIN_RESULTADOS, idArticulo.ToString(), new Error(e.Message, idArticulo.ToString())));
            }
        }

        public Core.Modelos.Result<int> guardar(ArticuloPrecio precio)
        {
            IDataReader dr = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    dr = conn.ExecuteProcedureReader("spGuardaArticuloPrecio",
                        new DbParameterDefinition(DbType.Int16, "@idArticulo", precio.idArticulo),
                        new DbParameterDefinition(DbType.Int16, "@noOrden", precio.noOrden),
                        new DbParameterDefinition(DbType.Decimal, "@margen", precio.margenUtilidad),
                        new DbParameterDefinition(DbType.Decimal, "@precio", precio.precioVenta),
                        new DbParameterDefinition(DbType.Decimal, "@cantidad", precio.cantidad),
                        new DbParameterDefinition(DbType.Decimal, "@utilidad", precio.utilidad));
                    if (dr.Read())
                    {
                        precio = crearArticuloPrecio(dr);
                        return new Result<int>(precio.idArticuloPrecio, null);
                    }
                    else
                    {
                        return new Result<int>(0, new Error(Errores.SIN_GUARDAR, precio.precioVenta.ToString()));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo Precio: Guardar", e);
                return new Result<int>(0, new Error(Errores.SIN_GUARDAR, precio.precioVenta.ToString(), new Error(e.Message, precio.precioVenta.ToString(), null)));
            }           
        }

        public Result<int> actualizar(ArticuloPrecio precio)
        {
            IDataReader dr = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    dr = conn.ExecuteProcedureReader("spActualizaArticuloPrecio",
                        new DbParameterDefinition(DbType.Int16, "@idArticuloPrecio", precio.idArticuloPrecio),
                        new DbParameterDefinition(DbType.Int16, "@noOrden", precio.noOrden),
                        new DbParameterDefinition(DbType.Decimal, "@margen", precio.margenUtilidad),
                        new DbParameterDefinition(DbType.Decimal, "@precio", precio.precioVenta),
                        new DbParameterDefinition(DbType.Decimal, "@cantidad", precio.cantidad),
                        new DbParameterDefinition(DbType.Decimal, "@utilidad", precio.utilidad));
                    if (dr.Read())
                    {
                        precio = crearArticuloPrecio(dr);
                        return new Result<int>(precio.idArticuloPrecio, null);
                    }
                    else
                    {
                        return new Result<int>(0, new Error(Errores.SIN_ACTUALIZAR, precio.precioVenta.ToString()));
                    }
                }
                
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo Precio: Actualizar", e);
                return new Result<int>(0, new Error(Errores.SIN_ACTUALIZAR, precio.idArticuloPrecio.ToString(), new Error(e.Message, precio.idArticuloPrecio.ToString())));
            }          
        }

        public Core.Modelos.Result<bool> eliminar(int idArticuloPrecio)
        {
            int res = 0;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    res = conn.ExecuteProcedureNonQuery("spEliminarArticuloPrecio",
                        new DbParameterDefinition(DbType.Int16, "@idArticuloPrecio", idArticuloPrecio));
                }
                
                return new Result<bool>(res == 1, null);
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo Precio: Eliminar", e);
                return new Result<bool>(false, new Error(Errores.SIN_ELIMINAR, idArticuloPrecio.ToString(), new Error(e.Message, idArticuloPrecio.ToString())));
            }   
        }

        public Result<int> validarPrecio(ArticuloPrecio precio)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spValidarArticuloPrecio",
                        new DbParameterDefinition(DbType.Int16, "@idArticulo", precio.idArticulo),
                        new DbParameterDefinition(DbType.Int16, "@noOrden", precio.noOrden),
                        new DbParameterDefinition(DbType.Decimal, "@margen", precio.margenUtilidad),
                        new DbParameterDefinition(DbType.Decimal, "@precio", precio.precioVenta),
                        new DbParameterDefinition(DbType.Decimal, "@cantidad", precio.cantidad),
                        new DbParameterDefinition(DbType.Decimal, "@utilidad", precio.utilidad));
                    dr.Read();
                    int _res;
                    int ordRes = dr.GetOrdinal("res");
                    _res = dr.GetInt32(ordRes);
                    return new Result<int>(_res, null);
                }
            }
            catch (Exception e)
            {
                return new Result<int>(0, new Error(e.Message, "Validar Precio"));
            }
        }

        private ArticuloPrecio crearArticuloPrecio(IDataReader dr)
        {
            int idArticuloPrecio = (int)dr.GetValue(dr.GetOrdinal("id_articulo_precio"));
            int idArticulo = (int)dr.GetValue(dr.GetOrdinal("id_articulo"));
            int noOrden = (int)dr.GetValue(dr.GetOrdinal("no_orden"));
            Decimal margenUtilidad = dr.GetDecimal(dr.GetOrdinal("margen_utilidad"));
            Decimal precioVenta = dr.GetDecimal(dr.GetOrdinal("precio_venta"));
            Decimal cantidad = dr.GetDecimal(dr.GetOrdinal("cantidad"));
            Decimal utilidad = dr.GetDecimal(dr.GetOrdinal("utilidad"));
            DateTime? fechaModificacion = dr.IsDBNull(dr.GetOrdinal("fecha_modificacion")) ? (DateTime?)null : dr.GetDateTime(dr.GetOrdinal("fecha_modificacion"));
            DateTime fechaAlta = dr.GetDateTime(dr.GetOrdinal("fecha_alta"));

            return new ArticuloPrecio(idArticuloPrecio, idArticulo,noOrden,margenUtilidad,precioVenta,cantidad,utilidad, fechaModificacion,fechaAlta);
        }
    }
}
