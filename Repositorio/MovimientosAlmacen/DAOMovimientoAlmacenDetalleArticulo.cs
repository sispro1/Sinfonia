using Core.Interfaces.MovimientoAlmacen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Modelos;
using System.Data;
using Repositorio.Extensions.DatabaseExtensions;
using Core.Auxiliares;
using Core.Interfaces.Logger;

namespace Repositorio.MovimientosAlmacen
{
    public class DAOMovimientoAlmacenDetalleArticulo : IMovimientoAlmacenDetalleArticulo
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<MovimientoAlmacenDetalleArticulo> obtenerDetalleArticulo(int idArticulo, int idAlmacen)
        {
            MovimientoAlmacenDetalleArticulo mada;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaMovimientoAlmacenDetalleArticulo",
                        new DbParameterDefinition(DbType.Int32, "@idArticulo", idArticulo ),
                        new DbParameterDefinition(DbType.Int32, "@idAlmacen", idAlmacen)))
                    {
                        if (reader.Read())
                        {

                            decimal relacionCompra = reader.GetDecimal(reader.GetOrdinal("relacion_compra"));
                            decimal relacionVenta = reader.GetDecimal(reader.GetOrdinal("relacion_venta"));
                            string existenciaActual = reader.GetString(reader.GetOrdinal("existencia_actual"));
                            decimal precioVenta = reader.GetDecimal(reader.GetOrdinal("precio_venta"));
                            decimal costoUltimo = reader.GetDecimal(reader.GetOrdinal("costo_ultimo"));
                            string unidadCompra = reader.GetString(reader.GetOrdinal("unidad_compra"));
                            string unidadVenta = reader.GetString(reader.GetOrdinal("unidad_venta"));

                            mada = new MovimientoAlmacenDetalleArticulo(relacionCompra, relacionVenta, existenciaActual, precioVenta, costoUltimo, unidadVenta, unidadCompra);
                            return new Result<MovimientoAlmacenDetalleArticulo>(mada, null);
                        }
                        else
                        {
                            return new Result<MovimientoAlmacenDetalleArticulo>(null, new Error(Errores.SIN_RESULTADOS, ""));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Movimiento almacen detalle articulo: Obtener detalle", e);
                return new Result<MovimientoAlmacenDetalleArticulo>(null, new Error(e.Message, ""));
            }
        }
    }
}
