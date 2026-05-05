using System;
using System.IO;
using System.Xml.Serialization;
using System.Diagnostics;
using iTextSharp.text.pdf;
using iTextSharp.text;
using iTextSharp.text.pdf.draw;
using System.Threading.Tasks;
using System.Threading;

namespace GenerarFacturaPDF
{
    public class GenerarFacturaPDF
    {
        public Boolean GenerarPDF(string pdf, string xml, string qr, string UsoCFDI, string FormaPago, string tipo, string nombreTipoRelacion)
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
                    foreach (var oComplemento in oComprobante.Complemento)
                    {
                        foreach (var oComplementoInterior in oComplemento.Any)
                        {
                            if (oComplementoInterior.Name.Contains("TimbreFiscalDigital"))
                            {

                                XmlSerializer oSerializerComplemento = new XmlSerializer(typeof(TimbreFiscalDigital));
                                using (var readerComplemento = new StringReader(oComplementoInterior.OuterXml))
                                {
                                    oComprobante.TimbreFiscalDigital =
                                        (TimbreFiscalDigital)oSerializerComplemento.Deserialize(readerComplemento);
                                }

                            }
                        }
                    }
                }

                oComprobante.FormaPagoNom         = NombreFormaPago(oComprobante.FormaPago);
                oComprobante.Receptor.UsoCFDINom  = UsoCFDI;

                oComprobante.TipoDeComprobanteNom = TipoComprobante(oComprobante.TipoDeComprobante);
                oComprobante.QR                   = qr;
                oComprobante.Receptor.ResidenciaFiscal = nombreTipoRelacion;
                oComprobante.Receptor.regimenFiscalReceptorNombre = RegimenFiscal(oComprobante.Receptor.RegimenFiscalReceptor);

                foreach (var conceptos in oComprobante.Conceptos)
                {
                    foreach (var traslados in conceptos.Impuestos.Traslados)
                    {
                        traslados.ImpuestoNom = Impuesto(traslados.Impuesto);
                    }
                }

                foreach (var traslados in oComprobante.Impuestos.Traslados)
                {
                    traslados.ImpuestoNom = Impuesto(traslados.Impuesto);
                }

                //Paso 2 aplicando Razor y haciendo HTML A PDF
                string path = @"C:\Sinfonia\wkhtmltopdf\";
                string pathHTMLTemp = path + "plantilla.html"; //temporal
                string pathHTMLPlantilla = path + "factura_v4.0.html";

                if(tipo == "nota")
                {
                    pathHTMLPlantilla = path + "nota.html";
                }

                if (tipo == "sustitucion")
                {
                    pathHTMLPlantilla = path + "sustitucion.html";
                }

                string sHtml = GetStringOfFile(pathHTMLPlantilla);
                string resultHtml = "";

                resultHtml = RazorEngine.Razor.Parse(sHtml, oComprobante);

                //creamos el archivo temporal
                System.IO.File.WriteAllText(pathHTMLTemp, resultHtml);

                string pathWKHTMLTOPDF = @"C:\Sinfonia\wkhtmltopdf\wkhtmltopdf.exe";

                ProcessStartInfo oProcessStartInfo = new ProcessStartInfo();
                oProcessStartInfo.UseShellExecute = false;
                oProcessStartInfo.FileName = pathWKHTMLTOPDF;
                oProcessStartInfo.Arguments =
                    "-B 5mm -T 5mm -L 0mm -R 5mm -O Portrait -s Letter --footer-right Pag.[page]/[toPage] --footer-font-size 6 " + pathHTMLTemp + " " + pdf;

                using (Process oProcess = Process.Start(oProcessStartInfo))
                {
                    oProcess.WaitForExit();
                }

                //eliminamos el archivo temporal
                System.IO.File.Delete(pathHTMLTemp);

                return true;
            }
            catch (Exception)
            {
                return false; 
            }
        }





        public Boolean GenerarPDFiText(string pdf, string xml, string qr, string UsoCFDI, string FormaPago, string tipo, string nombreTipoRelacion)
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
                    foreach (var oComplemento in oComprobante.Complemento)
                    {
                        foreach (var oComplementoInterior in oComplemento.Any)
                        {
                            if (oComplementoInterior.Name.Contains("TimbreFiscalDigital"))
                            {

                                XmlSerializer oSerializerComplemento = new XmlSerializer(typeof(TimbreFiscalDigital));
                                using (var readerComplemento = new StringReader(oComplementoInterior.OuterXml))
                                {
                                    oComprobante.TimbreFiscalDigital =
                                        (TimbreFiscalDigital)oSerializerComplemento.Deserialize(readerComplemento);
                                }

                            }
                        }
                    }
                }

                oComprobante.FormaPagoNom = NombreFormaPago(oComprobante.FormaPago);
                oComprobante.Receptor.UsoCFDINom = UsoCFDI;

                oComprobante.TipoDeComprobanteNom = TipoComprobante(oComprobante.TipoDeComprobante);
                oComprobante.QR = qr;
                oComprobante.Receptor.ResidenciaFiscal = nombreTipoRelacion;
                oComprobante.Receptor.regimenFiscalReceptorNombre = RegimenFiscal(oComprobante.Receptor.RegimenFiscalReceptor);

                foreach (var conceptos in oComprobante.Conceptos)
                {
                    foreach (var traslados in conceptos.Impuestos.Traslados)
                    {
                        traslados.ImpuestoNom = Impuesto(traslados.Impuesto);
                    }
                }

                foreach (var traslados in oComprobante.Impuestos.Traslados)
                {
                    traslados.ImpuestoNom = Impuesto(traslados.Impuesto);
                }



                //        #region Factura Traslado

                // Crear documento
                Document document = new Document(PageSize.LETTER,20,20,20,20);

                //Document doc = new Document(PageSize.A4, 25, 25, 20, 20);

                try
                {
                    // Crear escritor PDF
                    PdfWriter writer = PdfWriter.GetInstance(document, new FileStream(pdf, FileMode.Create));

                    // Abrir documento
                    document.Open();

                    // Fuentes
                    BaseFont bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                    //Font fontNormal = new Font(bf, 10);
                    //Font fontBold = new Font(bf, 10, Font.BOLD);
                    //Font fontTitle = new Font(bf, 14, Font.BOLD);
                    //Font fontSmall = new Font(bf, 8);

                    Font fontHeader = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 9);
                    Font fontCell = FontFactory.GetFont(FontFactory.HELVETICA, 9);
                    //Font fontSmall = FontFactory.GetFont(FontFactory.HELVETICA, 8);

                    // Encabezado
                    //////PdfPTable headerTable = new PdfPTable(2);
                    //////headerTable.WidthPercentage = 100;
                    //////headerTable.SetWidths(new float[] { 70, 30 });

                    //////// Datos del emisor
                    //////PdfPCell emisorCell = new PdfPCell(new Phrase("ABARROTES CASA VARGAS\nRFC: ACV850817FR6\n601 General de Ley Personas Morales", fontNormal));
                    //////emisorCell.Border = Rectangle.NO_BORDER;
                    //////headerTable.AddCell(emisorCell);

                    //////// Datos fiscales
                    //////PdfPCell fiscalCell = new PdfPCell(new Phrase(
                    //////    "Folio fiscal: "+ oComprobante.TimbreFiscalDigital.UUID+"\n" +
                    //////    "Serie Folio: "+oComprobante.Serie+" "+oComprobante.Folio+"\n" +
                    //////    "Lugar de emisión: "+oComprobante.LugarExpedicion+"\n" +
                    //////    "Fecha y hora de emisión:"+oComprobante.Fecha+"", fontSmall));
                    //////fiscalCell.Border = Rectangle.NO_BORDER;
                    //////headerTable.AddCell(fiscalCell);

                    //////document.Add(headerTable);
                    ///


                    // Fuentes
                    Font fontBold = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 8);
                    Font fontNormal = FontFactory.GetFont(FontFactory.HELVETICA, 8);
                    Font fontBoldBig = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
                    Font fontSmall = FontFactory.GetFont(FontFactory.HELVETICA, 7);

                    // Tabla principal (2 columnas: logo+empresa | datos fiscales)
                    PdfPTable tablaEncabezado = new PdfPTable(2);
                    tablaEncabezado.WidthPercentage = 100;
                    tablaEncabezado.SetWidths(new float[] { 40, 60 });

                    // === Columna Izquierda ===
                    PdfPTable tablaIzquierda = new PdfPTable(1);
                    tablaIzquierda.WidthPercentage = 100;

                    // Logo
                    string logoPath = @"C:\Sinfonia\wkhtmltopdf\logo.png"; // Cambia a la ruta de tu imagen
                    if (File.Exists(logoPath))
                    {
                        Image logo = Image.GetInstance(logoPath);
                        logo.ScaleToFit(120f, 50f); // Ajusta tamaño
                        PdfPCell cellLogo = new PdfPCell(logo);
                        cellLogo.Border = Rectangle.NO_BORDER;
                        cellLogo.HorizontalAlignment = Element.ALIGN_LEFT;
                        tablaIzquierda.AddCell(cellLogo);
                    }

                    // Nombre empresa
                    tablaIzquierda.AddCell(CeldaTexto("ABARROTES CASA VARGAS", fontBoldBig, Element.ALIGN_LEFT));
                    tablaIzquierda.AddCell(CeldaTexto("RFC ACV850817FR6", fontBold, Element.ALIGN_LEFT));
                    tablaIzquierda.AddCell(CeldaTexto("601 General de Ley Personas Morales", fontNormal, Element.ALIGN_LEFT));

                    // === Columna Derecha ===
                    PdfPTable tablaDerecha = new PdfPTable(2);
                    tablaDerecha.WidthPercentage = 100;
                    tablaDerecha.SetWidths(new float[] { 40, 60 });

                    tablaDerecha.AddCell(CeldaTexto("Folio fiscal", fontNormal, Element.ALIGN_LEFT));
                    tablaDerecha.AddCell(CeldaTexto(oComprobante.TimbreFiscalDigital.UUID, fontBold, Element.ALIGN_LEFT));

                    tablaDerecha.AddCell(CeldaTexto("Serie", fontNormal, Element.ALIGN_LEFT));
                    tablaDerecha.AddCell(CeldaTexto(oComprobante.Serie, fontBold, Element.ALIGN_LEFT));

                    tablaDerecha.AddCell(CeldaTexto("Folio", fontNormal, Element.ALIGN_LEFT));
                    tablaDerecha.AddCell(CeldaTexto(oComprobante.Folio, fontBold, Element.ALIGN_LEFT));

                    tablaDerecha.AddCell(CeldaTexto("Lugar de emisión", fontNormal, Element.ALIGN_LEFT));
                    tablaDerecha.AddCell(CeldaTexto(oComprobante.LugarExpedicion, fontNormal, Element.ALIGN_LEFT));

                    tablaDerecha.AddCell(CeldaTexto("Fecha y hora de emisión", fontNormal, Element.ALIGN_LEFT));
                    tablaDerecha.AddCell(CeldaTexto(oComprobante.Fecha.ToString("dd/MM/yyyy HH:mm:ss"), fontBold, Element.ALIGN_LEFT));

                    tablaDerecha.AddCell(CeldaTexto("Tipo de comprobante", fontNormal, Element.ALIGN_LEFT));
                    tablaDerecha.AddCell(CeldaTexto("I Ingreso", fontBold, Element.ALIGN_LEFT));

                    tablaDerecha.AddCell(CeldaTexto("RFC proveedor de certificación", fontNormal, Element.ALIGN_LEFT));
                    tablaDerecha.AddCell(CeldaTexto(oComprobante.TimbreFiscalDigital.RfcProvCertif, fontBold, Element.ALIGN_LEFT));

                    // Agregar columnas a tabla principal
                    PdfPCell cellIzq = new PdfPCell(tablaIzquierda);
                    cellIzq.Border = Rectangle.NO_BORDER;

                    PdfPCell cellDer = new PdfPCell(tablaDerecha);
                    cellDer.Border = Rectangle.NO_BORDER;

                    tablaEncabezado.AddCell(cellIzq);
                    tablaEncabezado.AddCell(cellDer);

                    document.Add(tablaEncabezado);

                    // Línea separadora inferior
                    Chunk linea = new Chunk(new iTextSharp.text.pdf.draw.LineSeparator(1f, 100f, BaseColor.BLACK, Element.ALIGN_CENTER, -2));
                    document.Add(linea);

                    // Espacio
                  

                    // Datos del cliente
                    //////PdfPTable clientTable = new PdfPTable(2);
                    //////clientTable.WidthPercentage = 100;

                    //////clientTable.AddCell(Celda("Cliente:", fontBold));
                    //////clientTable.AddCell(Celda(oComprobante.Receptor.Nombre, fontNormal));

                    //////clientTable.AddCell(Celda("RFC:", fontBold));
                    //////clientTable.AddCell(Celda(oComprobante.Receptor.Rfc, fontNormal));

                    //////clientTable.AddCell(Celda("Uso de CFDI:", fontBold));
                    //////clientTable.AddCell(Celda(oComprobante.Receptor.UsoCFDI + " " + oComprobante.Receptor.UsoCFDINom, fontNormal));

                    //////clientTable.AddCell(Celda("Domicilio Fiscal:", fontBold));
                    //////clientTable.AddCell(Celda(oComprobante.Receptor.DomicilioFiscalReceptor, fontNormal));

                    //////clientTable.AddCell(Celda("Regimen Fiscal:", fontBold));
                    //////clientTable.AddCell(Celda(RegimenFiscal(oComprobante.Receptor.RegimenFiscalReceptor), fontNormal));

                    //////document.Add(clientTable);
                    ///


                    // Tabla principal (3 columnas)
                    PdfPTable tablaCliente = new PdfPTable(3);
                    tablaCliente.WidthPercentage = 100;
                    tablaCliente.SetWidths(new float[] { 40, 30, 30 });

                    // Columna 1: Cliente + Domicilio Fiscal
                    PdfPTable col1 = new PdfPTable(1);
                    col1.AddCell(CeldaTexto("Cliente", fontNormal, Rectangle.NO_BORDER));
                    col1.AddCell(CeldaTexto(oComprobante.Receptor.Nombre, fontBold, Rectangle.NO_BORDER));
                    col1.AddCell(CeldaTexto("Domicilio Fiscal", fontNormal, Rectangle.NO_BORDER));
                    col1.AddCell(CeldaTexto(oComprobante.Receptor.DomicilioFiscalReceptor, fontBold, Rectangle.NO_BORDER));

                    // Columna 2: RFC + Régimen Fiscal
                    PdfPTable col2 = new PdfPTable(1);
                    col2.AddCell(CeldaTexto("RFC", fontNormal, Rectangle.NO_BORDER));
                    col2.AddCell(CeldaTexto(oComprobante.Receptor.Rfc, fontBold, Rectangle.NO_BORDER));
                    col2.AddCell(CeldaTexto("Régimen Fiscal", fontNormal, Rectangle.NO_BORDER));
                    col2.AddCell(CeldaTexto(oComprobante.Receptor.regimenFiscalReceptorNombre, fontBold, Rectangle.NO_BORDER));

                    // Columna 3: Uso de CFDI
                    PdfPTable col3 = new PdfPTable(1);
                    col3.AddCell(CeldaTexto("Uso de CFDI", fontNormal, Rectangle.NO_BORDER));
                    col3.AddCell(CeldaTexto(oComprobante.Receptor.UsoCFDI + " " + oComprobante.Receptor.UsoCFDINom, fontBold, Rectangle.NO_BORDER));

                    // Agregar las 3 columnas a la tabla principal
                    tablaCliente.AddCell(new PdfPCell(col1) { Border = Rectangle.NO_BORDER });
                    tablaCliente.AddCell(new PdfPCell(col2) { Border = Rectangle.NO_BORDER });
                    tablaCliente.AddCell(new PdfPCell(col3) { Border = Rectangle.NO_BORDER });

                    document.Add(tablaCliente);

                    // Línea inferior
                    Chunk lineaInferior = new Chunk(new iTextSharp.text.pdf.draw.LineSeparator(1f, 100f, BaseColor.BLACK, Element.ALIGN_CENTER, -2));
                    document.Add(lineaInferior);




                    // Espacio
                    

                    // Tabla de conceptos
                    PdfPTable itemsTable = new PdfPTable(7);
                    itemsTable.WidthPercentage = 100;
                    itemsTable.SetWidths(new float[] { 10, 10, 30, 10, 10,10, 10 });

                    // Encabezados de tabla
                    itemsTable.AddCell(Celda("Código", fontHeader));
                    itemsTable.AddCell(Celda("Unidad", fontHeader));
                    itemsTable.AddCell(Celda("Descripción", fontHeader));
                    itemsTable.AddCell(Celda("Cantidad", fontHeader));
                    itemsTable.AddCell(Celda("Unitario", fontHeader));
                    itemsTable.AddCell(Celda("Descuento", fontHeader));
                    itemsTable.AddCell(Celda("Importe", fontHeader));

                    document.Add(itemsTable);

                    foreach (var item in oComprobante.Conceptos)
                    {
                        itemsTable = new PdfPTable(7);
                        itemsTable.WidthPercentage = 100;
                        itemsTable.SetWidths(new float[] { 10, 10, 30, 10, 10, 10, 10 });
                        // Concepto (ejemplo)
                        //itemsTable.AddCell(new Phrase(item.NoIdentificacion, fontNormal));
                        //itemsTable.AddCell(new Phrase(item.Unidad, fontNormal));
                        //itemsTable.AddCell(new Phrase(item.Descripcion + "\nCódigo SAT: " + item.ClaveProdServ, fontNormal));
                        //itemsTable.AddCell(new Phrase(item.Cantidad.ToString("0.00"), fontNormal));
                        //itemsTable.AddCell(new Phrase("$"+item.ValorUnitario, fontNormal));
                        //itemsTable.AddCell(new Phrase("$"+item.Descuento, fontNormal));
                        //itemsTable.AddCell(new Phrase("$"+item.Importe, fontNormal));

                        itemsTable.AddCell(CeldaArriba(item.NoIdentificacion, fontCell));
                        itemsTable.AddCell(CeldaArriba(item.Unidad + "\n" +item.ClaveUnidad, fontCell));
                        itemsTable.AddCell(CeldaArriba(item.Descripcion + "\nCódigo SAT: " + item.ClaveProdServ, fontCell));
                        itemsTable.AddCell(CeldaArriba(item.Cantidad.ToString("N2"), fontCell));
                        itemsTable.AddCell(CeldaArriba(item.ValorUnitario.ToString("C"), fontCell));
                        itemsTable.AddCell(CeldaArriba(item.Descuento.ToString("C"), fontCell));
                        itemsTable.AddCell(CeldaArriba(item.Importe.ToString("C"), fontCell));

                        document.Add(itemsTable);

                        // Impuestos
                        

                        if (item.Impuestos != null)
                        {

                            int i = 0;

                            foreach (var oTraslado in item.Impuestos.Traslados)
                            {
                                //PdfPTable taxesTable = new PdfPTable(4);
                                //taxesTable.WidthPercentage = 100;
                                //taxesTable.HorizontalAlignment = Element.ALIGN_RIGHT;
                                //taxesTable.SetWidths(new float[] { 40, 20, 20, 20 });

                                //taxesTable.AddCell(new Phrase("Traslado Impuesto:", fontBold));
                                //taxesTable.AddCell(new Phrase("Tasa", fontBold));
                                //taxesTable.AddCell(new Phrase("Base", fontBold));
                                //taxesTable.AddCell(new Phrase("Importe", fontBold));

                                //taxesTable.AddCell(new Phrase(oTraslado.Impuesto + " " + oTraslado.ImpuestoNom, fontNormal));
                                //taxesTable.AddCell(new Phrase(oTraslado.TasaOCuota + "%", fontNormal));
                                //taxesTable.AddCell(new Phrase("$" + oTraslado.Base, fontNormal));
                                //taxesTable.AddCell(new Phrase("$" + oTraslado.Importe, fontNormal));




                                PdfPTable tablaTraslados = new PdfPTable(2);
                                tablaTraslados.WidthPercentage = 80;
                                
                                tablaTraslados.SetWidths(new float[] { 15, 85 });
                                tablaTraslados.HorizontalAlignment = Element.ALIGN_LEFT;

                                if (i == 0) { 
                                tablaTraslados.AddCell(CeldaArriba("Traslado", fontCell));
                                tablaTraslados.AddCell(CeldaArriba($"Impuesto: {oTraslado.Impuesto} {oTraslado.ImpuestoNom}   Tasa o cuota: {oTraslado.TasaOCuota:0.000000%}   Base: {oTraslado.Base:N2}   Importe: {oTraslado.Importe:C}", fontSmall));
                                }
                                else
                                {
                                    tablaTraslados.AddCell(Celda("Traslado", fontCell));
                                    tablaTraslados.AddCell(Celda($"Impuesto: {oTraslado.Impuesto} {oTraslado.ImpuestoNom}   Tasa o cuota: {oTraslado.TasaOCuota:0.000000%}   Base: {oTraslado.Base:N2}   Importe: {oTraslado.Importe:C}", fontSmall));
                                }
                                i++;
                                document.Add(tablaTraslados);



                                //taxesTable.AddCell(new Phrase("003 IEPS", fontNormal));
                                //taxesTable.AddCell(new Phrase("0.000000%", fontNormal));
                                //taxesTable.AddCell(new Phrase("1617.17", fontNormal));
                                //taxesTable.AddCell(new Phrase("$0.00", fontNormal));
                                //if (!agregado)
                                //{
                                //    document.Add(itemsTable);
                                //    agregado = true;
                                //}
                                //document.Add(taxesTable);

                            }
                        }
                        //if(!agregado)
                        //document.Add(itemsTable);

                        // Espacio
                        //Paragraph linea = new Paragraph(new Chunk(new LineSeparator(0.5f, 100, BaseColor.BLACK, Element.ALIGN_CENTER, 0)));
                        //document.Add(linea);
                    }

                    document.Add(new Paragraph("\n"));
                    // Totales
                    PdfPTable totalsTable = new PdfPTable(2);
                    totalsTable.WidthPercentage = 40;
                    totalsTable.HorizontalAlignment = Element.ALIGN_RIGHT;

                    totalsTable.AddCell(Celda("Subtotal:", fontBold));
                    totalsTable.AddCell(Celda("$"+oComprobante.SubTotal, fontNormal));

                    totalsTable.AddCell(Celda("Descuento:", fontBold));
                    totalsTable.AddCell(Celda("$" + oComprobante.Descuento, fontNormal));

                    foreach (var oTraslado in oComprobante.Impuestos.Traslados)
                    {
                        totalsTable.AddCell(Celda(oTraslado.Impuesto + " " + oTraslado.ImpuestoNom + " (" + oTraslado.TasaOCuota + "%)", fontBold));
                        totalsTable.AddCell(Celda("$" + oTraslado.Importe, fontNormal));
                    }
                    //totalsTable.AddCell(new Phrase("003 IEPS (0.000000%):", fontBold));
                    //totalsTable.AddCell(new Phrase("$0.00", fontNormal));

                    totalsTable.AddCell(Celda("Total:", fontBold));
                    totalsTable.AddCell(Celda("$" + oComprobante.Total, fontBold));

                    document.Add(totalsTable);
                    document.Add(new Paragraph("\n"));
                    // Condiciones de pago
                    //////PdfPTable paymentTable = new PdfPTable(4);
                    //////paymentTable.WidthPercentage = 100;

                    //////paymentTable.AddCell(Celda("Condiciones de pago", fontBold));
                    //////paymentTable.AddCell(Celda("Moneda:", fontBold));
                    //////paymentTable.AddCell(Celda("MXN", fontNormal));
                    //////paymentTable.AddCell(Celda("", fontNormal));

                    //////paymentTable.AddCell(Celda("", fontNormal));
                    //////paymentTable.AddCell(Celda("Método de pago:", fontBold));
                    //////paymentTable.AddCell(Celda(oComprobante.MetodoPago, fontNormal));
                    //////paymentTable.AddCell(Celda  (NombreMetodoPago(oComprobante.MetodoPago), fontNormal));

                    //////paymentTable.AddCell(Celda("", fontNormal));
                    //////paymentTable.AddCell(Celda("Forma de pago:", fontBold));
                    //////paymentTable.AddCell(Celda(oComprobante.FormaPago, fontNormal));
                    //////paymentTable.AddCell(Celda(NombreFormaPago(oComprobante.FormaPago), fontNormal));

                    //////document.Add(paymentTable);
                    ///
                    PdfPTable tablaPago = new PdfPTable(4);
                    tablaPago.WidthPercentage = 100;
                    tablaPago.SetWidths(new float[] { 20, 30, 25, 25 });

                    // Encabezados
                    tablaPago.AddCell(CeldaTexto("Moneda", fontNormal, Rectangle.NO_BORDER));
                    tablaPago.AddCell(CeldaTexto("Método de pago", fontNormal, Rectangle.NO_BORDER));
                    tablaPago.AddCell(CeldaTexto("Forma de pago", fontNormal, Rectangle.NO_BORDER));
                    tablaPago.AddCell(CeldaTexto("Condiciones de pago", fontNormal, Rectangle.NO_BORDER));

                    // Valores
                    tablaPago.AddCell(CeldaTexto("MXN", fontBold, Rectangle.NO_BORDER));
                    tablaPago.AddCell(CeldaTexto(oComprobante.MetodoPago+" "+ NombreMetodoPago(oComprobante.MetodoPago), fontBold, Rectangle.NO_BORDER));
                    tablaPago.AddCell(CeldaTexto(oComprobante.FormaPago + " " + NombreFormaPago(oComprobante.FormaPago), fontBold, Rectangle.NO_BORDER));
                    tablaPago.AddCell(CeldaTexto("", fontBold, Rectangle.NO_BORDER));

                    document.Add(tablaPago);

                    //if (!File.Exists(qr))
                    //{
                    //    Thread.Sleep(10000);
                    //}



                    int intentosMaximos = 10;
                    Image qrImageP = null;

                    for (int i = 0; i < intentosMaximos; i++)
                    {
                        if (System.IO.File.Exists(qr))
                        {
                            // 1. Verificar que el archivo no esté en blanco (0 bytes)
                            long tamañoArchivo = new System.IO.FileInfo(qr).Length;

                            if (tamañoArchivo > 0)
                            {

                                try
                                {
                                    // 2. Intentar cargar la imagen para ver si no está corrupta
                                    qrImageP = Image.GetInstance(qr);
                                    break;
                                }
                                catch (Exception)
                                {
                                    // Si entra aquí, el archivo existe pero está incompleto o corrupto
                                    // (Windows lo está cerrando o se guardó mal)
                                }
                            }
                        }
                        System.Threading.Thread.Sleep(500);
                    }









                    Font fontVerySmall = new Font(bf, 6);
                    // Crear tabla para el footer (2 columnas: QR y texto)
                    PdfPTable footerTable = new PdfPTable(2);
                    footerTable.WidthPercentage = 100;
                    footerTable.SetWidths(new float[] { 25, 75 });

                    // --- Columna 1: Código QR ---
                    //Image qrImage = Image.GetInstance(qr);
                    qrImageP.ScaleToFit(120, 120);

                    PdfPCell qrCell = new PdfPCell(qrImageP);
                    qrCell.Border = Rectangle.NO_BORDER;
                    qrCell.HorizontalAlignment = Element.ALIGN_CENTER;
                    footerTable.AddCell(qrCell);

                    // --- Columna 2: Información de certificación ---
                    string cadenaOriginal = "||"+oComprobante.TimbreFiscalDigital.Version+"|"+oComprobante.TimbreFiscalDigital.UUID+"|"+oComprobante.TimbreFiscalDigital.FechaTimbrado+"|"+oComprobante.TimbreFiscalDigital.RfcProvCertif+"|"+oComprobante.TimbreFiscalDigital.SelloCFD+"|"+oComprobante.TimbreFiscalDigital.NoCertificadoSAT+"||";

                    string certificacionText =
                        "Número de certificado SAT:\n"+ oComprobante.TimbreFiscalDigital.NoCertificadoSAT+ "\n\n" +
                        "Fecha y hora de certificación:\n"+ oComprobante.TimbreFiscalDigital.FechaTimbrado+ "\n\n" +
                        "Cadena original del complemento de certificación digital del SAT:\n" +
                        cadenaOriginal + "\n\n" +
                        "Sello digital del SAT:\n"+ oComprobante.TimbreFiscalDigital.SelloSAT+ "\n\n" +
                        "Sello digital del CFDI:\n"+ oComprobante.TimbreFiscalDigital.SelloCFD;

                    PdfPCell infoCell = new PdfPCell(new Phrase(certificacionText, fontVerySmall));
                    infoCell.Border = Rectangle.NO_BORDER;
                    footerTable.AddCell(infoCell);

                    

                    // Agregar separador antes del footer
                    document.Add(new Chunk(new iTextSharp.text.pdf.draw.LineSeparator(0.5f, 100f, BaseColor.GRAY, Element.ALIGN_CENTER, -1)));
                    document.Add(new Paragraph("\n"));

                    // Agregar footer al documento
                    document.Add(footerTable);

                    document.Add(new Paragraph("\n"));

                    PdfPTable tablainfo = new PdfPTable(1);
                    tablainfo.WidthPercentage = 80;
                    tablaCliente.HorizontalAlignment = Element.ALIGN_CENTER;
                    tablainfo.AddCell(CeldaTextoCentrado("Este Documento es una representación impresa de un CFDI", fontNormal, Rectangle.NO_BORDER));
                    document.Add(tablainfo);



                }
                catch (Exception ex)
                {
                   // MessageBox.Show("Error al generar PDF: " + ex.Message);
                }
                finally
                {
                    document.Close();
                }

                //        #endregion

                //////////////////////////Paso 2 aplicando Razor y haciendo HTML A PDF
                ////////////////////////string path = @"C:\Sinfonia\wkhtmltopdf\";
                ////////////////////////string pathHTMLTemp = path + "plantilla.html"; //temporal
                ////////////////////////string pathHTMLPlantilla = path + "factura_v4.0.html";

                ////////////////////////if (tipo == "nota")
                ////////////////////////{
                ////////////////////////    pathHTMLPlantilla = path + "nota.html";
                ////////////////////////}

                ////////////////////////if (tipo == "sustitucion")
                ////////////////////////{
                ////////////////////////    pathHTMLPlantilla = path + "sustitucion.html";
                ////////////////////////}

                ////////////////////////string sHtml = GetStringOfFile(pathHTMLPlantilla);
                ////////////////////////string resultHtml = "";

                ////////////////////////resultHtml = RazorEngine.Razor.Parse(sHtml, oComprobante);

                //////////////////////////creamos el archivo temporal
                ////////////////////////System.IO.File.WriteAllText(pathHTMLTemp, resultHtml);

                ////////////////////////string pathWKHTMLTOPDF = @"C:\Sinfonia\wkhtmltopdf\wkhtmltopdf.exe";

                ////////////////////////ProcessStartInfo oProcessStartInfo = new ProcessStartInfo();
                ////////////////////////oProcessStartInfo.UseShellExecute = false;
                ////////////////////////oProcessStartInfo.FileName = pathWKHTMLTOPDF;
                ////////////////////////oProcessStartInfo.Arguments =
                ////////////////////////    "-B 5mm -T 5mm -L 0mm -R 5mm -O Portrait -s Letter --footer-right Pag.[page]/[toPage] --footer-font-size 6 " + pathHTMLTemp + " " + pdf;

                ////////////////////////using (Process oProcess = Process.Start(oProcessStartInfo))
                ////////////////////////{
                ////////////////////////    oProcess.WaitForExit();
                ////////////////////////}

                //////////////////////////eliminamos el archivo temporal
                ////////////////////////System.IO.File.Delete(pathHTMLTemp);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private PdfPCell Celda(string texto, Font fuente)
        {
            var celda = new PdfPCell(new Phrase(texto, fuente));
            celda.Border = Rectangle.NO_BORDER; // sin bordes
            return celda;
        }

        private PdfPCell CeldaArriba(string texto, Font fuente)
        {
            var celda = new PdfPCell(new Phrase(texto, fuente));
            celda.Border = Rectangle.TOP_BORDER; // sin bordes
            return celda;
        }

        private PdfPCell CeldaTexto(string texto, Font fuente, int alineacion)
        {
            PdfPCell celda = new PdfPCell(new Phrase(texto, fuente));
            celda.Border = Rectangle.NO_BORDER;
            celda.HorizontalAlignment = alineacion;
            return celda;
        }

        private PdfPCell CeldaTextoCentrado(string texto, Font fuente, int alineacion)
        {
            PdfPCell celda = new PdfPCell(new Phrase(texto, fuente));
            celda.Border = Rectangle.NO_BORDER;
            celda.HorizontalAlignment = Element.ALIGN_CENTER;
            return celda;
        }

        private static string GetStringOfFile(string pathFile)
        {
            string contenido = File.ReadAllText(pathFile);
            return contenido;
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

        private string NombreMetodoPago(string tipo)
        {
            string nom = "";

            switch (tipo)
            {
                case "PUE":
                    nom = "Pago en una sola exhibición";
                    break;
                case "PPD":
                    nom = "Pago en Parcialidades o Diferido";
                    break;
                
                default:
                    nom = "";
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