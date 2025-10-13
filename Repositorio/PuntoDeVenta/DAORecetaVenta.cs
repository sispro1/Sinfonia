using Core.Auxiliares;
using Core.Interfaces.Logger;
using Core.Interfaces.PuntoDeVenta;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Repositorio.PuntoDeVenta
{
    public class DAORecetaVenta : IRecetaVenta
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<bool> guardarRecetas(List<RecetaVentaType> listaRecetas, SqlConnection sqlConn, SqlTransaction sqlTrans)
        {
            DataTable tablaRecetas = CollectionHelper.ConvertTo<RecetaVentaType>(listaRecetas);
            try
            {
                //using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
                //{
                using (SqlCommand sqlCmd = new SqlCommand("spGuardarRecetaVenta", sqlConn, sqlTrans))
                {
                    //sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@listaRecetas", tablaRecetas);
                    using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
                    {
                        if (sqlDR.Read())
                        {
                            string res = sqlDR.GetString(sqlDR.GetOrdinal("respuesta"));
                            if (res.Equals("OK"))
                                return new Result<bool>(true, null);
                            else
                                return new Result<bool>(false, new Error(Errores.SIN_GUARDAR, ""));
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
                iLogger.LogException("Receta venta: Guardar", e);
                return new Result<bool>(false, new Error(e.Message, ""));
            }
        }
    }
}
