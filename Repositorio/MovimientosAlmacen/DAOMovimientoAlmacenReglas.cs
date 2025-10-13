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
    public class DAOMovimientoAlmacenReglas : IMovimientoAlmacenReglas
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<MovimientoAlmacenReglas> obtenerReglas(int idMovimiento)
        {
            MovimientoAlmacenReglas reglas;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaReglasMovimientoAlmacen",
                        new DbParameterDefinition(DbType.Int32, "@idMovimientoAlmacenTipo", idMovimiento));

                    if (dr.Read())
                    {
                        int idReglasMovimientoAlmacen = dr.GetInt32(dr.GetOrdinal("id_reglas_movimiento_almacen"));
                        int idMovimientoAlmacenTipo = dr.GetInt32(dr.GetOrdinal("id_movimiento_almacen_tipo"));
                        int entradaArticulo = dr.GetInt32(dr.GetOrdinal("entrada_articulo"));
                        int salidaArticulo = dr.GetInt32(dr.GetOrdinal("salida_articulo"));
                        int entradaArticuloExistencia = dr.GetInt32(dr.GetOrdinal("entrada_articulo_existencia"));
                        int salidaArticuloExistencia = dr.GetInt32(dr.GetOrdinal("salida_articulo_existencia"));
                        bool afectaCostoUltimo = dr.GetBoolean(dr.GetOrdinal("afecta_costo_ultimo"));
                        bool afectaCostoPromedio = dr.GetBoolean(dr.GetOrdinal("afecta_costo_promedio"));
                        int factor = dr.GetInt16(dr.GetOrdinal("factor"));
                        string clave = dr.GetString(dr.GetOrdinal("clave"));
                        bool esEntrada = dr.GetByte(dr.GetOrdinal("es_entrada")) == 1;

                        reglas = new MovimientoAlmacenReglas(idReglasMovimientoAlmacen, idMovimiento, entradaArticulo, salidaArticulo, entradaArticuloExistencia, salidaArticuloExistencia, afectaCostoUltimo, afectaCostoPromedio, factor, clave, esEntrada);

                        return new Result<MovimientoAlmacenReglas>(reglas, null);
                    }
                    else
                    {
                        return new Result<MovimientoAlmacenReglas>(null, new Error(Errores.SIN_RESULTADOS, "Consulta Reglas MA"));
                    }

                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Movimiento almacen reglas: Obtener reglas", e);
                return new Result<MovimientoAlmacenReglas>(null, new Error(Errores.SIN_CONSULTA, "Consulta Reglas MA"));
            }  
        }
    }
}
