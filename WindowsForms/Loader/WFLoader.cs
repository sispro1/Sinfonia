using Core.Auxiliares;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Runtime.Serialization.Json;
using Core.Modelos;

namespace WindowsForms.Loader
{
    public partial class WFLoader : Form
    {
        public delegate void delegadoRetorno(string s);
        public event delegadoRetorno codigoVerificado;
        BackgroundWorker hCodigo;
        private static AutoResetEvent resetEvent = new AutoResetEvent(false);
        decimal dMonto = 0;
        private decimal totalConcurso,dMontoTicket;
        private object p;


        private string sFolioTicket;
        private int iNoIntentos,idCliente;


        public WFLoader(string codigo,decimal monto)
        {
            InitializeComponent();
            textBox1.Text = "Verificando Conexion...";
            crearHilo(codigo);
            dMonto = Math.Round(monto,2);
        }

        public WFLoader(string codigo)
        {
            InitializeComponent();
            textBox1.Text = "Verificando Conexion...";
            crearHilo(codigo);
            
        }

        public WFLoader(string folioTicket, int Intentos, decimal montoTicket, int idCliente)
        {InitializeComponent();
            textBox1.Text = "Verificando Conexion...";
            this.sFolioTicket = folioTicket;
            this.iNoIntentos = Intentos;
            this.dMontoTicket = montoTicket;
            this.idCliente = idCliente;


            crearHilo1();
        }

        private void crearHilo(string codigo)
        {
            hCodigo = new BackgroundWorker();
            hCodigo.DoWork += new DoWorkEventHandler(verificarConexion);
            hCodigo.RunWorkerAsync(codigo);
            hCodigo.ProgressChanged += new ProgressChangedEventHandler(hCodigo_ProgressChanged);
            hCodigo.RunWorkerCompleted += new RunWorkerCompletedEventHandler(hCodigo_RunWorkerCompleted);
            hCodigo.WorkerReportsProgress = true;
        }

        private void crearHilo1()
        {
            hCodigo = new BackgroundWorker();
            hCodigo.DoWork += new DoWorkEventHandler(verificarConexion1);
            hCodigo.RunWorkerAsync();
            hCodigo.ProgressChanged += new ProgressChangedEventHandler(hCodigo_ProgressChanged);
            hCodigo.RunWorkerCompleted += new RunWorkerCompletedEventHandler(hCodigo_RunWorkerCompleted);
            hCodigo.WorkerReportsProgress = true;

            //resetEvent.WaitOne();

        }


        private void verificarConexion1()
        {
            throw new NotImplementedException();
        }

        private void verificarConexion(object sender, DoWorkEventArgs e)
        {
            string c = (string)e.Argument;

            if (!AccesoInternet())
            {
                e.Result = Errores.SIN_INTERNET;
            }
            else
            {
                hCodigo.ReportProgress(1);
                CodigoRespuestaGasto r = verificaCodigoNuevo(c);

                if (r.success)
                {
                    e.Result = "Código Valido|"+r.concept_id+"|"+r.cvepro+"|"+r.concept + "|" + r.corporativo + "|" + r.deducible+"|"+r.observaciones;
                }
                else
                {
                    e.Result = r.message;
                }
            }
        }



        private void verificarConexion1(object sender, DoWorkEventArgs e)
        {
            string c = (string)e.Argument;

            if (!AccesoInternet())
            {
                e.Result = Errores.SIN_INTERNET;
            }
            else
            {
                hCodigo.ReportProgress(1);
                CodigoRespuesta r = verificaCodigo1();

                if (r.success)
                {
                    e.Result = "Código Valido";
                }
                else
                {
                    e.Result = "Código Invalido";
                }
            }
        }

        private CodigoRespuesta verificaCodigo(string c)
        {
            string cveSucursal = Sesion.usuario.cveSucursal.Length == 1 ?"0"+ Sesion.usuario.cveSucursal : Sesion.usuario.cveSucursal;
            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            string pass      = "78sin.cV4Rg45";
            string type      = "gasto";
            string codigo    = "pass=" + pass + "&type=" + type + "&code=" + c + "&monto=" + dMonto +"&cve_sucursal="+cveSucursal;
            byte[] postBytes = Encoding.ASCII.GetBytes(codigo);

            HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create("https://abarrotescasavargas.mx/authorizations/backend/ValidateCode.php");
            webRequest.Method         = "POST";
            webRequest.ContentType    = "application/x-www-form-urlencoded";
            webRequest.ContentLength  = postBytes.Length;
            Stream requestStream      = webRequest.GetRequestStream();

            requestStream.Write(postBytes, 0, postBytes.Length);
            requestStream.Close();

            HttpWebResponse webResponse           = (HttpWebResponse)webRequest.GetResponse();
            Stream responseDataStream             = webResponse.GetResponseStream();
            StreamReader readerResponseDataStream = new StreamReader(responseDataStream);
            DataContractJsonSerializer js         = new DataContractJsonSerializer(typeof(CodigoRespuesta));
            CodigoRespuesta cr                    = (CodigoRespuesta)js.ReadObject(responseDataStream);

            readerResponseDataStream.Close();
            webResponse.Close();

            return cr;
        }


        private CodigoRespuestaGasto verificaCodigoNuevo(string c)
        {
            string cveSucursal = Sesion.usuario.cveSucursal.Length == 1 ? "0" + Sesion.usuario.cveSucursal : Sesion.usuario.cveSucursal;
            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            string pass = "78sin.cV4Rg45";
            string type = "gasto";
            string codigo = "pass=" + pass + "&type=" + type + "&code=" + c + "&monto=" + dMonto + "&cve_sucursal=" + cveSucursal;
            byte[] postBytes = Encoding.ASCII.GetBytes(codigo);
            System.Net.ServicePointManager.ServerCertificateValidationCallback +=
            (sender, certificate, chain, sslPolicyErrors) => true;

            HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create("https://abarrotescasavargas.mx/authorizations/backend/ValidateCode.php"); 
            //HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create("http://160.153.173.227/authorizations/backend/ValidateCode.php");
          //HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create("https://abarrotescasavargas.mx/authorizations/backend/ValidateCode.php");
            webRequest.Method = "POST";
            webRequest.ContentType = "application/x-www-form-urlencoded";
            webRequest.ContentLength = postBytes.Length;
            Stream requestStream = webRequest.GetRequestStream();

            requestStream.Write(postBytes, 0, postBytes.Length);
            requestStream.Close();

            HttpWebResponse webResponse = (HttpWebResponse)webRequest.GetResponse();
            Stream responseDataStream = webResponse.GetResponseStream();
            StreamReader readerResponseDataStream = new StreamReader(responseDataStream);
            DataContractJsonSerializer js = new DataContractJsonSerializer(typeof(CodigoRespuestaGasto));
            CodigoRespuestaGasto cr = (CodigoRespuestaGasto)js.ReadObject(responseDataStream);

            readerResponseDataStream.Close();
            webResponse.Close();

            return cr;
        }




        private CodigoRespuesta verificaCodigo1()
        {
            string cveSucursal = Sesion.usuario.cveSucursal.Length == 1 ? "0" + Sesion.usuario.cveSucursal : Sesion.usuario.cveSucursal;
            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            string pass = "78sin.cV4Rg45";
            string type = "gasto";
            string codigo = "Ticket=" + sFolioTicket + "&Oportunidades=" + iNoIntentos + "&Monto=" + dMontoTicket + "&Id_Cliente=" + idCliente;
            byte[] postBytes = Encoding.ASCII.GetBytes(codigo);

            //HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create("https://abarrotescasavargas.mx/authorizations/backend/InfoTicket.php");
            HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create("https://abarrotescasavargas.mx/authorizations/backend/InfoTicket.php");
            webRequest.Method = "POST";
            webRequest.ContentType = "application/x-www-form-urlencoded";
            webRequest.ContentLength = postBytes.Length;
            Stream requestStream = webRequest.GetRequestStream();

            requestStream.Write(postBytes, 0, postBytes.Length);
            requestStream.Close();

            HttpWebResponse webResponse = (HttpWebResponse)webRequest.GetResponse();
            Stream responseDataStream = webResponse.GetResponseStream();
            StreamReader readerResponseDataStream = new StreamReader(responseDataStream);
            DataContractJsonSerializer js = new DataContractJsonSerializer(typeof(CodigoRespuesta));
            CodigoRespuesta cr = (CodigoRespuesta)js.ReadObject(responseDataStream);

            readerResponseDataStream.Close();
            webResponse.Close();

            return cr;
        }


        //private CodigoRespuesta verificaCodigo(string c)
        //{
        //    System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        //    string pass      = "78sin.cV4Rg45";
        //    string type      = "gasto";
        //    string codigo    = "pass="+pass+"&type="+type+"&code="+c;
        //    byte[] postBytes = Encoding.ASCII.GetBytes(codigo);

        //    HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create("https://abarrotescasavargas.mx/authorizations/backend/ValidateCode.php");
        //    webRequest.Method         = "POST";
        //    webRequest.ContentType    = "application/x-www-form-urlencoded";
        //    webRequest.ContentLength  = postBytes.Length;
        //    Stream requestStream      = webRequest.GetRequestStream();

        //    requestStream.Write(postBytes, 0, postBytes.Length);
        //    requestStream.Close();

        //    HttpWebResponse webResponse           = (HttpWebResponse)webRequest.GetResponse();
        //    Stream responseDataStream             = webResponse.GetResponseStream();
        //    StreamReader readerResponseDataStream = new StreamReader(responseDataStream);
        //    DataContractJsonSerializer js         = new DataContractJsonSerializer(typeof(CodigoRespuesta));
        //    CodigoRespuesta cr                    = (CodigoRespuesta)js.ReadObject(responseDataStream);

        //    readerResponseDataStream.Close();
        //    webResponse.Close();

        //    return cr;
        //}

        private bool AccesoInternet()
        {
            try
            {
                System.Net.IPHostEntry host = System.Net.Dns.GetHostEntry("www.google.com");
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        void hCodigo_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            codigoVerificado(Convert.ToString(e.Result));
        }

        void hCodigo_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            if (e.ProgressPercentage == 1)
            {
                textBox1.Text = "Verificando Codigo....";
            }
        }
    }
}