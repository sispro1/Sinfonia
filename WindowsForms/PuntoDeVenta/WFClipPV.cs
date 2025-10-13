using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Core.Auxiliares;
using RestSharp;
using Newtonsoft.Json;

namespace WindowsForms.PuntoDeVenta
{
    public partial class WFClipPV : Form
    {
        public string referencia;
        public delegate void delegadoEntero(Item transaccion);
        public event delegadoEntero transaccionConsultada;
        public WFClipPV(string _referencia)
        {
            InitializeComponent();
            referencia = _referencia;
        }
        public bool inicializarDatos()
        {
            return llenarCombo();
        }
        private bool llenarCombo()
        {
            bool result = false;

            LlenarListasTransacciones();

            result = true;

            return result;
        }

        private Item LlenarListasTransacciones()
        {
            Item result = null;

            DateTime date = DateTime.Now.AddMinutes(-500);
            string inicio = date.ToString("yyyy-MM-ddThh:mm:ss.000");
            string hoy = DateTime.Now.ToString("yyyy-MM-dd");


            string url = "https://api-gw.payclip.com/payments?from=@inicioZ&to=@hoyT23:59:59.000Z&limit=50";

            url = url.Replace("@inicio", inicio).Replace("@hoy", hoy);

            TransaccionesClip listaTransacciones = null;
            //var client = new RestClient("https://api-gw.payclip.com/payments?from=2022-11-01T00:00:00.000Z&to=2022-11-20T23:59:59.000Z&limit=20");
            var client = new RestClient(url);
            //client.Timeout = -1;
            var request = new RestRequest("", Method.Get);
            request.AddHeader("Authorization", "Basic MmMwMjljNjgtMDc3MS00MjUyLWFlOTEtNzQxZTYzYmMwMTBkOjc4NDEwOTM2LTQwMjQtNDQ2My04NDRiLTEyMDk3M2QyZWRhNg==");
            request.AddHeader("accept", "application/vnd.com.payclip.v2+json");
            request.AddHeader("Cookie", "incap_ses_119_2822146=kvJFB/2NHE5HX6czm8amASU9bWMAAAAASPfv8zNtT6fpXNgbPBHGcw==; nlbi_2822146=IExmTOFOxWBrF4fsl4R6bwAAAAAp5t68eLUMpdHp2XA7SijF; visid_incap_2822146=/SfRBVpESDGNtGkMk/b64wUPZGMAAAAAQUIPAAAAAAAJzU7hAZ/VP0piHqBQDAkt");
            var response = client.Execute(request);
            //Console.WriteLine(response.Content);

            if (response.IsSuccessStatusCode)
            {
                listaTransacciones = JsonConvert.DeserializeObject<TransaccionesClip>(response.Content);

                if (listaTransacciones.items != null)
                {

                    result = (from a in listaTransacciones.items
                              where a.merchant_invoice == referencia
                              select a).FirstOrDefault();

                }
            }




            return result;


            //RespuestaEnviarClip respuesta = null;
            ////string monto = "1";
            ////string usuario = "sflores@casavargas.com.mx";
            ////string referencia = "Test2";
            ////string mensaje = "Prueba test2";

            //string strReques = "https://api-gw.payclip.com/paymentrequest?amount=@monto&assigned_user=@usuario&reference=@referencia&message=@mensaje";

            //strReques = strReques.Replace("@monto", parametros.monto.ToString()).Replace("@usuario", parametros.usuario).Replace("@referencia", parametros.referencia).Replace("@mensaje", parametros.mensaje);

            //var client = new RestClient(strReques);

            //var request = new RestRequest("", Method.Post);


            //request.AddHeader("content-type", "application/json; charset=UTF-8");
            //request.AddHeader("x-api-key", "Basic MmMwMjljNjgtMDc3MS00MjUyLWFlOTEtNzQxZTYzYmMwMTBkOjc4NDEwOTM2LTQwMjQtNDQ2My04NDRiLTEyMDk3M2QyZWRhNg==");
            //request.AddHeader("Cookie", "incap_ses_1363_2822146=fh2yQjqtoE9E21Jhx1nqEjY3ZWMAAAAA+ivTuLIlJirdGQwgR3pVKA==; nlbi_2822146=2e+iCZcQQHcRMMdQl4R6bwAAAABAK11zBhPTPcXuy1lE1m99; visid_incap_2822146=/SfRBVpESDGNtGkMk/b64wUPZGMAAAAAQUIPAAAAAAAJzU7hAZ/VP0piHqBQDAkt");
            //var response = client.Execute(request);


            //if (response.IsSuccessStatusCode)
            //{

            //    respuesta = JsonConvert.DeserializeObject<RespuestaEnviarClip>(response.Content);
            //}

            //return respuesta;
        }

        private void cmbBancosKeyDown(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Enter) {
            //    int idBanco = Convert.ToInt32(cmbBancos.SelectedValue);
            //    if (idBanco != 0)
            //    {
            //        //bancoSeleccionado(idBanco);
            //        this.Close();
            //    }
            //    else {
            //        MessageBox.Show(Errores.NO_VACIO_CAMPO.Replace(":campo", "Banco"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    }
            //}
        }

        private void WFClipPV_Load(object sender, EventArgs e)
        {
           
            ConsultarStatusTransaccion();
            textBox1.Text = "No se Encontró la transaccion, si ya paso el cobro en la terminal CLIP, vuelve a intentarlo, si se rechazo la transacción cierra esta ventana";
        }
        

        private bool ConsultarStatusTransaccion()
        {
            Item datosTransaccion = LlenarListasTransacciones();
            bool res = false;
            textBox1.Text = "Consultando la transacción...";
            //System.Threading.Thread.Sleep(2000);
            if (datosTransaccion != null)
            {
                if (datosTransaccion.status == "Paid")
                {
                    transaccionConsultada(datosTransaccion);
                    this.Close();
                    res = true;
                }
            }
            
            return res;
           
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("¿Desea Cerrar la ventana?, ten en cuenta que NO SE REGISTRARA EL PAGO", "Cerrar Transaccion", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.Yes)
            {
                this.Close();
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text = "Consultando la transacción, espere un momento...";
            int intentos = 0;
            button1.Visible = false;
            bool res = false;
            while (intentos < 3 && !res)
            {

                res=ConsultarStatusTransaccion();
                intentos++;
                if (!res)
                {
                    textBox1.Text = "No se encontro la transacción, espere mientras volvemos a consultar...";
                    //label1.Text = "Consultando la transacción...";
                    System.Threading.Thread.Sleep(3000);
                }
                break;
            }
            textBox1.Text = "No se Encontró la transaccion, siya paso el cobro en la terminal CLIP, vuelve a intentarlo, si se rechazo la transacción cierra esta ventana";
            button1.Visible = true;
        }
    }
}
