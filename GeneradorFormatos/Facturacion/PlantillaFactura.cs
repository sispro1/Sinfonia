using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.draw;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Modelos;
using Core.Extensiones;
using Core.Interfaces.Configuraciones;
using Repositorio.Configuraciones;
using System.Xml;
using System.Xml.Linq;
using Core.Auxiliares;

namespace GeneradorFormatos.Facturacion
{
    public class PlantillaFactura
    {
        Font font;
        XmlDocument xml = new XmlDocument();
        bool tipoAncho = false;
        IVariablesConfiguracion iVariables;
        String pieTicket;
        DateTime fecha;
        String title;
        String razonSocial;
        String direccion;
        String cp;
        String telefeno;
        String rfc;
        XmlNode emisor;
        XmlNode comprobante;
        XmlNode timbre;
        XmlNode receptor;
        XmlNodeList conceptos;
        XmlNode impuestos;
        XmlNodeList traslados;
        String urlImage;

        public PlantillaFactura(String urlString, Font font)
        {
            this.font = new Font(font.Family, font.Size - 2f, font.Style);
            this.xml.Load(urlString);
            this.iVariables = new DAOVariableConfiguracion();
            esImpresoraTicketGrande();
            cargarInformacionBasica();
            cargarNodos();
            cargarLogo();
        }

        private void cargarNodos(){
            
            emisor = xml.GetElementsByTagName("cfdi:Emisor")[0];
            comprobante = xml.GetElementsByTagName("cfdi:Comprobante")[0];
            timbre = xml.GetElementsByTagName("tfd:TimbreFiscalDigital")[0];
            receptor = xml.GetElementsByTagName("cfdi:Receptor")[0];
            conceptos = xml.GetElementsByTagName("cfdi:Concepto");

            XmlNamespaceManager namespaceManager = new XmlNamespaceManager(xml.NameTable);
            namespaceManager.AddNamespace("cfdi", comprobante.NamespaceURI);

            impuestos = xml.DocumentElement.SelectSingleNode("/cfdi:Comprobante/cfdi:Impuestos", namespaceManager);
            traslados = xml.DocumentElement.SelectNodes("/cfdi:Comprobante/cfdi:Impuestos/cfdi:Traslados/cfdi:Traslado", namespaceManager);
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
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_LEFT;
            table.HorizontalAlignment = Element.ALIGN_LEFT;
            table.WidthPercentage = tipoAncho ? 48 : 33;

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
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.DefaultCell.PaddingTop = 10;
            Font titleFont = new Font(font.Family, 8.0f + 2f, Font.BOLD);

            iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(urlImage);
            imagen.BorderWidth = 0;
            imagen.Alignment = Element.ALIGN_CENTER;
            float percentage = 0.0f;
            percentage = imagen.Width;


            imagen.ScaleAbsolute(80f,80f);
            PdfPCell cell = new PdfPCell();
            cell.Border = Rectangle.NO_BORDER;

            cell.AddElement(imagen);
            table.AddCell(cell);
            table.AddCell(new Paragraph(title, titleFont));

            return table;
        }

        private PdfPTable getHeaderFacturacion()
        {
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_LEFT;

            //RFC
            table.AddCell(campoValor("RFC: " + emisor.Attributes.GetNamedItem("Rfc").Value,""));
            table.AddCell(campoValor("REGIMEN FISCAL", emisor.Attributes.GetNamedItem("RegimenFiscal").Value + " General De Ley Personas Morales"));

            table.AddCell(campoValor("Tipo de Comprobante", comprobante.Attributes.GetNamedItem("TipoDeComprobante").Value + " Ingreso"));
            table.AddCell(campoValor("Folio Fiscal", timbre.Attributes.GetNamedItem("UUID").Value));            
            table.AddCell(campoValor("Lugar de Emisión", comprobante.Attributes.GetNamedItem("LugarExpedicion").Value));
            table.AddCell(campoValor("Fecha y Hora de Emisión", comprobante.Attributes.GetNamedItem("Fecha").Value));
            table.AddCell(campoValor("Forma de Pago", comprobante.Attributes.GetNamedItem("FormaPago").Value));
            table.AddCell(campoValor("Método de Pago", comprobante.Attributes.GetNamedItem("MetodoPago").Value));

            table.AddCell(campoValor("\nReceptor", receptor.Attributes.GetNamedItem("Rfc").Value));
            table.AddCell(campoValor("Uso de CFDI", receptor.Attributes.GetNamedItem("UsoCFDI").Value));
            table.AddCell(campoValor("Nombre Cliente: ", receptor.Attributes.GetNamedItem("Nombre").Value));

            table.AddCell(new Paragraph("\n",font));
            table.AddCell(campoValor("CONCEPTOS: ", ""));

            return table;
        }

        private PdfPTable getConceptos(PdfPTable table)
        {
            Font seccionFont = new Font(font.Family, font.Size + 1f, font.Style);
            String[] headers = {"CT", "UD", "NoId", "DESC", "P. UNIT.", "IMPORTE"};
            float[] widths = { 10, 10, 15, 25, 20, 20 };
            PdfPCell cell = new PdfPCell();
            Paragraph p = new Paragraph();

            PdfPTable header = new PdfPTable(headers.Length);
            header.DefaultCell.Border = Rectangle.NO_BORDER;
            header.SetWidths(widths);

            foreach (var item in headers)
            {
                cell = new PdfPCell();
                p = new Paragraph(item, font);
                cell.AddElement(p);
                header.AddCell(cell);
            }

            table.AddCell(header);            

            foreach (XmlNode item in conceptos)
            {
                String descripcion = item.Attributes.GetNamedItem("Descripcion").Value;
                descripcion = descripcion.Length > 21 ? descripcion.Substring(0, 21) : descripcion;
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
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Padding = 0;
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            float[] widths = { 45, 15, 40 };

            PdfPCell cell = new PdfPCell();

            cell.AddElement(createRenglonTotal("SUBTOTAL", Decimal.Parse(comprobante.Attributes.GetNamedItem("SubTotal").Value), widths));
            cell.AddElement(createRenglonTotal("DESCUENTO", Decimal.Parse(comprobante.Attributes.GetNamedItem("Descuento").Value), widths));

            Decimal iva = 0;
            Decimal ieps = 0 ;
            foreach (XmlNode item in traslados){
                EsquemaImpuesto imp = (EsquemaImpuesto)Int32.Parse(item.Attributes.GetNamedItem("Impuesto").Value);
                Decimal valor = Decimal.Parse(item.Attributes.GetNamedItem("Importe").Value);
                if (EsquemaImpuesto.IEPS.Equals(imp))
                {
                    ieps = valor;
                }else if(EsquemaImpuesto.IVA.Equals(imp)){
                    iva = valor;
                }
            }

            cell.AddElement(createRenglonTotal("T. IVA", iva, widths));
            cell.AddElement(createRenglonTotal("T. IEPS", ieps, widths));

            cell.AddElement(createRenglonTotal("TOTAL", Decimal.Parse(comprobante.Attributes.GetNamedItem("Total").Value), widths));
            cell.Border = Rectangle.NO_BORDER;
            table.AddCell(cell);

            return table;
        }

        private PdfPTable getSellos(PdfPTable table)
        {
            table.AddCell(new Paragraph("SELLO DIGITAL CFDI: " + timbre.Attributes.GetNamedItem("SelloCFD").Value, font));
            table.AddCell(new Paragraph("\nSELLO SAT: " + timbre.Attributes.GetNamedItem("SelloSAT").Value, font));
            table.AddCell(new Paragraph("\nCERTIFICADO: " + comprobante.Attributes.GetNamedItem("Certificado").Value, font));
            table.AddCell(new Paragraph("\nNO CERTIFICADO: " + comprobante.Attributes.GetNamedItem("NoCertificado").Value, font));
            table.AddCell(new Paragraph("\nNO CERTIFICADO SAT: " + timbre.Attributes.GetNamedItem("NoCertificadoSAT").Value, font));

            table.AddCell(campoValor("Fecha Certificación",timbre.Attributes.GetNamedItem("FechaTimbrado").Value));
            table.AddCell(campoValor("RFC del PAC", timbre.Attributes.GetNamedItem("RfcProvCertif").Value));

            return table;
        }

        private PdfPTable getPieTicket()
        {
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;

            table.AddCell(new Paragraph("REPRESENTACION IMPRESA DE CFDI 3.3", font));

            return table;
        }

        private PdfPTable createRenglonNormal(String texto, String desc, float width, float[] widths)
        {
            PdfPTable table = new PdfPTable(3);
            table.WidthPercentage = width;
            table.HorizontalAlignment = Element.ALIGN_LEFT;
            table.DefaultCell.Border = Rectangle.NO_BORDER;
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
            PdfPTable table = new PdfPTable(3);
            table.WidthPercentage = 70;
            table.HorizontalAlignment = Element.ALIGN_RIGHT;
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            if (widths != null)
            {
                table.SetWidths(widths);
            }

            table.AddCell(new Phrase(texto, font));
            table.AddCell(new Phrase("--->$", font));
            Paragraph p = new Paragraph(total.ToString("N"), font);
            p.Alignment = Element.ALIGN_RIGHT;

            PdfPCell cell = new PdfPCell();
            cell.AddElement(p);
            cell.Border = Rectangle.NO_BORDER;
            cell.Padding = 0;
            table.AddCell(cell);

            return table;
        }

        private PdfPTable campoValor(String campo, String valor)
        {
            Font campoFont = new Font(font.Family, font.Size, Font.BOLD);
            PdfPTable table = new PdfPTable(1);
            table.WidthPercentage = 100;
            table.HorizontalAlignment = Element.ALIGN_LEFT;
            table.DefaultCell.Border = Rectangle.NO_BORDER;

            PdfPCell cell = new PdfPCell();
            cell.Border = Rectangle.NO_BORDER;
            cell.AddElement(new Phrase(campo, campoFont));
            cell.AddElement(new Phrase(valor, font));

            table.AddCell(cell);

            return table;
        }
    }
}
