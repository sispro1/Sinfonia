using Core;
using Core.Auxiliares;
using Core.Interfaces.Logger;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Repositorio.Repositorio
{
    public class DAOMovimientoCategoria : IMovimientoCategoria
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();

        

        public Result<List<MovAlmCat>> consultarPorClave(int idMovTipo)
        {
            List<MovAlmCat> list = new List<MovAlmCat>();
            
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultarMovimientoCategorias", new DbParameterDefinition(DbType.Int16, "@idMovimientoAlmacenTipo", idMovTipo));
                    while (dr.Read())
                    {
                        int IdMovCat = (int)dr.GetValue(dr.GetOrdinal("id_movimiento_almacen_categoria"));
                        String Nombre = dr.GetString(dr.GetOrdinal("nombreMovimiento"));

                       
                        list.Add(new MovAlmCat(IdMovCat,Nombre));
                    }
                }

                if (list.Count == 0)
                {
                    return new Result<List<MovAlmCat>>(list, new Error(Errores.SIN_RESULTADOS, idMovTipo.ToString()));
                }
                else
                {
                    return new Result<List<MovAlmCat>>(list, null);
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("MovimientoCategoria: Consulta por tipo Movimiento", e);
                return new Result<List<MovAlmCat>>(list, new Error(e.Message, idMovTipo.ToString()));
            }
        }
    }
}
