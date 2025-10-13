using Core.Auxiliares;
using Core.Interfaces.Configuraciones;
using Core.Interfaces.Logger;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Repositorio.Configuraciones
{
    public class DAORecargasConfig : IRecargasConfig
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<RecargasConfig> consultaPorSucursal(int idSucursal)
        {
            RecargasConfig config = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaRecargasConfigPorSucursal",
                        new DbParameterDefinition(DbType.Int32, "@idSucursal", idSucursal));
                    if (dr.Read())
                    {
                        config = crearRecargasConfig(dr);
                        return new Result<RecargasConfig>(config, null);
                    }
                    else
                    {
                        return new Result<RecargasConfig>(null, new Error(Errores.SIN_RESULTADOS, idSucursal.ToString(), null));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Recargas Configuracion: Consulta por sucursal", e);
                return new Result<RecargasConfig>(null, new Error(Errores.SIN_RESULTADOS, idSucursal.ToString(), new Error(e.Message, idSucursal.ToString())));
            }        
        }

        private RecargasConfig crearRecargasConfig(IDataReader dr)
        {
            int idRecargasConfig = dr.GetInt32(dr.GetOrdinal("id_recargas_config"));
            int idSucursal = dr.GetInt32(dr.GetOrdinal("id_sucursal"));
            String usuario = dr.GetString(dr.GetOrdinal("usuario"));
            String contrasena = dr.GetString(dr.GetOrdinal("contrasena"));
            String url = dr.GetString(dr.GetOrdinal("url"));
            bool isDefault = dr.GetByte(dr.GetOrdinal("default")) == 1;

            return new RecargasConfig(idRecargasConfig, idSucursal, usuario, contrasena, url, isDefault);
        }
    }
}
