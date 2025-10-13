using Core.Auxiliares;
using Core.Interfaces.Articulo;
using Core.Interfaces.Logger;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Repositorio.Articulo
{
    public class DAOArticuloSucursalMayoreo: IArticuloSucursalMayoreoABC
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<bool> eliminar(ArticuloSucursalMayoreo a)
        {
            int res = 0;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    res = conn.ExecuteProcedureNonQuery("spEliminaArticuloSucursalMayoreo",
                        new DbParameterDefinition(DbType.Int16, "@id", a.idArticuloSucursalMayoreo));
                }

                return new Result<bool>(res == 1, null);
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo Sucursal Mayoreo: Eliminar", e);
                return new Result<bool>(false, new Error(Errores.SIN_ELIMINAR, a.idArticuloSucursalMayoreo.ToString(), new Error(e.Message, a.idArticuloSucursalMayoreo.ToString())));
            }   
        }

        public Result<int> guardar(ArticuloSucursalMayoreo a)
        {
            IDataReader dr = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    dr = conn.ExecuteProcedureReader("spGuardaArticuloSucursalMayoreo",
                        new DbParameterDefinition(DbType.Int16, "@idArticulo", a.idArticulo),
                        new DbParameterDefinition(DbType.Int16, "@idSucursal", a.idSucursal));
                    if (dr.Read())
                    {
                        //a = crearArticuloSucursalMayoreo(dr);
                        return new Result<int>(dr.GetInt32(dr.GetOrdinal("id_articulo_sucursal_mayoreo")), null);
                    }
                    else
                    {
                        return new Result<int>(0, new Error(Errores.SIN_GUARDAR, a.idSucursal.ToString()));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo Sucursal Mayoreo: Guardar", e);
                return new Result<int>(0, new Error(Errores.SIN_GUARDAR, a.idSucursal.ToString(), new Error(e.Message, a.idSucursal.ToString(), null)));
            }  
        }

        public Result<DataTable> consultaPorArticulo(int idArticulo)
        {
            Result<DataTable> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (DataTable dt = conn.ExecuteProcedureDataTable("spConsultaArticuloSucursalMayoreoPorArticulo",
                        new DbParameterDefinition(DbType.Int16, "@idArticulo", idArticulo)))
                    {
                        result = new Result<DataTable>(dt, null);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Articulo Sucursal Mayoreo: Consultar por articulo", ex);
                result = new Result<DataTable>(null, new Error(ex.Message, idArticulo.ToString()));
            }
            return result;
        }

        private ArticuloSucursalMayoreo crearArticuloSucursalMayoreo(IDataReader dr){
            int idSucursal = dr.GetInt32(dr.GetOrdinal("id_sucursal"));
            int idArticulo = dr.GetInt32(dr.GetOrdinal("id_articulo"));
            int idArticuloSucursalMayoreo = dr.GetInt32(dr.GetOrdinal("id_articulo_sucursal_mayoreo"));

            return new ArticuloSucursalMayoreo(idArticuloSucursalMayoreo,idArticulo,idSucursal);
        }
    }
}
