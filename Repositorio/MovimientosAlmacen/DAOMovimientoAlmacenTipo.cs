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
    public class DAOMovimientoAlmacenTipo : IMovimientoAlmacenTipo
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<MovimientoAlmacenTipo> consultaPorId(int idMovimientoAlmacenTipo)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaMovimientoAlmacenTipoPorId",
                        new DbParameterDefinition(DbType.Int32, "@idMovimientoAlmacenTipo", idMovimientoAlmacenTipo)))
                    {
                        if (reader.Read())
                        {
                            MovimientoAlmacenTipo mae = crearMovimientoAlmacenTipo(reader);
                            return new Result<MovimientoAlmacenTipo>(mae, null);
                        }
                        else
                        {
                            return new Result<MovimientoAlmacenTipo>(null, new Error(Errores.SIN_RESULTADOS, ""));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Movimiento almacen tipo: Consultar por id", e);
                return new Result<MovimientoAlmacenTipo>(null, new Error(e.Message, ""));
            }
        }

        private MovimientoAlmacenTipo crearMovimientoAlmacenTipo(IDataReader dr)
        {
            int idMovimientoAlmacenTipo = dr.GetInt32(dr.GetOrdinal("id_movimiento_almacen_tipo"));
            String nombre = dr.GetString(dr.GetOrdinal("nombre"));
            String clave = dr.GetString(dr.GetOrdinal("clave"));
            bool esEntrada = dr.GetByte(dr.GetOrdinal("es_entrada")) == 1;
            DateTime fechaAlta = dr.GetDateTime(dr.GetOrdinal("fecha_alta"));
            bool activo = dr.GetByte(dr.GetOrdinal("activo")) == 1;
            bool autorizacion = dr.GetByte(dr.GetOrdinal("autorizacion")) == 1;

            return new MovimientoAlmacenTipo(idMovimientoAlmacenTipo, nombre, clave, esEntrada, fechaAlta, activo, autorizacion);
        }
    }
}
