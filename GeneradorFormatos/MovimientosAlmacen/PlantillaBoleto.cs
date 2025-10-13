using Core.Modelos;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Extensiones;
using Core.Interfaces.Configuraciones;
using Repositorio.Configuraciones;
using iTextSharp.text.pdf.draw;


namespace GeneradorFormatos.MovimientosAlmacen
{
    public class PlantillaBoleto
    {
        IVariablesConfiguracion iVariables;
        Font font;
        ClienteJardines movimiento;
        bool tipoAncho = false;
        String titulo = "";
        bool esReimpresion;

        public PlantillaBoleto(ClienteJardines _Cliente)
        {
            movimiento = _Cliente;
           
          //  esImpresoraTicketGrande();
            obtenerTitulo();
        }


        public IElement getPlantilla()
        {
            PdfPTable vale = new PdfPTable(1);
            vale.WidthPercentage = tipoAncho ? 48 : 33;
            vale.HorizontalAlignment = Element.ALIGN_LEFT;
            vale.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
            String fecha = DateTime.Now.ToString();

            //if (esReimpresion)
            //{
            //    vale.AddCell(createCell("REIMPRESIÓN", Element.ALIGN_CENTER, 10));
            //    fecha = movimiento.fechaMovimiento.ToString("dd/MM/yyyy");
            //}

            vale.AddCell(createCell("\n\n" + titulo, Element.ALIGN_CENTER, 10));
            vale.AddCell(createCell(titulo, Element.ALIGN_CENTER,10));

            vale.AddCell(createCell("Fecha: " + fecha, Element.ALIGN_CENTER, 0));

           movimiento.Monto = movimiento.Monto.formatoDecimal();

            vale.AddCell(createCell("Importe: $ " + movimiento.Monto.ToString("N"), Element.ALIGN_CENTER, 0));
            vale.AddCell(createCell("Ticket: "+movimiento.folioTicket, Element.ALIGN_CENTER, 20));
            //int centavos = (int)(movimiento.total * 100) - ((int)movimiento.total * 100);
            //vale.AddCell(createCell("Vale al portador por la cantidad de:", Element.ALIGN_CENTER, 0));
            //vale.AddCell(createCell(movimiento.total.toWords(), Element.ALIGN_CENTER, 40));
            PdfPCell c = new PdfPCell();
            c.AddElement(new LineSeparator());
            c.Border = Rectangle.NO_BORDER;
            c.PaddingLeft = 60;
            c.PaddingRight = 60;
            vale.AddCell(c);
            vale.AddCell(createCell("Cliente:"+ movimiento.nombreCliente=="_____________________________________"?"":movimiento.nombreCliente, Element.ALIGN_CENTER, 10));

            vale.AddCell(createCell("Telefono:" + movimiento.telefono == "_______________________________" ? "" : movimiento.telefono, Element.ALIGN_CENTER, 10));
            //vale.AddCell(createCell("Este vale es canjeable únicamente el día de su emisión.", Element.ALIGN_CENTER, 0));
            //vale.AddCell(createCell("No es válido al presentar alteraciones y enmendaduras. ", Element.ALIGN_CENTER, 0));

            return vale;
        }


        //public IElement getPlantillaAnticipo(Anticipo anti)
        //{
        //    PdfPTable vale = new PdfPTable(1);
        //    vale.WidthPercentage = tipoAncho ? 48 : 33;
        //    vale.HorizontalAlignment = Element.ALIGN_LEFT;
        //    vale.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
        //    String fecha = DateTime.Now.ToString();



        //    if (esReimpresion)
        //    {
        //        vale.AddCell(createCell("REIMPRESIÓN", Element.ALIGN_CENTER, 10));
        //        fecha = movimiento.fechaMovimiento.ToString("dd/MM/yyyy");
        //    }

            

        //    vale.AddCell(createCell("\n\n" + titulo, Element.ALIGN_CENTER, 10));
        //    vale.AddCell(createCell("ABARROTES CASA VARGAS SUCURSAL: " + Sesion.usuario.sucursal, Element.ALIGN_CENTER, 10));
        //    vale.AddCell(createCell( "Anticipo", Element.ALIGN_CENTER, 10));

        //    vale.AddCell(createCell("Fecha: " + fecha, Element.ALIGN_CENTER, 0));

        //    vale.AddCell(createCell("Cliente: " + anti.NombreCliente, Element.ALIGN_CENTER, 0));
        //    vale.AddCell(createCell("RFC: " + anti.RFC, Element.ALIGN_CENTER, 0));

        //    movimiento.total = anti.monto.formatoDecimal();

            

        //    vale.AddCell(createCell("Importe: $ " + movimiento.total.ToString("N"), Element.ALIGN_CENTER, 0));
        //    vale.AddCell(createCell("No Referencia: " + anti.Folio, Element.ALIGN_CENTER, 20));

        //    iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance("C:/Sinfonia/BarcodeAnticipo.png");
        //    imagen.BorderWidth = 0;
        //    imagen.Alignment = Element.ALIGN_CENTER;
        //    //float percentage = 0.0f;
        //    //percentage = imagen.Width;

        //    PdfPCell cell = new PdfPCell();
        //    cell.Border = Rectangle.NO_BORDER;
        //    //cell.Padding = 0;
        //    //cell.Width = imagen.Width-10;
        //    cell.PaddingLeft = 10;
        //    cell.PaddingRight = 10;

        //    cell.AddElement(imagen);
        //    vale.AddCell(cell);


        //    int centavos = (int)(movimiento.total * 100) - ((int)movimiento.total * 100);
        //    vale.AddCell(createCell("Anticipo a nombre del cliente por:", Element.ALIGN_CENTER, 0));
        //    vale.AddCell(createCell(movimiento.total.toWords(), Element.ALIGN_CENTER, 40));
        //    PdfPCell c = new PdfPCell();
        //    c.AddElement(new LineSeparator());
        //    c.Border = Rectangle.NO_BORDER;
        //    c.PaddingLeft = 60;
        //    c.PaddingRight = 60;
        //    vale.AddCell(c);
        //    vale.AddCell(createCell("Firma de autorización", Element.ALIGN_CENTER, 10));
        //    //vale.AddCell(createCell("Este vale es canjeable únicamente el día de su emisión.", Element.ALIGN_CENTER, 0));
        //    //vale.AddCell(createCell("No es válido al presentar alteraciones y enmendaduras. ", Element.ALIGN_CENTER, 0));

        //    return vale;
        //}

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
            //Result<VariableConfiguracion> res = iVariables.obtenerVariableSN(Sesion.usuario.idSucursal, "TITULO_TICKET");

            //if (res.isSuccess())
            //{
            //    titulo = res.getResult().valor;
            //}
            //else
            //{
                titulo = "BOLETO CONCURSO ANIVERSARIO SUC. JARDINES DE CHALCO";
            //}
        }

        private PdfPCell createCell(String texto,int align,float paddingBottom){
            PdfPCell c = new PdfPCell(new Paragraph(texto, font));
            c.HorizontalAlignment = align;
            c.Border = iTextSharp.text.Rectangle.NO_BORDER;
            c.PaddingBottom = paddingBottom;

            return c;
        }
    }
}
