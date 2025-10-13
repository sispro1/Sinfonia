using Core.Auxiliares;
using Core.Interfaces.Configuraciones;
using Core.Modelos;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Repositorio.Configuraciones;
using System;
using Core.Extensiones;
using iTextSharp.text.pdf.draw;
using System.Collections.Generic;
using System.Linq;

namespace GeneradorFormatos.MovimientosCaja
{
    public class PlantillaTiraBanco
    {
        Font font;
        IVariablesConfiguracion iVariables;
        FormatoTiraBanco formato;
        String titulo;
        bool tipoAncho = false;

        public PlantillaTiraBanco(FormatoTiraBanco formato,Font font)
        {
            this.font       = new iTextSharp.text.Font(Font.FontFamily.HELVETICA, 8, Font.NORMAL);
            this.iVariables = new DAOVariableConfiguracion();
            esImpresoraTicketGrande();
            this.formato = formato;
            obtenerTitulo();
        }

        private void esImpresoraTicketGrande()
        {
            Result<VariableConfiguracion> res = iVariables.obtenerVariable(Sesion.usuario.idSucursal,Sesion.usuario.idCaja,"IMPRESORA_TICKET_GRANDE");

            if (res.isSuccess())
            {
                tipoAncho = Convert.ToBoolean(res.getResult().valor);
            }
        }

        private void obtenerTitulo()
        {
            Result<VariableConfiguracion> res = iVariables.obtenerVariableSN(Sesion.usuario.idSucursal, "TITULO_TICKET");

            if (res.isSuccess())
            {
                titulo = res.getResult().valor;
            }
            else
            {
                titulo = "ABARROTES CASA VARGAS";
            }
        }

        public IElement getPlantilla()
        {
            PdfPTable table                       = new PdfPTable(1);
            table.DefaultCell.Border              = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_LEFT;
            table.HorizontalAlignment             = Element.ALIGN_LEFT;
            table.WidthPercentage                 = tipoAncho ? 48 : 33;

            table.AddCell(getTitle());
            table.AddCell(getHeader());
            table.AddCell(getDetalleTira());

            if (formato.tipoMov != (int)EsquemaMovimientoCajaTipo.Gasto)
            {
                getDesgloce(table);
            }
            
            table.AddCell(getDetalleTotal());

            if (formato.tipoMov != (int)EsquemaMovimientoCajaTipo.Gasto)
            {
                table.AddCell(getFooter());
            }

            return table;
        }

        private PdfPTable getTitle()
        {
            PdfPTable table                       = new PdfPTable(1);
            table.DefaultCell.Border              = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            Font titleFont                        = new Font(font.Family, font.Size, font.Style);

            table.AddCell(new Paragraph(titulo, titleFont));

            return table;
        }

        private PdfPTable getHeader()
        {
            PdfPTable table                       = new PdfPTable(1);
            table.DefaultCell.Border              = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_LEFT;
            float[] widths                        = { 25, 5, 60 };
            PdfPCell cell                         = new PdfPCell();
            cell.Border                           = Rectangle.NO_BORDER;

            cell.AddElement(createRenglonNormal("SUCURSAL", formato.sucursal, 100, widths));
            cell.AddElement(createRenglonNormal("FECHA", formato.fecha, 100, widths));
            cell.AddElement(createRenglonNormal("CAJA", formato.caja.ToString(), 100, widths));
            cell.AddElement(createRenglonNormal("CAJERO", formato.cajero, 100, widths));
            cell.AddElement(createRenglonNormal("AUTORIZO", formato.autorizo, 100, widths));
            cell.AddElement(createRenglonNormal("TIPO", formato.descripcion, 100, widths));
            cell.AddElement(createRenglonNormal("FOLIO", formato.retiro.ToString(), 100, widths));

            table.AddCell(cell);

            return table;
        }

        private PdfPTable getDetalleTira()
        {
            String asteriscos                     = tipoAncho ? "* * * * * * * * * * * * * * *" : "* * * * * * * *";
            PdfPTable table                       = new PdfPTable(1);
            table.DefaultCell.Border              = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_LEFT;
            float[] widths                        = { 33, 8, 30 };
            PdfPCell cell                         = new PdfPCell();
            cell.Border                           = Rectangle.NO_BORDER;
            Font seccionFont                      = new Font(font.Family, font.Size, font.Style);
            Paragraph p                           = new Paragraph(asteriscos + " RETIROS " + asteriscos, seccionFont);
            p.Alignment                           = Element.ALIGN_CENTER;

            cell.AddElement(p);
            cell.AddElement(createRenglonNormal("FOLIO TRASLADO", formato.folioPanamericano, 100, widths));
            //cell.AddElement(createRenglonNormal("FOLIO INICIAL", formato.folioInicial, 100, widths));
            //cell.AddElement(createRenglonNormal("FOLIO FINAL", formato.folioFinal, 100, widths));
            //cell.AddElement(createRenglonNormal("MONEDA", "Nacional", 100, widths));            

            table.AddCell(cell);

            return table;
        }

        public void getDesgloce(PdfPTable body)
        {
            //PdfPTable body = new PdfPTable(1);
            //body.WidthPercentage = 100;
            //body.DefaultCell.Border = Rectangle.NO_BORDER;

            float[] widths        = { 8f, 25f, 25f, 16f, 25f };
            String[] headers      = { "CJ", "FOLIO", "FECHA", "HORA", "MONTO" };
            PdfPTable table       = new PdfPTable(headers.Length);
            table.WidthPercentage = 100;

            table.SetWidths(widths);

            PdfPCell c = null;

            foreach (var item in headers)
            {
                c                     = new PdfPCell(new Phrase(item, font));
                c.Border              = iTextSharp.text.Rectangle.BOTTOM_BORDER;
                c.VerticalAlignment   = Element.ALIGN_TOP;
                c.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(c);
            }

            body.AddCell(table);

            foreach (var item in formato.retiros)
            {
                table                 = new PdfPTable(headers.Length);
                table.WidthPercentage = 100;
                table.SetWidths(widths);

                c                     = new PdfPCell(new Phrase(item.noCaja.ToString(), font));
                c.Border              = iTextSharp.text.Rectangle.NO_BORDER;
                c.HorizontalAlignment = Element.ALIGN_RIGHT;
                table.AddCell(c);

                c                     = new PdfPCell(new Phrase(item.folio, font));
                c.Border              = iTextSharp.text.Rectangle.NO_BORDER;
                c.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(c);

                c                     = new PdfPCell(new Phrase(item.fecha, font));
                c.Border              = iTextSharp.text.Rectangle.NO_BORDER;
                c.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(c);

                c                     = new PdfPCell(new Phrase(item.hora, font));
                c.Border              = iTextSharp.text.Rectangle.NO_BORDER;
                c.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(c);

                c                     = new PdfPCell(new Phrase(item.monto, font));
                c.Border              = iTextSharp.text.Rectangle.NO_BORDER;
                c.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(c);

                body.AddCell(table);
            }
        }

        private PdfPTable getDetalleTotal()
        {
            PdfPTable table          = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.PaddingTop         = 0;
            float[] widths           = { 30, 5, 50 };
            PdfPCell cell            = new PdfPCell();

            List<FormatoRetiro> totales = formato.retiros.GroupBy(retiro => retiro.fecha.ToString())
                .Select(item => {
                    FormatoRetiro fr = item.First();
                    fr.importe = item.Sum(s =>  s.importe);
                    return fr;
                }).ToList();

            Paragraph p = new Paragraph();

            decimal totalReal = 0;
            foreach (var item in totales)
            {
                p           = new Paragraph(item.fecha.ToString() + " : $ " + item.importe.ToString(), font);
                p.Alignment = Element.ALIGN_RIGHT;
                cell.Border = Rectangle.NO_BORDER;
                cell.AddElement(p);
                totalReal += item.importe;
            }

            //p           = new Paragraph("Total : $ " + formato.total.ToString("N") + " M.N.", font);
            p = new Paragraph("Total : $ " + totalReal.ToString("N") + " M.N.", font);
            p.Alignment = Element.ALIGN_RIGHT;
            cell.Border = Rectangle.NO_BORDER;
            cell.AddElement(p);

            Font seccionFont = new Font(font.Family, font.Size-1, font.Style);
           // p                = new Paragraph("(" + formato.total.toWords() + ")", seccionFont);
            p = new Paragraph("(" + totalReal.toWords() + ")", seccionFont);
            p.Alignment      = Element.ALIGN_RIGHT;
            cell.AddElement(p);
            cell.Padding = 0;
            table.AddCell(cell);

            cell            = new PdfPCell();
            cell.Border     = Rectangle.NO_BORDER;
            cell.PaddingTop = 5;
            p               = new Paragraph("NÚMERO DE RETIROS: " + formato.retiros.Count, font);
            p.Alignment     = Element.ALIGN_LEFT;
            cell.AddElement(p);
            table.AddCell(cell);

            cell    = new PdfPCell();
            cell.Border = Rectangle.NO_BORDER;
            p           = new Paragraph("OBSERVACIONES: " + formato.observaciones, font);
            p.Alignment = Element.ALIGN_LEFT;
            cell.AddElement(p);
            table.AddCell(cell);            

            return table;
        }

        public PdfPTable getFooter()
        {
            float paddingFirmas = tipoAncho ? 30f : 10f;
            float paddingTop    = tipoAncho ? 50f : 35f;

            PdfPTable footer          = new PdfPTable(1);
            footer.WidthPercentage    = 100;
            footer.DefaultCell.Border = Rectangle.NO_BORDER;

            PdfPTable firmas1       = new PdfPTable(2);
            firmas1.WidthPercentage = 100;

            Paragraph p = new Paragraph("RECIBIO", font);
            PdfPCell c  = new PdfPCell();
            c.AddElement(new LineSeparator());
            p.Alignment = Element.ALIGN_CENTER;
            c.AddElement(p);
            c.Border              = iTextSharp.text.Rectangle.NO_BORDER;
            c.VerticalAlignment   = Element.ALIGN_TOP;
            c.HorizontalAlignment = Element.ALIGN_CENTER;
            c.PaddingTop          = paddingTop;
            c.PaddingLeft         = paddingFirmas;
            c.PaddingRight        = paddingFirmas;
            firmas1.AddCell(c);

            c = new PdfPCell();
            c.AddElement(new LineSeparator());
            p = new Paragraph("SUPERVISOR", font);
            p.Alignment = Element.ALIGN_CENTER;
            c.AddElement(p);
            c.Border              = iTextSharp.text.Rectangle.NO_BORDER;
            c.VerticalAlignment   = Element.ALIGN_TOP;
            c.HorizontalAlignment = Element.ALIGN_CENTER;
            c.PaddingTop          = paddingTop;
            c.PaddingLeft         = paddingFirmas;
            c.PaddingRight        = paddingFirmas;
            firmas1.AddCell(c);
            footer.AddCell(firmas1);

            return footer;
        }

        private PdfPTable createRenglonNormal(String texto, String desc, float width, float[] widths)
        {
            PdfPTable table           = new PdfPTable(3);
            table.WidthPercentage     = width;
            table.HorizontalAlignment = Element.ALIGN_RIGHT;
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
    }
}