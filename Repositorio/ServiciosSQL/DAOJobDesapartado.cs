using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Repositorio.Extensions.DatabaseExtensions;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Core.Auxiliares;
using Core.Interfaces.Logger;
using Core.Interfaces.ServiciosSQL;

namespace Repositorio.ServiciosSQL
{
    public class DAOJobDesapartado: IJobDesapartado
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();

        public Result<bool> crearJobSiNoExiste(string nombreJob, string usuarioBD, string nombreBD) {
            Result<bool> result;
            string mensaje;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spCrearJobDesapartado",
                        new DbParameterDefinition(DbType.String, "@nombreJob", nombreJob),
                        new DbParameterDefinition(DbType.String, "@usuarioBD", usuarioBD),
                        new DbParameterDefinition(DbType.String, "@nombreBD", nombreBD)))
                    {
                        result = new Result<bool>(true, null);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Crear Job desapartado", ex);
                mensaje = ex.Message;
                result = new Result<bool>(false, new Error(mensaje, "Job Desapartado"));
            }
            return result;
        }
    }
}
