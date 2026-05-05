using Core.Auxiliares;
using Core.Extensiones;
using Core.Interfaces.Logger;
using Core.Interfaces.MovimientoAlmacen;
using Core.Modelos;
using DPUruNet;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Repositorio.MovimientosAlmacen
{
    public class DAOOrdenCompraDetalle : IOrdenCompraDetalle
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();

        public Result<List<ListaIDs>> cotejar(List<ListaIDs> lstOrden, List<ListaIDs> lstGrid, List<ListaIDsCantidad> lstGridCantidad)
        {
            List<ListaIDs> result = new List<ListaIDs>();
            List<ListaIDsCantidad> artrest = new List<ListaIDsCantidad>();

            try
            {
                using (SqlConnection conn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
                {
                    conn.Open();

                    // --- PASO 1: LEER DATOS ---
                    // Nota: Aquí lo ideal sería un solo SELECT con todos los IDs, 
                    // pero mantendremos tu estructura optimizando el comando.
                    // Lo ideal traer toda la orden y cotejar aquí
                    string query = "SELECT ocd.id_articulo, cantidad FROM orden_compra_detalle ocd WHERE id_orden_compra_detalle = @id";

                    foreach (ListaIDs itemOrden in lstOrden)
                    {
                        using (SqlCommand comando = new SqlCommand(query, conn))
                        {
                            comando.Parameters.AddWithValue("@id", itemOrden.id);
                            using (SqlDataReader dr = comando.ExecuteReader())
                            {
                                if (dr.Read())
                                {
                                    int idArticuloBD = dr.GetInt32(0);
                                    decimal cantidade = dr.GetDecimal(1);

                                    foreach (ListaIDsCantidad itemGrid in lstGridCantidad)
                                    {
                                        if (idArticuloBD == itemGrid.id)
                                        {
                                            decimal nuevaCantidad = cantidade  - itemGrid.cantidad;
                                            
                                            artrest.Add(new ListaIDsCantidad(itemOrden.id, nuevaCantidad));

                                            if (nuevaCantidad <= 0) result.Add(itemOrden);
                                        }
                                    }
                                }
                            }
                        }
                    }

                    // --- PASO 2: ACTUALIZAR DATOS (Misma conexión, misma transacción) ---
                    if (artrest.Count > 0)
                    {
                        using (SqlTransaction trans = conn.BeginTransaction())
                        {
                            try
                            {
                                // Usamos un solo objeto SqlCommand y solo cambiamos los valores de los parámetros
                                string queryUpdate = "UPDATE orden_compra_detalle SET cantidad = @cant WHERE id_orden_compra_detalle = @id";
                                using (SqlCommand cmdUpdate = new SqlCommand(queryUpdate, conn, trans))
                                {
                                    cmdUpdate.Parameters.Add("@cant", SqlDbType.Decimal);
                                    cmdUpdate.Parameters.Add("@id", SqlDbType.Int);

                                    foreach (ListaIDsCantidad arti in artrest)
                                    {
                                        cmdUpdate.Parameters["@cant"].Value = arti.cantidad;
                                        cmdUpdate.Parameters["@id"].Value = arti.id;
                                        cmdUpdate.ExecuteNonQuery();
                                    }
                                }
                                trans.Commit();
                            }
                            catch
                            {
                                trans.Rollback();
                                throw new Exception("Error al actualizar las cantidades en bloque.");
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error: " + e.Message);
                return new Result<List<ListaIDs>>(null,  null); 
            }

            return new Result<List<ListaIDs>>(result, null);
        }
        public Result<int> guardar(OrdenCompraDetalle ordenCompraDetalle)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spGuardaOrdenCompraDetalle",
                        new DbParameterDefinition(DbType.Int32, "@id_orden_compra", ordenCompraDetalle.id_orden_compra),
                        new DbParameterDefinition(DbType.Int32, "@id_articulo", ordenCompraDetalle.id_articulo),
                        new DbParameterDefinition(DbType.Int32, "@consecutivo", ordenCompraDetalle.consecutivo),
                        new DbParameterDefinition(DbType.Decimal, "@cantidad", ordenCompraDetalle.cantidad),
                        new DbParameterDefinition(DbType.Decimal, "@costo_unitario", Herramientas.redondearSiempreArriba( ordenCompraDetalle.costo_unitario, 6)),
                        new DbParameterDefinition(DbType.Int32, "@id_unidad_medida", ordenCompraDetalle.id_unidad_medida),
                        new DbParameterDefinition(DbType.Decimal, "@descuento", Herramientas.redondearSiempreArriba(ordenCompraDetalle.descuento.HasValue ? ordenCompraDetalle.descuento.Value : 0, 6)),
                        new DbParameterDefinition(DbType.Decimal, "@importe", Herramientas.redondearSiempreArriba(ordenCompraDetalle.importe, 6))))
                    {
                        if (reader.Read())
                        {
                            int idOrdenCompraDetalle = reader.GetInt32(reader.GetOrdinal("id_orden_compra_detalle"));
                            return new Result<int>(idOrdenCompraDetalle, null);
                        }
                        else
                        {
                            return new Result<int>(0, new Error(Errores.SIN_GUARDAR, ""));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Orden compra detalle: Guardar", ex);
                return new Result<int>(0, new Error(ex.Message, ""));
            }
        }
        public Result<int> actualizar(OrdenCompraDetalle ordenCompraDetalle)
        {
            throw new NotImplementedException();
        }
        public Result<OrdenCompraDetalle> consultaPorId(int idOrdenCompraDetalle)
        {
            throw new NotImplementedException();
        }
        public Result<List<OrdenCompraDetalle>> consultaPorOrdenCompra(OrdenCompraDetalle ordenCompraDetalle)
        {
            throw new NotImplementedException();
        }
        public Result<DataTable> consultaPorOrdenCompra(int idOrdenCompra)
        {
            Result<DataTable> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (DataTable dt = conn.ExecuteProcedureDataTable("spConsultaOrdenCompraDetallePorIdOrdenCompra",
                        new DbParameterDefinition(DbType.Int32, "@idOrdenCompra", idOrdenCompra)))
                    {
                        result = new Result<DataTable>(dt, null);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Orden compra detalle: Consultar por orden de compra", ex);
                result = new Result<DataTable>(null, new Error(ex.Message, idOrdenCompra.ToString()));
            }
            return result;
        }
        public Result<System.Data.DataTable> consultaPorOrdenCompraDataTable(OrdenCompraDetalle ordenCompraDetalle)
        {
            throw new NotImplementedException();
        }
        public Result<bool> actualizarIngresado(List<ListaIDs> lstIDs, int idMovimiento, SqlConnection sqlConn, SqlTransaction sqlTrans)
        {
            DataTable tablaIDs = CollectionHelper.ConvertTo<ListaIDs>(lstIDs);
            try
            {
                //using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
                //{
                    using (SqlCommand sqlCmd = new SqlCommand("spActualizarIngresadoOCD", sqlConn, sqlTrans))
                    {
                        //sqlConn.Open();
                        sqlCmd.CommandType = CommandType.StoredProcedure;
                        sqlCmd.Parameters.AddWithValue("@idMovimiento", idMovimiento);
                        sqlCmd.Parameters.AddWithValue("@tablaIDs", tablaIDs);
                        using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
                        {
                            if (sqlDR.Read())
                            {
                                bool ok = sqlDR.GetBoolean(sqlDR.GetOrdinal("ok"));
                                return new Result<bool>(ok, null);
                            }
                            else
                            {
                                return new Result<bool>(false, new Error(Errores.SIN_GUARDAR, ""));
                            }
                        }
                    }
                //}
            }
            catch (Exception e)
            {
                iLogger.LogException("Orden compra detalle: Actualizar ingresado", e);
                return new Result<bool>(false, new Error(e.Message, ""));
            }
        }
        public Result<DataTable> consultarListaArticulos(string query)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (DataTable dt = conn.ExecuteSqlTextDataTable(query))
                    {
                        if (dt.Rows.Count > 0)
                        {
                            return new Result<DataTable>(dt, null);
                        }
                        else
                        {
                            return new Result<DataTable>(null, new Error(Errores.SIN_RESULTADOS, "Orden Compra Detalle"));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Orden compra detalle: Consultar lista articulos", e);
                return new Result<DataTable>(null, new Error(e.Message, "Orden Compra Detalle"));
            }
        }
    }
}