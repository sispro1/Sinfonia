using System;
using System.Data;
using System.Data.SqlClient;

namespace WindowsForms.MovimientosAlmacen
{
    class Conexion
    {
        public class SqlServer
        {
            private SqlConnection con;
            private SqlCommand cmd;
            private SqlDataReader reader;

            public void Conectar()
            {
                try
                {
                    con = new SqlConnection(Core.Auxiliares.CadenaConexionBD.obtenerCadenaConexion());
                    con.Open();
                }
                catch (Exception)
                {
                    throw new Exception("Error en conexión");
                }
            }

            public void Cerrar()
            {
                try
                {
                    if (con != null)
                    {
                        con.Close();
                    }
                }
                catch (Exception)
                {
                    throw new Exception("Error al cerrar conexión");
                }
            }

            public void Command(string sql)
            {
                try
                {
                    cmd = new SqlCommand(sql, con);
                }
                catch (Exception)
                {
                    throw new Exception("Error de command");
                }
            }

            public SqlDataReader consulta_sql(string sql)
            {
                try
                {
                    Command(sql);
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandTimeout = 1500;
                    reader = cmd.ExecuteReader();
                    return reader;
                }
                catch (Exception)
                {
                    throw new Exception("Error en consulta");
                }
            }
        }
    }
}