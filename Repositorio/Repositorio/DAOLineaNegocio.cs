using Core;
using Core.Auxiliares;
using Core.Interfaces.Autorizaciones;
using Core.Interfaces.Logger;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;

namespace Repositorio.Repositorio
{
    public class DAOLineaNegocio :ILineaNegocioABC
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<int> guardar(LineaNegocio linea)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spGuardarLineaDeNegocio", new DbParameterDefinition(DbType.String, "@clave", linea.Clave),
                        new DbParameterDefinition(DbType.String, "@descripcion", linea.Descripcion));

                    if (dr.Read())
                    {
                        linea = crearLineaNegocio(dr);
                        return new Result<int>(linea.IdLineaNegocio,null);
                    }
                    else
                    {
                        return new Result<int>(0, new Error("Error al agregar Linea de Negocio",linea.Clave));
                    } 
                }                               
            }
            catch (Exception e)
            {
                iLogger.LogException("Linea de negocio: Guardar", e);
                return new Result<int>(0, new Error("Error al agregar Linea de Negocio",linea.Clave,new Error(e.Message,linea.Clave)));
            }            
        }

        public Result<LineaNegocio> consultarPorClave(String clave)
        {
            LineaNegocio linea = null;
            try{
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
            {
                IDataReader dr = conn.ExecuteProcedureReader("spConsultaLineaDeNegocioPorClave", new DbParameterDefinition(DbType.String, "@clave", clave));
                if(dr.Read()){
                    linea = crearLineaNegocio(dr);
                    return new Result<LineaNegocio>(linea, null);
                }else{
                    return new Result<LineaNegocio>(null, new Error(Errores.SIN_RESULTADOS,clave));
                }
            }    
            }catch(Exception e){
                iLogger.LogException("Linea de negocio: Consulta por clave", e);
                return new Result<LineaNegocio>(null, new Error(e.Message, clave));
            }
        }

        public Result<LineaNegocio> consultarPorDescripcion(String descripcion)
        {
            LineaNegocio linea = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaLineaDeNegocioPorDescripcion", new DbParameterDefinition(DbType.String, "@descripcion", descripcion));
                    if (dr.Read())
                    {
                        linea = crearLineaNegocio(dr);
                        return new Result<LineaNegocio>(linea, null);
                    }
                    else
                    {
                        return new Result<LineaNegocio>(null, new Error(Errores.SIN_RESULTADOS, descripcion));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Linea de negocio: Consulta por descripcion", e);
                return new Result<LineaNegocio>(null, new Error(e.Message, descripcion));
            }           
        }

        public Result<int> actualizar(LineaNegocio linea, int idLN)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spActualizarLineaDeNegocio", 
                        new DbParameterDefinition(DbType.String, "@id", idLN),
                        new DbParameterDefinition(DbType.String, "@clave", linea.Clave),
                        new DbParameterDefinition(DbType.String, "@descripcion", linea.Descripcion),
                        new DbParameterDefinition(DbType.Boolean, "@activo", linea.Activo));
                    
                    if (dr.Read())
                    {
                        linea = crearLineaNegocio(dr);
                        return new Result<int>(linea.IdLineaNegocio, null);
                    }
                    else
                    {
                        return new Result<int>(0, new Error("No fue posible actualizar la linea de negocio",linea.Clave));
                    }
                }               
            }
            catch (Exception e)
            {
                iLogger.LogException("Linea de negocio: Actualizar", e);
                return new Result<int>(0,new Error(e.Message, linea.Clave));
            }
        }

        public Result<LineaNegocio> buscarPorId(int id)
        {            
            LineaNegocio linea = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaLineaDePagoPorId", new DbParameterDefinition(DbType.Int16, "@id", id));
                    if (dr.Read())
                    {
                        linea = crearLineaNegocio(dr);
                        return new Result<LineaNegocio>(linea, null);
                    }
                    else
                    {
                        return new Result<LineaNegocio>(null, new Error("No se encontraron registros.", id.ToString()));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Linea de negocio: Consultar por id", e);
                return new Result<LineaNegocio>(null, new Error(e.Message, id.ToString()));
            }           
        }

        public Result<List<LineaNegocio>> consultarCatalogoCompleto()
        {
            List<LineaNegocio> list = new List<LineaNegocio>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultarCatalogoCompletoLineaDeNegocio");
                    while (dr.Read())
                    {
                        list.Add(crearLineaNegocio(dr));
                    }
                }

                if (list.Count == 0)
                {
                    return new Result<List<LineaNegocio>>(list, new Error(Errores.SIN_RESULTADOS, "Lista de lineas de negocio"));
                }
                else
                {
                    return new Result<List<LineaNegocio>>(list, null);
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Linea de negocio: Catalogo completo", e);
                return new Result<List<LineaNegocio>>(list, new Error(e.Message, "Lista de lineas de negocio"));
            }
            
        }

        private LineaNegocio crearLineaNegocio(IDataReader dr)
        {
            int IdLineaNegocio = (int)dr.GetValue(0);
            String Clave = dr.GetString(1);
            String Descripcion = dr.GetString(2);
            DateTime FechaAlta = dr.GetDateTime(3);
            bool Activo = dr.GetByte(4) == 1;

            return new LineaNegocio(IdLineaNegocio,Clave,Descripcion,FechaAlta,Activo);
        }
    }
}
