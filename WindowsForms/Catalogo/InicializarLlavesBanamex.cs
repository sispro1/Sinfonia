using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Conexion = Facturacion.Conexion;

namespace WindowsForms.Catalogo
{
    public partial class InicializarLlavesBanamex : Form
    {
        public InicializarLlavesBanamex()
        {
            InitializeComponent();
        }

        private void InicializarLlavesBanamex_Load(object sender, EventArgs e)
        {

            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "select usuario,contrasenia,timeOutPos from banamexConfig";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    textBox1.Text = dr[0].ToString();
                    textBox2.Text = dr[1].ToString();
                    //textBox3.Text = (Convert.ToInt32(dr[2].ToString()) / 1000).ToString();

                    //emisor.Rfc = dr[0].ToString();
                    //emisor.Nombre = dr[1].ToString();
                    //emisor.RegimenFiscal = dr[2].ToString();
                    //emisor.Credencial = dr[3].ToString();
                    //emisor.Contrasena = dr[4].ToString();
                    //emisor.RutaCer = dr[5].ToString();
                    //emisor.RutaKey = dr[6].ToString();
                    //emisor.RutaGuardado = dr[7].ToString();
                    //emisor.PwdKey = dr[8].ToString();
                }

                bd.Cerrar();
            }
            catch (Exception)
            {
                MessageBox.Show("No se cargo los datos del emisor", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string trama = "|dcs_form=INIKEY|trn_usr_id=@usu|trn_password=@pass";



            trama = trama.Replace("@usu", textBox1.Text).Replace("@pass", textBox2.Text);



            string response = StartClient(trama, "127.0.0.1", 11000);

            //textBox1.Text = response;

            MessageBox.Show("Revise el mensaje en terminal: "+response, "informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);




            //try
            //{
            //    Conexion.SqlServer bd = new Conexion.SqlServer();




            //    string sql = "update banamexConfig set timeOutPos="+Convert.ToInt32(textBox3.Text)*1000+",usuario= '"+textBox1.Text+"'";



            //    bd.Conectar();


            //    bd.Command(sql);
            //    int id = bd.Transaccion(sql);

            //    bd.Commit();

            //    bd.Cerrar();

            //    MessageBox.Show("", "informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //}
            //catch (Exception ex)
            //{


            //}

        }

        public static string StartClient(string data, string ipHost, int portHost)
        {
            byte[] bytes = new byte[1024];
            string response = string.Empty;
            data = (data.Length + 4).ToString("0000") + data;
            try
            {
                IPEndPoint remoteEP = new IPEndPoint(IPAddress.Parse(ipHost), portHost);
                Socket sender = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                try
                {
                    sender.Connect(remoteEP);
                    byte[] msg = Encoding.ASCII.GetBytes(data);
                    int bytesSent = sender.Send(msg);
                    int bytesRec = sender.Receive(bytes);
                    response = Encoding.ASCII.GetString(bytes, 0, bytesRec);
                    sender.Shutdown(SocketShutdown.Both);
                    sender.Close();
                    return response;
                }
                catch (Exception e)
                {
                    Console.WriteLine("Unexpected exception : {0}", e.ToString());
                    return string.Empty;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
                return string.Empty;
            }
        }
    }
}
