using System;
using MySql.Data.MySqlClient;

namespace WindowsForms.MovimientosAlmacen
{
    class MySQL
    {
        private string usr  = "programacion";
        private string pwd  = "acvpr0";
        private string bd   = "abarrot2_authorizations";
        private string host = "148.72.85.69";
        private string port = "3306";

        private MySqlConnection con;
        private MySqlCommand cmd;
        private MySqlDataReader rd;

        public void conectar()
        {
            try
            {
                con = new MySqlConnection("datasource=" + host + ";port=" + port + ";username=" + usr + ";password=" + pwd + ";database=" + bd + ";");
                con.Open();
            }
            catch (Exception)
            {
                throw new Exception("Error al iniciar la conexión");
            }
        }

        public void cerrar()
        {
            try
            {
                con.Close();
            }
            catch (Exception)
            {
                throw new Exception("Error al cerrar la conexión");
            }
        }

        public MySqlDataReader consulta(string sql)
        {
            try
            {
                cmd                 = new MySqlCommand(sql, con);
                cmd.CommandTimeout = 200;
                rd                 = cmd.ExecuteReader();

                return rd;
            }
            catch (Exception)
            {
                throw new Exception("Error al ejecutar la consulta");
            }
        }
    }
}