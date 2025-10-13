using Core.Interfaces.Configuraciones;
using Core.Interfaces.PuntoDeVenta;
using Core.Modelos;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Repositorio.Configuraciones;
using System;
using System.Collections.Generic;
//using System.Drawing;

//using System.Drawing;
using System.Linq;
using System.Text;

namespace GeneradorFormatos.Bancos
{
    class PlantillaTicketPromociones
    {
        Font font;
        FormatoPromociones ticket;
        bool tipoAncho = false;
        IVariablesConfiguracion iVariables;
        bool contactless = false;
        bool usoNip = false;

        String urlImage;
        String urlGana;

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

        public PlantillaTicketPromociones(Font _font, FormatoPromociones _ticket) {
            font = _font;
            ticket = _ticket;
            iVariables = new DAOVariableConfiguracion();
            esImpresoraTicketGrande();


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
            table.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_LEFT;
            table.HorizontalAlignment = Element.ALIGN_LEFT;
            table.WidthPercentage = tipoAncho ? 48 : 33;


            cargarLogo();


            table.AddCell(getHeaderGeneral());
            table.AddCell(obtenerEncabezado());

            table.AddCell(getAlmacenados());
           // table.AddCell(obtenerRespuesta());
            //if (ticket.fueAprobada)
                //table.AddCell(obtenerImporte());
            //table.AddCell(obtenerInformacionCaja());
            //if (ticket.ventaConPuntos)
            //    if (ticket.tipoCopia.Equals("CLIENTE"))
            //        table.AddCell(obtenerPuntos());
            //if(ticket.fueAprobada)
            //table.AddCell(obtenerLeyenda());
            //table.AddCell(obtenerPieTicket());
            

            return table;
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

        private PdfPTable getHeaderGeneral()
        {
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.DefaultCell.PaddingTop = 0;
            table.DefaultCell.Padding = 0;
            Font titleFont = new Font(font.Family, 8.0f + 2f, font.Style);

            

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



            /*********************************/

            //Paragraph p = new Paragraph(asteriscos + " " + tipo + " " + asteriscos, seccionFont);




        }




        private PdfPTable obtenerEncabezado()
        {

            
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            iTextSharp.text.Font fontBanco = new Font(font.Family, font.Size + 2f, Font.BOLD);
            Font fontComercio = new Font(font.Family, font.Size, Font.BOLD);

            table.AddCell(new Paragraph("Abarrotes Casa Vargas Sucursal:"+Sesion.usuario.sucursal,font10N ));
            table.AddCell(new Paragraph("Lista de Promociones acumuladas para el cliente:" +ticket.NumeroCliente,font10N));
            table.AddCell(new Paragraph("Fecha de consulta:"+DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") , font10N));
            //table.AddCell(new Paragraph("Sucursal " + Sesion.usuario.idSucursal + " " + Sesion.usuario.sucursal, fontComercio));
            //table.AddCell(new Paragraph(ticket.dir1));
            //table.AddCell(new Paragraph(ticket.dir2,font));
            //table.AddCell(new Paragraph(ticket.dir3,font));
            ////table.AddCell(new Paragraph("Direccion Ejemplo", font));
            //table.AddCell(new Paragraph("    ", font));
            //table.AddCell(new Paragraph("NEGOCIO " + ticket.numAfiliacion));
            //table.AddCell(new Paragraph("TERMINAL 7V " +ticket.idTerminal));
            //table.AddCell(new Paragraph("    ", font));
            //table.AddCell(new Paragraph(ticket.FechaHora, font));
            //table.AddCell(new Paragraph("    ", font));
            //table.AddCell(new Paragraph("VENTA"));
            //table.AddCell(new Paragraph("    ", font));






            //if (ticket.nombreTipoTarjeta != null) { 

            
            //    table.AddCell(new Paragraph("Alabel: " + ticket.nombreTipoTarjeta, font));
            //table.AddCell(new Paragraph("Aprnam: " + ticket.NombreChipTarjeta, font));
            //table.AddCell(new Paragraph("ARQC: " + ticket.arqc, font));
            //table.AddCell(new Paragraph("AID: " + ticket.Aid, font));
            //}


            //table.AddCell(new Paragraph(ticket.IdTarjetaNombre, font));

            ///*Contactless*/

            //if (contactless)
            //{
            //    table.AddCell(new Paragraph("FII: "+ticket.FII, font));
            //    table.AddCell(new Paragraph("@ctls", font));
            //}
            


            ///*Contactless*/




            //table.AddCell(new Paragraph("%**** **** ****"+ ticket.NumTdc.Substring(ticket.NumTdc.Length-4), font));
            //table.AddCell(new Paragraph("    ", font));
            //table.AddCell(new Paragraph("AUT: " + ticket.NAutorizacion, font));
            //table.AddCell(new Paragraph("    ", font));
            //table.AddCell(new Paragraph("N. Seguimiento: " + ticket.IdMultipay, font));
            //table.AddCell(new Paragraph("    ", font));

            //table.AddCell(new Paragraph("MONTO: $" + ticket.Monto, font));

            //if(ticket.CashbackMonto!=null && ticket.CashbackMonto>0)
            //{
            //    table.AddCell(new Paragraph("RETIRO: $" + ticket.CashbackMonto, font));
            //    table.AddCell(new Paragraph("TOTAL: $" + Math.Round( ticket.Monto+ticket.CashbackMonto,2), font));
            //}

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
            //Font seccionFont = new Font(font.Family, font.Size + 1f, font.Style);

            PdfPCell cell = new PdfPCell();
            //Paragraph p = new Paragraph(asteriscos + " GANA GANA+ " + asteriscos, seccionFont);
            //cell = new PdfPCell();
            Paragraph p = new Paragraph();




 new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 9, iTextSharp.text.Font.BOLD);

            cell = new PdfPCell();
            p = new Paragraph("Porque ser GANADOR tiene sus recompensas(" + ticket.NumeroCliente + ")", font6N);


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
            table.AddCell(new Paragraph("Tu lealtad y confianza son importantes para nosotros. Queremos que aproveches estas ofertas exclusivas antes de que se terminen:", font6));
            table.AddCell(new Paragraph(" ", font));
            

            foreach (PromocionTiempo item in ticket.Promociones)
            {
                
                
               
                    int cantidad = item.Resta;

                    string adicional = cantidad > 1 ? " adicionales" : " adicional";
                    string otra = Convert.ToInt32(item.CantidadPromo) > 1 ? " otras" : " otra";

                    string precioRegalo = "";
                    if (!item.Regalo.StartsWith("XZ"))
                    {
                        precioRegalo = " con valor de $" + item.Precio.ToString("0.00");
                    }
                    string canti = Convert.ToInt32(item.CantidadPromo) + " " + item.UnidadRegalo + precioRegalo + " completamente GRATIS. ";
                    string regalo = Convert.ToInt32(item.CantidadPromo) > 1 ? canti : precioRegalo + " completamente GRATIS. ";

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

                        if (item.Clave == item.Regalo)
                        {
                            table.AddCell(new Paragraph("• " + item.Descripcion.ToUpper() + ": Compra " + cantidad + " " + item.unidad + adicional + " antes del " + item.Vigencia.AddDays(1).ToString("dd/MM/yyyy") + " y llevate " + otra + regalo + frase, font6));
                        }
                        else
                        {
                            table.AddCell(new Paragraph("• " + item.Descripcion.ToUpper() + ": Compra " + cantidad + " " + item.unidad + adicional + " antes del " + item.Vigencia.AddDays(1).ToString("dd/MM/yyyy") + " y llevate " + Convert.ToInt32(item.CantidadPromo) + " " + item.UnidadRegalo + " de " + item.DescripcionRegalo + precioRegalo + " GRATIS. " + frase, font6));
                        }
                    }

                    //table.AddCell(new Paragraph("● " + item.Articulo.ToUpper() + ": Compra " + cantidad + " " + item.umCompre + adicional+" antes del "+ item.vigencia.AddDays(1).ToString("dd/MM/yyyy"), font));
                    //table.AddCell(new Paragraph("● Compra " + Convert.ToInt32((item.cantidadPromo - item.cantidadRestante))/item.relacionVenta + " " + item.umCompre + " más de " + item.Articulo +" antes del " + item.vigencia.AddDays(1).ToString("dd/MM/yyyy") + " y llevate " + Convert.ToInt32(item.CantidadPromo) + " " + item.umRegalo + " de " + item.Regalo, font));

                
            }

            table.AddCell(new Paragraph(" ", font));
            table.AddCell(new Paragraph("¿Cómo obtener estos beneficios?", font6N));

            table.AddCell(new Paragraph("Presenta tu número GANA GANA + en tu siguiente compra y accede a beneficios que solo ofrecemos a nuestros ganadores GANA GANA.", font6));
            table.AddCell(new Paragraph(" ", font));

            //table.AddCell(new Paragraph("¿Cómo obtener estos beneficios?", fontN));

            //table.AddCell(new Paragraph("Presenta tu número GANA GANA + en tu siguiente compra y accede a beneficios que solo ofrecemos a nuestros ganadores GANA GANA.", font));
            //table.AddCell(new Paragraph(" ", font));

            //cell = new PdfPCell();

            //p = new Paragraph(ast, font6);
            //p.Alignment = Element.ALIGN_CENTER;
            //cell.Padding = 0;
            //table.DefaultCell.PaddingTop = 1;
            //table.DefaultCell.Padding = 0;
            //cell.AddElement(p);
            //cell.Border = Rectangle.NO_BORDER;
            //table.AddCell(cell);

            return table;
        }








        //private PdfPTable obtenerLeyenda() {
        //    PdfPTable table = new PdfPTable(1);
        //    table.DefaultCell.Border = Rectangle.NO_BORDER;
        //    table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
        //    table.AddCell(new Paragraph("    ", font));

        //    if (ticket.meses == 1)
        //    {
        //        table.AddCell(new Paragraph("COMPRA NORMAL", font));
        //    }
        //    else
        //    {
                
        //        table.AddCell(new Paragraph(ticket.meses+ " MESES SIN INTERESES", font));
        //    }
            
        //    table.AddCell(new Paragraph("    ", font));
        //    table.AddCell(new Paragraph("    ", font));

        //    //table.AddCell(new Paragraph("FIRMA: _______________________", font));


        //    /*Contactless*/

        //    if (contactless)
        //    {
        //        //table.AddCell(new Paragraph("FII: " + ticket.FII, font));
        //        //table.AddCell(new Paragraph("@ctls", font));

        //        if (ticket.Monto < 250)
        //        {
        //            table.AddCell(new Paragraph("AUTORIZADO SIN FIRMA", font));
        //        }
        //        else
        //        {
        //            table.AddCell(new Paragraph("FIRMA: _______________________", font));
        //        }
        //    }
        //    else
        //    {
        //        if (ticket.UsoNip)
        //        {
        //            table.AddCell(new Paragraph("AUTORIZADO CON FIRMA ELECTRONICA", font));
        //        }
        //        else
        //        {
        //            table.AddCell(new Paragraph("FIRMA: _______________________", font));
        //        }

        //    }



        //    /*Contactless*/

        //    table.AddCell(new Paragraph(ticket.idTermInter, font));

        //    table.AddCell(new Paragraph("________________________________________", font));

        //    table.AddCell(new Paragraph("CUBRIRE INCONDICIONALMENTE", font));
        //    table.AddCell(new Paragraph("EL TOTAL DE ESTE PAGARE A", font));
        //    table.AddCell(new Paragraph("LA ORDEN DEL EMISOR SEGÚN", font));
        //    table.AddCell(new Paragraph("CONTRATO DE DONDE DERIVA", font));
        //    table.AddCell(new Paragraph("ESTA TARJETA Y DICHO", font));
        //    table.AddCell(new Paragraph("PAGARE", font));
        //    table.AddCell(new Paragraph("NEGOCIABLE UNICAMENTE CON", font));
        //    table.AddCell(new Paragraph("INSTITUCIONES BANCARIAS", font));



        //    table.AddCell(new Paragraph("________________________________________", font));


        //    return table;
        //}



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
            //table.DefaultCell.Border = Rectangle.NO_BORDER;
            //table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            //table.AddCell(new Paragraph("    ", font));

            //if (ticket.meses == 1)
            //{
            //    table.AddCell(new Paragraph("COMPRA NORMAL", font));
            //}
            //else
            //{

            //    table.AddCell(new Paragraph(ticket.meses + " MESES SIN INTERESES", font));
            //}
            //table.AddCell(new Paragraph("    ", font));
            //table.AddCell(new Paragraph("    ", font));
            //table.AddCell(new Paragraph("FIRMA: _______________________", font));
            //table.AddCell(new Paragraph(ticket.idTermInter, font));

            //table.AddCell(new Paragraph("________________________________________", font));

            //table.AddCell(new Paragraph("CUBRIRE INCONDICIONALMENTE", font));
            //table.AddCell(new Paragraph("EL TOTAL DE ESTE PAGARE A", font));
            //table.AddCell(new Paragraph("LA ORDEN DEL EMISOR SEGÚN", font));
            //table.AddCell(new Paragraph("CONTRATO DE DONDE DERIVA", font));
            //table.AddCell(new Paragraph("ESTA TARJETA Y DICHO", font));
            //table.AddCell(new Paragraph("PAGARE", font));
            //table.AddCell(new Paragraph("NEGOCIABLE UNICAMENTE CON", font));
            //table.AddCell(new Paragraph("INSTITUCIONES BANCARIAS", font));



            //table.AddCell(new Paragraph("________________________________________", font));


            return table;
        }

        private PdfPTable obtenerEncabezadoReimpresion()
        {
            PdfPTable table = new PdfPTable(1);
            //table.DefaultCell.Border = Rectangle.NO_BORDER;
            //table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            //Font fontBanco = new Font(font.Family, font.Size + 2f, Font.BOLD);
            //Font fontComercio = new Font(font.Family, font.Size, Font.BOLD);

            //table.AddCell(new Paragraph("SERVICIOS DE PAGO"));
            //table.AddCell(new Paragraph("Operado por EVO Payments International"));
            //table.AddCell(new Paragraph("    ", font));
            ////table.AddCell(new Paragraph("Sucursal " + Sesion.usuario.idSucursal + " " + Sesion.usuario.sucursal, fontComercio));
            ////table.AddCell(new Paragraph("Negocio Ejemplo"));
            ////table.AddCell(new Paragraph("Direccion Ejemplo", font));
            //table.AddCell(new Paragraph(ticket.dir1));
            //table.AddCell(new Paragraph(ticket.dir2,font));
            //table.AddCell(new Paragraph(ticket.dir3, font));
            //table.AddCell(new Paragraph("    ", font));
            //table.AddCell(new Paragraph("NEGOCIO " + ticket.numAfiliacion));
            //table.AddCell(new Paragraph("TERMINAL 7V " + ticket.idTerminal));
            //table.AddCell(new Paragraph("    ", font));
            //table.AddCell(new Paragraph(ticket.FechaHora, font));
            //table.AddCell(new Paragraph("    ", font));
            //table.AddCell(new Paragraph("REIMPRESION"));
            //table.AddCell(new Paragraph("VENTA"));
            //table.AddCell(new Paragraph("    ", font));

            ////table.AddCell(new Paragraph("Alabel: " + ticket.nombreTipoTarjeta, font));
            ////table.AddCell(new Paragraph("Aprnam: " + ticket.NombreChipTarjeta, font));
            ////table.AddCell(new Paragraph("ARQC: " + ticket.arqc, font));
            ////table.AddCell(new Paragraph("AID: " + ticket.Aid, font));
            //table.AddCell(new Paragraph(ticket.IdTarjetaNombre, font));
            ///*Contactless*/

            //if (contactless)
            //{
            //    table.AddCell(new Paragraph("FII: " + ticket.FII, font));
            //    table.AddCell(new Paragraph("@ctls", font));
            //}



            ///*Contactless*/
            //table.AddCell(new Paragraph("%**** **** ****" + ticket.NumTdc.Substring(ticket.NumTdc.Length - 4), font));
            //table.AddCell(new Paragraph("    ", font));
            //table.AddCell(new Paragraph("AUT: " + ticket.NAutorizacion, font));
            //table.AddCell(new Paragraph("    ", font));
            //table.AddCell(new Paragraph("N. Seguimiento: " + ticket.IdMultipay, font));
            //table.AddCell(new Paragraph("    ", font));

            //table.AddCell(new Paragraph("MONTO: $" + ticket.Monto, font));
            //if (ticket.CashbackMonto != null && ticket.CashbackMonto > 0)
            //{
            //    table.AddCell(new Paragraph("RETIRO: $" + ticket.CashbackMonto, font));
            //    table.AddCell(new Paragraph("TOTAL: $" + Math.Round(ticket.Monto + ticket.CashbackMonto, 2), font));
            //}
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
