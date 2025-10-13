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
    public class DAOSubcategoria :ISubcategoriaABC
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<int> guardar(Subcategoria subcategoria)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spGuardaSubCategoria",
                        new DbParameterDefinition(DbType.Int16, "@idCat", subcategoria.IdCategoria),
                        new DbParameterDefinition(DbType.String, "@clave", subcategoria.Clave),
                        new DbParameterDefinition(DbType.String, "@desc", subcategoria.Descripcion));

                    if (dr.Read())
                    {
                        subcategoria = crearSubcategoria(dr);
                        return new Result<int>(subcategoria.IdSubcategoria, null);
                    }
                    else
                    {
                        return new Result<int>(0, new Error(Errores.SIN_GUARDAR,subcategoria.Clave));
                    }
                }                
            }
            catch (Exception e)
            {
                iLogger.LogException("Subcategoria: Guardar", e);
                return new Result<int>(0, new Error(Errores.SIN_GUARDAR, subcategoria.Clave, new Error(e.Message,subcategoria.Clave)));
            }
        }

        public Result<Subcategoria> consultarPorDescripcion(String descripcion)
        {
            Subcategoria subcategoria = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaSubcategoriaPorDescripcion", new DbParameterDefinition(DbType.String, "@descripcion", descripcion));
                    if (dr.Read())
                    {
                        subcategoria = crearSubcategoria(dr);
                        return new Result<Subcategoria>(subcategoria, null);
                    }
                    else
                    {
                        return new Result<Subcategoria>(null, new Error(Errores.SIN_RESULTADOS, descripcion));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Subcategoria: Consulta por descripcion", e);
                return new Result<Subcategoria>(null, new Error(Errores.SIN_RESULTADOS, descripcion, new Error(e.Message, descripcion)));
            }            
        }

        public Result<Subcategoria> consultarPorClave(String clave)
        {
            Subcategoria subcategoria = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaSubcategoriaPorClave", new DbParameterDefinition(DbType.String, "@clave", clave));
                    if (dr.Read())
                    {
                        subcategoria = crearSubcategoria(dr);
                        return new Result<Subcategoria>(subcategoria, null);
                    }
                    else
                    {
                        return new Result<Subcategoria>(null, new Error(Errores.SIN_RESULTADOS, clave));
                    }
                }
            }catch(Exception e){
                iLogger.LogException("Subcategoria: Consultar por clave", e);
                return new Result<Subcategoria>(null, new Error(Errores.SIN_RESULTADOS, clave, new Error(e.Message, clave)));
            }            
        }

        public Result<int> actualizar(Subcategoria subcategoria)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spActualizaSubcategoria",
                        new DbParameterDefinition(DbType.Boolean, "@activo", subcategoria.Activo),
                        new DbParameterDefinition(DbType.String, "@clave", subcategoria.Clave),
                        new DbParameterDefinition(DbType.String, "@descripcion", subcategoria.Descripcion),
                        new DbParameterDefinition(DbType.Int16, "@idCat", subcategoria.IdCategoria));

                    if (dr.Read())
                    {
                        subcategoria = crearSubcategoria(dr);
                        return new Result<int>(subcategoria.IdSubcategoria, null);
                    }
                    else
                    {
                        return new Result<int>(0, new Error(Errores.SIN_ACTUALIZAR,subcategoria.Clave));
                    }
                }                
            }
            catch (Exception e)
            {
                iLogger.LogException("Subcategoria: Actualizar", e);
                return new Result<int>(0, new Error(Errores.SIN_ACTUALIZAR,subcategoria.Clave,new Error(e.Message,subcategoria.Clave)));
            }
        }

        public Result<List<Subcategoria>> consultarCatalogoCompleto()
        {
            List<Subcategoria> list = new List<Subcategoria>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaCatalogoCompletoSubcategoria");
                    while (dr.Read())
                    {
                        list.Add(crearSubcategoria(dr));
                    }
                }

                if (list.Count == 0)
                {
                    return new Result<List<Subcategoria>>(list, new Error(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo","Subcategoría"), "Lista de Subcategorias"));
                }
                else
                {
                    return new Result<List<Subcategoria>>(list, null);
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Subcategoria: Catalogo completo", e);
                return new Result<List<Subcategoria>>(list, new Error(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo","Subcategoría"), "Lista de Subcategorias", new Error(e.Message, "Lista de Subcategorias")));
            }
            
        }

        public Result<Subcategoria> buscarPorId(int id)
        {
            Subcategoria subcategoria = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaSubcategoriaPorId", new DbParameterDefinition(DbType.Int16, "@id", id));
                    if (dr.Read())
                    {
                        subcategoria = crearSubcategoria(dr);
                        return new Result<Subcategoria>(subcategoria, null);
                    }
                    else
                    {
                        return new Result<Subcategoria>(null, new Error(Errores.SIN_RESULTADOS, id.ToString()));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Subcategoria: Consultar por id", e);
                return new Result<Subcategoria>(null, new Error(Errores.SIN_RESULTADOS, id.ToString(), new Error(e.Message,id.ToString())));
            }            
        }

        private Subcategoria crearSubcategoria(IDataReader dr)
        {
            int IdSubcategoria = (int)dr.GetValue(dr.GetOrdinal("id_subcategoria"));
            int IdCategoria = (int)dr.GetValue(dr.GetOrdinal("id_categoria"));
            String Clave = dr.GetString(dr.GetOrdinal("clave"));
            String Descripcion = dr.GetString(dr.GetOrdinal("descripcion"));
            DateTime FechaAlta = dr.GetDateTime(dr.GetOrdinal("fecha_alta"));
            bool Activo = dr.GetByte(dr.GetOrdinal("activo")) == 1;

            return new Subcategoria(IdSubcategoria, IdCategoria, Clave,Descripcion,FechaAlta,Activo);
        }
    }
}
