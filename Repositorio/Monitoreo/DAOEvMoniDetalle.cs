using Core.Auxiliares;
using Core.Interfaces.Logger;
using Core.Interfaces.Monitoreo;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;

namespace Repositorio.Monitoreo
{
    public class DAOEvMoniDetalle : IEvMoniDetalle
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();

        public Result<bool> guardar(int idEvMoni, byte[] imagen)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
                {
                    conn.Open();
                    using (SqlCommand sqlCmd = new SqlCommand("spGuardarEvMoniDetalle", conn))
                    {
                        sqlCmd.CommandType = CommandType.StoredProcedure;
                        sqlCmd.Parameters.AddWithValue("@idEvMoni", idEvMoni);
                        sqlCmd.Parameters.AddWithValue("@imagen", imagen);

                        int filasAfectadas = sqlCmd.ExecuteNonQuery();
                        if (filasAfectadas > 0)
                            return new Result<bool>(true, null);
                        else
                            return new Result<bool>(false, new Error(Errores.SIN_GUARDAR, "EvMoniDetalle: Guardar"));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("EvMoniDetalle: Guardar", e);
                return new Result<bool>(false, new Error(e.Message, "EvMoniDetalle: Guardar"));
            }
        }


        public Result<List<EvMonDetalle>> obtenerEvidencias(int idEvMoni)
        {
            List<EvMonDetalle> lista = new List<EvMonDetalle>();
            EvMonDetalle detalle;
            try{
                using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
                {
                    sqlConn.Open();
                    using (SqlCommand sqlCmd = new SqlCommand("spObtenerMonEvDetalles", sqlConn))
                    {
                        sqlCmd.CommandType = CommandType.StoredProcedure;
                        sqlCmd.Parameters.AddWithValue("@idEvMon", idEvMoni);
                        using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
                        {
                            while (sqlDR.Read())
                            {
                                detalle = new EvMonDetalle();
                                detalle.idEvMonDetalle = (int)sqlDR["id_evmoni_detalle"];
                                detalle.idEvMon = (int)sqlDR["id_evmoni"];
                                detalle.evidencia = (byte[])sqlDR["evmoni"];
                                detalle.fechaRegistro = (DateTime)sqlDR["fecha_registro"];
                                
                                lista.Add(detalle);
                            }
                            return new Result<List<EvMonDetalle>>(lista, null);
                        }
                    }
                }
            }catch (Exception e)
            {
                iLogger.LogException("EvMoniDetalle: Consultar", e);
                return new Result<List<EvMonDetalle>>(null, new Error(e.Message, "EvMoniDetalle: Consultar"));
            }
        }
    }
}
