using Core.Auxiliares;
using Core.Interfaces.Configuraciones;
using Core.Modelos;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Repositorio.Configuraciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Extensiones;
using iTextSharp.text.pdf.draw;

namespace GeneradorFormatos.MovimientosCaja
{
    public class PlantillaAjuste
    {
        Font font;
        bool tipoAncho = false;
        IVariablesConfiguracion iVariables;
        FormatoAjuste formato;
        String titulo = "";

        public PlantillaAjuste(FormatoAjuste formato,Font font)
        {
            this.font = font;
            this.iVariables = new DAOVariableConfiguracion();
            esImpresoraTicketGrande();
            obtenerTitulo();
            this.formato = formato;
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
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_LEFT;
            table.HorizontalAlignment = Element.ALIGN_LEFT;
            table.WidthPercentage = tipoAncho ? 48 : 33;

            table.AddCell(getTitle());
            table.AddCell(getHeader());
            table.AddCell(getDetalleAjuste());
            if (formato.tipoMov != (int)EsquemaMovimientoCajaTipo.Gasto)
            {
                table.AddCell(getDesgloce());
            }
            
            table.AddCell(getDetalleTotal());
            if (formato.tipoMov != (int)EsquemaMovimientoCajaTipo.Gasto){
                table.AddCell(getFooter());
            }            

            return table;
        }

        private PdfPTable getTitle()
        {
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            Font titleFont = new Font(font.Family, font.Size + 2f, font.Style);

            table.AddCell(new Paragraph(titulo, titleFont));

            return table;
        }

        private PdfPTable getHeader()
        {
            String asteriscos = "";
            String descripcion = (formato.tipoMov == (int)EsquemaMovimientoCajaTipo.Gasto ? " GASTOS " : formato.tipoMov == (int)EsquemaMovimientoCajaTipo.Incremento ? "MANIOBRAS" : formato.descripcion.ToUpper()) + " ";


            int numAst = (tipoAncho ? 72 : 40) - descripcion.Length + 2;
            numAst /= 4;

            for (int i = 0; i < numAst; i++)
            {
                asteriscos += "* ";
            }
            PdfPCell cell = new PdfPCell();
            cell.Border = Rectangle.NO_BORDER;
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_LEFT;
            float[] widths = { 25, 5, 60 };
            Font seccionFont = new Font(font.Family, font.Size + 1f, font.Style);

            if (formato.proveedor != "")
            {
                Paragraph p = new Paragraph(asteriscos + " " + (formato.tipoMov == (int)EsquemaMovimientoCajaTipo.Gasto ? " GASTOS " : formato.tipoMov == (int)EsquemaMovimientoCajaTipo.Incremento ? "MANIOBRAS" : formato.descripcion.ToUpper()) + " " + asteriscos, seccionFont);
            p.Alignment = Element.ALIGN_CENTER;
            cell.AddElement(p);
            
                p = new Paragraph("PROVEEDOR: " + formato.proveedor, seccionFont);
                p.Alignment = Element.ALIGN_CENTER;
                cell.AddElement(p);
            }
            else
            {
                Paragraph p = new Paragraph(asteriscos + " " + (formato.tipoMov == (int)EsquemaMovimientoCajaTipo.Gasto ? " GASTOS " : formato.tipoMov == (int)EsquemaMovimientoCajaTipo.Incremento ? "MANIOBRAS" : formato.descripcion.ToUpper()) + " " + asteriscos, seccionFont);
                p.Alignment = Element.ALIGN_CENTER;
                cell.AddElement(p);
            }
            table.AddCell(cell);

            cell = new PdfPCell();
            cell.Border = Rectangle.NO_BORDER;
            cell.AddElement(createRenglonNormal("SUCURSAL", formato.sucursal, 100, widths));
            cell.AddElement(createRenglonNormal("FECHA", DateTime.Now.ToString("yyyy-MM-dd HH:mm"), 100, widths));
            cell.AddElement(createRenglonNormal("CAJA", formato.caja.ToString(), 100, widths));
            cell.AddElement(createRenglonNormal("CAJERO", formato.cajero, 100, widths));
            cell.AddElement(createRenglonNormal("AUTORIZO", formato.autorizo, 100, widths));

            table.AddCell(cell);

            return table;
        }

        private PdfPTable getDetalleAjuste()
        {
            String asteriscos = "";
            String descripcion = (formato.tipoMov == (int)EsquemaMovimientoCajaTipo.Gasto ? " GASTOS " : formato.tipoMov == (int)EsquemaMovimientoCajaTipo.Incremento? "MANIOBRAS":  formato.descripcion.ToUpper()) + " ";


            int numAst = (tipoAncho ? 72 : 40) - descripcion.Length + 2;
            numAst /= 4;

            for (int i = 0; i < numAst; i++)
            {
                asteriscos += "* ";
            }

            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_LEFT;
            float[] widths = { 25, 5, 60 };
            PdfPCell cell = new PdfPCell();
            cell.Border = Rectangle.NO_BORDER;
            Font seccionFont = new Font(font.Family, font.Size + 1f, font.Style);

            //Paragraph p = new Paragraph(asteriscos + " " + (formato.tipoMov == (int)EsquemaMovimientoCajaTipo.Gasto ? " GASTOS "  : formato.tipoMov == (int)EsquemaMovimientoCajaTipo.Incremento ? "MANIOBRAS" : formato.descripcion.ToUpper()) + " " + asteriscos, seccionFont);
            //p.Alignment = Element.ALIGN_CENTER;
            //cell.AddElement(p);
            //if (formato.proveedor != "")
            //{
            //    p = new Paragraph("PROVEEDOR: "+formato.proveedor, seccionFont);
            //    p.Alignment = Element.ALIGN_CENTER;
            //    cell.AddElement(p);
            //}
            

            cell.AddElement(createRenglonNormal("FOLIO", formato.folio, 100, widths));
            if (formato.tipoMov == (int)EsquemaMovimientoCajaTipo.Gasto)
            {
                cell.AddElement(createRenglonNormal("CONCEPTO", formato.descripcion, 100, widths));
            }
            else
            {
                cell.AddElement(createRenglonNormal("MONEDA", "Nacional", 100, widths));
            }            

            table.AddCell(cell);

            return table;
        }

        public PdfPTable getDesgloce()
        {
            PdfPTable body = new PdfPTable(1);
            body.WidthPercentage = 100;
            body.DefaultCell.Border = Rectangle.NO_BORDER;

            String[] headers = { "DENOMINACIÓN", "CANTIDAD", "TOTAL" };
            float[] widths = {40, 30, 30};
            PdfPTable table = new PdfPTable(headers.Length);
            table.WidthPercentage = 100;
            table.SetWidths(widths);

            PdfPCell c = null;
            foreach (var item in headers)
            {
                c = new PdfPCell(new Phrase(item, font));
                c.Border = iTextSharp.text.Rectangle.BOTTOM_BORDER;
                c.VerticalAlignment = Element.ALIGN_TOP;
                c.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(c);
            }

            foreach (var item in formato.desgloce)
            {
                c = new PdfPCell(new Phrase(item.denominacion + " * ", font));
                c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                c.HorizontalAlignment = Element.ALIGN_RIGHT;
                table.AddCell(c);

                c = new PdfPCell(new Phrase(item.cantidad.ToString("N") + " = ", font));
                c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                c.HorizontalAlignment = Element.ALIGN_RIGHT;
                table.AddCell(c);

                c = new PdfPCell(new Phrase(item.total.ToString("N"), font));
                c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                c.HorizontalAlignment = Element.ALIGN_RIGHT;
                table.AddCell(c);
            }
            body.AddCell(table);

            return body;
        }

        private PdfPTable getDetalleTotal()
        {
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.PaddingTop = 0;

            float[] widths = { 30, 5, 50 };
            PdfPCell cell = new PdfPCell();

            Paragraph p = new Paragraph("Total : $ " + formato.total.ToString("N") + " M.N.", font);
            p.Alignment = Element.ALIGN_RIGHT;
            cell.Border = Rectangle.NO_BORDER;
            cell.AddElement(p);
            p = new Paragraph("(" + formato.total.toWords() + ")", font);
            p.Alignment = Element.ALIGN_RIGHT;
            cell.AddElement(p);
            cell.Padding = 0;
            table.AddCell(cell);

            cell = new PdfPCell();
            cell.Border = Rectangle.NO_BORDER;
            cell.PaddingTop = 5;
            p = new Paragraph("OBSERVACIONES: " + formato.observaciones, font);
            p.Alignment = Element.ALIGN_LEFT;
            cell.AddElement(p);
            table.AddCell(cell);            

            return table;
        }

        public PdfPTable getFooter()
        {
            float paddingFirmas = tipoAncho ? 30f : 10f;
            float paddingSupervisor = tipoAncho ? 70f : 40f;
            float paddingTop = tipoAncho ? 50f : 35f;

            PdfPTable footer = new PdfPTable(1);
            footer.WidthPercentage = 100;
            footer.DefaultCell.Border = Rectangle.NO_BORDER;

            PdfPTable firmas1 = new PdfPTable(2);
            firmas1.WidthPercentage = 100;

            Paragraph p = new Paragraph("ENTREGO", font);
            PdfPCell c = new PdfPCell();
            c.AddElement(new LineSeparator());
            p.Alignment = Element.ALIGN_CENTER;
            c.AddElement(p);
            c.Border = iTextSharp.text.Rectangle.NO_BORDER;
            c.VerticalAlignment = Element.ALIGN_TOP;
            c.HorizontalAlignment = Element.ALIGN_CENTER;
            c.PaddingTop = paddingTop;
            c.PaddingLeft = paddingFirmas;
            c.PaddingRight = paddingFirmas;
            firmas1.AddCell(c);

            c = new PdfPCell();
            c.AddElement(new LineSeparator());
            p = new Paragraph("RECIBIO", font);
            p.Alignment = Element.ALIGN_CENTER;
            c.AddElement(p);
            c.Border = iTextSharp.text.Rectangle.NO_BORDER;
            c.VerticalAlignment = Element.ALIGN_TOP;
            c.HorizontalAlignment = Element.ALIGN_CENTER;
            c.PaddingTop = paddingTop;
            c.PaddingLeft = paddingFirmas;
            c.PaddingRight = paddingFirmas;
            firmas1.AddCell(c);

            footer.AddCell(firmas1);

            p = new Paragraph("SUPERVISOR", font);
            c = new PdfPCell();
            c.AddElement(new LineSeparator());
            p.Alignment = Element.ALIGN_CENTER;
            c.AddElement(p);
            c.Border = iTextSharp.text.Rectangle.NO_BORDER;
            c.VerticalAlignment = Element.ALIGN_TOP;
            c.HorizontalAlignment = Element.ALIGN_CENTER;
            c.PaddingTop = paddingTop;
            c.PaddingLeft = paddingSupervisor;
            c.PaddingRight = paddingSupervisor;
            footer.AddCell(c);

            return footer;
        }

        private PdfPTable createRenglonNormal(String texto, String desc, float width, float[] widths)
        {
            PdfPTable table = new PdfPTable(3);
            table.WidthPercentage = width;
            table.HorizontalAlignment = Element.ALIGN_RIGHT;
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

    }
}
