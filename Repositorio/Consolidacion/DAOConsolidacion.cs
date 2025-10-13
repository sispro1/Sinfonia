using Core.Auxiliares;
using Core.Interfaces.Consolidacion;
using Core.Interfaces.Logger;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Repositorio.Consolidacion
{
    public class DAOConsolidacion: IConsolidacion
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        int idAnt = -1;
        List<Core.Modelos.Consolidacion> listaAConsolidarDef = new List<Core.Modelos.Consolidacion>();
        public Result<List<Core.Modelos.Consolidacion>> consultarMovimientos(int sucursal)
        {
            List<Core.Modelos.Consolidacion> registro = new List<Core.Modelos.Consolidacion>();
            Result<List<Core.Modelos.Consolidacion>> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader dr = conn.ExecuteProcedureReader("spConsultaConsolidacion",
                        new DbParameterDefinition(DbType.Int16, "@sucursal", sucursal)))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, "");
                        while (dr.Read())
                        {
                            registro.Add(crearConsolidacion(dr));
                            error = null;
                        }
                        result = new Result<List<Core.Modelos.Consolidacion>>(registro, error);
                    }
                }
            }
            catch (Exception ex)
            {
                result = new Result<List<Core.Modelos.Consolidacion>>(null, new Error(ex.Message, sucursal.ToString()));
            }
            return result;
        }
        private Core.Modelos.Consolidacion crearConsolidacion(IDataReader dr)
        {
            int id_movimiento_almacen = (int)dr.GetValue(dr.GetOrdinal("id_movimiento_almacen"));
            int id_caja = (int)dr.GetValue(dr.GetOrdinal("id_caja"));
            int no_caja = (int)dr.GetValue(dr.GetOrdinal("no_caja"));
            int tot_mov = (int)dr.GetValue(dr.GetOrdinal("tot_mov"));
            String folio = (String)dr.GetValue(dr.GetOrdinal("folio"));
            DateTime fechaMin =  (DateTime)dr.GetValue(dr.GetOrdinal("fechaMin"));
            DateTime fechaRegistro = dr.GetDateTime(dr.GetOrdinal("fecha_registro_movimiento"));
            DateTime fechaMax =  (DateTime)dr.GetValue(dr.GetOrdinal("fechaMax"));
            return new Core.Modelos.Consolidacion(id_caja, no_caja, tot_mov, folio, fechaMin, fechaMax, fechaRegistro, id_movimiento_almacen);
        }
        public Result<List<Caja>> consultarPorSucursalHabilitadas(int idSucursal)
        {
            Result<List<Caja>> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader dr = conn.ExecuteProcedureReader("spConsultarCajasConsolidacion",
                        new DbParameterDefinition(DbType.Int32, "@idSucursal", idSucursal)))
                    {
                        List<Caja> lstCajas = new List<Caja>();
                        while (dr.Read())
                        {
                            int idCaja = dr.GetInt32(dr.GetOrdinal("id_caja"));
                            int noCaja = dr.GetInt32(dr.GetOrdinal("no_caja"));
                            string nombre = dr.GetString(dr.GetOrdinal("nombre"));
                            Caja caja = new Caja(idCaja, nombre, noCaja);
                            lstCajas.Add(caja);
                        }
                        result = new Result<List<Caja>>(lstCajas, null);
                    }
                }
            }
            catch (Exception e)
            {
                result = new Result<List<Caja>>(null, new Error(e.Message, "ConsultarCajasPorSucursal"));
            }
            return result;
        }
        public Result<List<Core.Modelos.Consolidacion>> Consolidar(List<Core.Modelos.Consolidacion> listaAConsolidar, int idSucursal, int autorizo, BackgroundWorker hCodigo)
        {
            SqlConnection sqlConn;
            SqlTransaction sqlTrans;
            sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion());
            sqlConn.Open();
            sqlTrans = sqlConn.BeginTransaction();
            int id=0;
            bool valido=true;
            for (int x = 0; listaAConsolidar.Count > x; x++) {
                if (x == 0)
                {
                    id = listaAConsolidar[x].id_consolidacion;
                    Result<bool> res = generaRegistroConsolidacion(listaAConsolidar, id, sqlConn, sqlTrans, idSucursal, autorizo);
                    if (!res.getResult())
                    {
                        valido = false;
                        break;
                    }
                }
                else if(id != listaAConsolidar[x].id_consolidacion){
                    id = listaAConsolidar[x].id_consolidacion;
                    Result<bool> res = generaRegistroConsolidacion(listaAConsolidar, id, sqlConn, sqlTrans, idSucursal, autorizo);
                    if (!res.getResult()) {
                        valido = false;
                        break;
                    }
                }
            }
            if (!valido)
            {
                sqlTrans.Rollback();
                return new Result<List<Core.Modelos.Consolidacion>>(null, new Error(Errores.SIN_RESULTADOS, null));
            }
            else {
                sqlTrans.Commit();
                return new Result<List<Core.Modelos.Consolidacion>>(listaAConsolidarDef, null);
            }
        }
        public  Result<bool> generaRegistroConsolidacion(List<Core.Modelos.Consolidacion> listaAConsolidar, int id, SqlConnection sqlConn, SqlTransaction sqlTrans, int  idSucursal, int autorizo) 
        {
            string file = @"C:\Sinfonia\config_pv.snf";
            string baseS = "";
            if (System.IO.File.Exists(file))
            {
                string[] lines = System.IO.File.ReadAllLines(file);
                baseS = Convert.ToString(lines[1]);
            }
            int idCon = 0;
            DateTime fecha_registro;
            string folio;
            int id_sucursal;
            int id_autorizo;
            try
            {
                using (SqlCommand sqlCmd = new SqlCommand("spGeneraRegistroConsolidacion", sqlConn, sqlTrans))
                {
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@idSucursal", idSucursal);
                    sqlCmd.Parameters.AddWithValue("@idAutorizo", autorizo);
                    sqlCmd.Parameters.AddWithValue("@base", baseS);
                    using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
                    {
                        if (sqlDR.Read())
                        {
                            idCon = sqlDR.GetInt32(sqlDR.GetOrdinal("id_consolidacion"));
                            id_autorizo = sqlDR.GetInt32(sqlDR.GetOrdinal("id_autorizo"));
                            fecha_registro = sqlDR.GetDateTime(sqlDR.GetOrdinal("fecha_registro"));
                            id_sucursal = sqlDR.GetInt32(sqlDR.GetOrdinal("id_sucursal"));
                            folio = sqlDR.GetString(sqlDR.GetOrdinal("folio"));
                            Core.Modelos.Consolidacion c = new Core.Modelos.Consolidacion(idCon, fecha_registro, id_sucursal, id_autorizo, folio);
                            listaAConsolidarDef.Add(c);
                        }
                        else
                        {
                            return new Result<bool>(false, new Error(Errores.SIN_RESULTADOS, "GeneracionIdConsolidacion"));
                        }
                    }
                    guardaRegistroConsolidacion(idCon, listaAConsolidar, id, sqlConn, sqlTrans);
                    if (idCon == 0)
                    {
                        return new Result<bool>(false, null);
                    }
                    else
                    {
                        return new Result<bool>(true, null);
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Consolidacion registro",e);
                return new Result<bool>(false, new Error(Errores.SIN_RESULTADOS, "GeneracionIdConsolidacion"));
            }
        }
        private void guardaRegistroConsolidacion(int idCon, List<Core.Modelos.Consolidacion> listaAConsolidar, int id, SqlConnection sqlConn, SqlTransaction sqlTrans)
        {
            int no_mov = 0;
            bool esPrimero = false;
            for (int x = 0; listaAConsolidar.Count > x; x++)
            {
                if (x == 0)
                {
                    esPrimero = true;
                    no_mov = 1;
                    idAnt = listaAConsolidar[x].id_consolidacion;
                }
                else {
                    if (idAnt != listaAConsolidar[x].id_consolidacion)
                    {
                        no_mov = 1;
                        esPrimero = true;
                        idAnt = listaAConsolidar[x].id_consolidacion;
                    }
                }

                if (id == listaAConsolidar[x].id_consolidacion)
                {
                    if (esPrimero)
                    {
                        Result<int> res = guardarRegistroPrimero(idCon, listaAConsolidar[x], sqlConn, sqlTrans, no_mov);
                        esPrimero = false;
                    }else{
                        no_mov++;
                        Result<int> res = guardarRegistro(idCon, listaAConsolidar[x], sqlConn, sqlTrans, no_mov);
                        esPrimero = false;
                    }
                }
            }
        }
        private Result<int> guardarRegistro(int idCon, Core.Modelos.Consolidacion registro, SqlConnection sqlConn, SqlTransaction sqlTrans, int no_mov)
        { 
             try
            {
                using (SqlCommand sqlCmd = new SqlCommand("spGuardarRegistroConsolidacion", sqlConn, sqlTrans))
                {
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@idMovAlmacen", registro.id_movimiento_almacen);
                    sqlCmd.Parameters.AddWithValue("@fecha", registro.fecha_registro_movimiento);
                    sqlCmd.Parameters.AddWithValue("@idCon", idCon);
                    sqlCmd.Parameters.AddWithValue("@mov", no_mov);
                    using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
                    {
                        if (sqlDR.Read())
                        {
                            int idConsolidacion = sqlDR.GetInt32(sqlDR.GetOrdinal("idConsolidacion"));
                            return new Result<int>(idConsolidacion, null);
                        }
                        else {
                            return new Result<int>(0, new Error(Errores.SIN_RESULTADOS, "GeneracionIdConsolidacion"));
                        }
                     }
                }
            }
            catch (Exception e)
            {
                    sqlTrans.Rollback();
                    iLogger.LogException("Consolidacion guardar",e);
                    return new Result<int>(0, new Error(Errores.SIN_RESULTADOS, "GeneracionIdConsolidacion"));
            }
        }
        private Result<int> guardarRegistroPrimero(int idCon, Core.Modelos.Consolidacion registro, SqlConnection sqlConn, SqlTransaction sqlTrans, int no_mov)
        {
            try
            {
                using (SqlCommand sqlCmd = new SqlCommand("spGuardarRegistroConsolidacionPrimero", sqlConn, sqlTrans))
                {
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@idMovAlmacen", registro.id_movimiento_almacen);
                    sqlCmd.Parameters.AddWithValue("@fecha", registro.fecha_registro_movimiento);
                    sqlCmd.Parameters.AddWithValue("@idCon", idCon);
                    sqlCmd.Parameters.AddWithValue("@mov", no_mov);
                    using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
                    {
                        if (sqlDR.Read())
                        {
                            int idConsolidacion = sqlDR.GetInt32(sqlDR.GetOrdinal("idConsolidacion"));
                            return new Result<int>(idConsolidacion, null);
                        }
                        else
                        {
                            return new Result<int>(0, new Error(Errores.SIN_RESULTADOS, "GeneracionIdConsolidacion"));
                        }
                    }
                }
            }
            catch (Exception)
            {
                sqlTrans.Rollback();
                return new Result<int>(0, new Error(Errores.SIN_RESULTADOS, "GeneracionIdConsolidacion"));
            }
        }


        public Result<List<FormatoFacturaConcepto>> consultaDatosArticuloConsolidacion(int idConsolidacion, bool esPendiente)
        {
            List<FormatoFacturaConcepto> list = new List<FormatoFacturaConcepto>();
            String store = esPendiente ? "spConsultaDatosArticuloConsolidacionPendiente" : "spConsultaDatosArticuloConsolidacion";

            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader(store,
                        new DbParameterDefinition(DbType.Int32, "@idConsolidacion", idConsolidacion));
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
                        return new Result<List<FormatoFacturaConcepto>>(null, new Error(Errores.SIN_RESULTADOS, idConsolidacion.ToString(), null));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Consolidacion: Consulta articulos", e);
                return new Result<List<FormatoFacturaConcepto>>(null, new Error(Errores.SIN_RESULTADOS, idConsolidacion.ToString(), new Error(e.Message, idConsolidacion.ToString())));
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
            decimal impuestos = 1 + tasaIVA + tasaIEPS;
            decimal valorIva = dr.GetDecimal(dr.GetOrdinal("iva"));
            decimal valorIeps = dr.GetDecimal(dr.GetOrdinal("ieps"));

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

        public Result<string> consultaFormaPagoMaxima(int idConsolidacion)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaFormaPagoMaximaConsolidacion",
                        new DbParameterDefinition(DbType.Int32, "@idConsolidacion", idConsolidacion));
                    if (dr.Read())
                    {
                        return new Result<String>(dr.GetString(0), null);
                    }
                    else
                    {
                        return new Result<String>(null, new Error(Errores.SIN_RESULTADOS, idConsolidacion.ToString(), null));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Consolidacion: Consulta Forma de Pago Maxima", e);
                return new Result<String>(null, new Error(Errores.SIN_RESULTADOS, idConsolidacion.ToString(), new Error(e.Message, idConsolidacion.ToString())));
            }
        }

        public Result<bool> actualizarConsolidacion(int idConsolidacion, int idFacturacion, SqlConnection sqlConn, SqlTransaction sqlTrans, int idCaja)
        {
            try
            {
                using (SqlCommand sqlCmd = new SqlCommand("spActualizaFacturacionConsolidacion", sqlConn, sqlTrans))
                {
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@idConsolidacion", idConsolidacion);
                    sqlCmd.Parameters.AddWithValue("@idFacturacion", idFacturacion);
                    sqlCmd.Parameters.AddWithValue("@idCaja", idCaja);

                    int res = sqlCmd.ExecuteNonQuery();
                    if (res > 0)
                    {
                        return new Result<bool>(true, null);
                    }
                    else
                    {
                        return new Result<bool>(false, new Error(Errores.SIN_ACTUALIZAR, idFacturacion.ToString(), null));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Facturacion: Actualiza id facturacion en consolidacion", e);
                return new Result<bool>(false, new Error(Errores.SIN_RESULTADOS, idFacturacion.ToString(), new Error(e.Message, idConsolidacion.ToString())));
            }
        }
    }

}
