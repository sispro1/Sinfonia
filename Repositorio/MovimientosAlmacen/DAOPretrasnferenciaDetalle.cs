using Core.Auxiliares;
using Core.Extensiones;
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
    public class DAOPretrasnferenciaDetalle : IPretransferenciaDetalleABC
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<int> guardar(PretransferenciaDetalle pretransferenciaDetalle)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spGuardaPretransferenciaDetalle",
                        new DbParameterDefinition(DbType.Int32, "@id_pretransferencia", pretransferenciaDetalle.id_pretransferencia),
                        new DbParameterDefinition(DbType.Int32, "@id_articulo", pretransferenciaDetalle.id_articulo),
                        new DbParameterDefinition(DbType.Int32, "@consecutivo", pretransferenciaDetalle.consecutivo),
                        new DbParameterDefinition(DbType.Decimal, "@cantidad", pretransferenciaDetalle.cantidad),
                        new DbParameterDefinition(DbType.Decimal, "@costo_unitario", Herramientas.redondearSiempreArriba(pretransferenciaDetalle.costo_unitario, 6)),
                        new DbParameterDefinition(DbType.Int32, "@id_unidad_medida", pretransferenciaDetalle.id_unidad_medida),
                        new DbParameterDefinition(DbType.Decimal, "@descuento", Herramientas.redondearSiempreArriba(pretransferenciaDetalle.descuento.HasValue ? pretransferenciaDetalle.descuento.Value : 0, 6)),
                        new DbParameterDefinition(DbType.Decimal, "@importe", Herramientas.redondearSiempreArriba(pretransferenciaDetalle.importe, 6))))
                    {
                        if (reader.Read())
                        {
                            int id_pretransferenciaDetalle = reader.GetInt32(reader.GetOrdinal("id_pretransferencia_detalle"));
                            return new Result<int>(id_pretransferenciaDetalle, null);
                        }
                        else
                        {
                            return new Result<int>(0, new Error(Errores.SIN_GUARDAR, ""));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Pretransferencia detalle: Guardar", ex);
                return new Result<int>(0, new Error(ex.Message, ""));
            }
        }

        public Result<int> actualizar(PretransferenciaDetalle pretransferenciaDetalle)
        {
            throw new NotImplementedException();
        }

        public Result<PretransferenciaDetalle> consultaPorId(int id)
        {
            throw new NotImplementedException();
        }

        public Result<List<PretransferenciaDetalle>> consultaPorPretransferencia(int idPretransferencia)
        {
            throw new NotImplementedException();
        }

        public Result<DataTable> consultaPorPretransferenciaDataTable(int idPretransferencia)
        {
            Result<DataTable> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (DataTable dt = conn.ExecuteProcedureDataTable("spConsultaPretransferenciaDetallePorIdPretransferencia",
                        new DbParameterDefinition(DbType.Int32, "@idPretransferencia", idPretransferencia)))
                    {
                        result = new Result<DataTable>(dt, null);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Pretransferencia detalle: Consultar por pretransferencia DataTable", ex);
                result = new Result<DataTable>(null, new Error(ex.Message, idPretransferencia.ToString()));
            }
            return result;
        }
    }
}
