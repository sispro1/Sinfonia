using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using System.Net;
using Newtonsoft.Json.Linq;

namespace Facturas
{
    public class CorreoServicios
    {
        private static readonly HttpClient client = new HttpClient();

        public async static Task<String> enviarFactura(String folio, String correo, String pdf, String xml, String url)
        {
            String respuesta = "";
            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            var values = new Dictionary<string, string> 
            { 
                { "folio", folio }, 
                { "email", correo } ,
                {"pdf", pdf},
                {"xml", xml}
            };

            var content = new FormUrlEncodedContent(values);

            var response = await client.PostAsync(url, content);

            var responseString = await response.Content.ReadAsStringAsync();

            JObject json = JObject.Parse(responseString);

            if (Convert.ToBoolean(json["success"].ToString()))
            {
                respuesta = "Factura enviada correctamente por correo.";
            }
            else
            {
                respuesta = "Error al enviar factura por correo: " + json["message"].ToString();

            }

            return respuesta;
        }
    }
}
