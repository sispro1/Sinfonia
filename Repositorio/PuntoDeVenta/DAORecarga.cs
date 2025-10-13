using Core.Auxiliares;
using Core.Interfaces.Logger;
using Core.Interfaces.PuntoDeVenta;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Repositorio.PuntoDeVenta
{
    public class DAORecarga: IRecarga
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<int> guardar(Recarga recarga)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spGuardaRecarga",
                        new DbParameterDefinition(DbType.Int32, "@id_sucursal", recarga.idSucursal),
                        new DbParameterDefinition(DbType.Int32, "@id_caja", recarga.idCaja),
                        new DbParameterDefinition(DbType.String, "@descripcion_producto", recarga.descripcionProducto),
                        new DbParameterDefinition(DbType.Decimal, "@monto", recarga.monto),
                        new DbParameterDefinition(DbType.String, "@telefono", recarga.telefono),
                        new DbParameterDefinition(DbType.Int32, "@id_usuario", recarga.idUsuario));
                    if (dr.Read())
                    {
                        return new Result<int>(dr.GetInt32(dr.GetOrdinal("id_recarga")), null);
                    }
                    else
                    {
                        return new Result<int>(0, new Error(Errores.SIN_GUARDAR, recarga.telefono, null));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Recarga: Guardar", e);
                return new Result<int>(0, new Error(Errores.SIN_GUARDAR, recarga.telefono, new Error(e.Message, recarga.telefono)));
            }     
        }

        public Core.Modelos.Result<int> actualizar(Core.Modelos.Recarga recarga)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spActualizaRecarga",
                        new DbParameterDefinition(DbType.String, "@autorizacion", recarga.autorizacion),
                        new DbParameterDefinition(DbType.String, "@descripcion_estatus", recarga.descripcionEstatus),
                        new DbParameterDefinition(DbType.String, "@detalle_estatus", recarga.detalleEstatus),
                        new DbParameterDefinition(DbType.String, "@folio_ticket", recarga.folio),
                        new DbParameterDefinition(DbType.Int32, "@id_estatus", recarga.idEstatus),
                        new DbParameterDefinition(DbType.Int32, "@id_saldo_pago", recarga.idSaldoPago),
                        new DbParameterDefinition(DbType.Int32, "@id_recarga", recarga.idRecarga));
                    if (dr.Read())
                    {
                        return new Result<int>(dr.GetInt32(dr.GetOrdinal("id_recarga")), null);
                    }
                    else
                    {
                        return new Result<int>(0, new Error(Errores.SIN_ACTUALIZAR, recarga.telefono, null));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Recarga: Actualizar", e);
                return new Result<int>(0, new Error(Errores.SIN_ACTUALIZAR, recarga.telefono, new Error(e.Message, recarga.telefono)));
            }     
        }
    }
}
