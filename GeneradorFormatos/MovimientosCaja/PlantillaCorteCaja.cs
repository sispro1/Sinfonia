using Core.Interfaces.Configuraciones;
using Core.Modelos;
using Core.Modelos.AWS;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.draw;
using Repositorio.Configuraciones;
using System;
using System.Globalization;
using System.Linq;

namespace GeneradorFormatos.MovimientosCaja
{
    public class PlantillaCorteCaja
    {
        bool tipoAncho = false;
        Font font;
        IVariablesConfiguracion iVariables;
        FormatoCorteCaja formatoCC;
        String titulo;

        public PlantillaCorteCaja(FormatoCorteCaja _formatoCorteCaja, Font font)
        {
            this.font       = font;
            this.iVariables = new DAOVariableConfiguracion();
            esImpresoraTicketGrande();
            obtenerTitulo();
            this.formatoCC = _formatoCorteCaja;
        }

        private void esImpresoraTicketGrande()
        {
            Result<VariableConfiguracion> res = iVariables.obtenerVariable(Sesion.usuario.idSucursal, Sesion.usuario.idCaja, "IMPRESORA_TICKET_GRANDE");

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
            table.AddCell(getMovimientos());
            table.AddCell(getTotalCaja());
            table.AddCell(getFooter2());
            table.AddCell(getDesgloceImpuestos());

            return table;
        }

        private PdfPTable getTitle()
        {
            String title                          = "ABARROTES CASA VARGAS";
            String razonSocial                    = "ABARROTES CASA VARGAS S.A. DE C.V.";
            String reimpresion                    = "REIMPRESION DE CORTE DE CAJA";
            PdfPTable table                       = new PdfPTable(1);
            table.DefaultCell.Border              = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            Font titleFont                        = new Font(font.Family, font.Size + 2f, font.Style);
            Font titleFont1 = new Font(font.Family, font.Size + 2f, Font.BOLD | Font.UNDERLINE);

            if (formatoCC.esReimpresion)
            {
                Font reimpresionFont = new Font(font.Family, font.Size + 2f, font.Style);
                table.AddCell(new Paragraph(reimpresion, font));
            }

            table.AddCell(new Paragraph("CORTE Z CAJA: "+ formatoCC.noCaja, titleFont1));
            table.AddCell(new Paragraph("  ", titleFont));
            table.AddCell(new Paragraph(title, titleFont));
            table.AddCell(new Paragraph(razonSocial, font));            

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

            cell.AddElement(createRenglonNormal("SUCURSAL", formatoCC.sucursal, 100, widths));

            if (formatoCC.esReimpresion)
            {
                if (formatoCC.autorizo.Length > 0)
                {
                    cell.AddElement(createRenglonNormal("FECHA", formatoCC.autorizo, 100, widths));
                }
                else
                {
                    cell.AddElement(createRenglonNormal("FECHA", DateTime.Now.ToString("dd-MM-yyyy HH:mm"), 100, widths));
                }
            }
            else
            {
                cell.AddElement(createRenglonNormal("FECHA", DateTime.Now.ToString("dd-MM-yyyy HH:mm"), 100, widths));
            }

            cell.AddElement(createRenglonNormal("CAJA", formatoCC.noCaja, 100, widths));
            cell.AddElement(createRenglonNormal("CAJERO", formatoCC.cajero, 100, widths));
            //cell.AddElement(createRenglonNormal("FECHA", DateTime.Now.ToString("yyyy-MM-dd HH:mm"), 100, widths));
            //cell.AddElement(createRenglonNormal("AUTORIZO", formatoCC.autorizo, 100, widths));

            table.AddCell(cell);

            return table;
        }
        private PdfPTable getMovimientos()
        {
            PdfPTable table                       = new PdfPTable(1);
            table.DefaultCell.Border              = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_LEFT;
            float[] widths                        = { 50, 5, 35 };
            PdfPCell cell                         = new PdfPCell();
            cell.Border                           = Rectangle.NO_BORDER;

            /*ResumenCorte rc;
            rc = formatoCC.lstResumenes.Find(r => r.nombreFormaPago.Equals("Movimientos Caja"));
            cell.AddElement(createRenglonNormal("Movimientos de Caja", rc.descripcionResumen, 100, widths));

            rc = formatoCC.lstResumenes.Find(r => r.nombreFormaPago.Equals("Movimientos Almacén"));
            cell.AddElement(createRenglonNormal("Movimientos de Almacén", rc.descripcionResumen, 100, widths));

            rc = formatoCC.lstResumenes.Find(r => r.nombreFormaPago.Equals("Facturas"));
            cell.AddElement(createRenglonNormal("Facturas", rc.descripcionResumen, 100, widths));
            table.AddCell(cell);*/

            //table.AddCell(new Paragraph("Se realizó el corte satisfactoriamente", font));
            //table.AddCell(new Paragraph("-------------------------------------------------", font));
            //table.AddCell(new Paragraph("En moneda nacional:", font));

            return table;
        }

        private PdfPTable getTotalCaja()
        {
            int band                              = 0;
            PdfPTable table                       = new PdfPTable(1);
            table.DefaultCell.Border              = Rectangle.NO_BORDER;
            float[] widths                        = { 60, 5, 25 };
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_LEFT;

            decimal comision = (from a in formatoCC.lstResumenes
                                select a.comision).Sum();

            foreach (ResumenCorte rC in formatoCC.lstResumenes)
            {
                if (band == 0)
                {
                    table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(new Paragraph("--------- DESGLOSE DE VENTAS ---------", font));
                    table.DefaultCell.HorizontalAlignment = Element.ALIGN_LEFT;
                }

                PdfPCell cell      = new PdfPCell();
                cell.Border        = Rectangle.NO_BORDER;
                cell.PaddingBottom = 10f;

                if (rC.descripcionResumen == "Formas de Pago")
                {
                    if (rC.idFormaPago == 1)
                    {
                        decimal subInc = rC.dotacionInicial + rC.incrementos + rC.retInc;

                        cell.AddElement(createRenglonNormal(rC.nombreFormaPago.ToUpper(), "", 100, widths));
                        cell.AddElement(createRenglonNormal("+Dotación Inicial", moneda(rC.dotacionInicial.ToString()), 100, widths));
                        cell.AddElement(createRenglonNormal("+Incrementos", moneda(rC.incrementos.ToString()), 100, widths));
                        cell.AddElement(createRenglonNormal("-Retiros Incremento", moneda((rC.retInc * -1).ToString()), 100, widths));
                        cell.AddElement(createRenglonNormal("=Subtotal Incrementos", moneda(subInc.ToString()), 100, widths));
                        cell.AddElement(createRenglonNormal("+Recibido", moneda(rC.recibido.ToString()), 100, widths));
                        cell.AddElement(createRenglonNormal("-Cambio", moneda((rC.cambio * -1).ToString()), 100, widths));
                        cell.AddElement(createRenglonNormal("=Subtotal Ventas", moneda(rC.subtotal.ToString()), 100, widths));
                        cell.AddElement(createRenglonNormal("-Retiros Venta", moneda((rC.retVen * -1).ToString()), 100, widths));
                        cell.AddElement(createRenglonNormal("-Gastos", moneda((rC.gastos * -1).ToString()), 100, widths));
                        cell.AddElement(createRenglonNormal("-Cashback", moneda((rC.cashback* -1).ToString()), 100, widths));
                        cell.AddElement(createRenglonNormal("-Comision", moneda((comision).ToString()), 100, widths));
                        //cell.AddElement(createRenglonNormal("=Total en Caja", rC.total.ToString("C"), 100, widths));
                    }
                    else
                    {
                        cell.AddElement(createRenglonNormal(rC.nombreFormaPago.ToUpper(), moneda(rC.total.ToString()), 100, widths));

                        /*if (rC.nombreFormaPago.ToUpper().Trim() == "TOTAL VENTAS")
                        {
                            cell.AddElement(createRenglonNormal("=Total", rC.total.ToString("C"), 100, widths));
                        }
                        else
                        {
                            cell.AddElement(createRenglonNormal("=Total en Caja", rC.total.ToString("C"), 100, widths));
                        }*/
                    }
                }

                table.AddCell(cell);
                band = band + 1;
            }

            int cont = 0;
            foreach (ResumenCorte rC in formatoCC.lstResumenes)
            {
               

                PdfPCell cell = new PdfPCell();
                cell.Border = Rectangle.NO_BORDER;
                cell.PaddingBottom = 10f;

                if (rC.descripcionResumen == "Ventas")
                {
                    
                    if(cont==0)
                        cell.AddElement(createRenglonNormal("Primer Venta", rC.nombreFormaPago.ToUpper(), 100, widths));
                    else
                        cell.AddElement(createRenglonNormal("Ultima Venta", rC.nombreFormaPago.ToUpper(), 100, widths));
                    /*if (rC.nombreFormaPago.ToUpper().Trim() == "TOTAL VENTAS")
                    {
                        cell.AddElement(createRenglonNormal("=Total", rC.total.ToString("C"), 100, widths));
                    }
                    else
                    {
                        cell.AddElement(createRenglonNormal("=Total en Caja", rC.total.ToString("C"), 100, widths));
                    }*/
                    cont++;
                }

                table.AddCell(cell);
                band = band + 1;
                
            }

            band = 0;

            foreach (ResumenCorte rC in formatoCC.lstResumenes)
            {
                if (band == 0)
                {
                    table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(new Paragraph("--------- DESGLOSE DE INCREMENTOS ---------", font));
                    table.DefaultCell.HorizontalAlignment = Element.ALIGN_LEFT;
                }

                PdfPCell cell      = new PdfPCell();
                cell.Border        = Rectangle.NO_BORDER;
                cell.PaddingBottom = 10f;

                if (rC.descripcionResumen == "Incrementos")
                {
                    string[] inc = rC.nombreFormaPago.Split('|');
                    cell.AddElement(createRenglonNormal(inc[0], "", 100, widths));
                    cell.AddElement(createRenglonNormal(inc[1], moneda(rC.total.ToString()), 100, widths));
                }

                table.AddCell(cell);
                band = band + 1;
            }

            band = 0;

            foreach (ResumenCorte rC in formatoCC.lstResumenes)
            {
                if (band == 0)
                {
                    table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(new Paragraph("--------- DESGLOSE DE GASTOS ---------", font));
                    table.DefaultCell.HorizontalAlignment = Element.ALIGN_LEFT;
                }

                PdfPCell cell      = new PdfPCell();
                cell.Border        = Rectangle.NO_BORDER;
                cell.PaddingBottom = 10f;

                if (rC.descripcionResumen == "Gastos")
                {
                    string[] gas = rC.nombreFormaPago.Split('|');
                    cell.AddElement(createRenglonNormal(gas[0], "", 100, widths));
                    cell.AddElement(createRenglonNormal(gas[1], moneda(rC.total.ToString()), 100, widths));
                }

                table.AddCell(cell);
                band = band + 1;
            }

            /*foreach (ResumenCorte rC in formatoCC.lstResumenes)
            {
                PdfPCell cell      = new PdfPCell();
                cell.Border        = Rectangle.NO_BORDER;
                cell.PaddingBottom = 10f;

                switch (rC.descripcionResumen)
                {
                    case "Formas de Pago":
                        cell.AddElement(createRenglonNormal(rC.nombreFormaPago.ToUpper(), "", 100, widths));

                        if (rC.idFormaPago == 1)
                        {
                            cell.AddElement(createRenglonNormal("+Dotación Inicial", rC.dotacionInicial.ToString("C"), 100, widths));
                            cell.AddElement(createRenglonNormal("+Recibido", rC.recibido.ToString("C"), 100, widths));
                            cell.AddElement(createRenglonNormal("+Incrementos", rC.incrementos.ToString("C"), 100, widths));
                            cell.AddElement(createRenglonNormal("-Retiros", (rC.retiros * -1).ToString("C"), 100, widths));
                            cell.AddElement(createRenglonNormal("-Cambio", (rC.cambio * -1).ToString("C"), 100, widths));
                            cell.AddElement(createRenglonNormal("-Gastos", (rC.gastos * -1).ToString("C"), 100, widths));
                            cell.AddElement(createRenglonNormal("=Total en Caja", rC.total.ToString("C"), 100, widths));
                        }
                        else
                        {
                            if (rC.nombreFormaPago.ToUpper().Trim() == "TOTAL VENTAS")
                            {
                                cell.AddElement(createRenglonNormal("=Total", rC.total.ToString("C"), 100, widths));
                            }
                            else
                            {
                                cell.AddElement(createRenglonNormal("=Total en Caja", rC.total.ToString("C"), 100, widths));
                            }
                        }
                        break;

                    case "Incrementos":
                        string[] inc = rC.nombreFormaPago.Split('|');
                        cell.AddElement(createRenglonNormal(inc[0], "", 100, widths));
                        cell.AddElement(createRenglonNormal(inc[1], rC.total.ToString("C"), 100, widths));
                        break;

                    case "Gastos":
                        string[] gas = rC.nombreFormaPago.Split('|');
                        cell.AddElement(createRenglonNormal(gas[0], "", 100, widths));
                        cell.AddElement(createRenglonNormal(gas[1], rC.total.ToString("C"), 100, widths));
                        break;

                    default:
                        break;
                }

                table.AddCell(cell);
            }*/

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

            p           = new Paragraph("SUPERVISOR", font);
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

        public PdfPTable getFooter2()
        {
            float paddingFirmas = tipoAncho ? 30f : 10f;
            float paddingTop = tipoAncho ? 50f : 35f;

            PdfPTable footer = new PdfPTable(1);
            footer.WidthPercentage = 100;
            footer.DefaultCell.Border = Rectangle.NO_BORDER;

            PdfPTable firmas1 = new PdfPTable(2);
            firmas1.WidthPercentage = 100;

            PdfPCell c = new PdfPCell();
            Paragraph p = new Paragraph("ENTREGÓ\n\n\n\n", font);
            p.Alignment = Element.ALIGN_CENTER;
            c.AddElement(p);

            c.AddElement(new LineSeparator());

            p = new Paragraph("Nombre\n\n\n\n", font);
            p.Alignment = Element.ALIGN_CENTER;

            c.AddElement(p);

            c.AddElement(new LineSeparator());
            p = new Paragraph("Firma", font);
            p.Alignment = Element.ALIGN_CENTER;

            c.AddElement(p);

            c.Border = iTextSharp.text.Rectangle.NO_BORDER;
            c.VerticalAlignment = Element.ALIGN_TOP;
            c.HorizontalAlignment = Element.ALIGN_CENTER;
            //c.PaddingTop = paddingTop;
            c.PaddingLeft = paddingFirmas;
            c.PaddingRight = paddingFirmas;
            firmas1.AddCell(c);

            c = new PdfPCell();

            p = new Paragraph("RECIBIÓ\n\n\n\n", font);
            p.Alignment = Element.ALIGN_CENTER;

            c.AddElement(p);

            c.AddElement(new LineSeparator());

            p = new Paragraph("Nombre\n\n\n\n", font);
            p.Alignment = Element.ALIGN_CENTER;

            c.AddElement(p);

            c.AddElement(new LineSeparator());
            p = new Paragraph("Firma", font);
            p.Alignment = Element.ALIGN_CENTER;
            
            c.AddElement(p);

            c.Border = iTextSharp.text.Rectangle.NO_BORDER;
            c.VerticalAlignment = Element.ALIGN_TOP;
            c.HorizontalAlignment = Element.ALIGN_CENTER;
            //c.PaddingTop = paddingTop;
            c.PaddingLeft = paddingFirmas;
            c.PaddingRight = paddingFirmas;

            firmas1.AddCell(c);
            footer.AddCell(firmas1);

            return footer;
        }


        private PdfPTable getDesgloceImpuestos()
        {
            PdfPTable table                       = new PdfPTable(1);
            table.DefaultCell.Border              = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_LEFT;
            float[] widths                        = { 60, 5, 25 };
            PdfPCell cell                         = new PdfPCell();
            cell.Border                           = Rectangle.NO_BORDER;

            foreach (ResumenCorte rC in formatoCC.lstResumenes)
            {
                if (rC.descripcionResumen == "Impuestos")
                {
                    cell.AddElement(createRenglonNormal(rC.nombreFormaPago, moneda(rC.total.ToString()), 100, widths));
                }

                /*switch (rC.descripcionResumen)
                {
                    case "Canceladas":
                        if (rC.nombreFormaPago.Equals("Artículos Cancelados"))
                        {
                            cell.AddElement(createRenglonNormal(rC.nombreFormaPago, rC.total.ToString(), 100, widths));
                        }
                        else
                        {
                            cell.AddElement(createRenglonNormal(rC.nombreFormaPago, rC.total.ToString("C"), 100, widths));
                        }
                        break;

                    case "Impuestos":
                        {
                            cell.AddElement(createRenglonNormal(rC.nombreFormaPago, rC.total.ToString("C"), 100, widths));
                        }
                        break;

                    default:
                        break;
                }*/
            }
            
            table.AddCell(cell);

            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;

            table.AddCell(new Paragraph("", font));
            table.AddCell(new Paragraph("Se realizó el corte satisfactoriamente".ToUpper(), font));
            table.AddCell(new Paragraph("", font));

            table.DefaultCell.HorizontalAlignment = Element.ALIGN_LEFT;
            PdfPCell cel                          = new PdfPCell();
            cel.Border                            = Rectangle.NO_BORDER;

            foreach (ResumenCorte rC in formatoCC.lstResumenes)
            {
                if (rC.descripcionResumen == "Ventas Eliminadas")
                {
                    cel.AddElement(createRenglonNormal(rC.nombreFormaPago, moneda(rC.total.ToString()), 100, widths));
                }
            }

            table.AddCell(cel);
            table.AddCell(new Paragraph("", font));

            return table;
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

        private string moneda(string numero)
        {
            CultureInfo culture = CultureInfo.CreateSpecificCulture("en-US");
            culture.NumberFormat.CurrencyNegativePattern = 1;
            return String.Format(culture, "{0:C}", Decimal.Parse(numero));
        }
    }
}