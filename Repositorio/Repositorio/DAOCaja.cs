using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Modelos;
using Core.Interfaces.Repositorio;
using System.Data;
using Repositorio.Extensions.DatabaseExtensions;
using Core.Auxiliares;
using System.Data.SqlClient;
using Core.Interfaces.Logger;

namespace Repositorio.Repositorio
{
    public class DAOCaja : ICajaRepositorio
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<Caja> consultarPorNoCaja(int noCaja, int idSucursal)
        {
            Result<Caja> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.Int32, "@noCaja", noCaja),
                                                       new DbParameterDefinition(DbType.Int32, "@idSucursal", idSucursal)
                                                   };
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaCajaPorNoCaja", dbParametros))
                    {
                        result = null;
                        int filas = 0;
                        while (reader.Read())
                        {
                            Caja caja = obtenerCajaDelReader(reader);
                            result = new Result<Caja>(caja, null);
                            filas++;
                        }
                        if (filas < 1)
                            result = new Result<Caja>(null, new Error(Errores.SIN_RESULTADOS, "Caja"));
                        else if (filas > 1)
                            result = new Result<Caja>(null, new Error(Errores.CAJA_REPETIDA, "Caja"));
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("CAja: Consulta por numero de caja", ex);
                result = new Result<Caja>(null, new Error(ex.Message, "Caja"));
            }
            return result;
        }
        public Result<Caja> consultarPorNombre(string nombre, int sucursal)
        {
            Result<Caja> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaCajaPorNombre", new DbParameterDefinition(DbType.String, "@nombre", nombre), new DbParameterDefinition(DbType.String, "@sucursal", sucursal)))
                    {
                        if (reader.Read())
                        {
                            Caja caja = obtenerCajaDelReader(reader);
                            result = new Result<Caja>(caja, null);
                        }
                        else
                        {
                            result = new Result<Caja>(null, new Error(Errores.SIN_RESULTADOS, "Caja"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("CAja: Consulta por nombre", ex);
                result = new Result<Caja>(null, new Error(ex.Message, "Caja"));
            }
            return result;
        }
        public Result<Caja> consultarPorId(int id)
        {
            Result<Caja> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaCajaPorId", new DbParameterDefinition(DbType.Int32, "@idCaja", id)))
                    {
                        if (reader.Read())
                        {
                            Caja caja = obtenerCajaDelReader(reader);
                            result = new Result<Caja>(caja, null);
                        }
                        else
                        {
                            result = new Result<Caja>(null, new Error(Errores.SIN_RESULTADOS, "Caja"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("CAja: Consulta por id", ex);
                result = new Result<Caja>(null, new Error(ex.Message, "Caja"));
            }
            return result;
        }
        /// <summary>
        /// Obtener lista de cajas que perteneces a una sucursal.
        /// </summary>
        /// <param name="idSucursal"></param>
        /// <returns>Lista de cajas</returns>
        public Result<List<Caja>> consultarPorSucursal(int idSucursal)
        {
            Result<List<Caja>> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader dr = conn.ExecuteProcedureReader("spConsultarCajasPorSucursal",
                        new DbParameterDefinition(DbType.Int32, "@idSucursal", idSucursal)))
                    {
                        List<Caja> lstCajas = new List<Caja>();
                        while (dr.Read())
                        {
                            int idCaja =dr.GetInt32(dr.GetOrdinal("id_caja"));
                            string nombre = dr.GetString(dr.GetOrdinal("nombre"));
                            Caja caja = new Caja(idCaja, nombre);
                            lstCajas.Add(caja);
                        }
                        if (lstCajas.Count > 0)
                            result = new Result<List<Caja>>(lstCajas, null);
                        else
                            result = new Result<List<Caja>>(null, new Error(Errores.SIN_RESULTADOS, "ConsultarCajasPorSucursal"));
                    }
                }
            }
            catch (Exception e)
            {
                result = new Result<List<Caja>>(null, new Error(e.Message, "ConsultarCajasPorSucursal"));
            }
            return result;
        }
        public Result<List<Caja>> consultarCatalogoCompleto()
        {
            Result<List<Caja>> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaConsultarCatalogoCaja"))
                    {
                        List<Caja> lstCajas = new List<Caja>();
                        while (reader.Read())
                        {
                            Caja caja = obtenerCajaDelReader(reader);
                            lstCajas.Add(caja);
                        }
                        result = new Result<List<Caja>>(lstCajas, null);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("CAja: Catalogo completo", ex);
                result = new Result<List<Caja>>(null, new Error(ex.Message, "Caja"));
            }
            return result;
        }
        public Result<int> guardar(Caja caja)
        {
            Result<int> result = null;
            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.Int32, "@idTipoCaja", caja.idTipoCaja),
                                                       new DbParameterDefinition(DbType.Int32, "@idSuc", caja.idSucursal),
                                                       new DbParameterDefinition(DbType.Int32, "@idAlmacen", caja.idAlmacen),
                                                       new DbParameterDefinition(DbType.Int32, "@noCaja", caja.noCaja),
                                                       new DbParameterDefinition(DbType.String, "@nombre", caja.nombre),
                                                       new DbParameterDefinition(DbType.Byte, "@enUsoPV", caja.enUsoPV)
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spGuardaCaja", dbParametros))
                    {
                        if (reader.Read())
                        {
                            int _idCaja;
                            int ordIdCaja = reader.GetOrdinal("id_caja");
                            _idCaja = reader.GetInt32(ordIdCaja);
                            result = new Result<int>(_idCaja, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Caja: Guardar", ex);
                result = new Result<int>(0, new Error(ex.Message, "Caja"));
            }
            return result;
        }
        public Result<int> actualizar(Caja caja)
        {
            Result<int> result = null;
            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.Int32, "@idAlmacen", caja.idAlmacen),
                                                       new DbParameterDefinition(DbType.String, "@nombre", caja.nombre),
                                                       new DbParameterDefinition(DbType.Int32, "@noCaja", caja.noCaja),
                                                       new DbParameterDefinition(DbType.Byte, "@enUsoPV", caja.enUsoPV),
                                                       new DbParameterDefinition(DbType.Byte, "@activo", caja.activo)
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spActualizaCaja", dbParametros))
                    {
                        if (reader.Read())
                        {
                            int _idCaja;
                            int ordIdCaja = reader.GetOrdinal("id_caja");
                            _idCaja = reader.GetInt32(ordIdCaja);
                            result = new Result<int>(_idCaja, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Caja: Actualizar", ex);
                result = new Result<int>(0, new Error(ex.Message, "Caja"));
            }
            return result;
        }


        public void actualizarVersion(int idCaja,String vers)
        {
            Result<int> result = null;
            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.Int32, "@idCaja",idCaja ),
                                                       new DbParameterDefinition(DbType.String, "@Version", vers)
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spActualizaCajaVersion", dbParametros))
                    {
                        if (reader.Read())
                        {
                            int _idCaja;
                            int ordIdCaja = reader.GetOrdinal("id_caja");
                            _idCaja = reader.GetInt32(ordIdCaja);
                            result = new Result<int>(_idCaja, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Caja: Actualizar", ex);
                result = new Result<int>(0, new Error(ex.Message, "Caja"));
            }
           
        }
        /// <summary>
        /// Contar el efectivo que tiene la caja, si la caja es de mayoreo y no es un arqueo no se tomará en cuenta la morralla.
        /// </summary>
        /// <param name="idCaja"></param>
        /// <param name="esArqueo"></param>
        /// <returns>Efectivo que tiene la caja.</returns>
        public Result<decimal> conteo(int idCaja, bool esArqueo)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    DbParameterDefinition[] dbParametros = {
                        new DbParameterDefinition(DbType.Int32, "@idCaja", idCaja),
                        new DbParameterDefinition(DbType.Boolean, "@esArqueo", esArqueo)
                    };
                    using (IDataReader dr = conn.ExecuteProcedureReader("spContarEfectivoCaja", dbParametros))
                    {
                        if (dr.Read())
                        {
                            decimal efectivo = dr.GetDecimal(dr.GetOrdinal("efectivo"));
                            return new Result<decimal>(efectivo, null);
                        }
                        else
                            return new Result<decimal>(0, new Error(Errores.SIN_CONSULTA, "conteo"));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Caja: Conteo", e);
                return new Result<decimal>(0, new Error(e.Message, "conteo"));
            }
        }
        /// <summary>
        /// Revisa si la caja está habilitada.
        /// </summary>
        /// <param name="idCaja"></param>
        /// <returns>Caja habilitada o no.</returns>
        public Result<bool> estaHabilitada(int idCaja)
        {
            Result<bool> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader dr = conn.ExecuteProcedureReader("spCajaHabilitada",
                        new DbParameterDefinition(DbType.Int32, "@idCaja", idCaja)))
                    {
                        if (dr.Read())
                        {
                            bool estaHabilitada = dr.GetBoolean(dr.GetOrdinal("habilitada"));
                            result = new Result<bool>(estaHabilitada, null);
                        }
                        else
                            result = new Result<bool>(false, new Error(Errores.SIN_CONSULTA, "CajaEstaHabilitada"));
                    }
                }
            }
            catch (Exception e)
            {
                result = new Result<bool>(false, new Error(e.Message, "CajaEstaHabilitada"));
            }
            return result;
        }
        private Caja obtenerCajaDelReader(IDataReader reader)
        {
            Caja caja = null;
            int _idCaja;
            int _idTipoCaja;
            int _idSucursal;
            int _idAlmacen;
            int _noCaja;
            string _nombre;
            bool _habilitada;
            bool _enUsoPV;
            String _folioRetiroActual;
            String _folioCorteActual;
            String _folioTicketActual;
            String _folioFacturaActual;
            String _folioCotizacionActual;
            String _folioDevolucionClienteActual;
            String _folioCompraActual;
            String _folioDevolucionProveedorActual;
            String _folioAjusteEntradaActual;
            String _folioAjusteSalidaActual;
            String _folioTransfSucEntradaActual;
            String _folioTransfSucSalidaActual;
            String _folioTransfAlmacenEntradaActual;
            String _folioTransfAlmacenSalidaActual;
            String _folioConsumoInternoActual;
            String _folioGastosActual;
            DateTime _fechaAlta;
            DateTime? _ultimoAcceso;
            bool _activo;

            int ordIdCaja = reader.GetOrdinal("id_caja");
            int ordIdTipoCaja = reader.GetOrdinal("id_tipo_caja");
            int ordIdSucursal = reader.GetOrdinal("id_sucursal");
            int ordIdAlmacen = reader.GetOrdinal("id_almacen");
            int ordNoCaja = reader.GetOrdinal("no_caja");
            int ordNombre = reader.GetOrdinal("nombre");
            int ordHabilitada = reader.GetOrdinal("habilitada");
            int ordEnUsoPV = reader.GetOrdinal("en_uso_pv");
            int ordFolioRetiroActual = reader.GetOrdinal("folio_retiro_actual");
            int ordFolioCorteActual = reader.GetOrdinal("folio_corte_actual");
            int ordFolioTicketActual = reader.GetOrdinal("folio_ticket_actual");
            int ordFolioFacturaActual = reader.GetOrdinal("folio_factura_actual");
            int ordFolioCotizacionActual = reader.GetOrdinal("folio_cotizacion_actual");
            int ordFolioDevolucionClienteActual = reader.GetOrdinal("folio_dev_cli_actual");
            int ordFolioCompraActual = reader.GetOrdinal("folio_compra_actual");
            int ordFolioDevolucionProveedorActual = reader.GetOrdinal("folio_dev_prov_actual");
            int ordFolioAjusteEntradaActual = reader.GetOrdinal("folio_aju_ent_actual");
            int ordFolioAjusteSalidaActual = reader.GetOrdinal("folio_aju_sal_actual");
            int ordFolioTransfSucEntradaActual = reader.GetOrdinal("folio_trans_ent_actual");
            int ordFolioTransfSucSalidaActual = reader.GetOrdinal("folio_trans_sal_actual");
            int ordFolioTransfAlmacenEntradaActual = reader.GetOrdinal("folio_trans_alm_ent_actual");
            int ordFolioTransfAlmacenSalidaActual = reader.GetOrdinal("folio_trans_alm_sal_actual");
            int ordFolioConsumoInternoActual = reader.GetOrdinal("folio_cons_int_actual");
            int ordFolioGastosActual = reader.GetOrdinal("folio_gastos_actual");
            int ordFechaAlta = reader.GetOrdinal("fecha_Alta");
            int ordUltimoAcceso = reader.GetOrdinal("ultimo_acceso");
            int ordActivo = reader.GetOrdinal("activo");

            _idCaja = reader.GetInt32(ordIdCaja);
            _idTipoCaja = reader.GetInt32(ordIdTipoCaja);
            _idSucursal = reader.GetInt32(ordIdSucursal);
            _idAlmacen = reader.GetInt32(ordIdAlmacen);
            _noCaja = reader.GetInt32(ordNoCaja);
            _nombre = reader.GetString(ordNombre);
            _habilitada = Convert.ToBoolean(reader.GetByte(ordHabilitada));
            _enUsoPV = Convert.ToBoolean(reader.GetByte(ordEnUsoPV));
            _folioRetiroActual = reader.GetString(ordFolioRetiroActual);
            _folioCorteActual = reader.GetString(ordFolioCorteActual);
            _folioTicketActual = reader.GetString(ordFolioTicketActual);
            _folioFacturaActual = reader.GetString(ordFolioFacturaActual);
            _folioCotizacionActual = reader.GetString(ordFolioCotizacionActual);
            _folioDevolucionClienteActual = reader.GetString(ordFolioDevolucionClienteActual);
            _folioCompraActual = reader.GetString(ordFolioCompraActual);
            _folioDevolucionProveedorActual = reader.GetString(ordFolioDevolucionProveedorActual);
            _folioAjusteEntradaActual = reader.GetString(ordFolioAjusteEntradaActual);
            _folioAjusteSalidaActual = reader.GetString(ordFolioAjusteSalidaActual);
            _folioTransfSucEntradaActual = reader.GetString(ordFolioTransfSucEntradaActual);
            _folioTransfSucSalidaActual = reader.GetString(ordFolioTransfSucSalidaActual);
            _folioTransfAlmacenEntradaActual = reader.GetString(ordFolioTransfAlmacenEntradaActual);
            _folioTransfAlmacenSalidaActual = reader.GetString(ordFolioTransfAlmacenSalidaActual);
            _folioConsumoInternoActual = reader.GetString(ordFolioConsumoInternoActual);
            _folioGastosActual = reader.GetString(ordFolioGastosActual);
            _fechaAlta = reader.GetDateTime(ordFechaAlta);
            _ultimoAcceso = reader.IsDBNull(ordUltimoAcceso) ? (DateTime?)null : reader.GetDateTime(ordUltimoAcceso);
            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));
            caja = new Caja(_idCaja, _idTipoCaja, _idSucursal, _idAlmacen, _noCaja, _nombre, _habilitada, _enUsoPV, _folioRetiroActual,
                _folioCorteActual, _folioTicketActual, _folioFacturaActual, _folioCotizacionActual,
                _folioDevolucionClienteActual, _folioCompraActual, _folioDevolucionProveedorActual, _folioAjusteEntradaActual,
                _folioAjusteSalidaActual, _folioTransfSucEntradaActual, _folioTransfSucSalidaActual, _folioTransfAlmacenEntradaActual,
                _folioTransfAlmacenSalidaActual, _folioConsumoInternoActual, _folioGastosActual, _fechaAlta, _ultimoAcceso,
                _activo);

            return caja;
        }
        public Result<int> actualizarFolio(Caja caja, SqlConnection sqlConn, SqlTransaction sqlTrans)
        {
            try
            {
                 using (SqlCommand sqlCmd = new SqlCommand("spActualizaFoliosCaja", sqlConn, sqlTrans))
                {
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@idCaja", caja.idCaja);
                    sqlCmd.Parameters.AddWithValue("@folio_retiro_actual", caja.folioRetiroActual);
                    sqlCmd.Parameters.AddWithValue("@folio_corte_actual", caja.folioCorteActual);
                    sqlCmd.Parameters.AddWithValue("@folio_ticket_actual", caja.folioTicketActual);
                    sqlCmd.Parameters.AddWithValue("@folio_factura_actual", caja.folioFacturaActual);
                    sqlCmd.Parameters.AddWithValue("@folio_cotizacion_actual", caja.folioCotizacionActual);
                    sqlCmd.Parameters.AddWithValue("@folio_dev_cli_actual", caja.folioDevolucionClienteActual);
                    sqlCmd.Parameters.AddWithValue("@folio_compra_actual", caja.folioCompraActual);
                    sqlCmd.Parameters.AddWithValue("@folio_dev_prov_actual", caja.folioDevolucionProveedorActual);
                    sqlCmd.Parameters.AddWithValue("@folio_aju_ent_actual", caja.folioAjusteEntradaActual);
                    sqlCmd.Parameters.AddWithValue("@folio_aju_sal_actual", caja.folioAjusteSalidaActual);
                    sqlCmd.Parameters.AddWithValue("@folio_trans_ent_actual", caja.folioTransfSucEntradaActual);
                    sqlCmd.Parameters.AddWithValue("@folio_trans_sal_actual", caja.folioTransfSucSalidaActual);
                    sqlCmd.Parameters.AddWithValue("@folio_trans_alm_ent_actual", caja.folioTransfAlmacenEntradaActual);
                    sqlCmd.Parameters.AddWithValue("@folio_trans_alm_sal_actual", caja.folioTransfAlmacenSalidaActual);
                    sqlCmd.Parameters.AddWithValue("@folio_cons_int_actual", caja.folioConsumoInternoActual);
                    sqlCmd.Parameters.AddWithValue("@folio_gastos_actual", caja.folioGastosActual);

                    int res = sqlCmd.ExecuteNonQuery();

                    if (res > 0)
                    {
                        return new Result<int>(res, null);
                    }
                    else
                    {
                        return new Result<int>(0, new Error(Errores.SIN_GUARDAR, ""));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Caja: Actualizar folio", e);
                return new Result<int>(0, new Error(e.Message, ""));
            }
        }
        public Result<List<Caja>> consultarCatalogoCompletoPorSucursal(int idSucursal)
        {
            Result<List<Caja>> result;
            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.Int32, "@idSucursal", idSucursal)
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaCatalogoCajaPorSucursal", dbParametros))
                    {
                        List<Caja> lstCajas = new List<Caja>();
                        while (reader.Read())
                        {
                            Caja caja = obtenerCajaDelReader(reader);
                            lstCajas.Add(caja);
                        }
                        result = new Result<List<Caja>>(lstCajas, null);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Caja: Catalogo por sucursal", ex);
                result = new Result<List<Caja>>(null, new Error(ex.Message, "Caja"));
            }
            return result;
        }
        public Result<bool> inhabilitarCaja(int idCaja)
        {
            Result<bool> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    int filasAfectadas = conn.ExecuteProcedureNonQuery("spInhabilitarCaja", new DbParameterDefinition(DbType.Int32, "@idCaja", idCaja));
                    if (filasAfectadas > 0)
                        result = new Result<bool>(true, null);
                    else
                        result = new Result<bool>(false, new Error(Errores.SIN_ACTUALIZAR, "InhabilitarCaja"));
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Caja: Inhabilitar", ex);
                result = new Result<bool>(false, new Error(ex.Message, "InhabilitarCaja"));
            }
            return result;
        }
    }
}
