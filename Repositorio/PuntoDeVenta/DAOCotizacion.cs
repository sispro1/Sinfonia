using Core.Auxiliares;
using Core.Interfaces.Logger;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Repositorio.PuntoDeVenta
{
    public class DAOCotizacion : ICotizacion
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<DataTable> consultaCotizacionPorClienteDataTable(string comodin)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (DataTable dt = conn.ExecuteProcedureDataTable("spConsultaCotizacionPorClienteDataTable",
                        new DbParameterDefinition(DbType.String, "@comodin", "%" + comodin + "%"),
                        new DbParameterDefinition(DbType.Int32, "@idSucursal", Sesion.usuario.idSucursal)))
                    {
                        return new Result<DataTable>(dt, null);
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Cotizacion: Consulta por cliente data table", e);
                return new Result<DataTable>(null, new Error(Errores.SIN_CONSULTA, comodin, new Error(e.Message, comodin)));
            }
        }
        public Result<int> guardarCotizacion(Cotizacion cotizacion, List<CotizacionDetalle> lstArticulosCotizacionDetalle)
        {
            DataTable tablaArticulos = CollectionHelper.ConvertTo<CotizacionDetalle>(lstArticulosCotizacionDetalle);
            try
            {
                using (SqlConnection sqlCon = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
                {
                    using (SqlCommand sqlCmd = new SqlCommand("spGuardarCotizacion", sqlCon))
                    {
                        sqlCon.Open();
                        sqlCmd.CommandType = CommandType.StoredProcedure;
                        sqlCmd.Parameters.AddWithValue("@idSucursal", cotizacion.idSucursal);
                        sqlCmd.Parameters.AddWithValue("@idCaja", cotizacion.idCaja);
                        sqlCmd.Parameters.AddWithValue("@idCliente", cotizacion.idCliente);
                        sqlCmd.Parameters.AddWithValue("@nombreCliente", cotizacion.nombreCliente);
                        sqlCmd.Parameters.AddWithValue("@observaciones", cotizacion.observaciones);
                        sqlCmd.Parameters.AddWithValue("@subtotal", cotizacion.subtotal);
                        sqlCmd.Parameters.AddWithValue("@descuento", cotizacion.descuento);
                        sqlCmd.Parameters.AddWithValue("@totalNeto", cotizacion.totalNeto);
                        sqlCmd.Parameters.AddWithValue("@idUsuario", cotizacion.idUsuario);
                        sqlCmd.Parameters.AddWithValue("@tablaArticulos", tablaArticulos);
                        SqlDataReader sqlDR = sqlCmd.ExecuteReader();
                        if (sqlDR.Read())
                        {
                            int idCotizacion = sqlDR.GetInt32(sqlDR.GetOrdinal("id_cotizacion"));
                            string error = sqlDR.GetString(sqlDR.GetOrdinal("error"));
                            if (idCotizacion == 0)
                                return new Result<int>(0, new Error(Errores.SIN_CONSULTA, "guardarCotizacion"));
                            else
                                return new Result<int>(idCotizacion, null);
                        }
                        else
                            return new Result<int>(0, new Error(Errores.SIN_CONSULTA, "guardarCotizacion"));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Cotizacion: Guardar", e);
                return new Result<int>(0, new Error(e.Message, "guardarCotizacion"));
            }
        }
        public Result<List<ArticuloPuntoVenta>> consultaArticulosCotizacionParaPuntoVenta(int idCotizacion)
        {
            List<ArticuloPuntoVenta> listaArticulos = new List<ArticuloPuntoVenta>();
            ArticuloPuntoVenta articulo;
            bool vacio = true;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaDetalleCotizacion", new DbParameterDefinition(DbType.Int32, "@idCotizacion", idCotizacion)))
                    {
                        while (reader.Read())
                        {
                            vacio = false;
                            int idCotizacionDetalle = reader.GetInt32(reader.GetOrdinal("id_cotizacion_detalle"));
                            int idArticulo = reader.GetInt32(reader.GetOrdinal("id_articulo"));
                            int consecutivo = reader.GetInt32(reader.GetOrdinal("consecutivo"));
                            decimal cantidad = reader.GetDecimal(reader.GetOrdinal("cantidad"));
                            int idUnidad = reader.GetInt32(reader.GetOrdinal("id_unidad_medida"));
                            int idAlmacen = reader.GetInt32(reader.GetOrdinal("id_almacen"));
                            string claveArticulo = reader.GetString(reader.GetOrdinal("clave"));
                            string nombreArticulo = reader.GetString(reader.GetOrdinal("desc_mayoreo"));
                            string descripcionUnidad = reader.GetString(reader.GetOrdinal("descripcion_unidad"));
                            int idAgrupador = reader.GetInt32(reader.GetOrdinal("id_agrupador_articulo"));
                            decimal tasaIVA = reader.GetDecimal(reader.GetOrdinal("tasaIVA"));
                            decimal tasaIEPS = reader.GetDecimal(reader.GetOrdinal("tasaIEPS"));
                            string familia = reader.GetString(reader.GetOrdinal("clave_familia"));
                            string agrupador = reader.GetString(reader.GetOrdinal("clave_agrupador"));
                            string lineaNegocio = reader.GetString(reader.GetOrdinal("clave_linea_negocio"));
                            bool pesable = reader.GetBoolean(reader.GetOrdinal("pesable"));
                            decimal relacionVenta = reader.GetDecimal(reader.GetOrdinal("relacion_venta"));

                            articulo = new ArticuloPuntoVenta(idArticulo, claveArticulo, nombreArticulo, cantidad, descripcionUnidad, idUnidad, 0, 0, idAgrupador, tasaIVA, tasaIEPS, idCotizacion, false, null, familia, agrupador, lineaNegocio, relacionVenta, pesable, true,0);
                            listaArticulos.Add(articulo);
                        }
                        if (vacio)
                            return new Result<List<ArticuloPuntoVenta>>(listaArticulos, new Error(Errores.SIN_RESULTADOS, "Detalle cotizacion"));
                        else
                            return new Result<List<ArticuloPuntoVenta>>(listaArticulos, null);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Cotizacion: Consulta detalle", ex);
                return new Result<List<ArticuloPuntoVenta>>(null, new Error(ex.Message, "Detalle cotizacion"));
            }
        }
        public Result<bool> quitarCotizacionApartada(int idCotizacion)
        {
            Result<bool> res = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    int filasAfectadas = conn.ExecuteProcedureNonQuery("spQuitarCotizacionApartada", new DbParameterDefinition(DbType.Int32, "@idCotizacion", idCotizacion));
                    if (filasAfectadas > 0)
                        res = new Result<bool>(true, null);
                    else
                        res = new Result<bool>(false, new Error(Errores.SIN_ACTUALIZAR, "quitarCotizacionApartada"));
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Cotizacion: Quitar Cotizacion Apartada", ex);
                return new Result<bool>(false, new Error(ex.Message, "quitarCotizacionApartada"));
            }
            return res;
        }


        public Result<DataTable> consultaCotizacionPorDefualt()
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (DataTable dt = conn.ExecuteProcedureDataTable("spConsultaCotizacionPorDefault",
                        new DbParameterDefinition(DbType.Int32, "@idSucursal", Sesion.usuario.idSucursal)))
                    {
                        return new Result<DataTable>(dt, null);
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Cotizacion: Consulta por default data table", e);
                return new Result<DataTable>(null, new Error(Errores.SIN_CONSULTA, Sesion.usuario.idSucursal.ToString(), new Error(e.Message, Sesion.usuario.idSucursal.ToString())));
            }
        }
    }
}
