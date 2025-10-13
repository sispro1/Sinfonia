using Core.Auxiliares;
using Core.Interfaces.Logger;
using Core.Interfaces.PuntoDeVenta;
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
    public class DAOTiraBanco : ITiraBanco
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        SqlConnection sqlConn;
        SqlTransaction sqlTrans;
        Result<int> resTiraBanco = new Result<int>(0, null);
        Result<int> resMovimientoCaja = new Result<int>(0, null);
        public Core.Modelos.Result<int> guardar(Core.Modelos.TiraBanco tiraBanco, Core.Interfaces.MovimientoCaja.IGuardarMovimientoCaja iMovimientoCaja, System.Data.SqlClient.SqlConnection _sqlConn, System.Data.SqlClient.SqlTransaction _sqlTrans)
        {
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
                using (SqlCommand sqlCmd = new SqlCommand("spGuardaTiraBanco", sqlConn, sqlTrans))
                {
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@id_sucursal", tiraBanco.idSucursal);
                    sqlCmd.Parameters.AddWithValue("@id_caja", tiraBanco.idCaja);
                    sqlCmd.Parameters.AddWithValue("@id_folio_inicial", tiraBanco.idFolioInicial);
                    sqlCmd.Parameters.AddWithValue("@folio_inicial", tiraBanco.folioInicial);
                    sqlCmd.Parameters.AddWithValue("@id_folio_final", tiraBanco.idFolioFinal);
                    sqlCmd.Parameters.AddWithValue("@folio_final", tiraBanco.folioFinal);
                    sqlCmd.Parameters.AddWithValue("@monto_total", tiraBanco.montoTotal);
                    sqlCmd.Parameters.AddWithValue("@folio_panamericano", tiraBanco.folioPanamericano);
                    sqlCmd.Parameters.AddWithValue("@observaciones", tiraBanco.observaciones);
                    sqlCmd.Parameters.AddWithValue("@id_usuario_logueado", tiraBanco.idUsuarioLogueado);
                    sqlCmd.Parameters.AddWithValue("@id_usuario_autorizo", tiraBanco.idUsuarioAutorizo);
                    using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
                    {
                        if (sqlDR.Read())
                        {
                            int idTiraBanco = sqlDR.GetInt32(sqlDR.GetOrdinal("id_tira_banco"));
                            resTiraBanco = new Result<int>(idTiraBanco, null);
                        }
                        else
                        {
                            resTiraBanco = new Result<int>(0, new Error(Errores.SIN_GUARDAR, ""));
                        }
                    }

                    if (resTiraBanco.isSuccess())
                    {
                        resMovimientoCaja = iMovimientoCaja.actualizaRetirosRealizados(Sesion.usuario.idSucursal, resTiraBanco.getResult(), sqlConn, sqlTrans);
                    }
                }
                if (resTiraBanco.isSuccess() && resMovimientoCaja.isSuccess())
                {
                    sqlTrans.Commit();
                    return resTiraBanco;
                }

                else
                {
                    sqlTrans.Rollback();
                    return new Result<int>(0, new Error(Errores.SIN_GUARDAR, ""));
                }

            }
            catch (Exception e)
            {
                sqlTrans.Rollback();
                iLogger.LogException("Tira banco: Guardar", e);
                return new Result<int>(0, new Error(e.Message, ""));
            }
        }

        public Result<TiraBanco> consultaPorFolioPanamericano(string folio)
        {
            TiraBanco tira                    = null;
            List<MovimientoCajaConcepto> list = new List<MovimientoCajaConcepto>();

            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader dr = conn.ExecuteProcedureReader("spConsultaTiraBancoPorFolioPanamericano",
                    new DbParameterDefinition(DbType.String, "@folioPanamericano", folio)))
                    {
                        if (dr.Read())
                        {
                            tira = crearTiraBanco(dr);
                            return new Result<TiraBanco>(tira, null);
                        }
                        else
                        {
                            return new Result<TiraBanco>(null, new Error(Errores.SIN_RESULTADOS, folio));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Tira banco: Consulta folio panamericano", e);
                return new Result<TiraBanco>(null, new Error(Errores.SIN_RESULTADOS, folio, new Error(e.Message, folio)));
            }
        }

        private TiraBanco crearTiraBanco(IDataReader dr)
        {
            int idTiraBanco = dr.GetInt32(dr.GetOrdinal("id_tira_banco"));
            int idSucursal = dr.GetInt32(dr.GetOrdinal("id_sucursal")); ;
            int idCaja = dr.GetInt32(dr.GetOrdinal("id_caja")); ;
            int idFolioInicial = dr.GetInt32(dr.GetOrdinal("id_folio_inicial")); ;
            String folioInicial = dr.GetString(dr.GetOrdinal("folio_inicial")); ;
            int idFolioFinal = dr.GetInt32(dr.GetOrdinal("id_folio_final")); ;
            String folioFinal = dr.GetString(dr.GetOrdinal("folio_final")); ;
            decimal montoTotal = dr.GetDecimal(dr.GetOrdinal("monto_total")); ;
            String folioPanamericano = dr.GetString(dr.GetOrdinal("folio_panamericano")); ;
            String observaciones = dr.GetString(dr.GetOrdinal("observaciones")); ;
            DateTime fechaRegistro = dr.GetDateTime(dr.GetOrdinal("fecha_registro")); ;
            int idUsuarioLogueado = dr.GetInt32(dr.GetOrdinal("id_usuario_logueado")); ;
            int idUsuarioAutorizo = dr.GetInt32(dr.GetOrdinal("id_usuario_autorizo")); ;

            return new TiraBanco(idTiraBanco, idSucursal, idCaja, idFolioInicial, folioInicial, idFolioFinal, folioFinal, montoTotal, folioPanamericano, observaciones, fechaRegistro, idUsuarioLogueado, idUsuarioAutorizo);
        }
    }
}
