using System;
using System.Data;
using System.Data.SqlClient;

namespace Reportes
{
    class Conexion
    {
        public class SqlServer
        {
            private SqlConnection con;
            private SqlCommand cmd;
            private SqlDataReader reader;
            private SqlTransaction trans;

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

            public Boolean Estado()
            {
                if (con != null)
                {
                    return true;
                }
                else
                {
                    return false;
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

            public void Begin()
            {
                try
                {
                    if (Estado())
                    {
                        trans = con.BeginTransaction();
                    }
                }
                catch (Exception)
                {
                    throw new Exception("Error de begin");
                }
            }

            public void Commit()
            {
                try
                {
                    if (cmd.Transaction != null)
                    {
                        cmd.Transaction.Commit();
                    }

                }
                catch (Exception)
                {
                    throw new Exception("Error de commit");
                }
            }

            public void Rollback()
            {
                try
                {
                    if (cmd.Transaction != null)
                    {
                        cmd.Transaction.Rollback();
                    }
                }
                catch (Exception)
                {
                    throw new Exception("Error en rollback");
                }
            }

            public int Transaccion(string sql)
            {
                try
                {
                    cmd.Transaction = trans;

                    int last_id = Convert.ToInt32(cmd.ExecuteScalar());

                    return last_id;
                }
                catch (Exception)
                {
                    Rollback();
                    throw new Exception("Error en transacción");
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

            public SqlDataReader consulta_sp(string sp, SqlParameter[] param)
            {
                try
                {
                    Command(sp);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 1500;
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddRange(param);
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