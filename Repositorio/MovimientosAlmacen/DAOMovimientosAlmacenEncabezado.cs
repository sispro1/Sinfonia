using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Interfaces.MovimientoAlmacen;
using Core.Modelos;
using System.Data;
using Repositorio.Extensions.DatabaseExtensions;
using Core.Auxiliares;
using System.Data.SqlClient;
using Core.Interfaces.Logger;

namespace Repositorio.MovimientosAlmacen
{
    public class DAOMovimientosAlmacenEncabezado : IMovimientoAlmacenEncabezado
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<MovimientoAlmacenEncabezado> ActulizarCostosCompra(int idMovimiento)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaMAEPorIdMovimiento",
                        new DbParameterDefinition(DbType.Int32, "@idMovimiento", idMovimiento)))
                    {
                        if (reader.Read())
                        {
                            MovimientoAlmacenEncabezado mae = crearMovimientoAlmacenEncabezado(reader);
                            return new Result<MovimientoAlmacenEncabezado>(mae, null);
                        }
                        else
                        {
                            return new Result<MovimientoAlmacenEncabezado>(null, new Error(Errores.SIN_RESULTADOS, ""));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Movimiento almacen encabezado: Consultar por id", e);
                return new Result<MovimientoAlmacenEncabezado>(null, new Error(e.Message, ""));
            }
        }

        public Result<MovimientoAlmacenEncabezado> consultarInformacionPremovimientoPorid(int idPremovimiento)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaMovimientoAlmacenPrePorId",
                        new DbParameterDefinition(DbType.Int32, "@idPremovimiento", idPremovimiento)))
                    {
                        if (reader.Read())
                        {
                            MovimientoAlmacenEncabezado mae = crearMovimientoAlmacenEncabezadoPre(reader);
                            return new Result<MovimientoAlmacenEncabezado>(mae, null);
                        }
                        else
                        {
                            return new Result<MovimientoAlmacenEncabezado>(null, new Error(Errores.SIN_RESULTADOS, ""));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Movimiento almacen encabezado: Consultar por folio y tipo", e);
                return new Result<MovimientoAlmacenEncabezado>(null, new Error(e.Message, ""));
            }
        }


        public Result<MovimientoAlmacenEncabezado> consultarInformacionPorIdMovimientoPre(int idMovimiento)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaMAEPorIdMovimientoPre",
                        new DbParameterDefinition(DbType.Int32, "@idMovimiento", idMovimiento)))
                    {
                        if (reader.Read())
                        {
                            MovimientoAlmacenEncabezado mae = crearMovimientoAlmacenEncabezadoPre(reader);
                            return new Result<MovimientoAlmacenEncabezado>(mae, null);
                        }
                        else
                        {
                            return new Result<MovimientoAlmacenEncabezado>(null, new Error(Errores.SIN_RESULTADOS, ""));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Movimiento almacen encabezado: Consultar por id", e);
                return new Result<MovimientoAlmacenEncabezado>(null, new Error(e.Message, ""));
            }
        }
        public Result<MovimientoAlmacenEncabezado> consultarInformacionPorFolio(string folio)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaMAEPorFolioMovimiento",
                        new DbParameterDefinition(DbType.String, "@folio", folio)))
                    {
                        if (reader.Read())
                        {
                            MovimientoAlmacenEncabezado mae = crearMovimientoAlmacenEncabezado(reader);
                            return new Result<MovimientoAlmacenEncabezado>(mae, null);
                        }
                        else
                        {
                            return new Result<MovimientoAlmacenEncabezado>(null, new Error(Errores.SIN_RESULTADOS, ""));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Movimiento almacen encabezado: Consultar por folio", e);
                return new Result<MovimientoAlmacenEncabezado>(null, new Error(e.Message, ""));
            }
        }
        public Result<Tuple<int, string>> guardar(MovimientoAlmacenEncabezado movimiento, int tipoMovimiento, string idReferencia, SqlConnection sqlConn, SqlTransaction sqlTrans)
        {
            try
            {
                using (SqlCommand sqlCmd = new SqlCommand("spGuardarMovimientoAlmacen", sqlConn, sqlTrans))
                {
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@idMovimientoAlmacenTipo", tipoMovimiento);
                    sqlCmd.Parameters.AddWithValue("@nombreMovimientoAlmacenTipo", movimiento.nombreMovimientoAlmacenTipo);
                    sqlCmd.Parameters.AddWithValue("@idSucursal", movimiento.idSucursal);
                    sqlCmd.Parameters.AddWithValue("@idAlmacen", movimiento.idAlmacen);
                    sqlCmd.Parameters.AddWithValue("@idCaja", movimiento.idCaja);
                    sqlCmd.Parameters.AddWithValue("@folio", movimiento.folio);
                    sqlCmd.Parameters.AddWithValue("@observaciones", movimiento.observaciones);
                    sqlCmd.Parameters.AddWithValue("@subtotal", movimiento.subtotal);
                    sqlCmd.Parameters.AddWithValue("@descuento", movimiento.descuento);
                    sqlCmd.Parameters.AddWithValue("@totalNeto", movimiento.totalNeto);
                    sqlCmd.Parameters.AddWithValue("@idUsuarioLogueado", movimiento.idUsuarioLogueado);
                    sqlCmd.Parameters.AddWithValue("@idUsuarioAutorizo", movimiento.idUsuarioAutorizo);
                    sqlCmd.Parameters.AddWithValue("@idReferencia", idReferencia);
                    sqlCmd.Parameters.AddWithValue("@referencia", movimiento.referencia);
                    sqlCmd.Parameters.AddWithValue("@codigoAutorizacion", movimiento.codigoAutorizacion);
                    sqlCmd.Parameters.AddWithValue("@folioFiscal", movimiento.folioFiscal);
                    sqlCmd.Parameters.AddWithValue("@idSucursalOrigen", movimiento.idSucursalOrigen);
                    sqlCmd.Parameters.AddWithValue("@idSucursalDestino", movimiento.idSucursalDestino);
                    sqlCmd.Parameters.AddWithValue("@idAlmacenOrigen", movimiento.idAlmacenOrigen);
                    sqlCmd.Parameters.AddWithValue("@idProveedor", movimiento.idProveedor);
                    sqlCmd.Parameters.AddWithValue("@idCliente", movimiento.idCliente);
                    sqlCmd.Parameters.AddWithValue("@totalIVA", movimiento.totalIVA);
                    sqlCmd.Parameters.AddWithValue("@totalIEPS", movimiento.totalIEPS);
                    sqlCmd.Parameters.AddWithValue("@idMovAlmCat", movimiento.movAlmCat);

                    using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
                    {
                        if (sqlDR.Read())
                        {
                            int _idMovimiento = sqlDR.GetInt32(sqlDR.GetOrdinal("id_movimiento_almacen"));
                            string _folio = sqlDR.GetString(sqlDR.GetOrdinal("folio"));
                            var tupla = Tuple.Create(_idMovimiento, _folio);
                            return new Result<Tuple<int, string>>(tupla, null);
                        }
                        else
                        {
                            return new Result<Tuple<int, string>>(null, new Error(Errores.SIN_GUARDAR, ""));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Movimiento almacen encabezado: Guardar", ex);
                return new Result<Tuple<int, string>>(null, new Error(ex.Message, ""));
            }
        }


        public Result<Tuple<int, string>> guardarPremovimiento(MovimientoAlmacenEncabezado movimiento, int tipoMovimiento, string idReferencia, SqlConnection sqlConn, SqlTransaction sqlTrans)
        {
            try
            {
                using (SqlCommand sqlCmd = new SqlCommand("spGuardarPreMovimientoAlmacen", sqlConn, sqlTrans))
                {
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@idMovimientoAlmacenTipo", tipoMovimiento);
                    sqlCmd.Parameters.AddWithValue("@nombreMovimientoAlmacenTipo", movimiento.nombreMovimientoAlmacenTipo);
                    sqlCmd.Parameters.AddWithValue("@idSucursal", movimiento.idSucursal);
                    sqlCmd.Parameters.AddWithValue("@idAlmacen", movimiento.idAlmacen);
                    sqlCmd.Parameters.AddWithValue("@idCaja", movimiento.idCaja);
                    sqlCmd.Parameters.AddWithValue("@folio", movimiento.folio);
                    sqlCmd.Parameters.AddWithValue("@observaciones", movimiento.observaciones);
                    sqlCmd.Parameters.AddWithValue("@subtotal", movimiento.subtotal);
                    sqlCmd.Parameters.AddWithValue("@descuento", movimiento.descuento);
                    sqlCmd.Parameters.AddWithValue("@totalNeto", movimiento.totalNeto);
                    sqlCmd.Parameters.AddWithValue("@idUsuarioLogueado", movimiento.idUsuarioLogueado);
                    sqlCmd.Parameters.AddWithValue("@idUsuarioAutorizo", movimiento.idUsuarioAutorizo);
                    sqlCmd.Parameters.AddWithValue("@idReferencia", idReferencia);
                    sqlCmd.Parameters.AddWithValue("@referencia", movimiento.referencia);
                    sqlCmd.Parameters.AddWithValue("@codigoAutorizacion", movimiento.codigoAutorizacion);
                    sqlCmd.Parameters.AddWithValue("@folioFiscal", movimiento.folioFiscal);
                    sqlCmd.Parameters.AddWithValue("@idSucursalOrigen", movimiento.idSucursalOrigen);
                    sqlCmd.Parameters.AddWithValue("@idSucursalDestino", movimiento.idSucursalDestino);
                    sqlCmd.Parameters.AddWithValue("@idAlmacenOrigen", movimiento.idAlmacenOrigen);
                    sqlCmd.Parameters.AddWithValue("@idProveedor", movimiento.idProveedor);
                    sqlCmd.Parameters.AddWithValue("@idCliente", movimiento.idCliente);
                    sqlCmd.Parameters.AddWithValue("@totalIVA", movimiento.totalIVA);
                    sqlCmd.Parameters.AddWithValue("@totalIEPS", movimiento.totalIEPS);
                    sqlCmd.Parameters.AddWithValue("@idMovAlmCat", movimiento.movAlmCat);
                    using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
                    {
                        if (sqlDR.Read())
                        {
                            int _idMovimiento = sqlDR.GetInt32(sqlDR.GetOrdinal("id_premovimiento_almacen"));
                            string _folio = sqlDR.GetString(sqlDR.GetOrdinal("folio"));
                            var tupla = Tuple.Create(_idMovimiento, _folio);
                            return new Result<Tuple<int, string>>(tupla, null);
                        }
                        else
                        {
                            return new Result<Tuple<int, string>>(null, new Error(Errores.SIN_GUARDAR, ""));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Movimiento almacen encabezado: Guardar", ex);
                return new Result<Tuple<int, string>>(null, new Error(ex.Message, ""));
            }
        }
        public Result<int> actualizar(MovimientoAlmacenEncabezado movimiento)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spActualizarMovimientoAlmacen",
                        new DbParameterDefinition(DbType.Int32, "@idMovimientoAlmacen", movimiento.idMovimiento),
                        new DbParameterDefinition(DbType.Int32, "@idMovimientoAlmacenTipo", movimiento.idMovimientoAlmacenTipo),
                        new DbParameterDefinition(DbType.Int32, "@idSucursal", movimiento.idSucursal),
                        new DbParameterDefinition(DbType.Int32, "@idAlmacen", movimiento.idAlmacen),
                        new DbParameterDefinition(DbType.Int32, "@idCaja", movimiento.idCaja),
                        new DbParameterDefinition(DbType.String, "@folio", movimiento.folio),
                        new DbParameterDefinition(DbType.String, "@observaciones", movimiento.observaciones),
                        new DbParameterDefinition(DbType.Decimal, "@subtotal", movimiento.subtotal),
                        new DbParameterDefinition(DbType.Decimal, "@descuento", movimiento.descuento),
                        new DbParameterDefinition(DbType.Decimal, "@totalNeto", movimiento.totalNeto),
                        new DbParameterDefinition(DbType.Int32, "@idUsuarioLogueado", movimiento.idUsuarioLogueado),
                        new DbParameterDefinition(DbType.Int32, "@idUsuarioAutorizo", movimiento.idUsuarioAutorizo),
                        new DbParameterDefinition(DbType.Int32, "@idFacturacion", movimiento.idFacturacion),
                        new DbParameterDefinition(DbType.String, "@referencia", movimiento.referencia),
                        new DbParameterDefinition(DbType.String, "@codigAutorizacion", movimiento.codigoAutorizacion),
                        new DbParameterDefinition(DbType.String, "@folioFiscal", movimiento.folioFiscal),
                        new DbParameterDefinition(DbType.Int32, "@idSucursalOrigen", movimiento.idSucursalOrigen),
                        new DbParameterDefinition(DbType.Int32, "@idSucursalDestino", movimiento.idSucursalDestino),
                        new DbParameterDefinition(DbType.Int32, "@idAlmacenDestino", movimiento.idAlmacenOrigen),
                        new DbParameterDefinition(DbType.Int32, "@idProveedor", movimiento.idProveedor),
                        new DbParameterDefinition(DbType.Int32, "@idCliente", movimiento.idCliente),
                        new DbParameterDefinition(DbType.Int32, "@idConsolidacion", movimiento.idConsolidacion)))
                    {
                        if (reader.Read())
                        {
                            int _idMovimiento = reader.GetInt32(reader.GetOrdinal("id_movimiento_almacen"));
                            return new Result<int>(_idMovimiento, null);
                        }
                        else
                        {
                            return new Result<int>(0, new Error(Errores.SIN_ACTUALIZAR, ""));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Movimiento almacen encabezado: Actualizar", ex);
                return new Result<int>(0, new Error(ex.Message, ""));
            }
        }
        public Result<int> actualizarFechaDevolucion(int idMovimiento)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spActualizarMAFechaDevolucion",
                        new DbParameterDefinition(DbType.Int32, "@idMovimientoAlmacen", idMovimiento)))
                    {
                        if (reader.Read())
                        {
                            int _idMovimiento = reader.GetInt32(reader.GetOrdinal("id_movimiento_almacen"));
                            return new Result<int>(_idMovimiento, null);
                        }
                        else
                        {
                            return new Result<int>(0, new Error(Errores.SIN_ACTUALIZAR, ""));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Movimiento almacen encabezado: Actualizar fecha devolucion", ex);
                return new Result<int>(0, new Error(ex.Message, ""));
            }
        }
        public Result<int> actualizarFechaCancelado(int idMovimiento)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spActualizarMAFechaCancelado",
                        new DbParameterDefinition(DbType.Int32, "@idMovimientoAlmacen", idMovimiento)))
                    {
                        if (reader.Read())
                        {
                            int _idMovimiento = reader.GetInt32(reader.GetOrdinal("id_movimiento_almacen"));
                            return new Result<int>(_idMovimiento, null);
                        }
                        else
                        {
                            return new Result<int>(0, new Error(Errores.SIN_ACTUALIZAR, ""));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Movimiento almacen encabezado: Actualizar fecha cancelado", ex);
                return new Result<int>(0, new Error(ex.Message, ""));
            }
        }
        private MovimientoAlmacenEncabezado crearMovimientoAlmacenEncabezado(IDataReader reader)
           {
            int idMovimientoAlmacen = reader.GetInt32(reader.GetOrdinal("id_movimiento_almacen"));
            int idTipoMovimientoAlmacen = reader.GetInt32(reader.GetOrdinal("id_movimiento_almacen_tipo"));
            int idSucursal = reader.GetInt32(reader.GetOrdinal("id_sucursal"));
            int idAlmacen = reader.GetInt32(reader.GetOrdinal("id_almacen"));
            int idCaja = reader.GetInt32(reader.GetOrdinal("id_caja"));
            String folio = reader.GetString(reader.GetOrdinal("folio"));
            String observaciones = reader.IsDBNull(reader.GetOrdinal("observaciones")) ? "" : reader.GetString(reader.GetOrdinal("observaciones"));
            decimal subtotal = reader.GetDecimal(reader.GetOrdinal("subtotal"));
            decimal descuento = reader.GetDecimal(reader.GetOrdinal("descuento"));
            decimal totalNeto = reader.GetDecimal(reader.GetOrdinal("total_neto"));
            DateTime fechaRegistro = reader.GetDateTime(reader.GetOrdinal("fecha_registro"));
            int idusuarioLogueado = reader.GetInt32(reader.GetOrdinal("id_usuario_logueado"));
            int idUsuarioAutorizo = reader.GetInt32(reader.GetOrdinal("id_usuario_autorizo"));
            //No forzosos
            int idFacturacion = reader.GetInt32(reader.GetOrdinal("id_facturacion"));
            string idReferencia = reader.GetString(reader.GetOrdinal("id_referencia"));
            string referencia = reader.GetString(reader.GetOrdinal("referencia"));
            string codigoAutorizacion = reader.GetString(reader.GetOrdinal("codigo_autorizacion")).ToString();
            string folioFiscal = reader.GetString(reader.GetOrdinal("folio_fiscal"));
            int idSucursalOrigen = reader.GetInt32(reader.GetOrdinal("id_sucursal_origen"));
            int idSucursalDestino = reader.GetInt32(reader.GetOrdinal("id_sucursal_destino"));
            int idAlmacenOrigen = reader.GetInt32(reader.GetOrdinal("id_almacen_origen"));
            int idProveedor = reader.GetInt32(reader.GetOrdinal("id_proveedor"));
            string nombreProveedor = reader.GetString(reader.GetOrdinal("nombre_proveedor"));
            string claveProveedor = reader.GetString(reader.GetOrdinal("clave_proveedor"));
            int idCliente = reader.GetInt32(reader.GetOrdinal("id_cliente"));
            string nombreCliente = reader.GetString(reader.GetOrdinal("nombre_cliente"));
            int idConsolidacion = reader.GetInt32(reader.GetOrdinal("id_consolidacion"));
            DateTime fechaCancelado = reader.GetDateTime(reader.GetOrdinal("fecha_cancelado"));
            bool devuelto = reader.GetByte(reader.GetOrdinal("devuelto")) == 1;
            int idMovimientoCategoria = reader.GetInt32(reader.GetOrdinal("idMovCat"));

            return new MovimientoAlmacenEncabezado(idMovimientoAlmacen, idTipoMovimientoAlmacen, idSucursal, idAlmacen, idCaja, folio, observaciones,
            subtotal, descuento, totalNeto, fechaRegistro, idusuarioLogueado, idUsuarioAutorizo, idFacturacion, idReferencia, referencia, codigoAutorizacion, folioFiscal,
            idSucursalOrigen, idSucursalDestino, idAlmacenOrigen, idProveedor, nombreProveedor, claveProveedor, idCliente, nombreCliente, idConsolidacion, fechaCancelado, devuelto, idMovimientoCategoria);
        }

        private MovimientoAlmacenEncabezado crearMovimientoAlmacenEncabezado2(IDataReader reader)
        {
            int idMovimientoAlmacen = reader.GetInt32(reader.GetOrdinal("id_movimiento_almacen"));
            int idTipoMovimientoAlmacen = reader.GetInt32(reader.GetOrdinal("id_movimiento_almacen_tipo"));
            int idSucursal = reader.GetInt32(reader.GetOrdinal("id_sucursal"));
            int idAlmacen = reader.GetInt32(reader.GetOrdinal("id_almacen"));
            int idCaja = reader.GetInt32(reader.GetOrdinal("id_caja"));
            String folio = reader.GetString(reader.GetOrdinal("folio"));
            String observaciones = reader.IsDBNull(reader.GetOrdinal("observaciones")) ? "" : reader.GetString(reader.GetOrdinal("observaciones"));
            decimal subtotal = reader.GetDecimal(reader.GetOrdinal("subtotal"));
            decimal descuento = reader.GetDecimal(reader.GetOrdinal("descuento"));
            decimal totalNeto = reader.GetDecimal(reader.GetOrdinal("total_neto"));
            DateTime fechaRegistro = reader.GetDateTime(reader.GetOrdinal("fecha_registro"));
            int idusuarioLogueado = reader.GetInt32(reader.GetOrdinal("id_usuario_logueado"));
            int idUsuarioAutorizo = reader.GetInt32(reader.GetOrdinal("id_usuario_autorizo"));
            //No forzosos
            int idFacturacion = reader.GetInt32(reader.GetOrdinal("id_facturacion"));
            string idReferencia = reader.GetString(reader.GetOrdinal("id_referencia"));
            string referencia = reader.GetString(reader.GetOrdinal("referencia"));
            string codigoAutorizacion = Convert.ToString(reader.GetInt32(reader.GetOrdinal("codigo_autorizacion")));
            string folioFiscal = reader.GetString(reader.GetOrdinal("folio_fiscal"));
            int idSucursalOrigen = reader.GetInt32(reader.GetOrdinal("id_sucursal_origen"));
            int idSucursalDestino = reader.GetInt32(reader.GetOrdinal("id_sucursal_destino"));
            int idAlmacenOrigen = reader.GetInt32(reader.GetOrdinal("id_almacen_origen"));
            int idProveedor = reader.GetInt32(reader.GetOrdinal("id_proveedor"));
            string nombreProveedor = reader.GetString(reader.GetOrdinal("nombre_proveedor"));
            string claveProveedor = reader.GetString(reader.GetOrdinal("clave_proveedor"));
            int idCliente = reader.GetInt32(reader.GetOrdinal("id_cliente"));
            string nombreCliente = reader.GetString(reader.GetOrdinal("nombre_cliente"));
            int idConsolidacion = reader.GetInt32(reader.GetOrdinal("id_consolidacion"));
            DateTime fechaCancelado = reader.GetDateTime(reader.GetOrdinal("fecha_cancelado"));
            bool devuelto = reader.GetByte(reader.GetOrdinal("devuelto")) == 1;
            int idMovimientoCategoria = reader.GetInt32(reader.GetOrdinal("idMovCat"));

            return new MovimientoAlmacenEncabezado(idMovimientoAlmacen, idTipoMovimientoAlmacen, idSucursal, idAlmacen, idCaja, folio, observaciones,
            subtotal, descuento, totalNeto, fechaRegistro, idusuarioLogueado, idUsuarioAutorizo, idFacturacion, idReferencia, referencia, codigoAutorizacion, folioFiscal,
            idSucursalOrigen, idSucursalDestino, idAlmacenOrigen, idProveedor, nombreProveedor, claveProveedor, idCliente, nombreCliente, idConsolidacion, fechaCancelado, devuelto, idMovimientoCategoria);
        }

        private MovimientoAlmacenEncabezado crearMovimientoAlmacenEncabezadoPre(IDataReader reader)
        {
            int idMovimientoAlmacen = reader.GetInt32(reader.GetOrdinal("id_premovimiento_almacen"));
            int idTipoMovimientoAlmacen = reader.GetInt32(reader.GetOrdinal("id_movimiento_almacen_tipo"));
            int idSucursal = reader.GetInt32(reader.GetOrdinal("id_sucursal"));
            int idAlmacen = reader.GetInt32(reader.GetOrdinal("id_almacen"));
            int idCaja = reader.GetInt32(reader.GetOrdinal("id_caja"));
            String folio = reader.GetString(reader.GetOrdinal("folio"));
            String observaciones = reader.IsDBNull(reader.GetOrdinal("observaciones")) ? "" : reader.GetString(reader.GetOrdinal("observaciones"));
            decimal subtotal = reader.GetDecimal(reader.GetOrdinal("subtotal"));
            decimal descuento = reader.GetDecimal(reader.GetOrdinal("descuento"));
            decimal totalNeto = reader.GetDecimal(reader.GetOrdinal("total_neto"));
            DateTime fechaRegistro = reader.GetDateTime(reader.GetOrdinal("fecha_registro"));
            int idusuarioLogueado = reader.GetInt32(reader.GetOrdinal("id_usuario_logueado"));
            int idUsuarioAutorizo = reader.GetInt32(reader.GetOrdinal("id_usuario_autorizo"));
            //No forzosos
            int idFacturacion = reader.GetInt32(reader.GetOrdinal("id_facturacion"));
            string idReferencia = reader.GetString(reader.GetOrdinal("id_referencia"));
            string referencia = reader.GetString(reader.GetOrdinal("referencia"));
            string codigoAutorizacion = reader.GetString(reader.GetOrdinal("codigo_autorizacion"));
            string folioFiscal = reader.GetString(reader.GetOrdinal("folio_fiscal"));
            int idSucursalOrigen = reader.GetInt32(reader.GetOrdinal("id_sucursal_origen"));
            int idSucursalDestino = reader.GetInt32(reader.GetOrdinal("id_sucursal_destino"));
            int idAlmacenOrigen = reader.GetInt32(reader.GetOrdinal("id_almacen_origen"));
            int idProveedor = reader.GetInt32(reader.GetOrdinal("id_proveedor"));
            string nombreProveedor = reader.GetString(reader.GetOrdinal("nombre_proveedor"));
            string claveProveedor = reader.GetString(reader.GetOrdinal("clave_proveedor"));
            int idCliente = reader.GetInt32(reader.GetOrdinal("id_cliente"));
            string nombreCliente = reader.GetString(reader.GetOrdinal("nombre_cliente"));
            int idConsolidacion = reader.GetInt32(reader.GetOrdinal("id_consolidacion"));
            DateTime fechaCancelado = reader.GetDateTime(reader.GetOrdinal("fecha_cancelado"));
            bool devuelto = reader.GetByte(reader.GetOrdinal("devuelto")) == 1;
            int idMovimientoCategoria = reader.GetInt32(reader.GetOrdinal("idMovCat"));

            return new MovimientoAlmacenEncabezado(idMovimientoAlmacen, idTipoMovimientoAlmacen, idSucursal, idAlmacen, idCaja, folio, observaciones,
            subtotal, descuento, totalNeto, fechaRegistro, idusuarioLogueado, idUsuarioAutorizo, idFacturacion, idReferencia, referencia, codigoAutorizacion, folioFiscal,
            idSucursalOrigen, idSucursalDestino, idAlmacenOrigen, idProveedor, nombreProveedor, claveProveedor, idCliente, nombreCliente, idConsolidacion, fechaCancelado, devuelto,idMovimientoCategoria);
        }


        public Result<MovimientoAlmacenEncabezado> consultarInformacionPorFolioYTipo(string folio, int idTipo)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaMovimientoAlmacenPorFolioYTipo2",
                        new DbParameterDefinition(DbType.String, "@folio", folio),
                        new DbParameterDefinition(DbType.Int32, "@idMovimientoTipo", idTipo)))
                    {
                        if (reader.Read())
                        {

                            if (idTipo == 7)
                            {

                                MovimientoAlmacenEncabezado mae = crearMovimientoAlmacenEncabezado2(reader);
                                return new Result<MovimientoAlmacenEncabezado>(mae, null);
                            }
                            else
                            {
                                MovimientoAlmacenEncabezado mae = crearMovimientoAlmacenEncabezado(reader);
                                return new Result<MovimientoAlmacenEncabezado>(mae, null);
                            }
                        }
                        else
                        {
                            return new Result<MovimientoAlmacenEncabezado>(null, new Error(Errores.SIN_RESULTADOS, ""));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Movimiento almacen encabezado: Consultar por folio y tipo", e);
                return new Result<MovimientoAlmacenEncabezado>(null, new Error(e.Message, ""));
            }
        }


        public Result<MovimientoAlmacenEncabezado> consultarInformacionPorFolioYTipoPre(string folio, int idTipo)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaMovimientoAlmacenPorFolioYTipoPre",
                        new DbParameterDefinition(DbType.String, "@folio", folio),
                        new DbParameterDefinition(DbType.Int32, "@idMovimientoTipo", idTipo)))
                    {
                        if (reader.Read())
                        {
                            MovimientoAlmacenEncabezado mae = crearMovimientoAlmacenEncabezadoPre(reader);
                            return new Result<MovimientoAlmacenEncabezado>(mae, null);
                        }
                        else
                        {
                            return new Result<MovimientoAlmacenEncabezado>(null, new Error(Errores.SIN_RESULTADOS, ""));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Movimiento almacen encabezado: Consultar por folio y tipo", e);
                return new Result<MovimientoAlmacenEncabezado>(null, new Error(e.Message, ""));
            }
        }


        public Result<List<MovimientoAlmacenEncabezado>> consultarInformacionPorFacturacionYTipo(int idFacturacion, int idTipo)
        {
            try
            {
                List<MovimientoAlmacenEncabezado> list = new List<MovimientoAlmacenEncabezado>();
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaMovimientoAlmacenPorFacturacionYTipo",
                        new DbParameterDefinition(DbType.Int32, "@idFacturacion", idFacturacion),
                        new DbParameterDefinition(DbType.Int32, "@idMovimientoTipo", idTipo)))
                    {
                        while (reader.Read())
                        {
                            list.Add(crearMovimientoAlmacenEncabezado(reader));
                            
                        }
                        if(list.Count > 0){
                            return new Result<List<MovimientoAlmacenEncabezado>>(list, null);
                        }
                        else
                        {
                            return new Result<List<MovimientoAlmacenEncabezado>>(null, new Error(Errores.SIN_RESULTADOS, ""));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Movimiento almacen encabezado: Consultar por facturacion y tipo", e);
                return new Result<List<MovimientoAlmacenEncabezado>>(null, new Error(e.Message, ""));
            }
        }


        public Result<bool> actualizaDevuelto(List<int> listaOrigenes, SqlConnection sqlConn, SqlTransaction sqlTrans)
        {
            List<ListaIDs> movs = new List<ListaIDs>();
            foreach (int i in listaOrigenes)
                movs.Add(new ListaIDs(i));
            DataTable movsDataTable = CollectionHelper.ConvertTo<ListaIDs>(movs);
            try
            {
                using (SqlCommand sqlCmd = new SqlCommand("spActualizaDevueltoMovimientoAlmacen", sqlConn, sqlTrans))
                {
                    //sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@idsMovimientoAlmacen", movsDataTable);
                    using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
                    {
                        if (sqlDR.Read())
                        {
                            return new Result<bool>(true, null);
                        }
                        else
                        {
                            return new Result<bool>(false, new Error(Errores.SIN_RESULTADOS, ""));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Movimiento almacen encabezado: Actualiza devuelto", e);
                return new Result<bool>(false, new Error(e.Message, ""));
            }
        }


        public Result<string> ultimoFolio(int idMovimientoAlmacenTipo)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaUltimoFolioMovimientoAlmacen",
                        new DbParameterDefinition(DbType.Int32, "@idMovimientoAlmacenTipo", idMovimientoAlmacenTipo)))
                    {
                        if (reader.Read())
                        {
                            return new Result<String>(reader.GetString(reader.GetOrdinal("folio")), null);
                        }
                        else
                        {
                            return new Result<String>(null, new Error(Errores.SIN_RESULTADOS, ""));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Movimiento almacen encabezado: Consultar ultimo folio", e);
                return new Result<String>(null, new Error(e.Message, ""));
            }
        
        }
        public Result<bool> guardarIdCompraEnOrdenCompra(int idCompra, List<int> ordenes, SqlConnection sqlConn, SqlTransaction sqlTrans)
        {
            List<ListaIDs> ids = new List<ListaIDs>();
            foreach (int i in ordenes)
                ids.Add(new ListaIDs(i));
            DataTable movsDataTable = CollectionHelper.ConvertTo<ListaIDs>(ids);
            try
            {
                using (SqlCommand sqlCmd = new SqlCommand("spGuardarIDCompraEnOrdenCompra", sqlConn, sqlTrans))
                {
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@idCompra", idCompra);
                    sqlCmd.Parameters.AddWithValue("@idsOrdenes", movsDataTable);
                    using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
                    {
                        return new Result<bool>(true, null);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Movimiento almacen encabezado: Guardar id compra en ordenes compra", ex);
                return new Result<bool>(false, new Error(ex.Message, ""));
            }
        }

        public void ActulizarCTONuevo(int idOrdenCompra)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spActualizarCTOSNuevosOrdCompra",
                        new DbParameterDefinition(DbType.Int32, "@idOrdenCompra", idOrdenCompra)))
                    {
                        if (reader.Read())
                        {
                            //return new Result<String>(reader.GetString(reader.GetOrdinal("folio")), null);
                        }
                        else
                        {
                            //return new Result<String>(null, new Error(Errores.SIN_RESULTADOS, ""));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                //iLogger.LogException("Movimiento almacen encabezado: Consultar ultimo folio", e);
                //return new Result<String>(null, new Error(e.Message, ""));
            }
        }


        public void ActulizarCTONuevoTransfer(int idOrdenCompra)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spActualizarCTOSNuevosPretransfer",
                        new DbParameterDefinition(DbType.Int32, "@idPretransfer", idOrdenCompra)))
                    {
                        if (reader.Read())
                        {
                            //return new Result<String>(reader.GetString(reader.GetOrdinal("folio")), null);
                        }
                        else
                        {
                            //return new Result<String>(null, new Error(Errores.SIN_RESULTADOS, ""));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                //iLogger.LogException("Movimiento almacen encabezado: Consultar ultimo folio", e);
                //return new Result<String>(null, new Error(e.Message, ""));
            }
        }

        public void actualizaeEstatusPremovimiento(int idPremovimiento)
        {

            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spActualizaeEstatusPremovimiento",
                        new DbParameterDefinition(DbType.Int32, "@idPremovimiento", idPremovimiento)))
                    {
                        if (reader.Read())
                        {
                            //return new Result<String>(reader.GetString(reader.GetOrdinal("folio")), null);
                        }
                        else
                        {
                            //return new Result<String>(null, new Error(Errores.SIN_RESULTADOS, ""));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                //iLogger.LogException("Movimiento almacen encabezado: Consultar ultimo folio", e);
                //return new Result<String>(null, new Error(e.Message, ""));
            }
        }
    }
}
