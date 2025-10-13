using System;
using System.Collections.Generic;
using Core.Modelos;
using Core.Interfaces.MovimientoAlmacen;
using Core.Auxiliares;
using System.Data;
using Repositorio.Extensions.DatabaseExtensions;
using System.Data.SqlClient;
using Core.Interfaces.Logger;

namespace Repositorio.MovimientosAlmacen
{
    public class DAOMovimientoAlmacenDetalle : IMovimientoAlmacenDetalle
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();

        public Result<bool> guardar(List<MovimientoAlmacenDetalle> lstDetalles, int idMovimientoAlmacen, SqlConnection sqlConn, SqlTransaction sqlTrans)
        {
            DataTable tablaDetalles = CollectionHelper.ConvertTo<MovimientoAlmacenDetalle>(lstDetalles);
            try
            {
                using (SqlCommand sqlCmd = new SqlCommand("spGuardarMADCTONUEVO", sqlConn, sqlTrans))
                {
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@idMovimientoAlm", idMovimientoAlmacen);
                    sqlCmd.Parameters.AddWithValue("@tablaDetalles", tablaDetalles);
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
            }
            catch (Exception e)
            {
                iLogger.LogException("Movimiento almacen detalle: Guardar", e);
                return new Result<bool>(false, new Error(e.Message, ""));
            }
        }


        public Result<bool> guardarPremovimiento(List<MovimientoAlmacenDetalle> lstDetalles, int idMovimientoAlmacen, SqlConnection sqlConn, SqlTransaction sqlTrans)
        {
            DataTable tablaDetalles = CollectionHelper.ConvertTo<MovimientoAlmacenDetalle>(lstDetalles);
            try
            {
                using (SqlCommand sqlCmd = new SqlCommand("spGuardarPreMAD", sqlConn, sqlTrans))
                {
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@idMovimientoAlm", idMovimientoAlmacen);
                    sqlCmd.Parameters.AddWithValue("@tablaDetalles", tablaDetalles);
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
            }
            catch (Exception e)
            {
                iLogger.LogException("Movimiento almacen detalle: Guardar", e);
                return new Result<bool>(false, new Error(e.Message, ""));
            }
        }

        public Result<List<int>> consultarListaIDsMADetallePorMA(int IDMovimientoAlmacen)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader dr = conn.ExecuteProcedureReader("spConsultarListaIDsMADetallePorMA", new DbParameterDefinition(DbType.Int32, "@idMovimientoAlmacen", IDMovimientoAlmacen)))
                    {
                        List<int> lstIDsMADetalle = new List<int>();
                        int id;
                        while (dr.Read())
                        {
                            id = dr.GetInt32(dr.GetOrdinal("id_movimiento_almacen_detalle"));
                            lstIDsMADetalle.Add(id);
                        }
                        if (lstIDsMADetalle.Count > 0)
                        {
                            return new Result<List<int>>(lstIDsMADetalle, null);
                        }
                        else
                        {
                            return new Result<List<int>>(null, new Error(Errores.SIN_RESULTADOS, ""));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Movimiento almacen detalle: Consultar ids de los detalles por movimiento de almacen", e);
                return new Result<List<int>>(null, new Error(e.Message, ""));
            }
        }


        public Result<List<int>> consultarListaIDsMADetallePorMAPre(int IDMovimientoAlmacen)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader dr = conn.ExecuteProcedureReader("spConsultarListaIDsMADetallePorMAPre", new DbParameterDefinition(DbType.Int32, "@idMovimientoAlmacen", IDMovimientoAlmacen)))
                    {
                        List<int> lstIDsMADetalle = new List<int>();
                        int id;
                        while (dr.Read())
                        {
                            id = dr.GetInt32(dr.GetOrdinal("id_premovimiento_almacen_detalle"));
                            lstIDsMADetalle.Add(id);
                        }
                        if (lstIDsMADetalle.Count > 0)
                        {
                            return new Result<List<int>>(lstIDsMADetalle, null);
                        }
                        else
                        {
                            return new Result<List<int>>(null, new Error(Errores.SIN_RESULTADOS, ""));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Movimiento almacen detalle: Consultar ids de los detalles por movimiento de almacen", e);
                return new Result<List<int>>(null, new Error(e.Message, ""));
            }
        }

        public Result<int> guardar(MovimientoAlmacenDetalle mad)
        {
            throw new NotImplementedException();
        }

        public Result<int> actualizar(MovimientoAlmacenDetalle mad)
        {
            throw new NotImplementedException();
        }

        public Result<DataTable> consultaPorIdMovimientoAlmacen(int idMovimientoAlmacen)
        {
            Result<DataTable> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (DataTable dt = conn.ExecuteProcedureDataTable("spConsultaMovimientoAlmacenDetallePorIdMovimientoAlmacen",
                        new DbParameterDefinition(DbType.Int32, "@idMovimientoAlmacen", idMovimientoAlmacen)))
                    {
                        result = new Result<DataTable>(dt, null);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Movimiento almacen detalle: Consultar por movimiento almacen", ex);
                result = new Result<DataTable>(null, new Error(ex.Message, idMovimientoAlmacen.ToString()));
            }
            return result;
        }

        public Result<bool> actualizarFechaDevoluciones(List<ArticuloPorMovimiento> articulos, SqlConnection sqlConn, SqlTransaction sqlTrans)
        {
            DataTable artDataTable = CollectionHelper.ConvertTo<ArticuloPorMovimiento>(articulos);
            try
            {
                //using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
                //{
                    using (SqlCommand sqlCmd = new SqlCommand("spActualizaFechasDevolucionesMA", sqlConn, sqlTrans))
                    {
                        //sqlConn.Open();
                        sqlCmd.CommandType = CommandType.StoredProcedure;
                        sqlCmd.Parameters.AddWithValue("@articulos", artDataTable);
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
                //}
            }
            catch (Exception e)
            {
                iLogger.LogException("Movimiento almacen detalle: Actualizar fecha devoluciones", e);
                return new Result<bool>(false, new Error(e.Message, ""));
            }
        }

        /// <summary>
        /// Guarda la lista de artículos detalle y regresa el id del detalle de los artículos que necesitan receta
        /// </summary>
        /// <param name="lstDetalles"></param>
        /// <param name="idMovimientoAlmacen"></param>
        /// <param name="sqlConn"></param>
        /// <param name="sqlTrans"></param>
        /// <returns></returns>
        //public Result<List<Tuple<int, int>>> guardarVentaPV(List<MovimientoAlmacenDetalle> lstDetalles, int idMovimientoAlmacen, SqlConnection sqlConn, SqlTransaction sqlTrans)
        //{
        //    DataTable tablaDetalles = CollectionHelper.ConvertTo<MovimientoAlmacenDetalle>(lstDetalles);
        //    try
        //    {
        //        using (SqlCommand sqlCmd = new SqlCommand("spGuardarMADVentaPVDescuento", sqlConn, sqlTrans))
        //        {
        //            sqlCmd.CommandType = CommandType.StoredProcedure;
        //            sqlCmd.Parameters.AddWithValue("@idMovimientoAlm", idMovimientoAlmacen);
        //            sqlCmd.Parameters.AddWithValue("@tablaDetalles", tablaDetalles);
        //            using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
        //            {
        //                int idArticulo, idMovAlmDetalle;
        //                List<Tuple<int, int>> lstArtMAD = new List<Tuple<int, int>>();
        //                while (sqlDR.Read())
        //                {
        //                    idArticulo = sqlDR.GetInt32(sqlDR.GetOrdinal("id_articulo"));
        //                    idMovAlmDetalle = sqlDR.GetInt32(sqlDR.GetOrdinal("id_movimiento_almacen_detalle"));
        //                    lstArtMAD.Add(new Tuple<int, int>(idArticulo, idMovAlmDetalle));
        //                }
        //                return new Result<List<Tuple<int, int>>>(lstArtMAD, null);
        //            }
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        iLogger.LogException("Movimiento almacen detalle: Guardar venta PV", e);
        //        return new Result<List<Tuple<int,int>>>(null, new Error(e.Message, "guardarVentaPV"));
        //    }
        //}


        //
        //
        //MANEJO DE COMBOS
        //

        public Result<List<Tuple<int, int>>> guardarVentaPV(List<MovimientoAlmacenDetalleCombo> lstDetalles, int idMovimientoAlmacen, SqlConnection sqlConn, SqlTransaction sqlTrans)
        {
            DataTable tablaDetalles = CollectionHelper.ConvertTo<MovimientoAlmacenDetalleCombo>(lstDetalles);
            try
            {
                using (SqlCommand sqlCmd = new SqlCommand("spGuardarMADVentaPVCombos", sqlConn, sqlTrans))
                {
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@idMovimientoAlm", idMovimientoAlmacen);
                    sqlCmd.Parameters.AddWithValue("@tablaDetalles", tablaDetalles);
                    using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
                    {
                        int idArticulo, idMovAlmDetalle;
                        List<Tuple<int, int>> lstArtMAD = new List<Tuple<int, int>>();
                        while (sqlDR.Read())
                        {
                            idArticulo = sqlDR.GetInt32(sqlDR.GetOrdinal("id_articulo"));
                            idMovAlmDetalle = sqlDR.GetInt32(sqlDR.GetOrdinal("id_movimiento_almacen_detalle"));
                            lstArtMAD.Add(new Tuple<int, int>(idArticulo, idMovAlmDetalle));
                        }
                        return new Result<List<Tuple<int, int>>>(lstArtMAD, null);
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Movimiento almacen detalle: Guardar venta PV", e);
                return new Result<List<Tuple<int, int>>>(null, new Error(e.Message, "guardarVentaPV"));
            }
        }

        public Result<List<FormatoVentaDetalle>> consultaArticulosTicket(string folio)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader dr = conn.ExecuteProcedureReader("spConsultaArticulosTicketDescuentofamilia", 
                        new DbParameterDefinition(DbType.String, "@folio", folio)))
                    {
                        List<FormatoVentaDetalle> detalle = new List<FormatoVentaDetalle>();
                        while (dr.Read())
                        {
                            detalle.Add(crearFormatoVentaDetalle(dr));
                        }

                        if (detalle.Count > 0)
                        {
                            return new Result<List<FormatoVentaDetalle>>(detalle, null);
                        }
                        else
                        {
                            return new Result<List<FormatoVentaDetalle>>(null, new Error(Errores.SIN_RESULTADOS, ""));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Movimiento almacen detalle: Consultar articulos de ticket", e);
                return new Result<List<FormatoVentaDetalle>>(null, new Error(e.Message, ""));
            }
        }

        public Result<List<FormatoVentaDetalle>> consultaArticulosTicketCombo(string folio)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader dr = conn.ExecuteProcedureReader("spConsultaArticulosTicketCombo",
                        new DbParameterDefinition(DbType.String, "@folio", folio)))
                    {
                        List<FormatoVentaDetalle> detalle = new List<FormatoVentaDetalle>();
                        while (dr.Read())
                        {
                            detalle.Add(crearFormatoVentaDetalleCombo(dr));
                        }

                        if (detalle.Count > 0)
                        {
                            return new Result<List<FormatoVentaDetalle>>(detalle, null);
                        }
                        else
                        {
                            return new Result<List<FormatoVentaDetalle>>(null, new Error(Errores.SIN_RESULTADOS, ""));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Movimiento almacen detalle: Consultar articulos de ticket", e);
                return new Result<List<FormatoVentaDetalle>>(null, new Error(e.Message, ""));
            }
        }

        private FormatoVentaDetalle crearFormatoVentaDetalle(IDataReader dr)
        {
            FormatoVentaDetalle detalleVenta = new FormatoVentaDetalle();
            detalleVenta.idArticulo = dr.GetInt32(dr.GetOrdinal("id_articulo"));
            detalleVenta.clave = dr.GetString(dr.GetOrdinal("clave"));
            detalleVenta.precioSugerido = dr.GetDecimal(dr.GetOrdinal("precioSugerido"));
            detalleVenta.descripcion = dr.GetString(dr.GetOrdinal("name")).ToUpper();
            detalleVenta.precio = dr.GetDecimal(dr.GetOrdinal("costo"));
            detalleVenta.piezas = dr.GetDecimal(dr.GetOrdinal("cantidad"));
            detalleVenta.unidad = dr.GetString(dr.GetOrdinal("unidad"));
            detalleVenta.almacen = dr.GetString(dr.GetOrdinal("almacen"));
            detalleVenta.esUnidadCompra = dr.GetInt32(dr.GetOrdinal("esUnidadCompra")) == 1;
            detalleVenta.relacionVenta = dr.GetDecimal(dr.GetOrdinal("relacion_venta"));
            detalleVenta.tasaIVA = dr.GetDecimal(dr.GetOrdinal("iva"));
            detalleVenta.tasaIEPS = dr.GetDecimal(dr.GetOrdinal("ieps"));
            detalleVenta.id_almacen = dr.GetInt32(dr.GetOrdinal("id_almacen"));
            detalleVenta.id_unidad_compra = dr.GetInt32(dr.GetOrdinal("id_unidad_compra"));
            detalleVenta.id_unidad_medida = dr.GetInt32(dr.GetOrdinal("id_unidad_medida"));
            decimal importeReal = dr.GetDecimal(dr.GetOrdinal("precio_original"));

            detalleVenta.precio_original = importeReal;

            detalleVenta.Linea = dr.GetString(dr.GetOrdinal("Familia"));

            detalleVenta.cuota= dr.GetBoolean(dr.GetOrdinal("Cuota"));
            detalleVenta.contiene=dr.GetDecimal(dr.GetOrdinal("Contiene"));

            return detalleVenta;
        }

        private FormatoVentaDetalle crearFormatoVentaDetalleCombo(IDataReader dr)
        {
            FormatoVentaDetalle detalleVenta = new FormatoVentaDetalle();
            detalleVenta.idArticulo = dr.GetInt32(dr.GetOrdinal("id_articulo"));
            detalleVenta.clave = dr.GetString(dr.GetOrdinal("clave"));
            detalleVenta.precioSugerido = dr.GetDecimal(dr.GetOrdinal("precioSugerido"));
            detalleVenta.descripcion = dr.GetString(dr.GetOrdinal("name")).ToUpper();
            detalleVenta.precio = dr.GetDecimal(dr.GetOrdinal("costo"));
            detalleVenta.piezas = dr.GetDecimal(dr.GetOrdinal("cantidad"));
            detalleVenta.unidad = dr.GetString(dr.GetOrdinal("unidad"));
            detalleVenta.almacen = dr.GetString(dr.GetOrdinal("almacen"));
            detalleVenta.esUnidadCompra = dr.GetInt32(dr.GetOrdinal("esUnidadCompra")) == 1;
            detalleVenta.relacionVenta = dr.GetDecimal(dr.GetOrdinal("relacion_venta"));
            detalleVenta.tasaIVA = dr.GetDecimal(dr.GetOrdinal("iva"));
            detalleVenta.tasaIEPS = dr.GetDecimal(dr.GetOrdinal("ieps"));
            detalleVenta.id_almacen = dr.GetInt32(dr.GetOrdinal("id_almacen"));
            detalleVenta.id_unidad_compra = dr.GetInt32(dr.GetOrdinal("id_unidad_compra"));
            detalleVenta.id_unidad_medida = dr.GetInt32(dr.GetOrdinal("id_unidad_medida"));
            decimal importeReal = dr.GetDecimal(dr.GetOrdinal("precio_original"));
            detalleVenta.idCombo= dr.GetInt32(dr.GetOrdinal("idCombo"));
            detalleVenta.claveCombo = dr.GetString(dr.GetOrdinal("CLAVECOMBO"));
            detalleVenta.descCombo = dr.GetString(dr.GetOrdinal("DESCCOMBO"));
            detalleVenta.precioCombo=dr.GetDecimal(dr.GetOrdinal("PRECIOCOMBO"));
            detalleVenta.cantidadCombos = dr.GetInt32(dr.GetOrdinal("CANTIDADXCOMBO"));

            detalleVenta.precio_original = importeReal;

            detalleVenta.Linea = dr.GetString(dr.GetOrdinal("Familia"));
            detalleVenta.cuota = dr.GetBoolean(dr.GetOrdinal("Cuota"));
            detalleVenta.contiene = dr.GetDecimal(dr.GetOrdinal("Contiene"));

            return detalleVenta;
        }

        public Result<bool> guardarAuditoriaDetalle(int idMovimientoAlmacen, List<ListaIDsCantidad> lstIdArticulosCant, SqlConnection sqlConn, SqlTransaction sqlTrans)
        {
            Result<bool> result;
            DataTable tablaIDsCant = CollectionHelper.ConvertTo<ListaIDsCantidad>(lstIdArticulosCant);
            try
            {
                using (SqlCommand sqlCmd = new SqlCommand("spGuardarMADAuditoria", sqlConn, sqlTrans))
                {
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@idMovimientoAlm", idMovimientoAlmacen);
                    sqlCmd.Parameters.AddWithValue("@tablaIdsCant", tablaIDsCant);
                    int filasAfectadas = sqlCmd.ExecuteNonQuery();
                    if (filasAfectadas > 0)
                        result = new Result<bool>(true, null);
                    else
                        result = new Result<bool>(false, new Error(Errores.SIN_GUARDAR, "guardarAuditoriaDetalle"));
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Movimiento almacen detalle: Guardar Auditoría", e);
                return new Result<bool>(false, new Error(e.Message, "guardarAuditoriaDetalle"));
            }

            return result;
        }

        public Result<bool> guardarPorClave(int idMovimientoAlmacen, int idAlmacen, decimal cantSalida, string clave, string unSuper, SqlConnection sqlConn, SqlTransaction sqlTrans)
        {
            try
            {
                using (SqlCommand sqlCmd = new SqlCommand("spGuardarPreMADClave", sqlConn, sqlTrans))
                {
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@idMovimientoAlm", idMovimientoAlmacen);
                    sqlCmd.Parameters.AddWithValue("@claveArt", clave);
                    sqlCmd.Parameters.AddWithValue("@cantidad", cantSalida);
                    sqlCmd.Parameters.AddWithValue("@idAlmacen", idAlmacen);
                    sqlCmd.Parameters.AddWithValue("@UnidadMedida", unSuper);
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
            }
            catch (Exception e)
            {
                iLogger.LogException("Movimiento almacen detalle: Guardar", e);
                return new Result<bool>(false, new Error(e.Message, ""));
            }
        }
    }
}