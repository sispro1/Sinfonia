using System;
using System.IO;
using System.Xml.Serialization;
using System.Collections.Generic;
using System.Threading;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WindowsForms.Recargas
{
    class ServicioRecargas
    {
        private string usr        = "";
        private string pwd        = "";
        private string TRequestID = "";
        SaldoPagoWS.transact ws   = new SaldoPagoWS.transact();
        SaldoPagoWS.TResponse res;

        public ServicioRecargas()
        {
            GetDatos();
        }

        public void GetDatos()
        {
            try
            {
                Conexion bd = new Conexion();
                string sql  = "SELECT TOP 1 usuario,contrasena FROM recargas_config;";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    usr = dr[0].ToString();
                    pwd = dr[1].ToString();
                }

                bd.Cerrar();
            }
            catch (Exception)
            {
                throw new Exception("No se cargo los datos de conexión con el proveedor de servicio de recargas");
            }
        }

        public string GetTRequestID()
        {
            try
            {
                TRequestID = ws.GetTRequestID(usr, pwd, "");

                return TRequestID;
            }
            catch (Exception)
            {
                throw new Exception("Error al obtener el TRequestID");
            }
        }

        public SaldoPagoWS.TResponse DoT(string sku, string tel, float monto)
        {
            try
            {
                res = ws.DoT(TRequestID, usr, sku, tel, monto, null);

                return res;
            }
            catch (Exception)
            {
                throw new Exception("Error al procesar DoT");
            }
        }

        public SaldoPagoWS.TResponse CheckTransaction()
        {
            try
            {
                Thread.Sleep(5000);

                res = ws.CheckTransaction(TRequestID, usr);

                return res;
            }
            catch (Exception)
            {
                throw new Exception("Error al obtener el CheckTransaction");
            }
        }

        public void GetSkuList()
        {
            Conexion bd = new Conexion();

            bd.Conectar();
            bd.Begin();

            try
            {
                String xmlString = ws.GetSkuList(usr, pwd);

                List<product> result;

                XmlSerializer serializer = new XmlSerializer(typeof(List<product>), new XmlRootAttribute("root"));

                using (TextReader reader = new StringReader(xmlString))
                {
                    result = (List<product>)serializer.Deserialize(reader);
                }

                foreach (var prod in result)
                {
                    string sql = "UPDATE recargas_prods SET sku='" + prod.sku + "' WHERE nom='" + prod.name + "';";

                    bd.Command(sql);
                    bd.Transaccion(sql);
                }

                bd.Commit();
                bd.Cerrar();

                MessageBox.Show("Se actualizó correctamente la lista de artículos de recargas.", "Proceso Correcto", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception)
            {
                bd.Rollback();
                bd.Cerrar();

                throw new Exception("Error al obtener GetSkuList");
            }
        }
    }
}