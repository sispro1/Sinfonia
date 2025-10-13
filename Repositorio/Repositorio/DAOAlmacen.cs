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
    public class DAOAlmacen : IAlmacenABC
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<int> guardar(Almacen almacen)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spGuardaAlmacen",
                        new DbParameterDefinition(DbType.Int16, "@idSucursal", almacen.IdSucursal),
                        new DbParameterDefinition(DbType.String, "@clave", almacen.Clave),
                        new DbParameterDefinition(DbType.String, "@nombre", almacen.Nombre),
                        new DbParameterDefinition(DbType.Boolean, "@esMayoreo", almacen.EsMayoreo));

                    if (dr.Read())
                    {
                        almacen = crearAlmacen(dr);
                        return new Result<int>(almacen.IdAlmacen, null);
                    }
                    else
                    {
                        return new Result<int>(0, new Error("Error al agregar Almacen", almacen.Clave));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Almacen: Guardar", e);
                return new Result<int>(0, new Error("Error al agregar Almacen", almacen.Clave, new Error(e.Message, almacen.Clave)));
            }
        }

        public Result<Almacen> consultarPorDescripcion(String nombre)
        {
            Almacen almacen = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaAlmacenPorNombre", new DbParameterDefinition(DbType.String, "@nombre", nombre), new DbParameterDefinition(DbType.String, "@sucursal", Sesion.usuario.idSucursal));
                    if (dr.Read())
                    {
                        almacen = crearAlmacen(dr);
                        return new Result<Almacen>(almacen, null);
                    }
                    else
                    {
                        return new Result<Almacen>(null, new Error(Errores.SIN_RESULTADOS, nombre));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Almacen: Comsulta por descripcion", e);
                return new Result<Almacen>(null, new Error(e.Message, nombre));
            }
        }

        public Result<Almacen> consultarPorClave(String clave)
        {
            Almacen almacen = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaAlmacenPorClave", new DbParameterDefinition(DbType.String, "@clave", clave), new DbParameterDefinition(DbType.String, "@sucursal", Sesion.usuario.idSucursal));
                    if (dr.Read())
                    {
                        almacen = crearAlmacen(dr);
                        return new Result<Almacen>(almacen, null);
                    }
                    else
                    {
                        return new Result<Almacen>(null, new Error(Errores.SIN_RESULTADOS, clave));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Almacen: Comsulta por clave", e);
                return new Result<Almacen>(null, new Error(e.Message, clave));
            }
        }

        public Result<int> actualizar(Almacen almacen, int idAlmacen)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spActualizaAlmacen",
                        new DbParameterDefinition(DbType.Int32, "@id", idAlmacen),
                        new DbParameterDefinition(DbType.Boolean, "@activo", almacen.Activo),
                        new DbParameterDefinition(DbType.String, "@nombre", almacen.Nombre),
                        new DbParameterDefinition(DbType.String, "@clave", almacen.Clave),
                        new DbParameterDefinition(DbType.Int16, "@idSucursal", almacen.IdSucursal),
                        new DbParameterDefinition(DbType.Boolean, "@esMayoreo", almacen.EsMayoreo));

                    if (dr.Read())
                    {
                        almacen = crearAlmacen(dr);
                        return new Result<int>(almacen.IdAlmacen, null);
                    }
                    else
                    {
                        return new Result<int>(0, new Error("No se ha podido actualizar el almacen", almacen.Clave));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Almacen: Actualizar", e);
                return new Result<int>(0, new Error("No se ha podido actualizar el almacen", almacen.Clave, new Error(e.Message, almacen.Clave)));
            }
        }

        public Result<List<Almacen>> consultarCatalogoCompleto()
        {
            List<Almacen> list = new List<Almacen>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaCatalogoCompletoAlmacen");
                    while (dr.Read())
                    {
                        list.Add(crearAlmacen(dr));
                    }
                }

                if (list.Count == 0)
                {
                    return new Result<List<Almacen>>(list, new Error(Errores.SIN_RESULTADOS, "Lista completa de Almacenes"));
                }
                else
                {
                    return new Result<List<Almacen>>(list, null);
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Almacen: Catalogo completo", e);
                return new Result<List<Almacen>>(list, new Error(e.Message, "Lista completa de Almacenes"));
            }

        }

        public Result<Almacen> consultarPorId(int id)
        {
            Almacen almacen = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaAlmacenPorId", new DbParameterDefinition(DbType.Int16, "@id", id));
                    if (dr.Read())
                    {
                        almacen = crearAlmacen(dr);
                        return new Result<Almacen>(almacen, null);
                    }
                    else
                    {
                        return new Result<Almacen>(null, new Error(Errores.SIN_RESULTADOS, id.ToString()));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Almacen: Comsulta por id", e);
                return new Result<Almacen>(null, new Error(e.Message, id.ToString()));
            }

        }

        public Result<List<Almacen>> consultarPorSucursal(int id)
        {
            List<Almacen> list = new List<Almacen>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaAlmacenPorSucursal", new DbParameterDefinition(DbType.Int16, "@idSuc", id));
                    while (dr.Read())
                    {
                        list.Add(crearAlmacen(dr));
                    }
                }

                if (list.Count == 0)
                {
                    return new Result<List<Almacen>>(list, new Error(Errores.SIN_RESULTADOS, id.ToString()));
                }
                else
                {
                    return new Result<List<Almacen>>(list, null);
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Almacen: Consulta por sucursal", e);
                return new Result<List<Almacen>>(list, new Error(e.Message, id.ToString()));
            }
        }



        public Result<List<Almacen>> consultarPorSucursalTipoCaja(int idSucursal, int idTipoCaja)
        {

            List<Almacen> list = new List<Almacen>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaAlmacenPorSucursalTipoCaja", new DbParameterDefinition(DbType.Int16, "@idSuc", idSucursal), new DbParameterDefinition(DbType.Int16, "@idTipoCaja", idTipoCaja));
                    while (dr.Read())
                    {
                        list.Add(crearAlmacen(dr));
                    }
                }

                if (list.Count == 0)
                {
                    return new Result<List<Almacen>>(list, new Error(Errores.SIN_RESULTADOS, idSucursal.ToString()));
                }
                else
                {
                    return new Result<List<Almacen>>(list, null);
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Almacen: Consulta por sucursal", e);
                return new Result<List<Almacen>>(list, new Error(e.Message, idSucursal.ToString()));
            }
        }

        public Result<Almacen> consultarPorCaja(int caja)
        {
            Almacen almacen = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaAlmacenPorCaja", new DbParameterDefinition(DbType.Int32, "@caja", caja));
                    if (dr.Read())
                    {
                        almacen = crearAlmacen(dr);
                        return new Result<Almacen>(almacen, null);
                    }
                    else
                    {
                        return new Result<Almacen>(null, new Error(Errores.SIN_RESULTADOS, caja.ToString()));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Almacen: Consulta por caja", e);
                return new Result<Almacen>(null, new Error(e.Message, caja.ToString()));
            }
        }
        public Result<Almacen> consultarAlmacenSuperSucursal(int idSucursal)
        {
            Almacen almacen = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultarAlmacenSuperSucursal",
                        new DbParameterDefinition(DbType.Int32, "@idSucursal", idSucursal));
                    if (dr.Read())
                    {
                        almacen = crearAlmacen(dr);
                        return new Result<Almacen>(almacen, null);
                    }
                    else
                        return new Result<Almacen>(null, new Error(Errores.SIN_RESULTADOS, idSucursal.ToString()));
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Almacen: Consulta almacén super", e);
                return new Result<Almacen>(null, new Error(e.Message, idSucursal.ToString()));
            }
        }
        private Almacen crearAlmacen(IDataReader dr)
        {
            if (string.IsNullOrWhiteSpace(dr.GetString(dr.GetOrdinal("clave"))))
                throw new ArgumentException("El parámetro (Clave) es obligatorio y no puede ser una cadena vacía", dr.GetString(dr.GetOrdinal("clave")));
            if (string.IsNullOrWhiteSpace(dr.GetString(dr.GetOrdinal("nombre"))))
                throw new ArgumentException("El parámetro (Nombre) es obligatorio y no puede ser una cadena vacía", dr.GetString(dr.GetOrdinal("nombre")));
            if (dr.GetDateTime(dr.GetOrdinal("fecha_alta")) == null)
                throw new ArgumentNullException("FechaAlta");

            int IdAlmacen = (int)dr.GetValue(dr.GetOrdinal("id_almacen"));
            int IdSucursal = (int)dr.GetValue(dr.GetOrdinal("id_sucursal"));
            String Nombre = dr.GetString(dr.GetOrdinal("nombre"));
            String Clave = dr.GetString(dr.GetOrdinal("clave"));
            bool EsMayoreo = dr.GetByte(dr.GetOrdinal("es_mayoreo")) == 1;
            DateTime FechaAlta = dr.GetDateTime(dr.GetOrdinal("fecha_alta"));
            bool Activo = dr.GetByte(dr.GetOrdinal("activo")) == 1;

            return new Almacen(IdSucursal, IdAlmacen, Clave, Nombre, EsMayoreo, FechaAlta, Activo);
        }
    }
}
