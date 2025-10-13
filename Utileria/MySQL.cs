using System;
using MySql.Data.MySqlClient;

namespace Utileria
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
                con = new MySqlConnection("datasource="+host+";port="+port+";username="+usr+";password="+pwd+";database="+bd+";");
                con.Open();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void cerrar()
        {
            try
            {
                con.Close();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public MySqlDataReader consulta(string sql)
        {
            try
            {
                cmd                = new MySqlCommand(sql, con);
                cmd.CommandTimeout = 200;
                rd                 = cmd.ExecuteReader();

                return rd;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}