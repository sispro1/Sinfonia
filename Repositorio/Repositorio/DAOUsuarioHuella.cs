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
    public class DAOUsuarioHuella : IUsuarioHuella
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();

        public Result<bool> guardarHuella(UsuarioHuella usuarioHuella, SqlConnection sqlConn, SqlTransaction sqlTrans)
        {
            try
            {
                using (SqlCommand sqlCmd = new SqlCommand("spGuardarUsuarioHuella", sqlConn, sqlTrans))
                {
                    sqlCmd.CommandType = System.Data.CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@idUsuario", usuarioHuella.idUsuario);
                    sqlCmd.Parameters.AddWithValue("@idSucursal", usuarioHuella.idSucursal);
                    sqlCmd.Parameters.AddWithValue("@huella", usuarioHuella.huella);
                    sqlCmd.Parameters.AddWithValue("@idUsuarioAlta", usuarioHuella.idUsuarioAlta);
                    sqlCmd.Parameters.AddWithValue("@activa", usuarioHuella.activa);

                    int filasAfectadas = sqlCmd.ExecuteNonQuery();
                    if (filasAfectadas > 0)
                        return new Result<bool>(true, null);
                    else
                        return new Result<bool>(false, new Error(Errores.SIN_GUARDAR, "UsuarioHuella: Guardar"));
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("UsuarioHuella: Guardar", e);
                return new Result<bool>(false, new Error(e.Message, "UsuarioHuella: Guardar"));
            }
        }

        public Result<UsuarioHuella> obtenerHuella(int idUsuario)
        {
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spObtenerUsuarioHuella", new DbParameterDefinition(DbType.Int32, "@idUsuario", idUsuario)))
                    {
                        if (reader.Read())
                        {
                            int idUsuarioHuella = reader.GetInt32(reader.GetOrdinal("id_usuario_huella"));
                            int idUsu = reader.GetInt32(reader.GetOrdinal("id_usuario"));
                            int idSucursal = reader.GetInt32(reader.GetOrdinal("id_sucursal"));
                            string huella = reader.GetString(reader.GetOrdinal("huella"));
                            DateTime fechaAlta = reader.GetDateTime(reader.GetOrdinal("fecha_alta"));
                            int idUsuarioAlta = reader.GetInt32(reader.GetOrdinal("id_usuario_alta"));
                            bool activa = reader.GetBoolean(reader.GetOrdinal("activa"));
                            UsuarioHuella uh = new UsuarioHuella(idUsuarioHuella, idUsu, idSucursal, huella, fechaAlta, idUsuarioAlta, activa);

                            return new Result<UsuarioHuella>(uh, null);
                        }
                        else
                        {
                            return new Result<UsuarioHuella>(null, new Error(Errores.SIN_RESULTADOS, "UsuarioHUella: ObtenerHuella"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("UsuarioHUella: ObtenerHuella", ex);
                return new Result<UsuarioHuella>(null, new Error(ex.Message, "UsuarioHUella: ObtenerHuella"));
            }
        }

        public Result<bool> actualizarHuella(UsuarioHuella usuarioHuella)
        {
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
                {
                    sqlConn.Open();
                    using (SqlCommand sqlCmd = new SqlCommand("spActualizarUsuarioHuella", sqlConn))
                    {
                        sqlCmd.CommandType = System.Data.CommandType.StoredProcedure;
                        sqlCmd.Parameters.AddWithValue("@idUsuario", usuarioHuella.idUsuario);
                        sqlCmd.Parameters.AddWithValue("@idSucursal", usuarioHuella.idSucursal);
                        sqlCmd.Parameters.AddWithValue("@huella", usuarioHuella.huella);
                        sqlCmd.Parameters.AddWithValue("@idULog", usuarioHuella.idUsuarioAlta);

                        int filasAfectadas = sqlCmd.ExecuteNonQuery();
                        if (filasAfectadas > 0)
                            return new Result<bool>(true, null);
                        else
                            return new Result<bool>(false, new Error(Errores.SIN_GUARDAR, "UsuarioHuella: Actualizar"));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("UsuarioHuella: Actualizar", e);
                return new Result<bool>(false, new Error(e.Message, "UsuarioHuella: Actualizar"));
            }
        }
    }
}
