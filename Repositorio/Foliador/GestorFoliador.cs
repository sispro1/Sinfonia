using Core.Auxiliares;
using Core.Interfaces;
using Core.Interfaces.Logger;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Repositorio.Foliador
{
    public class GestorFoliador : IGestorFoliador
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<Int64> GetNextFolio(Core.Auxiliares.EsquemaMovimientosAlmacen esquemaEnum)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {

                    var value = conn.ExecuteProcedureScalar("spGetSequenceForMovement",
                        new DbParameterDefinition(DbType.String, "@mov", esquemaEnum.ToString()));

                    if (value is Int64)
                    {
                        var res = (Int64)value;
                        return new Result<Int64>(res, null);
                    }
                    else {
                        var error= "No fue posible obtener el folio para el tipo de documento " + esquemaEnum.ToString();
                        return new Result<Int64>(Int16.MinValue, new Error(error, "GetNextFolio"));
                    }
                    
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Gestor Foliador: Next Folio", e);
                return new Result<Int64>(Int16.MinValue, new Error(e.Message, ""));
            }
        }
    }
}
