using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using Core.Modelos;
using Core.Interfaces.Configuraciones;
using Repositorio.Configuraciones;
using System.Xml;
using Core.Auxiliares;

namespace Facturacion
{
    public class PlantillaFacturaTermica
    {
        IVariablesConfiguracion iVariables;
        XmlDocument xml = new XmlDocument();
        bool tipoAncho  = false;
        String urlQR    = "C:/Sinfonia/Facturas/";
        Font font;
        String title;
        XmlNode emisor;
        XmlNode comprobante;
        XmlNode timbre;
        XmlNode receptor;
        XmlNodeList conceptos;
        XmlNode impuestos;
        XmlNodeList traslados;
        String urlImage;

        public PlantillaFacturaTermica(String urlString, Font font)
        {
            this.font       = new Font(font.Family, font.Size - 2f, font.Style);
            this.iVariables = new DAOVariableConfiguracion();
            this.xml.Load(urlString);
            esImpresoraTicketGrande();
            cargarInformacionBasica();
            cargarNodos();
            cargarLogo();
        }

        private void cargarNodos()
        {
            emisor      = xml.GetElementsByTagName("cfdi:Emisor")[0];
            comprobante = xml.GetElementsByTagName("cfdi:Comprobante")[0];
            timbre      = xml.GetElementsByTagName("tfd:TimbreFiscalDigital")[0];
            receptor    = xml.GetElementsByTagName("cfdi:Receptor")[0];
            conceptos   = xml.GetElementsByTagName("cfdi:Concepto");
            
            XmlNamespaceManager namespaceManager = new XmlNamespaceManager(xml.NameTable);
            namespaceManager.AddNamespace("cfdi", comprobante.NamespaceURI);

            impuestos = xml.DocumentElement.SelectSingleNode("/cfdi:Comprobante/cfdi:Impuestos", namespaceManager);
            traslados = xml.DocumentElement.SelectNodes("/cfdi:Comprobante/cfdi:Impuestos/cfdi:Traslados/cfdi:Traslado", namespaceManager);
            urlQR     = urlQR + timbre.Attributes.GetNamedItem("UUID").Value + ".jpg";
        }

        private void cargarInformacionBasica()
        {
            Result<VariableConfiguracion> res = iVariables.obtenerVariableSN(Sesion.usuario.idSucursal, "TITULO_TICKET");

            if (res.isSuccess())
            {
                title = res.getResult().valor;
            }
            else
            {
                title = "ABARROTES CASA VARGAS SA DE CV";
            }
        }

        private void cargarLogo()
        {
            Result<VariableConfiguracion> res = iVariables.obtenerVariableSN(Sesion.usuario.idSucursal, "LOGO_TICKET");

            if (res.isSuccess())
            {
                urlImage = res.getResult().valor;
            }
            else
            {
                urlImage = "C:/Sinfonia/ticket_default.jpg";
            }
        }

        private void esImpresoraTicketGrande()
        {
            Result<VariableConfiguracion> res = iVariables.obtenerVariable(Sesion.usuario.idSucursal, Sesion.usuario.idCaja, "IMPRESORA_TICKET_GRANDE");

            if (res.isSuccess())
            {
                tipoAncho = Convert.ToBoolean(res.getResult().valor);
            }
        }

        public IElement getPlantilla()
        {
            PdfPTable table                       = new PdfPTable(1);
            table.DefaultCell.Border              = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_LEFT;
            table.HorizontalAlignment             = Element.ALIGN_LEFT;
            table.WidthPercentage                 = tipoAncho ? 48 : 33;

            table.AddCell(getHeaderGeneral());
            table.AddCell(getHeaderFacturacion());
            getConceptos(table);

            table.AddCell(getTotales());
            getSellos(table);

            table.AddCell(getPieTicket());

            return table;
        }

        private PdfPTable getHeaderGeneral()
        {
            PdfPTable table                       = new PdfPTable(1);
            table.DefaultCell.Border              = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.DefaultCell.PaddingTop          = 10;
            Font titleFont                        = new Font(font.Family, 8.0f + 2f, Font.BOLD);
            iTextSharp.text.Image imagen          = iTextSharp.text.Image.GetInstance(urlImage);

            imagen.BorderWidth = 0;
            imagen.Alignment   = Element.ALIGN_CENTER;
            imagen.ScaleAbsolute(150, 100);

            PdfPCell cell = new PdfPCell();
            cell.Border   = Rectangle.NO_BORDER;

            cell.AddElement(imagen);
            table.AddCell(cell);
            table.AddCell(new Paragraph(title, titleFont));

            return table;
        }

        private PdfPTable getHeaderFacturacion()
        {
            PdfPTable table                       = new PdfPTable(1);
            table.DefaultCell.Border              = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_LEFT;

            table.AddCell(campoValor("RFC Emisor: ", emisor.Attributes.GetNamedItem("Rfc").Value));
            table.AddCell(campoValor("Régimen Fiscal Emisor", emisor.Attributes.GetNamedItem("RegimenFiscal").Value + " General De Ley Personas Morales"));
            table.AddCell(campoValor("Folio Fiscal", timbre.Attributes.GetNamedItem("UUID").Value));
            table.AddCell(campoValor("Serie", comprobante.Attributes.GetNamedItem("Serie").Value));
            table.AddCell(campoValor("Folio", comprobante.Attributes.GetNamedItem("Folio").Value));
            table.AddCell(campoValor("Lugar de Emisión", comprobante.Attributes.GetNamedItem("LugarExpedicion").Value));
            table.AddCell(campoValor("Fecha y Hora de Emisión", comprobante.Attributes.GetNamedItem("Fecha").Value));

            if (comprobante.Attributes.GetNamedItem("TipoDeComprobante").Value == "E")
            {
                table.AddCell(campoValor("Tipo de Comprobante", comprobante.Attributes.GetNamedItem("TipoDeComprobante").Value + " Egreso"));
            }
            else
            {
                table.AddCell(campoValor("Tipo de Comprobante", comprobante.Attributes.GetNamedItem("TipoDeComprobante").Value + " Ingreso"));
            }

            if (comprobante.Attributes.GetNamedItem("TipoDeComprobante").Value == "E")
            {
                XmlNodeList CfdiRelacionados = xml.GetElementsByTagName("cfdi:CfdiRelacionados");
                XmlNode CfdiRelacionado      = CfdiRelacionados[0];
                XmlNodeList relacionado      = CfdiRelacionado.ChildNodes;

                foreach (XmlNode uuid in relacionado)
                {
                    table.AddCell(campoValor("CFDI Relacionado", uuid.Attributes.GetNamedItem("UUID").Value));
                }
            }

            table.AddCell(campoValor("\n", ""));
            table.AddCell(campoValor("RFC Receptor", receptor.Attributes.GetNamedItem("Rfc").Value));
            table.AddCell(campoValor("Nombre Receptor: ", receptor.Attributes.GetNamedItem("Nombre").Value));

            if (comprobante.Attributes.GetNamedItem("TipoDeComprobante").Value == "E")
            {
                XmlNodeList CfdiRelacionados = xml.GetElementsByTagName("cfdi:CfdiRelacionados");

                foreach (XmlNode relacionados in CfdiRelacionados)
                {
                    table.AddCell(campoValor("Tipo de relación de CFDI", relacionados.Attributes.GetNamedItem("TipoRelacion").Value));
                }
            }
            else
            {
                table.AddCell(campoValor("Uso de CFDI", receptor.Attributes.GetNamedItem("UsoCFDI").Value));
            }

            table.AddCell(campoValor("\n", ""));
            table.AddCell(campoValor("Método de Pago", comprobante.Attributes.GetNamedItem("MetodoPago").Value));
            table.AddCell(campoValor("Forma de Pago", comprobante.Attributes.GetNamedItem("FormaPago").Value));
            table.AddCell(campoValor("Moneda", comprobante.Attributes.GetNamedItem("Moneda").Value));

            table.AddCell(new Paragraph("\n", font));
            table.AddCell(campoValor("Conceptos ", ""));

            return table;
        }

        private PdfPTable getConceptos(PdfPTable table)
        {
            Font seccionFont = new Font(font.Family, font.Size + 1f, font.Style);
            String[] headers = { "CT", "UD", "NoId", "DESC", "P. UNIT.", "IMPORTE" };
            float[] widths   = { 10, 10, 15, 25, 20, 20 };
            PdfPCell cell    = new PdfPCell();
            Paragraph p      = new Paragraph();
            PdfPTable header = new PdfPTable(headers.Length);

            header.DefaultCell.Border = Rectangle.NO_BORDER;
            header.SetWidths(widths);

            foreach (var item in headers)
            {
                cell = new PdfPCell();
                p    = new Paragraph(item, font);
                cell.AddElement(p);
                header.AddCell(cell);
            }

            table.AddCell(header);

            foreach (XmlNode item in conceptos)
            {
                String descripcion  = item.Attributes.GetNamedItem("Descripcion").Value;
                descripcion         = descripcion.Length > 21 ? descripcion.Substring(0, 21) : descripcion;
                PdfPTable tempTable = new PdfPTable(headers.Length);

                tempTable.DefaultCell.Border = Rectangle.NO_BORDER;
                tempTable.SetWidths(widths);

                PdfPCell temp = new PdfPCell();
                p.Alignment = Element.ALIGN_LEFT;

                tempTable.AddCell(new Paragraph(item.Attributes.GetNamedItem("Cantidad").Value, font));
                tempTable.AddCell(new Paragraph(item.Attributes.GetNamedItem("Unidad").Value, font));
                tempTable.AddCell(new Paragraph(item.Attributes.GetNamedItem("NoIdentificacion").Value, font));
                tempTable.AddCell(new Paragraph(descripcion, font));
                tempTable.AddCell(new Paragraph(Decimal.Parse(item.Attributes.GetNamedItem("ValorUnitario").Value).ToString("N"), font));
                tempTable.AddCell(new Paragraph(Decimal.Parse(item.Attributes.GetNamedItem("Importe").Value).ToString("N"), font));

                table.AddCell(tempTable);
            }

            return table;
        }

        private PdfPTable getTotales()
        {
            PdfPTable table           = new PdfPTable(1);
            table.DefaultCell.Padding = 0;
            table.DefaultCell.Border  = Rectangle.NO_BORDER;
            float[] widths            = { 45, 15, 40 };
            PdfPCell cell             = new PdfPCell();

            cell.AddElement(createRenglonTotal("Subtotal", Decimal.Parse(comprobante.Attributes.GetNamedItem("SubTotal").Value), widths));
            cell.AddElement(createRenglonTotal("Descuento", Decimal.Parse(comprobante.Attributes.GetNamedItem("Descuento").Value), widths));

            Decimal iva  = 0;
            Decimal ieps = 0;

            foreach (XmlNode item in traslados)
            {
                EsquemaImpuesto imp = (EsquemaImpuesto)Int32.Parse(item.Attributes.GetNamedItem("Impuesto").Value);
                Decimal valor       = Decimal.Parse(item.Attributes.GetNamedItem("Importe").Value);

                if (EsquemaImpuesto.IEPS.Equals(imp))
                {
                    ieps = valor;
                }
                else if (EsquemaImpuesto.IVA.Equals(imp))
                {
                    iva = valor;
                }
            }

            cell.AddElement(createRenglonTotal("T. IVA", iva, widths));
            cell.AddElement(createRenglonTotal("T. IEPS", ieps, widths));
            cell.AddElement(createRenglonTotal("Total", Decimal.Parse(comprobante.Attributes.GetNamedItem("Total").Value), widths));
            cell.Border = Rectangle.NO_BORDER;
            table.AddCell(cell);

            return table;
        }

        private PdfPTable getSellos(PdfPTable table)
        {
            string cadena = "||" + timbre.Attributes.GetNamedItem("Version").Value + "|" + timbre.Attributes.GetNamedItem("UUID").Value + "|" +
                            timbre.Attributes.GetNamedItem("FechaTimbrado").Value + "|" + timbre.Attributes.GetNamedItem("RfcProvCertif").Value + "|" +
                            timbre.Attributes.GetNamedItem("SelloCFD").Value + "|" + timbre.Attributes.GetNamedItem("NoCertificadoSAT").Value + "||";

            table.AddCell(campoValor("Sello Digital del CFDI", timbre.Attributes.GetNamedItem("SelloCFD").Value));
            table.AddCell(campoValor("Sello Digital del SAT", timbre.Attributes.GetNamedItem("SelloSAT").Value));
            table.AddCell(campoValor("Cadena Original del Complemento de Certificación Digital del SAT", cadena));
            table.AddCell(campoValor("Número de Certificado", comprobante.Attributes.GetNamedItem("NoCertificado").Value));
            table.AddCell(campoValor("Número de Certificado SAT", timbre.Attributes.GetNamedItem("NoCertificadoSAT").Value));
            table.AddCell(campoValor("Fecha Certificación", timbre.Attributes.GetNamedItem("FechaTimbrado").Value));
            table.AddCell(campoValor("RFC Proveedor de Certificación", timbre.Attributes.GetNamedItem("RfcProvCertif").Value));

            return table;
        }

        private PdfPTable getPieTicket()
        {
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.DefaultCell.PaddingTop = 10;
            table.DefaultCell.PaddingBottom = 20;
            Font titleFont = new Font(font.Family, 8.0f + 2f, Font.BOLD);
            iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(urlQR);

            imagen.BorderWidth = 0;
            imagen.Alignment   = Element.ALIGN_CENTER;

            imagen.ScaleAbsolute(100, 100);

            PdfPCell cell = new PdfPCell();
            cell.Border   = Rectangle.NO_BORDER;

            cell.AddElement(imagen);
            table.AddCell(cell);
            table.AddCell(new Paragraph("Este documento es una representación impresa de un CFDI", font));

            return table;
        }

        private PdfPTable createRenglonNormal(String texto, String desc, float width, float[] widths)
        {
            PdfPTable table           = new PdfPTable(3);
            table.WidthPercentage     = width;
            table.HorizontalAlignment = Element.ALIGN_LEFT;
            table.DefaultCell.Border  = Rectangle.NO_BORDER;

            if (widths != null)
            {
                table.SetWidths(widths);
            }

            table.AddCell(new Phrase(texto, font));
            table.AddCell(new Phrase(":", font));
            table.AddCell(new Phrase(desc, font));

            return table;
        }

        private PdfPTable createRenglonTotal(String texto, Decimal total, float[] widths)
        {
            PdfPTable table           = new PdfPTable(3);
            table.WidthPercentage     = 70;
            table.HorizontalAlignment = Element.ALIGN_RIGHT;
            table.DefaultCell.Border  = Rectangle.NO_BORDER;

            if (widths != null)
            {
                table.SetWidths(widths);
            }

            table.AddCell(new Phrase(texto, font));
            table.AddCell(new Phrase("--->$", font));

            Paragraph p   = new Paragraph(total.ToString("N"), font);
            p.Alignment   = Element.ALIGN_RIGHT;
            PdfPCell cell = new PdfPCell();

            cell.AddElement(p);

            cell.Border  = Rectangle.NO_BORDER;
            cell.Padding = 0;

            table.AddCell(cell);

            return table;
        }

        private PdfPTable campoValor(String campo, String valor)
        {
            Font campoFont            = new Font(font.Family, font.Size, Font.BOLD);
            PdfPTable table           = new PdfPTable(1);
            table.WidthPercentage     = 100;
            table.HorizontalAlignment = Element.ALIGN_LEFT;
            table.DefaultCell.Border  = Rectangle.NO_BORDER;
            PdfPCell cell             = new PdfPCell();
            cell.Border               = Rectangle.NO_BORDER;

            cell.AddElement(new Phrase(campo, campoFont));
            cell.AddElement(new Phrase(valor, font));
            table.AddCell(cell);

            return table;
        }
    }
}