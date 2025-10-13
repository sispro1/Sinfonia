using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Modelos;
using Core.Interfaces.Repositorio;
using System.Data;
using Repositorio.Extensions.DatabaseExtensions;
using Repositorio.Auxiliares;
using Core.Auxiliares;
using Core.Interfaces.Logger;
using System.Data.SqlClient;

namespace Repositorio.Repositorio
{
    public class DAOUsuario : IUsuario
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        Result<Tuple<int, int>> res;
        Result<Tuple<string, string,string>> res2;
        public Result<Usuario> consultarPorNombre(string nombre)
        {
            Result<Usuario> result;
            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.String, "@nombre", nombre),
                                                       new DbParameterDefinition(DbType.String, "@llave", RepositorioConfigs.LLAVE_CODIFICACION)
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaUsuarioPorNombre", dbParametros))
                    {
                        if (reader.Read())
                        {
                            Usuario usuario = obtenerUsuarioDelReader(reader);
                            result = new Result<Usuario>(usuario, null);
                        }
                        else
                        {
                            result = new Result<Usuario>(null, new Error(Errores.SIN_RESULTADOS, "Usuario"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Usuario: Consulta por nombre", ex);
                result = new Result<Usuario>(null, new Error(ex.Message, "Usuario"));
            }
            return result;
        }

        public Result<Usuario> consultarPorClave(string clave)
        {
            Result<Usuario> result;
            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.String, "@clave", clave),
                                                       new DbParameterDefinition(DbType.String, "@llave", RepositorioConfigs.LLAVE_CODIFICACION)
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaUsuarioPorClave", dbParametros))
                    {
                        if (reader.Read())
                        {
                            Usuario usuario = obtenerUsuarioDelReader(reader);
                            result = new Result<Usuario>(usuario, null);
                        }
                        else
                        {
                            result = new Result<Usuario>(null, new Error(Errores.SIN_RESULTADOS, "Usuario"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Usuario: Consulta por clave", ex);
                result = new Result<Usuario>(null, new Error(ex.Message, "Usuario"));
            }
            return result;
        }

        public Result<Usuario> consultarPorId(int id)
        {
            Result<Usuario> result;
            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.String, "@id", id),
                                                       new DbParameterDefinition(DbType.String, "@llave", RepositorioConfigs.LLAVE_CODIFICACION)
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaUsuarioPorId", dbParametros))
                    {
                        if (reader.Read())
                        {
                            Usuario usuario = obtenerUsuarioDelReader(reader);
                            result = new Result<Usuario>(usuario, null);
                        }
                        else
                        {
                            result = new Result<Usuario>(null, new Error(Errores.SIN_RESULTADOS, "Usuario"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Usuario: Consulta por id", ex);
                result = new Result<Usuario>(null, new Error(ex.Message, "Usuario"));
            }
            return result;
        }
        public Result<List<Usuario>> consultarPorPerfil(int perfil)
        {
            Result<List<Usuario>> result = null;
            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.String, "@perfil", perfil),
                                                       new DbParameterDefinition(DbType.String, "@llave", RepositorioConfigs.LLAVE_CODIFICACION)
                                                   };

            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaPorPerfilUsuario", dbParametros))
                    {
                        List<Usuario> lstUsuarios = new List<Usuario>();
                        while (reader.Read())
                        {
                            Usuario usuario = obtenerUsuarioDelReader(reader);
                            lstUsuarios.Add(usuario);
                            result = new Result<List<Usuario>>(lstUsuarios, null);
                        }
                        if (!(lstUsuarios.Count > 0))
                        {
                            result = new Result<List<Usuario>>(null, new Error(Errores.SIN_RESULTADOS, "Usuario"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Usuario: Consulta por perfil", ex);
                result = new Result<List<Usuario>>(null, new Error(ex.Message, "Usuario"));
            }
            return result;
        }
        public Result<List<Usuario>> consultaAuditores(int sucursal)
        {
            Result<List<Usuario>> result = null;
            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.String, "@sucursal", sucursal),
                                                       new DbParameterDefinition(DbType.String, "@llave", RepositorioConfigs.LLAVE_CODIFICACION)
                                                   };

            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaAuditores", dbParametros))
                    {
                        List<Usuario> lstUsuarios = new List<Usuario>();
                        while (reader.Read())
                        {
                            Usuario usuario = obtenerUsuarioDelReader(reader);
                            lstUsuarios.Add(usuario);
                            result = new Result<List<Usuario>>(lstUsuarios, null);
                        }
                        if (!(lstUsuarios.Count > 0))
                        {
                            result = new Result<List<Usuario>>(null, new Error(Errores.SIN_RESULTADOS, "Usuario"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Usuario: Consulta por perfil", ex);
                result = new Result<List<Usuario>>(null, new Error(ex.Message, "Usuario"));
            }
            return result;
        }
        public Result<List<Usuario>> consultarCatalogoCompleto()
        {
            Result<List<Usuario>> result = null;

            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaCatalogoCompletoUsuario", new DbParameterDefinition(DbType.String, "@llave", RepositorioConfigs.LLAVE_CODIFICACION)))
                    {
                        List<Usuario> lstUsuarios = new List<Usuario>();
                        while (reader.Read())
                        {
                            Usuario usuario = obtenerUsuarioDelReader(reader);
                            lstUsuarios.Add(usuario);
                            result = new Result<List<Usuario>>(lstUsuarios, null);
                        }
                        if (!(lstUsuarios.Count > 0))
                        {
                            result = new Result<List<Usuario>>(null, new Error(Errores.SIN_RESULTADOS, "Usuario"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Usuario: Catalogo completo", ex);
                result = new Result<List<Usuario>>(null, new Error(ex.Message, "Usuario"));
            }
            return result;
        }

        public Result<int> guardar(Usuario usuario, string huella, int idUsuarioAutorizo, IUsuarioHuella iUHuella)
        {
            Result<int> result = null;

            using (SqlConnection conn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
            {
                conn.Open();
                SqlTransaction trans = conn.BeginTransaction();
                try
                {
                    int _idUsuario = 0;
                    using (SqlCommand cmd = new SqlCommand("spGuardaUsuario", conn, trans))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@nombreCajero", usuario.nombreCajero);
                        cmd.Parameters.AddWithValue("@nombre", usuario.nombre);
                        cmd.Parameters.AddWithValue("@clave", usuario.clave);
                        cmd.Parameters.AddWithValue("@contrasena", usuario.contrasena);
                        cmd.Parameters.AddWithValue("@idPerfil", usuario.idPerfil);
                        cmd.Parameters.AddWithValue("@idSucursal", usuario.idSucursal);
                        cmd.Parameters.AddWithValue("@idCajaActual", usuario.idCajaActual);
                        cmd.Parameters.AddWithValue("@llave", RepositorioConfigs.LLAVE_CODIFICACION);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int ordIdUsuario = reader.GetOrdinal("id_usuario");
                                _idUsuario = reader.GetInt32(ordIdUsuario);
                            }
                        }
                    }

                    if (_idUsuario > 0)
                    {
                        if (huella != null)
                        {
                            UsuarioHuella uh = new UsuarioHuella(_idUsuario, usuario.idSucursal, huella, idUsuarioAutorizo, true);
                            Result<bool> resUH = iUHuella.guardarHuella(uh, conn, trans);

                            if (resUH.isSuccess())
                            {
                                result = new Result<int>(_idUsuario, null);
                                trans.Commit();
                            }
                            else
                            {
                                result = new Result<int>(0, new Error(resUH.getError()._message, "Usuario"));
                                trans.Rollback();
                            }
                        }
                        else
                        {
                            result = new Result<int>(_idUsuario, null);
                            trans.Commit();
                        }
                    }
                    else
                    {
                        result = new Result<int>(0, new Error(Errores.SIN_GUARDAR, "Usuario"));
                        trans.Rollback();
                    }
                }
                catch (Exception ex)
                {
                    iLogger.LogException("Usuario: Guardar", ex);
                    result = new Result<int>(0, new Error(ex.Message, "Usuario"));
                    if (trans != null)
                        trans.Rollback();
                }
            }
            
            return result;
        }

        public Result<int> actualizar(Usuario usuario, string huella, int idUsuarioAutorizo, IUsuarioHuella iUHuella)
        {
            Result<int> result = null;
            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.String, "@nombreCajero", usuario.nombreCajero),
                                                       new DbParameterDefinition(DbType.String, "@nombre", usuario.nombre),
                                                       new DbParameterDefinition(DbType.String, "@clave", usuario.clave),
                                                       new DbParameterDefinition(DbType.String, "@contrasena", usuario.contrasena),
                                                       new DbParameterDefinition(DbType.Int32, "@idPerfil", usuario.idPerfil),
                                                       new DbParameterDefinition(DbType.Int32, "@idSucursal", usuario.idSucursal),
                                                       new DbParameterDefinition(DbType.Int32, "@idCajaActual", usuario.idCajaActual),
                                                       new DbParameterDefinition(DbType.Boolean, "@activo", usuario.activo),
                                                       new DbParameterDefinition(DbType.String,"@llave",RepositorioConfigs.LLAVE_CODIFICACION)
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spActualizaUsuario", dbParametros))
                    {
                        if (reader.Read())
                        {
                            int _idUsuario = 0;
                            int ordIdUsuario = reader.GetOrdinal("id_usuario");
                            _idUsuario = reader.GetInt32(ordIdUsuario);
                            result = new Result<int>(_idUsuario, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Usuario: Actualizar", ex);
                result = new Result<int>(0, new Error(ex.Message, "Usuario"));
            }
            return result;
        }

        public Result<int> inicioSesion(string clave, string contrasena)
        {
            Result<int> result;
            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.String, "@clave", clave),
                                                       new DbParameterDefinition(DbType.String, "@contrasena", contrasena),
                                                       new DbParameterDefinition(DbType.String,"@llave",RepositorioConfigs.LLAVE_CODIFICACION)
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaUsuarioClaveContrasena", dbParametros))
                    {
                        if (reader.Read())
                        {
                            int _idUsuario = 0;
                            int ordIdUsuario = reader.GetOrdinal("id_usuario");
                            _idUsuario = reader.GetInt32(ordIdUsuario);
                            result = new Result<int>(_idUsuario, null);
                        }
                        else
                        {
                            result = new Result<int>(0, new Error(Errores.SIN_RESULTADOS, "Usuario"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Usuario: Inicio de sesion", ex);
                result = new Result<int>(-1, new Error(ex.Message, "Usuario"));
            }
            return result;
        }



        public Result<bool> validarCambioContrasena(int idUsuario)
        {
            Result<bool> result;
            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.String, "@idUsuario", idUsuario)
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spValidarCambioContrasena", dbParametros))
                    {
                        if (reader.Read())
                        {
                            bool _idUsuario = false;
                            int ordIdUsuario = reader.GetOrdinal("CambioContrasena");
                            _idUsuario = reader.GetBoolean(ordIdUsuario);
                            result = new Result<bool>(_idUsuario, null);
                        }
                        else
                        {
                            result = new Result<bool>(true, new Error(Errores.SIN_RESULTADOS, "Usuario"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Usuario: Inicio de sesion", ex);
                result = new Result<bool>(true, new Error(ex.Message, "Usuario"));
            }
            return result;
        }

        public bool actualizarCambioContrasena(int idUsuario)
        {
            bool result = false;
            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.Int32, "@idUsuario",idUsuario)
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spActualizarCambioContrasena", dbParametros))
                    {
                        if (reader.Read())
                        {
                           
                            int ordIdUsuario = reader.GetOrdinal("cambioContrasena");
                            result = reader.GetBoolean(ordIdUsuario);
                           
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Usuario: Actualizar", ex);
                result = false;
            }
            return result;
        }
        public Result<int> inicioSesionForm(string clave, string contrasena, int idCaja)
        {
            Result<int> result;
            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.String, "@clave", clave),
                                                       new DbParameterDefinition(DbType.String, "@contrasena", contrasena),
                                                       new DbParameterDefinition(DbType.String,"@llave",RepositorioConfigs.LLAVE_CODIFICACION),
                                                       new DbParameterDefinition(DbType.Int32, "@idCaja", idCaja),
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaUsuarioClaveContrasenaForm", dbParametros))
                    {
                        if (reader.Read())
                        {
                            int _idUsuario = 0;
                            int ordIdUsuario = reader.GetOrdinal("id_usuario");
                            _idUsuario = reader.GetInt32(ordIdUsuario);
                            result = new Result<int>(_idUsuario, null);
                        }
                        else
                        {
                            result = new Result<int>(0, new Error(Errores.SIN_RESULTADOS, "Usuario"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Usuario: Inicio de sesion form", ex);
                result = new Result<int>(-1, new Error(ex.Message, "Usuario"));
            }
            return result;
        }
        public Result<Tuple<int, int>> checarInicioSesionForm(string clave, string contrasena, int idCaja)
        {

            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.String, "@clave", clave),
                                                       new DbParameterDefinition(DbType.String, "@contrasena", contrasena),
                                                       new DbParameterDefinition(DbType.String,"@llave",RepositorioConfigs.LLAVE_CODIFICACION),
                                                       new DbParameterDefinition(DbType.Int32, "@idCaja", idCaja),
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaUsuarioClaveContrasenaFormSesionAbierta", dbParametros))
                    {
                        if (reader.Read())
                        {
                            int _idUsuario = 0;
                            int ordIdUsuario = reader.GetOrdinal("id_usuario");
                            int _sesion = 0;
                            int ordSesion = reader.GetOrdinal("sesion");
                            _idUsuario = reader.GetInt32(ordIdUsuario);
                            _sesion = reader.GetInt32(ordSesion);
                            Tuple<int, int> tupla = new Tuple<int, int>(_idUsuario, _sesion);
                            res = new Result<Tuple<int, int>>(tupla, null);
                        }
                        else
                        {
                            Tuple<int, int> tupla = new Tuple<int, int>(0, 0);
                            res = new Result<Tuple<int, int>>(tupla, new Error(Errores.SIN_RESULTADOS, ""));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Usuario: Inicio de sesion form", ex);
                Tuple<int, int> tupla = new Tuple<int, int>(-1, -1);
                res = new Result<Tuple<int, int>>(tupla, new Error(ex.Message, "Usuario"));
            }
            return res;
        }
        public Result<int> cerrarSesion(int idCaja)
        {
            Result<int> result;
            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.String, "@idCaja", idCaja)
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spCerrarSesion", dbParametros))
                    {
                        if (reader.Read())
                        {
                            int id_Caja = 0;
                            int ordIdCaja = reader.GetOrdinal("idCaja");
                            id_Caja = reader.GetInt32(ordIdCaja);
                            result = new Result<int>(id_Caja, null);
                        }
                        else
                        {
                            result = new Result<int>(0, new Error(Errores.SIN_RESULTADOS, "Cerrar Sesion"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Usuario: Cierre de sesion", ex);
                result = new Result<int>(-1, new Error(ex.Message, "Usuario"));
            }
            return result;
        }
        public Result<Tuple<string, string, string>> datosSesion(int idUsuario, int idCaja)
        {

            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.Int32, "@Pidusuario", idUsuario),
                                                       new DbParameterDefinition(DbType.Int32, "@PidCaja", idCaja),
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaDatosSesion", dbParametros))
                    {
                        if (reader.Read())
                        {
                            string sucursal;
                            int ordSucursal = reader.GetOrdinal("sucursal");
                            string usuario;
                            int ordIdUsuario = reader.GetOrdinal("usuario");
                            string caja;
                            int ordCaja = reader.GetOrdinal("caja");
                            usuario = reader.GetString(ordIdUsuario);
                            caja = reader.GetString(ordCaja);
                            sucursal = reader.GetString(ordSucursal);
                            Tuple<string, string, string> tupla = new Tuple<string, string, string>(sucursal, usuario, caja);
                            res2 = new Result<Tuple<string, string, string>>(tupla, null);
                        }
                        else
                        {
                            Tuple<string, string, string> tupla = new Tuple<string, string, string>("--", "--", "--");
                            res2 = new Result<Tuple<string, string,string>>(tupla, new Error(Errores.SIN_RESULTADOS, ""));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Usuario: Inicio de sesion form", ex);
                Tuple<string, string, string> tupla = new Tuple<string, string,string>("--", "--", "--");
                res2 = new Result<Tuple<string, string, string>>(tupla, new Error(ex.Message, "Usuario"));
            }
            return res2;
        }
        private Usuario obtenerUsuarioDelReader(IDataReader reader)
        {
            int _idUsuario;
            string _nombre;
            string _nombreCajero;
            string _clave;
            string _contrasena;
            int _idPerfil;
            int _idSucursal;
            int _idCajaActual;
            DateTime _fechaAlta;
            DateTime _ultimaSesion;
            bool _activo;

            int ordIdUsuario = reader.GetOrdinal("id_usuario");
            int ordnombreCajero = reader.GetOrdinal("nombre_Cajero");
            int ordNombre = reader.GetOrdinal("nombre");
            int ordClave = reader.GetOrdinal("clave");
            int ordContrasena = reader.GetOrdinal("contrasena");
            int ordIdPerfil = reader.GetOrdinal("id_perfil");
            int ordIdSucursal = reader.GetOrdinal("id_sucursal");
            int ordIdCajaActual = reader.GetOrdinal("id_caja_actual");
            int ordFechaAlta = reader.GetOrdinal("fecha_Alta");
            int ordUltimaSesion = reader.GetOrdinal("ultima_sesion");
            int ordActivo = reader.GetOrdinal("activo");

            _idUsuario = reader.GetInt32(ordIdUsuario);
            _nombreCajero = reader.GetString(ordnombreCajero);
            _nombre = reader.GetString(ordNombre);
            _clave = reader.GetString(ordClave);
            _contrasena = reader.GetString(ordContrasena);
            _idPerfil = reader.GetInt32(ordIdPerfil);
            _idSucursal = reader.GetInt32(ordIdSucursal);
            _idCajaActual = reader.GetInt32(ordIdCajaActual);
            _fechaAlta = reader.GetDateTime(ordFechaAlta);
            _ultimaSesion = reader.GetDateTime(ordUltimaSesion);
            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));

            return new Usuario(_idUsuario, _nombre, _clave, _contrasena, _idPerfil, _idSucursal, _idCajaActual,_fechaAlta,_activo, _ultimaSesion,_nombreCajero);
        }

    }
}
