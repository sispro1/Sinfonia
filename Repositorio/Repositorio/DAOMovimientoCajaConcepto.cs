using Core.Auxiliares;
using Core.Interfaces.Logger;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Repositorio.Repositorio
{
    public class DAOMovimientoCajaConcepto : IMovimientoCajaConcepto
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<List<MovimientoCajaConcepto>> consultaPorTipo(int tipo)
        {
            List<MovimientoCajaConcepto> list = new List<MovimientoCajaConcepto>();
            try
            {                
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader dr = conn.ExecuteProcedureReader("spConsultaMovimientoCajaConceptoPorTipo",
                        new DbParameterDefinition(DbType.String, "@tipo", tipo)))
                    {
                        while (dr.Read())
                        {
                            list.Add(crearMovimientoCajaConcepto(dr));
                        }

                        if (list.Count > 0)
                        {
                            return new Result<List<MovimientoCajaConcepto>>(list, null);
                        }
                        else
                        {
                            return new Result<List<MovimientoCajaConcepto>>(list, new Error(Errores.SIN_RESULTADOS, tipo.ToString()));
                        }
                    }
                    
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Movimiento caja tipo: Consulta por tipo", e);
                return new Result<List<MovimientoCajaConcepto>>(list, new Error(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo","Movimiento Caja Concepto"), tipo.ToString(), new Error(e.Message, tipo.ToString())));
            }
        }

        private MovimientoCajaConcepto crearMovimientoCajaConcepto(IDataReader dr)
        {
            int id_movimiento_caja_concepto = dr.GetInt32(dr.GetOrdinal("id_movimiento_caja_concepto"));
            int id_movimiento_caja_tipo = dr.GetInt32(dr.GetOrdinal("id_movimiento_caja_tipo"));
            String nombre = dr.GetString(dr.GetOrdinal("nombre"));
            bool aplicar_a_banco = dr.GetBoolean(dr.GetOrdinal("aplicar_a_banco"));
            bool activo = dr.GetBoolean(dr.GetOrdinal("activo"));
            DateTime fecha_registro = dr.GetDateTime(dr.GetOrdinal("fecha_registro")); 

            return new MovimientoCajaConcepto(id_movimiento_caja_concepto, id_movimiento_caja_tipo, nombre, aplicar_a_banco, activo, fecha_registro);
        }
    }
}
