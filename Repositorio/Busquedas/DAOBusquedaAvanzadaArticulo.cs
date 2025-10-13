using Core.Auxiliares;
using Core.Interfaces.Catalogo;
using Core.Interfaces.Logger;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Repositorio.Busquedas
{
    public class DAOBusquedaAvanzadaArticulo : IBusquedaAvanzadaArticulo
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<DataTable> consultaPorClaveNombreCodigo(string comodin)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using(DataTable dt = conn.ExecuteProcedureDataTable("spConsultaArticuloPorClaveNombreCodigo",
                        new DbParameterDefinition(DbType.String, "@comodin", comodin.Trim())))
                    {
                        return new Result<DataTable>(dt, null);
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Busqueda Avanzada Articulo: Consulta por clave, nombre y codigo", e);
                return new Result<DataTable>(null, new Error(Errores.SIN_RESULTADOS, comodin, new Error(e.Message, comodin)));
            }
        }

        public Result<DataTable> consultaPorClaveNombreCodigo(string comodin, int idProveedor)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (DataTable dt = conn.ExecuteProcedureDataTable("spConsultaArticuloPorClaveNombreCodigoProveedor",
                        new DbParameterDefinition(DbType.String, "@comodin", comodin),
                        new DbParameterDefinition(DbType.Int32, "@idProveedor", idProveedor)))
                    {
                        return new Result<DataTable>(dt, null);
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Busqueda Avanzada Articulo: Consulta por clave, nombre y codigo", e);
                return new Result<DataTable>(null, new Error(Errores.SIN_RESULTADOS, comodin, new Error(e.Message, comodin)));
            }
        }

        public Result<DataTable> consultaExistenciasPorSucursal(int idArticulo, int idSucursal)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (DataTable dt = conn.ExecuteProcedureDataTable("spConsultaArticuloExistenciaPorSucursal",
                        new DbParameterDefinition(DbType.Int32, "@id_articulo", idArticulo),
                        new DbParameterDefinition(DbType.Int32, "@id_sucursal", idSucursal)))
                    {
                        return new Result<DataTable>(dt, null);
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Busqueda Avanzada Articulo: Consulta existencia", e);
                return new Result<DataTable>(null, new Error(Errores.SIN_RESULTADOS, idArticulo.ToString(), new Error(e.Message, idArticulo.ToString())));
            }
        }

        public Result<DataTable> consultaPreciosPorArticulo(int idArticulo, decimal iva, decimal ieps)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (DataTable dt = conn.ExecuteProcedureDataTable("spConsultaArticuloPrecioPorArticuloDataTable",
                        new DbParameterDefinition(DbType.Int32, "@id_articulo", idArticulo),
                        new DbParameterDefinition(DbType.Decimal, "@iva", iva),
                        new DbParameterDefinition(DbType.Decimal, "@ieps", ieps)))
                    {
                        return new Result<DataTable>(dt, null);
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Busqueda Avanzada Articulo: Consulta precios", e);
                return new Result<DataTable>(null, new Error(Errores.SIN_RESULTADOS, idArticulo.ToString(), new Error(e.Message, idArticulo.ToString())));
            }
        }
    }
}
