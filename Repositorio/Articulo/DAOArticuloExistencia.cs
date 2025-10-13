using Core.Auxiliares;
using Core.Interfaces.Articulo;
using Core.Interfaces.Logger;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Repositorio.Articulo
{
    public class DAOArticuloExistencia : IArticuloExistenciaABC
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        Result<Tuple<bool, int>> resMontoRegistro;
        Result<int> res;

        public Result<ArticulosExistencia> ConsultarDatos(int _idArticulo, int _idAlmacen, int _idSucursal)
        {
            ArticulosExistencia a = null;

            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaArticuloExistenciaPorAlmacenYArticulo",
                        new DbParameterDefinition(DbType.Int16, "@idArticulo", _idArticulo),
                        new DbParameterDefinition(DbType.Int16, "@idAlmacen", _idAlmacen));

                    if (dr.FieldCount > 0)
                    {
                        dr.Read();
                        a = crearArticuloExistencia(dr);
                        return new Result<ArticulosExistencia>(a, null);
                    }

                    else
                    {
                        return new Result<ArticulosExistencia>(null, new Error(Errores.SIN_RESULTADOS, _idAlmacen.ToString(), null));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo Existencia: Consultar datos", e);
                return new Result<ArticulosExistencia>(null, new Error(Errores.SIN_CONSULTA, _idAlmacen.ToString(), new Error(e.Message, _idAlmacen.ToString())));
            }
        }

        public Result<int> Actualizar(int idArticulo, int idAlmacen, decimal existenciaIni, decimal stockMinimo, decimal stockMaximo, string ubicacion)
        {
            IDataReader dr = null;

            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    dr = conn.ExecuteProcedureReader("spActualizaArticuloExistencias",
                        new DbParameterDefinition(DbType.Int32, "@idArticulo", idArticulo),
                        new DbParameterDefinition(DbType.Int32, "@idAlmacen", idAlmacen),
                        new DbParameterDefinition(DbType.Int32, "@existenciaIni", existenciaIni),
                        new DbParameterDefinition(DbType.Decimal, "@stockMinimo", stockMinimo),
                        new DbParameterDefinition(DbType.Decimal, "@stockMaximo", stockMaximo),
                        new DbParameterDefinition(DbType.String, "@ubicacion", ubicacion));

                    if (dr.Read())
                    {
                        return new Result<int>(dr.GetInt32(dr.GetOrdinal("id_articulo_existencia")), null);
                    }
                    else
                    {
                        return new Result<int>(0, new Error(Errores.SIN_ACTUALIZAR, idAlmacen.ToString()));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo Existencia: Actualizar", e);
                return new Result<int>(0, new Error(Errores.SIN_ACTUALIZAR, idAlmacen.ToString(), new Error(e.Message, idAlmacen.ToString(), null)));
            }
        }

        public Result<int> Guardar(int idArticulo, int idAlmacen, decimal existenciaIni, decimal stockMinimo, decimal stockMaximo, string ubicacion)
        {
            IDataReader dr = null;

            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    dr = conn.ExecuteProcedureReader("spGuardaArticuloExistencias",
                        new DbParameterDefinition(DbType.Int32, "@idArticulo", idArticulo),
                        new DbParameterDefinition(DbType.Int32, "@idAlmacen", idAlmacen),
                        new DbParameterDefinition(DbType.Decimal, "@existenciaIni", existenciaIni),
                        new DbParameterDefinition(DbType.Decimal, "@stockMinimo", stockMinimo),
                        new DbParameterDefinition(DbType.Decimal, "@stockMaximo", stockMaximo),
                        new DbParameterDefinition(DbType.String, "@ubicacion", ubicacion));

                    if (dr.Read())
                    {
                        return new Result<int>(dr.GetInt32(dr.GetOrdinal("id_articulo_existencia")), null);
                    }
                    else
                    {
                        return new Result<int>(0, new Error(Errores.SIN_ACTUALIZAR, idAlmacen.ToString()));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo Existencia: Guardar", e);
                return new Result<int>(0, new Error(Errores.SIN_ACTUALIZAR, idAlmacen.ToString(), new Error(e.Message, idAlmacen.ToString(), null)));
            }
        }

        private ArticulosExistencia crearArticuloExistencia(IDataReader dr)
        {
            int idArticulo = dr.GetInt32(dr.GetOrdinal("id_articulo"));
            int idAlmacen = dr.GetInt32(dr.GetOrdinal("id_almacen"));
            int idArticuloExistencia = dr.GetInt32(dr.GetOrdinal("id_articulo_existencia"));
            int totalEntradas = dr.GetInt32(dr.GetOrdinal("total_entradas"));
            int totalSalidas = dr.GetInt32(dr.GetOrdinal("total_salidas"));
            Decimal existenciaActual = dr.GetDecimal(dr.GetOrdinal("existencia_actual"));
            Decimal existenciaApartado = dr.GetDecimal(dr.GetOrdinal("existencia_apartado"));
            Decimal existenciaVenta = dr.GetDecimal(dr.GetOrdinal("existencia_venta"));
            Decimal costoPromedio = dr.GetDecimal(dr.GetOrdinal("costo_promedio"));
            Decimal costoUltimo = dr.GetDecimal(dr.GetOrdinal("costo_ultimo"));
            String ubicacion = dr.GetString(dr.GetOrdinal("ubicacion"));
            Decimal stockMaximo = dr.GetDecimal(dr.GetOrdinal("stock_maximo"));
            Decimal stockMinimo = dr.GetDecimal(dr.GetOrdinal("stock_minimo"));
            DateTime? fechaUltimaCompra = dr.IsDBNull(dr.GetOrdinal("fecha_ultima_compra")) ? (DateTime?)null : dr.GetDateTime(dr.GetOrdinal("fecha_ultima_compra"));
            DateTime? fechaUltimaVenta = dr.IsDBNull(dr.GetOrdinal("fecha_ultima_venta")) ? (DateTime?)null : dr.GetDateTime(dr.GetOrdinal("fecha_ultima_venta"));
            Decimal existenciaIni = dr.GetDecimal(dr.GetOrdinal("existencia_inicial"));

            return new ArticulosExistencia(idArticulo, idAlmacen, idArticuloExistencia, totalEntradas, totalSalidas, existenciaActual, existenciaApartado, existenciaVenta, existenciaIni, costoPromedio, costoUltimo, ubicacion, stockMinimo, stockMaximo, fechaUltimaCompra, fechaUltimaVenta);
        }

        public Result<int> buscarElementosExistenteAlmacen(int _idArticulo, int _idAlmacen)
        {
            IDataReader dr = null;

            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    dr = conn.ExecuteProcedureReader("spBuscarElementosExistenteAlmacen",
                        new DbParameterDefinition(DbType.Int32, "@idArticulo", _idArticulo),
                        new DbParameterDefinition(DbType.Int32, "@idAlmacen", _idAlmacen));

                    if (dr.FieldCount > 0)
                    {
                        dr.Read();
                        return new Result<int>(dr.GetInt32(dr.GetOrdinal("_count")), null);
                    }
                    else
                    {
                        return new Result<int>(0, new Error(Errores.SIN_CONSULTA, _idAlmacen.ToString()));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo Existencia: Buscar elementos existentes almacen", e);
                return new Result<int>(0, new Error(Errores.SIN_CONSULTA, _idAlmacen.ToString(), new Error(e.Message, _idAlmacen.ToString(), null)));
            }
        }

        public Result<bool> validarYAgregarExistencia(List<ListaIDsCantidad> _lstIDsArtsCant, int _idAlmacen, SqlConnection sqlConn, SqlTransaction sqlTrans)
        {
            DataTable tablaIDs = CollectionHelper.ConvertTo<ListaIDsCantidad>(_lstIDsArtsCant);
            try
            {
                //using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
                //{
                    using (SqlCommand sqlCmd = new SqlCommand("spValidarYAgregarExistencia", sqlConn, sqlTrans))
                    {
                        //sqlConn.Open();
                        sqlCmd.CommandType = CommandType.StoredProcedure;
                        sqlCmd.Parameters.AddWithValue("@idAlmacen", _idAlmacen);
                        sqlCmd.Parameters.AddWithValue("@tablaIDsArtsCant", tablaIDs);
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
                iLogger.LogException("Articulo Existencia: Validar y agregar existencia", e);
                return new Result<bool>(false, new Error(e.Message, ""));
            }
        }

        public Result<decimal> buscarElementosExistenteAlmacenPorSucursal(string _clave, int _idSucursal)
        {
            try
            {
                IDataReader dr = null;

                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    dr = conn.ExecuteProcedureReader("spBuscarElementosExistenteAlmacenPorSucursal",
                        new DbParameterDefinition(DbType.String, "@clave", _clave),
                        new DbParameterDefinition(DbType.Int32, "@sucursal", _idSucursal));

                    if (dr.FieldCount > 0)
                    {
                        dr.Read();
                        return new Result<decimal>(dr.GetDecimal(dr.GetOrdinal("_count")), null);
                    }
                    else
                    {
                        return new Result<decimal>(0, new Error(Errores.SIN_CONSULTA, _idSucursal.ToString()));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo Existencia: Buscar existencia por almacen y sucursal", e);
                return new Result<decimal>(0, new Error(Errores.SIN_CONSULTA, _idSucursal.ToString(), new Error(e.Message, _idSucursal.ToString(), null)));
            }
        }


        public Result<decimal> buscarElementosExistenteAlmacenPorSucursalAlmacen(string _clave, int _idSucursal,int _idcaja)
        {
            try
            {
                IDataReader dr = null;

                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    dr = conn.ExecuteProcedureReader("spBuscarElementosExistenteAlmacenPorSucursalAlmacen",
                        new DbParameterDefinition(DbType.String, "@clave", _clave),
                        new DbParameterDefinition(DbType.String, "@idcaja", _idcaja),
                        new DbParameterDefinition(DbType.Int32, "@sucursal", _idSucursal));


                    if (dr.FieldCount > 0)
                    {
                        dr.Read();
                        return new Result<decimal>(dr.GetDecimal(dr.GetOrdinal("_count")), null);
                    }
                    else
                    {
                        return new Result<decimal>(0, new Error(Errores.SIN_CONSULTA, _idSucursal.ToString()));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo Existencia: Buscar existencia por almacen y sucursal", e);
                return new Result<decimal>(0, new Error(Errores.SIN_CONSULTA, _idSucursal.ToString(), new Error(e.Message, _idSucursal.ToString(), null)));
            }
        }

        public Result<decimal> buscarElementosExistenteAlmacenPorSucursalAlmacenMascotas(string _clave, int _idSucursal, int _idcaja)
        {
            try
            {
                IDataReader dr = null;

                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    dr = conn.ExecuteProcedureReader("spBuscarElementosExistenteAlmacenPorSucursalAlmacenMascotas",
                        new DbParameterDefinition(DbType.String, "@clave", _clave),
                        new DbParameterDefinition(DbType.String, "@idcaja", _idcaja),
                        new DbParameterDefinition(DbType.Int32, "@sucursal", _idSucursal));


                    if (dr.FieldCount > 0)
                    {
                        dr.Read();
                        return new Result<decimal>(dr.GetDecimal(dr.GetOrdinal("_count")), null);
                    }
                    else
                    {
                        return new Result<decimal>(0, new Error(Errores.SIN_CONSULTA, _idSucursal.ToString()));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo Existencia: Buscar existencia por almacen y sucursal", e);
                return new Result<decimal>(0, new Error(Errores.SIN_CONSULTA, _idSucursal.ToString(), new Error(e.Message, _idSucursal.ToString(), null)));
            }
        }

        public Result<Tuple<bool, int>> consultarExistenciaAlmacenPV(int _idArticulo, int _idAlmacen, int _idSucursal, int _idCotizacion, decimal _cantidad, int _idCaja, int _idusuarioLogueado, int _modo)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    DbParameterDefinition[] parametros =
                    {
                        new DbParameterDefinition(DbType.Int32, "@idArticulo", _idArticulo),
                        new DbParameterDefinition(DbType.Int32, "@idAlmacen", _idAlmacen),
                        new DbParameterDefinition(DbType.Int32, "@idSucursal", _idSucursal),
                        new DbParameterDefinition(DbType.Int32, "@idCotizacion", _idCotizacion),
                        new DbParameterDefinition(DbType.Decimal, "@cantidad", _cantidad),
                        //new DbParameterDefinition(DbType.Decimal, "@cantApart", _cantApart),
                        new DbParameterDefinition(DbType.Int32, "@idCaja", _idCaja),
                        new DbParameterDefinition(DbType.Int32, "@idUsuarioLogueado", _idusuarioLogueado),
                        new DbParameterDefinition(DbType.Int32, "@modo", _modo)
                    };

                    using (IDataReader dr = conn.ExecuteProcedureReader("spConsultarExistenciaAlmacenPV", parametros))
                    {
                        if (dr.FieldCount > 0)
                        {
                            dr.Read();
                            bool existencia = dr.GetBoolean(dr.GetOrdinal("valido"));
                            int idAlmacen = dr.GetInt32(dr.GetOrdinal("id_almacen"));
                            Tuple<bool, int> tupla = new Tuple<bool, int>(existencia, idAlmacen);
                            return new Result<Tuple<bool, int>>(tupla, null);
                        }
                        else
                        {
                            return new Result<Tuple<bool, int>>(null, new Error(Errores.SIN_RESULTADOS, "consultarExistenciaAlmacenPV"));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo Existencia: Consultar existencia almacen PV", e);
                return new Result<Tuple<bool, int>>(null, new Error(e.Message, "consultarExistenciaAlmacenPV"));
            }
        }



        public Result<Tuple<bool, int>> consultarExistenciaAlmacenPVPromocion(string  _clave, int _idAlmacen, int _idSucursal, int _idCotizacion, decimal _cantidad, int _idCaja, int _idusuarioLogueado, int _modo)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    DbParameterDefinition[] parametros =
                    {
                        new DbParameterDefinition(DbType.Int32, "@idArticulo", 0),
                        new DbParameterDefinition(DbType.String, "@clave", _clave),
                        new DbParameterDefinition(DbType.Int32, "@idAlmacen", _idAlmacen),
                        new DbParameterDefinition(DbType.Int32, "@idSucursal", _idSucursal),
                        new DbParameterDefinition(DbType.Int32, "@idCotizacion", _idCotizacion),
                        new DbParameterDefinition(DbType.Decimal, "@cantidad", _cantidad),
                        //new DbParameterDefinition(DbType.Decimal, "@cantApart", _cantApart),
                        new DbParameterDefinition(DbType.Int32, "@idCaja", _idCaja),
                        new DbParameterDefinition(DbType.Int32, "@idUsuarioLogueado", _idusuarioLogueado),
                        new DbParameterDefinition(DbType.Int32, "@modo", _modo)
                    };

                    using (IDataReader dr = conn.ExecuteProcedureReader("spConsultarExistenciaAlmacenPVPromocion", parametros))
                    {
                        if (dr.FieldCount > 0)
                        {
                            dr.Read();
                            bool existencia = dr.GetBoolean(dr.GetOrdinal("valido"));
                            int idAlmacen = dr.GetInt32(dr.GetOrdinal("id_almacen"));
                            Tuple<bool, int> tupla = new Tuple<bool, int>(existencia, idAlmacen);
                            return new Result<Tuple<bool, int>>(tupla, null);
                        }
                        else
                        {
                            return new Result<Tuple<bool, int>>(null, new Error(Errores.SIN_RESULTADOS, "consultarExistenciaAlmacenPV"));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo Existencia: Consultar existencia almacen PV", e);
                return new Result<Tuple<bool, int>>(null, new Error(e.Message, "consultarExistenciaAlmacenPV"));
            }
        }


        public Result<bool> deApartadoAVenta(int _idArticulo, int _idAlmacen, decimal _cantidad)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    DbParameterDefinition[] parametros =
                    {
                        new DbParameterDefinition(DbType.Int32, "@idArticulo", _idArticulo),
                        new DbParameterDefinition(DbType.Int32, "@idAlmacen", _idAlmacen),
                        new DbParameterDefinition(DbType.Decimal, "@cantidad", _cantidad)
                    };

                    int filasAfectadas = conn.ExecuteProcedureNonQuery("spExistenciaDeApartadoAVenta", parametros);

                    if (filasAfectadas > 0)
                    {
                        return new Result<bool>(true, null);
                    }
                        
                    else
                    {
                        return new Result<bool>(false, new Error(Errores.SIN_RESULTADOS, "deApartadoAVenta"));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo Existencia: de apartado a venta", e);
                return new Result<bool>(false, new Error(e.Message, "deApartadoAVenta"));
            }
        }

        public Result<int> ActualizarCancelacion(int eliminados, decimal monto, List<ArticuloPuntoVenta> lEliminados, int idAlmacen, int idSucursal, int idCaja, int idusuarioLogueado, int modo)
        {
            SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion());
            sqlConn.Open();
            SqlTransaction sqlTrans = sqlConn.BeginTransaction();

            try
            {
                using (SqlCommand sqlCmd = new SqlCommand("spGuardarVentaCancelacion", sqlConn, sqlTrans))
                {
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@idSucursal", Sesion.usuario.idSucursal);
                    sqlCmd.Parameters.AddWithValue("@idCaja", Sesion.usuario.idCaja);
                    sqlCmd.Parameters.AddWithValue("@monto", monto);
                    sqlCmd.Parameters.AddWithValue("@eliminados", eliminados);

                    using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
                    {
                        if (sqlDR.FieldCount > 0)
                        {
                            sqlDR.Read();
                            int idMovimientoCaja = sqlDR.GetInt32(sqlDR.GetOrdinal("id_VentaCancelacion"));
                            res = new Result<int>(idMovimientoCaja, null);
                        }
                        else
                        {
                            return new Result<int>(0, new Error(Errores.SIN_GUARDAR, Sesion.usuario.idCaja.ToString()));
                        }
                    }

                    if(res.getResult()!=0)
                    {
                        for (int x = 0; x < lEliminados.Count; x++ )
                        { 
                            guardarMontoRegistro(lEliminados[x], sqlConn, sqlTrans, idSucursal, idCaja, idusuarioLogueado, modo); 
                        }
                    }
                }

                if (res.isSuccess() && resMontoRegistro.isSuccess())
                {
                    sqlTrans.Commit();
                    return res;
                }
                else
                {
                    sqlTrans.Rollback();
                    return new Result<int>(0, new Error(Errores.SIN_GUARDAR, Sesion.usuario.idCaja.ToString()));
                }

            }
            catch (Exception e)
            {
                sqlTrans.Rollback();
                iLogger.LogException("Articulo Existencia: Actualizar cancelacion", e);
                return new Result<int>(0, new Error(Errores.SIN_GUARDAR, Sesion.usuario.idCaja.ToString()));
            }
        }

        private Result<Tuple<bool, int>> guardarMontoRegistro(ArticuloPuntoVenta Eliminado, SqlConnection sqlConn, SqlTransaction sqlTrans, int idSucursal, int idCaja, int idusuarioLogueado, int modo)
        {
            try
            {
                using (SqlCommand sqlCmd = new SqlCommand("spConsultarExistenciaAlmacenPV", sqlConn, sqlTrans))
                {
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@idArticulo", Eliminado.idArticulo);
                    sqlCmd.Parameters.AddWithValue("@idAlmacen", Eliminado.idAlmacen);
                    sqlCmd.Parameters.AddWithValue("@idSucursal", idSucursal);
                    sqlCmd.Parameters.AddWithValue("@idCaja", idCaja);
                    sqlCmd.Parameters.AddWithValue("@idUsuarioLogueado", idusuarioLogueado);
                    sqlCmd.Parameters.AddWithValue("@modo", modo);
                    sqlCmd.Parameters.AddWithValue("@idCotizacion", Eliminado.idCotizacion);
                    //sqlCmd.Parameters.AddWithValue("@cantApart", 0);

                    //if((modo == 2 || modo == 3) && Eliminado.importe > 0)
                    if (Eliminado.esUnidadCompra && Eliminado.importe > 0)
                    {
                        sqlCmd.Parameters.AddWithValue("@cantidad", (Eliminado.cantidad * Eliminado.relacionVenta) * -1);
                    }
                        
                    else
                    {
                        sqlCmd.Parameters.AddWithValue("@cantidad", (Eliminado.cantidad) * -1);
                    }

                    using (SqlDataReader sqlDR1 = sqlCmd.ExecuteReader())
                    {
                        if (sqlDR1.HasRows)
                        {
                            sqlDR1.Read();
                            bool existencia = sqlDR1.GetBoolean(sqlDR1.GetOrdinal("valido"));
                            int _idAlmacen = sqlDR1.GetInt32(sqlDR1.GetOrdinal("id_almacen"));
                            Tuple<bool, int> tupla = new Tuple<bool, int>(existencia, _idAlmacen);
                            resMontoRegistro = new Result<Tuple<bool, int>>(tupla, null);
                        }
                        else
                        {
                            resMontoRegistro = new Result<Tuple<bool, int>>(null, new Error(Errores.SIN_RESULTADOS, "consultarExistenciaAlmacenPV"));
                        }
                    }
                }

                if (res.isSuccess())
                {
                    return resMontoRegistro;
                }
                else
                {
                    sqlTrans.Rollback();
                    return new Result<Tuple<bool, int>>(null, new Error(Errores.SIN_RESULTADOS, "consultarExistenciaAlmacenPV"));
                }
            }
            catch (Exception e)
            {
                sqlTrans.Rollback();
                iLogger.LogException("Articulo Existencia: Guardar monto registro", e);
                return new Result<Tuple<bool, int>>(null, new Error(Errores.SIN_RESULTADOS, "consultarExistenciaAlmacenPV"));
            }
        }

        public Result<string> validarExistencias(List<ListaIDsCantidad> lstArticulos, int idAlmacen)
        {
            DataTable tablaArts = CollectionHelper.ConvertTo<ListaIDsCantidad>(lstArticulos);

            try
            {
                using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
                {
                    using (SqlCommand sqlCmd = new SqlCommand("spValidarExistencias", sqlConn))
                    {
                        sqlConn.Open();
                        sqlCmd.CommandType = CommandType.StoredProcedure;
                        sqlCmd.Parameters.AddWithValue("@idAlmacen", idAlmacen);
                        sqlCmd.Parameters.AddWithValue("@tablaArts", tablaArts);

                        using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
                        {
                            if (sqlDR.Read())
                            {
                                string articulosSinExistencia = sqlDR.GetString(sqlDR.GetOrdinal("articulos_sin_existencia"));
                                return new Result<string>(articulosSinExistencia, null);
                            }
                            else
                            {
                                return new Result<string>(null, new Error(Errores.SIN_CONSULTA, "validarExistencias"));
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo Existencia: Validar existencias", e);
                return new Result<string>(null, new Error(e.Message, "validarExistencias"));
            }
        }
    }
}