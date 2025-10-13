using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Interfaces.Articulo;
using Core.Modelos;
using Core.Auxiliares;
using System.Data;
using Repositorio.Extensions.DatabaseExtensions;
using Core.Interfaces.Logger;

namespace Repositorio.Articulo
{
    public class DAOCodigo : ICodigo
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<bool> buscaCodigoEnArticulo(string codigoBarras)
        {
            Result<bool> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaCodigoEquivalenteEnCodigoArticulo", new DbParameterDefinition(DbType.String, "@codigoBarras", codigoBarras)))
                    {
                        if (reader.Read())
                        {
                            int existeInt = reader.GetInt32(reader.GetOrdinal("existe"));
                            bool existe;
                            if (existeInt == 0)
                                existe = false;
                            else
                                existe = true;
                            result = new Result<bool>(existe, null);
                        }
                        else
                        {
                            result = new Result<bool>(false, new Error(Errores.SIN_RESULTADOS, "Artículo Código Equivalente"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Codigo: Busca codigo en articulo", ex);
                result = new Result<bool>(false, new Error(ex.Message, "Artículo Código Equivalente"));
            }
            return result;
        }

        public Result<bool> buscaCodigoEnEquivalente(string codigoBarras)
        {
            Result<bool> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaCodigoEnCodigoEquivalente", new DbParameterDefinition(DbType.String, "@codigoBarras", codigoBarras)))
                    {
                        if (reader.Read())
                        {
                            int existeInt = reader.GetInt32(reader.GetOrdinal("existe"));
                            bool existe;
                            if (existeInt == 0)
                                existe = false;
                            else
                                existe = true;
                            result = new Result<bool>(existe, null);
                        }
                        else
                        {
                            result = new Result<bool>(false, new Error(Errores.SIN_RESULTADOS, "Artículo Código Equivalente"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Codigo: Busca codigo en equivalentes", ex);
                result = new Result<bool>(false, new Error(ex.Message, "Artículo Código Equivalente"));
            }
            return result;
        }

        public Result<bool> buscaCodigoEnArticuloYEquivalente(string codigoBarras)
        {
            Result<bool> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaCodigoEnCodigoArticuloYEquivalente", new DbParameterDefinition(DbType.String, "@codigoBarras", codigoBarras)))
                    {
                        if (reader.Read())
                        {
                            int existeInt = reader.GetInt32(reader.GetOrdinal("existe"));
                            bool existe;
                            if (existeInt == 0)
                                existe = false;
                            else
                                existe = true;
                            result = new Result<bool>(existe, null);
                        }
                        else
                        {
                            result = new Result<bool>(false, new Error(Errores.SIN_RESULTADOS, "Artículo Código Equivalente"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Codigo: Busca codigo en articulo y equivalente", ex);
                result = new Result<bool>(false, new Error(ex.Message, "Artículo Código Equivalente"));
            }
            return result;
        }
    }
}
