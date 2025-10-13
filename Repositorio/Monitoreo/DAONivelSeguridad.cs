using Core.Auxiliares;
using Core.Interfaces.Logger;
using Core.Interfaces.Monitoreo;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Repositorio.Monitoreo
{
    public class DAONivelSeguridad : INivelSeguridad
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<List<NivelSeguridad>> obtenerLista(int idSucursal)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader dr = conn.ExecuteProcedureReader("spObtenerListaNivelSeguridad", new DbParameterDefinition(DbType.Int32, "@idSucursal", idSucursal)))
                    {
                        List<NivelSeguridad> lNS = new List<NivelSeguridad>();
                        while (dr.Read())
                        {
                            int idNS = dr.GetInt32(dr.GetOrdinal("id_nivel_seguridad"));
                            int idSuc = dr.GetInt32(dr.GetOrdinal("id_sucursal"));
                            string nombre = dr.GetString(dr.GetOrdinal("nombre"));
                            int intervalo = dr.GetInt32(dr.GetOrdinal("intervalo_toma"));
                            DateTime fechaAlta = dr.GetDateTime(dr.GetOrdinal("fecha_alta"));
                            DateTime fechaMod = dr.GetDateTime(dr.GetOrdinal("fecha_modificacion"));
                            NivelSeguridad ns = new NivelSeguridad(idNS, idSuc, nombre, intervalo, fechaAlta, fechaMod);

                            lNS.Add(ns);
                        }

                        if (lNS.Count > 0)
                            return new Result<List<NivelSeguridad>>(lNS, null);
                        else
                            return new Result<List<NivelSeguridad>>(null, new Error(Errores.SIN_RESULTADOS, "NivelSeguridad: obtenerLista"));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("NivelSeguridad: obtenerLista", e);
                return new Result<List<NivelSeguridad>>(null, new Error(e.Message, "NivelSeguridad: obtenerLista"));
            }
        }

        public Result<bool> actualizar(NivelSeguridad nivelSeg)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader dr = conn.ExecuteProcedureReader("spActualizarConfiguracionSeguridad",
                        new DbParameterDefinition(DbType.Int32, "@idNivelSeguridad", nivelSeg.idNivelSeguridad),
                        new DbParameterDefinition(DbType.Int32, "@intervalo", nivelSeg.intervaloToma)))
                    {
                        return new Result<bool>(true, null);
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("NivelSeguridad: actualizar", e);
                return new Result<bool>(false, new Error(e.Message, "NivelSeguridad: actualizar"));
            }
        }
    }
}
