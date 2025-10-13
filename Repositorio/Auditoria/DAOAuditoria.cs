using Core;
using Core.Auxiliares;
using Core.Interfaces.Auditoria;
using Core.Interfaces.Logger;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using Core.Extensiones;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Repositorio.Auditoria
{
    public class DAOAuditoria : IAuditoria
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<List<ProductoAuditoria>> consultaListaArticulos(int tipo, String clave, int Almacen)
        {
            Result<List<ProductoAuditoria>> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaArticuloAuditoria", 
                        new DbParameterDefinition(DbType.Int16, "@idTipo", tipo),
                        new DbParameterDefinition(DbType.String, "@clave", clave),
                         new DbParameterDefinition(DbType.String, "@almacen", Almacen)))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, "");
                        string _clave;
                        int _idProducto;
                        string _descripcion;
                        string _familia;
						string _linea;
						string _subfamilia;
                        bool _vendesn; 

                        int ordClave = reader.GetOrdinal("clave");
                        int ordIdProducto = reader.GetOrdinal("idProducto");
                        int ordDescripcion = reader.GetOrdinal("descripcion");
                        int ordFamilia= reader.GetOrdinal("familia");
						int ordLinea = reader.GetOrdinal("linea");
						int ordSubFamilia = reader.GetOrdinal("subfamilia");
                        int ordVendesn = reader.GetOrdinal("vendesn");

                        List<ProductoAuditoria> lstProm = new List<ProductoAuditoria>();
                        while (reader.Read())
                        {
                            ProductoAuditoria pc;
                            _clave = reader.GetString(ordClave);
                            _idProducto = reader.GetInt32(ordIdProducto);
                            _descripcion = reader.GetString(ordDescripcion);
                            _familia = reader.GetString(ordFamilia);
							_linea = reader.GetString(ordLinea);
							_subfamilia = reader.GetString(ordSubFamilia);
                            _vendesn = Convert.ToBoolean(reader.GetByte(ordVendesn));
							pc = new ProductoAuditoria(0, _idProducto, _clave, _descripcion, _familia, _linea, _subfamilia, _vendesn);
							error = null;
                            lstProm.Add(pc);
                        }
                        result = new Result<List<ProductoAuditoria>>(lstProm, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Auditoria: cargar lista de producto", ex);
                result = new Result<List<ProductoAuditoria>>(null, new Error(ex.Message, "Producto Auditoría"));
            }
            return result;
        }
        public Result<List<Core.Modelos.Auditoria>> consultaListaAuditoriPendiente(int idSucursal)
        {
            Result<List<Core.Modelos.Auditoria>> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaAuditoriasPendiente",
                        new DbParameterDefinition(DbType.Int16, "@idSucursal", idSucursal)))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, "");
                        int _idAuditoria;
                        string _nombre;
                        string _claveSincronizacion;
                        //string _almacen;
                        DateTime _fechaInicio;
                        //String _PInicio;
                        int _totalArticulos;

                        int ordIdAuditoria = reader.GetOrdinal("idAuditoria");
                        int ordNombre = reader.GetOrdinal("nombre");
                        int claveSincronizacion = reader.GetOrdinal("clave_sincronizacion");
                        //int ordAlmacen = reader.GetOrdinal("almacen");
                        int ordFInicio = reader.GetOrdinal("fInicio");
                        //int ordPInicio = reader.GetOrdinal("PInicio");
                        int ordTotalArticulos = reader.GetOrdinal("totalArticulos");

                        List<Core.Modelos.Auditoria> lstProm = new List<Core.Modelos.Auditoria>();
                        while (reader.Read())
                        {
                            Core.Modelos.Auditoria pc;
                            _idAuditoria = reader.GetInt32(ordIdAuditoria);
							_nombre = reader.GetString(ordNombre);
							_claveSincronizacion = reader.GetString(claveSincronizacion);
                            //_almacen = reader.GetString(ordAlmacen);
                            _fechaInicio = reader.GetDateTime(ordFInicio);
                            //_PInicio = reader.GetString(ordPInicio);
                            _totalArticulos = reader.GetInt32(ordTotalArticulos);
                            pc = new Core.Modelos.Auditoria(_idAuditoria, _nombre, _fechaInicio, _totalArticulos, _claveSincronizacion);
                            error = null;
                            lstProm.Add(pc);
                        }
                        result = new Result<List<Core.Modelos.Auditoria>>(lstProm, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Auditoria: cargar lista de auditorias pendientes", ex);
                result = new Result<List<Core.Modelos.Auditoria>>(null, new Error(ex.Message, "Auditoría Pendiente"));
            }
            return result;
        }
		public Result<bool> auditandoFamilia(string claveFamilia, int idAlmacen)
		{
			Result<bool> result = null;
			try
			{
				using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
				{
					using (IDataReader reader = conn.ExecuteProcedureReader("spAuditoriaFamilia",
						new DbParameterDefinition(DbType.String, "@claveFamilia", claveFamilia),
						new DbParameterDefinition(DbType.Int16, "@idAlmacen", idAlmacen)))
					{
						result = new Result<bool>(false, null);
						while (reader.Read())
						{
							result = new Result<bool>(true, null);
						}

					}
				}
			}
			catch (Exception ex)
			{
				iLogger.LogException("Auditoria: valida si ya se audita familia", ex);
				result = new Result<bool>(true, new Error(ex.Message, "Auditando Familia"));
			}
			return result;
		}

		public Result<bool> AsignarClaveSincronizacion(string claveSincronizacion, int idAuditoria)
		{
			Result<bool> result;
			try
			{
				using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
				{
					int filasAfectadas = conn.ExecuteProcedureNonQuery("spClaveDeAuditoria",
						new DbParameterDefinition(DbType.Int32, "@idAuditoria", idAuditoria),
						new DbParameterDefinition(DbType.String, "@claveSincronizacion", claveSincronizacion));
					if (filasAfectadas > 0)
						result = new Result<bool>(true, null);
					else
						result = new Result<bool>(false, new Error("No se pudo guardar la clave de sincronizacion", "spClaveDeAuditoria"));
				}
			}
			catch (Exception ex)
			{
				iLogger.LogException("Auditoría: AsignarClaveSincronizacion", ex);
				result = new Result<bool>(false, new Error(ex.Message, "spClaveDeAuditoria"));
			}
			return result;
		}

		public Result<List<Core.Modelos.Auditoria>> consultarPorAlmacenAutorizar()
        {
            Result<List<Core.Modelos.Auditoria>> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaAuditoriasAutorizar"))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, "");
                        int _idAuditoria;
                        string _nombre;

                        int ordIdAuditoria = reader.GetOrdinal("idAuditoria");
                        int ordNombre = reader.GetOrdinal("nombre");

                        List<Core.Modelos.Auditoria> lstProm = new List<Core.Modelos.Auditoria>();
                        while (reader.Read())
                        {
                            Core.Modelos.Auditoria pc;
                            _idAuditoria = reader.GetInt32(ordIdAuditoria);
                            _nombre = reader.GetString(ordNombre);
                            pc = new Core.Modelos.Auditoria(_idAuditoria, _nombre);
                            error = null;
                            lstProm.Add(pc);
                        }
                        result = new Result<List<Core.Modelos.Auditoria>>(lstProm, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Auditoria: cargar lista de auditorias pendientes", ex);
                result = new Result<List<Core.Modelos.Auditoria>>(null, new Error(ex.Message, "Auditoría Pendiente"));
            }
            return result;
        }
        public Result<Core.Modelos.Auditoria> consultarPorID(int id)
        {
            Result<Core.Modelos.Auditoria> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaAuditoriaPorID",
                        new DbParameterDefinition(DbType.Int16, "@id", id)))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, "");
                        int _idAuditoria;
                        string _nombre;
                        string _clave;
                        string _almacen;
                        DateTime _fechaInicio;
                        int _cantidadArticulos;

                        int ordIdAuditoria = reader.GetOrdinal("idAuditoria");
						int ordClave = reader.GetOrdinal("clave_sincronizacion");
						int ordNombre = reader.GetOrdinal("nombre");
                        int ordAlmacen = reader.GetOrdinal("almacen");
                        int ordFInicio = reader.GetOrdinal("fecha_inicio");
                        int ordCArticulos = reader.GetOrdinal("articulos");

                        Core.Modelos.Auditoria pc = null;
                        while (reader.Read())
                        {
                            _idAuditoria = reader.GetInt32(ordIdAuditoria);
							_clave = reader.GetString(ordClave);
							_nombre = reader.GetString(ordNombre);
                            _almacen = reader.GetString(ordAlmacen);
                            _fechaInicio = reader.GetDateTime(ordFInicio);
                            _cantidadArticulos = reader.GetInt32(ordCArticulos);
                            pc = new Core.Modelos.Auditoria(_idAuditoria, _nombre, _fechaInicio, _cantidadArticulos, _clave);
                            error = null;
                        }
                        result = new Result<Core.Modelos.Auditoria>(pc, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Auditoria: cargar lista de auditorias pendientes", ex);
                result = new Result<Core.Modelos.Auditoria>(null, new Error(ex.Message, "Auditoría Pendiente"));
            }
            return result;
        }
        public Result<List<AuditoriaDetalle>> consultarPorIDAuditoria(int id)
        {
            Result<List<AuditoriaDetalle>> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaAuditoriaDetalle",
                        new DbParameterDefinition(DbType.Int16, "@id", id)))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, "");
                        int _idAuditoria;
                        int _idAlmacen;
                        int _idAuditoriaDetalle ;
                         int _id_Articulo;
                         String _articulo;
                         String _Carticulo;
                         Decimal _ex_total_inicio;
                         Decimal _ex_actual_conteo;
                         Decimal _ex_apartado_conteo;
                         Decimal _ex_venta_conteo;
                         Decimal _ex_total_conteo;
                         Decimal _ex_auditoria;
                         Decimal _diferencia;
                         String _unidad_medida;
						Decimal _relacion_venta;
	                    Decimal _costo_promedio;
	                    String _clave_familia;

                         int ordIdAuditoria = reader.GetOrdinal("id_auditoria");
						int ordIdAlmacen = reader.GetOrdinal("id_almacen");
						int ordidAuditoriaDetalle = reader.GetOrdinal("id_auditoria_detalle");
                         int ordid_Articulo = reader.GetOrdinal("id_articulo");
                         int ordArticulo = reader.GetOrdinal("descripcion");                   
                         int ordCArticulo = reader.GetOrdinal("clave");
                         int ordex_total_inicio = reader.GetOrdinal("ex_total_inicio");
                         int ordex_actual_conteo = reader.GetOrdinal("ex_actual_conteo");
                         int ordex_apartado_conteo = reader.GetOrdinal("ex_apartado_conteo");
                         int ordex_venta_conteo = reader.GetOrdinal("ex_venta_conteo");
                         int ordex_total_conteo = reader.GetOrdinal("ex_total_conteo");
                         int ordex_auditoria = reader.GetOrdinal("ex_auditoria");
                         int orddiferencia = reader.GetOrdinal("diferencia");
						int ordUnidad = reader.GetOrdinal("unidadMedida");
						int ordRelacionVenta = reader.GetOrdinal("relacion_venta");
						int ordCostoPromedio = reader.GetOrdinal("costo_promedio");
						int ordClaveFamilia = reader.GetOrdinal("clave_familia");



						List<AuditoriaDetalle> lstProm = new List<AuditoriaDetalle>();
                        while (reader.Read())
                        {
                            AuditoriaDetalle pc;
                            _Carticulo = reader.GetString(ordCArticulo);
                            _articulo = reader.GetString(ordArticulo);
                            _idAuditoria = reader.GetInt32(ordIdAuditoria);
                            _idAlmacen = reader.GetInt32(ordIdAlmacen);
                            _idAuditoriaDetalle = reader.GetInt32(ordidAuditoriaDetalle);
                            _id_Articulo = reader.GetInt32(ordid_Articulo);
                            _ex_total_inicio = reader.GetDecimal(ordex_total_inicio);
                            _ex_actual_conteo = reader.GetDecimal(ordex_actual_conteo);
                            _ex_apartado_conteo = reader.GetDecimal(ordex_apartado_conteo);
                            _ex_venta_conteo = reader.GetDecimal(ordex_venta_conteo);
                            _ex_total_conteo = reader.GetDecimal(ordex_total_conteo);
                            _ex_auditoria = reader.GetDecimal(ordex_auditoria);
                            _diferencia = reader.GetDecimal(orddiferencia);
							_unidad_medida = reader.GetString(ordUnidad);
							_relacion_venta = reader.GetDecimal(ordRelacionVenta);
							_costo_promedio = reader.GetDecimal(ordCostoPromedio);
							_clave_familia = reader.GetString(ordClaveFamilia);
							pc = new AuditoriaDetalle(_idAuditoria, _idAlmacen, _idAuditoriaDetalle, _id_Articulo, _ex_total_inicio, _ex_actual_conteo, _ex_apartado_conteo, _ex_venta_conteo, _ex_total_conteo, _ex_auditoria, _diferencia, _articulo, _Carticulo, _unidad_medida, _relacion_venta, _costo_promedio, _clave_familia);
                            error = null;
                            lstProm.Add(pc);
                        }
                        result = new Result<List<AuditoriaDetalle>>(lstProm, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Auditoria: cargar lista de auditorias pendientes", ex);
                result = new Result<List<AuditoriaDetalle>>(null, new Error(ex.Message, "Auditoría Pendiente"));
            }
            return result;
        }
        public Result<AuditoriaRegistrada> guardarInicio(Core.Modelos.Auditoria auditoria, List<ListArticulosPorAuditar> listaIdArticulos)
        {
            Result<AuditoriaRegistrada> result = null;
            DataTable tablaIDs = CollectionHelper.ConvertTo<ListArticulosPorAuditar>(listaIdArticulos);
			AuditoriaRegistrada auditoriaRegistrada = new AuditoriaRegistrada();
			List<AuditoriaRegistrada.Articulo> listArticulos = new List<AuditoriaRegistrada.Articulo>();


			//List<ListaIDs> lstAlmacenes = new List<ListaIDs>();
			//foreach (long dr in auditoria.almacenes)
			//{
			//	lstAlmacenes.Add(new ListaIDs((int)dr));
			//}

			//DataTable almacenes = CollectionHelper.ConvertTo<ListaIDs>(lstAlmacenes);

			try
            {
                using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
                {
                    using (SqlCommand sqlCmd = new SqlCommand("spGuardarAuditoriaInicio", sqlConn))
                    {
                        sqlConn.Open(); 
                        sqlCmd.CommandType = CommandType.StoredProcedure;
                        sqlCmd.Parameters.AddWithValue("@nombre", auditoria.nombre);
                        sqlCmd.Parameters.AddWithValue("@idAuditoriaTipo", auditoria.idAuditoriaTipo);
                        sqlCmd.Parameters.AddWithValue("@idAutorizoInicio", auditoria.idAutorizoInicio);
                        sqlCmd.Parameters.AddWithValue("@ListaArticuloAuditar", tablaIDs);
                        using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
                        {
	                        if (sqlDR.HasRows)
	                        {
								while (sqlDR.Read())
								{
									auditoriaRegistrada.Id = sqlDR.GetInt32(sqlDR.GetOrdinal("id_auditoria"));
									AuditoriaRegistrada.Articulo articulo = new AuditoriaRegistrada.Articulo();
									articulo.Almacen = sqlDR.GetInt32(sqlDR.GetOrdinal("almacen"));
									articulo.Id = sqlDR.GetInt32(sqlDR.GetOrdinal("articulo"));
									decimal de = sqlDR.GetDecimal(sqlDR.GetOrdinal("existencia"));
									articulo.Existencia = de;
									listArticulos.Add(articulo);
								}
		                        auditoriaRegistrada.Articulos = listArticulos;
								result = new Result<AuditoriaRegistrada>(auditoriaRegistrada, null);
							}
                            
                            else
                                result = new Result<AuditoriaRegistrada>(auditoriaRegistrada, new Error(Errores.SIN_GUARDAR, "spGuardarAuditoriaInicio"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Auditoria: guardar inicio", ex);
                result = new Result<AuditoriaRegistrada>(auditoriaRegistrada, new Error(ex.Message, "spGuardarAuditoriaInicio"));
            }
            return result;
        }
        public Result<bool> guardarAplicada(int idAuditoria)
        {
            Result<bool> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    int filasAfectadas = conn.ExecuteProcedureNonQuery("spGuardarAuditoriaAplicada",
                        new DbParameterDefinition(DbType.Int32, "@idAuditoria", idAuditoria));
                    if (filasAfectadas > 0)
                        result = new Result<bool>(true, null);
                    else
                        result = new Result<bool>(false, new Error(Errores.SIN_GUARDAR, "spGuardarAuditoriaAplicada"));
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Auditoría: guardar aplicada", ex);
                result = new Result<bool>(false, new Error(ex.Message, "spGuardarAuditoriaAplicada"));
            }
            return result;
        }

        public Result<Tuple<List<ArticuloNoAgregadoConteoAuditoria>,int>> validarArticulosConteoAuditoria(int idAuditoria, List<ConteoAuditoria> listaConteo)
        {
            Result<Tuple<List<ArticuloNoAgregadoConteoAuditoria>, int>> result = null;
            DataTable conteo = CollectionHelper.ConvertTo<ConteoAuditoria>(listaConteo);
            List<ArticuloNoAgregadoConteoAuditoria> articulosNoAgregados = new List<ArticuloNoAgregadoConteoAuditoria>();
            ArticuloNoAgregadoConteoAuditoria articuloNoAgregado = null;
            int totalArticulosAuditoria = 0;
            bool primero = true;
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
                {
                    using (SqlCommand sqlCmd = new SqlCommand("spValidarArticulosConteoAuditoria", sqlConn))
                    {
                        sqlConn.Open();
                        sqlCmd.CommandType = CommandType.StoredProcedure;
                        sqlCmd.Parameters.AddWithValue("@idAuditoria", idAuditoria);
                        sqlCmd.Parameters.AddWithValue("@conteo", conteo);
                        using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
                        {
                            while(sqlDR.Read()){
                                if (readerContieneLaColumna(sqlDR, "codigo"))
                                {
                                    if (primero) {
                                        totalArticulosAuditoria = sqlDR.GetInt32(sqlDR.GetOrdinal("noElementosEnAuditoria"));
                                        primero = false;
                                    }
                                    articuloNoAgregado = new ArticuloNoAgregadoConteoAuditoria(
                                            sqlDR.GetString(sqlDR.GetOrdinal("codigo")),
                                            sqlDR.GetInt32(sqlDR.GetOrdinal("motivo"))
                                        );
                                    articulosNoAgregados.Add(articuloNoAgregado);
                                }else{
                                    totalArticulosAuditoria = sqlDR.GetInt32(sqlDR.GetOrdinal("noElementosEnAuditoria"));
                                }
                            }

                            result = new Result<Tuple<List<ArticuloNoAgregadoConteoAuditoria>, int>>(new Tuple<List<ArticuloNoAgregadoConteoAuditoria>, int>(articulosNoAgregados, totalArticulosAuditoria), null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Auditoria: guardar conteo", ex);
                result = new Result<Tuple<List<ArticuloNoAgregadoConteoAuditoria>, int>>(null, new Error(ex.Message, "spGuardaConteoAuditoria"));
            }
            return result;
        }

        public Result<bool> guardarConteoAuditoria(string claveSincronizacion,int idAuditoria, int idUsuario, List<ConteoAuditoria> listaConteo) {
            Result<bool> result = null;
            DataTable conteo = CollectionHelper.ConvertTo<ConteoAuditoria>(listaConteo);
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
                {
                    using (SqlCommand sqlCmd = new SqlCommand("spGuardaConteoAuditoria", sqlConn))
                    {
                        sqlConn.Open();
                        sqlCmd.CommandType = CommandType.StoredProcedure;
                        sqlCmd.Parameters.AddWithValue("@claveSincronizacion", claveSincronizacion);
                        sqlCmd.Parameters.AddWithValue("@idAuditoria", idAuditoria);
                        sqlCmd.Parameters.AddWithValue("@idUsuario", idUsuario);
                        sqlCmd.Parameters.AddWithValue("@conteo", conteo);
                        using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
                        {
                            result = new Result<bool>(true, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Auditoria: guardar conteo", ex);
                result = new Result<bool>(false, new Error(ex.Message, "spGuardaConteoAuditoria"));
            }
            return result;
        }

        private bool readerContieneLaColumna(SqlDataReader dr, string columnName)
        {
            for (int i = 0; i < dr.FieldCount; i++)
            {
                if (dr.GetName(i).Equals(columnName, StringComparison.InvariantCultureIgnoreCase))
                    return true;
            }
            return false;
        }

        public Result<bool> actualizarExistenciaAuditoria(List<ListaIDsCantidadAuditoria> lstIDAudDetCant, List<ListaIDsCantidadAuditoria> lstIDAudDetDif)
        {
            Result<bool> result = null;
            DataTable existenciasAuditoria = CollectionHelper.ConvertTo<ListaIDsCantidadAuditoria>(lstIDAudDetCant);
            DataTable diferenciasAuditoria = CollectionHelper.ConvertTo<ListaIDsCantidadAuditoria>(lstIDAudDetDif);
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
                {
                    using (SqlCommand sqlCmd = new SqlCommand("spActualizarExistenciasAuditoria", sqlConn))
                    {
                        sqlConn.Open();
                        sqlCmd.CommandType = CommandType.StoredProcedure;
                        sqlCmd.Parameters.AddWithValue("@existenciasAuditoria", existenciasAuditoria);
                        sqlCmd.Parameters.AddWithValue("@diferenciasAuditoria", diferenciasAuditoria);
                        int filasAfectadas = sqlCmd.ExecuteNonQuery();
                        if (filasAfectadas > 0)
                            result = new Result<bool>(true, null);
                        else
                            result = new Result<bool>(false, new Error(Errores.SIN_ACTUALIZAR, "actualizarExistenciaAuditoria"));
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Auditoria: actualizar existencia auditoría", ex);
                result = new Result<bool>(false, new Error(ex.Message, "spActualizarExistenciasAuditoria"));
            }
            return result;
        }
    }
}
