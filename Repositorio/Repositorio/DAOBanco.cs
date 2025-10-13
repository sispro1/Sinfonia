using Core;
using Core.Auxiliares;
using Core.Interfaces.Autorizaciones;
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
    public class DAOBanco :IBancoABC
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<int> guardar(Banco banco)
        {
            IDataReader dr = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    dr = conn.ExecuteProcedureReader("spGuardarBanco",
                        new DbParameterDefinition(DbType.String, "@descripcion", banco.descripcion),
                        new DbParameterDefinition(DbType.Boolean, "@puntoVenta", banco.enPuntoVenta));

                    if (dr.Read())
                    {
                        banco = crearBanco(dr);
                        return new Result<int>(banco.idBanco, null);
                    }
                    else
                    {
                        return new Result<int>(0, new Error("Error al agregar Banco", banco.descripcion));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Banco: Guardar", e);
                return new Result<int>(0, new Error("Error al agregar Banco", banco.descripcion, new Error(e.Message, banco.descripcion)));
            }
        }

        public Result<Banco> consultarPorDescripcion(String descripcion)
        {
            Banco banco = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultarBancoPorDescripcion", new DbParameterDefinition(DbType.String, "@descripcion", descripcion));
                    if (dr.Read())
                    {
                        banco = crearBanco(dr);
                        return new Result<Banco>(banco, null);
                    }
                    else
                    {
                        return new Result<Banco>(null, new Error(Errores.SIN_RESULTADOS, descripcion));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Banco: Consulta por descripcion", e);
                return new Result<Banco>(null, new Error(e.Message, descripcion));
            }

        }

        public Result<int> actualizar(Banco banco)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spActualizarBanco",
                        new DbParameterDefinition(DbType.Boolean, "@activo", banco.activo),
                        new DbParameterDefinition(DbType.String, "@desc", banco.descripcion),
                        new DbParameterDefinition(DbType.Boolean, "@enPuntoVenta", banco.enPuntoVenta));

                    if (dr.Read())
                    {
                        banco = crearBanco(dr);
                        return new Result<int>(banco.idBanco, null);
                    }
                    else
                    {
                        return new Result<int>(0, new Error("No se ha podido actualizar banco", banco.descripcion));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Banco: Actualizar", e);
                return new Result<int>(0, new Error("No se ha podido actualizar banco", banco.descripcion, new Error(e.Message, banco.descripcion)));
            }
        }

        public Result<List<Banco>> consultarCatalogoCompleto()
        {
            List<Banco> list = new List<Banco>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaCatalogoCompletoBanco");
                    while (dr.Read())
                    {
                        list.Add(crearBanco(dr));
                    }
                }

                if (list.Count == 0)
                {
                    return new Result<List<Banco>>(list, new Error(Errores.SIN_RESULTADOS, "Lista completa de Bancos"));
                }
                else
                {
                    return new Result<List<Banco>>(list, null);
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Banco: Cataogo completo", e);
                return new Result<List<Banco>>(list, new Error(e.Message, "Lista completa de Bancos"));
            }

        }

        public Result<Banco> buscarPorId(int id)
        {
            Banco banco = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultarBancoPorId", new DbParameterDefinition(DbType.Int16, "@id", id));
                    if (dr.Read())
                    {
                        banco = crearBanco(dr);
                        return new Result<Banco>(banco, null);
                    }
                    else
                    {
                        return new Result<Banco>(null, new Error(Errores.SIN_RESULTADOS, id.ToString()));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Banco: Buscar por id", e);
                return new Result<Banco>(null, new Error(e.Message, id.ToString()));
            }
        }

        private Banco crearBanco(IDataReader dr)
        {
            int idBanco = (int)dr.GetValue(dr.GetOrdinal("id_banco"));
            String descripcion = dr.GetString(dr.GetOrdinal("descripcion"));
            bool enPuntoVenta = dr.GetByte(dr.GetOrdinal("en_punto_venta")) == 1;
            DateTime fechaAlta = dr.GetDateTime(dr.GetOrdinal("fecha_alta"));
            bool activo = dr.GetByte(dr.GetOrdinal("activo")) == 1;

            return new Banco(idBanco, descripcion, enPuntoVenta, fechaAlta, activo);

        }
    }
}
