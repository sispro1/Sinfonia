using Core.Auxiliares;
using Core.Interfaces.EnlaceBanco;
using Core.Modelos;
using Repositorio.Auxiliares;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Repositorio.EnlaceBanco
{
    public class DAOUsuarioSantander : IUsuarioSantander
    {
        public Result<UsuarioSantander> consultarUsuarioSantander(int idSucursal)
        {
            Result<UsuarioSantander> res;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    DbParameterDefinition[] dbParametros = {
                                                               new DbParameterDefinition(DbType.Int32, "@idSucursal", idSucursal),
                                                               new DbParameterDefinition(DbType.String, "@llave", RepositorioConfigs.LLAVE_CODIFICACION)
                                                   };
                    using (IDataReader dr = conn.ExecuteProcedureReader("spConsultaUsuarioSantander", dbParametros))
                    {
                        if (dr.Read())
                        {
                            string usuario = dr.GetString(dr.GetOrdinal("usuario"));
                            string contrasena = dr.GetString(dr.GetOrdinal("contrasena"));
                            string url = dr.GetString(dr.GetOrdinal("url"));
                            string ccType = dr.GetString(dr.GetOrdinal("ccType"));
                            string operType = dr.GetString(dr.GetOrdinal("operType"));
                            UsuarioSantander uSantander = new UsuarioSantander(idSucursal, usuario, contrasena, url, ccType, operType);
                            res = new Result<UsuarioSantander>(uSantander, null);
                        }
                        else
                        {
                            res = new Result<UsuarioSantander>(null, new Error(Errores.SIN_RESULTADOS, "Consultar Usuario Santander"));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                res = new Result<UsuarioSantander>(null, new Error(e.Message, "Consultar Usuario Snatander"));
            }
            return res;
        }
    }
}
