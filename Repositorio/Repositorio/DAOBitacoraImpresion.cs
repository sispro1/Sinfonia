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
    public class DAOBitacoraImpresion  : IBitacoraImpresionDAO
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<BitacoraImpresion> consultaPorReferencia(string referencia)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader dr = conn.ExecuteProcedureReader("spConsultaBitacoraImpresionPorReferencia",
                        new DbParameterDefinition(DbType.String, "@referencia", referencia)))
                    {
                        if (dr.Read())
                        {
                            return new Result<BitacoraImpresion>(crearBitacoraImpresion(dr), null);
                        }
                        else
                        {
                            return new Result<BitacoraImpresion>(null, new Error(Errores.SIN_RESULTADOS, referencia));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Bitacora Impresion: Consulta por referencia", ex);
                return new Result<BitacoraImpresion>(null, new Error(ex.Message, referencia));
            }
        }

        /*public Result<int> guardar(BitacoraImpresion bitacora)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader dr = conn.ExecuteProcedureReader("spGuardaBitacoraImpresion",
                        new DbParameterDefinition(DbType.Int32, "@id_usuario", bitacora.idUsuario),
                        new DbParameterDefinition(DbType.Int32, "@id_modulo", bitacora.idModulo),
                        new DbParameterDefinition(DbType.String, "@referencia", bitacora.referencia)))
                    {
                        if (dr.Read())
                        {
                            return new Result<int>(dr.GetInt32(dr.GetOrdinal("id_bitacora_impresion")), null);
                        }
                        else
                        {
                            return new Result<int>(0, new Error(Errores.SIN_GUARDAR, bitacora.referencia));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Bitacora Impresion: Guardar", ex);
                return new Result<int>(0, new Error(ex.Message, bitacora.referencia));
            }
        }*/

        public Core.Modelos.Result<int> actualizar(Core.Modelos.BitacoraImpresion bitacora)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader dr = conn.ExecuteProcedureReader("spActualizaBitacoraImpresion",
                        new DbParameterDefinition(DbType.Int32, "@id_bitacora_impresion", bitacora.idBitacoraImpresion),
                        new DbParameterDefinition(DbType.Int32, "@id_usuario", bitacora.idUsuario),
                        new DbParameterDefinition(DbType.Int32, "@id_modulo", bitacora.idModulo),
                        new DbParameterDefinition(DbType.String, "@referencia", bitacora.referencia),
                        new DbParameterDefinition(DbType.Int32, "@contador", bitacora.contador)))
                    {
                        if (dr.Read())
                        {
                            return new Result<int>(dr.GetInt32(dr.GetOrdinal("id_bitacora_impresion")), null);
                        }
                        else
                        {
                            return new Result<int>(0, new Error(Errores.SIN_GUARDAR, bitacora.referencia));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Bitacora Impresion: Actualizar", ex);
                return new Result<int>(0, new Error(ex.Message, bitacora.referencia));
            }
        }

        private BitacoraImpresion crearBitacoraImpresion(IDataReader dr)
        {
            int idBitacoraImpresion = dr.GetInt32(dr.GetOrdinal("id_bitacora_impresion"));
            int idUsuario = dr.GetInt32(dr.GetOrdinal("id_usuario"));
            int idModulo = dr.GetInt32(dr.GetOrdinal("id_modulo"));
            String referencia = dr.GetString(dr.GetOrdinal("referencia"));
            int contador = dr.GetInt32(dr.GetOrdinal("contador"));
            DateTime fecha = dr.GetDateTime(dr.GetOrdinal("fecha"));

            return new BitacoraImpresion(idBitacoraImpresion, idUsuario, idModulo, referencia, contador, fecha);
        }
    }
}
