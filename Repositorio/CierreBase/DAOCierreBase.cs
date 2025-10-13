using Core.Interfaces.CierreBase;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Repositorio.CierreBase
{
    public class DAOCierreBase : ICierreBase
    {
        public Result<string> prevalidarCierre()
        {
            try
            {
                string mensaje = "OK";
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spCierrePrevalidacion");
                    while (dr.Read())
                    {
                        mensaje = dr.GetString(dr.GetOrdinal("resp"));
                    }
                }

                return new Result<string>(mensaje, null);
            }
            catch (Exception e)
            {
                return new Result<string>("No se ha podido validar el cierre", new Error(e.InnerException.Message, e.Message, new Error(e.InnerException.ToString(), e.Message)));
            }
        }

        public Result<string> eliminarOfertas(int config)
        {
            try
            {
                string mensaje = "Ha ocurrido un error";
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spCierreArticuloOferta", new DbParameterDefinition(DbType.Int16, "@ofertasConf", config));                    
                     while (dr.Read())
                    {
                        mensaje = dr.GetString(dr.GetOrdinal("resp"));
                    }
                }

                return new Result<string>(mensaje, null);
            }
            catch (Exception e)
            {
                return new Result<string>("No se ha podido eliminar las ofertas", new Error(e.InnerException.Message,e.Message, new Error(e.InnerException.ToString(), e.Message)));
            } 
        }

        public Result<string> eliminarPromociones(int config)
        {
            try
            {
                string mensaje = "Ha ocurrido un error";
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spCierrePromociones", new DbParameterDefinition(DbType.Int16, "@promosConfig", config));
                    while (dr.Read())
                    {
                        mensaje = dr.GetString(dr.GetOrdinal("resp"));
                    }
                }

                return new Result<string>(mensaje, null);
            }
            catch (Exception e)
            {
                return new Result<string>("No se ha podido eliminar las promociones", new Error(e.InnerException.Message, e.Message, new Error(e.InnerException.ToString(), e.Message)));
            } 
        }

        public Result<string> eliminarBitacoras(int confImpresion, int confAutorizacion)
        {
            try
            {
                string mensaje = "Ha ocurrido un error";
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spCierreBitacoras",
                        new DbParameterDefinition(DbType.Int16, "@bitImpre", confImpresion),
                        new DbParameterDefinition(DbType.Int16, "@bitAuto", confAutorizacion));
                    while (dr.Read())
                    {
                        mensaje = dr.GetString(dr.GetOrdinal("resp"));
                    }
                }

                return new Result<string>(mensaje, null);
            }
            catch (Exception e)
            {
                return new Result<string>("No se ha podido eliminar las bitácoras", new Error(e.InnerException.Message, e.Message, new Error(e.InnerException.ToString(), e.Message)));
            } 
        }

        public Result<string> eliminarPretransferencias(int config)
        {
            try
            {
                string mensaje = "Ha ocurrido un error";
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spCierrePretransferencia",
                        new DbParameterDefinition(DbType.Int16, "@pretransCong", config));
                    while (dr.Read())
                    {
                        mensaje = dr.GetString(dr.GetOrdinal("resp"));
                    }
                }

                return new Result<string>(mensaje, null);
            }
            catch (Exception e)
            {
                return new Result<string>("No se ha podido eliminar las pretransferncias", new Error(e.InnerException.Message, e.Message, new Error(e.InnerException.ToString(), e.Message)));
            }
        }

        public Result<string> eliminarOrdenesCompra(int config)
        {
            try
            {
                string mensaje = "Ha ocurrido un error";
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spCierreOrdenesCompra",
                        new DbParameterDefinition(DbType.Int16, "@ordComConfig", config));
                    while (dr.Read())
                    {
                        mensaje = dr.GetString(dr.GetOrdinal("resp"));
                    }
                }

                return new Result<string>(mensaje, null);
            }
            catch (Exception e)
            {
                return new Result<string>("No se ha podido eliminar las Ordenes de Compra", new Error(e.InnerException.Message, e.Message, new Error(e.InnerException.ToString(), e.Message)));
            }
        }        

        public Result<string> eliminarCotizaciones(int config, DateTime fecha)
        {

            try
            {
                string mensaje = "Ha ocurrido un error";
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spCierreCotizaciones",
                        new DbParameterDefinition(DbType.DateTime, "@fechaAntes", fecha),
                        new DbParameterDefinition(DbType.Int16, "@cotizaConfig", config));
                    while (dr.Read())
                    {
                        mensaje = dr.GetString(dr.GetOrdinal("resp"));
                    }
                }

                return new Result<string>(mensaje, null);
            }
            catch (Exception e)
            {
                return new Result<string>("No se ha podido eliminar las Cotizaciones", new Error(e.InnerException.Message, e.Message, new Error(e.InnerException.ToString(), e.Message)));
            }            
        }

        public Result<string> eliminarPremovimientos()
        {
            try
            {
                string mensaje = "Ha ocurrido un error";
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spCierrePremovimientos");
                    while (dr.Read())
                    {
                        mensaje = dr.GetString(dr.GetOrdinal("resp"));
                    }
                }

                return new Result<string>(mensaje, null);
            }
            catch (Exception e)
            {
                return new Result<string>("No se ha podido eliminar Premovimientos", new Error(e.InnerException.Message, e.Message, new Error(e.InnerException.ToString(), e.Message)));
            }
        }

        public Result<string> eliminarMovimientos()
        {
            try
            {
                string mensaje = "Ha ocurrido un error";
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spCierreMovimientos");
                    while (dr.Read())
                    {
                        mensaje = dr.GetString(dr.GetOrdinal("resp"));
                    }
                }

                return new Result<string>(mensaje, null);
            }
            catch (Exception e)
            {
                return new Result<string>("No se ha podido eliminar Movimientos", new Error(e.InnerException.Message, e.Message, new Error(e.InnerException.ToString(), e.Message)));
            } 
        }

        public Result<string> eliminarArticulosInactivos(int config)
        {
            try
            {
                string mensaje = "Ha ocurrido un error";
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spCierreArticulosInactivos",
                       new DbParameterDefinition(DbType.Int16, "@artConfig", config));
                    while (dr.Read())
                    {
                        mensaje = dr.GetString(dr.GetOrdinal("resp"));
                    }
                }

                return new Result<string>(mensaje, null);
            }
            catch (Exception e)
            {
                return new Result<string>("No se ha podido eliminar Articulos Inactivos", new Error(e.InnerException.Message, e.Message, new Error(e.InnerException.ToString(), e.Message)));
            }
        }
    }
}
