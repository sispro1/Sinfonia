using Core.Interfaces;
using Core.Interfaces.Facturas;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Facturas
{
    public class ControladorFacturas
    {
         string error = string.Empty;
         public ConfiguracionFacturacion cf;
         public bool optimo;
         public delegate void delegadoRespuesta(String mensaje, String mensajeCorreo);
         public event delegadoRespuesta errorRespuesta;
         public event delegadoRespuesta exitoso;

         public ControladorFacturas(IConfiguracionFacturacion iCF)
         {
             Result<ConfiguracionFacturacion> res = iCF.consultarPorSucursal(Sesion.usuario.idSucursal);
             optimo = res.isSuccess();
             if (optimo)
             {
                 cf = res.getResult();
             }
         }

        public async void crearXML(String cadenaTxt, String error, String email)
        {            
            DLLIntegral33_Comercial.IntegracionesClass _obj = new DLLIntegral33_Comercial.IntegracionesClass();
            DLLIntegral33_Comercial.DatosFiscalesEmisor _emisor = new DLLIntegral33_Comercial.DatosFiscalesEmisor();
            _emisor.Rfc = cf.rfc;
            _emisor.RazonSocial = cf.razonSocial;
            _emisor.RegimenFisClave = cf.regimen;
            string adicionales = string.Empty, referencia = string.Empty, _total = string.Empty, _moneda = string.Empty, rfcr = string.Empty, serie = string.Empty, folio = string.Empty;
            var xml = _obj.ArmarXML(cadenaTxt, ref error, _emisor, 1, ref adicionales, ref referencia, ref _total, ref _moneda, ref rfcr, ref serie, ref folio, true);
            if (error.Length == 0)
            {
                string errorsello = string.Empty, cadenaOriginal = string.Empty;
                byte[] fileCer = File.ReadAllBytes(cf.rutaFileCer);
                byte[] fileKey = File.ReadAllBytes(cf.rutaFileKey);
                var xml_sellado = _obj.SellarXML(xml, cf.passwordKey, fileCer, fileKey, ref errorsello, ref cadenaOriginal);

                if (errorsello.Length == 0)
                {
                    WsCFDI33Prod.WSCFDI33Client _tim = new WsCFDI33Prod.WSCFDI33Client();
                    var response = _tim.TimbrarCFDI(cf.usuario, cf.contrasena, xml_sellado, referencia);
                    if (response.OperacionExitosa)
                    {
                        if (!Directory.Exists(cf.rutaGuardado))
                        {
                            Directory.CreateDirectory(cf.rutaGuardado);
                        }
                        File.WriteAllText(cf.rutaGuardado + @"/" + response.Timbre.UUID + ".xml", response.XMLResultado);
                        
                        var responsePDF = _tim.ObtenerPDF(cf.usuario, cf.contrasena, response.Timbre.UUID, "");
                        if (responsePDF.OperacionExitosa)
                        {
                            File.WriteAllBytes(cf.rutaGuardado + @"/" + response.Timbre.UUID + ".pdf", Convert.FromBase64String(responsePDF.PDFResultado));
                            String mensajeCorreo = "";
                            if (!string.IsNullOrWhiteSpace(email))
                            {
                                try
                                {
                                    mensajeCorreo = await CorreoServicios.enviarFactura(response.Timbre.UUID, email, responsePDF.PDFResultado, response.XMLResultado, cf.urlCorreo);
                                }catch(Exception){
                                    mensajeCorreo = "Ocurrio un error con el servicio de envio de correos.";
                                }
                                
                            }
                            
                            exitoso(response.Timbre.UUID, mensajeCorreo);
                        }
                        else
                            errorRespuesta(responsePDF.MensajeError + "-" + responsePDF.MensajeErrorDetallado, "");
                    }
                    else
                        errorRespuesta(response.MensajeError + "-" + response.MensajeErrorDetallado, "");
                }
                else
                    errorRespuesta(errorsello, "");
                                
            }
            else
                errorRespuesta(error, "");
        }

        public string sellar()
        {
            throw new NotImplementedException();
        }

        public void enviar()
        {
            throw new NotImplementedException();
        }

        public string timbrar()
        {
            throw new NotImplementedException();
        }

        public string obtenerPDF()
        {
            throw new NotImplementedException();
        }
    }
}
