using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Linq;
using Core.Modelos;
using Core.Extensiones;
using Core.Interfaces.Configuraciones;
using Repositorio.Configuraciones;
using System.Globalization;

namespace GeneradorFormatos.MovimientosAlmacen
{
    public class PlantillaVentaTest
    {
        bool tipoAncho = false;
        Font font;
        Font fontNegrita;
        FormatoVenta venta;
        DateTime fecha;
        IVariablesConfiguracion iVariables;
        String pieTicket;
        String title;
        String razonSocial;
        String direccion;
        String cp;
        String telefeno;
        String rfc;
        String urlImage;
        String urlGana;
        Decimal total;
        Decimal totalAhorro;
        string[] frases;


        Font font6;
        Font font6N;
        Font font5;
        Font font5N;
        Font font7;
        Font fontDesc;
        Font font7N;
        Font font10;
        Font font10N;

        Font font20N;
        Font font9;
        Font font9N;

        Font Total;



        List<String> frasesList;

        bool entroAhorro = false;
        List<FormatoVentaDetalle> lstSuperSinNestle, lstMayoreoSinNestle, lstSuperNestle, lstMayoreoNestle;

        public PlantillaVentaTest(FormatoVenta venta, Font font)
        {

            BaseFont customfont = BaseFont.CreateFont("C:/Ejecutable/calibri.ttf", BaseFont.CP1252, BaseFont.EMBEDDED);

            font5 = new Font(customfont, 6, Font.NORMAL);
            font5N = new Font(customfont, 6, Font.BOLD);

            font6 = new Font(customfont, 8, Font.NORMAL);
            font6N = new Font(customfont, 8, Font.BOLD);


            Total = new Font(customfont, 8f, Font.BOLD);


            //font5 = FontFactory.GetFont(BaseFont., 5, BaseColor.BLACK);
            //font5N = FontFactory.GetFont("Calibri", 5, Font.BOLD, BaseColor.BLACK);

            //font6 = FontFactory.GetFont("Calibri", 6, BaseColor.BLACK);
            //font6N = FontFactory.GetFont("Calibri", 6, Font.BOLD,BaseColor.BLACK);

            fontDesc = new Font(customfont, 9f, Font.NORMAL);

            font7 = new Font(customfont, 8.5f, Font.NORMAL);
            font7N = new Font(customfont, 8f, Font.BOLD);

            font10 = new Font(customfont, 11, Font.NORMAL);
            font10N = new Font(customfont, 11, Font.BOLD);

            //font56 = FontFactory.GetFont("Calibri", 56, Font.BOLD, BaseColor.BLACK);

            font9 = new Font(customfont, 10, Font.NORMAL);
            font9N = new Font(customfont, 10, Font.BOLD);

            //font20 = new Font(customfont, 20, Font.NORMAL);
            font20N = new Font(customfont, 30, Font.BOLD);



            //font6  = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily., 9, iTextSharp.text.Font.NORMAL);


            this.font = font;
            this.venta = venta;
            this.iVariables = new DAOVariableConfiguracion();

            esImpresoraTicketGrande();
            // Result<int> res = iVenta.guardarCotizacion(cotizacion, lstCotizacionDetalle);
            //cargarInformacionBasica();
            cargarLogo();
            variablePieTicket();

            if (venta.fecha != null)
            {
                fecha = venta.fecha;
            }
            else
            {
                fecha = DateTime.Now;

            }

            frasesList = new List<string>();



            frasesList.Add("¡No dejes pasar esta oportunidad única!");
            frasesList.Add("¡Aprovecha esta oferta limitada!");
            frasesList.Add("¡Últimos días para obtener este beneficio!");
            frasesList.Add("¡Actúa ahora y ahorra más!");
            frasesList.Add("¡Esta oferta no durará para siempre!");
            frasesList.Add("¡Solo por tiempo limitado!");
            frasesList.Add("¡No te pierdas esta increíble oferta!");
            frasesList.Add("¡Haz tu compra antes de que se acabe!");
            frasesList.Add("¡Aprovecha ahora antes de que sea tarde!");
            frasesList.Add("¡Descuento especial por tiempo limitado!");
            frasesList.Add("¡Compra ahora y obtén más valor!");
            frasesList.Add("¡Oferta exclusiva, no la dejes escapar!");
            frasesList.Add("¡Beneficio disponible solo por pocos días!");
            frasesList.Add("¡No esperes más, el tiempo corre!");
            frasesList.Add("¡Hazte con esta oferta antes de que se agote!");
            frasesList.Add("¡Última oportunidad para aprovechar esta promoción!");
            frasesList.Add("¡Oferta única, aprovecha antes de que termine!");
            frasesList.Add("¡Actúa rápido y obtén esta oferta especial!");
            frasesList.Add("¡No te quedes sin este beneficio exclusivo!");
            frasesList.Add("¡Promoción válida hasta agotar existencias!");
            frasesList.Add("¡Oferta limitada, no la dejes pasar!");
            frasesList.Add("¡Descuento válido solo por pocos días!");
            frasesList.Add("¡Aprovecha esta oferta ahora!");
            frasesList.Add("¡Oferta especial, solo por tiempo limitado!");
            frasesList.Add("¡No pierdas esta oportunidad de ahorro!");
            frasesList.Add("¡Aprovecha esta oferta antes de que se termine!");
            frasesList.Add("¡Últimos días para esta promoción especial!");
            frasesList.Add("¡Oferta irrepetible, no la dejes pasar!");
            frasesList.Add("¡Compra ahora y maximiza tu ahorro!");
            frasesList.Add("¡Descuento especial por tiempo limitado!");
            frasesList.Add("¡Haz tu compra y obtén más por menos!");
            frasesList.Add("¡Aprovecha esta promoción exclusiva!");
            frasesList.Add("¡No esperes más, oferta por tiempo limitado!");
            frasesList.Add("¡Actúa ya y disfruta de este beneficio!");
            frasesList.Add("¡Últimos días para aprovechar esta oferta!");
            frasesList.Add("¡Descuento disponible solo por pocos días!");
            frasesList.Add("¡Oferta limitada, no te la pierdas!");
            frasesList.Add("¡Haz tu compra y aprovecha este descuento!");
            frasesList.Add("¡Descuento exclusivo, solo por tiempo limitado!");
            frasesList.Add("¡No pierdas esta oportunidad única!");
            frasesList.Add("¡Promoción válida hasta fin de existencias!");
            frasesList.Add("¡Compra ahora y ahorra más!");
            frasesList.Add("¡Oferta especial por tiempo limitado!");
            frasesList.Add("¡Aprovecha antes de que sea tarde!");
        }

        private void cargarLogo()
        {
            Result<VariableConfiguracion> res = null;

            res = iVariables.obtenerVariableSN(Sesion.usuario.idSucursal, "LOGO_GANA");



            if (res.isSuccess())
            {
                urlGana = res.getResult().valor;
            }
            else
            {
                urlGana = "C:/Ejecutable/oferta5.png";
            }

            urlImage = "C:/Ejecutable/Logo_ticket.png";
        }

        /*private void cargarInformacionBasica()
        {
            Result<VariableConfiguracion> res = iVariables.obtenerVariableSN(Sesion.usuario.idSucursal, "TITULO_TICKET");

            if (res.isSuccess())
            {
                title = res.getResult().valor;
            }
            else
            {
                title = "ABARROTES CASA VARGAS S.A. DE C.V.";
            }
        }*/

        private void esImpresoraTicketGrande()
        {
            Result<VariableConfiguracion> res = iVariables.obtenerVariable(Sesion.usuario.idSucursal, Sesion.usuario.idCaja, "IMPRESORA_TICKET_GRANDE");

            if (res.isSuccess())
            {
                tipoAncho = Convert.ToBoolean(res.getResult().valor);
            }
        }

        private void variablePieTicket()
        {
            Result<VariableConfiguracion> res = iVariables.obtenerVariableSN(Sesion.usuario.idSucursal, "PIE_TICKET");

            if (res.isSuccess())
            {
                pieTicket = res.getResult().valor;
            }
            else
            {
                pieTicket = "";
            }
        }

        public IElement getPlantilla()
        {
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_LEFT;
            table.HorizontalAlignment = Element.ALIGN_LEFT;
            table.DefaultCell.PaddingTop = 0;
            table.DefaultCell.Padding = 0;
            table.DefaultCell.PaddingLeft = 2;
            table.WidthPercentage = tipoAncho ? 48 : 33;

            if (venta.mayoreo != null && venta.mayoreo.Count > 0)
            {
                table.AddCell(getHeaderMayoreo());
            }


            table.AddCell(getHeaderGeneral()); //ya PURA IMAGEN
            table.AddCell(getHeaderSucursal());//ya
            table.AddCell(getInfoVenta());//ya


            //if ((venta.concursoActivoNestle && venta.intentos > 0))
            //{
            //    obtenerListas();
            //    venta.super = lstSuperSinNestle;
            //    venta.mayoreo = lstMayoreoSinNestle;





            //    if ((venta.super != null && venta.super.Count > 0) || (lstSuperNestle != null && lstSuperNestle.Count > 0))
            //    {

            //        getArticulosNestle(Sesion.usuario.idTipoCaja == 6 || Sesion.usuario.idTipoCaja == 7 ? "SUPER" : "SUPER", venta.super, false, table, lstSuperNestle);
            //    }

            //    if ((venta.mayoreo != null && venta.mayoreo.Count > 0) || (lstMayoreoNestle != null && lstMayoreoNestle.Count > 0))
            //    {
            //        getArticulosNestle(Sesion.usuario.idTipoCaja == 6 || Sesion.usuario.idTipoCaja == 7 ? "MAYOREO" : "MAYOREO", venta.mayoreo, true, table, lstMayoreoNestle);
            //    }

            //}
            //else
            //{
            if (venta.super != null && venta.super.Count > 0)
            {

                // getArticulos(Sesion.usuario.idTipoCaja == 6 || Sesion.usuario.idTipoCaja == 7 ? "SUPER" : "SUPER", venta.super, false, table);
                getArticulosNuevo(Sesion.usuario.idTipoCaja == 6 || Sesion.usuario.idTipoCaja == 7 ? "SUPER" : "SUPER", venta.super, false, table);
            }

            if (venta.mayoreo != null && venta.mayoreo.Count > 0)
            {
                //getArticulos(Sesion.usuario.idTipoCaja == 6 || Sesion.usuario.idTipoCaja == 7 ? "MAYOREO" : "MAYOREO", venta.mayoreo, true, table);
                getArticulosNuevo(Sesion.usuario.idTipoCaja == 6 || Sesion.usuario.idTipoCaja == 7 ? "MAYOREO" : "MAYOREO", venta.mayoreo, true, table);
            }

            //}

            if (venta.combos != null && venta.combos.Count > 0)
            {

                getArticulosCombo("COMBOS", venta.combos, false, table);
            }

            if (venta.promociones != null && venta.promociones.Count > 0)
            {
                getArticulosPromociones(table);
            }








            table.AddCell(getTotales());//ya

            if (totalAhorro > 0)
            {
                if (venta.ahorroGana > 0)
                {
                    table.AddCell(getAhorroGana());//ya
                    entroAhorro = true;
                }
                else
                {
                    table.AddCell(getAhorro());//ya
                    entroAhorro = true;
                }


            }
            else if (venta.ahorroGana > 0)
            {
                table.AddCell(getAhorroGana());
                entroAhorro = true;
            }

            if(venta.monedero > 0m)
            {
                table.AddCell(getMonedero());
            }

            if ((venta.almacenados != null && venta.almacenados.Count > 0) || (venta.promoDefault != null && venta.promoDefault.Count > 0))
            {


                int cont = (from a in venta.almacenados
                            where a.cantidadRestante > 0
                            select a).Count();

                cont += (from a in venta.promoDefault
                         where a.cantidadPromo > 0
                         select a).Count();

                if (cont > 0)
                {
                    if (venta.idClienteCRM > 0)
                    {
                        table.AddCell(getAlmacenados());//ya
                    }
                    else
                    {
                        table.AddCell(getAlmacenadosSinCliente()); //ya
                    }

                }
            }


            if (venta.concursoActivo)
            {
                if (venta.totalConcurso < 0 && venta.intentos < 0)
                {
                    table.AddCell(getConcursoSinIntentos());
                }
                else
                {
                    table.AddCell(getConcurso());
                }
                // aniversario
                //ya
                //if (venta.intentos > 0)
                // table.AddCell(getConcursoMes());
            }



            //if (venta.concursoActivoNestle && !venta.concursoActivo)
            //{
            //    table.AddCell(getConcursoNestle());
            //}

            table.AddCell(getFooter()); //ya

            //if (!pieTicket.Equals(""))
            //{
            //    table.AddCell(getPieTicket());
            //}




            iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(urlImage);
            imagen.BorderWidth = 0;
            imagen.Alignment = Element.ALIGN_CENTER;
            float percentage = 0.0f;
            percentage = imagen.Width;

            if (urlImage.Contains("mascota"))
            {
                imagen.ScaleAbsolute(110f, 110f);
            }
            else
            {
                imagen.ScaleAbsolute(160f, 160f);
            }


            PdfPCell cell = new PdfPCell();
            cell.Border = Rectangle.NO_BORDER;
            cell.Padding = 0;

            cell.AddElement(imagen);



            return table;
        }

        private void obtenerListas()
        {
            lstSuperSinNestle = (from art in venta.super
                                 where !(from o in venta.participantes
                                         select o)
                 .Contains(art.idArticulo)
                                 select art).ToList();

            lstSuperNestle = (from art in venta.super
                              where (from o in venta.participantes
                                     select o)
              .Contains(art.idArticulo)
                              select art).ToList();


            lstMayoreoSinNestle = (from art in venta.mayoreo
                                   where !(from o in venta.participantes
                                           select o)
                   .Contains(art.idArticulo)
                                   select art).ToList();

            lstMayoreoNestle = (from art in venta.mayoreo
                                where (from o in venta.participantes
                                       select o)
                .Contains(art.idArticulo)
                                select art).ToList();
        }

        private PdfPTable getConcursoNestle()
        {
            Result<VariableConfiguracion> res = null;
            string mensaje = "";
            if (venta.intentos > 0)
            {
                res = iVariables.obtenerVariableSN(Sesion.usuario.idSucursal, "LEYENDA_GANADOR");
            }
            else
            {
                res = iVariables.obtenerVariableSN(Sesion.usuario.idSucursal, "LEYENDA_INVITACION");
            }

            if (res.isSuccess())
            {
                mensaje = res.getResult().valor;

                if (venta.intentos > 1)
                {
                    mensaje = mensaje.Replace("@premio", "Dos preboletos");
                }
                else if (venta.intentos == 1)
                {
                    mensaje = mensaje.Replace("@premio", "Un preboleto");
                }
            }
            String pie = "";


            res = null;
            //string mensaje = "";
            //if (venta.intentos > 0)
            //{
            res = iVariables.obtenerVariableSN(Sesion.usuario.idSucursal, "LEYENDA_BASES");
            //}
            if (res.isSuccess())
            {
                pie = res.getResult().valor;
            }


            bool envioRegistro = false;
            string textoRegistro = "";

            Font titleFont = new Font(font.Family, 4.0f + 2f, font.Style);

            // string region = "REGION: "+venta.region;
            //string agradecimiento = "38 ANIVERSARIO CASA VARGAS";
            //string agradecimiento2 = "EL PODER DE LA LUZ";


            //if (venta.registroTicket)
            //{
            //    textoRegistro = "DEBERÁS REGISTRAR ESTE TICKET EN https://abarrotescasavargas.mx/38aniversario/";
            //}
            //else
            //{
            //    textoRegistro = "DEBERÁS REGISTRAR ESTE TICKET EN https://abarrotescasavargas.mx/38aniversario/ PASADAS 24 HORAS DESPUES DE LA FECHA DE COMPRA DE ESTE TICKET";
            //}

            string textoOp = ""; //venta.intentos > 1 ? "OPORTUNIDADES" : "OPORTUNIDAD";
            Font titleFont1 = new Font(font.Family, 8.0f + 2f, font.Style);
            String asteriscos = "* * * * * * * * * * * * * * * * * * * * * * * * * * * * * ";
            //String pie = "";
            //if (venta.intentos > 0)
            //    pie = "PARA OBTENER: '" + venta.intentos + "' BOLETO(S) ELECTRONICO(S).";
            //else
            //    pie = "PARA OBTENER UN SALDO ACUMULABLE DE: $" + venta.totalConcurso + "";




            //string leyenda = "ESTE TICKET POR SI MISMO NO ES UN BOLETO DE PARTICIPACIÓN, PARA PARTICIPAR DEBERÁS REGISTRARLO EN EL SITIO WEB.";
            //string leyenda2 = "CUALQUIER TICKET REGISTRADO EN EL SITIO WEB  QUE SEA CANCELADO QUEDARÁ AUTOMATICAMENTE DESCALIFICADO.";
            //string leyenda3 = "EL TICKET DE COMPRA ES UNO DE LOS REQUISITOS INDISPENSABLES PARA REALIZAR CUALQUIER ACLARACIÓN AL ORGANIZADOR Y/O PARA RECLAMAR LA ENTREGA DE UN INCENTIVO , CONSERVELO.";
            //string leyenda4 = "VIGENCIA HASTA EL 31/OCT/2023 A LAS 23:59:59 HRS";
            //string leyenda5 = "REGISTRATE CON ANTICIPACIÓN";

            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.DefaultCell.PaddingTop = 2;


            if (!entroAhorro) table.AddCell(new Paragraph(asteriscos, titleFont1));
            // table.AddCell(new Paragraph(region, font));
            //table.AddCell(new Paragraph(agradecimiento, font));
            //table.AddCell(new Paragraph(agradecimiento2, font));
            table.AddCell(new Paragraph(mensaje, font));
            table.AddCell(new Paragraph(pie, font));
            //table.AddCell(new Paragraph(leyenda, font));
            //table.AddCell(new Paragraph(leyenda2, font));
            //table.AddCell(new Paragraph(leyenda3, font));
            //table.AddCell(new Paragraph(leyenda4, font));
            //table.AddCell(new Paragraph(leyenda5, font));
            table.AddCell(new Paragraph(asteriscos, titleFont1));

            return table;
        }

        private PdfPTable getHeaderMayoreo()
        {
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.DefaultCell.PaddingTop = 0;
            table.DefaultCell.Padding = 0;
            Font titleFont = new Font(font.Family, 8.0f + 2f, font.Style);

            if (this.venta.esReimpresion)
            {
                table.AddCell(new Paragraph("\n", font));
                table.AddCell(new Paragraph("\n", font));
                table.AddCell(new Paragraph("FOLIO (REIMPRESION): " + venta.folioVenta, titleFont));
                table.AddCell(new Paragraph("\n", font));
                table.AddCell(new Paragraph("\n", font));
                String asteriscos = "* * * * * * * * * * * * * * * * * * * * * * * * * * * * * ";
                table.AddCell(new Paragraph(asteriscos, titleFont));
            }
            else
            {
                table.AddCell(new Paragraph("\n", font));
                table.AddCell(new Paragraph("\n", font));
                table.AddCell(new Paragraph("FOLIO: " + venta.folioVenta, titleFont));
                table.AddCell(new Paragraph("\n", font));
                table.AddCell(new Paragraph("\n", font));
                String asteriscos = "* * * * * * * * * * * * * * * * * * * * * * * * * * * * * ";
                table.AddCell(new Paragraph(asteriscos, titleFont));
            }

            PdfPCell cell = new PdfPCell();
            cell.Border = Rectangle.NO_BORDER;
            cell.Padding = 0;

            table.AddCell(cell);

            return table;
        }

        private PdfPTable getHeaderGeneral()
        {
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.DefaultCell.PaddingTop = 0;
            table.DefaultCell.Padding = 0;
            Font titleFont = new Font(font.Family, 8.0f + 2f, font.Style);

            if (this.venta.esReimpresion)
            {
                table.AddCell(new Paragraph("REIMPRESION\n", titleFont));
            }

            table.AddCell(new Paragraph("\n", font));

            // Se agrega la imagen
            iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(urlImage);
            imagen.BorderWidth = 0;
            imagen.Alignment = Element.ALIGN_CENTER;
            float percentage = 0.0f;
            percentage = imagen.Width;

            if (urlImage.Contains("mascota"))
            {
                imagen.ScaleAbsolute(110f, 110f);
            }
            else
            {
                imagen.ScaleAbsolute(160f, 160f);
            }


            PdfPCell cell = new PdfPCell();
            cell.Border = Rectangle.NO_BORDER;
            cell.Padding = 0;

            cell.AddElement(imagen);
            table.AddCell(cell);

            return table;






        }

        private PdfPTable getHeaderSucursal()
        {
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.DefaultCell.PaddingTop = 0;
            table.DefaultCell.Padding = 0;

            //table.AddCell(new Paragraph("ABARROTES CASA VARGAS", font));
            table.AddCell(new Paragraph("ABARROTES CASA VARGAS S.A. de C.V. C.P. 07300 RFC:ACV850817FR6", font6N));
            //table.AddCell(new Paragraph("INSURGENTES NORTE 1894 INT. 702", font));
            //table.AddCell(new Paragraph("LINDAVISTA NORTE, DEL. GAM, CDMX", font));
            //table.AddCell(new Paragraph("C.P. 07300 RFC: ACV850817FR6", font));
            table.AddCell(new Paragraph("SUCURSAL " + venta.sucursal + " " + venta.direccionSucursal + " C.P. " + venta.cpSucursal + ", TEL: " + venta.telefonoSucursal, font6));
            //table.AddCell(new Paragraph(venta.direccionSucursal, font));
            //table.AddCell(new Paragraph("C.P. " + venta.cpSucursal + ", TEL: " + venta.telefonoSucursal, font));

            return table;
        }

        private PdfPTable getInfoVenta()
        {
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_LEFT;
            table.DefaultCell.PaddingTop = 0;
            table.DefaultCell.Padding = 0;
            float[] widths = { 35, 5, 60 };
            PdfPCell cell = new PdfPCell();
            cell.Border = Rectangle.NO_BORDER;
            cell.Padding = 0;

            //cell.AddElement(new Paragraph("" + fecha.fechaEnTexto(), font));
            //cell.AddElement(createRenglonNormal("Nota de Venta", venta.folioVenta, 100, widths));
            //cell.AddElement(createRenglonNormal("Cajero", venta.cajero, 100, widths));
            //cell.AddElement(createRenglonNormal("Fecha", fecha.ToString("dd-MM-yyyy"), 100, widths));
            //cell.AddElement(createRenglonNormal("Hora", fecha.ToString("HH:mm:ss"), 100, widths));
            //table.AddCell(cell);

            PdfPTable header = new PdfPTable(2);
            header.DefaultCell.Border = Rectangle.NO_BORDER;
            cell = new PdfPCell();
            cell.Padding = 1;
            cell.Border = Rectangle.NO_BORDER;
            Paragraph p = new Paragraph("Nota Venta: " + venta.folioVenta, font6N);
            p.Alignment = Element.ALIGN_LEFT;

            cell.AddElement(p);

            cell.Border = Rectangle.NO_BORDER;

            header.AddCell(cell);

            cell = new PdfPCell();
            cell.Padding = 1;
            p = new Paragraph("Fecha: " + fecha.ToString("dd-MM-yyyy") + " " + fecha.ToString("HH:mm:ss"), font6);
            p.Alignment = Element.ALIGN_RIGHT;

            cell.AddElement(p);

            cell.Border = Rectangle.NO_BORDER;

            header.AddCell(cell);
            table.AddCell(header);
            /////////////////////////////////////////////////////

            header = new PdfPTable(1);
            header.DefaultCell.Border = Rectangle.NO_BORDER;
            cell = new PdfPCell();
            cell.Padding = 1;
            p = new Paragraph("Cajero: " + venta.cajero, font6);
            p.Alignment = Element.ALIGN_LEFT;

            cell.AddElement(p);

            cell.Border = Rectangle.NO_BORDER;

            header.AddCell(cell);

            table.AddCell(header);

            return table;
        }

        private PdfPTable getArticulos(String tipo, List<FormatoVentaDetalle> ventas, bool esMayoreo, PdfPTable table)
        {
            String asteriscos = esMayoreo ? "* * * * * * * * * *" : "* * * * * * * * * * * *";
            Font seccionFont = new Font(font.Family, font.Size + 1f, font.Style);
            PdfPCell cell = new PdfPCell();
            Paragraph p = new Paragraph(asteriscos + " " + tipo + " " + asteriscos, font6);
            p.Alignment = Element.ALIGN_CENTER;
            cell.Padding = 0;
            table.DefaultCell.PaddingTop = 0;
            table.DefaultCell.Padding = 0;

            cell.AddElement(p);

            cell.Border = Rectangle.NO_BORDER;

            table.AddCell(cell);

            PdfPTable header = new PdfPTable(2);
            header.DefaultCell.Border = Rectangle.BOTTOM_BORDER;
            cell = new PdfPCell();
            cell.Padding = 1;
            p = new Paragraph("DESCRIPCIÓN", font);

            cell.AddElement(p);

            cell.Border = Rectangle.BOTTOM_BORDER;

            header.AddCell(cell);

            cell = new PdfPCell();
            cell.Padding = 1;
            p = new Paragraph("IMPORTE", font);
            p.Alignment = Element.ALIGN_RIGHT;

            cell.AddElement(p);

            cell.Border = Rectangle.BOTTOM_BORDER;

            header.AddCell(cell);
            table.AddCell(header);

            List<string> list = new List<string>();

            list = (from lin in ventas
                    select lin.Linea).Distinct().ToList();

            //list = (from lin in venta.mayoreo
            //        select lin.Linea).Distinct().ToList();

            foreach (string s in list.OrderBy(x => x))
            {

                Font titleFont = new Font(font.Family, 8.0f, iTextSharp.text.Font.BOLD);
                table.AddCell(new Paragraph(s, titleFont));



                if (esMayoreo)
                {
                    ventas = ventas.OrderBy(venta => venta.almacen).ToList();
                }

                String almacen = "";
                float[] widths = { 30, 5, 65 };

                List<FormatoVentaDetalle> VentaAux = new List<FormatoVentaDetalle>();
                VentaAux = (from lin in ventas
                            where lin.Linea == s
                            select lin).ToList();
                foreach (var item in VentaAux)
                {
                    if (esMayoreo)
                    {
                        if (almacen != item.almacen)
                        {
                            if (item.almacen != null)
                            {
                                p = new Paragraph("> Almacen: " + (item.almacen != null ? item.almacen : ""), font);
                                p.Alignment = Element.ALIGN_LEFT;

                                table.AddCell(p);
                            }

                            almacen = item.almacen;
                        }
                    }

                    PdfPCell temp = new PdfPCell();
                    temp.Padding = 0;
                    p.Alignment = Element.ALIGN_LEFT;

                    if (item.clave.Substring(0, 3) != "TEL")
                    {
                        table.AddCell(new Paragraph(item.clave + "   P.Sug. $ " + item.precioSugerido.ToString("N") + " " + item.unidad, font));
                    }
                    else
                    {
                        table.AddCell(new Paragraph(item.clave, font));
                    }

                    table.AddCell(new Paragraph(item.descripcion, font));

                    /*if (item.clave.Substring(0, 3) != "TEL")
                    {
                        table.AddCell(createRenglonNormal("P.Sug.", "$ " + item.precioSugerido.ToString("N") + " " + item.unidad, 10, widths));
                    }*/

                    if (item.precio_original != item.precio)
                    {

                        //p = new Paragraph("Precio Real: $ " + item.precio_original.ToString("N") + " x " + item.piezas.ToString("N") + " " + item.unidad + " = $ " + (item.piezas * item.precio_original).ToString("N"), font);
                        //p.Alignment = Element.ALIGN_RIGHT;
                        //cell = new PdfPCell();
                        //cell.Padding = 0;

                        //cell.AddElement(p);

                        //cell.Border = Rectangle.NO_BORDER;

                        //table.AddCell(cell);


                        //Font titleFont = new Font(font.Family, 9.0f, Font.BOLD, BaseColor.BLACK);
                        /*
                        p = new Paragraph("Descuento $ " + item.precio.ToString("N") + " x " + item.piezas.ToString("N") + " " + item.unidad + " = $ " + (item.piezas * item.precio).ToString("N"), titleFont);
                        p.Alignment = Element.ALIGN_RIGHT;
                        cell = new PdfPCell();
                        cell.Padding = 0;

                        cell.AddElement(p);

                        cell.Border = Rectangle.NO_BORDER;

                        table.AddCell(cell);
                        */
                        decimal ahorro = (item.piezas * item.precio_original) - (item.piezas * item.precio);

                        totalAhorro += ahorro;
                        //p = new Paragraph("Ahorro $ -" + ahorro.ToString("N"), titleFont);
                        //p.Alignment = Element.ALIGN_RIGHT;
                        //cell = new PdfPCell();
                        //cell.Padding = 0;

                        //cell.AddElement(p);

                        //cell.Border = Rectangle.NO_BORDER;

                        //table.AddCell(cell);
                        p = new Paragraph("$ " + item.precio.ToString("N") + " x " + item.piezas.ToString("N") + " " + item.unidad + " = $ " + (item.piezas * item.precio).ToString("N"), font);
                        p.Alignment = Element.ALIGN_RIGHT;
                        cell = new PdfPCell();
                        cell.Padding = 0;

                        cell.AddElement(p);

                        cell.Border = Rectangle.NO_BORDER;

                        table.AddCell(cell);
                    }
                    else
                    {

                        p = new Paragraph("$ " + item.precio.ToString("N") + " x " + item.piezas.ToString("N") + " " + item.unidad + " = $ " + (item.piezas * item.precio).ToString("N"), font);
                        p.Alignment = Element.ALIGN_RIGHT;
                        cell = new PdfPCell();
                        cell.Padding = 0;

                        cell.AddElement(p);

                        cell.Border = Rectangle.NO_BORDER;

                        table.AddCell(cell);
                    }
                    total += (item.piezas * item.precio);


                }

            }

            return table;
        }


        private PdfPTable getArticulosNuevo(String tipo, List<FormatoVentaDetalle> ventas, bool esMayoreo, PdfPTable table)
        {
            String asteriscos = esMayoreo ? "* * * * * * * * * *" : "* * * * * * * * * * * *";
            Font seccionFont = new Font(font.Family, font.Size + 1f, font.Style);
            PdfPCell cell = new PdfPCell();
            Paragraph p = new Paragraph(asteriscos + " " + tipo + " " + asteriscos, font6);
            p.Alignment = Element.ALIGN_CENTER;
            cell.Padding = 0;
            table.DefaultCell.PaddingTop = 0;
            table.DefaultCell.Padding = 0;

            cell.AddElement(p);

            cell.Border = Rectangle.NO_BORDER;

            table.AddCell(cell);



            #region EncabezadoTablaArticulos

            PdfPTable Header = new PdfPTable(4);
            Header.WidthPercentage = 100;

            float[] columnWidths = new float[] { .9f, 2.3f, .8f, 1f };
            Header.SetWidths(columnWidths);

            cell = new PdfPCell();
            p = new Paragraph("CANT", font6N);
            cell.Padding = 0;
            cell.Border = Rectangle.NO_BORDER;
            cell.AddElement(p);
            Header.AddCell(cell);

            cell = new PdfPCell();
            p = new Paragraph("DESCRIPCION", font6N);
            cell.Padding = 0;
            cell.Border = Rectangle.NO_BORDER;
            cell.AddElement(p);
            Header.AddCell(cell);

            cell = new PdfPCell();
            p = new Paragraph("PRECIO", font6N);
            cell.Padding = 0;
            cell.Border = Rectangle.NO_BORDER;
            cell.AddElement(p);
            Header.AddCell(cell);

            //cell = new PdfPCell();
            //p = new Paragraph("DESCUENTO", font6N);
            //cell.AddElement(p);
            //cell.Padding = 0;
            //cell.Border = Rectangle.NO_BORDER;
            //Header.AddCell(cell);

            cell = new PdfPCell();
            p = new Paragraph("IMPORTE", font6N);
            cell.Padding = 0;
            cell.Border = Rectangle.NO_BORDER;
            cell.AddElement(p);
            Header.AddCell(cell);

            table.AddCell(Header);

            #endregion


            List<string> list = new List<string>();

            list = (from lin in ventas
                    select lin.Linea).Distinct().ToList();

            //list = (from lin in venta.mayoreo
            //        select lin.Linea).Distinct().ToList();

            foreach (string s in list.OrderBy(x => x))
            {

                //Font titleFont = new Font(font.Family, 8.0f, iTextSharp.text.Font.BOLD);
                table.AddCell(new Paragraph(s, font6N));

                Header = new PdfPTable(4);
                Header.SetWidths(columnWidths);

                if (esMayoreo)
                {
                    ventas = ventas.OrderBy(venta => venta.almacen).ToList();
                }

                String almacen = "";
                //float[] widths = { 30, 5, 65 };

                List<FormatoVentaDetalle> VentaAux = new List<FormatoVentaDetalle>();
                VentaAux = (from lin in ventas
                            where lin.Linea == s
                            select lin).ToList();



                // Datos de ejemplo
                //var datos = new (int cantidad, string familia, string claveArticulo, string descripcionArticulo, decimal precio, decimal descuento, decimal importe)[]
                //{
                //    (1, "Familia", "ClaveArticulo", "Descripcion Articulo", 122.98m, 0m, 122.98m),
                //    (1, "Familia", "ClaveArticulo", "Descripcion Articulo", 150.98m, 0m, 150.98m)
                //};





                foreach (var item in VentaAux)
                {


                    // Cantidad
                    PdfPCell cellCantidad = new PdfPCell(new Phrase(item.piezas.ToString("0.00") + " " + item.unidad, font7N));
                    cellCantidad.Border = Rectangle.NO_BORDER;
                    //cellCantidad.Rowspan = 2; // Span de 3 filas
                    cellCantidad.Padding = 0;
                    Header.AddCell(cellCantidad);

                    // Familia (Descripción)

                    if ((item.clave.Substring(0, 3) != "TEL") && (item.clave.Substring(0, 3) != "SX0"))
                    {
                        Chunk chunkClave = new Chunk(item.clave, font7N);
                        Chunk chunkDescripcion = new Chunk(" " + item.descripcion, fontDesc);

                        // Agregar los chunks a un Phrase
                        Phrase phrase = new Phrase();
                        phrase.Add(chunkClave);
                        phrase.Add(chunkDescripcion);

                        // Crear la celda con el Phrase
                        PdfPCell cellClave = new PdfPCell(phrase);


                        //PdfPCell cellClave = new PdfPCell(new Phrase(item.clave + " P.Sug. $ " + item.precioSugerido.ToString("N") + " " + item.unidad, font7));
                        //PdfPCell cellClave = new PdfPCell(new Phrase(item.clave + ""+ item.descripcion, font7));
                        cellClave.Border = Rectangle.NO_BORDER;
                        //cellClave.Rowspan = 1; // Span de 3 filas
                        cellClave.Padding = 0;
                        Header.AddCell(cellClave);
                    }
                    else
                    {
                        if ((item.clave.Substring(0, 3) == "TEL"))
                        {
                            PdfPCell cellClave = new PdfPCell(new Phrase("Tiempo Aire ", font7));
                            cellClave.Border = Rectangle.NO_BORDER;
                            //cellClave.Rowspan = 1; // Span de 3 filas
                            cellClave.Padding = 0;
                            Header.AddCell(cellClave);
                        }
                        else
                        {
                            PdfPCell cellClave = new PdfPCell(new Phrase(item.descripcion, font7));
                            cellClave.Border = Rectangle.NO_BORDER;
                            //cellClave.Rowspan = 1; // Span de 3 filas
                            cellClave.Padding = 0;
                            Header.AddCell(cellClave);
                        }
                    }
                    //PdfPCell cellFamilia = new PdfPCell(new Phrase(s, font7));
                    //cellFamilia.Border = Rectangle.NO_BORDER;
                    //cellFamilia.Rowspan = 1; // Span de 3 filas
                    //cellFamilia.Padding = 0;
                    //Header.AddCell(cellFamilia);
                    //Header.AddCell(s);

                    // Precio
                    PdfPCell cellPrecio = new PdfPCell(new Phrase($"${item.precio.ToString("N")}", font7N));
                    cellPrecio.Border = Rectangle.NO_BORDER;
                    //cellPrecio.Rowspan = 2; // Span de 3 filas
                    cellPrecio.Padding = 0;
                    Header.AddCell(cellPrecio);

                    //// Descuento
                    //PdfPCell cellDescuento = new PdfPCell(new Phrase($"${0}",font7));
                    //cellDescuento.Border = Rectangle.NO_BORDER;
                    //cellDescuento.Rowspan = 3; // Span de 3 filas
                    //cellDescuento.Padding = 0;
                    //Header.AddCell(cellDescuento);

                    // Importe
                    PdfPCell cellImporte = new PdfPCell(new Phrase($"${(item.piezas * item.precio).ToString("N")}", font7N));
                    cellImporte.Border = Rectangle.NO_BORDER;
                    //cellImporte.Rowspan = 2; // Span de 3 filas
                    cellImporte.Padding = 0;
                    Header.AddCell(cellImporte);

                    // ClaveArticulo (Descripción)

                    //Header.AddCell(item.clave);

                    // Descripción Artículo (Descripción)
                    //PdfPCell cellDescripcion = new PdfPCell(new Phrase(item.descripcion, font7));
                    //cellDescripcion.Border = Rectangle.NO_BORDER;
                    //cellDescripcion.Rowspan = 1; // Span de 3 filas
                    //cellDescripcion.Padding = 0;
                    //Header.AddCell(cellDescripcion);
                    //Header.AddCell(item.descripcion);



                    //PdfPCell temp = new PdfPCell();
                    //temp.Padding = 0;
                    //p.Alignment = Element.ALIGN_LEFT;

                    //if (item.clave.Substring(0, 3) != "TEL")
                    //{
                    //    table.AddCell(new Paragraph(item.clave + "   P.Sug. $ " + item.precioSugerido.ToString("N") + " " + item.unidad, font));
                    //}
                    //else
                    //{
                    //    table.AddCell(new Paragraph(item.clave, font));
                    //}

                    //table.AddCell(new Paragraph(item.descripcion, font));


                    if (item.precio_original != item.precio)
                    {

                        decimal ahorro = (item.piezas * item.precio_original) - (item.piezas * item.precio);
                        totalAhorro += ahorro;
                        //p = new paragraph("$ " + item.precio.tostring("n") + " x " + item.piezas.tostring("n") + " " + item.unidad + " = $ " + (item.piezas * item.precio).tostring("n"), font);
                        //p.alignment = element.align_right;
                        //cell = new pdfpcell();
                        //cell.padding = 0;

                        //cell.addelement(p);

                        //cell.border = rectangle.no_border;

                        //table.addcell(cell);
                    }
                    //else
                    //{

                    //    p = new paragraph("$ " + item.precio.tostring("n") + " x " + item.piezas.tostring("n") + " " + item.unidad + " = $ " + (item.piezas * item.precio).tostring("n"), font);
                    //    p.alignment = element.align_right;
                    //    cell = new pdfpcell();
                    //    cell.padding = 0;

                    //    cell.addelement(p);

                    //    cell.border = rectangle.no_border;

                    //    table.addcell(cell);
                    //}
                    total += (item.piezas * item.precio);


                }
                table.AddCell(Header);

            }

            return table;
        }


        private PdfPTable getArticulosCombo(String tipo, List<FormatoVentaDetalle> ventas, bool esMayoreo, PdfPTable table)
        {
            String asteriscos = esMayoreo ? "* * * * * * * * *" : "* * * * * * * * * * ";
            Font seccionFont = new Font(font.Family, font.Size + 1f, font.Style);
            PdfPCell cell = new PdfPCell();
            Paragraph p = new Paragraph(asteriscos + " " + tipo + " " + asteriscos, seccionFont);
            p.Alignment = Element.ALIGN_CENTER;
            cell.Padding = 0;
            table.DefaultCell.PaddingTop = 0;
            table.DefaultCell.Padding = 0;

            cell.AddElement(p);

            cell.Border = Rectangle.NO_BORDER;

            table.AddCell(cell);

            PdfPTable header = new PdfPTable(2);
            header.DefaultCell.Border = Rectangle.BOTTOM_BORDER;
            //cell = new PdfPCell();
            //cell.Padding = 1;
            //p = new Paragraph("DESCRIPCIÓN", font);

            //cell.AddElement(p);

            //cell.Border = Rectangle.BOTTOM_BORDER;

            //header.AddCell(cell);

            //cell = new PdfPCell();
            //cell.Padding = 1;
            //p = new Paragraph("IMPORTE", font);
            //p.Alignment = Element.ALIGN_RIGHT;

            //cell.AddElement(p);

            cell.Border = Rectangle.BOTTOM_BORDER;

            header.AddCell(cell);
            table.AddCell(header);

            List<string> list = new List<string>();

            list = (from lin in ventas
                    select lin.claveCombo).Distinct().ToList();

            //list = (from lin in venta.mayoreo
            //        select lin.Linea).Distinct().ToList();

            Font titleFont = new Font(font.Family, 8.0f, iTextSharp.text.Font.BOLD);
            //table.AddCell(new Paragraph("COMBOS", titleFont));
            foreach (string s in list.OrderBy(x => x))
            {


                ////PdfPTable header2 = new PdfPTable(1);
                ////header2.DefaultCell.Border = Rectangle.NO_BORDER;
                //cell = new PdfPCell();
                //cell.Padding = 1;
                //p = new Paragraph(s, titleFont);

                //cell.AddElement(p);

                ////cell.Border = Rectangle.BOTTOM_BORDER;

                ////header2.AddCell(cell);
                //table.AddCell(cell);


                //table.AddCell(new Paragraph(s, titleFont));





                if (esMayoreo)
                {
                    ventas = ventas.OrderBy(venta => venta.almacen).ToList();
                }

                String almacen = "";
                float[] widths = { 30, 5, 65 };

                List<FormatoVentaDetalle> VentaAux = new List<FormatoVentaDetalle>();
                VentaAux = (from lin in ventas
                            where lin.claveCombo == s
                            select lin).ToList();
                int contador = 0;
                foreach (var item in VentaAux)
                {
                    if (contador == 0)
                    {
                        table.AddCell(new Paragraph(item.claveCombo, titleFont));
                        table.AddCell(new Paragraph(item.descCombo, titleFont));
                        table.AddCell(new Paragraph("$ " + item.precioCombo.ToString("N") + " x " + item.cantidadCombos.ToString("N") + " " + "PZ" + " = $ " + (item.cantidadCombos * item.precioCombo).ToString("N"), font));
                        contador++;
                    }

                    if (esMayoreo)
                    {
                        if (almacen != item.almacen)
                        {
                            if (item.almacen != null)
                            {
                                p = new Paragraph("> Almacen: " + (item.almacen != null ? item.almacen : ""), font);
                                p.Alignment = Element.ALIGN_LEFT;

                                table.AddCell(p);
                            }

                            almacen = item.almacen;
                        }
                    }

                    PdfPCell temp = new PdfPCell();
                    temp.Padding = 0;
                    p.Alignment = Element.ALIGN_LEFT;

                    if (item.clave.Substring(0, 3) != "TEL")
                    {
                        table.AddCell(new Paragraph(item.clave + "   P.Sug. $ " + item.precioSugerido.ToString("N") + " " + item.unidad, font));

                    }
                    else
                    {
                        table.AddCell(new Paragraph(item.clave, font));
                    }

                    table.AddCell(new Paragraph(item.descripcion, font));

                    /*if (item.clave.Substring(0, 3) != "TEL")
                    {
                        table.AddCell(createRenglonNormal("P.Sug.", "$ " + item.precioSugerido.ToString("N") + " " + item.unidad, 10, widths));
                    }*/

                    if (item.precio_original != item.precio)
                    {

                        //p = new Paragraph("Precio Real: $ " + item.precio_original.ToString("N") + " x " + item.piezas.ToString("N") + " " + item.unidad + " = $ " + (item.piezas * item.precio_original).ToString("N"), font);
                        //p.Alignment = Element.ALIGN_RIGHT;
                        //cell = new PdfPCell();
                        //cell.Padding = 0;

                        //cell.AddElement(p);

                        //cell.Border = Rectangle.NO_BORDER;

                        //table.AddCell(cell);


                        //Font titleFont = new Font(font.Family, 9.0f, Font.BOLD, BaseColor.BLACK);
                        /*
                        p = new Paragraph("Descuento $ " + item.precio.ToString("N") + " x " + item.piezas.ToString("N") + " " + item.unidad + " = $ " + (item.piezas * item.precio).ToString("N"), titleFont);
                        p.Alignment = Element.ALIGN_RIGHT;
                        cell = new PdfPCell();
                        cell.Padding = 0;

                        cell.AddElement(p);

                        cell.Border = Rectangle.NO_BORDER;

                        table.AddCell(cell);
                        */
                        decimal ahorro = (item.piezas * item.precio_original) - (item.piezas * item.precio);

                        totalAhorro += ahorro;
                        //p = new Paragraph("Ahorro $ -" + ahorro.ToString("N"), titleFont);
                        //p.Alignment = Element.ALIGN_RIGHT;
                        //cell = new PdfPCell();
                        //cell.Padding = 0;

                        //cell.AddElement(p);

                        //cell.Border = Rectangle.NO_BORDER;

                        //table.AddCell(cell);
                        p = new Paragraph(item.piezas.ToString("N") + " " + item.unidad, font);
                        p.Alignment = Element.ALIGN_RIGHT;
                        cell = new PdfPCell();
                        cell.Padding = 0;

                        cell.AddElement(p);

                        cell.Border = Rectangle.NO_BORDER;

                        table.AddCell(cell);
                    }
                    else
                    {

                        p = new Paragraph(item.piezas.ToString("N") + " " + item.unidad, font);
                        p.Alignment = Element.ALIGN_RIGHT;
                        cell = new PdfPCell();
                        cell.Padding = 0;

                        cell.AddElement(p);

                        cell.Border = Rectangle.NO_BORDER;

                        table.AddCell(cell);
                    }

                    total += (item.cantidadCombos * item.precioCombo);


                }

            }

            return table;
        }

        private PdfPTable getArticulosNestle(String tipo, List<FormatoVentaDetalle> ventas, bool esMayoreo, PdfPTable table, List<FormatoVentaDetalle> VentasNestle)
        {
            String asteriscos = esMayoreo ? "* * * * * * * * * *" : "* * * * * * * * * * * *";
            Font seccionFont = new Font(font.Family, font.Size + 1f, font.Style);
            PdfPCell cell = new PdfPCell();
            Paragraph p = new Paragraph(asteriscos + " " + tipo + " " + asteriscos, seccionFont);
            p.Alignment = Element.ALIGN_CENTER;
            cell.Padding = 0;
            table.DefaultCell.PaddingTop = 0;
            table.DefaultCell.Padding = 0;

            cell.AddElement(p);

            cell.Border = Rectangle.NO_BORDER;

            table.AddCell(cell);

            PdfPTable header = new PdfPTable(2);
            header.DefaultCell.Border = Rectangle.BOTTOM_BORDER;
            cell = new PdfPCell();
            cell.Padding = 1;
            p = new Paragraph("DESCRIPCIÓN", font);

            cell.AddElement(p);

            cell.Border = Rectangle.BOTTOM_BORDER;

            header.AddCell(cell);

            cell = new PdfPCell();
            cell.Padding = 1;
            p = new Paragraph("IMPORTE", font);
            p.Alignment = Element.ALIGN_RIGHT;

            cell.AddElement(p);

            cell.Border = Rectangle.BOTTOM_BORDER;

            header.AddCell(cell);
            table.AddCell(header);

            List<string> list = new List<string>();

            list = (from lin in ventas
                    select lin.Linea).Distinct().ToList();

            //list = (from lin in venta.mayoreo
            //        select lin.Linea).Distinct().ToList();

            Font titleFont = new Font(font.Family, 8.0f, iTextSharp.text.Font.BOLD);
            foreach (string s in list.OrderBy(x => x))
            {


                ////PdfPTable header2 = new PdfPTable(1);
                ////header2.DefaultCell.Border = Rectangle.NO_BORDER;
                //cell = new PdfPCell();
                //cell.Padding = 1;
                //p = new Paragraph(s, titleFont);

                //cell.AddElement(p);

                ////cell.Border = Rectangle.BOTTOM_BORDER;

                ////header2.AddCell(cell);
                //table.AddCell(cell);


                table.AddCell(new Paragraph(s, titleFont));



                if (esMayoreo)
                {
                    ventas = ventas.OrderBy(venta => venta.almacen).ToList();
                }

                String almacen = "";
                float[] widths = { 30, 5, 65 };

                List<FormatoVentaDetalle> VentaAux = new List<FormatoVentaDetalle>();
                VentaAux = (from lin in ventas
                            where lin.Linea == s
                            select lin).ToList();
                foreach (var item in VentaAux)
                {
                    if (esMayoreo)
                    {
                        if (almacen != item.almacen)
                        {
                            if (item.almacen != null)
                            {
                                p = new Paragraph("> Almacen: " + (item.almacen != null ? item.almacen : ""), font);
                                p.Alignment = Element.ALIGN_LEFT;

                                table.AddCell(p);
                            }

                            almacen = item.almacen;
                        }
                    }

                    PdfPCell temp = new PdfPCell();
                    temp.Padding = 0;
                    p.Alignment = Element.ALIGN_LEFT;

                    if ((item.clave.Substring(0, 3) != "TEL") && (item.clave.Substring(0, 3) != "SX0"))
                    {
                        table.AddCell(new Paragraph(item.clave + "   P.Sug. $ " + item.precioSugerido.ToString("N") + " " + item.unidad, font));
                    }
                    else
                    {
                        table.AddCell(new Paragraph(item.clave, font));
                    }

                    table.AddCell(new Paragraph(item.descripcion, font));

                    /*if (item.clave.Substring(0, 3) != "TEL")
                    {
                        table.AddCell(createRenglonNormal("P.Sug.", "$ " + item.precioSugerido.ToString("N") + " " + item.unidad, 10, widths));
                    }*/

                    if (item.precio_original != item.precio)
                    {

                        //p = new Paragraph("Precio Real: $ " + item.precio_original.ToString("N") + " x " + item.piezas.ToString("N") + " " + item.unidad + " = $ " + (item.piezas * item.precio_original).ToString("N"), font);
                        //p.Alignment = Element.ALIGN_RIGHT;
                        //cell = new PdfPCell();
                        //cell.Padding = 0;

                        //cell.AddElement(p);

                        //cell.Border = Rectangle.NO_BORDER;

                        //table.AddCell(cell);


                        //Font titleFont = new Font(font.Family, 9.0f, Font.BOLD, BaseColor.BLACK);
                        /*
                        p = new Paragraph("Descuento $ " + item.precio.ToString("N") + " x " + item.piezas.ToString("N") + " " + item.unidad + " = $ " + (item.piezas * item.precio).ToString("N"), titleFont);
                        p.Alignment = Element.ALIGN_RIGHT;
                        cell = new PdfPCell();
                        cell.Padding = 0;

                        cell.AddElement(p);

                        cell.Border = Rectangle.NO_BORDER;

                        table.AddCell(cell);
                        */
                        decimal ahorro = (item.piezas * item.precio_original) - (item.piezas * item.precio);

                        totalAhorro += ahorro;
                        //p = new Paragraph("Ahorro $ -" + ahorro.ToString("N"), titleFont);
                        //p.Alignment = Element.ALIGN_RIGHT;
                        //cell = new PdfPCell();
                        //cell.Padding = 0;

                        //cell.AddElement(p);

                        //cell.Border = Rectangle.NO_BORDER;

                        //table.AddCell(cell);
                        p = new Paragraph("$ " + item.precio.ToString("N") + " x " + item.piezas.ToString("N") + " " + item.unidad + " = $ " + (item.piezas * item.precio).ToString("N"), font);
                        p.Alignment = Element.ALIGN_RIGHT;
                        cell = new PdfPCell();
                        cell.Padding = 0;

                        cell.AddElement(p);

                        cell.Border = Rectangle.NO_BORDER;

                        table.AddCell(cell);
                    }
                    else
                    {

                        p = new Paragraph("$ " + item.precio.ToString("N") + " x " + item.piezas.ToString("N") + " " + item.unidad + " = $ " + (item.piezas * item.precio).ToString("N"), font);
                        p.Alignment = Element.ALIGN_RIGHT;
                        cell = new PdfPCell();
                        cell.Padding = 0;

                        cell.AddElement(p);

                        cell.Border = Rectangle.NO_BORDER;

                        table.AddCell(cell);
                    }
                    total += (item.piezas * item.precio);


                }








            }


            ///////////////////////////////
            //Font titleFont2 = new Font(font.Family, 8.0f, iTextSharp.text.Font.BOLD);
            ////PdfPTable header2 = new PdfPTable(1);
            ////header2.DefaultCell.Border = Rectangle.NO_BORDER;
            //cell = new PdfPCell();
            //cell.Padding = 1;
            //p = new Paragraph(s, titleFont);

            //cell.AddElement(p);

            ////cell.Border = Rectangle.BOTTOM_BORDER;

            ////header2.AddCell(cell);
            //table.AddCell(cell);


            table.AddCell(new Paragraph("CONCURSO NESTLE", titleFont));



            if (esMayoreo)
            {
                ventas = ventas.OrderBy(venta => venta.almacen).ToList();
            }

            String almacens = "";
            float[] widthss = { 30, 5, 65 };
            decimal totalNestle = 0;

            List<FormatoVentaDetalle> VentaAuxs = new List<FormatoVentaDetalle>();
            VentaAuxs = (from lin in VentasNestle
                         select lin).ToList();
            foreach (var item in VentaAuxs)
            {
                if (esMayoreo)
                {
                    if (almacens != item.almacen)
                    {
                        if (item.almacen != null)
                        {
                            p = new Paragraph("> Almacen: " + (item.almacen != null ? item.almacen : ""), font);
                            p.Alignment = Element.ALIGN_LEFT;

                            table.AddCell(p);
                        }

                        almacens = item.almacen;
                    }
                }

                PdfPCell temp = new PdfPCell();
                temp.Padding = 0;
                p.Alignment = Element.ALIGN_LEFT;

                if ((item.clave.Substring(0, 3) != "TEL") && (item.clave.Substring(0, 3) != "SX0"))
                {
                    table.AddCell(new Paragraph(item.clave + "   P.Sug. $ " + item.precioSugerido.ToString("N") + " " + item.unidad, font));
                }

                else
                {
                    table.AddCell(new Paragraph(item.clave, font));
                }

                table.AddCell(new Paragraph(item.descripcion, font));

                /*if (item.clave.Substring(0, 3) != "TEL")
                {
                    table.AddCell(createRenglonNormal("P.Sug.", "$ " + item.precioSugerido.ToString("N") + " " + item.unidad, 10, widths));
                }*/

                if (item.precio_original != item.precio)
                {

                    //p = new Paragraph("Precio Real: $ " + item.precio_original.ToString("N") + " x " + item.piezas.ToString("N") + " " + item.unidad + " = $ " + (item.piezas * item.precio_original).ToString("N"), font);
                    //p.Alignment = Element.ALIGN_RIGHT;
                    //cell = new PdfPCell();
                    //cell.Padding = 0;

                    //cell.AddElement(p);

                    //cell.Border = Rectangle.NO_BORDER;

                    //table.AddCell(cell);


                    //Font titleFont = new Font(font.Family, 9.0f, Font.BOLD, BaseColor.BLACK);
                    /*
                    p = new Paragraph("Descuento $ " + item.precio.ToString("N") + " x " + item.piezas.ToString("N") + " " + item.unidad + " = $ " + (item.piezas * item.precio).ToString("N"), titleFont);
                    p.Alignment = Element.ALIGN_RIGHT;
                    cell = new PdfPCell();
                    cell.Padding = 0;

                    cell.AddElement(p);

                    cell.Border = Rectangle.NO_BORDER;

                    table.AddCell(cell);
                    */
                    decimal ahorro = (item.piezas * item.precio_original) - (item.piezas * item.precio);

                    totalAhorro += ahorro;
                    //p = new Paragraph("Ahorro $ -" + ahorro.ToString("N"), titleFont);
                    //p.Alignment = Element.ALIGN_RIGHT;
                    //cell = new PdfPCell();
                    //cell.Padding = 0;

                    //cell.AddElement(p);

                    //cell.Border = Rectangle.NO_BORDER;

                    //table.AddCell(cell);
                    p = new Paragraph("$ " + item.precio.ToString("N") + " x " + item.piezas.ToString("N") + " " + item.unidad + " = $ " + (item.piezas * item.precio).ToString("N"), font);
                    p.Alignment = Element.ALIGN_RIGHT;
                    cell = new PdfPCell();
                    cell.Padding = 0;

                    cell.AddElement(p);

                    cell.Border = Rectangle.NO_BORDER;

                    table.AddCell(cell);
                }
                else
                {

                    p = new Paragraph("$ " + item.precio.ToString("N") + " x " + item.piezas.ToString("N") + " " + item.unidad + " = $ " + (item.piezas * item.precio).ToString("N"), font);
                    p.Alignment = Element.ALIGN_RIGHT;
                    cell = new PdfPCell();
                    cell.Padding = 0;

                    cell.AddElement(p);

                    cell.Border = Rectangle.NO_BORDER;

                    table.AddCell(cell);
                }
                total += (item.piezas * item.precio);
                totalNestle += (item.piezas * item.precio);

            }


            float[] widt = { 70, 30 };
            cell = new PdfPCell(); ;
            //PdfPCell cell = new PdfPCell();
            cell.Padding = 0;
            cell.PaddingBottom = 5;
            if (venta.promociones.Count == 0)
            {
                cell.Border = Rectangle.BOTTOM_BORDER;
            }
            else
            {
                cell.Border = Rectangle.NO_BORDER;
            }


            cell.AddElement(createRenglonTotalConcurso("Monto Participante:", totalNestle, widt));
            //cell.AddElement(createRenglonTotal("IEPS", venta.ieps, widths));

            //if (cashback > 0)
            //{
            //    cell.AddElement(createRenglonTotal("CASHBACK", cashback, widths));
            //}



            table.AddCell(cell);

            ///////////////////////////////

            return table;
        }


        private PdfPTable getArticulosPromociones(PdfPTable table)
        {
            Font seccionFont = new Font(font.Family, font.Size + 1f, font.Style);
            PdfPCell cell = new PdfPCell();
            cell.Padding = 0;
            Paragraph p = new Paragraph("* * * * * * * * * PROMOCIONES * * * * * * * * *", font6);
            p.Alignment = Element.ALIGN_CENTER;

            cell.AddElement(p);

            cell.Border = Rectangle.NO_BORDER;
            cell.Padding = 0;
            table.DefaultCell.PaddingTop = 0;

            table.AddCell(cell);

            PdfPTable header = new PdfPTable(2);
            float[] columnWidths = new float[] { 2f, 1f };
            header.SetWidths(columnWidths);
            header.DefaultCell.Border = Rectangle.NO_BORDER;
            cell = new PdfPCell();
            cell.Padding = 0;
            p = new Paragraph("DESCRIPCIÓN", font6N);

            cell.AddElement(p);

            cell.Border = Rectangle.NO_BORDER;

            header.AddCell(cell);

            cell = new PdfPCell();
            cell.Padding = 0;
            p = new Paragraph("Cantidad", font6N);
            p.Alignment = Element.ALIGN_RIGHT;

            cell.AddElement(p);

            cell.Border = Rectangle.NO_BORDER;

            header.AddCell(cell);
            table.AddCell(header);

            //float[] widths = { 25, 5, 70 };

            header = new PdfPTable(2);
            header.SetWidths(columnWidths);
            header.DefaultCell.Border = Rectangle.NO_BORDER;
            foreach (var item in venta.promociones)
            {

                header.DefaultCell.Border = Rectangle.NO_BORDER;
                cell = new PdfPCell();
                cell.Padding = 0;
                p = new Paragraph(item.clave + " " + item.descripcion, font6);

                cell.AddElement(p);

                cell.Border = Rectangle.NO_BORDER;

                header.AddCell(cell);

                cell = new PdfPCell();
                cell.Padding = 0;
                p = new Paragraph(item.piezas.ToString("N") + " " + item.unidad, font6);
                p.Alignment = Element.ALIGN_RIGHT;

                cell.AddElement(p);

                cell.Border = Rectangle.NO_BORDER;

                header.AddCell(cell);
                //table.AddCell(header);


                //PdfPCell temp = new PdfPCell();
                //cell.Padding = 0;
                //p = new Paragraph(item.descripcion + " " + item.clave, font);
                //p.Alignment = Element.ALIGN_LEFT;

                //temp.AddElement(p);

                //temp.Border = Rectangle.NO_BORDER;
                //temp.Padding = 0;

                //table.AddCell(temp);

                //p = new Paragraph(item.piezas.ToString("N") + " " + item.unidad, font);
                //p.Alignment = Element.ALIGN_RIGHT;
                //cell = new PdfPCell();
                //cell.Padding = 0;

                //cell.AddElement(p);

                //cell.Border = Rectangle.NO_BORDER;

                //table.AddCell(cell);
            }
            table.AddCell(header);

            return table;
        }

        private PdfPTable getTotales()
        {


            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.PaddingTop = 1;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;

            table.DefaultCell.Border = Rectangle.NO_BORDER;

            String asteriscos = "* * * * * * * * * * * * * * * * * * * * * * * * * * * * * ";

            PdfPCell cellast = new PdfPCell();
            Paragraph p = new Paragraph(asteriscos, font6N);
            p.Alignment = Element.ALIGN_CENTER;
            cellast.AddElement(p);
            cellast.Border = Rectangle.NO_BORDER;
            cellast.Padding = 0;

            //Header.AddCell(cellCantidad);

            //table.AddCell("\n");
            table.AddCell(cellast);



            PdfPTable Header = new PdfPTable(4);
            Header.WidthPercentage = 100;
            Header.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;

            float[] columnWidths = new float[] { 1f, 1f, 1f, 1f };
            Header.SetWidths(columnWidths);

            PdfPCell cell = new PdfPCell();
            //Paragraph p = new Paragraph("IEPS $" + Math.Round(venta.ieps, 2), Total);
            p = new Paragraph("IEPS", Total);
            p.Alignment = Element.ALIGN_CENTER;

            cell.Padding = 0;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.Border = Rectangle.NO_BORDER;
            cell.AddElement(p);
            Header.AddCell(cell);

            cell = new PdfPCell();
            //p = new Paragraph("IVA $" + Math.Round(venta.iva, 2), Total);
            p = new Paragraph("IVA", Total);
            p.Alignment = Element.ALIGN_CENTER;

            cell.Padding = 0;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.Border = Rectangle.NO_BORDER;
            cell.AddElement(p);
            Header.AddCell(cell);

            cell = new PdfPCell();
            //p = new Paragraph("Cambio $" + Math.Round((venta.cambio < 0 ? venta.cambio * -1 : venta.cambio), 2), Total);
            p = new Paragraph("Cambio", Total);
            p.Alignment = Element.ALIGN_CENTER;

            cell.Padding = 0;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.Border = Rectangle.NO_BORDER;
            cell.AddElement(p);
            Header.AddCell(cell);

            cell = new PdfPCell();
            //p = new Paragraph("Total $" + Math.Round(venta.total, 2), Total);
            p = new Paragraph("Total", Total);
            p.Alignment = Element.ALIGN_CENTER;

            cell.Padding = 0;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.Border = Rectangle.NO_BORDER;
            cell.AddElement(p);
            Header.AddCell(cell);


            cell = new PdfPCell();
            p = new Paragraph("$" + Math.Round(venta.ieps, 2), Total);
            p.Alignment = Element.ALIGN_CENTER;

            cell.Padding = 0;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.Border = Rectangle.NO_BORDER;
            cell.AddElement(p);
            Header.AddCell(cell);

            cell = new PdfPCell();
            p = new Paragraph("$" + Math.Round(venta.iva, 2), Total);
            p.Alignment = Element.ALIGN_CENTER;

            cell.Padding = 0;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.Border = Rectangle.NO_BORDER;
            cell.AddElement(p);
            Header.AddCell(cell);

            cell = new PdfPCell();
            p = new Paragraph("$" + Math.Round((venta.cambio < 0 ? venta.cambio * -1 : venta.cambio), 2), Total);
            p.Alignment = Element.ALIGN_CENTER;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.Padding = 0;
            cell.Border = Rectangle.NO_BORDER;
            cell.AddElement(p);
            Header.AddCell(cell);

            cell = new PdfPCell();
            p = new Paragraph("$" + Math.Round(venta.total, 2), Total);
            p.Alignment = Element.ALIGN_CENTER;

            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.Padding = 0;
            cell.Border = Rectangle.NO_BORDER;
            cell.AddElement(p);
            Header.AddCell(cell);



            table.AddCell(Header);


            Header = new PdfPTable(1);
            p = new Paragraph(venta.total.toWords(), Total);
            p.Alignment = Element.ALIGN_CENTER;

            PdfPCell cellCantidad = new PdfPCell();
            cellCantidad.AddElement(p);
            cellCantidad.Border = Rectangle.NO_BORDER;
            cellCantidad.Padding = 0;
            Header.AddCell(cellCantidad);

            table.AddCell(Header);



            table.AddCell(cellast);




            Decimal cashback = 0;
            foreach (var item in venta.formasPago)
            {
                if (item.Key == "Cashback")
                    cashback = cashback + (item.Value * -1);
                //else


            }


            if (cashback > 0)
            {
                table.AddCell(new Phrase("Retiro de Efectivo $" + cashback, font7N));
                //cell.AddElement(createRenglonTotal("CASHBACK", cashback, widths));
            }



            return table;
        }

        private PdfPTable getFooter()
        {
            PdfPTable table = new PdfPTable(1);



            int conta = frasesList.Count() - 1;
            string frase = "";
            if (conta > 0)
            {

                int randomNumber = new Random().Next(0, conta);


                frase = frasesList[randomNumber];

                frasesList.RemoveAt(randomNumber);
            }

            String agradecimiento = "¡Gracias por tu compra y por ser parte de Casa Vargas!";
            //String pie = "POR FAVOR, REVISE SU MERCANCIA YA QUE NO SE ACEPTAN DEVOLUCIONES NI RECLAMACIONES";
            //PdfPTable table                       = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.DefaultCell.PaddingTop = 10;

            table.AddCell(new Paragraph(agradecimiento, font7N));







            return table;
        }

        private PdfPTable getAhorro()
        {
            bool envioRegistro = false;
            string textoRegistro = "";


            //Font titleFont1 = new Font(font.Family, 8.0f + 2f, font.Style);
            //Font titleFont2 = new Font(font.Family, 10f, font.Style);

            String asteriscos = "* * * * * * * * * * * * * * * * * * * * * * * * * * * * * ";


            string leyenda = "";

            if (venta.idClienteCRM > 0)
            {
                leyenda = "Abarrotes Casa Vargas, donde tus ahorros cuentan Hoy Ahorraste:";
            }
            else
            {
                leyenda = "Ser GANA GANA  tiene sus recompensas, Hoy Ahorraste:";
            }
            string leyenda2 = "$" + Math.Round(totalAhorro, 2);


            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.DefaultCell.PaddingTop = 2;

            table.AddCell(new Paragraph(leyenda, font10));
            table.AddCell(new Paragraph(leyenda2, font10N));


            return table;
        }


        private PdfPTable getAhorroGana()
        {
            bool envioRegistro = false;
            string textoRegistro = "";


            String asteriscos = "* * * * * * * * * * * * * * * * * * * * * * * * * * * * * ";



            string leyenda = "Ser GANA GANA tiene sus recompensas, Cliente: " + venta.nombreClienteCRM + " Hoy Ahorraste:";
            string leyenda2 = "$" + Math.Round(venta.ahorroGana, 2);


            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.DefaultCell.PaddingTop = 2;

            table.AddCell(new Paragraph(leyenda, font10));
            table.AddCell(new Paragraph(leyenda2, font10N));


            return table;
        }

        private PdfPTable getMonedero()
        {

            string leyenda = "Tus compras te recompensan por tu lealtad "+venta.nombreClienteCRM+" Hoy Acumulaste: ";
            string leyenda2 = "$" + Math.Round(venta.monedero, 2);

            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.DefaultCell.PaddingTop = 2;

            table.AddCell(new Paragraph(leyenda, font10));
            table.AddCell(new Paragraph(leyenda2,font10N));

            return table;
        }


        private PdfPTable getConcurso()
        {
            bool envioRegistro = false;
            string textoRegistro = "";



            //Font titleFont = new Font(font.Family, 4.0f + 2f, font.Style);

            // string region = "REGION: "+venta.region;
            string agradecimiento = "40 ANIVERSARIO CASA VARGAS";
            string agradecimiento2 = "CALCULA Y GANA + CON CASA VARGAS";


            if (venta.registroTicket)
            {
                textoRegistro = "DEBERÁS REGISTRAR ESTE TICKET EN https://abarrotescasavargas.mx/40aniversario/";
            }
            else
            {
                textoRegistro = "DEBERÁS REGISTRAR ESTE TICKET EN https://abarrotescasavargas.mx/40aniversario/ PASADAS 24 HORAS DESPUES DE LA FECHA DE COMPRA DE ESTE TICKET";
            }

            string textoOp = ""; //venta.intentos > 1 ? "OPORTUNIDADES" : "OPORTUNIDAD";

            //String asteriscos = "* * * * * * * * * * * * * * * * * * * * * * * * * * * * * ";
            String pie = "";
            if (venta.intentos > 0)
                pie = "PARA OBTENER: '" + venta.intentos + "' BOLETO(S) ELECTRONICO(S).";
            else
                pie = "PARA OBTENER UN SALDO ACUMULABLE DE: $" + venta.totalConcurso + "";

            string leyenda = "ESTE TICKET POR SI MISMO NO ES UN BOLETO DE PARTICIPACIÓN, PARA PARTICIPAR DEBERÁS REGISTRARLO EN EL SITIO WEB.";
            string leyenda2 = "CUALQUIER TICKET REGISTRADO EN EL SITIO WEB  QUE SEA CANCELADO QUEDARÁ AUTOMATICAMENTE DESCALIFICADO.";
            string leyenda3 = "EL TICKET DE COMPRA ES UNO DE LOS REQUISITOS INDISPENSABLES PARA REALIZAR CUALQUIER ACLARACIÓN AL ORGANIZADOR Y/O PARA RECLAMAR LA ENTREGA DE UN INCENTIVO , CONSERVELO.";
            string leyenda4 = "VIGENCIA HASTA EL 31/OCT/2025 A LAS 23:59:59 HRS";
            string leyenda5 = "REGISTRATE CON ANTICIPACIÓN";

            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.DefaultCell.PaddingTop = 2;

            String asteriscos = "* * * * * * * * * * * * * * * * * * * * * * * * * * * * * ";

            PdfPCell cellast = new PdfPCell();
            Paragraph p = new Paragraph(asteriscos, font6N);
            p.Alignment = Element.ALIGN_CENTER;
            cellast.AddElement(p);
            cellast.Border = Rectangle.NO_BORDER;
            cellast.Padding = 0;


            table.AddCell(cellast);


            table.AddCell(new Paragraph(agradecimiento, font9N));
            table.AddCell(new Paragraph(agradecimiento2, font9N));
            table.AddCell(new Paragraph(pie + " " + textoRegistro, fontDesc));
            table.AddCell(new Paragraph(leyenda + " " + leyenda2 + " " + leyenda3, fontDesc));
            table.AddCell(new Paragraph(leyenda4 + " " + leyenda5, fontDesc));

            return table;
        }


        private PdfPTable getConcursoSinIntentos()
        {
            bool envioRegistro = false;
            string textoRegistro = "";

            //Font titleFont = new Font(font.Family, 4.0f + 2f, font.Style);

            // string region = "REGION: "+venta.region;
            string agradecimiento = "40 ANIVERSARIO CASA VARGAS";
            string agradecimiento2 = "CALCULA Y GANA + CON CASA VARGAS";






            string leyenda = "ATENCIÓN. -ESTE TICKET NO ACUMULA PUNTOS NI SALDO PARA EL CONCURSO DEL 40 ANIVERSARIO *CALCULA Y GANA + CON CASA VARGAS* , YA QUE SE APLICO UN *PRECIO ESPECIAL* EN ALGUNO DE LOS ARTICULOS";


            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.DefaultCell.PaddingTop = 2;


            String asteriscos = "* * * * * * * * * * * * * * * * * * * * * * * * * * * * * ";

            PdfPCell cellast = new PdfPCell();
            Paragraph p = new Paragraph(asteriscos, font6N);
            p.Alignment = Element.ALIGN_CENTER;
            cellast.AddElement(p);
            cellast.Border = Rectangle.NO_BORDER;
            cellast.Padding = 0;
            table.AddCell(cellast);

            table.AddCell(new Paragraph(agradecimiento, font9N));
            table.AddCell(new Paragraph(agradecimiento2, font9N));

            table.AddCell(new Paragraph(leyenda, fontDesc));

            return table;
        }



        private PdfPTable getConcursoMes()
        {


            Font titleFont = new Font(font.Family, 4.0f + 2f, iTextSharp.text.Font.BOLD);

            bool envioRegistro = false;
            string textoRegistro = "";

            // Font titleFont = new Font(font.Family, 4.0f + 2f, font.Style);

            // string region = "REGION: "+venta.region;
            string agradecimiento = "ESTE TICKET PARTICIPA PARA GANAR UN KIT ESPECIAL EN LA DINÁMICA";
            string agradecimiento2 = "TENGO AL MEJOR PAPÁ";




            string textoOp = ""; //venta.intentos > 1 ? "OPORTUNIDADES" : "OPORTUNIDAD";
            Font titleFont1 = new Font(font.Family, 8.0f + 2f, font.Style);
            String asteriscos = "* * * * * * * * * * * * * * * * * * * * * * * * * * * * * ";
            String pie = "";
            //if (venta.intentos > 0)
            //    pie = "PARA OBTENER: '" + venta.intentos + "' BOLETO(S) ELECTRONICO(S).";
            //else
            //    pie = "PARA OBTENER UN SALDO ACUMULABLE DE: $" + venta.totalConcurso + "";

            string leyenda = "SIGUE LAS INSTRUCCIONES EN NUESTRA DINÁMICA TENGO AL MEJOR PAPÁ, DÍA DEL PADRE VÍA FACEBOOK O INSTAGRAM DE ABARROTES CASA VARGAS";
            string leyenda2 = "CUALQUIER TICKET REGISTRADO EN EL SITIO WEB  QUE SEA CANCELADO QUEDARÁ AUTOMATICAMENTE DESCALIFICADO.";
            string leyenda3 = "EL TICKET DE COMPRA ES UNO DE LOS REQUISITOS INDISPENSABLES PARA REALIZAR CUALQUIER ACLARACIÓN AL ORGANIZADOR Y/O PARA RECLAMAR LA ENTREGA DE UN INCENTIVO , CONSERVELO.";
            string leyenda4 = "VIGENCIA HASTA EL 31/OCT/2023 A LAS 23:59:59 HRS";
            string leyenda5 = "REGISTRATE CON ANTICIPACIÓN";

            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.DefaultCell.PaddingTop = 2;


            table.AddCell(new Paragraph(asteriscos, titleFont1));
            // table.AddCell(new Paragraph(region, font));
            table.AddCell(new Paragraph(agradecimiento, font));
            table.AddCell(new Paragraph(agradecimiento2, font));
            table.AddCell(new Paragraph(textoRegistro, font));
            //table.AddCell(new Paragraph(pie, font));

            //table.AddCell(new Paragraph(leyenda2, font));
            //table.AddCell(new Paragraph(leyenda3, font));
            //table.AddCell(new Paragraph(leyenda4, font));
            //table.AddCell(new Paragraph(leyenda5, font));


            iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance("C:/Sinfonia/QR.jpeg");
            imagen.BorderWidth = 0;
            imagen.Alignment = Element.ALIGN_CENTER;
            float percentage = 0.0f;
            percentage = imagen.Width;

            //if (urlImage.Contains("mascota"))
            //{
            //    imagen.ScaleAbsolute(110f, 110f);
            //}
            //else
            //{
            imagen.ScaleAbsolute(130f, 130f);
            //}


            PdfPCell cell = new PdfPCell();
            cell.Border = Rectangle.NO_BORDER;
            cell.Padding = 0;

            cell.AddElement(imagen);
            table.AddCell(cell);

            table.AddCell(new Paragraph(leyenda, font));


            table.AddCell(new Paragraph(asteriscos, titleFont1));

            return table;





        }

        private PdfPTable getAlmacenados()
        {
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_LEFT;
            table.HorizontalAlignment = Element.ALIGN_LEFT;
            table.DefaultCell.PaddingTop = 0;
            table.DefaultCell.Padding = 0;
            table.WidthPercentage = tipoAncho ? 48 : 33;
            string ast = "* * * * * * * * * * * * * * * * * * * * * * * * * * * * * ";
            String asteriscos = "* * * * * * * *";


            PdfPCell cell = new PdfPCell();

            Paragraph p = new Paragraph();

            /**/


            int contador = 0;

            foreach (ArticulosPromoTiempo item in venta.promoDefault)
            {

                contador++;

                if (contador > 2) break;

                if (venta.mayoreo != null && venta.mayoreo.Count > 0)
                {

                }
                else
                {
                    item.relacionVenta = item.esMayoreo ? 1 : item.relacionVenta;

                }
                decimal precio = 0;
                if (item.esMayoreoRegalo == 1)
                {
                    precio = item.precioMayoreo * item.cantRegalo;
                }
                else
                {
                    precio = item.precioUnitario * item.cantRegalo;
                }
                if (item.cantidadRestante > 0)
                {
                    int cantidad = Convert.ToInt32(item.cantidadPromo);

                    string adicional = cantidad > 1 ? " adicionales" : " adicional";
                    string otra = Convert.ToInt32(item.cantRegalo) > 1 ? " otras" : " otra";

                    string precioRegalo = "";
                    if (!item.claveRegalada.StartsWith("XZ"))
                    {
                        precioRegalo = " con valor de $" + precio.ToString("0.00");
                    }

                    string canti = Convert.ToInt32(item.cantRegalo) + " " + item.umRegalo + precioRegalo + " completamente GRATIS. ";
                    string regalo = Convert.ToInt32(item.cantRegalo) > 1 ? canti : precioRegalo + " completamente GRATIS. ";

                    //int randomNumber = new Random().Next(0, 43);


                    //string frase = frases[randomNumber];

                    int conta = frasesList.Count() - 1;
                    string frase = "";
                    if (conta > 0)
                    {

                        int randomNumber = new Random().Next(0, conta);


                        frase = frasesList[randomNumber];

                        frasesList.RemoveAt(randomNumber);
                    }


                    if (item.claveArticulo == item.claveRegalada)
                    {
                        //table.AddCell(new Paragraph("• " + item.Articulo.ToUpper() + ": Compra " + cantidad + " " + item.umCompre + adicional + " antes del " + item.vigencia.AddDays(1).ToString("dd/MM/yyyy") + " y llevate " + otra + regalo + frase, font));
                        PdfPTable mainTable = new PdfPTable(2);
                        mainTable.WidthPercentage = 80;
                        mainTable.HorizontalAlignment = Element.ALIGN_CENTER;
                        float[] mainColumnWidths = new float[] { 1.5f, 3.5f }; // Proporción de ancho
                        mainTable.SetWidths(mainColumnWidths);

                        // Celda 1: Texto grande
                        PdfPCell largeTextCell = new PdfPCell(new Phrase(Convert.ToInt32(item.cantidadPromo + item.cantRegalo) + "X" + Convert.ToInt32(item.cantidadPromo), font20N));
                        largeTextCell.Border = PdfPCell.NO_BORDER;
                        largeTextCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //largeTextCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                        mainTable.AddCell(largeTextCell);

                        // Celda 2: Texto pequeño
                        PdfPTable nestedTable = new PdfPTable(1);
                        nestedTable.WidthPercentage = 100;

                        PdfPCell smallText1 = new PdfPCell(new Phrase("En " + item.Regalo + " \r\n Válido hasta el " + item.vigencia.ToString("dd/MM/yyyy"), font6));
                        smallText1.Border = PdfPCell.NO_BORDER;
                        smallText1.HorizontalAlignment = Element.ALIGN_LEFT;
                        smallText1.VerticalAlignment = Element.ALIGN_MIDDLE;
                        nestedTable.AddCell(smallText1);



                        PdfPCell nestedCell = new PdfPCell(nestedTable);
                        nestedCell.Border = PdfPCell.NO_BORDER;
                        nestedCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                        mainTable.AddCell(nestedCell);




                        table.AddCell(mainTable);
                    }
                    else
                    {
                        table.AddCell(new Paragraph("• " + item.Articulo.ToUpper() + ": Compra " + cantidad + " " + item.umCompre + adicional + " antes del " + item.vigencia.AddDays(1).ToString("dd/MM/yyyy") + " y llevate " + Convert.ToInt32(item.cantRegalo) + " " + item.umRegalo + " de " + item.Regalo + precioRegalo + " GRATIS. " + frase, font));
                    }


                }
            }


            /**/



            cell = new PdfPCell();
            p = new Paragraph("Porque ser GANADOR tiene sus recompensas(" + venta.nombreClienteCRM + ")", font6N);


            p.Alignment = Element.ALIGN_CENTER;
            cell.Padding = 0;
            table.DefaultCell.PaddingTop = 0;
            table.DefaultCell.Padding = 0;

            cell.AddElement(p);


            cell.Border = Rectangle.NO_BORDER;

            table.AddCell(cell);
            table.AddCell(new Paragraph(" ", font));


            table.AddCell(new Paragraph("Tu lealtad y confianza son importantes para nosotros. Queremos que aproveches estas ofertas exclusivas antes de que se terminen:", font6));
            table.AddCell(new Paragraph(" ", font));






            contador = venta.promoDefault.Count > 2 ? 2 : 0;

            foreach (ArticulosPromoTiempo item in venta.almacenados)
            {
                contador++;

                if (contador > 10) break;


                if (venta.mayoreo != null && venta.mayoreo.Count > 0)
                {

                }
                else
                {
                    item.relacionVenta = item.esMayoreo ? 1 : item.relacionVenta;

                }
                decimal precio = 0;
                if (item.esMayoreoRegalo == 1)
                {
                    precio = item.precioMayoreo * item.cantRegalo;
                }
                else
                {
                    precio = item.precioUnitario * item.cantRegalo;
                }
                if (item.cantidadRestante > 0)
                {
                    int cantidad = Convert.ToInt32((item.cantidadPromo - item.cantidadRestante) / item.relacionVenta);

                    string adicional = cantidad > 1 ? " adicionales" : " adicional";
                    string otra = Convert.ToInt32(item.cantRegalo) > 1 ? " otras" : " otra";

                    string precioRegalo = "";
                    if (!item.claveRegalada.StartsWith("XZ"))
                    {
                        precioRegalo = " con valor de $" + precio.ToString("0.00");
                    }
                    string canti = Convert.ToInt32(item.cantRegalo) + " " + item.umRegalo + precioRegalo + " completamente GRATIS. ";
                    string regalo = Convert.ToInt32(item.cantRegalo) > 1 ? canti : precioRegalo + " completamente GRATIS. ";



                    int conta = frasesList.Count() - 1;
                    string frase = "";
                    if (conta > 0)
                    {

                        int randomNumber = new Random().Next(0, conta);


                        frase = frasesList[randomNumber];

                        frasesList.RemoveAt(randomNumber);
                    }


                    if (cantidad > 0)
                    {

                        if (item.claveArticulo == item.claveRegalada)
                        {
                            table.AddCell(new Paragraph("• " + item.Articulo.ToUpper() + ": Compra " + cantidad + " " + item.umCompre + adicional + " antes del " + item.vigencia.AddDays(1).ToString("dd/MM/yyyy") + " y llevate " + otra + regalo + frase, font6));
                        }
                        else
                        {
                            table.AddCell(new Paragraph("• " + item.Articulo.ToUpper() + ": Compra " + cantidad + " " + item.umCompre + adicional + " antes del " + item.vigencia.AddDays(1).ToString("dd/MM/yyyy") + " y llevate " + Convert.ToInt32(item.cantRegalo) + " " + item.umRegalo + " de " + item.Regalo + precioRegalo + " GRATIS. " + frase, font6));
                        }
                    }


                }
            }

            table.AddCell(new Paragraph(" ", font));
            table.AddCell(new Paragraph("¿Cómo obtener estos beneficios?", font6N));

            table.AddCell(new Paragraph("Presenta tu número GANA GANA + en tu siguiente compra y accede a beneficios que solo ofrecemos a nuestros ganadores GANA GANA.", font6));
            table.AddCell(new Paragraph(" ", font));


            cell = new PdfPCell();

            p = new Paragraph(ast, font6);
            p.Alignment = Element.ALIGN_CENTER;
            cell.Padding = 0;
            table.DefaultCell.PaddingTop = 1;
            table.DefaultCell.Padding = 0;
            cell.AddElement(p);
            cell.Border = Rectangle.NO_BORDER;
            table.AddCell(cell);

            return table;
        }


        private PdfPTable getAlmacenadosSinCliente()
        {
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_LEFT;
            table.HorizontalAlignment = Element.ALIGN_LEFT;
            table.DefaultCell.PaddingTop = 0;
            table.DefaultCell.Padding = 0;
            table.WidthPercentage = tipoAncho ? 48 : 33;
            string ast = "* * * * * * * * * * * * * * * * * * * * * * * * * * * * * ";
            String asteriscos = "* * * * * * * *";
            //Font seccionFont = new Font(font.Family, font.Size + 1f, font.Style);

            PdfPCell cell = new PdfPCell();
            //Paragraph p = new Paragraph(asteriscos + " GANA GANA+ " + asteriscos, seccionFont);
            //cell = new PdfPCell();

            Paragraph p = new Paragraph(ast, font6);



            int contador = 0;

            foreach (ArticulosPromoTiempo item in venta.promoDefault)
            {



                contador++;

                if (contador > 2) break;

                if (venta.mayoreo != null && venta.mayoreo.Count > 0)
                {

                }
                else
                {
                    item.relacionVenta = item.esMayoreo ? 1 : item.relacionVenta;

                }
                decimal precio = 0;
                if (item.esMayoreoRegalo == 1)
                {
                    precio = item.precioMayoreo * item.cantRegalo;
                }
                else
                {
                    precio = item.precioUnitario * item.cantRegalo;
                }
                if (item.cantidadRestante > 0)
                {
                    int cantidad = Convert.ToInt32(item.cantidadPromo);

                    string adicional = cantidad > 1 ? " adicionales" : " adicional";
                    string otra = Convert.ToInt32(item.cantRegalo) > 1 ? " otras" : " otra";

                    string precioRegalo = "";
                    if (!item.claveRegalada.StartsWith("XZ"))
                    {
                        precioRegalo = " con valor de $" + precio.ToString("0.00");
                    }

                    string canti = Convert.ToInt32(item.cantRegalo) + " " + item.umRegalo + precioRegalo + " completamente GRATIS. ";
                    string regalo = Convert.ToInt32(item.cantRegalo) > 1 ? canti : precioRegalo + " completamente GRATIS. ";

                    //int randomNumber = new Random().Next(0, 43);


                    //string frase = frases[randomNumber];

                    int conta = frasesList.Count() - 1;
                    string frase = "";
                    if (conta > 0)
                    {

                        int randomNumber = new Random().Next(0, conta);


                        frase = frasesList[randomNumber];

                        frasesList.RemoveAt(randomNumber);
                    }


                    if (item.claveArticulo == item.claveRegalada)
                    {

                        PdfPTable mainTable = new PdfPTable(2);
                        mainTable.WidthPercentage = 80;
                        mainTable.HorizontalAlignment = Element.ALIGN_CENTER;
                        float[] mainColumnWidths = new float[] { 1.5f, 3.5f }; // Proporción de ancho
                        mainTable.SetWidths(mainColumnWidths);

                        // Celda 1: Texto grande
                        PdfPCell largeTextCell = new PdfPCell(new Phrase(Convert.ToInt32(item.cantidadPromo + item.cantRegalo) + "X" + Convert.ToInt32(item.cantidadPromo), font20N));
                        largeTextCell.Border = PdfPCell.NO_BORDER;
                        largeTextCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //largeTextCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                        mainTable.AddCell(largeTextCell);

                        // Celda 2: Texto pequeño
                        PdfPTable nestedTable = new PdfPTable(1);
                        nestedTable.WidthPercentage = 100;

                        PdfPCell smallText1 = new PdfPCell(new Phrase("En " + item.Regalo + " \r\n Válido hasta el " + item.vigencia.ToString("dd/MM/yyyy"), font6));
                        smallText1.Border = PdfPCell.NO_BORDER;
                        smallText1.HorizontalAlignment = Element.ALIGN_LEFT;
                        smallText1.VerticalAlignment = Element.ALIGN_MIDDLE;
                        nestedTable.AddCell(smallText1);


                        PdfPCell nestedCell = new PdfPCell(nestedTable);
                        nestedCell.Border = PdfPCell.NO_BORDER;
                        nestedCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                        mainTable.AddCell(nestedCell);




                        table.AddCell(mainTable);
                    }
                    else
                    {
                        //table.AddCell(new Paragraph("• " + item.Articulo.ToUpper() + ": Compra " + cantidad + " " + item.umCompre + adicional + " antes del " + item.vigencia.AddDays(1).ToString("dd/MM/yyyy") + " y llevate " + Convert.ToInt32(item.cantRegalo) + " " + item.umRegalo + " de " + item.Regalo + precioRegalo + " GRATIS. " + frase, font));
                    }





                }
            }





            cell = new PdfPCell();
            p = new Paragraph("Porque ser GANADOR tiene sus recompensas", font6N);


            p.Alignment = Element.ALIGN_CENTER;
            cell.Padding = 0;
            table.DefaultCell.PaddingTop = 0;
            table.DefaultCell.Padding = 0;

            cell.AddElement(p);


            cell.Border = Rectangle.NO_BORDER;

            table.AddCell(cell);
            table.AddCell(new Paragraph(" ", font));

            //table.AddCell(new Paragraph("GANA GANA+: Porque ser miembro tiene sus recompensas", fontN));
            //table.AddCell(new Paragraph(" ", font));
            table.AddCell(new Paragraph("Tu lealtad y confianza son importantes para nosotros. Al registrarte como GANADOR tendrias los siguientes beneficios:", font6));
            table.AddCell(new Paragraph(" ", font));






            contador = 0;

            foreach (ArticulosPromoTiempo item in venta.almacenados)
            {

                contador++;

                if (contador > 2) break;


                if (venta.mayoreo != null && venta.mayoreo.Count > 0)
                {

                }
                else
                {
                    item.relacionVenta = item.esMayoreo ? 1 : item.relacionVenta;

                }
                decimal precio = 0;
                if (item.esMayoreoRegalo == 1)
                {
                    precio = item.precioMayoreo * item.cantRegalo;
                }
                else
                {
                    precio = item.precioUnitario * item.cantRegalo;
                }
                if (item.cantidadRestante > 0)
                {
                    int cantidad = Convert.ToInt32((item.cantidadPromo - item.cantidadRestante) / item.relacionVenta);

                    string adicional = cantidad > 1 ? " adicionales" : " adicional";
                    string otra = Convert.ToInt32(item.cantRegalo) > 1 ? " otras" : " otra";

                    string precioRegalo = "";
                    if (!item.claveRegalada.StartsWith("XZ"))
                    {
                        precioRegalo = " con valor de $" + precio.ToString("0.00");
                    }

                    string canti = Convert.ToInt32(item.cantRegalo) + " " + item.umRegalo + precioRegalo + " completamente GRATIS. ";
                    string regalo = Convert.ToInt32(item.cantRegalo) > 1 ? canti : precioRegalo + " completamente GRATIS. ";

                    //int randomNumber = new Random().Next(0, 43);


                    //string frase = frases[randomNumber];

                    int conta = frasesList.Count() - 1;
                    string frase = "";
                    if (conta > 0)
                    {

                        int randomNumber = new Random().Next(0, conta);


                        frase = frasesList[randomNumber];

                        frasesList.RemoveAt(randomNumber);
                    }
                    if (cantidad > 0)
                    {

                        if (item.claveArticulo == item.claveRegalada)
                        {
                            table.AddCell(new Paragraph("• " + item.Articulo.ToUpper() + ": Compra " + cantidad + " " + item.umCompre + adicional + " antes del " + item.vigencia.AddDays(1).ToString("dd/MM/yyyy") + " y llevate " + otra + regalo + frase, font6));
                        }
                        else
                        {
                            table.AddCell(new Paragraph("• " + item.Articulo.ToUpper() + ": Compra " + cantidad + " " + item.umCompre + adicional + " antes del " + item.vigencia.AddDays(1).ToString("dd/MM/yyyy") + " y llevate " + Convert.ToInt32(item.cantRegalo) + " " + item.umRegalo + " de " + item.Regalo + precioRegalo + " GRATIS. " + frase, font6));
                        }
                    }

                    //table.AddCell(new Paragraph("● " + item.Articulo.ToUpper() + ": Compra " + cantidad + " " + item.umCompre + adicional+" antes del "+ item.vigencia.AddDays(1).ToString("dd/MM/yyyy"), font));
                    //table.AddCell(new Paragraph("● Compra " + Convert.ToInt32((item.cantidadPromo - item.cantidadRestante))/item.relacionVenta + " " + item.umCompre + " más de " + item.Articulo +" antes del " + item.vigencia.AddDays(1).ToString("dd/MM/yyyy") + " y llevate " + Convert.ToInt32(item.cantRegalo) + " " + item.umRegalo + " de " + item.Regalo, font));

                }
            }

            table.AddCell(new Paragraph(" ", font));
            table.AddCell(new Paragraph("¡ÚNETE A GANA GANA +!", font6N));

            table.AddCell(new Paragraph("Regístrate como ganador de GANA GANA + y empieza a acumular ofertas exclusivas a lo largo del tiempo. Cada compra te acerca a más beneficios y recompensas. No pierdas la oportunidad de ser parte de nuestra comunidad de ganadores.", font6));
            table.AddCell(new Paragraph(" ", font));


            return table;
        }

        private PdfPTable getPieTicket()
        {
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.DefaultCell.PaddingTop = 0;
            table.DefaultCell.Padding = 0;

            table.AddCell(new Paragraph(pieTicket, font));

            return table;
        }

        private PdfPTable createRenglonNormal(String texto, String desc, float width, float[] widths)
        {
            PdfPTable table = new PdfPTable(3);
            table.WidthPercentage = width;
            table.HorizontalAlignment = Element.ALIGN_LEFT;
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.PaddingTop = 0;
            table.DefaultCell.Padding = 0;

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
            table.DefaultCell.Padding = 0;
            table.DefaultCell.PaddingTop = 4;

            if (widths != null)
            {
                table.SetWidths(widths);
            }

            table.AddCell(new Phrase(texto, font));
            table.AddCell(new Phrase("--->$", font));

            Paragraph p = new Paragraph(total.ToString("N"), font);
            p.Alignment = Element.ALIGN_RIGHT;
            PdfPCell cell = new PdfPCell();
            cell.Border = Rectangle.NO_BORDER;
            cell.Padding = 0;

            cell.AddElement(p);
            table.AddCell(cell);

            return table;
        }
        private PdfPTable createRenglonTotalConcurso(String texto, Decimal total, float[] widths)
        {
            PdfPTable table = new PdfPTable(2);
            table.WidthPercentage = 80;
            table.HorizontalAlignment = Element.ALIGN_RIGHT;
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.Padding = 0;
            table.DefaultCell.PaddingTop = 4;

            if (widths != null)
            {
                table.SetWidths(widths);
            }

            table.AddCell(new Phrase(texto, font));
            //table.AddCell(new Phrase("--->$", font));

            Paragraph p = new Paragraph(total.ToString("N"), font);
            p.Alignment = Element.ALIGN_RIGHT;
            PdfPCell cell = new PdfPCell();
            cell.Border = Rectangle.NO_BORDER;
            cell.Padding = 0;

            cell.AddElement(p);
            table.AddCell(cell);

            return table;
        }
    }
}