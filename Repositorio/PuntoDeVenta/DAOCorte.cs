using Core.Auxiliares;
using Core.Interfaces.MovimientoCaja;
using Core.Interfaces.PuntoDeVenta;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Repositorio.PuntoDeVenta
{
    public class DAOCorte : ICorte
    {
        public Result<bool> realizarCorteTotal(Cierre cierre, IGuardarMovimientoCaja iGMC, ICajaRepositorio iCaja)
        {
            Result<bool> result;
            using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
            {
                sqlConn.Open();
                SqlTransaction sqlTrans = sqlConn.BeginTransaction();
                try
                {
                    MovimientoCaja movCaja = null;
                    Result<Tuple<int, string>> resGMC = null;
                    Tuple<int, string> tupla = null;
                    bool guardoGMC = true;
                    //Retiro por cierre
                    if (cierre.totalEfecCaja > 0)
                        movCaja = new MovimientoCaja(Sesion.usuario.idSucursal, cierre.idCaja, 1, 4, 11, cierre.totalEfecCaja * -1, false, "", cierre.idUsuarioLogueado, cierre.idUsuarioAutorizo, "");
                    //Incremento por cierre
                    else if (cierre.totalEfecCaja < 0)
                        movCaja = new MovimientoCaja(Sesion.usuario.idSucursal, cierre.idCaja, 1, 3, 6, cierre.totalEfecCaja * -1, false, "", cierre.idUsuarioLogueado, cierre.idUsuarioAutorizo, "");
                    if (movCaja != null)
                        resGMC = iGMC.guardar(movCaja, null, iCaja, sqlConn, sqlTrans);
                    if (resGMC != null)
                    {
                        if (resGMC.isSuccess())
                            tupla = resGMC.getResult();
                        else
                            guardoGMC = false;
                    }
                    string folioCierre = "";
                    if (tupla != null)
                        folioCierre = tupla.Item2;
                    Result<bool> resGC = guardarCierre(folioCierre, cierre, sqlConn, sqlTrans);
                    //string folioCierre = "";
                    //if (resGC.isSuccess())
                    //    folioCierre = resGC.getResult();
                    //Result<bool> resACC = actualizarCamposCierre(folioCierre, sqlConn, sqlTrans);
                    if (guardoGMC && resGC.isSuccess())
                    {
                        sqlTrans.Commit();
                        result = new Result<bool>(true, null);
                    }
                    else
                    {
                        sqlTrans.Rollback();
                        result = new Result<bool>(false, new Error(Errores.SIN_GUARDAR, "RealizarCorteTotal"));
                    }
                }
                catch (Exception e)
                {
                    sqlTrans.Rollback();
                    result = new Result<bool>(false, new Error(e.Message, "RealizarCorteTotal"));
                }
            }
            return result;
        }
        public Result<bool> guardarCierre(string folioCierrre, Cierre cierre, SqlConnection _sqlConn, SqlTransaction _sqlTrans)
        {
            Result<bool> result;
            SqlConnection sqlConn;
            SqlTransaction sqlTrans;
            if (_sqlConn == null)
            {
                sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion());
                sqlConn.Open();
                sqlTrans = sqlConn.BeginTransaction();
            }
            else
            {
                sqlConn = _sqlConn;
                sqlTrans = _sqlTrans;
            }
            try
            {
                using (SqlCommand sqlCmd = new SqlCommand("spGuardarCierreCashback", sqlConn, sqlTrans))
                {
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@idSucursal", cierre.idSucursal);
                    sqlCmd.Parameters.AddWithValue("@idCaja", cierre.idCaja);
                    sqlCmd.Parameters.AddWithValue("@idUsuarioLogueado", cierre.idUsuarioLogueado);
                    sqlCmd.Parameters.AddWithValue("@idUsuarioAutorizo", cierre.idUsuarioAutorizo);
                    sqlCmd.Parameters.AddWithValue("@dotacionInicial", cierre.dotacionInicial);
                    sqlCmd.Parameters.AddWithValue("@totalIncrementos", cierre.totalIncrementos);
                    sqlCmd.Parameters.AddWithValue("@totalRetiros", cierre.totalRetiros);
                    sqlCmd.Parameters.AddWithValue("@totalCambio", cierre.totalCambio);
                    sqlCmd.Parameters.AddWithValue("@totalGastos", cierre.totalGastos);
                    sqlCmd.Parameters.AddWithValue("@totalEfecCaja", cierre.totalEfecCaja);
                    sqlCmd.Parameters.AddWithValue("@totalOtrasFormasPago", cierre.totalOtrasFormasPago);
                    sqlCmd.Parameters.AddWithValue("@totalVenta", cierre.totalVenta);
                    sqlCmd.Parameters.AddWithValue("@totalDevoluciones", cierre.totalDevoluciones);
                    sqlCmd.Parameters.AddWithValue("@totalCashback", cierre.totalDevoluciones);
                    sqlCmd.Parameters.AddWithValue("@folioCierre", folioCierrre);
                    int filasAfectadas = sqlCmd.ExecuteNonQuery();
                    if (filasAfectadas > 0)
                    {
                        if (_sqlConn == null)
                            sqlTrans.Commit();
                        result = new Result<bool>(true, null);
                    }
                    else
                    {
                        if (_sqlConn == null)
                            sqlTrans.Rollback();
                        result = new Result<bool>(false, new Error(Errores.SIN_ACTUALIZAR, "ActualizarCamposCierre"));
                    }
                    //using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
                    //{
                    //    if (sqlDR.Read())
                    //    {
                    //        if (_sqlConn == null)
                    //            sqlTrans.Commit();
                    //        //string folioCierre = sqlDR.GetString(sqlDR.GetOrdinal("folio_cierre"));
                    //        //result = new Result<string>(folioCierre, null);
                    //        result = new Result<bool>(true, null);
                    //    }
                    //    else
                    //    {
                    //        if (_sqlConn == null)
                    //            sqlTrans.Rollback();
                    //        //result = new Result<string>(null, new Error(Errores.SIN_GUARDAR, "GuardarCierre"));
                    //        result = new Result<bool>(false, new Error(Errores.SIN_GUARDAR, "GuardarCierre"));
                    //    }
                    //}
                }
            }
            catch (Exception e)
            {
                if (_sqlConn == null)
                    sqlTrans.Rollback();
                //result = new Result<string>(null, new Error(e.Message, "GuardarCierre"));
                result = new Result<bool>(false, new Error(e.Message, "GuardarCierre"));
            }
            return result;
        }
    }
}
