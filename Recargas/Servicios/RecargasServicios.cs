using Recargas.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using Core.Extensiones;
using Recargas.Modelos;
using System.Windows.Forms;
using System.Threading;
using Core.Modelos;
using Core.Interfaces.Configuraciones;
using Core.Interfaces.Logger;
using WindowsForms.ServiceLocator;
using Core.Interfaces.Repositorio;
using System.ComponentModel;
using Core.Auxiliares;

namespace Recargas.Servicios
{
    public class RecargasServicios
    {
        public String requestId;
        double totalTimer = 10;
        public bool optimo = true;
        ILoggerSinfonia iLogger = ServiceLocator.GetLoggerInstance();
        IProductoRecargas iPR;
        public List<ProductoRecargas> productos;
        IRecargasConfig iRC;
        RecargasConfig config;

        /// <summary>
        /// Carga de las credenciales de acceso a los servicios
        /// </summary>
        /// <param name="iRC"></param>
        /// <param name="iPR"></param>
        public RecargasServicios(IRecargasConfig iRC, IProductoRecargas iPR)
        {
            this.iRC = iRC;
            this.iPR = iPR;
            Result<RecargasConfig> res = iRC.consultaPorSucursal(Sesion.usuario.idSucursal);
            if (res.isSuccess())
            {
                config = res.getResult();
            }
            else
            {
                optimo = false;
                MessageBox.Show(EsquemaCodigoRespuesta.no_optimo.texto(), "Error", MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Servicio para solicitar id de transaccion
        /// </summary>
        /// <returns></returns>
        public String pedirIDTransaction()
        {
            String xmlString = "";
            if (optimo)
            {
                String body = (@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                <SOAP-ENV:Envelope xmlns:SOAP-ENV=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:ns1=""http://tempuri.org/"">
                                  <SOAP-ENV:Body>
                                    <ns1:GetTRequestID>
                                      <ns1:username>&username</ns1:username>
                                      <ns1:password>&password</ns1:password>
                                      <ns1:licence>&licence</ns1:licence>
                                    </ns1:GetTRequestID>
                                  </SOAP-ENV:Body>
                                </SOAP-ENV:Envelope>");
                body = body.Replace("&username", config.usuario).Replace("&password", config.contrasena).Replace("&licence", config.contrasena);
                XDocument xDoc = WSClient.CallWebService(config.url + "&function_name=GetTRequestID", body);

                xmlString = xDoc.Root.Value;
            }

            return xmlString;
             
        }

        /// <summary>
        /// Servicio para completar la recarga
        /// </summary>
        /// <param name="idRequest"></param>
        /// <param name="skuCode"></param>
        /// <param name="opAccount"></param>
        /// <param name="monto"></param>
        /// <returns></returns>
        public XDocument realizarTransaction(String idRequest, String skuCode, String opAccount, decimal monto)
        {
            XDocument xDoc = new XDocument();
            if (optimo)
            {
                String body = (@"<?xml version=""1.0"" encoding=""utf-8""?>
                            <soap:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
                                <soap:Body>
                                    <DoT xmlns=""http://tempuri.org/"">
                                        <TRequestID>&TRequestID</TRequestID>
                                        <username>&username</username>
                                        <skuCode>&skuCode</skuCode>
                                        <op_account>&opAccount</op_account>
                                        <monto>&monto</monto>
                                    </DoT>
                                </soap:Body>
                            </soap:Envelope>");
                body = body.Replace("&username", config.usuario).Replace("&skuCode", skuCode).Replace("&TRequestID", idRequest).Replace("&opAccount", opAccount).Replace("&monto", monto.ToString());
                xDoc = WSClient.CallWebService(config.url + "&function_name=DoT", body);
            }            

            return xDoc; 
        }

        /// <summary>
        /// Servicio para consultar el estado de una transaccion
        /// </summary>
        /// <param name="requestID"></param>
        /// <returns></returns>
        public XDocument consultarTransaction(String requestID)
        {
            XDocument xDoc = new XDocument();
            if(optimo){
                String body = (@"<?xml version=""1.0"" encoding=""UTF-8""?>
                            <SOAP-ENV:Envelope xmlns:SOAP-ENV=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:ns1=""http://tempuri.org/"">
                              <SOAP-ENV:Body>
                                <ns1:CheckTransaction>
                                  <ns1:TRequestID>&TRequestID</ns1:TRequestID>
                                  <ns1:username>&username</ns1:username>
                                </ns1:CheckTransaction>
                              </SOAP-ENV:Body>
                            </SOAP-ENV:Envelope>");
                body = body.Replace("&username", config.usuario).Replace("&TRequestID", requestID);
                xDoc = WSClient.CallWebService(config.url + "&function_name=DoT", body);
            }            

            return xDoc;
        }

        /// <summary>
        /// Servicio para obtener los productos de recargas
        /// </summary>
        /// <returns></returns>
        public ProductList obtenerProductos()
        {
            ProductList pList = new ProductList();
            if (optimo)
            {
                try
                {
                    String body = @"<?xml version=""1.0"" encoding=""UTF-8""?><SOAP-ENV:Envelope xmlns:SOAP-ENV=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:ns1=""http://tempuri.org/""><SOAP-ENV:Body><ns1:GetSkuList><ns1:username>&username</ns1:username><ns1:password>&password</ns1:password></ns1:GetSkuList></SOAP-ENV:Body></SOAP-ENV:Envelope>";
                    body = body.Replace("&username", config.usuario).Replace("&password", config.contrasena);
                    XDocument xDoc = WSClient.CallWebService(config.url + "&function_name=GetSkuList", body);
                    String xmlString = xDoc.Root.Value;
                    pList = XDocument.Parse(xmlString).XmlStringDeserialize<ProductList>();
                }catch(Exception){
                    MessageBox.Show(Errores.SERVICIO_RECARGA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    pList.list = new List<Product>();
                }                
            }
            else
            {
                pList.list = new List<Product>();
            }

            return pList;      
        }

        /// <summary>
        /// Funcion para validar el estado de la transaccion en caso de no obtener un resultado final
        /// </summary>
        /// <param name="worker"></param>
        /// <returns></returns>
        public Result<XDocument> validarTransaction(BackgroundWorker worker)
        {
            if (optimo)
            {
                try
                {
                    worker.ReportProgress(40);
                    bool parar = false;
                    DateTime inicio = DateTime.Now;
                    TimeSpan duracion = DateTime.Now - inicio;
                    XDocument xDoc = null;
                    int porcentaje = 40;
                    while (!parar)
                    {
                        xDoc = consultarTransaction(requestId);
                        XElement xRes = xDoc.Descendants().SingleOrDefault(p => p.Name.LocalName == "rcode");

                        int rcode = Convert.ToInt32(xRes.Value);
                        if (rcode == (int)EsquemaCodigoRespuesta.en_proceso)
                        {
                            duracion = DateTime.Now - inicio;
                            Console.WriteLine(requestId + ": Vuelve a checar la transaccion: " + duracion);
                            parar = false;
                        }
                        else
                        {
                            parar = true;
                        }

                        porcentaje += 10;
                        worker.ReportProgress(porcentaje);
                        Thread.Sleep(2500);
                        if (!parar)
                        {
                            duracion = DateTime.Now - inicio;
                            double segundosTotales = duracion.TotalSeconds;
                            parar = duracion.TotalSeconds > totalTimer;
                        }
                        else
                        {
                            worker.ReportProgress(100);
                            return new Result<XDocument>(xDoc, null);
                        }
                    }

                    worker.ReportProgress(100);
                    return new Result<XDocument>(xDoc, null);
                }
                catch (Exception e)
                {
                    iLogger.LogException("Recargas servicios: Problema con el sistema de recargas", e);
                    worker.ReportProgress(100)
                        ;
                    return new Result<XDocument>(null, new Error(e.Message, requestId));
                }
                
            }
            else
            {
                return new Result<XDocument>(null,new Error(EsquemaCodigoRespuesta.no_optimo.texto(),requestId));
            }
        }

        /// <summary>
        /// Funcion que valida el resultado de la recarga
        /// </summary>
        /// <param name="recarga"></param>
        /// <param name="worker"></param>
        /// <returns></returns>
        public Result<XDocument> completarRecarga(Recarga recarga, BackgroundWorker worker)
        {
            int rcode = 0;
            if (optimo)
            {
                worker.ReportProgress(10);

                ProductoRecargas prod = recarga.productoRecargas;
                this.requestId = recarga.idTransaccion;

                XDocument xDoc = realizarTransaction(requestId, prod.sku, recarga.telefono, prod.monto);
                XElement xRes = xDoc.Descendants().SingleOrDefault(p => p.Name.LocalName == "rcode");

                worker.ReportProgress(30);
                rcode = Convert.ToInt32(xRes.Value);

                if (rcode == (int)EsquemaCodigoRespuesta.en_proceso)
                {
                    //Task<Result<XDocument>> t1 = Task<Result<XDocument>>.Factory.StartNew(() => validarTransaction());
                    //t1.Wait();
                    
                    return validarTransaction(worker);
                }
                else
                {
                    worker.ReportProgress(100);
                    return new Result<XDocument>(xDoc, null);
                }
            }
            else
            {
                worker.ReportProgress(100);
                return new Result<XDocument>(null,new Error(EsquemaCodigoRespuesta.no_optimo.texto(),requestId));
            }
        }

        /// <summary>
        /// Funcion para obtener los productos mas recientes
        /// </summary>
        /// <param name="worker"></param>
        /// <param name="e"></param>
        /// <returns></returns>
        public List<ProductoRecargas> cargarProductos(BackgroundWorker worker, DoWorkEventArgs e)
        {
            worker.ReportProgress(10);
            bool consulta = true;
            List<ProductoRecargas> list = new List<ProductoRecargas>();

            Result<DateTime?> resFecha = iPR.consultaFecha();

            if ((resFecha.getResult() != null ? resFecha.getResult().Value.Date : new DateTime()) == DateTime.Now.Date)
            {
                consulta = false;
            }
           
            worker.ReportProgress(40);

            if (consulta)
            {
                list = obtenerProductos().getProductoRecargasList();
                if (list.Count > 0)
                {
                    //actualizar productos
                    foreach (var item in list)
                    {
                        iPR.insertar(item);                        
                    }
                    worker.ReportProgress(70);
                }
            }

            Result<List<ProductoRecargas>> res = iPR.consultaCatalogoCompleto();

            if (res.isSuccess())
            {
                return res.getResult();
            }
            else
            {
                return list;
            }
        }

        public bool AccesoInternet()
        {
            //try
            //{
            //    return true;
            //}
            //catch (Exception ex)
            //{
            //    iLogger.LogException("Recargas acceso internet",ex);
            //    return false;
            //}
            return true;
        }
        
    }
}