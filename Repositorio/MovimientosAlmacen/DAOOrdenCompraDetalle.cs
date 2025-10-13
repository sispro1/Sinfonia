using Core.Auxiliares;
using Core.Extensiones;
using Core.Interfaces.Logger;
using Core.Interfaces.MovimientoAlmacen;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Repositorio.MovimientosAlmacen
{
    public class DAOOrdenCompraDetalle : IOrdenCompraDetalle
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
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
                        new DbParameterDefinition(DbType.Int16, "@idOrdenCompra", idOrdenCompra)))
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