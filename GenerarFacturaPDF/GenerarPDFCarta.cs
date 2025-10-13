using System;
using System.IO;
using System.Xml.Serialization;
using System.Diagnostics;

namespace GenerarFacturaPDF
{
    public class GenerarPDFCarta
    {
        //public Boolean GenerarPDFs(string pdf, string xml, string qr,)
        //{
        //    try
        //    {
        //        //Paso 1 - xml timbrado lo pasamos a clase
        //        Comprobante oComprobante;

        //        string pathXML = @xml;

        //        XmlSerializer oSerializer = new XmlSerializer(typeof(Comprobante));

        //        using (StreamReader reader = new StreamReader(pathXML))
        //        {
        //            //aqui deserializamos
        //            oComprobante = (Comprobante)oSerializer.Deserialize(reader);

        //            //complementos
        //            foreach (var oComplemento in oComprobante.Complemento)
        //            {
        //                foreach (var oComplementoInterior in oComplemento.Any)
        //                {
        //                    if (oComplementoInterior.Name.Contains("TimbreFiscalDigital"))
        //                    {

        //                        XmlSerializer oSerializerComplemento = new XmlSerializer(typeof(TimbreFiscalDigital));
        //                        using (var readerComplemento = new StringReader(oComplementoInterior.OuterXml))
        //                        {
        //                            oComprobante.TimbreFiscalDigital =
        //                                (TimbreFiscalDigital)oSerializerComplemento.Deserialize(readerComplemento);
        //                        }

        //                    }
        //                }
        //            }
        //        }

        //        oComprobante.FormaPagoNom = NombreFormaPago(oComprobante.FormaPago);
        //        oComprobante.Receptor.UsoCFDINom = UsoCFDI;

        //        oComprobante.TipoDeComprobanteNom = TipoComprobante(oComprobante.TipoDeComprobante);
        //        oComprobante.QR = qr;
        //        oComprobante.Receptor.ResidenciaFiscal = nombreTipoRelacion;
        //        oComprobante.Receptor.regimenFiscalReceptorNombre = RegimenFiscal(oComprobante.Receptor.RegimenFiscalReceptor);

        //        foreach (var conceptos in oComprobante.Conceptos)
        //        {
        //            foreach (var traslados in conceptos.Impuestos.Traslados)
        //            {
        //                traslados.ImpuestoNom = Impuesto(traslados.Impuesto);
        //            }
        //        }

        //        foreach (var traslados in oComprobante.Impuestos.Traslados)
        //        {
        //            traslados.ImpuestoNom = Impuesto(traslados.Impuesto);
        //        }

        //        //Paso 2 aplicando Razor y haciendo HTML A PDF
        //        string path = @"C:\Sinfonia\wkhtmltopdf\";
        //        string pathHTMLTemp = path + "plantilla.html"; //temporal
        //        string pathHTMLPlantilla = path + "factura_v4.0.html";

        //        if (tipo == "nota")
        //        {
        //            pathHTMLPlantilla = path + "nota.html";
        //        }

        //        if (tipo == "sustitucion")
        //        {
        //            pathHTMLPlantilla = path + "sustitucion.html";
        //        }

        //        string sHtml = GetStringOfFile(pathHTMLPlantilla);
        //        string resultHtml = "";

        //        resultHtml = RazorEngine.Razor.Parse(sHtml, oComprobante);

        //        //creamos el archivo temporal
        //        System.IO.File.WriteAllText(pathHTMLTemp, resultHtml);

        //        string pathWKHTMLTOPDF = @"C:\Sinfonia\wkhtmltopdf\wkhtmltopdf.exe";

        //        ProcessStartInfo oProcessStartInfo = new ProcessStartInfo();
        //        oProcessStartInfo.UseShellExecute = false;
        //        oProcessStartInfo.FileName = pathWKHTMLTOPDF;
        //        oProcessStartInfo.Arguments =
        //            "-B 5mm -T 5mm -L 0mm -R 5mm -O Portrait -s Letter --footer-right Pag.[page]/[toPage] --footer-font-size 6 " + pathHTMLTemp + " " + pdf;

        //        using (Process oProcess = Process.Start(oProcessStartInfo))
        //        {
        //            oProcess.WaitForExit();
        //        }

        //        //eliminamos el archivo temporal
        //        System.IO.File.Delete(pathHTMLTemp);

        //        return true;
        //    }
        //    catch (Exception)
        //    {
        //        return false;
        //    }
        //}

        public Boolean GenerarPDFs(string pdf, string xml, string qr)
        {
            try
            {
                //Paso 1 - xml timbrado lo pasamos a clase
                Comprobante oComprobante;

                string pathXML = @xml;

                XmlSerializer oSerializer = new XmlSerializer(typeof(Comprobante));

                using (StreamReader reader = new StreamReader(pathXML))
                {
                    //aqui deserializamos
                    oComprobante = (Comprobante)oSerializer.Deserialize(reader);

                    //complementos
                    //foreach (var oComplemento in oComprobante.Complemento)
                    //{
                    //    foreach (var oComplementoInterior in oComplemento.Any)
                    //    {
                    //        if (oComplementoInterior.Name.Contains("TimbreFiscalDigital"))
                    //        {

                    //            XmlSerializer oSerializerComplemento = new XmlSerializer(typeof(TimbreFiscalDigital));
                    //            using (var readerComplemento = new StringReader(oComplementoInterior.OuterXml))
                    //            {
                    //                oComprobante.TimbreFiscalDigital =
                    //                    (TimbreFiscalDigital)oSerializerComplemento.Deserialize(readerComplemento);
                    //            }

                    //        }
                    //    }
                    //}
                }

                //oComprobante.FormaPagoNom = NombreFormaPago(oComprobante.FormaPago);
                //oComprobante.Receptor.UsoCFDINom = UsoCFDI;

                //oComprobante.TipoDeComprobanteNom = TipoComprobante(oComprobante.TipoDeComprobante);
                //oComprobante.QR = qr;
                //// oComprobante.Receptor.ResidenciaFiscal = nombreTipoRelacion;
                //oComprobante.Receptor.regimenFiscalReceptorNombre = RegimenFiscal(oComprobante.Receptor.RegimenFiscalReceptor);

                //foreach (var conceptos in oComprobante.Conceptos)
                //{
                //    foreach (var traslados in conceptos.Impuestos.Traslados)
                //    {
                //        traslados.ImpuestoNom = Impuesto(traslados.Impuesto);
                //    }
                //}

                //foreach (var traslados in oComprobante.Impuestos.Traslados)
                //{
                //    traslados.ImpuestoNom = Impuesto(traslados.Impuesto);
                //}

                //Paso 2 aplicando Razor y haciendo HTML A PDF
                string path = @"C:\Sinfonia\wkhtmltopdf\";
                string pathHTMLTemp = path + "plantilla.html"; //temporal
                string pathHTMLPlantilla = path + "factura_v4.0.html";


                //pathHTMLPlantilla = path + "Carta.html";



                //string sHtml = GetStringOfFile(pathHTMLPlantilla);
                //string resultHtml = "";

                //resultHtml = RazorEngine.Razor.Parse(sHtml, oComprobante);

                ////creamos el archivo temporal
                //System.IO.File.WriteAllText(pathHTMLTemp, resultHtml);

                //string pathWKHTMLTOPDF = @"C:\Sinfonia\wkhtmltopdf\wkhtmltopdf.exe";

                //ProcessStartInfo oProcessStartInfo = new ProcessStartInfo();
                //oProcessStartInfo.UseShellExecute = false;
                //oProcessStartInfo.FileName = pathWKHTMLTOPDF;
                //oProcessStartInfo.Arguments =
                //    "-B 5mm -T 5mm -L 0mm -R 5mm -O Portrait -s Letter --footer-right Pag.[page]/[toPage] --footer-font-size 6 " + pathHTMLTemp + " " + pdf;

                //using (Process oProcess = Process.Start(oProcessStartInfo))
                //{
                //    oProcess.WaitForExit();
                //}

                ////eliminamos el archivo temporal
                //System.IO.File.Delete(pathHTMLTemp);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }




        /// <summary>
        /// 
        /// </summary>
        /// <param name="pathFile"></param>
        /// <returns></returns>



        public GenerarPDFCarta(){
        
        }



        private static string GetStringOfFile(string pathFile)
        {
            string contenido = File.ReadAllText(pathFile);
            return contenido;
        }


        public bool GenerarPDF(string pdf, string xml, string qr)
        {
            throw new NotImplementedException();
        }

        private string TipoComprobante(string tipo)
        {
            string nom = "";

            switch(tipo)
            {
                case "I":
                    nom = "Ingreso";
                    break;

                case "E":
                    nom = "Egreso";
                    break;

                case "T":
                    nom = "Traslado";
                    break;

                case "P":
                    nom = "Pago";
                    break;

                case "N":
                    nom = "Nómina";
                    break;
                default:
                    nom = "Desconocido";
                    break;
            }

            return nom;
        }


        private string NombreFormaPago(string tipo)
        {
            string nom = "";

            switch (tipo)
            {
                case "01":
                    nom = "Efectivo";
                    break;
                case "02":
                    nom = "Cheque nominativo";
                    break;
                case "03":
                    nom = "Transferencia electrónica de fondos";
                    break;
                case "04":
                    nom = "Tarjeta de crédito";
                    break;
                case "05":
                    nom = "Monedero electrónico";
                    break;
                case "06":
                    nom = "Dinero electrónico";
                    break;
                case "08":
                    nom = "Vales de despensa";
                    break;
                case "12":
                    nom = "Dación en pago";
                    break;
                case "13":
                    nom = "Pago por subrogación";
                    break;
                case "14":
                    nom = "Pago por consignación";
                    break;
                case "15":
                    nom = "Condonación";
                    break;
                case "17":
                    nom = "Compensación";
                    break;
                case "23":
                    nom = "Novación";
                    break;
                case "24":
                    nom = "Confusión";
                    break;
                case "25":
                    nom = "Remisión de deuda";
                    break;
                case "26":
                    nom = "Prescripción o caducidad";
                    break;
                case "27":
                    nom = "A satisfacción del acreedor";
                    break;
                case "28":
                    nom = "Tarjeta de débito";
                    break;
                case "29":
                    nom = "Tarjeta de servicios";
                    break;
                case "99":
                    nom = "Por definir";
                    break;
                default:
                    nom = "Desconocido";
                    break;
            }

            return nom;
        }

        private string Impuesto(string impuesto)
        {
            string nom = "";

            switch (impuesto)
            {
                case "001":
                    nom = "ISR";
                    break;

                case "002":
                    nom = "IVA";
                    break;

                case "003":
                    nom = "IEPS";
                    break;

                default:
                    nom = "Desconocido";
                    break;
            }

            return nom;
        }

        private string RegimenFiscal(string regimen)
        {
            string nom = "";

            switch (regimen)
            {
                case "601":
                    nom = "General de Ley Personas Morales";
                    break;
                case "603":
                    nom = "Personas Morales con Fines no Lucrativos";
                    break;
                case "605":
                    nom = "Sueldos y Salarios e Ingresos Asimilados a Salarios";
                    break;
                case "606":
                    nom = "Arrendamiento";
                    break;
                case "607":
                    nom = "Régimen de Enajenación o Adquisición de Bienes";
                    break;
                case "608":
                    nom = "Demás ingresos";
                    break;
                case "610":
                    nom = "Residentes en el Extranjero sin Establecimiento Permanente en México";
                    break;
                case "611":
                    nom = "Ingresos por Dividendos (socios y accionistas)";
                    break;
                case "612":
                    nom = "Personas Físicas con Actividades Empresariales y Profesionales";
                    break;
                case "614":
                    nom = "Ingresos por intereses";
                    break;
                case "615":
                    nom = "Régimen de los ingresos por obtención de premios";
                    break;
                case "616":
                    nom = "Sin obligaciones fiscales";
                    break;
                case "620":
                    nom = "Sociedades Cooperativas de Producción que optan por diferir sus ingresos";
                    break;
                case "621":
                    nom = "Incorporación Fiscal";
                    break;
                case "622":
                    nom = "Actividades Agrícolas, Ganaderas, Silvícolas y Pesqueras";
                    break;
                case "623":
                    nom = "Opcional para Grupos de Sociedades";
                    break;
                case "624":
                    nom = "Coordinados";
                    break;
                case "625":
                    nom = "Régimen de las Actividades Empresariales con ingresos a través de Plataformas Tecnológicas";
                    break;
                case "626":
                    nom = "Régimen Simplificado de Confianza";
                    break;
            }

            return nom;
        }

        
    }
}