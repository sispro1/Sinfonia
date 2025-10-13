using Core.Auxiliares;
using Core.Interfaces.Autorizaciones;
using Core.Interfaces.Logger;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Repositorio.Autorizaciones
{
    public class DAOAutorizacion : IAutorizacion
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<Autorizacion> tienePermiso(Core.Auxiliares.EsquemaModulos modulo, Core.Auxiliares.EsquemaPermisos permiso, int idPerfil)
        {
            Result<Autorizacion> result;
            
            string mensaje;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    DbParameterDefinition []parametros = new DbParameterDefinition[3];
                    parametros[0] = new DbParameterDefinition(DbType.Int32, "@idModulo", (int)modulo);
                    parametros[1] = new DbParameterDefinition(DbType.Int32, "@idPermiso", (int)permiso);
                    parametros[2] = new DbParameterDefinition(DbType.Int32, "@idPerfil", idPerfil);
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaAutorizacion", parametros))
                    {
                        if (reader.Read())
                        {
                            int _tienePermiso;
                            
                            int ordAutorizacion = reader.GetOrdinal("autorizacion");

                            _tienePermiso = reader.GetInt32(ordAutorizacion);
                            bool b = (_tienePermiso == 1);

                            result = new Result<Autorizacion>(new Autorizacion(b, false, "", 0, idPerfil, false), null);
                        }
                        else
                        {
                            mensaje = "No se encontraron registros.";
                            result = new Result<Autorizacion>(new Autorizacion(false, false, "", 0, idPerfil, false), new Error(mensaje, "Autorizacion"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Autorizacion: Tiene Permiso", ex);
                mensaje = ex.Message;
                result = new Result<Autorizacion>(null, new Error(mensaje, "Autorizacion"));
            }
            return result;
        }



        public Result<int> guardarAutorizacion(int idUsuario, int idPermiso, int idModulo, int idPerfil, int idCaja, bool conHuella)
        {
            Result<int> result;

            string mensaje;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    DbParameterDefinition[] parametros = new DbParameterDefinition[] {
                        new DbParameterDefinition(DbType.Int32, "@idUsuario", idUsuario),
                        new DbParameterDefinition(DbType.Int32, "@idPermiso", idPermiso),      
                        new DbParameterDefinition(DbType.Int32, "@idModulo", idModulo),
                        new DbParameterDefinition(DbType.Int32, "@idPerfil", idPerfil),
                        new DbParameterDefinition(DbType.Int32, "@idCaja", idCaja),
                        new DbParameterDefinition(DbType.Boolean, "@conHuella", conHuella)
                    };

                    using (IDataReader reader = conn.ExecuteProcedureReader("spGuardarAutorizacion", parametros))
                    {
                        if (reader.Read())
                        {
                            int _idAutorizacion = reader.GetInt32(reader.GetOrdinal("id_autorizacion"));

                            result = new Result<int>(_idAutorizacion, null);
                        }
                        else
                        {
                            mensaje = Errores.SIN_GUARDAR;
                            result = new Result<int>(-1, new Error(mensaje, "Guardar Autorizacion"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Autorizacion: Guardar", ex);
                mensaje = ex.Message;
                result = new Result<int>(-1, new Error(mensaje, "Guardar Autorizacion"));
            }
            return result;
        }


        public int permisosVerRotativo()
        {
            int result=0;

            string mensaje;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                  

                    using (IDataReader reader = conn.ExecuteProcedureReader("spObtenerVerRotativo"))
                    {
                        if (reader.Read())
                        {
                            int _idAutorizacion = reader.GetInt32(reader.GetOrdinal("valor"));

                            result =_idAutorizacion;
                        }
                        
                    }
                }
            }
            catch (Exception ex)
            {
            
                result = 0;
            }
            return result;
        }



        public Result<List<PermisoVerMovAlmacen>> permisosVerMovimientosAlmacen(int idPerfil)
        {
            Result<List<PermisoVerMovAlmacen>> result;
            List<PermisoVerMovAlmacen> lista = new List<PermisoVerMovAlmacen>();
            string mensaje;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaMovimientosQuePuedeVer", new DbParameterDefinition(DbType.Int32, "@idPerfil", idPerfil)))
                    {
                        bool registros = false;
                        while(reader.Read())
                        {
                            registros = true;
                            int idModulo = reader.GetInt32(reader.GetOrdinal("idModulo"));
                            int idMovimiento = reader.GetInt32(reader.GetOrdinal("idMovimientoTipo"));
                            int tienePermiso = reader.GetInt32(reader.GetOrdinal("tienePermiso"));


                            lista.Add(new PermisoVerMovAlmacen(idModulo, idMovimiento, tienePermiso == 1));
                        }
                        if (registros)
                        {
                            result = new Result<List<PermisoVerMovAlmacen>>(lista, null);
                        }
                        else {
                            mensaje = "No se encontraron registros.";
                            result = new Result<List<PermisoVerMovAlmacen>>(null, new Error(mensaje, "Autorizacion"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Autorización: Permisos para ver movimientos almacen menu", ex);
                mensaje = ex.Message;
                result = new Result<List<PermisoVerMovAlmacen>>(null, new Error(mensaje, "Autorizacion"));
            }
            return result;
        }
    }
}
