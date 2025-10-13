using iTextSharp.text.pdf;
using iTextSharp.text;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Facturacion.CartaPorte
{
    public class HeaderFooter : IPdfPageEvent
    {

        private EncabezadoData encabezadoData;
        private PdfTemplate totalPagesTemplate;
        private BaseFont baseFont;
        private int currentPageNumber = 0;
        int currenteEncabezado = 0;

        public HeaderFooter(EncabezadoData data)
        {
            this.encabezadoData = data;
        }

        public HeaderFooter()
        {
            
        }
        public void OnOpenDocument(PdfWriter writer, Document document)
        {
            totalPagesTemplate = writer.DirectContent.CreateTemplate(50, 50);

            // Definir la fuente para el footer
            baseFont = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
        }


        public void OnStartPage(PdfWriter writer, Document document)
        {
            currentPageNumber++;
        }



        public void OnEndPage(PdfWriter writer, Document document)
        {
            Font titleFontEncabezado = FontFactory.GetFont("Helvetica", 8, Font.BOLD);
            Font regularFontEncabezado = FontFactory.GetFont("Helvetica", 7, Font.NORMAL);




            if (currenteEncabezado == 1)
            {
                PdfPTable table = new PdfPTable(3);
                table.TotalWidth = document.PageSize.Width - document.LeftMargin - document.RightMargin;
                // Encabezado
                PdfPCell cell = new PdfPCell(new Phrase("Complemento Carta Porte", titleFontEncabezado));
                cell.Border = Rectangle.NO_BORDER;
                cell.Rowspan = 3;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                cell.VerticalAlignment = Element.ALIGN_TOP;
                table.AddCell(cell);

                cell = new PdfPCell(new Phrase("Identificador del complemento Carta Porte:", titleFontEncabezado));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Phrase(encabezadoData.idCCP, regularFontEncabezado));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Phrase("Fecha y hora de origen:", titleFontEncabezado));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Phrase(encabezadoData.FechaHoraOrigen, regularFontEncabezado));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Phrase("Fecha y hora de certificacion:", titleFontEncabezado));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Phrase(encabezadoData.fechaHoraCertificacion, regularFontEncabezado));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                table.WriteSelectedRows(0, -1, document.LeftMargin, document.PageSize.Height - document.TopMargin + 50, writer.DirectContent);
            }
            else if (currenteEncabezado == 2)
            {
                PdfPTable table = new PdfPTable(4);
                table.TotalWidth = document.PageSize.Width - document.LeftMargin - document.RightMargin;
                table.SetWidths(new float[] { 1, 1, 1, 2 });
                //// Encabezado
                //PdfPCell cell = new PdfPCell(new Phrase("Complemento Carta Porte", titleFontEncabezado));
                //cell.Border = Rectangle.NO_BORDER;
                //cell.Rowspan = 3;
                //cell.HorizontalAlignment = Element.ALIGN_LEFT;
                //cell.VerticalAlignment = Element.ALIGN_TOP;
                //table.AddCell(cell);

                PdfPCell cell = new PdfPCell(new Phrase("RFC emisor:", titleFontEncabezado));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Phrase("ACV850817FR6", regularFontEncabezado));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Phrase("Folio fiscal:", titleFontEncabezado));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Phrase(encabezadoData.UUID, regularFontEncabezado));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Phrase("CONDICIONES DE PRESTACIÓN DE SERVICIOS QUE AMPARA EL COMPLEMENTO CARTA PORTE.", titleFontEncabezado));
                cell.Colspan = 4;
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);



                table.WriteSelectedRows(0, -1, document.LeftMargin, document.PageSize.Height - document.TopMargin + 30, writer.DirectContent);
            }


            if (currenteEncabezado == 1 || currenteEncabezado==3)
            {

                PdfContentByte canvas = writer.DirectContent;
                canvas.BeginText();
                canvas.SetFontAndSize(baseFont, 8);

                // Texto adicional centrado
                string additionalText = "Este documento es una representación impresa de un CFDI";
                float centerX = (document.PageSize.Left + document.PageSize.Right) / 2;
                float yAdditionalText = document.PageSize.GetBottom(35); // Más arriba que la paginación
                canvas.ShowTextAligned(Element.ALIGN_CENTER, additionalText, centerX, yAdditionalText, 0);

                // Texto del footer con paginación alineado a la derecha
                string footerText = $"Página {currentPageNumber} de";
                float xPagination = document.PageSize.Width - document.RightMargin - 105;
                float yPagination = document.PageSize.GetBottom(35); // Alineado con la paginación
                canvas.ShowTextAligned(Element.ALIGN_LEFT, footerText, xPagination, yPagination, 0);

                // Reservar espacio para el número total de páginas
                canvas.AddTemplate(totalPagesTemplate, xPagination + 65, yPagination);

                canvas.EndText();
            }

            else if (currenteEncabezado == 2)
            {
                PdfContentByte canvas = writer.DirectContent;
                canvas.BeginText();
                canvas.SetFontAndSize(baseFont, 8);

                // Texto adicional centrado
                string additionalText = "Este documento es una representación impresa de un CFDI";
                float centerX = (document.PageSize.Left + document.PageSize.Right) / 2;
                float yAdditionalText = document.PageSize.GetBottom(35); // Más arriba que la paginación
                canvas.ShowTextAligned(Element.ALIGN_CENTER, additionalText, centerX, yAdditionalText, 0);

                // Texto del footer con paginación alineado a la derecha
                string footerText = $"Página {currentPageNumber} de 2";
                float xPagination = document.PageSize.Width - document.RightMargin - 105;
                float yPagination = document.PageSize.GetBottom(35); // Alineado con la paginación
                canvas.ShowTextAligned(Element.ALIGN_LEFT, footerText, xPagination, yPagination, 0);

                // Reservar espacio para el número total de páginas
                //canvas.AddTemplate(totalPagesTemplate, xPagination + 65, yPagination);

                canvas.EndText();
            }


            
        }

        public void OnCloseDocument(PdfWriter writer, Document document)
        {
            // Reemplaza el placeholder con el número total de páginas
            //totalPagesTemplate.BeginText();
            //totalPagesTemplate.SetFontAndSize(baseFont, 8);
            //totalPagesTemplate.ShowTextAligned(Element.ALIGN_LEFT, (writer.PageNumber - 1).ToString(), 0, 0, 0);
            //totalPagesTemplate.EndText();

            totalPagesTemplate.BeginText();
            totalPagesTemplate.SetFontAndSize(baseFont, 12);
            totalPagesTemplate.SetTextMatrix(0, 0);
            //totalPagesTemplate.ShowTextAligned((currentPageNumber).ToString());
            if (currenteEncabezado == 1 || currenteEncabezado == 2)
            {
                totalPagesTemplate.ShowTextAligned(Element.ALIGN_LEFT, (writer.PageNumber - 2).ToString(), 0, 0, 0);
            }
            if ( currenteEncabezado == 3)
            {
                totalPagesTemplate.ShowTextAligned(Element.ALIGN_LEFT, (writer.PageNumber).ToString(), 0, 0, 0);
            }
                totalPagesTemplate.EndText();
        }

        public void OnParagraph(PdfWriter writer, Document document, float paragraphPosition)
        {
            // Código para el evento de párrafo
        }

        public void OnParagraphEnd(PdfWriter writer, Document document, float paragraphPosition)
        {
            // Código para el evento al final del párrafo
        }

        public void OnChapter(PdfWriter writer, Document document, float paragraphPosition, Paragraph title)
        {
            // Código para el evento de capítulo
        }

        public void OnChapterEnd(PdfWriter writer, Document document, float paragraphPosition)
        {
            // Código para el evento al final del capítulo
        }

        public void OnSection(PdfWriter writer, Document document, float paragraphPosition, int depth, Paragraph title)
        {
            // Código para el evento de sección
        }

        public void OnSectionEnd(PdfWriter writer, Document document, float paragraphPosition)
        {
            // Código para el evento al final de la sección
        }

        public void OnGenericTag(PdfWriter writer, Document document, Rectangle rect, string text)
        {
            // Código para el evento de etiqueta genérica
        }

        public void ResetPageNumber()
        {
            //currentPageNumber = 0;
            currentPageNumber = 1;
            //isSectionReset = true;
        }

        public void SetEncabezado(int _idEncabezado)
        {
            currenteEncabezado = _idEncabezado;
        }
    }
}





