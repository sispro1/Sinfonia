using Core;
using Core.Auxiliares;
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
    public class DAOSucursal: ISucursal
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<int> guardar(Sucursal sucursal)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spGuardarSucursal",
                        new DbParameterDefinition(DbType.String, "@clave", sucursal.ClaveSucursal),
                        new DbParameterDefinition(DbType.String, "@nombre", sucursal.Nombre),
                        new DbParameterDefinition(DbType.String, "@idZona", sucursal.IdZona),
                        new DbParameterDefinition(DbType.String, "@ip", sucursal.DireccionIp),
                        new DbParameterDefinition(DbType.String, "@nombreBD", sucursal.NombreBD),
                        new DbParameterDefinition(DbType.String, "@usuarioBD", sucursal.UsuarioBD),
                        new DbParameterDefinition(DbType.String, "@contrasena", sucursal.Password),
                        new DbParameterDefinition(DbType.String, "@afiliacionBancomer", sucursal.AfiliacionBancomer)))
                    {
                        if (reader.Read())
                        {
                            sucursal = crearSucursal(reader);
                            return new Result<int>(sucursal.IdSucursal, null);
                        }
                        else
                        {
                            return new Result<int>(0, new Error("Error al agregar Sucursal", sucursal.ClaveSucursal));
                        }
                    }                    
                }                
            }
            catch (Exception e)
            {
                iLogger.LogException("Sucursal: Guardar", e);
                return new Result<int>(0, new Error("Error al agregar Sucursal", sucursal.ClaveSucursal, new Error(e.Message, sucursal.ClaveSucursal, null)));
            }            
        }

        public Result<Sucursal> consultarPorDescripcion(String descripcion)
        {
            Sucursal sucursal = new Sucursal();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultarSucursalPorDescripcion", new DbParameterDefinition(DbType.String, "@nombre", descripcion));
                    if (dr.Read())
                    {
                        sucursal = crearSucursal(dr);
                        return new Result<Sucursal>(sucursal, null);
                    }
                    else
                    {
                        return new Result<Sucursal>(null, new Error(Errores.SIN_RESULTADOS, descripcion));
                    }
                }  
            }
            catch (Exception e)
            {
                iLogger.LogException("Sucursal: Consultar por descripcion", e);
                return new Result<Sucursal>(null, new Error(e.Message, descripcion));
            }   
                  
        }

        public Result<Sucursal> consultarPorClave(String clave)
        {
            Sucursal sucursal = new Sucursal();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultarSucursalPorClave", new DbParameterDefinition(DbType.String, "@clave", clave));
                    if (dr.Read())
                    {
                        sucursal = crearSucursal(dr);
                        return new Result<Sucursal>(sucursal, null);
                    }
                    else
                    {
                        return new Result<Sucursal>(null, new Error(Errores.SIN_RESULTADOS, clave, null));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Sucursal: Consulta por clave", e);
                return new Result<Sucursal>(null, new Error(e.Message, clave));
            }            
        }

        public Result<int> actualizar(Sucursal sucursal)
        {
            Result<int> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spActualizarSucursal",
                        new DbParameterDefinition(DbType.String, "@nombre", sucursal.Nombre),
                        new DbParameterDefinition(DbType.Int32, "@idZona", sucursal.IdZona),
                        new DbParameterDefinition(DbType.String, "@ip", sucursal.DireccionIp),
                        new DbParameterDefinition(DbType.String, "@nombreBD", sucursal.NombreBD),
                        new DbParameterDefinition(DbType.String, "@usuarioBD", sucursal.UsuarioBD),
                        new DbParameterDefinition(DbType.String, "@contrasena", sucursal.Password),
                        new DbParameterDefinition(DbType.String, "@clave", sucursal.ClaveSucursal),
                        new DbParameterDefinition(DbType.Byte, "@activo", sucursal.Activo),
                        new DbParameterDefinition(DbType.String, "@afiliacionBancomer", sucursal.AfiliacionBancomer)))
                    {
                        while (reader.Read())
                        {
                            int _idSucursal;
                            int ordIdSucursal = reader.GetOrdinal("id_sucursal");
                            _idSucursal = reader.GetInt32(ordIdSucursal);
                            result = new Result<int>(_idSucursal, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Sucursal: Actualizar", ex);
                result = new Result<int>(0, new Error(ex.Message, "Sucursal"));
            }
            return result;
        }

        public Result<List<Sucursal>> consultarCatalogoCompleto()
        {
            List<Sucursal> list = new List<Sucursal>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultarCatalogoCompletoSucursal");
                    while (dr.Read())
                    {
                        list.Add(crearSucursal(dr));
                    }
                }

                if (list.Count == 0)
                {
                    return new Result<List<Sucursal>>(list, new Error(Errores.SIN_RESULTADOS, "Consulta catalogo completo Sucursal"));
                }
                else
                {
                    list = list.OrderBy(s => s.Nombre).ToList();
                    return new Result<List<Sucursal>>(list, null);
                } 
            }
            catch (Exception e)
            {
                iLogger.LogException("Sucursal: Catalogo completo", e);
                return new Result<List<Sucursal>>(list, new Error(e.Message, "Consulta catalogo completo Sucursal"));
            }
            
        }

        public Result<Sucursal> consultarPorId(int id)
        {
            Sucursal sucursal = new Sucursal();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultarSucursalPorId", new DbParameterDefinition(DbType.Int16, "@id", id));
                    if (dr.Read())
                    {
                        sucursal = crearSucursal(dr);
                        return new Result<Sucursal>(sucursal, null);
                    }
                    else
                    {
                        return new Result<Sucursal>(null, new Error(Errores.SIN_RESULTADOS, id.ToString()));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Sucursal: Consulta por id", e);
                return new Result<Sucursal>(null, new Error(e.Message, id.ToString()));
            }
            
        }

        private Sucursal crearSucursal(IDataReader dr)
        {
            int IdSucursal = (int)dr.GetValue(dr.GetOrdinal("id_sucursal"));
            String ClaveSucursal = dr.GetValue(dr.GetOrdinal("clave_sucursal")).ToString();
            String DireccionIp = dr.GetValue(dr.GetOrdinal("direccion_ip")).ToString();
            DateTime FechaAlta = (DateTime)dr.GetValue(dr.GetOrdinal("fecha_alta"));
            int IdZona = (int)dr.GetValue(dr.GetOrdinal("id_zona"));
            String Nombre = dr.GetValue(dr.GetOrdinal("nombre")).ToString();
            String NombreBD = dr.GetValue(dr.GetOrdinal("nombre_bd")).ToString();
            String Password = dr.GetValue(dr.GetOrdinal("contrasena")).ToString();
            String UsuarioBD = dr.GetValue(dr.GetOrdinal("usuario_bd")).ToString();
            bool Activo = dr.GetValue(dr.GetOrdinal("activo")).ToString() == "1";
            String AfiliacionBancomer = dr.GetValue(dr.GetOrdinal("afiliacion_bancomer")).ToString();

            return new Sucursal(IdSucursal, ClaveSucursal, Nombre, IdZona, DireccionIp, NombreBD, UsuarioBD, Password, FechaAlta, Activo, AfiliacionBancomer);
        }

    }
}
