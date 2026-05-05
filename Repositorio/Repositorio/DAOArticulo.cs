using Core;
using Core.Modelos;
using System.Data.SqlClient;
using System.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Interfaces.Repositorio;
using Repositorio.Extensions.DatabaseExtensions;
using Core.Interfaces.Articulo;
using Core.Auxiliares;
using Core.Interfaces.Logger;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace Repositorio.Repositorio
{
    public class DAOArticulo : IArticuloInfoGeneralABC
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<int> guardar(Core.Modelos.Articulo a)
        {
            Result<int> result = new Result<int>(1, null);
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    DbParameterDefinition[] parametros = new DbParameterDefinition[]{
                        new DbParameterDefinition(DbType.String, "@clave", a.clave),
                        new DbParameterDefinition(DbType.String, "@codigo_barras1", a.codigoBarras1),
                        new DbParameterDefinition(DbType.String, "@clave_sat", a.claveSAT),
                        new DbParameterDefinition(DbType.Int32, "@id_agrupador_articulo", a.idAgrupadorArticulo),
                        new DbParameterDefinition(DbType.Int32, "@id_linea_negocio", a.idLineaNegocio),
                        new DbParameterDefinition(DbType.Int32, "@id_subcategoria", a.idSubcategoria),
                        new DbParameterDefinition(DbType.Int32, "@id_marca", a.idMarca),
                        new DbParameterDefinition(DbType.Int32, "@id_submarca", a.idSubmarca),
                        new DbParameterDefinition(DbType.Int32, "@id_familia", a.idFamilia),
                        new DbParameterDefinition(DbType.String, "@desc_super", a.descSuper),
                        new DbParameterDefinition(DbType.String, "@desc_mayoreo", a.descMayoreo),
                        new DbParameterDefinition(DbType.String, "@tipo", a.tipo),
                        new DbParameterDefinition(DbType.Int32, "@id_unidad_compra", a.idUnidadCompra),
                        new DbParameterDefinition(DbType.Int32, "@id_unidad_venta", a.idUnidadVenta),
                        new DbParameterDefinition(DbType.Decimal, "@relacion_compra", a.relacionCompra),
                        new DbParameterDefinition(DbType.Decimal, "@relacion_venta", a.relacionVenta),
                        new DbParameterDefinition(DbType.Int32, "@es_inventariable", a.esInventariable),
                        new DbParameterDefinition(DbType.Int32, "@id_iva_compra", a.idIVACompra),
                        new DbParameterDefinition(DbType.Int32, "@id_iva_venta", a.idIVAVenta),
                        new DbParameterDefinition(DbType.Int32, "@id_ieps_compra", a.idIEPSCompra),
                        new DbParameterDefinition(DbType.Int32, "@id_ieps_venta", a.idIEPSVenta),
                        new DbParameterDefinition(DbType.String, "@codigo_barras2", a.codigoBarras2),   
                        new DbParameterDefinition(DbType.Decimal, "@costo_ultimo", a.costoUltimo)};


                    using (IDataReader reader = conn.ExecuteProcedureReader("spGuardaArticulo", parametros))
                    {
                        if (reader.Read())
                        {
                            int idArticulo = reader.GetInt32(reader.GetOrdinal("id_articulo"));
                            result = new Result<int>(idArticulo, null);
                        }
                        else
                        {
                            result = new Result<int>(0, new Error(Errores.SIN_GUARDAR, "Guardar Articulo"));
                        }


                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo: Guardar", e);
                result = new Result<int>(-1, new Error(Errores.SIN_GUARDAR, a.clave, new Error(e.Message, a.clave, null)));
            }
            return result;
        }
        public Result<int> Actualizar(Core.Modelos.Articulo a)
        {
            IDataReader dr = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    dr = conn.ExecuteProcedureReader("spActualizaArticulo",
                        new DbParameterDefinition(DbType.String, "@clave", a.clave),
                        new DbParameterDefinition(DbType.String, "@codigo_barras1", a.codigoBarras1),
                        new DbParameterDefinition(DbType.Int16, "@id_agrupador_articulo", a.idAgrupadorArticulo),
                        new DbParameterDefinition(DbType.Int16, "@id_linea_negocio", a.idLineaNegocio),
                        new DbParameterDefinition(DbType.Int16, "@id_subcategoria", a.idSubcategoria),
                        new DbParameterDefinition(DbType.Int16, "@id_marca", a.idMarca),
                        new DbParameterDefinition(DbType.Int16, "@id_submarca", a.idMarca),
                        new DbParameterDefinition(DbType.Int32, "@id_familia", a.idFamilia),
                        new DbParameterDefinition(DbType.String, "@desc_mayoreo", a.descMayoreo),
                        new DbParameterDefinition(DbType.String, "@desc_super", a.descSuper),
                        new DbParameterDefinition(DbType.String, "@tipo", a.tipo),
                        new DbParameterDefinition(DbType.Int16, "@id_unidad_compra", a.idUnidadCompra),
                        new DbParameterDefinition(DbType.Int16, "@id_unidad_venta", a.idUnidadVenta),
                        new DbParameterDefinition(DbType.Decimal, "@relacion_compra", a.relacionCompra),
                        new DbParameterDefinition(DbType.Decimal, "@relacion_venta", a.relacionVenta),
                        new DbParameterDefinition(DbType.Byte, "@es_inventariable", a.esInventariable),
                        new DbParameterDefinition(DbType.Int16, "@id_iva_compra", a.idIVACompra),
                        new DbParameterDefinition(DbType.Int16, "@id_iva_venta", a.idIVAVenta),
                        new DbParameterDefinition(DbType.Int16, "@id_ieps_compra", a.idIEPSCompra),
                        new DbParameterDefinition(DbType.Int16, "@id_ieps_venta", a.idIEPSVenta),
                        new DbParameterDefinition(DbType.String, "@codigo_barras2", a.codigoBarras2),
                        new DbParameterDefinition(DbType.Byte, "@activo", a.activo),
                        new DbParameterDefinition(DbType.Decimal, "@costo_ultimo", a.costoUltimo));
                    if (dr.Read())
                    {
                        int idArticulo = dr.GetInt32(dr.GetOrdinal("id_articulo"));
                        return new Result<int>(idArticulo, null);
                    }
                    else
                    {
                        return new Result<int>(0, new Error(Errores.SIN_ACTUALIZAR, a.clave));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo: Actualizar", e);
                return new Result<int>(0, new Error(Errores.SIN_ACTUALIZAR, a.clave, new Error(e.Message, a.clave, null)));
            }
        }
        public Result<Core.Modelos.Articulo> consultaPorClave(string clave)
        {
            Core.Modelos.Articulo a = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultarArticuloPorClave", new DbParameterDefinition(DbType.String, "@clave", clave));
                    if (dr.Read())
                    {
                        a = crearArticulo(dr);
                        return new Result<Core.Modelos.Articulo>(a, null);
                    }
                    else
                    {
                        return new Result<Core.Modelos.Articulo>(null, new Error(Errores.SIN_RESULTADOS, clave));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo: Consulta por clave", e);
                return new Result<Core.Modelos.Articulo>(null, new Error(Errores.SIN_RESULTADOS, clave, new Error(e.Message, clave)));
            }
        }



        public Result<Core.Modelos.Articulo> consultaPorClaveC(string clave)
        {
            Core.Modelos.Articulo a = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultarArticuloPorClaveC", new DbParameterDefinition(DbType.String, "@clave", clave));
                    if (dr.Read())
                    {
                        a = crearArticulo(dr);
                        return new Result<Core.Modelos.Articulo>(a, null);
                    }
                    else
                    {
                        return new Result<Core.Modelos.Articulo>(null, new Error(Errores.SIN_RESULTADOS, clave));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo: Consulta por clave", e);
                return new Result<Core.Modelos.Articulo>(null, new Error(Errores.SIN_RESULTADOS, clave, new Error(e.Message, clave)));
            }
        }



        public Result<Core.Modelos.Articulo> consultaPorClavePromociones(string clave, int idProveedor)
        {
            Core.Modelos.Articulo a = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultarArticuloPorClavePromocion", new DbParameterDefinition(DbType.String, "@clave", clave), new DbParameterDefinition(DbType.String, "@idProveedor", idProveedor));
                    if (dr.Read())
                    {
                        a = crearArticulo(dr);
                        return new Result<Core.Modelos.Articulo>(a, null);
                    }
                    else
                    {
                        return new Result<Core.Modelos.Articulo>(null, new Error(Errores.SIN_RESULTADOS, clave));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo: Consulta por clave", e);
                return new Result<Core.Modelos.Articulo>(null, new Error(Errores.SIN_RESULTADOS, clave, new Error(e.Message, clave)));
            }
        }
        public Result<Core.Modelos.Articulo> consultaPorId(int id)
        {
            Core.Modelos.Articulo a = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultarArticuloPorId", new DbParameterDefinition(DbType.String, "@id", id));
                    if (dr.Read())
                    {
                        a = crearArticulo(dr);
                        return new Result<Core.Modelos.Articulo>(a, null);
                    }
                    else
                    {
                        return new Result<Core.Modelos.Articulo>(null, new Error(Errores.SIN_RESULTADOS, id.ToString()));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo: Consulta por Id", e);
                return new Result<Core.Modelos.Articulo>(null, new Error(Errores.SIN_RESULTADOS, id.ToString(), new Error(e.Message, id.ToString())));
            }
        }
        public Result<Core.Modelos.Articulo> consultaPorDescSup(String descSup)
        {
            Core.Modelos.Articulo a = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultarArticuloPorDescSup", new DbParameterDefinition(DbType.String, "@descSup", descSup));
                    if (dr.Read())
                    {
                        a = crearArticulo(dr);
                        return new Result<Core.Modelos.Articulo>(a, null);
                    }
                    else
                    {
                        return new Result<Core.Modelos.Articulo>(null, new Error(Errores.SIN_RESULTADOS, descSup));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo: Consulta por descripcion super", e);
                return new Result<Core.Modelos.Articulo>(null, new Error(Errores.SIN_RESULTADOS, descSup, new Error(e.Message, descSup)));
            }
        }
        public Result<Core.Modelos.Articulo> consultaPorDescSupPromociones(String descSup, int idProveedor )
        {
            Core.Modelos.Articulo a = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultarArticuloPorDescSupPromociones", new DbParameterDefinition(DbType.String, "@descSup", descSup), new DbParameterDefinition(DbType.String, "@idProveedor", idProveedor));
                    if (dr.Read())
                    {
                        a = crearArticulo(dr);
                        return new Result<Core.Modelos.Articulo>(a, null);
                    }
                    else
                    {
                        return new Result<Core.Modelos.Articulo>(null, new Error(Errores.SIN_RESULTADOS, descSup));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo: Consulta por descripcion super", e);
                return new Result<Core.Modelos.Articulo>(null, new Error(Errores.SIN_RESULTADOS, descSup, new Error(e.Message, descSup)));
            }
        }
        public Result<bool> actualizarFechaUltimaCompra(List<ListaIDs> lstIDsArticulos, SqlConnection sqlConn, SqlTransaction sqlTrans)
        {
            DataTable dtIDsArticulos = CollectionHelper.ConvertTo<ListaIDs>(lstIDsArticulos);
            try
            {
                //using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
                //{
                using (SqlCommand sqlCmd = new SqlCommand("spActualizarFechaUltimaCompra", sqlConn, sqlTrans))
                {
                    //sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@dtIDsArticulos", dtIDsArticulos);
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
                iLogger.LogException("Articulo: Acrualizar fecha ultima compra", e);
                return new Result<bool>(false, new Error(e.Message, ""));
            }
        }
        public Result<int> consultaPorClaveCodigo(String cadena)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader dr = conn.ExecuteProcedureReader("spConsultarArticuloClaveCodigo", new DbParameterDefinition(DbType.String, "@cadena", cadena)))
                    {
                        if (dr.Read())
                        {
                            int id = dr.GetInt32(dr.GetOrdinal("id_articulo"));
                            if (id.Equals(0))
                                return new Result<int>(0, new Error(Errores.SIN_RESULTADOS, "consultaPorClaveCodigo"));
                            else
                                return new Result<int>(id, null);
                        }
                        else
                            return new Result<int>(0, new Error(Errores.SIN_RESULTADOS, "consultaPorClaveCodigo"));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo: Consulta por clave codigo", e);
                return new Result<int>(0, new Error(e.Message, "consultaPorClaveCodigo"));
            }
        }
        private Core.Modelos.Articulo crearArticulo(IDataReader dr)
        {
            int idArticulo = dr.GetInt32(dr.GetOrdinal("id_articulo"));
            String clave = dr.GetString(dr.GetOrdinal("clave"));
            String claveSAT = dr.GetString(dr.GetOrdinal("clave_sat"));
            String codigoBarras1 = dr.GetString(dr.GetOrdinal("codigo_barras1"));
            String codigoBarras2 = dr.GetValue(dr.GetOrdinal("codigo_barras2")) as String;
            int idAgrupadorArticulo = dr.IsDBNull(dr.GetOrdinal("id_agrupador_articulo")) ? 0 : (int)dr.GetValue(dr.GetOrdinal("id_agrupador_articulo"));
            int idLineaNegocio = (int)dr.GetValue(dr.GetOrdinal("id_linea_negocio"));
            int idSubcategoria = (int)dr.GetValue(dr.GetOrdinal("id_subcategoria"));
            int idMarca = (int)dr.GetValue(dr.GetOrdinal("id_marca"));
            int idSubmarca = dr.IsDBNull(dr.GetOrdinal("id_submarca")) ? 0 : (int)dr.GetValue(dr.GetOrdinal("id_submarca"));
            String descSuper = dr.GetString(dr.GetOrdinal("desc_super"));
            String descMayoreo = dr.GetString(dr.GetOrdinal("desc_mayoreo"));
            String tipo = dr.IsDBNull(dr.GetOrdinal("tipo")) ? "" : dr.GetString(dr.GetOrdinal("tipo"));
            int idUnidadCompra = (int)dr.GetValue(dr.GetOrdinal("id_unidad_compra"));
            int idUnidadVenta = (int)dr.GetValue(dr.GetOrdinal("id_unidad_venta"));
            decimal relacionCompra = dr.GetDecimal(dr.GetOrdinal("relacion_compra"));
            decimal relacionVenta = dr.GetDecimal(dr.GetOrdinal("relacion_venta"));
            bool esInventariable = dr.GetByte(dr.GetOrdinal("es_inventariable")) == 1;
            int idIVACompra = (int)dr.GetValue(dr.GetOrdinal("id_iva_compra"));
            int idIVAVenta = (int)dr.GetValue(dr.GetOrdinal("id_iva_venta"));
            int idIEPSCompra = (int)dr.GetValue(dr.GetOrdinal("id_ieps_compra"));
            int idIEPSVenta = (int)dr.GetValue(dr.GetOrdinal("id_ieps_venta"));
            bool activo = dr.GetByte(dr.GetOrdinal("activo")) == 1;
            decimal costoPromedio = dr.GetDecimal(dr.GetOrdinal("costo_promedio"));
            decimal costoUltimo = dr.GetDecimal(dr.GetOrdinal("costo_ultimo"));
            decimal tasaIVAVenta = dr.GetDecimal(dr.GetOrdinal("tasaIVAVenta"));
            decimal tasaIVACompra = dr.GetDecimal(dr.GetOrdinal("tasaIVACompra"));
            decimal tasaIEPSVenta = dr.GetDecimal(dr.GetOrdinal("tasaIEPSVenta"));
            decimal tasaIEPSCompra = dr.GetDecimal(dr.GetOrdinal("tasaIEPSCompra"));
            bool unidadVentaPesable = dr.GetByte(dr.GetOrdinal("uVPesable")) == 1;
            bool unidadCompraPesable = dr.GetByte(dr.GetOrdinal("uCPesable")) == 1;
            int idFamilia = dr.IsDBNull(dr.GetOrdinal("id_familia")) ? 0 : dr.GetInt32(dr.GetOrdinal("id_familia"));
            string claveFamilia = dr.IsDBNull(dr.GetOrdinal("clave_familia")) ? "" : dr.GetString(dr.GetOrdinal("clave_familia"));
            string claveAgrupador = dr.IsDBNull(dr.GetOrdinal("clave_agrupador")) ? "" : dr.GetString(dr.GetOrdinal("clave_agrupador"));
            string claveLineaNegocio = dr.GetString(dr.GetOrdinal("clave_linea_negocio"));
            decimal cantidadVenta = 0;
            decimal porcentaje = dr.GetDecimal(dr.GetOrdinal("porcentaje")); 
            dr.GetSchemaTable().DefaultView.RowFilter = "ColumnName= 'cantidad_venta'";
            if(dr.GetSchemaTable().DefaultView.Count > 0)
                cantidadVenta = dr.GetDecimal(dr.GetOrdinal("cantidad_venta"));
            decimal contenido = dr.IsDBNull(dr.GetOrdinal("contiene")) ? 0 : dr.GetDecimal(dr.GetOrdinal("contiene"));
            bool cuota = dr.GetBoolean(dr.GetOrdinal("cuota"));

            return new Core.Modelos.Articulo(idArticulo, clave, claveSAT, codigoBarras1, codigoBarras2, idAgrupadorArticulo, idLineaNegocio, idSubcategoria, idMarca, idSubmarca, descSuper, descMayoreo, tipo, idUnidadCompra, idUnidadVenta, relacionCompra, relacionVenta, esInventariable, idIVACompra, idIVAVenta, idIEPSCompra, idIEPSVenta, activo, costoUltimo, costoPromedio, tasaIVAVenta, tasaIVACompra, tasaIEPSVenta, tasaIEPSCompra, unidadVentaPesable, unidadCompraPesable, idFamilia, claveFamilia, claveAgrupador, claveLineaNegocio, cantidadVenta,porcentaje,contenido,cuota);
        }
        public Result<Core.Modelos.Articulo> consultaPorClaveOCodigoBarras(string clave)
        {
            Core.Modelos.Articulo a = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultarArticuloPorClaveCodigoBarras", new DbParameterDefinition(DbType.String, "@clave", clave));
                    if (dr.Read())
                    {
                        a = crearArticulo(dr);
                        return new Result<Core.Modelos.Articulo>(a, null);
                    }
                    else
                    {
                        return new Result<Core.Modelos.Articulo>(null, new Error(Errores.SIN_RESULTADOS, clave));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo: Consulta por clave o codigo de barras", e);
                return new Result<Core.Modelos.Articulo>(null, new Error(Errores.SIN_RESULTADOS, clave, new Error(e.Message, clave)));
            }
        }



        public Result<Core.Modelos.Bascula> consultaBascula(int consecutivo)
        {
            Core.Modelos.Bascula a = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultarBascula", new DbParameterDefinition(DbType.String, "@consecutivo", consecutivo));
                    if (dr.Read())
                    {
                        a = crearBascula(dr);
                        return new Result<Core.Modelos.Bascula>(a, null);
                    }
                    else
                    {
                        return new Result<Core.Modelos.Bascula>(null, new Error(Errores.SIN_RESULTADOS, consecutivo.ToString())); 
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo: Consulta por clave o codigo de barras", e);
                return new Result<Core.Modelos.Bascula>(null, new Error(Errores.SIN_RESULTADOS, consecutivo.ToString(), new Error(e.Message, consecutivo.ToString())));
            }
        }

        private Bascula crearBascula(IDataReader dr)
        {
            string clave = dr.GetString(dr.GetOrdinal("Clave"));
            decimal cantidadVenta = Convert.ToDecimal(dr.GetValue(dr.GetOrdinal("Peso")));


            return new Core.Modelos.Bascula(clave,cantidadVenta);
        }
    

        public Result<bool> consultaVentaSoloUnidadCompra(int idArticulo, int idSucursal, string textoBusqueda)
        {
            bool res;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader dr = conn.ExecuteProcedureReader("spConsultaVentaSoloUnidadCompra", new DbParameterDefinition(DbType.String, "@idArticulo", idArticulo), new DbParameterDefinition(DbType.String, "@idSucursal", idSucursal), new DbParameterDefinition(DbType.String, "@textoBusqueda", textoBusqueda)))
                    {
                        if (dr.Read())
                        {
                            res = dr.GetBoolean(dr.GetOrdinal("ventaSoloUnidadCompra"));
                            return new Result<bool>(res, null);
                        }
                        else
                            return new Result<bool>(false, new Error(Errores.SIN_RESULTADOS, "VentaCóloUnidadCompra"));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo: Consulta venta por unidad de compra", e);
                return new Result<bool>(false, new Error(e.Message, "VentaCóloUnidadCompra"));
            }
        }
        public Result<Core.Modelos.Articulo> consultaPorClaveYProveedor(string clave, int idProveedor)
        {
            Core.Modelos.Articulo a = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultarArticuloPorClaveYProveedor", 
                        new DbParameterDefinition(DbType.String, "@clave", clave),
                        new DbParameterDefinition(DbType.Int32, "@idProveedor", idProveedor));
                    if (dr.Read())
                    {
                        a = crearArticulo(dr);
                        return new Result<Core.Modelos.Articulo>(a, null);
                    }
                    else
                    {
                        return new Result<Core.Modelos.Articulo>(null, new Error(Errores.SIN_RESULTADOS, clave));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo: Consulta por clave y proveedor", e);
                return new Result<Core.Modelos.Articulo>(null, new Error(Errores.SIN_RESULTADOS, clave, new Error(e.Message, clave)));
            }
        }
        public Result<List<int>> consultaPorAgrupadorArticulo(int idAgrupadorArticulo)
        {
            List<int> lstIdsA = new List<int>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultarArticuloPorAgrpadorArticulo",
                        new DbParameterDefinition(DbType.Int32, "@idAgrupadorArticulo", idAgrupadorArticulo));
                    while (dr.Read())
                    {
                        lstIdsA.Add(dr.GetInt32(dr.GetOrdinal("id_articulo")));
                    }
                    if (lstIdsA.Count > 0)
                        return new Result<List<int>>(lstIdsA, null);
                    else
                        return new Result<List<int>>(null, new Error(Errores.SIN_RESULTADOS, "consultaPorAgrupadorArticulo"));
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo: Consulta por clave y proveedor", e);
                return new Result<List<int>>(null, new Error(e.Message, "consultaPorAgrupadorArticulo"));
            }
        }


        public Result<List<int>> consultaArticulosExcluidosConcurso()
        {
            List<int> lstIdsA = new List<int>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultarArticulosExcluidos");
                    while (dr.Read())
                    {
                        lstIdsA.Add(dr.GetInt32(dr.GetOrdinal("id_articulo")));
                    }
                    if (lstIdsA.Count > 0)
                        return new Result<List<int>>(lstIdsA, null);
                    else
                        return new Result<List<int>>(null, new Error(Errores.SIN_RESULTADOS, "consultaPorAgrupadorArticulo"));
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo: Consulta por clave y proveedor", e);
                return new Result<List<int>>(null, new Error(e.Message, "consultaPorAgrupadorArticulo"));
            }
        }



        public Result<List<int>> consultaArticulosParticipantesConcurso()
        {
            List<int> lstIdsA = new List<int>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultarArticulosParticipantes");
                    while (dr.Read())
                    {
                        lstIdsA.Add(dr.GetInt32(dr.GetOrdinal("id_articulo")));
                    }
                    if (lstIdsA.Count > 0)
                        return new Result<List<int>>(lstIdsA, null);
                    else
                        return new Result<List<int>>(null, new Error(Errores.SIN_RESULTADOS, "consultaPorAgrupadorArticulo"));
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo: Consulta por clave y proveedor", e);
                return new Result<List<int>>(null, new Error(e.Message, "consultaPorAgrupadorArticulo"));
            }
        }


        public Result<List<int>> consultaArticulosParticipantesCosto()
        {
            List<int> lstIdsA = new List<int>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultarArticulosCostoClientes");
                    while (dr.Read())
                    {
                        lstIdsA.Add(dr.GetInt32(dr.GetOrdinal("id_articulo")));
                    }
                    if (lstIdsA.Count > 0)
                        return new Result<List<int>>(lstIdsA, null);
                    else
                        return new Result<List<int>>(null, new Error(Errores.SIN_RESULTADOS, "consultaPorAgrupadorArticulo"));
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo: Consulta por clave y proveedor", e);
                return new Result<List<int>>(null, new Error(e.Message, "consultaPorAgrupadorArticulo"));
            }
        }

        public Result<List<ArticulosGanaGana>> consultaArticulosGanaGana()
        {
            List<ArticulosGanaGana> lstIdsA = new List<ArticulosGanaGana>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultarArticulosGanaGanaNuevo");
                    while (dr.Read())
                    {
                        //lstIdsA.Add(dr.GetInt32(dr.GetOrdinal("id_articulo")));
                        lstIdsA.Add(crearArticuloGanaGana(dr));
                    }
                    if (lstIdsA.Count > 0)
                        return new Result<List<ArticulosGanaGana>>(lstIdsA, null);
                    else
                        return new Result<List<ArticulosGanaGana>>(null, new Error(Errores.SIN_RESULTADOS, "consultaPorAgrupadorArticulo"));
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo: Consulta por clave y proveedor", e);
                return new Result<List<ArticulosGanaGana>>(null, new Error(e.Message, "consultaPorAgrupadorArticulo"));
            }
        }


        public Result<List<int>> consultaArticulosCodigoBarras(int tipo,string clave)
        {
            List<int> lstIdsA = new List<int>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    //IDataReader dr = conn.ExecuteProcedureReader("spConsultarArticulosCodigoBarras");
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultarArticulosCodigoBarrasTipo",
                        new DbParameterDefinition(DbType.Int32, "@tipo", tipo),
                        new DbParameterDefinition(DbType.String, "@clave", clave));
                    while (dr.Read())
                    {
                        //lstIdsA.Add(dr.GetInt32(dr.GetOrdinal("id_articulo")));
                        lstIdsA.Add(crearArticuloCodigoBarras(dr));
                    }
                    if (lstIdsA.Count > 0)
                        return new Result<List<int>>(lstIdsA, null);
                    else
                        return new Result<List<int>>(null, new Error(Errores.SIN_RESULTADOS, "consultaPorAgrupadorArticulo"));
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo: Consulta por clave y proveedor", e);
                return new Result<List<int>>(null, new Error(e.Message, "consultaPorAgrupadorArticulo"));
            }
        }

        private int crearArticuloCodigoBarras(IDataReader dr)
        {
            int a = 0;
            try
            {
                a++;

              //  CodigoBarraCliente art = new CodigoBarraCliente();
                //private Core.Modelos.Articulo crearArticulo(IDataReader dr)
                //{
                int idArticulo = dr.GetInt32(dr.GetOrdinal("id_articulo"));
                

               

                return idArticulo;
            }

            catch (Exception e)
            {
                int aa = a;

                return 0;
            }
        }

        private ArticulosGanaGana crearArticuloGanaGana(IDataReader dr)
        {
            int a = 0;
            try
            {
                a++;

                ArticulosGanaGana art = new ArticulosGanaGana();
                //private Core.Modelos.Articulo crearArticulo(IDataReader dr)
                //{
                int idArticulo = dr.GetInt32(dr.GetOrdinal("id_articulo"));
                decimal cantidadMayoreo = dr.GetDecimal(dr.GetOrdinal("cantidadMayoreo"));

                art.idArticulo = idArticulo;
                art.cantidadMayoreo = cantidadMayoreo;

                return art;
            }

            catch (Exception e)
            {
                int aa = a;

                return null;
            }
        }

        public Result<Core.Modelos.Articulo> consultaPorTipo(string clave)
        {
            Core.Modelos.Articulo a = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultarArticuloPorTipo", new DbParameterDefinition(DbType.String, "@clave", clave));
                    if (dr.Read())
                    {
                        a = crearArticulo(dr);
                        return new Result<Core.Modelos.Articulo>(a, null);
                    }
                    else
                    {
                        return new Result<Core.Modelos.Articulo>(null, new Error(Errores.SIN_RESULTADOS, clave));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo: Consulta por tipo", e);
                return new Result<Core.Modelos.Articulo>(null, new Error(Errores.SIN_RESULTADOS, clave, new Error(e.Message, clave)));
            }
        }

        public Result<List<Core.Modelos.Articulo>> consultaArticulosPorTipo(string clave)
        {
            List<Core.Modelos.Articulo> list = new List<Core.Modelos.Articulo>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultarArticuloPorTipo", new DbParameterDefinition(DbType.String, "@clave", clave));
                    while (dr.Read())
                    {
                        list.Add(crearArticulo(dr));
                    }

                    if (list.Count == 0)
                    { return new Result<List<Core.Modelos.Articulo>>(null, new Error(Errores.SIN_RESULTADOS, clave)); }
                    else
                    { return new Result<List<Core.Modelos.Articulo>>(list, null); }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo: Consulta por clave", e);
                return new Result<List<Core.Modelos.Articulo>>(null, new Error(Errores.SIN_RESULTADOS, clave, new Error(e.Message, clave)));
            }
        }

        public Result<decimal> consultaPorClaveCosto(string clave, int tipoMovimiento)
        {
            decimal res;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader dr = conn.ExecuteProcedureReader("spConsultaNuevoCosto", new DbParameterDefinition(DbType.String, "@clave", clave), new DbParameterDefinition(DbType.Int32, "@idTipoMovimiento", tipoMovimiento)))
                    {
                        if (dr.Read())
                        {
                            res = dr.GetDecimal(dr.GetOrdinal("nuevoCosto"));
                            return new Result<decimal>(res, null);
                        }
                        else
                            return new Result<decimal>(0, new Error(Errores.SIN_RESULTADOS, "VentaCóloUnidadCompra"));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo: Consulta venta por unidad de compra", e);
                return new Result<decimal>(0, new Error(e.Message, "VentaCóloUnidadCompra"));
            }
        }

        public Result<int> ActualizarExistencia(string clave)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader dr = conn.ExecuteProcedureReader("spArreglarExistenciaClave", new DbParameterDefinition(DbType.String, "@clave", clave)))
                    {
                        if (dr.Read())
                        {
                            int id = dr.GetInt32(dr.GetOrdinal("id_articulo"));
                            if (id.Equals(0))
                                return new Result<int>(0, new Error(Errores.SIN_RESULTADOS, "consultaPorClaveCodigo"));
                            else
                                return new Result<int>(id, null);
                        }
                        else
                            return new Result<int>(0, new Error(Errores.SIN_RESULTADOS, "consultaPorClaveCodigo"));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo: Consulta por clave codigo", e);
                return new Result<int>(0, new Error(e.Message, "consultaPorClaveCodigo"));
            }
        }

        public Result<CodigoBarraCliente> consultaPorCodigoBarraMulticupon(string codigo,int idCliente)
        {
            CodigoBarraCliente a = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultarMultiCuponCliente", new DbParameterDefinition(DbType.String, "@codigoBarras", codigo), new DbParameterDefinition(DbType.Int32, "@idCliente", idCliente));
                    if (dr.Read())
                    {
                        a = crearCodigoBarras(dr);
                        return new Result<CodigoBarraCliente>(a, null);
                    }
                    else
                    {
                        return new Result<CodigoBarraCliente>(null, new Error(Errores.SIN_RESULTADOS, codigo));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo: Consulta por clave", e);
                return new Result<CodigoBarraCliente>(null, new Error(Errores.SIN_RESULTADOS, codigo, new Error(e.Message, codigo)));
            }
        }

        public Result<CodigoBarraCliente> consultaPorCodigoBarra(string codigo)
        {
            CodigoBarraCliente a = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultarCuponCliente", new DbParameterDefinition(DbType.String, "@codigoBarras", codigo));
                    if (dr.Read())
                    {
                        a = crearCodigoBarras(dr);
                        return new Result<CodigoBarraCliente>(a, null);
                    }
                    else
                    {
                        return new Result<CodigoBarraCliente>(null, new Error(Errores.SIN_RESULTADOS, codigo));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo: Consulta por clave", e);
                return new Result<CodigoBarraCliente>(null, new Error(Errores.SIN_RESULTADOS, codigo, new Error(e.Message, codigo)));
            }
        }

        private CodigoBarraCliente crearCodigoBarras(IDataReader dr)
        {
            try
            {
               

                  CodigoBarraCliente codigo = new CodigoBarraCliente();
                //private Core.Modelos.Articulo crearArticulo(IDataReader dr)
                //{
                int idCodigo = dr.GetInt32(dr.GetOrdinal("id_Cupon"));
                string codigoBarras = dr.GetString(dr.GetOrdinal("Cupon"));
                string tipo = dr.GetString(dr.GetOrdinal("Tipo"));
                string clave = dr.GetString(dr.GetOrdinal("Clave"));
                //int idCliente = dr.GetInt32(dr.GetOrdinal("id_cliente"));
                bool usado = dr.GetBoolean(dr.GetOrdinal("usado"));
                bool vigente = dr.GetBoolean(dr.GetOrdinal("vigente"));

                codigo.idCodigo = idCodigo;
                codigo.Cupon = codigoBarras;
                codigo.usado = usado;
                codigo.vigente = vigente;
                codigo.Tipo = tipo;
                codigo.Clave = clave;


                return codigo;
            }

            catch (Exception e)
            {
               

                return null;
            }
        }
    }
}