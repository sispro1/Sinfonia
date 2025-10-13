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
    class PlantillaTicketBanamex
    {
        Font font;
        ParametrosBanamex ticket;
        FormatoPromociones promociones;
        bool tipoAncho = false;
        IVariablesConfiguracion iVariables;
        bool contactless = false;
        bool usoNip = false;

        public PlantillaTicketBanamex(Font _font, ParametrosBanamex _ticket) {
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
            //tipoAncho = true;
        }

        public IElement obtenerPlantilla(){
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_LEFT;
            table.HorizontalAlignment = Element.ALIGN_LEFT;
            table.WidthPercentage = tipoAncho ? 48 : 33;



           
            

            if (ticket.FII != null)
            {
                contactless = true;
            }





            table.AddCell(obtenerEncabezado());
           // table.AddCell(obtenerRespuesta());
            //if (ticket.fueAprobada)
                //table.AddCell(obtenerImporte());
            //table.AddCell(obtenerInformacionCaja());
            //if (ticket.ventaConPuntos)
            //    if (ticket.tipoCopia.Equals("CLIENTE"))
            //        table.AddCell(obtenerPuntos());
            //if(ticket.fueAprobada)
            table.AddCell(obtenerLeyenda());
            //table.AddCell(obtenerPieTicket());
            

            return table;
        }





        private PdfPTable obtenerEncabezado()
        {
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            Font fontBanco = new Font(font.Family, font.Size + 2f, Font.BOLD);
            Font fontComercio = new Font(font.Family, font.Size, Font.BOLD);

            table.AddCell(new Paragraph("SERVICIOS DE PAGO"));
            table.AddCell(new Paragraph("Operado por EVO Payments International"));
            table.AddCell(new Paragraph("    ", font));
            //table.AddCell(new Paragraph("Sucursal " + Sesion.usuario.idSucursal + " " + Sesion.usuario.sucursal, fontComercio));
            table.AddCell(new Paragraph(ticket.dir1));
            table.AddCell(new Paragraph(ticket.dir2,font));
            table.AddCell(new Paragraph(ticket.dir3,font));
            //table.AddCell(new Paragraph("Direccion Ejemplo", font));
            table.AddCell(new Paragraph("    ", font));
            table.AddCell(new Paragraph("NEGOCIO " + ticket.numAfiliacion));
            table.AddCell(new Paragraph("TERMINAL 7V " +ticket.idTerminal));
            table.AddCell(new Paragraph("    ", font));
            table.AddCell(new Paragraph(ticket.FechaHora, font));
            table.AddCell(new Paragraph("    ", font));
            table.AddCell(new Paragraph("VENTA"));
            table.AddCell(new Paragraph("    ", font));



            if (ticket.nombreTipoTarjeta != null) { 

            
                table.AddCell(new Paragraph("Alabel: " + ticket.nombreTipoTarjeta, font));
            table.AddCell(new Paragraph("Aprnam: " + ticket.NombreChipTarjeta, font));
            table.AddCell(new Paragraph("ARQC: " + ticket.arqc, font));
            table.AddCell(new Paragraph("AID: " + ticket.Aid, font));
            }


            table.AddCell(new Paragraph(ticket.IdTarjetaNombre, font));

            /*Contactless*/

            if (contactless)
            {
                table.AddCell(new Paragraph("FII: "+ticket.FII, font));
                table.AddCell(new Paragraph("@ctls", font));
            }
            


            /*Contactless*/




            table.AddCell(new Paragraph("%**** **** ****"+ ticket.NumTdc.Substring(ticket.NumTdc.Length-4), font));
            table.AddCell(new Paragraph("    ", font));
            table.AddCell(new Paragraph("AUT: " + ticket.NAutorizacion, font));
            table.AddCell(new Paragraph("    ", font));
            table.AddCell(new Paragraph("N. Seguimiento: " + ticket.IdMultipay, font));
            table.AddCell(new Paragraph("    ", font));

            table.AddCell(new Paragraph("MONTO: $" + ticket.Monto, font));

            if(ticket.CashbackMonto!=null && ticket.CashbackMonto>0)
            {
                table.AddCell(new Paragraph("RETIRO: $" + ticket.CashbackMonto, font));
                table.AddCell(new Paragraph("TOTAL: $" + Math.Round( ticket.Monto+ticket.CashbackMonto,2), font));
            }

            return table;
        }

        private PdfPTable obtenerRespuesta()
        {
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            Font fontBold = new Font(font.Family, font.Size, Font.BOLD);

            PdfPCell cell;

            //PdfPCell cell = new PdfPCell(new Paragraph(ticket.aprobada, fontBold));
            //cell.HorizontalAlignment = Element.ALIGN_CENTER;
            //cell.PaddingBottom = 20;
            //cell.BorderWidthBottom = 0;
            //table.AddCell(cell);
            //if (ticket.conChip)
            //{
                cell = new PdfPCell(new Paragraph("Alabel: "+ticket.nombreTipoTarjeta, font));
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                cell.BorderWidthTop = 0;
                cell.BorderWidthBottom = 0;
                table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("Aprnam: " + ticket.NombreChipTarjeta, font));
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.BorderWidthTop = 0;
            cell.BorderWidthBottom = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("ARQC: " + ticket.arqc, font));
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.BorderWidthTop = 0;
            cell.BorderWidthBottom = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("AID: " + ticket.Aid, font));
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.BorderWidthTop = 0;
            cell.BorderWidthBottom = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph( ticket.IdTarjetaNombre, font));
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.BorderWidthTop = 0;
            cell.BorderWidthBottom = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph(ticket.NumTdc, font));
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.BorderWidthTop = 0;
            cell.BorderWidthBottom = 0;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph("AUT: " + ticket.NAutorizacion, font));
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.BorderWidthTop = 0;
            cell.BorderWidthBottom = 0;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph("N. Seguimiento: " + ticket.IdMultipay, font));
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.BorderWidthTop = 0;
            cell.BorderWidthBottom = 0;
            table.AddCell(cell);
            //cell = new PdfPCell(new Paragraph("Monto : " + ticket.nombreTipoTarjeta, font));
            //cell.HorizontalAlignment = Element.ALIGN_CENTER;
            //cell.BorderWidthTop = 0;
            //cell.BorderWidthBottom = 0;
            //table.AddCell(cell);


            //cell = new PdfPCell(new Paragraph(ticket.AID, font));
            //cell.HorizontalAlignment = Element.ALIGN_CENTER;
            //cell.BorderWidthTop = 0;
            //table.AddCell(cell);
            //}
            //else {
            //    cell = new PdfPCell(new Paragraph(ticket.formatoTransaccion, font));
            //    cell.HorizontalAlignment = Element.ALIGN_CENTER;
            //    cell.BorderWidthTop = 0;
            //    table.AddCell(cell);
            //}
            return table;
        }

        private PdfPTable obtenerImporte() {
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            Font fontBold = new Font(font.Family, font.Size, Font.BOLD);
            Font fontBoldPeque = new Font(font.Family, font.Size - 2f, Font.BOLD);
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell cell;

            //if (ticket.ventaConPuntos)
            //{
            //    string importe = ticket.importe.Substring(1, ticket.importe.Length - 6);
            //    string pagadoPuntosDec = ticket.puntos.montoPagadoConPuntos.Substring(1, ticket.puntos.montoPagadoConPuntos.Length - 6);

            //    if (Decimal.Parse(importe) > Decimal.Parse(pagadoPuntosDec))
            //    {
            //        cell = new PdfPCell(new Paragraph("IMPORTE: ", fontBold));
            //        cell.HorizontalAlignment = Element.ALIGN_LEFT;
            //        cell.Border = Rectangle.NO_BORDER;
            //        table.AddCell(cell);
            //        cell = new PdfPCell(new Paragraph(ticket.importe, fontBold));
            //        cell.HorizontalAlignment = Element.ALIGN_RIGHT;
            //        cell.Border = Rectangle.NO_BORDER;
            //        table.AddCell(cell);
            //    }

            //    if (Decimal.Parse(pagadoPuntosDec) > 0)
            //    {
            //        cell = new PdfPCell(new Paragraph("Pagado con puntos BBVA Bancomer", fontBoldPeque));
            //        cell.HorizontalAlignment = Element.ALIGN_LEFT;
            //        cell.Border = Rectangle.NO_BORDER;
            //        table.AddCell(cell);
            //        cell = new PdfPCell(new Paragraph(ticket.puntos.montoPagadoConPuntos, fontBold));
            //        cell.HorizontalAlignment = Element.ALIGN_RIGHT;
            //        cell.Border = Rectangle.NO_BORDER;
            //        table.AddCell(cell);
            //        if (Decimal.Parse(importe) > Decimal.Parse(pagadoPuntosDec)) {
            //            cell = new PdfPCell(new Paragraph("TOTAL A PAGAR", fontBoldPeque));
            //            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            //            cell.Border = Rectangle.NO_BORDER;
            //            table.AddCell(cell);
            //            cell = new PdfPCell(new Paragraph(ticket.totalAPagar, fontBold));
            //            cell.HorizontalAlignment = Element.ALIGN_RIGHT;
            //            cell.Border = Rectangle.NO_BORDER;
            //            table.AddCell(cell);
            //        }
            //    }
            //}
            //else {
                cell = new PdfPCell(new Paragraph("MONTO $: "+ ticket.Monto, fontBold));
                //cell.HorizontalAlignment = Element.ALIGN_LEFT;
                cell.Border = Rectangle.NO_BORDER;
                table.AddCell(cell);
                //cell = new PdfPCell(new Paragraph(ticket.Monto.ToString(), fontBold));
                //cell.HorizontalAlignment = Element.ALIGN_RIGHT;
                //cell.Border = Rectangle.NO_BORDER;
                //table.AddCell(cell);
            //}

            return table;
        }

     

        private PdfPTable obtenerLeyenda() {
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(new Paragraph("    ", font));

            if (ticket.meses == 1)
            {
                table.AddCell(new Paragraph("COMPRA NORMAL", font));
            }
            else
            {
                
                table.AddCell(new Paragraph(ticket.meses+ " MESES SIN INTERESES", font));
            }
            
            table.AddCell(new Paragraph("    ", font));
            table.AddCell(new Paragraph("    ", font));

            //table.AddCell(new Paragraph("FIRMA: _______________________", font));


            /*Contactless*/

            if (contactless)
            {
                //table.AddCell(new Paragraph("FII: " + ticket.FII, font));
                //table.AddCell(new Paragraph("@ctls", font));

                if (ticket.Monto < 250)
                {
                    table.AddCell(new Paragraph("AUTORIZADO SIN FIRMA", font));
                }
                else
                {
                    table.AddCell(new Paragraph("FIRMA: _______________________", font));
                }
            }
            else
            {
                if (ticket.UsoNip)
                {
                    table.AddCell(new Paragraph("AUTORIZADO CON FIRMA ELECTRONICA", font));
                }
                else
                {
                    table.AddCell(new Paragraph("FIRMA: _______________________", font));
                }

            }



            /*Contactless*/

            table.AddCell(new Paragraph(ticket.idTermInter, font));

            table.AddCell(new Paragraph("________________________________________", font));

            table.AddCell(new Paragraph("CUBRIRE INCONDICIONALMENTE", font));
            table.AddCell(new Paragraph("EL TOTAL DE ESTE PAGARE A", font));
            table.AddCell(new Paragraph("LA ORDEN DEL EMISOR SEGÚN", font));
            table.AddCell(new Paragraph("CONTRATO DE DONDE DERIVA", font));
            table.AddCell(new Paragraph("ESTA TARJETA Y DICHO", font));
            table.AddCell(new Paragraph("PAGARE", font));
            table.AddCell(new Paragraph("NEGOCIABLE UNICAMENTE CON", font));
            table.AddCell(new Paragraph("INSTITUCIONES BANCARIAS", font));



            table.AddCell(new Paragraph("________________________________________", font));


            return table;
        }



        public IElement obtenerPlantillaReimpresion()
        {
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_LEFT;
            table.HorizontalAlignment = Element.ALIGN_LEFT;
            table.WidthPercentage = tipoAncho ? 48 : 33;

            table.AddCell(obtenerEncabezadoReimpresion());
            // table.AddCell(obtenerRespuesta());
            //if (ticket.fueAprobada)
            //table.AddCell(obtenerImporte());
            //table.AddCell(obtenerInformacionCaja());
            //if (ticket.ventaConPuntos)
            //    if (ticket.tipoCopia.Equals("CLIENTE"))
            //        table.AddCell(obtenerPuntos());
            //if(ticket.fueAprobada)
            table.AddCell(obtenerLeyendaReimpresion());
            //table.AddCell(obtenerPieTicket());


            return table;
        }

        private PdfPTable obtenerLeyendaReimpresion()
        {
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(new Paragraph("    ", font));

            if (ticket.meses == 1)
            {
                table.AddCell(new Paragraph("COMPRA NORMAL", font));
            }
            else
            {

                table.AddCell(new Paragraph(ticket.meses + " MESES SIN INTERESES", font));
            }
            table.AddCell(new Paragraph("    ", font));
            table.AddCell(new Paragraph("    ", font));
            table.AddCell(new Paragraph("FIRMA: _______________________", font));
            table.AddCell(new Paragraph(ticket.idTermInter, font));

            table.AddCell(new Paragraph("________________________________________", font));

            table.AddCell(new Paragraph("CUBRIRE INCONDICIONALMENTE", font));
            table.AddCell(new Paragraph("EL TOTAL DE ESTE PAGARE A", font));
            table.AddCell(new Paragraph("LA ORDEN DEL EMISOR SEGÚN", font));
            table.AddCell(new Paragraph("CONTRATO DE DONDE DERIVA", font));
            table.AddCell(new Paragraph("ESTA TARJETA Y DICHO", font));
            table.AddCell(new Paragraph("PAGARE", font));
            table.AddCell(new Paragraph("NEGOCIABLE UNICAMENTE CON", font));
            table.AddCell(new Paragraph("INSTITUCIONES BANCARIAS", font));



            table.AddCell(new Paragraph("________________________________________", font));


            return table;
        }

        private PdfPTable obtenerEncabezadoReimpresion()
        {
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            Font fontBanco = new Font(font.Family, font.Size + 2f, Font.BOLD);
            Font fontComercio = new Font(font.Family, font.Size, Font.BOLD);

            table.AddCell(new Paragraph("SERVICIOS DE PAGO"));
            table.AddCell(new Paragraph("Operado por EVO Payments International"));
            table.AddCell(new Paragraph("    ", font));
            //table.AddCell(new Paragraph("Sucursal " + Sesion.usuario.idSucursal + " " + Sesion.usuario.sucursal, fontComercio));
            //table.AddCell(new Paragraph("Negocio Ejemplo"));
            //table.AddCell(new Paragraph("Direccion Ejemplo", font));
            table.AddCell(new Paragraph(ticket.dir1));
            table.AddCell(new Paragraph(ticket.dir2,font));
            table.AddCell(new Paragraph(ticket.dir3, font));
            table.AddCell(new Paragraph("    ", font));
            table.AddCell(new Paragraph("NEGOCIO " + ticket.numAfiliacion));
            table.AddCell(new Paragraph("TERMINAL 7V " + ticket.idTerminal));
            table.AddCell(new Paragraph("    ", font));
            table.AddCell(new Paragraph(ticket.FechaHora, font));
            table.AddCell(new Paragraph("    ", font));
            table.AddCell(new Paragraph("REIMPRESION"));
            table.AddCell(new Paragraph("VENTA"));
            table.AddCell(new Paragraph("    ", font));

            //table.AddCell(new Paragraph("Alabel: " + ticket.nombreTipoTarjeta, font));
            //table.AddCell(new Paragraph("Aprnam: " + ticket.NombreChipTarjeta, font));
            //table.AddCell(new Paragraph("ARQC: " + ticket.arqc, font));
            //table.AddCell(new Paragraph("AID: " + ticket.Aid, font));
            table.AddCell(new Paragraph(ticket.IdTarjetaNombre, font));
            /*Contactless*/

            if (contactless)
            {
                table.AddCell(new Paragraph("FII: " + ticket.FII, font));
                table.AddCell(new Paragraph("@ctls", font));
            }



            /*Contactless*/
            table.AddCell(new Paragraph("%**** **** ****" + ticket.NumTdc.Substring(ticket.NumTdc.Length - 4), font));
            table.AddCell(new Paragraph("    ", font));
            table.AddCell(new Paragraph("AUT: " + ticket.NAutorizacion, font));
            table.AddCell(new Paragraph("    ", font));
            table.AddCell(new Paragraph("N. Seguimiento: " + ticket.IdMultipay, font));
            table.AddCell(new Paragraph("    ", font));

            table.AddCell(new Paragraph("MONTO: $" + ticket.Monto, font));
            if (ticket.CashbackMonto != null && ticket.CashbackMonto > 0)
            {
                table.AddCell(new Paragraph("RETIRO: $" + ticket.CashbackMonto, font));
                table.AddCell(new Paragraph("TOTAL: $" + Math.Round(ticket.Monto + ticket.CashbackMonto, 2), font));
            }
            return table;
        }



        //private PdfPTable obtenerPieTicket() {
        //    PdfPTable table = new PdfPTable(1);
        //    table.DefaultCell.Border = Rectangle.NO_BORDER;
        //    table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
        //    Font fontBold = new Font(font.Family, font.Size + 2f, Font.BOLD);
        //    Font fontCliente = new Font(font.Family, font.Size + 4f, Font.BOLD);

        //    switch(ticket.tipoFirma)
        //    {
        //        case 1:
        //            table.AddCell(new Paragraph("AUTORIZADO MEDIANTE FIRMA ELECTRONICA", fontBold));
        //            table.AddCell("");
        //            break;
        //        case 2:
        //            table.AddCell(new Paragraph("AUTORIZADO SIN FIRMA", fontBold));
        //            table.AddCell("");
        //            break;
        //        case 3:

        //            PdfPCell cell = new PdfPCell(new Paragraph("_______________________", fontBold));
        //            cell.HorizontalAlignment = Element.ALIGN_CENTER;
        //            cell.Border = Rectangle.NO_BORDER;
        //            cell.PaddingTop = 30;
        //            table.AddCell(cell);
        //            table.AddCell(new Paragraph("FIRMA", fontBold));
        //            break;
        //        default:
        //            break;
        //    }
        //    table.AddCell(new Paragraph(ticket.fechaTransaccion + " " + ticket.horaTransaccion, font));
        //    if(ticket.fueAprobada)
        //        table.AddCell(new Paragraph(ticket.leyenda2, font));
        //    table.AddCell(new Paragraph(ticket.tipoCopia, fontCliente));

        //    return table;
        //}



        //private PdfPTable obtenerPuntos()
        //{
        //    PdfPTable table = new PdfPTable(1);
        //    table.DefaultCell.Border = Rectangle.NO_BORDER;
        //    Font fontBold = new Font(font.Family, font.Size, Font.BOLD);
        //    Font fontBoldPeque = new Font(font.Family, font.Size - 2f, Font.BOLD);

        //    table.AddCell(new Paragraph("Puntos BBVA Bancomer: ", fontBold));
        //    table.AddCell(new Paragraph("Saldo anterior Ptos: " + ticket.puntos.saldoAnterior, font));
        //    //table.AddCell(new Paragraph("Importe en pesos: " + ticket.puntos.saldoAnteriorEnPesos, font));
        //    table.AddCell(new Paragraph("Redimidos Ptos: " + ticket.puntos.puntosRedimidos, font));
        //    //table.AddCell(new Paragraph("Importe en pesos: " + ticket.puntos.puntosRedimidosEnPesos, font));
        //    table.AddCell(new Paragraph("Saldo actual Ptos: " + ticket.puntos.saldoActual, font));
        //    //table.AddCell(new Paragraph("Importe en pesos: " + ticket.puntos.saldoActualEnPesos, font));

        //    return table;
        //}

        //private PdfPTable obtenerInformacionCaja() { 
        //    PdfPTable table = new PdfPTable(1);
        //    table.DefaultCell.Border = Rectangle.NO_BORDER;
        //    table.DefaultCell.HorizontalAlignment = Element.ALIGN_LEFT;

        //    table.AddCell(new Paragraph(ticket.vendedor, font));
        //    table.AddCell(new Paragraph(ticket.referenciaFinanciera, font));
        //    table.AddCell(new Paragraph(ticket.caja, font));
        //    table.AddCell(new Paragraph("TERMINAL: 00000001", font));
        //    table.AddCell(new Paragraph(ticket.noSecuenciaTNX, font));

        //    return table;
        //}
    }
}
