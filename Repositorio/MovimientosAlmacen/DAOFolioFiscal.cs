using Core.Auxiliares;
using Core.Interfaces.Logger;
using Core.Interfaces.MovimientoAlmacen;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Repositorio.MovimientosAlmacen
{
    public class DAOFolioFiscal: IFolioFiscal
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Core.Modelos.Result<Core.Modelos.FolioFiscal> consultarPorId(int id)
        {
            IDataReader dr = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    dr = conn.ExecuteProcedureReader("spConsultaFolioFiscal",
                        new DbParameterDefinition(DbType.Int32, "@id", id));

                    if (dr.Read())
                    {
                        FolioFiscal folFis = crearFolioFiscal(dr);
                        return new Result<FolioFiscal>(folFis, null);
                    }
                    else
                    {
                        return new Result<FolioFiscal>(null, new Error(Errores.SIN_CONSULTA, id.ToString()));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Folio fiscal: Consultar por id", e);
                return new Result<FolioFiscal>(null, new Error(Errores.SIN_CONSULTA, id.ToString(), new Error(e.Message, id.ToString())));
            }  
        }
        public Result<bool> actualizarRegistrada(int id, SqlConnection sqlConn, SqlTransaction sqlTrans)
        {
            try
            {
                //using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                //{
                using (SqlCommand sqlCmd = new SqlCommand("spActualizaREGFACTCOMPRASRegistrada", sqlConn, sqlTrans))
                {
                    //using (IDataReader dr = conn.ExecuteProcedureReader("spActualizaREGFACTCOMPRASRegistrada", new DbParameterDefinition(DbType.Int32, "@idRegi", id)))
                    //{
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@idRegi", id);
                    using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
                    {
                        if (sqlDR.Read())
                        {
                            bool ok = sqlDR.GetBoolean(sqlDR.GetOrdinal("ok"));
                            return new Result<bool>(ok, null);
                        }
                        else
                        {
                            return new Result<bool>(false, new Error(Errores.SIN_ACTUALIZAR, ""));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Folio fiscal: Actualizar registrada", e);
                return new Result<bool>(false, new Error(e.Message, ""));
            }
        }
        private FolioFiscal crearFolioFiscal(IDataReader dr)
        {
            int id = (int)dr.GetValue(dr.GetOrdinal("RF_IDREGI"));
            DateTime d  = dr.GetDateTime(dr.GetOrdinal("RF_FECREG"));
            string rfc = (string)dr.GetValue(dr.GetOrdinal("RF_RFCPRO"));
            string folFis = (string)dr.GetValue(dr.GetOrdinal("RF_FOLFIS"));
            bool registrada = Convert.ToBoolean(dr.GetByte(dr.GetOrdinal("RF_Registrada")));

            return new FolioFiscal(id,d,rfc,folFis,registrada);
        }
    }
}
