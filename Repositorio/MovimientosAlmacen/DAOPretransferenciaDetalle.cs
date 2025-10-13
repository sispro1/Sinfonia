using Core.Auxiliares;
using Core.Interfaces.Logger;
using Core.Interfaces.MovimientoAlmacen;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Repositorio.MovimientosAlmacen
{
    public class DAOPretransferenciaDetalle : IPretransferenciaDetalle
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<System.Data.DataTable> consultarListaArticulos(string query)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (DataTable dt = conn.ExecuteSqlTextDataTable(query))
                    {
                        if (dt.Rows.Count > 0)
                        {
                            return new Result<DataTable>(dt, null);
                        }
                        else
                        {
                            return new Result<DataTable>(null, new Error(Errores.SIN_RESULTADOS, "Pretransferencia Detalle"));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Pretransferencia detalle: Consultar lista articulos", e);
                return new Result<DataTable>(null, new Error(e.Message, "Pretransferencia Detalle"));
            }
        }
    }
}
