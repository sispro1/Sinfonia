using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsForms.Catalogo
{
    public partial class Banamex : Form1
    {
        public Banamex()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string monto= String.Empty;
            string respuesta = String.Empty;
            string trama = String.Empty;


            trama = obtenerTrama(TipoTrama.VENTA,monto);

             respuesta= StartClient(trama, "127.0.0.1", 11000);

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

        private string obtenerTrama(TipoTrama tipo, string monto)
        {
            string trama = "";
            int contadorCaracteres = 0;
            if(tipo == TipoTrama.VENTA)
            {
                trama = "|dcs_form=T060S000|trn_cur_id1=484|trn_amount=@monto|trn_usr_id=@usr|trn_password=@pwd";
            }
            else if(tipo == TipoTrama.CANCELACION)
            {
                trama = "|dcs_form=T120S000|trn_cur_id1=484|trn_orig_id=10035547|trn_usr_id=@usr|trn_password=@pwd";
            }
            else if(tipo == TipoTrama.IMPRESION)
            {
                trama = "|dcs_form=PRINT|trn_cur_id1=484|trn_orig_id=10035547|trn_usr_id=@usr|trn_password=@pwd";
            }

            return trama.Replace("","").Replace("","").Replace("","");
        }
    }

    enum TipoTrama
    {
        VENTA,
        CANCELACION,
        IMPRESION
    }
}
