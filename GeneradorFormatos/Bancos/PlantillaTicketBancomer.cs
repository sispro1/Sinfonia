using Core.Interfaces.Configuraciones;
using Core.Modelos;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Repositorio.Configuraciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GeneradorFormatos.Bancos
{
    class PlantillaTicketBancomer
    {
        Font font;
        FormatoTicketBancomer ticket;
        bool tipoAncho = false;
        IVariablesConfiguracion iVariables;

        public PlantillaTicketBancomer(Font _font, FormatoTicketBancomer _ticket) {
            font = _font;
            ticket = _ticket;
            iVariables = new DAOVariableConfiguracion();
            esImpresoraTicketGrande();
        }

        private void esImpresoraTicketGrande()
        {
            Result<VariableConfiguracion> res = iVariables.obtenerVariable(Sesion.usuario.idSucursal, Sesion.usuario.idCaja, "IMPRESORA_TICKET_GRANDE");

            if (res.isSuccess())
            {
                tipoAncho = Convert.ToBoolean(res.getResult().valor);
            }
            tipoAncho = true;
        }

        public IElement obtenerPlantilla(){
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_LEFT;
            table.HorizontalAlignment = Element.ALIGN_LEFT;
            table.WidthPercentage = tipoAncho ? 48 : 33;

            table.AddCell(obtenerEncabezado());
            table.AddCell(obtenerRespuesta());
            if (ticket.fueAprobada)
                table.AddCell(obtenerImporte());
            table.AddCell(obtenerInformacionCaja());
            if (ticket.ventaConPuntos)
                if (ticket.tipoCopia.Equals("CLIENTE"))
                    table.AddCell(obtenerPuntos());
            if(ticket.fueAprobada)
                table.AddCell(obtenerLeyenda());
            table.AddCell(obtenerPieTicket());
            

            return table;
        }

        private PdfPTable obtenerEncabezado()
        {
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            Font fontBanco = new Font(font.Family, font.Size + 2f, Font.BOLD);
            Font fontComercio = new Font(font.Family, font.Size, Font.BOLD);

            table.AddCell(new Paragraph(ticket.nombreBanco, fontBanco));
            table.AddCell(new Paragraph(ticket.nombreComercio, fontComercio));
            //table.AddCell(new Paragraph("Sucursal " + Sesion.usuario.idSucursal + " " + Sesion.usuario.sucursal, fontComercio));
            table.AddCell(new Paragraph("Sucursal " + "1" + " " + "NEZA"));
            table.AddCell(new Paragraph(ticket.domicilioComercio, font));
            table.AddCell(new Paragraph("Afiliación: " + ticket.noAfiliacion, fontComercio));
            table.AddCell(new Paragraph(ticket.tipoTransaccion, fontComercio));
            table.AddCell(new Paragraph(ticket.noTarjeta, font));
            table.AddCell(new Paragraph(ticket.tipoTarjeta, font));
            return table;
        }

        private PdfPTable obtenerRespuesta()
        {
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.BOX;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            Font fontBold = new Font(font.Family, font.Size, Font.BOLD);

            PdfPCell cell = new PdfPCell(new Paragraph(ticket.aprobada, fontBold));
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.PaddingBottom = 20;
            cell.BorderWidthBottom = 0;
            table.AddCell(cell);
            if (ticket.conChip)
            {
                cell = new PdfPCell(new Paragraph(ticket.formatoTransaccion + " " + ticket.criptogramaChip, font));
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                cell.BorderWidthTop = 0;
                cell.BorderWidthBottom = 0;
                table.AddCell(cell);
                cell = new PdfPCell(new Paragraph(ticket.AID, font));
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                cell.BorderWidthTop = 0;
                table.AddCell(cell);
            }
            else {
                cell = new PdfPCell(new Paragraph(ticket.formatoTransaccion, font));
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                cell.BorderWidthTop = 0;
                table.AddCell(cell);
            }
            return table;
        }

        private PdfPTable obtenerImporte() {
            PdfPTable table = new PdfPTable(2);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            Font fontBold = new Font(font.Family, font.Size, Font.BOLD);
            Font fontBoldPeque = new Font(font.Family, font.Size - 2f, Font.BOLD);

            PdfPCell cell;

            if (ticket.ventaConPuntos)
            {
                string importe = ticket.importe.Substring(1, ticket.importe.Length - 6);
                string pagadoPuntosDec = ticket.puntos.montoPagadoConPuntos.Substring(1, ticket.puntos.montoPagadoConPuntos.Length - 6);

                if (Decimal.Parse(importe) > Decimal.Parse(pagadoPuntosDec))
                {
                    cell = new PdfPCell(new Paragraph("IMPORTE: ", fontBold));
                    cell.HorizontalAlignment = Element.ALIGN_LEFT;
                    cell.Border = Rectangle.NO_BORDER;
                    table.AddCell(cell);
                    cell = new PdfPCell(new Paragraph(ticket.importe, fontBold));
                    cell.HorizontalAlignment = Element.ALIGN_RIGHT;
                    cell.Border = Rectangle.NO_BORDER;
                    table.AddCell(cell);
                }

                if (Decimal.Parse(pagadoPuntosDec) > 0)
                {
                    cell = new PdfPCell(new Paragraph("Pagado con puntos BBVA Bancomer", fontBoldPeque));
                    cell.HorizontalAlignment = Element.ALIGN_LEFT;
                    cell.Border = Rectangle.NO_BORDER;
                    table.AddCell(cell);
                    cell = new PdfPCell(new Paragraph(ticket.puntos.montoPagadoConPuntos, fontBold));
                    cell.HorizontalAlignment = Element.ALIGN_RIGHT;
                    cell.Border = Rectangle.NO_BORDER;
                    table.AddCell(cell);
                    if (Decimal.Parse(importe) > Decimal.Parse(pagadoPuntosDec)) {
                        cell = new PdfPCell(new Paragraph("TOTAL A PAGAR", fontBoldPeque));
                        cell.HorizontalAlignment = Element.ALIGN_LEFT;
                        cell.Border = Rectangle.NO_BORDER;
                        table.AddCell(cell);
                        cell = new PdfPCell(new Paragraph(ticket.totalAPagar, fontBold));
                        cell.HorizontalAlignment = Element.ALIGN_RIGHT;
                        cell.Border = Rectangle.NO_BORDER;
                        table.AddCell(cell);
                    }
                }
            }
            else {
                cell = new PdfPCell(new Paragraph("IMPORTE: ", fontBold));
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                cell.Border = Rectangle.NO_BORDER;
                table.AddCell(cell);
                cell = new PdfPCell(new Paragraph(ticket.importe, fontBold));
                cell.HorizontalAlignment = Element.ALIGN_RIGHT;
                cell.Border = Rectangle.NO_BORDER;
                table.AddCell(cell);
            }

            return table;
        }

        private PdfPTable obtenerInformacionCaja() { 
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_LEFT;

            table.AddCell(new Paragraph(ticket.vendedor, font));
            table.AddCell(new Paragraph(ticket.referenciaFinanciera, font));
            table.AddCell(new Paragraph(ticket.caja, font));
            table.AddCell(new Paragraph("TERMINAL: 00000001", font));
            table.AddCell(new Paragraph(ticket.noSecuenciaTNX, font));

            return table;
        }

        private PdfPTable obtenerLeyenda() {
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_JUSTIFIED_ALL;

            table.AddCell(new Paragraph(ticket.leyenda1, font));

            return table;
        }

        private PdfPTable obtenerPuntos()
        {
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            Font fontBold = new Font(font.Family, font.Size, Font.BOLD);
            Font fontBoldPeque = new Font(font.Family, font.Size - 2f, Font.BOLD);

            table.AddCell(new Paragraph("Puntos BBVA Bancomer: ", fontBold));
            table.AddCell(new Paragraph("Saldo anterior Ptos: " + ticket.puntos.saldoAnterior, font));
            //table.AddCell(new Paragraph("Importe en pesos: " + ticket.puntos.saldoAnteriorEnPesos, font));
            table.AddCell(new Paragraph("Redimidos Ptos: " + ticket.puntos.puntosRedimidos, font));
            //table.AddCell(new Paragraph("Importe en pesos: " + ticket.puntos.puntosRedimidosEnPesos, font));
            table.AddCell(new Paragraph("Saldo actual Ptos: " + ticket.puntos.saldoActual, font));
            //table.AddCell(new Paragraph("Importe en pesos: " + ticket.puntos.saldoActualEnPesos, font));

            return table;
        }
        private PdfPTable obtenerPieTicket() {
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            Font fontBold = new Font(font.Family, font.Size + 2f, Font.BOLD);
            Font fontCliente = new Font(font.Family, font.Size + 4f, Font.BOLD);

            switch(ticket.tipoFirma)
            {
                case 1:
                    table.AddCell(new Paragraph("AUTORIZADO MEDIANTE FIRMA ELECTRONICA", fontBold));
                    table.AddCell("");
                    break;
                case 2:
                    table.AddCell(new Paragraph("AUTORIZADO SIN FIRMA", fontBold));
                    table.AddCell("");
                    break;
                case 3:

                    PdfPCell cell = new PdfPCell(new Paragraph("_______________________", fontBold));
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.Border = Rectangle.NO_BORDER;
                    cell.PaddingTop = 30;
                    table.AddCell(cell);
                    table.AddCell(new Paragraph("FIRMA", fontBold));
                    break;
                default:
                    break;
            }
            table.AddCell(new Paragraph(ticket.fechaTransaccion + " " + ticket.horaTransaccion, font));
            if(ticket.fueAprobada)
                table.AddCell(new Paragraph(ticket.leyenda2, font));
            table.AddCell(new Paragraph(ticket.tipoCopia, fontCliente));

            return table;
        }
    }
}
