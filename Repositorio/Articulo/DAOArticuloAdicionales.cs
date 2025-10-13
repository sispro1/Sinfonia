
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
    public class DAOArticuloAdicionales : IArticuloAdicionalesABC
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        /// <summary>
        /// Consulta el primer registro de artículo adicionales
        /// </summary>
        /// <returns></returns>
        public Result<ArticuloAdicionales> consultaDefault()
        {
            ArticuloAdicionales a = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaArticuloAdicionalesDefault", 
                        new DbParameterDefinition(DbType.Int16, "@idArticuloAdicionales", 1));
                    if (dr.Read())
                    {
                        a = crearArticuloAdicionales(dr);
                        return new Result<ArticuloAdicionales>(a, null);
                    }
                    
                    else
                    {
                        return new Result<ArticuloAdicionales>(null, new Error(Errores.SIN_RESULTADOS, "default: 1", null));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo Adicionales: Consulta Default", e);
                return new Result<ArticuloAdicionales>(null, new Error(Errores.SIN_RESULTADOS, "default: 1", new Error(e.Message, "default: 1")));
            }          
        }
        /// <summary>
        /// Guarda el registro de artículo adicional y actualiza el id de adicionales en el registro del artículo
        /// </summary>
        /// <param name="a"></param>
        /// <param name="idArticulo"></param>
        /// <returns></returns>
        public Result<int> guardar(ArticuloAdicionales a, int idArticulo)
        {
            IDataReader dr = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    dr = conn.ExecuteProcedureReader("spGuardaArticuloAdicionales",
                        new DbParameterDefinition(DbType.Boolean, "@vendeSinExistencia", a.vendeSinExistencia),
                        new DbParameterDefinition(DbType.Int32, "@cmSuperAncho", a.cmSuperAncho),
                        new DbParameterDefinition(DbType.Int32, "@cmSuperAlto", a.cmSuperAlto),
                        new DbParameterDefinition(DbType.Int32, "@cmSuperLargo", a.cmSuperLargo),
                        new DbParameterDefinition(DbType.Int32, "@cmSuperPeso", a.cmSuperPeso),
                        new DbParameterDefinition(DbType.Int32, "@cmMayoreoAncho", a.cmMayoreoAncho),
                        new DbParameterDefinition(DbType.Int32, "@cmMayoreoAlto", a.cmMayoreoAlto),
                        new DbParameterDefinition(DbType.Int32, "@cmMayoreoLargo", a.cmMayoreoLargo),
                        new DbParameterDefinition(DbType.Int32, "@cmMayoreoPeso", a.cmMayoreoPeso),
                        new DbParameterDefinition(DbType.Boolean, "@pideReceta", a.pideReceta),
                        new DbParameterDefinition(DbType.Boolean, "@sobrePedido", a.sobrePedido),
                        new DbParameterDefinition(DbType.Boolean, "@descontinuado", a.descontinuado),
                        new DbParameterDefinition(DbType.Decimal, "@margenPrecioSugerido", a.precioSugerido),
                        new DbParameterDefinition(DbType.Decimal, "@utilidadMinima", a.utilidadMinima),
                        new DbParameterDefinition(DbType.Boolean, "@esRecarga", a.esRecarga),
                        new DbParameterDefinition(DbType.Int32, "@idArticulo", idArticulo));
                    if (dr.Read())
                    {
                        //a = crearArticuloAdicionales(dr);
                        return new Result<int>(dr.GetInt32(dr.GetOrdinal("id_articulo_adicionales")), null);
                    }
                    else
                    {
                        return new Result<int>(0, new Error(Errores.SIN_GUARDAR, "Articulo Adicionales"));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo Adicionales: Guardar", e);
                return new Result<int>(0, new Error(Errores.SIN_GUARDAR, "Articulo Adicionales", new Error(e.Message, "Articulo Adicionales", null)));
            }            
        }
        /// <summary>
        /// Realiza la edición del registro en artículo adicionales
        /// </summary>
        /// <param name="a"></param>
        /// <returns></returns>
        public Result<int> actualizar(ArticuloAdicionales a)
        {
            IDataReader dr = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    dr = conn.ExecuteProcedureReader("spActualizaArticuloAdicionales",
                        new DbParameterDefinition(DbType.Int32, "@idArticuloAdicionales", a.idArticuloAdicionales),
                        new DbParameterDefinition(DbType.Boolean, "@vendeSinExistencia", a.vendeSinExistencia),
                        new DbParameterDefinition(DbType.Int32, "@cmSuperAncho", a.cmSuperAncho),
                        new DbParameterDefinition(DbType.Int32, "@cmSuperAlto", a.cmSuperAlto),
                        new DbParameterDefinition(DbType.Int32, "@cmSuperLargo", a.cmSuperLargo),
                        new DbParameterDefinition(DbType.Int32, "@cmSuperPeso", a.cmSuperPeso),
                        new DbParameterDefinition(DbType.Int32, "@cmMayoreoAncho", a.cmMayoreoAncho),
                        new DbParameterDefinition(DbType.Int32, "@cmMayoreoAlto", a.cmMayoreoAlto),
                        new DbParameterDefinition(DbType.Int32, "@cmMayoreoLargo", a.cmMayoreoLargo),
                        new DbParameterDefinition(DbType.Int32, "@cmMayoreoPeso", a.cmMayoreoPeso),
                        new DbParameterDefinition(DbType.Boolean, "@pideReceta", a.pideReceta),
                        new DbParameterDefinition(DbType.Boolean, "@sobrePedido", a.sobrePedido),
                        new DbParameterDefinition(DbType.Boolean, "@descontinuado", a.descontinuado),
                        new DbParameterDefinition(DbType.Decimal, "@margenPrecioSugerido", a.precioSugerido),
                        new DbParameterDefinition(DbType.Decimal, "@utilidadMinima", a.utilidadMinima),
                        new DbParameterDefinition(DbType.Boolean, "@esRecarga", a.esRecarga));
                    if (dr.Read())
                    {
                        return new Result<int>(dr.GetInt32(0), null);
                    }
                    else
                    {
                        return new Result<int>(0, new Error(Errores.SIN_ACTUALIZAR, "Articulo Adicionales"));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo Adicionales: Actualizar", e);
                return new Result<int>(0, new Error(Errores.SIN_ACTUALIZAR, "Articulo Adicionales", new Error(e.Message, "Articulo Adicionales", null)));
            }          
        }
        /// <summary>
        /// Consulta el registro de adicionales por el id de adicionales
        /// </summary>
        /// <param name="idArticuloAdicionales"></param>
        /// <returns></returns>
        public Result<ArticuloAdicionales> consultaPorId(int idArticuloAdicionales)
        {
            ArticuloAdicionales a = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaArticuloSAdicionalesPorId",
                        new DbParameterDefinition(DbType.Int16, "@id", idArticuloAdicionales));
                    if (dr.Read())
                    {
                        a = crearArticuloAdicionales(dr);
                        return new Result<ArticuloAdicionales>(a, null);
                    }

                    else
                    {
                        return new Result<ArticuloAdicionales>(null, new Error(Errores.SIN_RESULTADOS, idArticuloAdicionales.ToString(), null));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo Adicionales: Consulta por Id", e);
                return new Result<ArticuloAdicionales>(null, new Error(Errores.SIN_RESULTADOS, idArticuloAdicionales.ToString(), new Error(e.Message, "default: 1")));
            }
        }
        /// <summary>
        /// Consulta el registro de adicionales por el id del artículo
        /// </summary>
        /// <param name="idArticulo"></param>
        /// <returns></returns>
        public Result<ArticuloAdicionales> consultaPorIdArticulo(int idArticulo)
        {
            ArticuloAdicionales a = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaArticuloAdicionalesPorIdArticulo",
                        new DbParameterDefinition(DbType.Int16, "@id", idArticulo));
                    if (dr.Read())
                    {
                        a = crearArticuloAdicionales(dr);
                        return new Result<ArticuloAdicionales>(a, null);
                    }

                    else
                    {
                        return new Result<ArticuloAdicionales>(null, new Error(Errores.SIN_RESULTADOS, idArticulo.ToString(), null));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Articulo Adicionales: Consulta por Id Articulo", e);
                return new Result<ArticuloAdicionales>(null, new Error(Errores.SIN_RESULTADOS, idArticulo.ToString(), new Error(e.Message, "default: 1")));
            }
        }
        /// <summary>
        /// Obtiene los valores del DataReader y crea un objeto ArticuloAdicionales
        /// </summary>
        /// <param name="dr"></param>
        /// <returns></returns>
        private ArticuloAdicionales crearArticuloAdicionales(IDataReader dr)
        {
            int id = dr.GetInt32(dr.GetOrdinal("id_articulo_adicionales"));
            bool vendeSinExistencia = dr.GetByte(dr.GetOrdinal("vende_sin_existencia")) == 1;
            int cmSuperAncho = dr.GetInt32(dr.GetOrdinal("cm_super_ancho"));
            int cmSuperAlto = dr.GetInt32(dr.GetOrdinal("cm_super_alto"));
            int cmSuperLargo = dr.GetInt32(dr.GetOrdinal("cm_super_largo"));
            int cmSuperPeso = dr.GetInt32(dr.GetOrdinal("cm_super_peso"));
            int cmMayoreoAncho = dr.GetInt32(dr.GetOrdinal("cm_mayoreo_ancho"));
            int cmMayoreoAlto = dr.GetInt32(dr.GetOrdinal("cm_mayoreo_alto"));
            int cmMayoreoLargo = dr.GetInt32(dr.GetOrdinal("cm_mayoreo_largo"));
            int cmMayoreoPeso = dr.GetInt32(dr.GetOrdinal("cm_mayoreo_peso"));
            bool pideReceta = dr.GetByte(dr.GetOrdinal("pide_receta")) == 1;
            bool sobrePedido = dr.GetByte(dr.GetOrdinal("sobre_pedido")) == 1;
            bool descontinuado = dr.GetByte(dr.GetOrdinal("descontinuado")) == 1;
            Decimal margenPrecio = dr.GetDecimal(dr.GetOrdinal("margen_precio_sugerido"));
            Decimal utilidadMinima = dr.GetDecimal(dr.GetOrdinal("utilidad_minima"));
            bool esRecarga = dr.GetBoolean(dr.GetOrdinal("es_recarga"));
            bool esServicio = dr.GetBoolean(dr.GetOrdinal("es_servicio"));

            return new ArticuloAdicionales(id, vendeSinExistencia, cmSuperAncho, cmSuperAlto, cmSuperLargo, cmSuperPeso, cmMayoreoAncho, 
            cmMayoreoAlto, cmMayoreoLargo, cmMayoreoPeso, pideReceta, sobrePedido, descontinuado, margenPrecio, utilidadMinima, esRecarga,esServicio);
        }
    }
}
