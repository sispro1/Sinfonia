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
    public class PlantillaVenta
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
        Decimal total;
        Decimal totalAhorro;
        string[] frases;
        String urlGana;



        List<String> frasesList;

        bool entroAhorro = false;
        List<FormatoVentaDetalle> lstSuperSinNestle, lstMayoreoSinNestle, lstSuperNestle, lstMayoreoNestle;

        public PlantillaVenta(FormatoVenta venta, Font font)
        {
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

            urlImage = "C:/Ejecutable/Logo-ACV.png";
        }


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


            table.AddCell(getHeaderGeneral());
            table.AddCell(getHeaderSucursal());
            table.AddCell(getInfoVenta());


            if ((venta.concursoActivoNestle && venta.intentos > 0))
            {
                obtenerListas();
                venta.super = lstSuperSinNestle;
                venta.mayoreo = lstMayoreoSinNestle;





                if ((venta.super != null && venta.super.Count > 0) || (lstSuperNestle != null && lstSuperNestle.Count > 0))
                {

                    getArticulosNestle(Sesion.usuario.idTipoCaja == 6 || Sesion.usuario.idTipoCaja == 7 ? "SUPER" : "SUPER", venta.super, false, table, lstSuperNestle);
                }

                if ((venta.mayoreo != null && venta.mayoreo.Count > 0) || (lstMayoreoNestle != null && lstMayoreoNestle.Count > 0))
                {
                    getArticulosNestle(Sesion.usuario.idTipoCaja == 6 || Sesion.usuario.idTipoCaja == 7 ? "MAYOREO" : "MAYOREO", venta.mayoreo, true, table, lstMayoreoNestle);
                }

            }
            else
            {
                if (venta.super != null && venta.super.Count > 0)
                {

                    getArticulos(Sesion.usuario.idTipoCaja == 6 || Sesion.usuario.idTipoCaja == 7 ? "SUPER" : "SUPER", venta.super, false, table);
                }

                if (venta.mayoreo != null && venta.mayoreo.Count > 0)
                {
                    getArticulos(Sesion.usuario.idTipoCaja == 6 || Sesion.usuario.idTipoCaja == 7 ? "MAYOREO" : "MAYOREO", venta.mayoreo, true, table);
                }

            }

            if (venta.combos != null && venta.combos.Count > 0)
            {

                getArticulosCombo("COMBOS", venta.combos, false, table);
            }

            if (venta.promociones != null && venta.promociones.Count > 0)
            {
                getArticulosPromociones(table);
            }


            table.AddCell(getTotales());

            if (totalAhorro > 0)
            {
                if (venta.ahorroGana > 0)
                {
                    table.AddCell(getAhorroGana());
                    entroAhorro = true;
                }
                else
                {
                    table.AddCell(getAhorro());
                    entroAhorro = true;
                }

                
            }
            else if(venta.ahorroGana > 0)
            {
                table.AddCell(getAhorroGana());
                entroAhorro = true;
            }

            if ((venta.almacenados != null && venta.almacenados.Count > 0)|| (venta.promoDefault != null && venta.promoDefault.Count > 0))
            {


                int cont = (from a in venta.almacenados
                            where a.cantidadRestante > 0
                            select a).Count();

                cont+= (from a in venta.promoDefault
                        where a.cantidadPromo > 0
                        select a).Count();

                if (cont > 0)
                {
                    if (venta.idClienteCRM > 0)
                    {
                        table.AddCell(getAlmacenados());
                    }
                    else
                    {
                        table.AddCell(getAlmacenadosSinCliente());
                    }

                }
            }


            if (venta.concursoActivo)
            {
                // aniversario
                table.AddCell(getConcurso());
                //if (venta.intentos > 0)
                   // table.AddCell(getConcursoMes());
            }



            if (venta.concursoActivoNestle && !venta.concursoActivo)
            {
                table.AddCell(getConcursoNestle());
            }

            table.AddCell(getFooter());

            if (!pieTicket.Equals(""))
            {
                table.AddCell(getPieTicket());
            }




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
            string textoOp = ""; //venta.intentos > 1 ? "OPORTUNIDADES" : "OPORTUNIDAD";
            Font titleFont1 = new Font(font.Family, 8.0f + 2f, font.Style);
            String asteriscos = "* * * * * * * * * * * * * * * * * * * * * * * * * * * * * ";

            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.DefaultCell.PaddingTop = 2;


            if (!entroAhorro) table.AddCell(new Paragraph(asteriscos, titleFont1));
            table.AddCell(new Paragraph(mensaje, font));
            table.AddCell(new Paragraph(pie, font));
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
            table.AddCell(new Paragraph("ABARROTES CASA VARGAS S.A. DE C.V.", font));
            table.AddCell(new Paragraph("C.P. 07300 RFC: ACV850817FR6", font));
            table.AddCell(new Paragraph("SUCURSAL " + venta.sucursal, font));
            table.AddCell(new Paragraph(venta.direccionSucursal, font));
            table.AddCell(new Paragraph("C.P. " + venta.cpSucursal + ", TEL: " + venta.telefonoSucursal, font));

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

            cell.AddElement(new Paragraph("" + fecha.fechaEnTexto(), font));
            cell.AddElement(createRenglonNormal("Nota de Venta", venta.folioVenta, 100, widths));
            cell.AddElement(createRenglonNormal("Cajero", venta.cajero, 100, widths));
            cell.AddElement(createRenglonNormal("Fecha", fecha.ToString("dd-MM-yyyy"), 100, widths));
            cell.AddElement(createRenglonNormal("Hora", fecha.ToString("HH:mm:ss"), 100, widths));
            table.AddCell(cell);

            return table;
        }

        private PdfPTable getArticulos(String tipo, List<FormatoVentaDetalle> ventas, bool esMayoreo, PdfPTable table)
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


                    if (item.precio_original != item.precio)
                    {

                        decimal ahorro = (item.piezas * item.precio_original) - (item.piezas * item.precio);
                        totalAhorro += ahorro;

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
            cell.Border = Rectangle.BOTTOM_BORDER;

            header.AddCell(cell);
            table.AddCell(header);

            List<string> list = new List<string>();

            list = (from lin in ventas
                    select lin.claveCombo).Distinct().ToList();


            Font titleFont = new Font(font.Family, 8.0f, iTextSharp.text.Font.BOLD);

            foreach (string s in list.OrderBy(x => x))
            {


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


                    if (item.precio_original != item.precio)
                    {
                        decimal ahorro = (item.piezas * item.precio_original) - (item.piezas * item.precio);
                        totalAhorro += ahorro;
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


                    if (item.precio_original != item.precio)
                    {

                        decimal ahorro = (item.piezas * item.precio_original) - (item.piezas * item.precio);
                        totalAhorro += ahorro;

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

                if (item.clave.Substring(0, 3) != "TEL")
                {
                    table.AddCell(new Paragraph(item.clave + "   P.Sug. $ " + item.precioSugerido.ToString("N") + " " + item.unidad, font));
                }
                else
                {
                    table.AddCell(new Paragraph(item.clave, font));
                }

                table.AddCell(new Paragraph(item.descripcion, font));


                if (item.precio_original != item.precio)
                {

                    decimal ahorro = (item.piezas * item.precio_original) - (item.piezas * item.precio);

                    totalAhorro += ahorro;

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

            table.AddCell(cell);

            return table;
        }


        private PdfPTable getArticulosPromociones(PdfPTable table)
        {
            Font seccionFont = new Font(font.Family, font.Size + 1f, font.Style);
            PdfPCell cell = new PdfPCell();
            cell.Padding = 0;
            Paragraph p = new Paragraph("* * * * * * * * * PROMOCIONES * * * * * * * * *", seccionFont);
            p.Alignment = Element.ALIGN_CENTER;

            cell.AddElement(p);

            cell.Border = Rectangle.NO_BORDER;
            cell.Padding = 0;
            table.DefaultCell.PaddingTop = 0;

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

            float[] widths = { 25, 5, 70 };

            foreach (var item in venta.promociones)
            {
                PdfPCell temp = new PdfPCell();
                cell.Padding = 0;
                p = new Paragraph(item.descripcion + " " + item.clave, font);
                p.Alignment = Element.ALIGN_LEFT;

                temp.AddElement(p);

                temp.Border = Rectangle.NO_BORDER;
                temp.Padding = 0;

                table.AddCell(temp);

                p = new Paragraph(item.piezas.ToString("N") + " " + item.unidad, font);
                p.Alignment = Element.ALIGN_RIGHT;
                cell = new PdfPCell();
                cell.Padding = 0;

                cell.AddElement(p);

                cell.Border = Rectangle.NO_BORDER;

                table.AddCell(cell);
            }

            return table;
        }

        private PdfPTable getTotales()
        {
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Padding = 0;
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            float[] widths = { 40, 20, 40 };
            PdfPCell cell = new PdfPCell();
            cell.Padding = 0;

            cell.AddElement(createRenglonTotal("Total", Math.Round(venta.total, 2), widths));

            Decimal cashback = 0;
            foreach (var item in venta.formasPago)
            {
                if (item.Key != "Cashback")
                    cell.AddElement(createRenglonTotal(item.Key, item.Value, widths));
                else
                    cashback = cashback + (item.Value * -1);

            }

            cell.AddElement(createRenglonTotal("Cambio", (venta.cambio < 0 ? venta.cambio * -1 : venta.cambio), widths));
            cell.AddElement(createRenglonTotal("IVA", venta.iva, widths));
            cell.AddElement(createRenglonTotal("IEPS", venta.ieps, widths));


            if (cashback > 0)
            {
                cell.AddElement(createRenglonTotal("CASHBACK", cashback, widths));
            }

            cell.Border = Rectangle.NO_BORDER;

            table.AddCell(cell);

            cell = new PdfPCell();
            cell.Padding = 2;
            widths = new float[] { 50, 10, 40 };

            table.AddCell(new Phrase(venta.total.toWords(), font));
            cell.AddElement(createRenglonNormal("Unidades", venta.unidades.ToString("N"), 50, widths));
            cell.AddElement(createRenglonNormal("Articulos", venta.articulos.ToString("N"), 50, widths));

            cell.Border = Rectangle.NO_BORDER;

            table.AddCell(cell);

            return table;
        }

        private PdfPTable getFooter()
        {
            PdfPTable table = new PdfPTable(1);
            iTextSharp.text.Font fontN = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 9, iTextSharp.text.Font.BOLD);


            int conta = frasesList.Count() - 1;
            string frase = "";
            if (conta > 0)
            {

                int randomNumber = new Random().Next(0, conta);


                 frase= frasesList[randomNumber];

                frasesList.RemoveAt(randomNumber);
            }

            String agradecimiento = "¡Gracias por tu compra y por ser parte de Casa Vargas!";
            String pie = "POR FAVOR, REVISE SU MERCANCIA YA QUE NO SE ACEPTAN DEVOLUCIONES NI RECLAMACIONES";
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.DefaultCell.PaddingTop = 10;
            table.AddCell(new Paragraph(agradecimiento, fontN));
            table.AddCell(new Paragraph(pie, font));

            return table;
        }

        private PdfPTable getAhorro()
        {
            bool envioRegistro = false;
            string textoRegistro = "";


            Font titleFont1 = new Font(font.Family, 8.0f + 2f, font.Style);
            Font titleFont2 = new Font(font.Family, 10f, font.Style);

            String asteriscos = "* * * * * * * * * * * * * * * * * * * * * * * * * * * * * ";



            string leyenda = "Abarrotes Casa Vargas, donde tus ahorros cuentan Hoy ahorras:";
            string leyenda2 = "$" + Math.Round(totalAhorro, 2);

            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.DefaultCell.PaddingTop = 2;
            table.AddCell(new Paragraph(asteriscos, titleFont1));
            table.AddCell(new Paragraph(leyenda, titleFont2));
            table.AddCell(new Paragraph(leyenda2, titleFont2));

            if (!venta.concursoActivo)
                table.AddCell(new Paragraph(asteriscos, titleFont1));

            return table;
        }


        private PdfPTable getAhorroGana()
        {
            bool envioRegistro = false;
            string textoRegistro = "";


            Font titleFont1 = new Font(font.Family, 8.0f + 2f, iTextSharp.text.Font.BOLD);
            Font titleFont2 = new Font(font.Family, 12f, iTextSharp.text.Font.BOLD);
            Font titleFont3 = new Font(font.Family, 11.5f, iTextSharp.text.Font.BOLD);

            String asteriscos = "* * * * * * * * * * * * * * * * * * * * * * * * * * * * * ";



            string leyenda = "Ser GANA GANA tiene sus recompensas, Hoy Ahorraste:";
            string leyenda2 = "$" + Math.Round(venta.ahorroGana, 2);

            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.DefaultCell.PaddingTop = 2;
            table.AddCell(new Paragraph(asteriscos, titleFont1));
            table.AddCell(new Paragraph(leyenda, titleFont3));
            table.AddCell(new Paragraph(leyenda2, titleFont2));

            if (!venta.concursoActivo)
                table.AddCell(new Paragraph(asteriscos, titleFont1));

            return table;
        }


        private PdfPTable getConcurso()
        {
            bool envioRegistro = false;
            string textoRegistro = "";

            Font titleFont = new Font(font.Family, 4.0f + 2f, font.Style);

            // string region = "REGION: "+venta.region;
            string agradecimiento = "39 ANIVERSARIO CASA VARGAS";
            string agradecimiento2 = "CELEBRANDO CON RITMO";


            if (venta.registroTicket)
            {
                textoRegistro = "DEBERÁS REGISTRAR ESTE TICKET EN https://abarrotescasavargas.mx/39aniversario/";
            }
            else
            {
                textoRegistro = "DEBERÁS REGISTRAR ESTE TICKET EN https://abarrotescasavargas.mx/39aniversario/ PASADAS 24 HORAS DESPUES DE LA FECHA DE COMPRA DE ESTE TICKET";
            }

            string textoOp = ""; //venta.intentos > 1 ? "OPORTUNIDADES" : "OPORTUNIDAD";
            Font titleFont1 = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 9, iTextSharp.text.Font.BOLD);

            //iTextSharp.text.Font font = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 9, iTextSharp.text.Font.NORMAL);
            String asteriscos = "* * * * * * * * * * * * * * * * * * * * * * * * * * * * * ";
            String pie = "";
            if (venta.intentos > 0)
                pie = "PARA OBTENER: '" + venta.intentos + "' BOLETO(S) ELECTRONICO(S).";
            else
                pie = "PARA OBTENER UN SALDO ACUMULABLE DE: $" + venta.totalConcurso + "";

            string leyenda = "ESTE TICKET POR SI MISMO NO ES UN BOLETO DE PARTICIPACIÓN, PARA PARTICIPAR DEBERÁS REGISTRARLO EN EL SITIO WEB.";
            string leyenda2 = "CUALQUIER TICKET REGISTRADO EN EL SITIO WEB  QUE SEA CANCELADO QUEDARÁ AUTOMATICAMENTE DESCALIFICADO.";
            string leyenda3 = "EL TICKET DE COMPRA ES UNO DE LOS REQUISITOS INDISPENSABLES PARA REALIZAR CUALQUIER ACLARACIÓN AL ORGANIZADOR Y/O PARA RECLAMAR LA ENTREGA DE UN INCENTIVO , CONSERVELO.";
            string leyenda4 = "VIGENCIA HASTA EL 31/OCT/2024 A LAS 23:59:59 HRS";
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
            table.AddCell(new Paragraph(pie, font));
            table.AddCell(new Paragraph(leyenda, font));
            table.AddCell(new Paragraph(leyenda2, font));
            table.AddCell(new Paragraph(leyenda3, font));
            table.AddCell(new Paragraph(leyenda4, font));
            table.AddCell(new Paragraph(leyenda5, font));
            table.AddCell(new Paragraph(asteriscos, titleFont1));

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




            //bool envioRegistro = false;
            //string textoRegistro = "";

            //Font titleFont = new Font(font.Family, 4.0f + 2f, font.Style);

            //// string region = "REGION: "+venta.region;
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

            //string textoOp = ""; //venta.intentos > 1 ? "OPORTUNIDADES" : "OPORTUNIDAD";
            //Font titleFont1 = new Font(font.Family, 8.0f + 2f, font.Style);
            //String asteriscos = "* * * * * * * * * * * * * * * * * * * * * * * * * * * * * ";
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

            //PdfPTable table = new PdfPTable(1);
            //table.DefaultCell.Border = Rectangle.NO_BORDER;
            //table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            //table.DefaultCell.PaddingTop = 2;


            //table.AddCell(new Paragraph(asteriscos, titleFont1));
            //// table.AddCell(new Paragraph(region, font));
            //table.AddCell(new Paragraph(agradecimiento, font));
            //table.AddCell(new Paragraph(agradecimiento2, font));
            //table.AddCell(new Paragraph(textoRegistro, font));
            //table.AddCell(new Paragraph(pie, font));
            //table.AddCell(new Paragraph(leyenda, font));
            //table.AddCell(new Paragraph(leyenda2, font));
            //table.AddCell(new Paragraph(leyenda3, font));
            //table.AddCell(new Paragraph(leyenda4, font));
            //table.AddCell(new Paragraph(leyenda5, font));
            //table.AddCell(new Paragraph(asteriscos, titleFont1));

            //return table;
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
            Font seccionFont = new Font(font.Family, font.Size + 1f, font.Style);

            PdfPCell cell = new PdfPCell();
            //Paragraph p = new Paragraph(asteriscos + " GANA GANA+ " + asteriscos, seccionFont);
            //cell = new PdfPCell();
            Paragraph p = new Paragraph();

            if (!entroAhorro)
            {
                 p = new Paragraph(ast, seccionFont);
                p.Alignment = Element.ALIGN_CENTER;
                cell.Padding = 0;
                table.DefaultCell.PaddingTop = 1;
                table.DefaultCell.Padding = 0;
                cell.AddElement(p);
                cell.Border = Rectangle.NO_BORDER;
                table.AddCell(cell);
            }


            iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(urlGana);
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


             cell = new PdfPCell();
            cell.Border = Rectangle.NO_BORDER;
            cell.Padding = 0;

            cell.AddElement(imagen);
            table.AddCell(cell);

            iTextSharp.text.Font fonts = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 6, iTextSharp.text.Font.NORMAL);
            iTextSharp.text.Font fontN = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 9, iTextSharp.text.Font.BOLD);

            cell = new PdfPCell();
             p = new Paragraph("Porque ser GANADOR tiene sus recompensas("+venta.nombreClienteCRM+")", fontN);
            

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
            table.AddCell(new Paragraph("Tu lealtad y confianza son importantes para nosotros. Queremos que aproveches estas ofertas exclusivas antes de que se terminen:", font));
            table.AddCell(new Paragraph(" ", font));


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
                        table.AddCell(new Paragraph("• " + item.Articulo.ToUpper() + ": Compra " + cantidad + " " + item.umCompre + adicional + " antes del " + item.vigencia.AddDays(1).ToString("dd/MM/yyyy") + " y llevate " + otra + regalo + frase, font));
                    }
                    else
                    {
                        table.AddCell(new Paragraph("• " + item.Articulo.ToUpper() + ": Compra " + cantidad + " " + item.umCompre + adicional + " antes del " + item.vigencia.AddDays(1).ToString("dd/MM/yyyy") + " y llevate " + Convert.ToInt32(item.cantRegalo) + " " + item.umRegalo + " de " + item.Regalo + precioRegalo + " GRATIS. " + frase, font));
                    }

                    //table.AddCell(new Paragraph("● " + item.Articulo.ToUpper() + ": Compra " + cantidad + " " + item.umCompre + adicional+" antes del "+ item.vigencia.AddDays(1).ToString("dd/MM/yyyy"), font));
                    //table.AddCell(new Paragraph("● Compra " + Convert.ToInt32((item.cantidadPromo - item.cantidadRestante))/item.relacionVenta + " " + item.umCompre + " más de " + item.Articulo +" antes del " + item.vigencia.AddDays(1).ToString("dd/MM/yyyy") + " y llevate " + Convert.ToInt32(item.cantRegalo) + " " + item.umRegalo + " de " + item.Regalo, font));

                }
            }


            contador = venta.promoDefault.Count>2?2:0;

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
                if (item.esMayoreoRegalo==1)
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
                    string otra= Convert.ToInt32(item.cantRegalo) > 1 ? " otras" : " otra";

                    string precioRegalo = "";
                    if (!item.claveRegalada.StartsWith("XZ"))
                    {
                        precioRegalo = " con valor de $" + precio.ToString("0.00");
                    }
                    string canti = Convert.ToInt32(item.cantRegalo) + " " + item.umRegalo+precioRegalo+ " completamente GRATIS. ";
                    string regalo= Convert.ToInt32(item.cantRegalo)>1? canti : precioRegalo+ " completamente GRATIS. ";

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
                            table.AddCell(new Paragraph("• " + item.Articulo.ToUpper() + ": Compra " + cantidad + " " + item.umCompre + adicional + " antes del " + item.vigencia.AddDays(1).ToString("dd/MM/yyyy") + " y llevate " + otra + regalo + frase, font));
                        }
                        else
                        {
                            table.AddCell(new Paragraph("• " + item.Articulo.ToUpper() + ": Compra " + cantidad + " " + item.umCompre + adicional + " antes del " + item.vigencia.AddDays(1).ToString("dd/MM/yyyy") + " y llevate " + Convert.ToInt32(item.cantRegalo) + " " + item.umRegalo + " de " + item.Regalo + precioRegalo + " GRATIS. " + frase, font));
                        }
                    }

                    //table.AddCell(new Paragraph("● " + item.Articulo.ToUpper() + ": Compra " + cantidad + " " + item.umCompre + adicional+" antes del "+ item.vigencia.AddDays(1).ToString("dd/MM/yyyy"), font));
                    //table.AddCell(new Paragraph("● Compra " + Convert.ToInt32((item.cantidadPromo - item.cantidadRestante))/item.relacionVenta + " " + item.umCompre + " más de " + item.Articulo +" antes del " + item.vigencia.AddDays(1).ToString("dd/MM/yyyy") + " y llevate " + Convert.ToInt32(item.cantRegalo) + " " + item.umRegalo + " de " + item.Regalo, font));

                }
            }

            table.AddCell(new Paragraph(" ", font));
            table.AddCell(new Paragraph("¿Cómo obtener estos beneficios?", fontN));

            table.AddCell(new Paragraph("Presenta tu número GANA GANA + en tu siguiente compra y accede a beneficios que solo ofrecemos a nuestros ganadores GANA GANA.", font));
            table.AddCell(new Paragraph(" ", font));

            //table.AddCell(new Paragraph("¿Cómo obtener estos beneficios?", fontN));

            //table.AddCell(new Paragraph("Presenta tu número GANA GANA + en tu siguiente compra y accede a beneficios que solo ofrecemos a nuestros ganadores GANA GANA.", font));
            //table.AddCell(new Paragraph(" ", font));

            cell = new PdfPCell();
            
            p = new Paragraph(ast, seccionFont);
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
            Font seccionFont = new Font(font.Family, font.Size + 1f, font.Style);

            PdfPCell cell = new PdfPCell();
            //Paragraph p = new Paragraph(asteriscos + " GANA GANA+ " + asteriscos, seccionFont);
            //cell = new PdfPCell();

            Paragraph p = new Paragraph(ast, seccionFont);
            p.Alignment = Element.ALIGN_CENTER;
            cell.Padding = 0;
            table.DefaultCell.PaddingTop = 1;
            table.DefaultCell.Padding = 0;
            cell.AddElement(p);
            cell.Border = Rectangle.NO_BORDER;
            table.AddCell(cell);


            iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(urlGana);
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


            cell = new PdfPCell();
            cell.Border = Rectangle.NO_BORDER;
            cell.Padding = 0;

            cell.AddElement(imagen);
            table.AddCell(cell);

            iTextSharp.text.Font fonts = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 6, iTextSharp.text.Font.NORMAL);
            iTextSharp.text.Font fontN = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 9, iTextSharp.text.Font.BOLD);

            cell = new PdfPCell();
            p = new Paragraph("Porque ser GANADOR tiene sus recompensas", fontN);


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
            table.AddCell(new Paragraph("Tu lealtad y confianza son importantes para nosotros. Al registrarte como GANADOR tendrias los siguientes beneficios:", font));
            table.AddCell(new Paragraph(" ", font));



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
                        table.AddCell(new Paragraph("• " + item.Articulo.ToUpper() + ": Compra " + cantidad + " " + item.umCompre + adicional + " antes del " + item.vigencia.AddDays(1).ToString("dd/MM/yyyy") + " y llevate " + otra + regalo + frase, font));
                    }
                    else
                    {
                        table.AddCell(new Paragraph("• " + item.Articulo.ToUpper() + ": Compra " + cantidad + " " + item.umCompre + adicional + " antes del " + item.vigencia.AddDays(1).ToString("dd/MM/yyyy") + " y llevate " + Convert.ToInt32(item.cantRegalo) + " " + item.umRegalo + " de " + item.Regalo + precioRegalo + " GRATIS. " + frase, font));
                    }

                    //table.AddCell(new Paragraph("● " + item.Articulo.ToUpper() + ": Compra " + cantidad + " " + item.umCompre + adicional+" antes del "+ item.vigencia.AddDays(1).ToString("dd/MM/yyyy"), font));
                    //table.AddCell(new Paragraph("● Compra " + Convert.ToInt32((item.cantidadPromo - item.cantidadRestante))/item.relacionVenta + " " + item.umCompre + " más de " + item.Articulo +" antes del " + item.vigencia.AddDays(1).ToString("dd/MM/yyyy") + " y llevate " + Convert.ToInt32(item.cantRegalo) + " " + item.umRegalo + " de " + item.Regalo, font));

                }
            }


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
                            table.AddCell(new Paragraph("• " + item.Articulo.ToUpper() + ": Compra " + cantidad + " " + item.umCompre + adicional + " antes del " + item.vigencia.AddDays(1).ToString("dd/MM/yyyy") + " y llevate " + otra + regalo + frase, font));
                        }
                        else
                        {
                            table.AddCell(new Paragraph("• " + item.Articulo.ToUpper() + ": Compra " + cantidad + " " + item.umCompre + adicional + " antes del " + item.vigencia.AddDays(1).ToString("dd/MM/yyyy") + " y llevate " + Convert.ToInt32(item.cantRegalo) + " " + item.umRegalo + " de " + item.Regalo + precioRegalo + " GRATIS. " + frase, font));
                        }
                    }


                }
            }

            table.AddCell(new Paragraph(" ", font));
            table.AddCell(new Paragraph("¡ÚNETE A GANA GANA +!", fontN));

            table.AddCell(new Paragraph("Regístrate como ganador de GANA GANA + y empieza a acumular ofertas exclusivas a lo largo del tiempo. Cada compra te acerca a más beneficios y recompensas. No pierdas la oportunidad de ser parte de nuestra comunidad de ganadores.", font));
            table.AddCell(new Paragraph(" ", font));


            cell = new PdfPCell();

            p = new Paragraph(ast, seccionFont);
            p.Alignment = Element.ALIGN_CENTER;
            cell.Padding = 0;
            table.DefaultCell.PaddingTop = 1;
            table.DefaultCell.Padding = 0;
            cell.AddElement(p);
            cell.Border = Rectangle.NO_BORDER;
            table.AddCell(cell);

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