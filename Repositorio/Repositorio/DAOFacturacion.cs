using Core.Auxiliares;
using Core.Interfaces.Logger;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Repositorio.Consolidacion;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Repositorio.Repositorio
{
    public class DAOFacturacion :IFacturacionABC
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<int> guardar(Facturacion facturacion, SqlConnection sqlConn, SqlTransaction sqlTrans)
        {
            try
            {
                using (SqlCommand sqlCmd = new SqlCommand("spGuardaFacturacion", sqlConn, sqlTrans))
                {
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@subtotal", facturacion.subtotal);
                    sqlCmd.Parameters.AddWithValue("@descuento", facturacion.descuento);
                    sqlCmd.Parameters.AddWithValue("@iva", facturacion.iva);
                    sqlCmd.Parameters.AddWithValue("@ieps", facturacion.ieps);
                    sqlCmd.Parameters.AddWithValue("@total", facturacion.total);
                    sqlCmd.Parameters.AddWithValue("@id_usuario", facturacion.id_usuario);
                    sqlCmd.Parameters.AddWithValue("@id_cliente", facturacion.id_cliente);
                    sqlCmd.Parameters.AddWithValue("@id_uso_cfdi", facturacion.idUsoCFDI);

                    using (SqlDataReader dr = sqlCmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            int idFacturacion = dr.GetInt32(dr.GetOrdinal("id_facturacion"));
                            return new Result<int>(idFacturacion, null);              
                        }
                        else
                        {
                            return new Result<int>(0, new Error("Factura: " + Errores.SIN_GUARDAR, facturacion.id_cliente.ToString()));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Facturacion: Guardar", e);
                return new Result<int>(0, new Error("Error al agregar facturacion", facturacion.id_cliente.ToString(), new Error(e.Message, facturacion.id_cliente.ToString())));
            }
        }

        public Result<int> actualizar(Facturacion facturacion, int idCaja)
        {
            IDataReader dr = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    dr = conn.ExecuteProcedureReader("spActualizaFacturacion",
                        new DbParameterDefinition(DbType.String, "@error", facturacion.error),
                        new DbParameterDefinition(DbType.String, "@folioFiscal", facturacion.folio_fiscal),
                        new DbParameterDefinition(DbType.String, "@idFacturacion", facturacion.id_facturacion),
                        new DbParameterDefinition(DbType.String, "@idCaja", idCaja));

                    if (dr.Read())
                    {
                        return new Result<int>(dr.GetInt32(dr.GetOrdinal("id_facturacion")), null);
                    }
                    else
                    {
                        return new Result<int>(0, new Error("Error al actualizar Facturacion", facturacion.id_cliente.ToString()));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Facturacion: Actualizar", e);
                return new Result<int>(0, new Error("Error al actualizar facturacion", facturacion.id_cliente.ToString(), new Error(e.Message, facturacion.id_cliente.ToString())));
            }
        }

        public Result<Facturacion> consultaPorFolio(string folio)
        {
            Facturacion facturacion = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaFacturacionPorFolio",
                        new DbParameterDefinition(DbType.String, "@folio", folio));
                    if (dr.Read())
                    {
                        facturacion = crearFacturacion(dr);
                        return new Result<Facturacion>(facturacion,null);
                    }
                    else
                    {
                        return new Result<Facturacion>(null, new Error(Errores.SIN_RESULTADOS, folio.ToString(), null));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Facturacion: Consulta por folio", e);
                return new Result<Facturacion>(null, new Error(Errores.SIN_RESULTADOS, folio.ToString(), new Error(e.Message, folio.ToString())));
            }        
        }

        public Result<Facturacion> consultaPorId(int idFacturacion)
        {
            throw new NotImplementedException();
        }
        public Result<FacturacionTicket> consultaFolio(string folio)
        {
            FacturacionTicket folioR = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaFolio",
                        new DbParameterDefinition(DbType.String, "@folio", folio));
                    if (dr.Read())
                    {
                        folioR = crearFolio(dr);
                        return new Result<FacturacionTicket>(folioR, null);
                    }
                    else
                    {
                        return new Result<FacturacionTicket>(null, new Error(Errores.SIN_RESULTADOS, folio.ToString(), null));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Facturacion: Consulta por folio", e);
                return new Result<FacturacionTicket>(null, new Error(Errores.SIN_RESULTADOS, folio.ToString(), new Error(e.Message, folio.ToString())));
            }
        }
        private Facturacion crearFacturacion(IDataReader dr)
        {
            int id_facturacion = dr.GetInt32(dr.GetOrdinal("id_facturacion"));
            int id_consolidacion = dr.GetInt32(dr.GetOrdinal("id_consolidacion"));
            String folio_fiscal = dr.GetString(dr.GetOrdinal("folio_fiscal"));
            DateTime? fecha_generado = dr.IsDBNull(dr.GetOrdinal("fecha_generado")) ? (DateTime?)null : dr.GetDateTime(dr.GetOrdinal("fecha_generado"));
            DateTime? fecha_cancelado = dr.IsDBNull(dr.GetOrdinal("fecha_cancelado")) ? (DateTime?)null : dr.GetDateTime(dr.GetOrdinal("fecha_cancelado"));
            DateTime? fecha_devuelto = dr.IsDBNull(dr.GetOrdinal("fecha_devuelto")) ? (DateTime?)null : dr.GetDateTime(dr.GetOrdinal("fecha_devuelto"));
            decimal iva = dr.GetDecimal(dr.GetOrdinal("iva"));
            decimal ieps = dr.GetDecimal(dr.GetOrdinal("ieps"));
            decimal subtotal = dr.GetDecimal(dr.GetOrdinal("subtotal"));
            decimal total = dr.GetDecimal(dr.GetOrdinal("total"));
            decimal descuento = dr.GetDecimal(dr.GetOrdinal("descuento"));
            int idCliente = dr.GetInt32(dr.GetOrdinal("id_client"));
            int idUsoCFDI = dr.GetInt32(dr.GetOrdinal("id_uso_cfdi"));

            return new Facturacion(id_facturacion, id_consolidacion, folio_fiscal, fecha_generado, fecha_cancelado, fecha_devuelto, iva, ieps,descuento,subtotal, total,idCliente, idUsoCFDI);
        }
        private FacturacionTicket crearFolio(IDataReader dr)
        {
            String folio = dr.GetString(dr.GetOrdinal("folio"));
            Decimal total = dr.GetDecimal(dr.GetOrdinal("total"));
            DateTime fecha = dr.GetDateTime(dr.GetOrdinal("fecha"));
            int descuento = dr.GetInt32(dr.GetOrdinal("descuento"));
            int articulos = dr.GetInt32(dr.GetOrdinal("articulos"));
            Decimal ieps = dr.GetDecimal(dr.GetOrdinal("ieps"));
            Decimal iva = dr.GetDecimal(dr.GetOrdinal("iva"));
            Decimal subtotal = dr.GetDecimal(dr.GetOrdinal("subtotal"));
            return new FacturacionTicket(folio, articulos, descuento,  fecha, ieps ,iva, subtotal, total );
        }

        public Result<List<FormatoFacturaConcepto>> consultaArticulosFacturacion(List<string> folios)
        {
            List<FormatoFacturaConcepto> list = new List<FormatoFacturaConcepto>();
            String sFolios = String.Join(",",folios);
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {                    
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaDatosArticuloFacturacion",
                        new DbParameterDefinition(DbType.String, "@folios", sFolios));
                    while (dr.Read())
                    {
                        list.Add(crearFormatoFacturaConcepto(dr));
                    }
                    if(list.Count > 0){
                        return new Result<List<FormatoFacturaConcepto>>(list, null);
                    }
                    else
                    {
                        return new Result<List<FormatoFacturaConcepto>>(null, new Error(Errores.SIN_RESULTADOS, sFolios, null));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Facturacion: Consulta por folio", e);
                return new Result<List<FormatoFacturaConcepto>>(null, new Error(Errores.SIN_RESULTADOS, sFolios, new Error(e.Message, sFolios)));
            }
        }

        public Result<List<FormatoFacturaConcepto>> consultaArticulosFacturacionPendiente(List<string> folios)
        {
            List<FormatoFacturaConcepto> list = new List<FormatoFacturaConcepto>();
            String sFolios = String.Join(",", folios);
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaDatosArticuloFacturacionPendiente",
                        new DbParameterDefinition(DbType.String, "@folios", sFolios));
                    while (dr.Read())
                    {
                        list.Add(crearFormatoFacturaConcepto(dr));
                    }
                    if (list.Count > 0)
                    {
                        return new Result<List<FormatoFacturaConcepto>>(list, null);
                    }
                    else
                    {
                        return new Result<List<FormatoFacturaConcepto>>(null, new Error(Errores.SIN_RESULTADOS, sFolios, null));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Facturacion: Consulta por folio", e);
                return new Result<List<FormatoFacturaConcepto>>(null, new Error(Errores.SIN_RESULTADOS, sFolios, new Error(e.Message, sFolios)));
            }
        }

        private FormatoFacturaConcepto crearFormatoFacturaConcepto(IDataReader dr)
        {
            List<FormatoFacturaTraslado> impuesto = new List<FormatoFacturaTraslado>();
            decimal cantidad = dr.GetDecimal(dr.GetOrdinal("cantidad"));
            String unidadMedida = dr.GetString(dr.GetOrdinal("unidad_medida"));
            String descripcion = dr.GetString(dr.GetOrdinal("desc_super"));
            decimal valorUnitario = dr.GetDecimal(dr.GetOrdinal("costo_unitario"));
            decimal importe = dr.GetDecimal(dr.GetOrdinal("importe"));
            String numIdentificacion = dr.GetString(dr.GetOrdinal("identificador"));
            String claveProductoServicio = dr.GetString(dr.GetOrdinal("clave_articulo"));
            String claveUnidad = dr.GetString(dr.GetOrdinal("clave_unidad"));
            decimal descuento = dr.GetDecimal(dr.GetOrdinal("descuento"));
            decimal baseImpuesto = dr.GetDecimal(dr.GetOrdinal("subtotal"));
            String claveIVA = dr.IsDBNull(dr.GetOrdinal("clave_IVA")) ? null : dr.GetString(dr.GetOrdinal("clave_IVA"));
            decimal tasaIVA = dr.IsDBNull(dr.GetOrdinal("tasa_IVA")) ? 0 : dr.GetDecimal(dr.GetOrdinal("tasa_IVA"));
            String claveIEPS = dr.IsDBNull(dr.GetOrdinal("clave_IEPS")) ? null : dr.GetString(dr.GetOrdinal("clave_IEPS"));
            decimal tasaIEPS = dr.IsDBNull(dr.GetOrdinal("tasa_IEPS")) ? 0 : dr.GetDecimal(dr.GetOrdinal("tasa_IEPS"));
            decimal valorIva = dr.GetDecimal(dr.GetOrdinal("iva"));
            decimal valorIeps = dr.GetDecimal(dr.GetOrdinal("ieps"));

            //decimal impuestos = 1 + tasaIVA + tasaIEPS;

            //if (baseImpuesto > 0)
            //{
            //    valorUnitario /= impuestos;
            //    importe /= impuestos;
            //    baseImpuesto /= impuestos;
            //}            

            if (claveIVA != null && valorIva > 0)
            {
                impuesto.Add(new FormatoFacturaTraslado(baseImpuesto, claveIVA, "Tasa", tasaIVA, valorIva));
            }
            if (claveIEPS != null && valorIeps > 0)
            {
                impuesto.Add(new FormatoFacturaTraslado(baseImpuesto, claveIEPS, "Tasa", tasaIEPS, valorIeps));
            }          

            return new FormatoFacturaConcepto(cantidad, unidadMedida, descripcion, valorUnitario, baseImpuesto, numIdentificacion, claveProductoServicio, claveUnidad, descuento, impuesto, valorIva, valorIeps, baseImpuesto);
        }

        public Result<string> consultaFormaPagoMaxima(List<String> folios)
        {
            String sFolios = String.Join(",", folios);
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaFormaPagoMaxima",
                        new DbParameterDefinition(DbType.String, "@folios", sFolios));
                    if (dr.Read())
                    {
                        return new Result<String>(dr.GetString(0), null);
                    }
                    else
                    {
                        return new Result<String>(null, new Error(Errores.SIN_RESULTADOS, sFolios, null));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Facturacion: Consulta por folio", e);
                return new Result<String>(null, new Error(Errores.SIN_RESULTADOS, sFolios, new Error(e.Message, sFolios)));
            }
        }


        public Result<bool> actualizarVentas(List<String> folios, int idFacturacion, SqlConnection sqlConn, SqlTransaction sqlTrans)
        {
            String sFolios = String.Join(",", folios);
            try
            {
                using (SqlCommand sqlCmd = new SqlCommand("spActualizaFacturacionVenta", sqlConn, sqlTrans))
                {
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@folios", sFolios);
                    sqlCmd.Parameters.AddWithValue("@idFacturacion", idFacturacion);

                    int res = sqlCmd.ExecuteNonQuery();
                    if (res > 0)
                    {
                        return new Result<bool>(true, null);
                    }
                    else
                    {
                        return new Result<bool>(false, new Error(Errores.SIN_ACTUALIZAR, sFolios, null));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Facturacion: Actualiza id facturacion en ventas", e);
                return new Result<bool>(false, new Error(Errores.SIN_RESULTADOS, sFolios, new Error(e.Message, sFolios)));
            }
        }

        public Result<int> guardarTransaccional(Facturacion facturacion, List<string> folios, int idConsolidacion, int idCaja)
        {
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
                {
                    sqlConn.Open();
                    SqlTransaction sqlTrans = sqlConn.BeginTransaction();

                    Result<int> resGuardar = guardar(facturacion, sqlConn, sqlTrans);
                    if(resGuardar.isSuccess()){
                        int idFacturacion = resGuardar.getResult();
                        Result<bool> resActualizar = null;

                        if (idConsolidacion > 0)
                        {
                            resActualizar = new DAOConsolidacion().actualizarConsolidacion(idConsolidacion, idFacturacion, sqlConn, sqlTrans, idCaja);
                        }
                        else
                        {
                            resActualizar = actualizarVentas(folios, idFacturacion, sqlConn, sqlTrans);
                        }                            
                            
                        if(resActualizar.isSuccess()){
                            sqlTrans.Commit();
                            return new Result<int>(idFacturacion, null);
                        }else{
                            sqlTrans.Rollback();
                            return new Result<int>(0, new Error("Factura: " + Errores.SIN_GUARDAR, facturacion.id_cliente.ToString(),resActualizar.getError()));
                        }
                    }else{
                        sqlTrans.Rollback();
                        return new Result<int>(0, new Error("Factura: " + Errores.SIN_GUARDAR, facturacion.id_cliente.ToString(),resGuardar.getError()));
                    }                    
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Facturacion: Guardar", e);
                return new Result<int>(0, new Error("Error al agregar facturacion", facturacion.id_cliente.ToString(), new Error(e.Message, facturacion.id_cliente.ToString())));
            }
        }

        public Result<List<FacturacionPendiente>> buscarFacturasPendientes()
        {
            Result<List<FacturacionPendiente>> result = null;
            List<FacturacionPendiente> lp  = new List<FacturacionPendiente>();

            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaFacturasPendientes"))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, "");
                        FacturacionPendiente datosFactura = null;

                        while (reader.Read())
                        {
                            datosFactura = crearFacturacionPendiente(reader);

                            if (datosFactura != null)
                            {
                                error = null;
                                lp.Add(datosFactura);
                            }
                        }

                        if (lp.Count > 0)
                        {
                            return new Result<List<FacturacionPendiente>>(lp, null);
                        }
                        else
                        {
                            return new Result<List<FacturacionPendiente>>(null, new Error(Errores.SIN_RESULTADOS, ""));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Facturacion: Catalogo completo", ex);
                result = new Result<List<FacturacionPendiente>>(null, new Error(ex.Message, "Facturación Pendiente"));
            }
            return result;
        }

        public Result<List<FacturacionPendiente>> buscarFacturasPendientesFecha(DateTime fi, DateTime ff)
        {
            Result<List<FacturacionPendiente>> result = null;
            List<FacturacionPendiente> lp = new List<FacturacionPendiente>();
            
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader reader = conn.ExecuteProcedureReader("spConsultaFacturasPendientesPorFecha", new DbParameterDefinition(DbType.DateTime, "@fechaIni", fi), new DbParameterDefinition(DbType.DateTime, "@fechaFin", ff));
                    Error error = new Error(Errores.SIN_RESULTADOS, "");
                    FacturacionPendiente datosFactura = null;

                    while (reader.Read())
                    {
                        datosFactura = crearFacturacionPendiente(reader);
                        if (datosFactura != null)
                        {
                            error = null;
                            lp.Add(datosFactura);
                        }
                    }

                    if (lp.Count > 0)
                    {
                        return new Result<List<FacturacionPendiente>>(lp, null);
                    }
                    else
                    {
                        return new Result<List<FacturacionPendiente>>(null, new Error(Errores.SIN_RESULTADOS, ""));
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Facturacion: Catalogo completo", ex);
                result = new Result<List<FacturacionPendiente>>(null, new Error(ex.Message, "Facturación Pendiente"));
            }
            return result;
        }

        private FacturacionPendiente crearFacturacionPendiente(IDataReader reader)
        {
            try
            {
                int ordIdFacturacion = reader.GetOrdinal("id_facturacion");
                int ordIdConsolidacion = reader.GetOrdinal("id_consolidacion");
                int ordFecha = reader.GetOrdinal("fecha_generado");
                int ordVenta = reader.GetOrdinal("venta");
                int ordSubtotal = reader.GetOrdinal("subtotal");
                int ordImpuestos = reader.GetOrdinal("impuesto");
                int ordDescuento = reader.GetOrdinal("descuento");
                int ordTotal = reader.GetOrdinal("total");
                int ordDetalleError = reader.GetOrdinal("error");
                int ordNombre = reader.GetOrdinal("nombre");
                int _idFacturacion = reader.GetInt32(ordIdFacturacion);
                int _Consolidacion = reader.GetInt32(ordIdConsolidacion);
                DateTime _fechaGenerado = reader.GetDateTime(ordFecha);
                String _venta = reader.GetString(ordVenta);
                decimal _subtotal = reader.GetDecimal(ordSubtotal);
                decimal _impuestos = reader.GetDecimal(ordImpuestos);
                decimal _descuento = reader.GetDecimal(ordDescuento);
                decimal _total = reader.GetDecimal(ordTotal);
                String _detalleError = reader.GetString(ordDetalleError);
                String _nombre = reader.GetString(ordNombre);
                int idCliente = reader.GetInt32(reader.GetOrdinal("id_cliente"));
                int idUsoCFDI = reader.GetInt32(reader.GetOrdinal("id_uso_cfdi"));
                String usoCFDI = reader.GetString(reader.GetOrdinal("uso_cfdi"));

                return new FacturacionPendiente(_idFacturacion, _Consolidacion, _fechaGenerado, _venta, _subtotal, _impuestos, _descuento, _total, _detalleError, idCliente, usoCFDI, idUsoCFDI, _nombre);
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
