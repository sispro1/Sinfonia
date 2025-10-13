using Core.Auxiliares;
using Core.Interfaces.Articulo;
using Core.Interfaces.Logger;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Repositorio.Articulo
{
    public class DAOArticuloProveedor: IArticuloProveedorABC
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<int> consultaPrioridadMaxima(int idArticulo)
        {
            IDataReader dr = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    dr = conn.ExecuteProcedureReader("spConsultaPrioridadMaximaArticuloProveedor",
                        new DbParameterDefinition(DbType.Int16, "@idArticulo", idArticulo));
                    if (dr.Read())
                    {
                        return new Result<int>((int)dr.GetValue(dr.GetOrdinal("prioridad")), null);
                    }else{
                        return new Result<int>(0, new Error("Error al consultar prioridad maxima", idArticulo.ToString(), null));
                    }
                    
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo Proveedor: Consulta priorida maxima", e);
                return new Result<int>(0, new Error("Error al consultar prioridad maxima", idArticulo.ToString(), new Error(e.Message, idArticulo.ToString(), null)));
            }    
        }

        public Result<int> guardar(ArticuloProveedor proveedor)
        {
            IDataReader dr = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    dr = conn.ExecuteProcedureReader("spGuardaArticuloProveedor",
                        new DbParameterDefinition(DbType.Int16, "@idArticulo", proveedor.idArticulo),
                        new DbParameterDefinition(DbType.Int16, "@idProveedor", proveedor.idProveedor),
                        new DbParameterDefinition(DbType.Int16, "@prioridad", proveedor.prioridad),
                        new DbParameterDefinition(DbType.Decimal, "@costo", proveedor.costo));
                    if (dr.Read())
                    {
                        proveedor = crearArticuloProveedor(dr);
                        return new Result<int>(proveedor.idArticuloProveedor, null);
                    }
                    else
                    {
                        return new Result<int>(0, new Error("Error al agregar Proveedor a articulo", proveedor.idProveedor.ToString()));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo Proveedor: Guardar", e);
                return new Result<int>(0, new Error("Error al agregar Proveedor a articulo", proveedor.idProveedor.ToString(), new Error(e.Message, proveedor.idProveedor.ToString(), null)));
            }         
        }

        public Result<int> actualizar(ArticuloProveedor proveedor)
        {
            IDataReader dr = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    dr = conn.ExecuteProcedureReader("spActualizaArticuloProveedor",
                        new DbParameterDefinition(DbType.Decimal, "@costo", proveedor.costo),
                        new DbParameterDefinition(DbType.String, "@idArticuloProveedor", proveedor.idArticuloProveedor));

                    if (dr.Read())
                    {
                        proveedor = crearArticuloProveedor(dr);
                        return new Result<int>(proveedor.idArticuloProveedor, null);
                    }
                    else
                    {
                        return new Result<int>(0, new Error("Error al actualizar Proveedor", proveedor.idArticuloProveedor.ToString()));
                    }
                }               
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo Proveedor: Actualizar", e);
                return new Result<int>(0, new Error("No se ha podido actualizar Proveedor", proveedor.idArticuloProveedor.ToString(), new Error(e.Message, proveedor.idArticuloProveedor.ToString())));
            }  
        }

        public Result<bool> eliminar(ArticuloProveedor proveedor)
        {
            int res = 0;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    res = conn.ExecuteProcedureNonQuery("spEliminaArticuloProveedor",
                        new DbParameterDefinition(DbType.Int16, "@idArticuloProveedor", proveedor.idArticuloProveedor));

                    if (res == 1)
                    {
                        return new Result<bool>(true, null);
                    }
                    else
                    {
                        return new Result<bool>(false, new Error("Error al eliminar Proveedor", proveedor.idArticuloProveedor.ToString()));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo Proveedor: Eliminar", e);
                return new Result<bool>(false, new Error("Error al eliminar Proveedor", proveedor.idArticuloProveedor.ToString(), new Error(e.Message, proveedor.idArticuloProveedor.ToString())));
            }  
        }

        public Result<List<ArticuloProveedor>> consultaPorArticulo(int idArticulo)
        {
            List<ArticuloProveedor> list = new List<ArticuloProveedor>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaArticuloProveedorPorArticulo",
                        new DbParameterDefinition(DbType.Int16, "@idArticulo", idArticulo));
                    while (dr.Read())
                    {
                        list.Add(crearArticuloProveedor(dr));
                    }
                }

                if (list.Count == 0)
                {
                    return new Result<List<ArticuloProveedor>>(list, new Error("No se encontraron registros.", idArticulo.ToString()));
                }
                else
                {
                    return new Result<List<ArticuloProveedor>>(list, null);
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo Proveedor: Consulta por articulo", e);
                return new Result<List<ArticuloProveedor>>(list, new Error("No se encontraron registros.", idArticulo.ToString(), new Error(e.Message, idArticulo.ToString())));
            }
        }

        public Result<ArticuloProveedor> consultaPorId(int idArticuloProveedor)
        {
            ArticuloProveedor proveedor = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaArticuloProveedorPorId",
                        new DbParameterDefinition(DbType.Int16, "@idArticuloProveedor", idArticuloProveedor));
                    if (dr.Read())
                    {
                        proveedor =  crearArticuloProveedor(dr);
                        return new Result<ArticuloProveedor>(proveedor, null);
                    }
                    else
                    {
                        return new Result<ArticuloProveedor>(null, new Error("No se encontraron registros.", idArticuloProveedor.ToString()));
                    }
                }
                
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo Proveedor: Consulta por id", e);
                return new Result<ArticuloProveedor>(null, new Error("No se encontraron registros.", idArticuloProveedor.ToString(), new Error(e.Message, idArticuloProveedor.ToString())));
            }
        }

        public Result<ArticuloProveedor> consultaPorProveedorYArticulo(int idArticulo, int idProveedor)
        {
            ArticuloProveedor proveedor = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaArticuloProveedorPorArticuloYProveedor",
                        new DbParameterDefinition(DbType.Int16, "@idArticulo", idArticulo),
                        new DbParameterDefinition(DbType.Int16, "@idProveedor", idProveedor));
                    if (dr.Read())
                    {
                        proveedor = crearArticuloProveedor(dr);
                        return new Result<ArticuloProveedor>(proveedor, null);
                    }
                    else
                    {
                        return new Result<ArticuloProveedor>(null, new Error("No se encontraron registros.", idProveedor.ToString()));
                    }
                }

            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo Proveedor: Consulta por proveedor y articulo", e);
                return new Result<ArticuloProveedor>(null, new Error("No se encontraron registros.", idProveedor.ToString(), new Error(e.Message, idProveedor.ToString())));
            }
        }

        //por id Articulo traer id_articulo_proveedor, prioridad, claveproveedor, nombre, costo en ese orden preferentemente
        public Result<DataTable> consultaPorArticuloDataTable(int idArticulo)
        {
           Result<DataTable> result;
           try
           {
               using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
               {
                   using (DataTable dt = conn.ExecuteProcedureDataTable("spConsultaArticuloProveedorPorArticuloDataTable",
                       new DbParameterDefinition(DbType.Int16, "@idArticulo", idArticulo)))
                   {
                       result = new Result<DataTable>(dt, null);
                   }
               }
           }
           catch (Exception ex)
           {
               iLogger.LogException("Articulo Proveedor: Consulta por Articulo Data Table", ex);
               result = new Result<DataTable>(null, new Error(ex.Message, idArticulo.ToString()));
           }
           return result;
        }



        public Result<int> actualizarPrioridad(ArticuloProveedor proveedor)
        {
            IDataReader dr = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    dr = conn.ExecuteProcedureReader("spActualizaPrioridadArticuloProveedor",
                        new DbParameterDefinition(DbType.Decimal, "@prioridad", proveedor.prioridad),
                        new DbParameterDefinition(DbType.String, "@idArticuloProveedor", proveedor.idArticuloProveedor));

                    if (dr.Read())
                    {
                        proveedor = crearArticuloProveedor(dr);
                        return new Result<int>(proveedor.idArticuloProveedor, null);
                    }
                    else
                    {
                        return new Result<int>(0, new Error(Errores.SIN_ACTUALIZAR, proveedor.idArticuloProveedor.ToString()));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo Proveedor: Actualizar prioridad", e);
                return new Result<int>(0, new Error(Errores.SIN_ACTUALIZAR, proveedor.idArticuloProveedor.ToString(), new Error(e.Message, proveedor.idArticuloProveedor.ToString())));
            }  
        }

        private ArticuloProveedor crearArticuloProveedor(IDataReader dr)
        {
            string clave = dr.GetString(dr.GetOrdinal("clave"));
            int idArticuloProveedor = (int)dr.GetValue(dr.GetOrdinal("id_articulo_proveedor"));
            int idArticulo = (int)dr.GetValue(dr.GetOrdinal("id_articulo"));
            int idProveedor = (int)dr.GetValue(dr.GetOrdinal("id_proveedor"));
            int prioridad = (int)dr.GetValue(dr.GetOrdinal("prioridad"));
            Decimal costo = dr.GetDecimal(dr.GetOrdinal("costo"));
            DateTime fechaAlta = dr.GetDateTime(dr.GetOrdinal("fecha_alta"));

            return new ArticuloProveedor(clave, idArticuloProveedor, idArticulo, idProveedor, prioridad, costo, fechaAlta);
        }


        public Result<bool> actualizarCostosPorCompra(List<ArticuloProveedorCosto> listaArticulos, SqlConnection sqlConn, SqlTransaction sqlTrans)
        {
            DataTable tablaArticulos = CollectionHelper.ConvertTo<ArticuloProveedorCosto>(listaArticulos);
            try
            {
                using (SqlCommand sqlCmd = new SqlCommand("spActualizaCostoArticuloProveedor", sqlConn, sqlTrans))
                {
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@listaArticulos", tablaArticulos);
                    using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
                    {
                        if (sqlDR.Read())
                        {
                            return new Result<bool>(true, null);
                        }
                        else
                        {
                            return new Result<bool>(false, new Error(Errores.SIN_GUARDAR, ""));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo Proveedor: Actualizar costos por compra", e);
                return new Result<bool>(false, new Error(e.Message, ""));
            }
        }
    }
}
