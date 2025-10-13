using Core.Auxiliares;
using Core.Interfaces.Logger;
using Core.Interfaces.Promocion;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Repositorio.Promocion
{
    public class DAOPromocion : IPromocion
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        //private static string _StringContextConnection = ConfigurationManager.ConnectionStrings["DatabaseFrameworkConnection"].ConnectionString;

        public Result<int> guardarConfiguracion(Core.Modelos.Promocion p)
        {
            Result<int> result = null;

            try
            {
                using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
                {
                    using (SqlCommand sqlCmd = new SqlCommand("spGuardaConfiguracionPromocion", sqlConn))
                    {
                        sqlConn.Open();
                        sqlCmd.CommandType = CommandType.StoredProcedure;
                        sqlCmd.Parameters.AddWithValue("@idSuc", p.idSucursal);
                        sqlCmd.Parameters.AddWithValue("@clave", p.clave);
                        sqlCmd.Parameters.AddWithValue("@nombre", p.nombre);
                        sqlCmd.Parameters.AddWithValue("@idPromocionTipo", p.idPromocionTipo);
                        sqlCmd.Parameters.AddWithValue("@idPromocionCondicion", p.idPromocionCondicion);
                        sqlCmd.Parameters.AddWithValue("@idPromocionAplicacion", p.idPromocionAplicacion);
                        sqlCmd.Parameters.AddWithValue("@vigenciaInicio", p.vigenciaInicio);
                        sqlCmd.Parameters.AddWithValue("@vigenciaFin", p.vigenciaFin);
                        sqlCmd.Parameters.AddWithValue("@promosXVenta", p.promosPorVenta);
                        sqlCmd.Parameters.AddWithValue("@visiblePV", p.visibleEnPV);
                        sqlCmd.Parameters.AddWithValue("@acumulable", p.acumulable);
                        sqlCmd.Parameters.AddWithValue("@limiteSucursal", p.limiteSucursal);
                        sqlCmd.Parameters.AddWithValue("@activo", p.activo);
                        sqlCmd.Parameters.AddWithValue("@img", p.img);
                        sqlCmd.Parameters.AddWithValue("@nombreImg", p.nombreImagen);
                        sqlCmd.Parameters.AddWithValue("@idProveedor", p.idProveedor);
                        sqlCmd.Parameters.AddWithValue("@cantidad", p.cantidad);

                        SqlDataReader reader = sqlCmd.ExecuteReader();

                        while (reader.Read())
                        {
                            int _idPromocion;
                            int ordIdPromocion = reader.GetOrdinal("idPromocion");
                            _idPromocion = reader.GetInt32(ordIdPromocion);
                            result = new Result<int>(_idPromocion, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Promocion: Guardar configuracion", ex);
                result = new Result<int>(0, new Error(ex.Message, "Promocion"));
            }
            return result;
        }

        public Result<int> guardarSeccionCompra(int idPromocion, List<PromocionCompra> lpc)
        {
            Result<int> result = null;

            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    for (int x =0; lpc.Count>x; x++){
                        DbParameterDefinition[] dbParametros = {
                            new DbParameterDefinition(DbType.Int32, "@idPromo", idPromocion),
                            new DbParameterDefinition(DbType.Int32, "@referencia", lpc[x].referencia),
                            new DbParameterDefinition(DbType.String, "@clave", lpc[x].clave),
                            new DbParameterDefinition(DbType.String, "@nombre", lpc[x].descSuper),
                            new DbParameterDefinition(DbType.Decimal, "@cantidad", lpc[x].cantidad),
                            new DbParameterDefinition(DbType.Int32, "@unidad", lpc[x].unidad)
                        };
                        using (IDataReader reader = conn.ExecuteProcedureReader("spGuardaArticuloCompra", dbParametros))
                        {
                            while (reader.Read())
                            {
                                int _idPromocion;
                                int ordIdPromocion = reader.GetOrdinal("idPromocionCompra");
                                _idPromocion = reader.GetInt32(ordIdPromocion);
                                result = new Result<int>(_idPromocion, null);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Promocion: Guardar seccion compra", ex);
                result = new Result<int>(0, new Error(ex.Message, "Promocion Compra"));
            }
            return result;
        }

        public Result<int> guardarSeccionRegalo(int idPromocion, List<PromocionCompra> lsr)
        {
            Result<int> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    for (int x = 0; lsr.Count > x; x++)
                    {
                        DbParameterDefinition[] dbParametros = {
                            new DbParameterDefinition(DbType.Int32, "@idPromo", idPromocion),
                            new DbParameterDefinition(DbType.String, "@clave", lsr[x].clave),
                            new DbParameterDefinition(DbType.String, "@nombre", lsr[x].descSuper),
                            new DbParameterDefinition(DbType.Decimal, "@cantidad", lsr[x].cantidad),
                            new DbParameterDefinition(DbType.Int32, "@unidad", lsr[x].unidad)
                        };
                        using (IDataReader reader = conn.ExecuteProcedureReader("spGuardaArticuloRegalo", dbParametros))
                        {
                            while (reader.Read())
                            {
                                int _idPromocion;
                                int ordIdPromocion = reader.GetOrdinal("idPromocionRegalo");
                                _idPromocion = reader.GetInt32(ordIdPromocion);
                                result = new Result<int>(_idPromocion, null);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Promocion: Guardar seccion regalo", ex);
                result = new Result<int>(0, new Error(ex.Message, "Promocion Regalo"));
            }
            return result;
        }

        public Result <DataTable> consultarPromociones()
        {
            Result<DataTable> result;

            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (DataTable dt = conn.ExecuteProcedureDataTable("spConsultaPromociones"))
                    {
                        result = new Result<DataTable>(dt, null);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Promocion: Consulta promociones", ex);
                result = new Result<DataTable>(null, new Error(ex.Message, "Promociones"));
            }
            return result;
        }

        public Result<Core.Modelos.Promocion> consultaPromocionId(int id)
        {
            Core.Modelos.Promocion p = null;

            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaPromocionPorID", new DbParameterDefinition(DbType.Int16, "@idPromocion", id));

                    if (dr.Read())
                    {
                        p = crearPromocion(dr);
                        return new Result<Core.Modelos.Promocion>(p, null);
                    }
                    else
                    {
                        return new Result<Core.Modelos.Promocion>(null, new Error(Errores.SIN_RESULTADOS, p.clave));
                    }
                }

            }
            catch (Exception e)
            {
                iLogger.LogException("Promocion: Consulta por id", e);
                return new Result<Core.Modelos.Promocion>(null, new Error(e.Message, p.clave));
            }
        }

        private Core.Modelos.Promocion crearPromocion(IDataReader dr)
        {
            int idSucursal = (int)dr.GetValue(dr.GetOrdinal("id_sucursal"));
            String clave = (String)dr.GetValue(dr.GetOrdinal("clave"));
            String nombre = (String)dr.GetValue(dr.GetOrdinal("nombre"));
            int idPromocionTipo = (int)dr.GetValue(dr.GetOrdinal("id_promocion_tipo"));
            int idPromocionCondicion = (int)dr.GetValue(dr.GetOrdinal("id_promocion_condicion"));
            int idPromocionAplicacion = (int)dr.GetValue(dr.GetOrdinal("id_promocion_aplicacion"));
            DateTime vigenciaInicio = (DateTime)dr.GetValue(dr.GetOrdinal("vigencia_inicio"));
            DateTime vigenciaFin = (DateTime)dr.GetValue(dr.GetOrdinal("vigencia_fin"));
            int promosXVenta = (int)dr.GetValue(dr.GetOrdinal("promos_por_venta"));
            bool visibleEnPV = Convert.ToBoolean(dr.GetByte(dr.GetOrdinal("visible_en_pv")));
            bool acumulable = Convert.ToBoolean(dr.GetByte(dr.GetOrdinal("acumulable")));
            int limiteSucursal = (int)dr.GetValue(dr.GetOrdinal("limite_sucursal"));
            bool activo = Convert.ToBoolean(dr.GetByte(dr.GetOrdinal("activo")));
            string nombreImg = Convert.ToString(dr.GetValue(dr.GetOrdinal("nombre_imagen")));
            int idProveedor = (int)dr.GetValue(dr.GetOrdinal("id_proveedor"));
            decimal cantidad = (decimal)dr.GetValue(dr.GetOrdinal("cantidad"));
            int limite = (int)dr.GetValue(dr.GetOrdinal("limite"));
            return new Core.Modelos.Promocion(idSucursal, clave, nombre, idPromocionTipo, idPromocionCondicion, idPromocionAplicacion, vigenciaInicio, vigenciaFin, promosXVenta, visibleEnPV, acumulable, limiteSucursal, activo, nombreImg, idProveedor, cantidad,limite);
        }

        public Result<List<PromocionCompra>> consultaPromocionCompra(int id)
        {
            Result<List<PromocionCompra>> result = null;

            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaSeccionCompra", new DbParameterDefinition(DbType.Int16, "@idPromocion", id)))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, "");
                        int _idReferencia;
                        string _clave;
                        int _idArticulo;
                        string _descripcion;
                        decimal _cantidad;
                        int _idUnidadCantidad;
                        string _sUnidad;

                        int ordIdReferencia = reader.GetOrdinal("id_referencia");
                        int ordClave = reader.GetOrdinal("clave");
                        int ordIdArticulo = reader.GetOrdinal("id_articulo");
                        int ordDescripcion = reader.GetOrdinal("descripcion");
                        int ordCantidad= reader.GetOrdinal("cantidad");
                        int ordIdUnidadCantidad = reader.GetOrdinal("id_unidad_medida");
                        int ordSUnidad = reader.GetOrdinal("sUnidad");

                        List<PromocionCompra> lstProm = new List<PromocionCompra>();

                        while (reader.Read())
                        {
                            PromocionCompra pc;
                            _idReferencia = reader.GetInt32(ordIdReferencia);
                            _clave = reader.GetString(ordClave);
                            _idArticulo = reader.GetInt32(ordIdArticulo);
                            _descripcion = reader.GetString(ordDescripcion);
                            _cantidad = reader.GetDecimal(ordCantidad);
                            _idUnidadCantidad = reader.GetInt32(ordIdUnidadCantidad);
                            _sUnidad = reader.GetString(ordSUnidad);
                            pc = new PromocionCompra(_idReferencia, _clave, _idArticulo, _descripcion, _cantidad, _idUnidadCantidad, _sUnidad);
                            error = null;
                            lstProm.Add(pc);
                        }

                        result = new Result<List<PromocionCompra>>(lstProm, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Promocion: Consulta promocion compra", ex);
                result = new Result<List<PromocionCompra>>(null, new Error(ex.Message, "Promoción Compra"));
            }
            return result;
        }

        public Result<List<PromocionCompra>> consultaPromocionRegalo(int id)
        {
            Result<List<PromocionCompra>> result = null;

            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaSeccionRegalo", new DbParameterDefinition(DbType.Int16, "@idPromocion", id)))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, "");
                        string _clave;
                        int _idArticulo;
                        string _descripcion;
                        decimal _cantidad;
                        int _idUnidadCantidad;
                        string _sUnidad;
                        bool _esMayoreo;
                        decimal _relacionVenta;

                        int ordClave = reader.GetOrdinal("clave");
                        int ordIdArticulo = reader.GetOrdinal("id_articulo");
                        int ordDescripcion = reader.GetOrdinal("descripcion");
                        int ordCantidad = reader.GetOrdinal("cantidad");
                        int ordIdUnidadCantidad = reader.GetOrdinal("id_unidad_medida");
                        int ordSUnidad = reader.GetOrdinal("sUnidad");
                        int ordEsMayoreo = reader.GetOrdinal("es_mayoreo");
                        int ordRelacionVenta = reader.GetOrdinal("relacion_venta");

                        List<PromocionCompra> lstProm = new List<PromocionCompra>();
                        while (reader.Read())
                        {
                            PromocionCompra pc;
                            _clave = reader.GetString(ordClave);
                            _idArticulo = reader.GetInt32(ordIdArticulo);
                            _descripcion = reader.GetString(ordDescripcion);
                            _cantidad = reader.GetDecimal(ordCantidad);
                            _idUnidadCantidad = reader.GetInt32(ordIdUnidadCantidad);
                            _sUnidad = reader.GetString(ordSUnidad);
                            _esMayoreo = reader.GetInt32(ordEsMayoreo) == 1 ? true : false;
                            _relacionVenta = reader.GetDecimal(ordRelacionVenta);
                            pc = new PromocionCompra(_clave, _idArticulo, _descripcion, _cantidad, _idUnidadCantidad, _sUnidad, _esMayoreo, _relacionVenta);
                            error = null;
                            lstProm.Add(pc);
                        }
                        result = new Result<List<PromocionCompra>>(lstProm, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Promocion: Consulta promocion regalo", ex);
                result = new Result<List<PromocionCompra>>(null, new Error(ex.Message, "Promoción Compra"));
            }
            return result;
        }

        public Result<int> editarConfiguracion(int idPromocion, Core.Modelos.Promocion p)
        {
            Result<int> result = null;

            DbParameterDefinition[] dbParametros = {
                new DbParameterDefinition(DbType.String, "@idPromo", idPromocion),
                new DbParameterDefinition(DbType.String, "@clave", p.clave),
                new DbParameterDefinition(DbType.String, "@nombre", p.nombre),
                new DbParameterDefinition(DbType.DateTime, "@vigenciaInicio", p.vigenciaInicio),
                new DbParameterDefinition(DbType.DateTime, "@vigenciaFin", p.vigenciaFin),
                new DbParameterDefinition(DbType.Byte, "@visiblePV", p.visibleEnPV),
                new DbParameterDefinition(DbType.Byte, "@acumulable", p.acumulable),
                new DbParameterDefinition(DbType.Int32, "@limiteSucursal", p.limiteSucursal),
                new DbParameterDefinition(DbType.Byte, "@activo", p.activo),
                new DbParameterDefinition(DbType.Int32, "@idProveedor", p.idProveedor)
            };

            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spActualizaConfiguracionPromocion", dbParametros))
                    {
                        while (reader.Read())
                        {
                            int _idPromocion;
                            int ordIdPromocion = reader.GetOrdinal("idPromocion");
                            _idPromocion = reader.GetInt32(ordIdPromocion);
                            result = new Result<int>(_idPromocion, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Promocion: Editar configuracion", ex);
                result = new Result<int>(0, new Error(ex.Message, "Promocion"));
            }
            return result;
        }

        public Result<DataTable> filtrarPromocion(string clave, string nombre, int tipo, int estatus)
        {
            Result<DataTable> result;

            DbParameterDefinition[] dbParametros = {
                new DbParameterDefinition(DbType.String, "@clave", clave),
                new DbParameterDefinition(DbType.String, "@nombre", nombre),
                new DbParameterDefinition(DbType.Int32, "@tipo", tipo),
                new DbParameterDefinition(DbType.Int32, "@estatus", estatus)
            };

            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (DataTable dt = conn.ExecuteProcedureDataTable("spFiltraPromociones", dbParametros))
                    {
                        result = new Result<DataTable>(dt, null);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Promocion: Filtrar promocion", ex);
                result = new Result<DataTable>(null, new Error(ex.Message, "Promociones"));
            }
            return result;
        }

        public Result<DataTable> imagenPromocion(int id)
        {
            Result<DataTable> result;

            DbParameterDefinition[] dbParametros = {
                new DbParameterDefinition(DbType.String, "@id", id)
            };

            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (DataTable dt = conn.ExecuteProcedureDataTable("spImagenPromocion", dbParametros))
                    {
                        result = new Result<DataTable>(dt, null);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Promocion: Imagen Promocion", ex);
                result = new Result<DataTable>(null, new Error(ex.Message, "Promociones"));
            }
            return result;
        }

        public Result<int> editarFoto(int id, Core.Modelos.Promocion p)
        {
            Result<int> result = null;

            try
            {
                using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
                {
                    using (SqlCommand sqlCmd = new SqlCommand("spActualizaFoto", sqlConn))
                    {
                        sqlConn.Open();
                        sqlCmd.CommandType = CommandType.StoredProcedure;
                        sqlCmd.Parameters.AddWithValue("@idPromocion", id);
                        sqlCmd.Parameters.AddWithValue("@nombreImg", p.nombreImagen);
                        sqlCmd.Parameters.AddWithValue("@img", p.img);
                        SqlDataReader reader = sqlCmd.ExecuteReader();
                        while (reader.Read())
                        {
                            int _idPromocion;
                            int ordIdPromocion = reader.GetOrdinal("idPromocion");
                            _idPromocion = reader.GetInt32(ordIdPromocion);
                            result = new Result<int>(_idPromocion, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Promocion: Editar foto", ex);
                result = new Result<int>(0, new Error(ex.Message, "Promocion"));
            }
            return result;
        }

        public Result<List<int>> consultarIDsGaleriaPromocion()
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader dr = conn.ExecuteProcedureReader("spConsultarIDsGaleriaPromocion"))
                    {
                        List<int> lstIDs = new List<int>();
                        while (dr.Read())
                            lstIDs.Add(dr.GetInt32(dr.GetOrdinal("id_promocion")));
                        if (lstIDs.Count > 0)
                            return new Result<List<int>>(lstIDs, null);
                        else
                            return new Result<List<int>>(null, new Error(Errores.SIN_RESULTADOS, "consultarIDsGaleriaPromocion"));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Promocion: Consultar ids Galeria promocion", e);
                return new Result<List<int>>(null, new Error(e.Message, "consultarIDsGaleriaPromocion"));
            }
        }

        public Result<List<Core.Modelos.Promocion>> consultaListaPromocionesActivas(int idSucursal)
        {
            Result<List<Core.Modelos.Promocion>> result = null;

            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader dr = conn.ExecuteProcedureReader("spConsultaListaPromocionesActivas",
                        new DbParameterDefinition(DbType.Int32, "@idSucursal", idSucursal)))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, "");
                        List<Core.Modelos.Promocion> lstProm = new List<Core.Modelos.Promocion>();

                        while (dr.Read())
                        {
                            int idPromocion = (int)dr.GetValue(dr.GetOrdinal("id_promocion"));
                            String clave = (String)dr.GetValue(dr.GetOrdinal("clave"));
                            int idPromocionTipo = (int)dr.GetValue(dr.GetOrdinal("id_promocion_tipo"));
                            int idPromocionCondicion = (int)dr.GetValue(dr.GetOrdinal("id_promocion_condicion"));
                            int idPromocionAplicacion = (int)dr.GetValue(dr.GetOrdinal("id_promocion_aplicacion"));
                            int promosXVenta = (int)dr.GetValue(dr.GetOrdinal("promos_por_venta"));
                            bool acumulable = Convert.ToBoolean(dr.GetByte(dr.GetOrdinal("acumulable")));
                            int limiteSucursal = (int)dr.GetValue(dr.GetOrdinal("limite_sucursal"));
                            int idProveedor = (int)dr.GetValue(dr.GetOrdinal("id_proveedor"));
                            int promosVendidas = (int)dr.GetValue(dr.GetOrdinal("promosVendidas"));
                            decimal cantidad = (decimal)dr.GetValue(dr.GetOrdinal("cantidad"));
                            DateTime fecha = (DateTime)dr.GetValue(dr.GetOrdinal("vigencia_inicio"));
                            DateTime fechaFin = (DateTime)dr.GetValue(dr.GetOrdinal("vigencia_fin"));
                            int limite = (int)dr.GetValue(dr.GetOrdinal("limite"));

                            Core.Modelos.Promocion p = new Core.Modelos.Promocion(idPromocion, clave, idPromocionTipo,
                                idPromocionCondicion, idPromocionAplicacion, promosXVenta, acumulable, limiteSucursal, idProveedor,
                                promosVendidas, cantidad,fecha,fechaFin,limite);
                            lstProm.Add(p);
                            error = null;
                        }
                        result = new Result<List<Core.Modelos.Promocion>>(lstProm, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Promocion: Consulta promociones activas", ex);
                result = new Result<List<Core.Modelos.Promocion>>(null, new Error(ex.Message, "Promoción Compra"));
            }
            return result;
        }

        public Result<List<PromocionCompra>> consultaListaPromocionesCompraActivas(int idSucursal)
        {
            Result<List<PromocionCompra>> result = null;

            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaListaPromocionesCompraActivas",
                        new DbParameterDefinition(DbType.Int32, "@idSucursal", idSucursal)))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, "");
                        int _idPromocion;
                        string _clave;
                        decimal _cantidad;
                        int _idUnidadCantidad;
                        bool _esMayoreo;

                        int ordIdPromocion = reader.GetOrdinal("id_promocion");
                        int ordClave = reader.GetOrdinal("clave");
                        int ordCantidad = reader.GetOrdinal("cantidad");
                        int ordIdUnidadCantidad = reader.GetOrdinal("id_unidad_medida");
                        int ordEsMayoreo = reader.GetOrdinal("es_mayoreo");

                        List<PromocionCompra> lstProm = new List<PromocionCompra>();
                        while (reader.Read())
                        {
                            PromocionCompra pc;
                            _idPromocion = reader.GetInt32(ordIdPromocion);
                            _clave = reader.GetString(ordClave);
                            _cantidad = reader.GetValue(ordCantidad) is DBNull ? 0 : reader.GetDecimal(ordCantidad);
                            _idUnidadCantidad = reader.GetInt32(ordIdUnidadCantidad);
                            _esMayoreo = reader.GetInt32(ordEsMayoreo) == 1;
                            pc = new PromocionCompra(_idPromocion, _clave, _cantidad, _idUnidadCantidad, _esMayoreo);
                            error = null;
                            lstProm.Add(pc);
                        }
                        result = new Result<List<PromocionCompra>>(lstProm, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Promocion: Consulta promociones compra activas", ex);
                result = new Result<List<PromocionCompra>>(null, new Error(ex.Message, "Promoción Compra"));
            }
            return result;
        }

        public Result<List<PromocionCompra>> consultaListaPromocionesRegaloActivas(int idSucursal)
        {
            Result<List<PromocionCompra>> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaListaPromocionesRegaloActivas",
                        new DbParameterDefinition(DbType.Int32, "@idSucursal", idSucursal)))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, "");
                        int _idPromocion;
                        int _idArticulo;
                        string _clave;
                        decimal _cantidad;
                        int _idUnidadCantidad;
                        string _sUnidad;
                        string _descripcion;
                        bool _activo;

                        int ordIdPromocion = reader.GetOrdinal("id_promocion");
                        int ordIdArticulo = reader.GetOrdinal("id_articulo");
                        int ordClave = reader.GetOrdinal("clave");
                        int ordCantidad = reader.GetOrdinal("cantidad");
                        int ordIdUnidadCantidad = reader.GetOrdinal("id_unidad_medida");
                        int ordSUnidad = reader.GetOrdinal("sUnidad");
                        int ordDescripcion = reader.GetOrdinal("desc_super");
                        int ordActivo = reader.GetOrdinal("activo");

                        List<PromocionCompra> lstProm = new List<PromocionCompra>();
                        while (reader.Read())
                        {
                            PromocionCompra pc;
                            _idPromocion = reader.GetInt32(ordIdPromocion);
                            _idArticulo = reader.GetInt32(ordIdArticulo);
                            _clave = reader.GetString(ordClave);
                            _cantidad = reader.GetDecimal(ordCantidad);
                            _idUnidadCantidad = reader.GetInt32(ordIdUnidadCantidad);
                            _sUnidad = reader.GetString(ordSUnidad);
                            _descripcion = reader.GetString(ordDescripcion);
                            _activo = reader.GetByte(ordActivo) == 1;
                            pc = new PromocionCompra(_idPromocion, _clave, _cantidad, _idUnidadCantidad, _sUnidad, _idArticulo, _descripcion, _activo);
                            error = null;
                            lstProm.Add(pc);
                        }
                        result = new Result<List<PromocionCompra>>(lstProm, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Promocion: Consulta promocion regalo activas", ex);
                result = new Result<List<PromocionCompra>>(null, new Error(ex.Message, "Promoción Compra"));
            }
            return result;
        }

        public Result<List<PromocionVenta>> consultaPromocionVentaPorMovimiento(int idMovimiento)
        {
            Result<List<PromocionVenta>> result = null;

            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaPromocionVentaPorMovimiento",
                        new DbParameterDefinition(DbType.String, "@ticket", idMovimiento)))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, "consultaPromocionVentaPorMovimiento");
                        int _idPromocionVenta;
                        int _idPromocion;
                        int _idTicket;
                        int _idArticuloRegalo;
                        decimal _montoCantidad;
                        DateTime _fechaRegistro;
                        int _aplicadas;

                        int ordIdPromocionVenta = reader.GetOrdinal("id_promocion_venta");
                        int ordIdPromocion = reader.GetOrdinal("id_promocion");
                        int ordIdTicket = reader.GetOrdinal("id_ticket");
                        int ordIdArticuloRegalo = reader.GetOrdinal("id_articulo_regalo");
                        int ordMontoCantidad = reader.GetOrdinal("monto_cantidad");
                        int ordFechaRegistro = reader.GetOrdinal("fecha_registro");
                        int ordAplicadas = reader.GetOrdinal("aplicadas");

                        List<PromocionVenta> lstPromV = new List<PromocionVenta>();
                        while (reader.Read())
                        {
                            PromocionVenta pv;
                            _idPromocionVenta = reader.GetInt32(ordIdPromocionVenta);
                            _idPromocion = reader.GetInt32(ordIdPromocion);
                            _idTicket = reader.GetInt32(ordIdTicket);
                            _idArticuloRegalo = reader.GetInt32(ordIdArticuloRegalo);
                            _montoCantidad = reader.GetDecimal(ordMontoCantidad);
                            _fechaRegistro = reader.GetDateTime(ordFechaRegistro);
                            _aplicadas = reader.GetInt32(ordAplicadas);
                            pv = new PromocionVenta(_idPromocionVenta, _idPromocion, _idTicket, _idArticuloRegalo, _montoCantidad, _fechaRegistro, _aplicadas);
                            lstPromV.Add(pv);
                            error = null;
                        }
                        result = new Result<List<PromocionVenta>>(lstPromV, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Promocion: Consulta promocion venta", ex);
                result = new Result<List<PromocionVenta>>(null, new Error(ex.Message, "consultaPromocionVentaPorMovimiento"));
            }
            return result;
        }

        public Result<bool> actualizarPromocionAplicadas(List<PromocionVenta> lstPV)
        {
            DataTable tablaPV = CollectionHelper.ConvertTo<PromocionVenta>(lstPV);
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
                {
                    using (SqlCommand sqlCmd = new SqlCommand("spActualizarPromocionAplicadas", sqlConn))
                    {
                        sqlConn.Open();
                        sqlCmd.CommandType = CommandType.StoredProcedure;
                        sqlCmd.Parameters.AddWithValue("@tablaPV", tablaPV);
                        int filasFectadas = sqlCmd.ExecuteNonQuery();

                        if (filasFectadas > 0)
                        {
                            return new Result<bool>(true, null);
                        }
                        else
                        {
                            return new Result<bool>(false, new Error(Errores.SIN_ACTUALIZAR, "actualizarPromocionAplicadas"));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                return new Result<bool>(false, new Error(e.Message, "actualizarPromocionAplicadas"));
            }
        }

        public Result<int> consultarPromocionesAplicadas(int idPromocion)
        {
            Result<int> result;

            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader dr = conn.ExecuteProcedureReader("spConsultarPromocionesAplicadas",
                        new DbParameterDefinition(DbType.Int32, "@idPromocion", idPromocion)))
                    {
                        if (dr.Read())
                        {
                            int promosAplicadas = dr.GetInt32(dr.GetOrdinal("promociones_aplicadas"));
                            result = new Result<int>(promosAplicadas, null);
                        }
                        else
                        {
                            result = new Result<int>(0, new Error(Errores.SIN_CONSULTA, "consultarPromocionesAplicadas"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Promoción: Consultar Promociones Aplicadas", ex);
                result = new Result<int>(0, new Error(ex.Message, "consultarPromocionesAplicadas"));
            }
            return result;
        }
    }
}