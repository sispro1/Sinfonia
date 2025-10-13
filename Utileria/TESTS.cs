using Core.Modelos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Utileria
{
    public partial class TESTS : Form
    {
        public TESTS()
        {
            InitializeComponent();
        }







        public void llenarObjeto()
        {

            var ListDetalleVenta = new List<DetalleVenta>();
            for (int i = 1; i <= 5; i++)
            {
                ListDetalleVenta.Add(new DetalleVenta
                {
                    CveArt = $"SP00{i}",
                    Cantidad = 10 * i,
                    Unidad = "PZ"
                });
            }
            var datosCliente = new DatosCliente
            {
                IdCliente = 5,
                CveSuc = 2,
                Folio = "V12345678912",
                FechaCompra = DateTime.Now,
                DetalleVentas = ListDetalleVenta.ToArray()
            };


        }
        private void button1_Click(object sender, EventArgs e)
        {
            //CodigoRespuesta2 a = EnviarCliente();
        }



        //private CodigoRespuesta2 EnviarCliente()
        //{
        //    string cveSucursal = Sesion.usuario.cveSucursal.Length == 1 ? "0" + Sesion.usuario.cveSucursal : Sesion.usuario.cveSucursal;



        //    System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        //    string pass = "78sin.cV4Rg45";
        //    string type = "gasto";
        //    string codigo = "Telefono=" + "5566332211" + "&Nombre=" + "John" + "&Paterno=" + "Smith" + "&Materno=" + "Perez" + "&Correo=" + "john.smith@gmail.com" + "&Codigo=" + "07300" + "&Sucursal=" + "27" + "&Opcion=" + "1";
        //    byte[] postBytes = Encoding.ASCII.GetBytes(codigo);

        //    HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create("https://abarrotescasavargas.mx/api/crm/clientrequest");
        //    webRequest.Headers.Add("User", "ACVProgrammer");
        //    webRequest.Headers.Add("Pass", "V=.a{Xf}e0CR");
        //    webRequest.Method = "POST";
        //    webRequest.ContentType = "application/x-www-form-urlencoded";
        //    webRequest.ContentLength = postBytes.Length;
        //    Stream requestStream = webRequest.GetRequestStream();

        //    requestStream.Write(postBytes, 0, postBytes.Length);
        //    requestStream.Close();

        //    HttpWebResponse webResponse = (HttpWebResponse)webRequest.GetResponse();
        //    Stream responseDataStream = webResponse.GetResponseStream();
        //    StreamReader readerResponseDataStream = new StreamReader(responseDataStream);
        //    DataContractJsonSerializer js = new DataContractJsonSerializer(typeof(CodigoRespuesta2));
        //    CodigoRespuesta2 cr = (CodigoRespuesta2)js.ReadObject(responseDataStream);

        //    readerResponseDataStream.Close();
        //    webResponse.Close();

        //    return cr;

        //}

        public class DetalleVenta
        {
            public string CveArt { get; set; }
            public double Cantidad { get; set; }
            public string Unidad { get; set; }

        }
        public class DatosCliente
        {
            public int IdCliente { get; set; }
            public int CveSuc { get; set; }
            public string Folio { get; set; }
            public DateTime FechaCompra { get; set; }
            public DetalleVenta[] DetalleVentas { get; set; }
        }




    }
}
