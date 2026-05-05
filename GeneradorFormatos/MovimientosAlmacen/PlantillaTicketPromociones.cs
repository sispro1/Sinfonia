using Core.Modelos;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GeneradorFormatos.MovimientosAlmacen
{
    public class PlantillaTicketPromociones
    {
        iTextSharp.text.Font salto = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 3, iTextSharp.text.Font.NORMAL);

        iTextSharp.text.Font font = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 9, iTextSharp.text.Font.NORMAL);
        FormatoPromociones ticket;
        DateTime fecha;
        bool tipoAncho = false;
        //IVariablesConfiguracion iVariables;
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


        Font font10NV;
        Font font9;
        Font font9N;

        Font Total;

        List<String> frasesList;

        public PlantillaTicketPromociones(FormatoPromociones _ticket)
        {
            ticket = _ticket;
            //iVariables = new DAOVariableConfiguracion();
            esImpresoraTicketGrande();


            BaseFont customfont = BaseFont.CreateFont("C:/Ejecutable/calibri.ttf", BaseFont.CP1252, BaseFont.EMBEDDED);

            BaseFont customfont2 = BaseFont.CreateFont("C:/Ejecutable/calibri.ttf", BaseFont.CP1252, BaseFont.EMBEDDED);


            //customfont = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);


            font5 = new Font(customfont, 6, Font.NORMAL);
            font5N = new Font(customfont, 6, Font.BOLD);

            font6 = new Font(customfont, 9, Font.NORMAL);
            font6N = new Font(customfont, 9, Font.BOLD);


            Total = new Font(customfont, 8f, Font.BOLD);


            //font5 = FontFactory.GetFont(BaseFont., 5, BaseColor.BLACK);
            //font5N = FontFactory.GetFont("Calibri", 5, Font.BOLD, BaseColor.BLACK);

            //font6 = FontFactory.GetFont("Calibri", 6, BaseColor.BLACK);
            //font6N = FontFactory.GetFont("Calibri", 6, Font.BOLD,BaseColor.BLACK);

            fontDesc = new Font(customfont, 9f, Font.NORMAL);

            font7 = new Font(customfont, 8.5f, Font.NORMAL);
            font7N = new Font(customfont, 8f, Font.BOLD);

            font10 = new Font(customfont, 10, Font.NORMAL);
            font10N = new Font(customfont, 10, Font.BOLD);

            //font56 = FontFactory.GetFont("Calibri", 56, Font.BOLD, BaseColor.BLACK);

            font9 = new Font(customfont, 10, Font.NORMAL);
            font9N = new Font(customfont, 10, Font.BOLD);

            //font20 = new Font(customfont, 20, Font.NORMAL);
            font20N = new Font(customfont, 30, Font.BOLD);

            font10NV = new Font(customfont, 15, Font.BOLD, BaseColor.WHITE);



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
            tipoAncho = false;
        }

        public IElement obtenerPlantilla()
        {
            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_LEFT;
            table.HorizontalAlignment = Element.ALIGN_LEFT;
            table.WidthPercentage = tipoAncho ? 48 : 33;


            cargarLogo();


            table.AddCell(getHeaderGeneral());
            table.AddCell(obtenerEncabezado());
            //Coloca los artículos que tengan precio de UN peso
            //if (ticket.BandasDaPeso.Count > 0)
            //    table.AddCell(getDaPeso());
            //Coloca las 
            if (ticket.Promociones.Count > 0 || ticket.PromocionesDefault.Count > 0)
            {
                table.AddCell(getAlmacenados());
            }

            //if (ticket.PromocionesDefault.Count > 0)
            //{
            //    table.AddCell(getAlmacenadosDefault());
            //}

            if (ticket.Bandas.Count > 0)//Aquí están ñas dirigidas
            {
                table.AddCell(getBandas());

            }
            if (ticket.BandasDefault.Count > 0) table.AddCell(getBandasDef());

            if (ticket.Precios.Count > 0)
            {
                table.AddCell(getPrecios());

            }

            table.AddCell(getFooter());

            return table;
        }


        private PdfPTable getPrecios()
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


            PdfPCell titleCell = new PdfPCell(new Phrase("Precios Especiales", font10NV));
            titleCell.BackgroundColor = new BaseColor(0, 0, 0);
            titleCell.Border = Rectangle.NO_BORDER;
            titleCell.HorizontalAlignment = Element.ALIGN_CENTER;
            //titleCell.Padding = 5;
            table.AddCell(titleCell);
            table.AddCell(new Paragraph(" ", font));

            bool par = false;


            foreach (PreciosEspeciales item in ticket.Precios)
            {

                BaseColor color = new BaseColor(240, 240, 240);

                // Título
                //Paragraph title = new Paragraph("OFERTA ESPECIAL TEMPORAL\n\n", titleFont);
                //title.Alignment = Element.ALIGN_CENTER;
                //table.AddCell(title);

                // Período (con fondo resaltado)
                PdfPTable periodTable = new PdfPTable(1);
                periodTable.WidthPercentage = 100;
                PdfPCell periodCell = new PdfPCell(new Phrase("Válido hasta el " + item.fin.ToString("dd/MM/yyyy"), font6N));
                periodCell.BackgroundColor = color;
                periodCell.Border = Rectangle.NO_BORDER;
                periodCell.HorizontalAlignment = Element.ALIGN_CENTER;
                periodCell.Padding = 5;
                periodTable.AddCell(periodCell);
                table.AddCell(periodTable);


                string unidad = obtenerDescripcion(item.Minimo, item.unidad);

                string unidadUnitaria = obtenerDescripcionUnitario(item.unidad);

                if (item.Minimo == item.Maximo)
                {
                    //table.AddCell(new Paragraph("Por la compra de 10 cajas o más de:\n", bulletFont));
                    Paragraph promoCantidad = new Paragraph();
                    promoCantidad.Add(new Chunk("En la compra de: ", font6));
                    promoCantidad.Add(new Chunk(item.Minimo.ToString("0.0"), font6N));
                    promoCantidad.Add(new Chunk(" " + unidad, font6N));
                    promoCantidad.Add(new Chunk(" de:", font6));
                    table.AddCell(promoCantidad);
                    table.AddCell(new Paragraph(" ", salto));
                }

                else
                {
                    //table.AddCell(new Paragraph("Por la compra de 10 cajas o más de:\n", bulletFont));
                    Paragraph promoCantidad = new Paragraph();
                    promoCantidad.Add(new Chunk("En la compra mínima de: ", font6));
                    promoCantidad.Add(new Chunk(item.Minimo.ToString("0.0"), font6N));
                    promoCantidad.Add(new Chunk(" " + unidad, font6N));
                    promoCantidad.Add(new Chunk(" y máxima de: ", font6));
                    promoCantidad.Add(new Chunk(item.Maximo.ToString("0.0"), font6N));
                    promoCantidad.Add(new Chunk(" " + unidad, font6N));
                    promoCantidad.Add(new Chunk(" de:", font6));
                    table.AddCell(promoCantidad);
                    table.AddCell(new Paragraph(" ", salto));

                }

                // Texto condicional

                decimal porcentajeDescuento = ((item.PrecioOriginal - item.Precio) / item.PrecioOriginal) * 100;
                // Producto (con icono de caja)
                Paragraph product = new Paragraph();
                product.Add(new Chunk(item.Descripcion, font6N));
                product.Add(new Chunk(" se aplica un descuento del  ", font6));
                product.Add(new Chunk(porcentajeDescuento.ToString("0.00") + "%", font6N));
                product.Add(new Chunk("    sobre su precio original.", font6));
                table.AddCell(product);

                table.AddCell(new Paragraph(" ", salto));

            }

            return table;
        }


        private PdfPTable getBandas()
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


            PdfPCell titleCell = new PdfPCell(new Phrase("Descuentos pensados para tí", font10NV));//Articulos con Descuento
            titleCell.BackgroundColor = new BaseColor(0, 0, 0);
            titleCell.Border = Rectangle.NO_BORDER;
            titleCell.HorizontalAlignment = Element.ALIGN_CENTER;
            //titleCell.Padding = 5;
            table.AddCell(titleCell);
            table.AddCell(new Paragraph(" ", font));

            bool par = false;


            var fechas = ticket.Bandas.Select(x => x.fin)
                  .Distinct()
                  .OrderBy(f => f) // opcional, para que salgan ordenadas
                  .ToList();


            foreach (var f in fechas)
            {

                BaseColor color = new BaseColor(240, 240, 240);

                // Título
                //Paragraph title = new Paragraph("OFERTA ESPECIAL TEMPORAL\n\n", titleFont);
                //title.Alignment = Element.ALIGN_CENTER;
                //table.AddCell(title);


                var objetosDeEsaFecha = ticket.Bandas
               .Where(x => x.fin == f)
               .ToList();

                string valido = objetosDeEsaFecha.Count == 1 ? "Válido" : "Válidos";
                // Período (con fondo resaltado)
                PdfPTable periodTable = new PdfPTable(1);
                periodTable.WidthPercentage = 100;
                PdfPCell periodCell = new PdfPCell(new Phrase(valido + " hasta el " + f.ToString("dd/MM/yyyy"), font6N));
                periodCell.BackgroundColor = color;
                periodCell.Border = Rectangle.NO_BORDER;
                periodCell.HorizontalAlignment = Element.ALIGN_CENTER;
                periodCell.Padding = 5;
                periodTable.AddCell(periodCell);
                table.AddCell(periodTable);

                foreach (PreciosEspeciales item in objetosDeEsaFecha)
                {




                    string unidad = obtenerDescripcion(item.Minimo, item.unidad);

                    string unidadUnitaria = obtenerDescripcionUnitario(item.unidad);

                    //if (item.Minimo == item.Maximo)
                    //{
                    //table.AddCell(new Paragraph("Por la compra de 10 cajas o más de:\n", bulletFont));
                    Paragraph promoCantidad = new Paragraph();
                    promoCantidad.Add(new Chunk("Compra a partir de: ", font6));
                    promoCantidad.Add(new Chunk(item.Minimo.ToString("0.0"), font6N));
                    promoCantidad.Add(new Chunk(" " + unidad, font6N));
                    promoCantidad.Add(new Chunk(" de:", font6));
                    table.AddCell(promoCantidad);
                    table.AddCell(new Paragraph(" ", salto));

                    //}

                    //else
                    //{
                    //    //table.AddCell(new Paragraph("Por la compra de 10 cajas o más de:\n", bulletFont));
                    //    Paragraph promoCantidad = new Paragraph();
                    //    promoCantidad.Add(new Chunk("En la compra mínima de: ", font6));
                    //    promoCantidad.Add(new Chunk(item.Minimo.ToString("0.0"), font6N));
                    //    promoCantidad.Add(new Chunk(" " + unidad, font6N));
                    //    promoCantidad.Add(new Chunk(" y máxima de: ", font6));
                    //    promoCantidad.Add(new Chunk(item.Maximo.ToString("0.0"), font6N));
                    //    promoCantidad.Add(new Chunk(" " + unidad, font6N));
                    //    promoCantidad.Add(new Chunk(" de:", font6));
                    //    table.AddCell(promoCantidad);


                    //}

                    // Texto condicional

                    decimal porcentajeDescuento = ((item.PrecioOriginal - item.Precio) / item.PrecioOriginal) * 100;
                    // Producto (con icono de caja)
                    Paragraph product = new Paragraph();
                    product.Add(new Chunk(item.Descripcion, font6N));
                    product.Add(new Chunk(" se aplica un descuento del  ", font6));
                    product.Add(new Chunk(porcentajeDescuento.ToString("0.00") + "%", font6N));
                    product.Add(new Chunk("    sobre su precio original.", font6));
                    table.AddCell(product);

                    table.AddCell(new Paragraph(" ", salto));
                }

            }

            return table;
        }


        private PdfPTable getBandasDef()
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


            PdfPCell titleCell = new PdfPCell(new Phrase("Articulos con Descuento", font10NV));
            titleCell.BackgroundColor = new BaseColor(0, 0, 0);
            titleCell.Border = Rectangle.NO_BORDER;
            titleCell.HorizontalAlignment = Element.ALIGN_CENTER;
            //titleCell.Padding = 5;
            table.AddCell(titleCell);
            table.AddCell(new Paragraph(" ", font));

            bool par = false;


            var fechas = ticket.BandasDefault.Select(x => x.fin)
                  .Distinct()
                  .OrderBy(f => f) // opcional, para que salgan ordenadas
                  .ToList();


            foreach (var f in fechas)
            {

                BaseColor color = new BaseColor(240, 240, 240);

                // Título
                //Paragraph title = new Paragraph("OFERTA ESPECIAL TEMPORAL\n\n", titleFont);
                //title.Alignment = Element.ALIGN_CENTER;
                //table.AddCell(title);


                var objetosDeEsaFecha = ticket.BandasDefault
               .Where(x => x.fin == f)
               .ToList();

                string valido = objetosDeEsaFecha.Count == 1 ? "Válido" : "Válidos";
                // Período (con fondo resaltado)
                PdfPTable periodTable = new PdfPTable(1);
                periodTable.WidthPercentage = 100;
                PdfPCell periodCell = new PdfPCell(new Phrase(valido + " hasta el " + f.ToString("dd/MM/yyyy"), font6N));
                periodCell.BackgroundColor = color;
                periodCell.Border = Rectangle.NO_BORDER;
                periodCell.HorizontalAlignment = Element.ALIGN_CENTER;
                periodCell.Padding = 5;
                periodTable.AddCell(periodCell);
                table.AddCell(periodTable);

                foreach (PreciosEspeciales item in objetosDeEsaFecha)
                {




                    string unidad = obtenerDescripcion(item.Minimo, item.unidad);

                    string unidadUnitaria = obtenerDescripcionUnitario(item.unidad);

                    //if (item.Minimo == item.Maximo)
                    //{
                    //table.AddCell(new Paragraph("Por la compra de 10 cajas o más de:\n", bulletFont));
                    Paragraph promoCantidad = new Paragraph();
                    promoCantidad.Add(new Chunk("Compra a partir de: ", font6));
                    promoCantidad.Add(new Chunk(item.Minimo.ToString("0.0"), font6N));
                    promoCantidad.Add(new Chunk(" " + unidad, font6N));
                    promoCantidad.Add(new Chunk(" de:", font6));
                    table.AddCell(promoCantidad);
                    table.AddCell(new Paragraph(" ", salto));

                    //}

                    //else
                    //{
                    //    //table.AddCell(new Paragraph("Por la compra de 10 cajas o más de:\n", bulletFont));
                    //    Paragraph promoCantidad = new Paragraph();
                    //    promoCantidad.Add(new Chunk("En la compra mínima de: ", font6));
                    //    promoCantidad.Add(new Chunk(item.Minimo.ToString("0.0"), font6N));
                    //    promoCantidad.Add(new Chunk(" " + unidad, font6N));
                    //    promoCantidad.Add(new Chunk(" y máxima de: ", font6));
                    //    promoCantidad.Add(new Chunk(item.Maximo.ToString("0.0"), font6N));
                    //    promoCantidad.Add(new Chunk(" " + unidad, font6N));
                    //    promoCantidad.Add(new Chunk(" de:", font6));
                    //    table.AddCell(promoCantidad);


                    //}

                    // Texto condicional

                    decimal porcentajeDescuento = ((item.PrecioOriginal - item.Precio) / item.PrecioOriginal) * 100;
                    // Producto (con icono de caja)
                    Paragraph product = new Paragraph();
                    product.Add(new Chunk(item.Descripcion, font6N));
                    product.Add(new Chunk(" se aplica un descuento del  ", font6));
                    product.Add(new Chunk(porcentajeDescuento.ToString("0.00") + "%", font6N));
                    product.Add(new Chunk("    sobre su precio original.", font6));
                    table.AddCell(product);

                    table.AddCell(new Paragraph(" ", salto));
                }

            }

            return table;
        }



        private string obtenerDescripcionUnitario(string unidad)
        {
            switch (unidad.ToUpper()) // Convertimos a mayúsculas para hacer la comparación insensible a may/min
            {
                case "CJ":
                    return "Caja";
                case "KG":
                    return "Kilogramo";
                case "PZ":
                    return "Pieza";
                case "EX":
                    return "Exhibidor";
                case "BL":
                    return "Bulto";
                default:
                    return unidad; // Devuelve la misma abreviatura si no hay coincidencia
            }
        }

        private string obtenerDescripcion(int minimo, string unidad)
        {



            switch (unidad.ToUpper()) // Convertimos a mayúsculas para hacer la comparación insensible a may/min
            {
                case "CJ":
                    return minimo > 1 ? "Cajas" : "Caja";
                case "KG":
                    return minimo > 1 ? "Kilogramos" : "Kilogramo";
                case "PZ":
                    return minimo > 1 ? "Piezas" : "Pieza";
                case "EX":
                    return minimo > 1 ? "Exhibidores" : "Exhibidor";
                case "BL":
                    return minimo > 1 ? "Bultos" : "Bulto";
                default:
                    return unidad; // Devuelve la misma abreviatura si no hay coincidencia
            }



        }



        private void cargarLogo()
        {

            urlImage = "C:/EjecutableKiosko/Logo_ticket.png";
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

        }




        private PdfPTable obtenerEncabezado()
        {


            PdfPTable table = new PdfPTable(1);
            table.DefaultCell.Border = Rectangle.NO_BORDER;
            table.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            iTextSharp.text.Font fontBanco = new Font(font.Family, font.Size + 2f, Font.BOLD);
            Font fontComercio = new Font(font.Family, font.Size, Font.BOLD);

            table.AddCell(new Paragraph("¡Qué gusto verte de nuevo " + ticket.NumeroCliente + " tienes las siguientes promociones esperándote, úsalas antes de su fecha de vencimiento", font10N));

            if (ticket.Monedero)
                table.AddCell(new Paragraph("Tu saldo es de: $" + ticket.saldo + " pesos", font10N));


            table.AddCell(new Paragraph("Fecha de consulta:" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), font5N));


            //string fecha = "23-01-2026";//LA FECHA ES PROVICIONAL PERO CADA SUCURSAL TENDRÁ SU PROPIA FECHA
            DateTime hoy = DateTime.Now;

            //DateTime inicio = Convert.ToDateTime(ticket.Aniversario.fecha);
            //DateTime precopeo = inicio.AddDays(-4);
            //DateTime fin = inicio.AddDays(3);

            //if (hoy >= inicio && hoy <= fin)
            //{
            //    table.AddCell(new Paragraph(ticket.Aniversario.S1, font10N));

            //}
            //else if (hoy >= precopeo && hoy <= inicio.AddDays(-2))
            //{
            //    table.AddCell(new Paragraph(ticket.Aniversario.S3, font10N));
            //}
            //else if (hoy >= inicio.AddDays(-1) && hoy <= inicio)
            //{
            //    table.AddCell(new Paragraph(ticket.Aniversario.S2, font10N));
            //}

            PdfPCell cell = new PdfPCell();
            Paragraph p = new Paragraph();
            p = new Paragraph("Porque ser GANADOR tiene sus recompensas", font6);


            p.Alignment = Element.ALIGN_CENTER;
            cell.Padding = 0;
            table.DefaultCell.PaddingTop = 0;
            table.DefaultCell.Padding = 0;

            cell.AddElement(p);


            cell.Border = Rectangle.NO_BORDER;

            table.AddCell(cell);
            table.AddCell(new Paragraph(" ", salto));

            return table;
        }


        private PdfPTable getDaPeso()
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


            PdfPCell titleCell = new PdfPCell(new Phrase("!D'A PESO SOLO PARA TI!", font10NV));
            titleCell.BackgroundColor = new BaseColor(0, 0, 0);
            titleCell.Border = Rectangle.NO_BORDER;
            titleCell.HorizontalAlignment = Element.ALIGN_CENTER;
            //titleCell.Padding = 5;
            table.AddCell(titleCell);
            //table.AddCell(new Paragraph(" ", font));

            bool par = false;


            var fechas = ticket.BandasDaPeso.Select(x => x.fin)
                  .Distinct()
                  .OrderBy(f => f) // opcional, para que salgan ordenadas
                  .ToList();


            foreach (var f in fechas)
            {

                BaseColor color = new BaseColor(240, 240, 240);

                // Título
                //Paragraph title = new Paragraph("OFERTA ESPECIAL TEMPORAL\n\n", titleFont);
                //title.Alignment = Element.ALIGN_CENTER;
                //table.AddCell(title);


                var objetosDeEsaFecha = ticket.BandasDaPeso
               .Where(x => x.fin == f)
               .ToList();

                string valido = objetosDeEsaFecha.Count == 1 ? "Válido" : "Válidos";
                // Período (con fondo resaltado)
                PdfPTable periodTable = new PdfPTable(1);
                periodTable.WidthPercentage = 100;
                PdfPCell periodCell = new PdfPCell(new Phrase(valido + " hasta el " + f.ToString("dd/MM/yyyy"), font6N));
                periodCell.BackgroundColor = color;
                periodCell.Border = Rectangle.NO_BORDER;
                periodCell.HorizontalAlignment = Element.ALIGN_CENTER;
                periodCell.Padding = 5;
                periodTable.AddCell(periodCell);
                table.AddCell(periodTable);
                table.AddCell(new Paragraph(" ", salto));


                foreach (PreciosEspeciales item in objetosDeEsaFecha)
                {




                    string unidad = obtenerDescripcion(item.Minimo, item.unidad);

                    string unidadUnitaria = obtenerDescripcionUnitario(item.unidad);

                    //if (item.Minimo == item.Maximo)
                    //{
                    //table.AddCell(new Paragraph("Por la compra de 10 cajas o más de:\n", bulletFont));
                    //Paragraph promoCantidad = new Paragraph();
                    //promoCantidad.Add(new Chunk("Compra a partir de: ", font6));
                    //promoCantidad.Add(new Chunk(item.Minimo.ToString("0.0"), font6N));
                    //promoCantidad.Add(new Chunk(" " + unidad, font6N));
                    //promoCantidad.Add(new Chunk(" de:", font6));
                    //table.AddCell(promoCantidad);
                    //table.AddCell(new Paragraph(" ", salto));

                    //}

                    //else
                    //{
                    //    //table.AddCell(new Paragraph("Por la compra de 10 cajas o más de:\n", bulletFont));
                    //    Paragraph promoCantidad = new Paragraph();
                    //    promoCantidad.Add(new Chunk("En la compra mínima de: ", font6));
                    //    promoCantidad.Add(new Chunk(item.Minimo.ToString("0.0"), font6N));
                    //    promoCantidad.Add(new Chunk(" " + unidad, font6N));
                    //    promoCantidad.Add(new Chunk(" y máxima de: ", font6));
                    //    promoCantidad.Add(new Chunk(item.Maximo.ToString("0.0"), font6N));
                    //    promoCantidad.Add(new Chunk(" " + unidad, font6N));
                    //    promoCantidad.Add(new Chunk(" de:", font6));
                    //    table.AddCell(promoCantidad);


                    //}

                    // Texto condicional

                    //decimal porcentajeDescuento = ((item.PrecioOriginal - item.Precio) / item.PrecioOriginal) * 100;
                    //// Producto (con icono de caja)
                    Paragraph product = new Paragraph();
                    product.Add(new Chunk("A $1.00 peso la '" + unidad + "' de ", font6N));
                    product.Add(new Chunk(item.Descripcion, font6));
                    //product.Add(new Chunk(" se aplica un descuento del  ", font6));
                    //product.Add(new Chunk(porcentajeDescuento.ToString("0.00") + "%", font6N));
                    //product.Add(new Chunk("    sobre su precio original.", font6));
                    table.AddCell(product);

                    //table.AddCell(new Paragraph(" ", salto));
                }

            }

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
            //string ast = "* * * * * * * * * * * * * * * * * * * * * * * * * * * * * ";
            //String asteriscos = "* * * * * * * *";

            PdfPCell cell = new PdfPCell();


            new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 9, iTextSharp.text.Font.BOLD);


            //table.AddCell(new Paragraph(" ", font));

            //int contador = 0;

            //Ofertas Acumuladas
            if (ticket.Promociones.Count > 0)
            {

                PdfPCell titleCell = new PdfPCell(new Phrase("Ofertas Acumuladas", font10NV));
                titleCell.BackgroundColor = new BaseColor(0, 0, 0);
                titleCell.Border = Rectangle.NO_BORDER;
                titleCell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(titleCell);
                table.AddCell(new Paragraph(" ", font));

                table.AddCell(new Paragraph("Tu lealtad y confianza son importantes para nosotros. Queremos que aproveches estas ofertas exclusivas antes de que se terminen:", font6));
                table.AddCell(new Paragraph(" ", font));

                bool par = true;

                foreach (PromocionTiempo item in ticket.Promociones)
                {


                    BaseColor color = new BaseColor(0, 0, 0);


                    if (par)
                    {
                        color = new BaseColor(240, 240, 240);
                    }
                    else
                    {
                        color = new BaseColor(255, 255, 255);
                    }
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


                    string frase = "";
                    if ((frasesList.Count() - 1) > 0)
                    {

                        int conta = frasesList.Count() - 1;

                        if (conta > 0)
                        {

                            int randomNumber = new Random().Next(0, conta);


                            frase = frasesList[randomNumber];

                            frasesList.RemoveAt(randomNumber);
                        }
                    }
                    else
                    {
                        frase = "";
                    }


                    if (cantidad > 0)
                    {

                        if (item.Clave == item.Regalo)
                        {

                            Paragraph promoPrice = new Paragraph();
                            promoPrice.Add(new Chunk("- Compra ", font6));
                            promoPrice.Add(new Chunk(cantidad + " " + item.unidad + adicional, font6N));
                            promoPrice.Add(new Chunk(" de ", font6));
                            promoPrice.Add(new Chunk(item.Descripcion.ToLower().ToUpperInvariant(), font6N));
                            promoPrice.Add(new Chunk(" antes del ", font6));
                            promoPrice.Add(new Chunk(item.Vigencia.AddDays(1).ToString("dd/MM/yyyy"), font6N));
                            promoPrice.Add(new Chunk(" y llevate ", font6));
                            promoPrice.Add(new Chunk(otra + regalo, font6N));
                            promoPrice.Add(new Chunk(" " + frase, font6));
                            table.AddCell(promoPrice);


                        }
                        else
                        {


                            Paragraph promoPrice = new Paragraph();
                            promoPrice.Add(new Chunk("- Compra ", font6));
                            promoPrice.Add(new Chunk(cantidad + " " + item.unidad + adicional, font6N));
                            promoPrice.Add(new Chunk(" de ", font6));
                            promoPrice.Add(new Chunk(item.Descripcion.ToLower().ToUpperInvariant(), font6N));
                            promoPrice.Add(new Chunk(" antes del ", font6));
                            promoPrice.Add(new Chunk(item.Vigencia.AddDays(1).ToString("dd/MM/yyyy"), font6N));
                            promoPrice.Add(new Chunk(" y llevate ", font6));
                            promoPrice.Add(new Chunk(Convert.ToInt32(item.CantidadPromo) + " " + item.UnidadRegalo + " de " + item.DescripcionRegalo + precioRegalo + " Completamente GRATIS. ", font6N));
                            promoPrice.Add(new Chunk(" " + frase, font6));
                            table.AddCell(promoPrice);


                        }
                    }



                    if (par)
                    {
                        par = false;
                    }
                    else
                    {
                        par = true;
                    }

                }
            }


            //Ofertas Destacadas (Almacenadas Default)
            if (ticket.PromocionesDefault.Count > 0)
            {
                table.AddCell(new Paragraph(" ", font));

                PdfPCell titleCell = new PdfPCell(new Phrase("Ofertas Destacadas", font10NV));
                titleCell.BackgroundColor = new BaseColor(0, 0, 0);
                titleCell.Border = Rectangle.NO_BORDER;
                titleCell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(titleCell);
                table.AddCell(new Paragraph(" ", font));

                bool par = true;

                foreach (PromocionTiempo item in ticket.PromocionesDefault)//Por cada promoción en las promociones normales
                {
                    //contador++;
                    //if (contador > 0) break;                   
                    BaseColor color = new BaseColor(0, 0, 0);


                    if (par)
                    {
                        color = new BaseColor(240, 240, 240);
                    }
                    else
                    {
                        color = new BaseColor(255, 255, 255);
                    }
                    int cantidad = item.Resta;

                    string adicional = cantidad > 1 ? " adicionales" : " adicional";
                    string otra = Convert.ToInt32(item.CantidadRegalo) > 1 ? " otras " : " otra ";

                    otra = item.UnidadRegalo == "KG" ? otra.Replace("a", "o") : otra;
                    otra = item.UnidadRegalo == "EX" ? otra.Replace("a", "o") : otra;

                    string precioRegalo = "";
                    if (!item.Regalo.StartsWith("XZ"))
                    {
                        precioRegalo = " con valor de $" + item.Precio.ToString("0.00");
                    }
                    string canti = Convert.ToInt32(item.CantidadRegalo) + " " + item.UnidadRegalo + precioRegalo + " completamente GRATIS. ";
                    string regalo = Convert.ToInt32(item.CantidadRegalo) > 1 ? canti : item.UnidadRegalo + precioRegalo + " completamente GRATIS. ";
                    // string regalo =  canti + " completamente GRATIS. ";

                    //int randomNumber = new Random().Next(0, 43);


                    //string frase = frases[randomNumber];
                    string frase = "";
                    if ((frasesList.Count() - 1) > 0)
                    {

                        int conta = frasesList.Count() - 1;

                        if (conta > 0)
                        {

                            int randomNumber = new Random().Next(0, conta);


                            frase = frasesList[randomNumber];

                            frasesList.RemoveAt(randomNumber);
                        }
                    }
                    else
                    {
                        frase = "";
                    }


                    if (cantidad > 0)
                    {

                        if (item.Clave == item.Regalo)
                        {
                            //  table.AddCell(new Paragraph(             "• " + item.Descripcion.ToUpper() + ": Compra " + cantidad + " " + item.unidad + adicional + " antes del " + item.Vigencia.AddDays(1).ToString("dd/MM/yyyy") + " y llevate " + otra + regalo + frase, font6));


                            Paragraph promoPrice = new Paragraph();
                            promoPrice.Add(new Chunk("- Compra ", font6));
                            promoPrice.Add(new Chunk(cantidad + " " + item.unidad, font6N));
                            promoPrice.Add(new Chunk(" de ", font6));
                            promoPrice.Add(new Chunk(item.Descripcion.ToLower().ToUpperInvariant(), font6N));
                            promoPrice.Add(new Chunk(" antes del ", font6));
                            promoPrice.Add(new Chunk(item.Vigencia.AddDays(1).ToString("dd/MM/yyyy"), font6N));
                            promoPrice.Add(new Chunk(" y llevate ", font6));
                            promoPrice.Add(new Chunk(otra + regalo, font6N));
                            promoPrice.Add(new Chunk(" " + frase, font6));
                            table.AddCell(promoPrice);
                            table.AddCell(new Paragraph(" ", salto));
                        }
                        else
                        {
                            //  table.AddCell(new Paragraph(             "• " + item.Descripcion.ToUpper() + ": Compra " + cantidad + " " + item.unidad + adicional + " antes del " + item.Vigencia.AddDays(1).ToString("dd/MM/yyyy") + " y llevate " + Convert.ToInt32(item.CantidadPromo) + " " + item.UnidadRegalo + " de " + item.DescripcionRegalo + precioRegalo + " GRATIS. " + frase, font6));


                            Paragraph promoPrice = new Paragraph();
                            promoPrice.Add(new Chunk("- Compra ", font6));
                            promoPrice.Add(new Chunk(cantidad + " " + item.unidad, font6N));
                            promoPrice.Add(new Chunk(" de ", font6));
                            promoPrice.Add(new Chunk(item.Descripcion.ToLower().ToUpperInvariant(), font6N));
                            promoPrice.Add(new Chunk(" antes del ", font6));
                            promoPrice.Add(new Chunk(item.Vigencia.AddDays(1).ToString("dd/MM/yyyy"), font6N));
                            promoPrice.Add(new Chunk(" y llevate ", font6));
                            promoPrice.Add(new Chunk(Convert.ToInt32(item.CantidadRegalo) + " " + item.UnidadRegalo + " de " + item.DescripcionRegalo + precioRegalo + " Completamente GRATIS. ", font6N));
                            promoPrice.Add(new Chunk(" " + frase, font6));

                            table.AddCell(promoPrice);
                            table.AddCell(new Paragraph(" ", salto));
                        }
                    }



                    if (par)
                    {
                        par = false;
                    }
                    else
                    {
                        par = true;
                    }

                }
            }

            return table;
        }




        private PdfPTable getAlmacenadosDefault()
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







            table.AddCell(new Paragraph(" ", font));

            PdfPCell titleCell = new PdfPCell(new Phrase("Ofertas Destacadas", font10NV));
            titleCell.BackgroundColor = new BaseColor(0, 0, 0);
            titleCell.Border = Rectangle.NO_BORDER;
            titleCell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(titleCell);
            table.AddCell(new Paragraph(" ", font));



            bool par = true;

            foreach (PromocionTiempo item in ticket.PromocionesDefault)
            {


                BaseColor color = new BaseColor(0, 0, 0);


                if (par)
                {
                    color = new BaseColor(240, 240, 240);
                }
                else
                {
                    color = new BaseColor(255, 255, 255);
                }
                int cantidad = item.Resta;

                string adicional = cantidad > 1 ? " adicionales" : " adicional";
                string otra = Convert.ToInt32(item.CantidadRegalo) > 1 ? " otras " : " otra ";

                otra = item.UnidadRegalo == "KG" ? otra.Replace("a", "o") : otra;
                otra = item.UnidadRegalo == "EX" ? otra.Replace("a", "o") : otra;

                string precioRegalo = "";
                if (!item.Regalo.StartsWith("XZ"))
                {
                    precioRegalo = " con valor de $" + item.Precio.ToString("0.00");
                }
                string canti = Convert.ToInt32(item.CantidadRegalo) + " " + item.UnidadRegalo + precioRegalo + " completamente GRATIS. ";
                string regalo = Convert.ToInt32(item.CantidadRegalo) > 1 ? canti : item.UnidadRegalo + precioRegalo + " completamente GRATIS. ";
                // string regalo =  canti + " completamente GRATIS. ";

                //int randomNumber = new Random().Next(0, 43);


                //string frase = frases[randomNumber];
                string frase = "";
                if ((frasesList.Count() - 1) > 0)
                {

                    int conta = frasesList.Count() - 1;

                    if (conta > 0)
                    {

                        int randomNumber = new Random().Next(0, conta);


                        frase = frasesList[randomNumber];

                        frasesList.RemoveAt(randomNumber);
                    }
                }
                else
                {
                    frase = "";
                }


                if (cantidad > 0)
                {

                    if (item.Clave == item.Regalo)
                    {
                        //  table.AddCell(new Paragraph(             "• " + item.Descripcion.ToUpper() + ": Compra " + cantidad + " " + item.unidad + adicional + " antes del " + item.Vigencia.AddDays(1).ToString("dd/MM/yyyy") + " y llevate " + otra + regalo + frase, font6));


                        Paragraph promoPrice = new Paragraph();
                        promoPrice.Add(new Chunk("- Compra ", font6));
                        promoPrice.Add(new Chunk(cantidad + " " + item.unidad, font6N));
                        promoPrice.Add(new Chunk(" de ", font6));
                        promoPrice.Add(new Chunk(item.Descripcion.ToLower().ToUpperInvariant(), font6N));
                        promoPrice.Add(new Chunk(" antes del ", font6));
                        promoPrice.Add(new Chunk(item.Vigencia.AddDays(1).ToString("dd/MM/yyyy"), font6N));
                        promoPrice.Add(new Chunk(" y llevate ", font6));
                        promoPrice.Add(new Chunk(otra + regalo, font6N));
                        promoPrice.Add(new Chunk(" " + frase, font6));
                        table.AddCell(promoPrice);


                    }
                    else
                    {
                        //  table.AddCell(new Paragraph(             "• " + item.Descripcion.ToUpper() + ": Compra " + cantidad + " " + item.unidad + adicional + " antes del " + item.Vigencia.AddDays(1).ToString("dd/MM/yyyy") + " y llevate " + Convert.ToInt32(item.CantidadPromo) + " " + item.UnidadRegalo + " de " + item.DescripcionRegalo + precioRegalo + " GRATIS. " + frase, font6));


                        Paragraph promoPrice = new Paragraph();
                        promoPrice.Add(new Chunk("- Compra ", font6));
                        promoPrice.Add(new Chunk(cantidad + " " + item.unidad, font6N));
                        promoPrice.Add(new Chunk(" de ", font6));
                        promoPrice.Add(new Chunk(item.Descripcion.ToLower().ToUpperInvariant(), font6N));
                        promoPrice.Add(new Chunk(" antes del ", font6));
                        promoPrice.Add(new Chunk(item.Vigencia.AddDays(1).ToString("dd/MM/yyyy"), font6N));
                        promoPrice.Add(new Chunk(" y llevate ", font6));
                        promoPrice.Add(new Chunk(Convert.ToInt32(item.CantidadRegalo) + " " + item.UnidadRegalo + " de " + item.DescripcionRegalo + precioRegalo + " Completamente GRATIS. ", font6N));
                        promoPrice.Add(new Chunk(" " + frase, font6));
                        table.AddCell(promoPrice);


                    }
                }



                if (par)
                {
                    par = false;
                }
                else
                {
                    par = true;
                }

            }





            return table;
        }

        private PdfPTable getFooter()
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



            table.AddCell(new Paragraph(" ", font));
            table.AddCell(new Paragraph("¿Cómo obtener estos beneficios?", font6N));

            table.AddCell(new Paragraph("Presenta tu número GANA GANA + en tu siguiente compra y accede a beneficios que solo ofrecemos a nuestros ganadores GANA GANA.", font6));
            table.AddCell(new Paragraph(" ", font));
            table.AddCell(new Paragraph("Aplican restricciones. Productos sujetos a disponibilidad en sucursal o hasta agotar existencias y a cambios sin previo aviso.", font7N));

            return table;
        }





    }
}
