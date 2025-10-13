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
    public class DAOProductoRecargas : IProductoRecargas
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<bool> insertar(ProductoRecargas pr)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    int res = conn.ExecuteProcedureNonQuery("spInsertarProductoRecarga",
                        new DbParameterDefinition(DbType.String, "@name", pr.name),
                        new DbParameterDefinition(DbType.String, "@info", pr.info),
                        new DbParameterDefinition(DbType.Decimal, "@monto", pr.monto),
                        new DbParameterDefinition(DbType.Int32, "@costo", pr.costo),
                        new DbParameterDefinition(DbType.Int32, "@opid", pr.opid),
                        new DbParameterDefinition(DbType.String, "@regex", pr.regex),
                        new DbParameterDefinition(DbType.String, "@sku", pr.sku),
                        new DbParameterDefinition(DbType.Int32, "@stype", pr.stype));
                    if (res > 0)
                    {
                        return new Result<bool>(true, null);
                    }
                    else
                    {
                        return new Result<bool>(false, new Error("Error al agregar Producto recargas " + pr.name, pr.name));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Producto recargas: Insertar", e);
                return new Result<bool>(false, new Error("Error al agregar Producto recargas " + pr.name, pr.name, new Error(e.Message, pr.name, null)));
            }   
        }

        public Result<bool> eliminarCatalogo()
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    int res = conn.ExecuteProcedureNonQuery("spEliminaTodosProductoRecarga");
                    if (res > 0)
                    {
                        return new Result<bool>(true, null);
                    }
                    else
                    {
                        return new Result<bool>(false, new Error("Error al eliminar Producto recargas ", "eliminarCatalogo"));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Producto recargas: Eliminar", e);
                return new Result<bool>(false, new Error("Error al agregar Producto recargas ", "eliminarCatalogo", new Error(e.Message, "eliminarCatalogo", null)));
            }   
        }

        public Result<List<ProductoRecargas>> consultaCatalogoCompleto()
        {
            List<ProductoRecargas> list = new List<ProductoRecargas>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaCatalogoProductoRecarga");
                    while (dr.Read())
                    {
                        list.Add(crearProductoRecarga(dr));
                    }
                }

                if (list.Count == 0)
                {
                    return new Result<List<ProductoRecargas>>(list, new Error("No se encontraron registros.", "Catalogo completo"));
                }
                else
                {
                    return new Result<List<ProductoRecargas>>(list, null);
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Producto Recargas: Catalogo completo", e);
                return new Result<List<ProductoRecargas>>(list, new Error("No se encontraron registros.", "Catalogo completo", new Error(e.Message, "Catalogo completo")));
            }
        }

        private ProductoRecargas crearProductoRecarga(IDataReader dr)
        {
            int idProductoRecargas = dr.GetInt32(dr.GetOrdinal("id_producto_recarga"));
            String name = dr.GetString(dr.GetOrdinal("name"));
            String sku = dr.GetString(dr.GetOrdinal("sku"));
            int monto = dr.GetInt32(dr.GetOrdinal("monto"));
            String info = dr.GetString(dr.GetOrdinal("info"));
            String regex = dr.GetString(dr.GetOrdinal("regex"));
            decimal costo = dr.GetDecimal(dr.GetOrdinal("costo"));
            int stype = dr.GetInt32(dr.GetOrdinal("stype"));
            int opid = dr.GetInt32(dr.GetOrdinal("opid"));
            DateTime fechaRegistro = dr.GetDateTime(dr.GetOrdinal("fecha_registro"));
            String clave = dr.IsDBNull(dr.GetOrdinal("clave")) ? "" : dr.GetString(dr.GetOrdinal("clave"));
            String compania = dr.IsDBNull(dr.GetOrdinal("compania")) ? "" : dr.GetString(dr.GetOrdinal("compania"));

            return new ProductoRecargas(idProductoRecargas, name, info, costo, monto, opid, regex, sku, stype, fechaRegistro, clave, compania);
        }


        public Result<DateTime?> consultaFecha()
        {
            List<ProductoRecargas> list = new List<ProductoRecargas>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaFechaProductosRecargas");
                    if (dr.Read())
                    {
                        return new Result<DateTime?>(dr.GetDateTime(0), null);
                    }
                    else
                    {
                        
                        return new Result<DateTime?>(null, new Error("No se encontraron registros.", "Fecha ultima actualizacion"));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Producto Recargas: Fecha de ultima actualizacion", e);
                return new Result<DateTime?>(null, new Error("No se encontraron registros.", "Fecha ultima actualizacion", new Error(e.Message, "Fecha ultima actualizacion")));
            }
        }
    }
}
