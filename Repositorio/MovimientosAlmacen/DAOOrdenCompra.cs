using Core.Auxiliares;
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
using Core.Extensiones;

namespace Repositorio.MovimientosAlmacen
{
    public class DAOOrdenCompra : IOrdenCompraABC
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<int> guardar(OrdenCompra ordenCompra)//cambiar a 6 decimales
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spGuardaOrdenCompra",
                        new DbParameterDefinition(DbType.Int32, "@id_sucursal", ordenCompra.id_sucursal),
                        new DbParameterDefinition(DbType.String, "@folio", ordenCompra.folio),
                        new DbParameterDefinition(DbType.String, "@observaciones", ordenCompra.observaciones),
                        new DbParameterDefinition(DbType.Decimal, "@subtotal", Herramientas.redondearSiempreArriba(ordenCompra.subtotal,6)),
                        new DbParameterDefinition(DbType.Decimal, "@descuento", Herramientas.redondearSiempreArriba(ordenCompra.descuento.Value, 6)),
                        new DbParameterDefinition(DbType.Decimal, "@total_neto", Herramientas.redondearSiempreArriba(ordenCompra.total_neto, 6)),
                        new DbParameterDefinition(DbType.Int32, "@id_proveedor", ordenCompra.id_proveedor),
                        new DbParameterDefinition(DbType.DateTime, "@fecha_fin_vigencia", ordenCompra.fecha_fin_vigencia)))
                    {
                        if (reader.Read())
                        {
                            int idOrdenCompra = reader.GetInt32(reader.GetOrdinal("id_orden_compra"));
                            return new Result<int>(idOrdenCompra, null);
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
                iLogger.LogException("Orden compra: Guardar", ex);
                return new Result<int>(0, new Error(ex.Message, ""));
            }
        }

        public List<Premovimiento> consultaPremovimientosPendientes()
        {
            List<Premovimiento> list = new List<Premovimiento>();
            try
            {

                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaPremovimientoSalidaPendiente"))
                    {
                        while (reader.Read())
                        {
                            list.Add(crearPremovimiento(reader));
                        }
                        return list;
                    }
                }
            }
            catch (Exception e)
            {
                //iLogger.LogException("Orden compra: Consulta por proveedor", e);
                //return new Result<List<OrdenCompra>>(null, new Error(e.Message, ""));
            }
            return list;
        }

        private Premovimiento crearPremovimiento(IDataReader dr)
        {
            Premovimiento premovimiento = new Premovimiento();

            premovimiento.idPremovimiento = dr.GetInt32(dr.GetOrdinal("idPremovimiento"));
            //int id_orden_compra = dr.GetInt32(dr.GetOrdinal("id_orden_compra"));
            //int id_sucursal = dr.GetInt32(dr.GetOrdinal("id_sucursal"));
            premovimiento.folio = dr.GetString(dr.GetOrdinal("folio"));
            premovimiento.fecha = dr.GetDateTime(dr.GetOrdinal("fecha"));
            premovimiento.SucursalDestino = dr.GetString(dr.GetOrdinal("Destino"));
            //String observaciones = dr.IsDBNull(dr.GetOrdinal("observaciones")) ? "" : dr.GetString(dr.GetOrdinal("observaciones"));
            //Decimal subtotal = dr.GetDecimal(dr.GetOrdinal("subtotal"));
            //Decimal total_neto = dr.GetDecimal(dr.GetOrdinal("total_neto"));
            //Decimal descuento = dr.GetDecimal(dr.GetOrdinal("descuento"));
            //DateTime fecha_registro = dr.GetDateTime(dr.GetOrdinal("fecha_registro"));
            //int id_proveedor = dr.GetInt32(dr.GetOrdinal("id_proveedor"));
            //DateTime? fecha_cancelado = dr.IsDBNull(dr.GetOrdinal("fecha_cancelado")) ? (DateTime?)null : dr.GetDateTime(dr.GetOrdinal("fecha_cancelado"));
            //DateTime fecha_fin_vigencia = dr.GetDateTime(dr.GetOrdinal("fecha_fin_vigencia"));
            //int id_estado = dr.GetInt32(dr.GetOrdinal("id_promovimiento_almacen_estado"));

            //return new OrdenCompra(id_orden_compra, id_sucursal, folio, observaciones, subtotal, total_neto, descuento, fecha_registro, id_proveedor, fecha_cancelado, fecha_fin_vigencia, id_estado);

            return premovimiento;
        }
        public Result<int> actualizar(OrdenCompra ordenCompra)
        {
            throw new NotImplementedException();
        }
        public Result<List<OrdenCompra>> consultaPorProveedor(int idProveedor)
        {
            try
            {
                List<OrdenCompra> list = new List<OrdenCompra>();
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaOrdenCompraVigentePorProveedor",
                        new DbParameterDefinition(DbType.String, "@idProveedor", idProveedor)))
                    {
                        while (reader.Read())
                        {
                            list.Add(crearOrdenCompra(reader));                            
                        }
                        if (list.Count > 0)
                        {
                            return new Result<List<OrdenCompra>>(list, null);
                        }
                        else
                        {
                            return new Result<List<OrdenCompra>>(null, new Error(Errores.SIN_RESULTADOS, ""));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Orden compra: Consulta por proveedor", e);
                return new Result<List<OrdenCompra>>(null, new Error(e.Message, ""));
            }
        }
        public Result<OrdenCompra> consultaPorFolio(string folio)
        {
            try
            {
                List<OrdenCompra> list = new List<OrdenCompra>();
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaOrdenCompraPorFolio",
                        new DbParameterDefinition(DbType.String, "@folio", folio)))
                    {
                        if (reader.Read())
                        {
                            return new Result<OrdenCompra>(crearOrdenCompra(reader), null);
                        }
                        else
                        {
                            return new Result<OrdenCompra>(null, new Error(Errores.SIN_RESULTADOS, ""));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Orden compra: Consulta por folio", e);
                return new Result<OrdenCompra>(null, new Error(e.Message, ""));
            }
        }
        public Result<OrdenCompra> consultaPorId(int idOrdenCompra)
        {
            throw new NotImplementedException();
        }
        private OrdenCompra crearOrdenCompra(IDataReader dr)
        {
            int id_orden_compra = dr.GetInt32(dr.GetOrdinal("id_orden_compra"));
            int id_sucursal = dr.GetInt32(dr.GetOrdinal("id_sucursal"));
            String folio = dr.GetString(dr.GetOrdinal("folio"));
            String observaciones = dr.IsDBNull(dr.GetOrdinal("observaciones")) ? "" : dr.GetString(dr.GetOrdinal("observaciones"));
            Decimal subtotal = dr.GetDecimal(dr.GetOrdinal("subtotal"));
            Decimal total_neto = dr.GetDecimal(dr.GetOrdinal("total_neto"));
            Decimal descuento = dr.GetDecimal(dr.GetOrdinal("descuento"));
            DateTime fecha_registro = dr.GetDateTime(dr.GetOrdinal("fecha_registro"));
            int id_proveedor = dr.GetInt32(dr.GetOrdinal("id_proveedor"));
            DateTime? fecha_cancelado = dr.IsDBNull(dr.GetOrdinal("fecha_cancelado")) ? (DateTime?)null : dr.GetDateTime(dr.GetOrdinal("fecha_cancelado"));
            DateTime fecha_fin_vigencia = dr.GetDateTime(dr.GetOrdinal("fecha_fin_vigencia"));
            int id_estado = dr.GetInt32(dr.GetOrdinal("id_promovimiento_almacen_estado"));

            return new OrdenCompra(id_orden_compra, id_sucursal, folio, observaciones, subtotal, total_neto, descuento, fecha_registro, id_proveedor, fecha_cancelado, fecha_fin_vigencia, id_estado);
        }
        public Result<MovimientoAlmacenEncabezado> consultarPorListaId(List<int> lstIds)
        {
            Result<MovimientoAlmacenEncabezado> res = null;
            string referencia = "";
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    foreach (int id in lstIds)
                    {
                        using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaOrdenCompraPorId",
                            new DbParameterDefinition(DbType.Int32, "@idOrdenCompra", id)))
                        {
                            if (reader.Read())
                            {
                                string folio = reader.GetString(reader.GetOrdinal("folio"));
                                if (string.IsNullOrWhiteSpace(referencia))
                                {
                                    referencia = folio;
                                }
                                else
                                {
                                    referencia += "," + folio;
                                }
                                MovimientoAlmacenEncabezado mae = crearMovimientoAlmacenEncabezado(reader, referencia);
                                res =  new Result<MovimientoAlmacenEncabezado>(mae, null);
                            }
                            else
                            {
                                res = new Result<MovimientoAlmacenEncabezado>(null, new Error(Errores.SIN_RESULTADOS, ""));
                            }
                        }
                    }
                    return res;
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Orden compra: Consultar por ids", e);
                return new Result<MovimientoAlmacenEncabezado>(null, new Error(e.Message, ""));
            }
        }
        private MovimientoAlmacenEncabezado crearMovimientoAlmacenEncabezado(IDataReader reader, string referencia)
        {
            //int idMovimientoAlmacen = reader.GetInt32(reader.GetOrdinal("id_movimiento_almacen"));
            //int idTipoMovimientoAlmacen = reader.GetInt32(reader.GetOrdinal("id_movimiento_almacen_tipo"));
            //int idSucursal = reader.GetInt32(reader.GetOrdinal("id_sucursal"));
            //int idAlmacen = reader.GetInt32(reader.GetOrdinal("id_almacen"));
            //int idCaja = reader.GetInt32(reader.GetOrdinal("id_caja"));
            DateTime fechaRegistro = reader.GetDateTime(reader.GetOrdinal("fecha_registro"));
            string observaciones = reader.GetString(reader.GetOrdinal("observaciones"));
            int idProveedor = reader.GetInt32(reader.GetOrdinal("id_proveedor"));
            string claveProveedor = reader.GetString(reader.GetOrdinal("clave_proveedor"));
            string nombreProveedor = reader.GetString(reader.GetOrdinal("nombre_proveedor"));

            //decimal subtotal = reader.GetDecimal(reader.GetOrdinal("subtotal"));
            decimal descuento = reader.GetDecimal(reader.GetOrdinal("descuento"));
            //decimal totalNeto = reader.GetDecimal(reader.GetOrdinal("total_neto"));
            
            //int idusuarioLogueado = reader.GetInt32(reader.GetOrdinal("id_usuario_logueado"));
            //int idUsuarioAutorizo = reader.GetInt32(reader.GetOrdinal("id_usuario_autorizo"));
            ////No forzosos
            //int idFacturacion = reader.GetInt32(reader.GetOrdinal("id_facturacion"));
            ////string referencia = reader.GetString(reader.GetOrdinal("referencia"));
            //string codigoAutorizacion = reader.GetString(reader.GetOrdinal("codigo_autorizacion"));
            //string folioFiscal = reader.GetString(reader.GetOrdinal("folio_fiscal"));
            //int idSucursalOrigen = reader.GetInt32(reader.GetOrdinal("id_sucursal_origen"));
            //int idSucursalDestino = reader.GetInt32(reader.GetOrdinal("id_sucursal_destino"));
            //int idAlmacenOrigen = reader.GetInt32(reader.GetOrdinal("id_almacen_origen"));
            
            //int idCliente = reader.GetInt32(reader.GetOrdinal("id_cliente"));
            //int idConsolidacion = reader.GetInt32(reader.GetOrdinal("id_consolidacion"));
            //DateTime fechaCancelado = reader.GetDateTime(reader.GetOrdinal("fecha_cancelado"));
            //DateTime fechaDevuelto = reader.GetDateTime(reader.GetOrdinal("fecha_devuelto"));

            return new MovimientoAlmacenEncabezado(fechaRegistro, observaciones, referencia, idProveedor, claveProveedor, nombreProveedor, descuento);
        }
        public Result<bool> actualizarEstado(List<ListaIDs> lstIds, SqlConnection sqlConn, SqlTransaction sqlTrans)
        {
            DataTable tablaIDs = CollectionHelper.ConvertTo<ListaIDs>(lstIds);
            try
            {
                //using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
                //{
                    using (SqlCommand sqlCmd = new SqlCommand("spActualizarEstadoOrdenCompra", sqlConn, sqlTrans))
                    {
                        //sqlConn.Open();
                        sqlCmd.CommandType = CommandType.StoredProcedure;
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
                iLogger.LogException("Orden compra: Actualizar estado", e);
                return new Result<bool>(false, new Error(e.Message, ""));
            }
        }

        public PreOrdenes consultaPreOrdenPendientes(EsquemaMovimientosAlmacen mov)
        {
            PreOrdenes lst = new PreOrdenes();
            List<PreOrden> list = new List<PreOrden>();
            List<PreOrdenT>listT = new List<PreOrdenT>();
            try
            {
                string query = "spConsultaPreOrdenPendiente";

                using (SqlConnection conn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
                {
                    using(SqlCommand command = new SqlCommand(query,conn))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@mov",(int)mov);
                        conn.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if((int)mov == 1)
                            {
                                while (reader.Read())
                                {
                                    list.Add(crearPreOrden(reader));
                                }
                                lst.PreOrdenC = list;
                            }
                            else
                            {
                                while (reader.Read())
                                {
                                    listT.Add(crearPreOrdenT(reader));
                                }
                                lst.PreOrdenT = listT;
                            }
                        }

                    }
                }
            }
            catch (Exception e)
            {                
                //iLogger.LogException("Orden compra: Consulta por proveedor", e);
                //return new Result<List<OrdenCompra>>(null, new Error(e.Message, ""));
            }
            return lst;
        }

        //public List<PreOrden> consultaPreOrdenPendientes()
        //{
        //    List<PreOrden> list = new List<PreOrden>();
        //    try
        //    {

        //        using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
        //        {
        //            using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaPreOrdenPendiente"))
        //            {
        //                while (reader.Read())
        //                {
        //                    list.Add(crearPreOrden(reader));
        //                }
        //                return list;
        //            }
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        //iLogger.LogException("Orden compra: Consulta por proveedor", e);
        //        //return new Result<List<OrdenCompra>>(null, new Error(e.Message, ""));
        //    }
        //    return list;
        //}

        private PreOrden crearPreOrden(IDataReader dr)
        {
            PreOrden premovimiento = new PreOrden();

            premovimiento.idPreOrden = dr.GetInt32(dr.GetOrdinal("idPremovimiento"));
            //int id_orden_compra = dr.GetInt32(dr.GetOrdinal("id_orden_compra"));
            //int id_sucursal = dr.GetInt32(dr.GetOrdinal("id_sucursal"));
            premovimiento.folio = dr.GetString(dr.GetOrdinal("folio"));
            premovimiento.fecha = dr.GetDateTime(dr.GetOrdinal("fecha"));
            premovimiento.Proveedor = dr.GetString(dr.GetOrdinal("proveedor"));
            //String observaciones = dr.IsDBNull(dr.GetOrdinal("observaciones")) ? "" : dr.GetString(dr.GetOrdinal("observaciones"));
            //Decimal subtotal = dr.GetDecimal(dr.GetOrdinal("subtotal"));
            //Decimal total_neto = dr.GetDecimal(dr.GetOrdinal("total_neto"));
            //Decimal descuento = dr.GetDecimal(dr.GetOrdinal("descuento"));
            //DateTime fecha_registro = dr.GetDateTime(dr.GetOrdinal("fecha_registro"));
            //int id_proveedor = dr.GetInt32(dr.GetOrdinal("id_proveedor"));
            //DateTime? fecha_cancelado = dr.IsDBNull(dr.GetOrdinal("fecha_cancelado")) ? (DateTime?)null : dr.GetDateTime(dr.GetOrdinal("fecha_cancelado"));
            //DateTime fecha_fin_vigencia = dr.GetDateTime(dr.GetOrdinal("fecha_fin_vigencia"));
            //int id_estado = dr.GetInt32(dr.GetOrdinal("id_promovimiento_almacen_estado"));

            //return new OrdenCompra(id_orden_compra, id_sucursal, folio, observaciones, subtotal, total_neto, descuento, fecha_registro, id_proveedor, fecha_cancelado, fecha_fin_vigencia, id_estado);

            return premovimiento;
        }

        private PreOrdenT crearPreOrdenT(IDataReader dr)
        {
            PreOrdenT premovimiento = new PreOrdenT();

            premovimiento.idPreOrden = dr.GetInt32(dr.GetOrdinal("idPremovimiento"));
            //int id_orden_compra = dr.GetInt32(dr.GetOrdinal("id_orden_compra"));
            //int id_sucursal = dr.GetInt32(dr.GetOrdinal("id_sucursal"));
            premovimiento.folio = dr.GetString(dr.GetOrdinal("folio"));
            premovimiento.fecha = dr.GetDateTime(dr.GetOrdinal("fecha"));
            premovimiento.Sucursal_Origen = dr.GetString(dr.GetOrdinal("sucursal_origen"));
            //String observaciones = dr.IsDBNull(dr.GetOrdinal("observaciones")) ? "" : dr.GetString(dr.GetOrdinal("observaciones"));
            //Decimal subtotal = dr.GetDecimal(dr.GetOrdinal("subtotal"));
            //Decimal total_neto = dr.GetDecimal(dr.GetOrdinal("total_neto"));
            //Decimal descuento = dr.GetDecimal(dr.GetOrdinal("descuento"));
            //DateTime fecha_registro = dr.GetDateTime(dr.GetOrdinal("fecha_registro"));
            //int id_proveedor = dr.GetInt32(dr.GetOrdinal("id_proveedor"));
            //DateTime? fecha_cancelado = dr.IsDBNull(dr.GetOrdinal("fecha_cancelado")) ? (DateTime?)null : dr.GetDateTime(dr.GetOrdinal("fecha_cancelado"));
            //DateTime fecha_fin_vigencia = dr.GetDateTime(dr.GetOrdinal("fecha_fin_vigencia"));
            //int id_estado = dr.GetInt32(dr.GetOrdinal("id_promovimiento_almacen_estado"));

            //return new OrdenCompra(id_orden_compra, id_sucursal, folio, observaciones, subtotal, total_neto, descuento, fecha_registro, id_proveedor, fecha_cancelado, fecha_fin_vigencia, id_estado);

            return premovimiento;
        }

    }
}