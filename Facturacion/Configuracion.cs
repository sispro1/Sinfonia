using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Facturacion
{
    class Configuracion
    {
        private bool config;

        public Configuracion()
        {
            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "SELECT valor FROM variable_config WHERE nombre='MODO_FACTURACION';";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    config= Convert.ToBoolean(dr[0].ToString().ToLower());
                }

                bd.Cerrar();
            }
            catch (Exception)
            {
                MessageBox.Show("No se cargo los datos de configuración", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public Boolean requiereAcuse()
        {
            bool opt = false;
            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "SELECT valor FROM variable_config WHERE nombre='REQUIERE_ACUSE_CANCELACION';";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    opt = Convert.ToBoolean(dr[0].ToString().ToLower());
                }

                bd.Cerrar();

                return opt;
            }
            catch (Exception)
            {
                MessageBox.Show("No se cargo los datos de requerimiento de acuse", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return opt;
            }
        }

        public Boolean Conector()
        {
            return config;
           // return false;
        }

        public string Credencial()
        {
            if (config)
            {
                //true modo productivo
                return "/ysgiRYdb+0frpFenNSbVw==";
            }
            else
            {
                //false modo desarrollo
                return "mvpNUXmQfK8=";
            }
        }

        public string Correo(string cor)
        {
            if (config)
            {
                return cor;
            }
            else
            {
                string correo = "";

                try
                {
                    Conexion.SqlServer bd = new Conexion.SqlServer();

                    string sql = "SELECT valor FROM variable_config WHERE nombre='CORREO_FACTURACION';";

                    bd.Conectar();

                    SqlDataReader dr = bd.consulta_sql(sql);

                    while (dr.Read())
                    {
                        correo = dr[0].ToString();
                    }

                    bd.Cerrar();

                    return correo;
                }
                catch (Exception)
                {
                    MessageBox.Show("No se cargo los datos de correo", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return correo;
                }
            }
        }
    }
}