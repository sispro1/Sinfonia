using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Interfaces.Configuraciones;
using Core.Modelos;
using System.Data;
using Repositorio.Extensions.DatabaseExtensions;
using Core.Auxiliares;
using Core.Interfaces.Logger;

namespace Repositorio.Configuraciones
{
    public class DAOVariableConfiguracion : IVariablesConfiguracion
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        Result<VariableConfiguracion> IVariablesConfiguracion.obtenerVariable(int idSucursal, int idCaja, string nombre)
        {
            VariableConfiguracion variable;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaVariableConfiguracion", new DbParameterDefinition[]{
                        new DbParameterDefinition(DbType.Int32, "@idSucursal", idSucursal),
                        new DbParameterDefinition(DbType.Int32, "@idCaja", idCaja),
                        new DbParameterDefinition(DbType.String, "@nombre", nombre)});
                    if (dr.Read())
                    {
                        int idVariable = dr.GetInt32(dr.GetOrdinal("id_variable"));
                        string valor = dr.GetString(dr.GetOrdinal("valor"));
                        string tipo = dr.GetString(dr.GetOrdinal("tipo"));

                        variable = new VariableConfiguracion(idVariable, idSucursal, idCaja, nombre, valor, tipo);
                        return new Result<VariableConfiguracion>(variable, null);
                    }
                    else
                    {
                        return new Result<VariableConfiguracion>(null, new Error(Errores.SIN_VARIABLE_CONFIGURACION.Replace(":variable",nombre), ""));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Variables configuracion: Obtener variable", e);
                return new Result<VariableConfiguracion>(null, new Error(Errores.SIN_CONSULTA, ""));
            }  
        }
        Result<VariableConfiguracion> IVariablesConfiguracion.obtenerVariableSN(int idSucursal, string nombre)
        {
            VariableConfiguracion variable;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaVariableConfiguracionSN", new DbParameterDefinition[]{
                        new DbParameterDefinition(DbType.Int32, "@idSucursal", idSucursal),
                        new DbParameterDefinition(DbType.String, "@nombre", nombre)});
                    if (dr.Read())
                    {
                        int idVariable = dr.GetInt32(dr.GetOrdinal("id_variable"));
                        string valor = dr.GetString(dr.GetOrdinal("valor"));
                        string tipo = dr.GetString(dr.GetOrdinal("tipo"));

                        variable = new VariableConfiguracion(idVariable, idSucursal, 0, nombre, valor, tipo);
                        return new Result<VariableConfiguracion>(variable, null);
                    }
                    else
                    {
                        return new Result<VariableConfiguracion>(null, new Error(Errores.SIN_VARIABLE_CONFIGURACION.Replace(":variable", nombre), ""));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Variables configuracion: Obtener variable SN", e);
                return new Result<VariableConfiguracion>(null, new Error(Errores.SIN_CONSULTA, ""));
            }
        }



        Result<VariableConfiguracion> IVariablesConfiguracion.obtenerVariableSN(string nombre)
        {
            VariableConfiguracion variable;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaVariableConfiguracionPorNombre", new DbParameterDefinition[]{
                        //new DbParameterDefinition(DbType.Int32, "@idSucursal", idSucursal),
                        new DbParameterDefinition(DbType.String, "@nombre", nombre)});
                    if (dr.Read())
                    {
                        int idVariable = dr.GetInt32(dr.GetOrdinal("id_variable"));
                        string valor = dr.GetString(dr.GetOrdinal("valor"));
                        string tipo = dr.GetString(dr.GetOrdinal("tipo"));
                        int idSucursal = dr.GetInt32(dr.GetOrdinal("id_sucursal"));

                        variable = new VariableConfiguracion(idVariable, idSucursal, 0, nombre, valor, tipo);
                        return new Result<VariableConfiguracion>(variable, null);
                    }
                    else
                    {
                        return new Result<VariableConfiguracion>(null, new Error(Errores.SIN_VARIABLE_CONFIGURACION.Replace(":variable", nombre), ""));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Variables configuracion: Obtener variable SN", e);
                return new Result<VariableConfiguracion>(null, new Error(Errores.SIN_CONSULTA, ""));
            }
        }
        Result<List<VariableConfiguracion>> IVariablesConfiguracion.obtenerVariablesPorCaja(int idSucursal, int idCaja)
        {
            VariableConfiguracion variable;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaVariableConfiguracionPorCaja", new DbParameterDefinition[]{
                        new DbParameterDefinition(DbType.Int32, "@idSucursal", idSucursal),
                        new DbParameterDefinition(DbType.Int32, "@idCaja", idCaja)});

                    List<VariableConfiguracion> lstVariableConfiguracion = new List<VariableConfiguracion>();
                    while (dr.Read())
                    {
                        int idVariable = dr.GetInt32(dr.GetOrdinal("id_variable"));
                        string valor = dr.GetString(dr.GetOrdinal("valor"));
                        string tipo = dr.GetString(dr.GetOrdinal("tipo"));
                        string nombre = dr.GetString(dr.GetOrdinal("nombre"));
                        string desc = dr.GetString(dr.GetOrdinal("descripcion"));

                        variable = new VariableConfiguracion(idVariable, idSucursal, idCaja, nombre, valor, tipo, desc);
                        lstVariableConfiguracion.Add(variable);
                    }
                    return new Result<List<VariableConfiguracion>>(lstVariableConfiguracion, null);
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Variables configuracion: Obtener variables por caja", e);
                return new Result<List<VariableConfiguracion>>(null, new Error(e.Message, "Variable de Configuración"));
            }
        }
        Result<int> IVariablesConfiguracion.guardar(int idVariableConfiguracion, string valor) 
        {
            Result<int> result = new Result<int>(0, null);
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spActualizaVariableConfiguracion",
                        new DbParameterDefinition(DbType.Int32, "@idVariableConfiguracion", idVariableConfiguracion),
                        new DbParameterDefinition(DbType.String, "@valor", valor)))
                    {
                        while (reader.Read())
                        {
                            int _idVC;
                            int ordIdVC = reader.GetOrdinal("id_variable");
                            _idVC = reader.GetInt32(ordIdVC);
                            return new Result<int>(_idVC, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Variables configuracion: Guardar", ex);
                result = new Result<int>(0, new Error(ex.Message, "Variable de Configuracion"));
            }
            return result;
        }


        void IVariablesConfiguracion.guardarN(string nombre, string valor)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (conn.ExecuteProcedureReader("spActualizaVariableConfiguracionN",
                        new DbParameterDefinition(DbType.String, "@nombre", nombre),
                        new DbParameterDefinition(DbType.String, "@valor", valor))) 
                    { 
                    } 
                    
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Variables configuracion: Guardar", ex);
            }
        }




        /// <summary>
        /// Crear las variables de configuracion por default de una caja
        /// </summary>
        /// <param name="idCaja"></param>
        /// <param name="idSucursal"></param>
        /// <returns></returns>
        public Result<int> crearVariablesConfiguracion(int idCaja, int idSucursal)
        {
            Result<int> result = new Result<int>(0, null);
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    int res = conn.ExecuteProcedureNonQuery("spCreaVariablesConfiguracionCaja",
                        new DbParameterDefinition(DbType.Int32, "@idSucursal", idSucursal),
                        new DbParameterDefinition(DbType.Int32, "@idCaja", idCaja));
                    if (res > 0)
                    {
                        return new Result<int>(res, null);
                    }else{
                        return new Result<int>(0, new Error(Errores.VARIABLES_CONFIGURACION, idCaja.ToString()));
                    }
                    
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Variables configuracion: Crear variables de configuracion", ex);
                return new Result<int>(0, new Error(ex.Message, idCaja.ToString()));
            }
        }
        /// <summary>
        /// Crea las variables de configuración por sucursal
        /// </summary>
        /// <param name="idSucursal"></param>
        /// <returns></returns>
        public Result<int> crearVariablesConfiguracionGlobales(int idSucursal)
        {
            Result<int> result = new Result<int>(0, null);
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    int res = conn.ExecuteProcedureNonQuery("spCreaVariablesConfiguracionGlobales",
                        new DbParameterDefinition(DbType.Int32, "@idSucursal", idSucursal));
                    if (res > 0)
                    {
                        return new Result<int>(res, null);
                    }
                    else
                    {
                        return new Result<int>(0, new Error(Errores.VARIABLES_CONFIGURACION, idSucursal.ToString()));
                    }

                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Variables configuracion: Crear variables de configuracion globales", ex);
                return new Result<int>(0, new Error(ex.Message, idSucursal.ToString()));
            }
        }

        /// <summary>
        /// Las variables de configuración globales son las que el valor de la caja es igual a null.
        /// </summary>
        /// <param name="idSucursal"></param>
        /// <returns></returns>
        public Result<List<VariableConfiguracion>> obtenerVariablesGlobales(int idSucursal)
        {
            VariableConfiguracion variable;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaVariableConfiguracionGlobales",
                        new DbParameterDefinition(DbType.Int32, "@idSucursal", idSucursal));

                    List<VariableConfiguracion> lstVariableConfiguracion = new List<VariableConfiguracion>();
                    while (dr.Read())
                    {
                        int idVariable = dr.GetInt32(dr.GetOrdinal("id_variable"));
                        string valor = dr.GetString(dr.GetOrdinal("valor"));
                        string tipo = dr.GetString(dr.GetOrdinal("tipo"));
                        string nombre = dr.GetString(dr.GetOrdinal("nombre"));
                        string desc = dr.GetString(dr.GetOrdinal("descripcion"));

                        variable = new VariableConfiguracion(idVariable, idSucursal, 0, nombre, valor, tipo, desc);
                        lstVariableConfiguracion.Add(variable);
                    }
                    return new Result<List<VariableConfiguracion>>(lstVariableConfiguracion, null);
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Variables configuracion: Obtener variables globales", e);
                return new Result<List<VariableConfiguracion>>(null, new Error(e.Message, "Variable de Configuración"));
            }
        }
    }
}
