using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Core.Modelos;
using FunGenerales;

namespace WindowsForms.Catalogo
{
    public partial class Mantenimiento : Form
    {

        public Mantenimiento()

        {
            int idSuc = Sesion.usuario.idSucursal;

            String NomSucursal = Sesion.usuario.sucursal;
            String fecha = DateTime.Now.ToString("dd/MM/yyyy   hh:mm:ss");

            InitializeComponent();

            txtSucursal.Text = NomSucursal;
            txtFecha.Text = fecha;

            cmbFolioReporte.DropDownStyle = ComboBoxStyle.DropDownList;


        }

        private void btnImprimirSelloMantenimiento_Click(object sender, EventArgs e)
        {
            if (cmbFolioReporte.Text.Equals("") || texboxRecibio.Text.Equals("") || textProveedor.Text.Equals(""))
            {
                MessageBox.Show("LLENA TODOS LOS CAMPOS PARA IMPRIMIR");

            }
            else
            {
                printDocument1.PrinterSettings.PrinterName = "SELLO";
                printDocument1.Print();
            }


        }



        private Respuesta verificaReportes()
        {
            string cveSucursal = Sesion.usuario.cveSucursal.Length == 1 ? "0" + Sesion.usuario.cveSucursal : Sesion.usuario.cveSucursal;
            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            string pass = "78sin.cV4Rg45";
            string type = "gasto";
            string codigo = "cve_sucursal=" + cveSucursal + "&opcion=" + 1;
            byte[] postBytes = Encoding.ASCII.GetBytes(codigo);

            //HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create("https://abarrotescasavargas.mx/api/mobile/mantenimiento/evidencias.php");
            HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create("https://abarrotescasavargas.mx/api/mobile/mantenimiento/evidencias.php");
            webRequest.Method = "POST";
            webRequest.ContentType = "application/x-www-form-urlencoded";
            webRequest.ContentLength = postBytes.Length;
            // webRequest.Headers["user"] = "ACVprogrammer";
            webRequest.Headers.Add("user", "ACVprogrammer");
            webRequest.Headers.Add("pass", "V=.a{Xf}e0CR");

            string data = "opcion=1&cve_sucursal=" + cveSucursal;
            ASCIIEncoding encoding = new ASCIIEncoding();
            byte[] bytes = encoding.GetBytes(data);
            webRequest.ContentLength = bytes.Length;
            Stream newStream = webRequest.GetRequestStream();
            newStream.Write(bytes, 0, bytes.Length);

            WebResponse response = webRequest.GetResponse();
            Stream stream = response.GetResponseStream();


            DataContractJsonSerializer js = new DataContractJsonSerializer(typeof(Respuesta));
            Respuesta cr = (Respuesta)js.ReadObject(stream);


            return cr;
        }

        private void Mantenimiento_Load(object sender, EventArgs e)
        {
            Respuesta reportes = verificaReportes();

            List<reportes> Listreportes = new List<reportes>();
            List<reportes> auxiliar = new List<reportes>();

            Listreportes = reportes.reportes; //contenedor




            foreach (reportes tt in Listreportes)
            {
                reportes rep = new reportes();
                rep.id_reporte = tt.id_reporte;
                //string id_reporte = tt.id_reporte;
                rep.descripcion = tt.id_reporte + "  - " + tt.descripcion;


                auxiliar.Add(rep);

            }


            cmbFolioReporte.DataSource = auxiliar;
            cmbFolioReporte.ValueMember = "id_reporte";
            cmbFolioReporte.DisplayMember = "descripcion";

        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            Rectangle Reca = new Rectangle(60, 5, 130, 10);//folio

            Rectangle Recb = new Rectangle(5, 20, 170, 20);// nom sucursal mantenimiento

            Rectangle Recc = new Rectangle(5, 35, 200, 11);

            Rectangle Recd = new Rectangle(5, 50, 200, 11); ///numero de factura

            Rectangle Rece = new Rectangle(5, 65, 200, 11);//cve_sucursal
            Rectangle Recf = new Rectangle(5, 80, 200, 11);//observaciones


            Font fntA = new Font("Arial", 7, FontStyle.Regular);
            Font fntB = new Font("Arial", 7, FontStyle.Bold);
            Font fntC = new Font("Arial", 7, FontStyle.Regular);



            Funciones.ImpRec(e, ref Reca, "MANTENIMIENTO", fntB, 0, false);

            Funciones.ImpRec(e, ref Recb, "Sucursal: " + txtSucursal.Text, fntC, 0, false); // sucursal

            Funciones.ImpRec(e, ref Recc, "Fecha: " + txtFecha.Text, fntC, 0, false);//fecha

            Funciones.ImpRec(e, ref Recd, "Folio: " + cmbFolioReporte.Text, fntA, 0, true);

            Funciones.ImpRec(e, ref Rece, "Recibio:" + texboxRecibio.Text, fntA, 0, true);

            Funciones.ImpRec(e, ref Recf, "Proveedor:" + textProveedor.Text, fntA, 0, true);



            // Funciones.ImpRec(e, ref Recw, "MANTENIMIENTO", fntB, 0, false); //folio


            //Funciones.ImpRec(e, ref Recb, "Fecha:" + txtFecha.Text + "  " + DateTime.Now.ToString("hh:mm:ss"), fntC, 0, false);//fecha con hora

            //Funciones.ImpRec(e, ref Recc, "Folio Fiscal:" + tbFolioFiscal.Text, fntA, 0, true); //folio fiscal


        }
    }



    public class Respuesta
    {
        [DataMember(Name = "status")]
        public bool status { get; set; }
        [DataMember(Name = "message")]
        public string message { get; set; }

        [DataMember(Name = "reportes")]
        public List<reportes> reportes { get; set; }

    }



    //public class Respuesta
    //{
    //    [DataMember(Name = "status")]
    //    public bool status { get; private set; }
    //    [DataMember(Name = "message")]
    //    public string message { get; private set; }


    //    [DataMember(Name = "reportes")]
    //    public List<reportes> reportes { get; private set; }
    //}



    public class reportes
    {

        [DataMember(Name = "cve_sucursal")]
        public string cve_sucursal { get; set; }


        [DataMember(Name = "id_reporte")]
        public string id_reporte { get; set; }


        [DataMember(Name = "descripcion")]
        public string descripcion { get; set; }
    }





}


