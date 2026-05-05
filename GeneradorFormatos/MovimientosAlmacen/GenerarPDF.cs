using Core.Auxiliares;
using Core.Interfaces.GeneradorFormatos;
using Core.Modelos;
using GeneradorFormatos.MovimientosCaja;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.IO;
using GeneradorFormatos.Bancos;
using GeneradorFormatos.Facturacion;
using System.Collections.Generic;
using System.Linq;

namespace GeneradorFormatos.MovimientosAlmacen
{
    public class GenerarPDF : IGeneradorFormatos
    {
        iTextSharp.text.Font font = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 9, iTextSharp.text.Font.NORMAL);
        EsquemaImpresion tipoImpresion;
        String ruta;

        public GenerarPDF()
        {}

        public GenerarPDF(String ruta, EsquemaImpresion tipoImpresion)
        {
            configurarGenerador(ruta, tipoImpresion);
        }

        public void generarFormato(FormatoMovimientoAlmacen origen, bool esReimpresionVale = false)
        {
            if (ruta != null)
            {
                Document doc     = null;
                PdfWriter writer = null;

                try
                {
                    switch (tipoImpresion)
                    {
                        case EsquemaImpresion.movimientoAlmacen:
                            
                            if (origen.movimiento.Equals(EsquemaMovimientosAlmacen.Compra))
                            {
                                PlantillaCompra movimiento = new PlantillaCompra(origen);
                                movimiento.createTXT(ruta);
                            }
                            else
                            {
                                PlantillaMovimiento movimiento = new PlantillaMovimiento(origen);
                                movimiento.createTXT(ruta);                                
                            }
                            break;

                        case EsquemaImpresion.valeDevolucion:
                        case EsquemaImpresion.valeDevolucionTransaccion:
                            PlantillaVale vale = new PlantillaVale(origen, font, esReimpresionVale);
                            doc = new Document(PageSize.LETTER, 1, 1, 1, 1);
                            writer = PdfWriter.GetInstance(doc, new FileStream(ruta, FileMode.Create));
                            doc.Open();
                            doc.Add(vale.getPlantilla());

                            doc.Close();
                            writer.Close();
                            break;

                       
                    }
                }
                finally
                {
                    if (doc != null && writer != null)
                    {
                        doc.Dispose();
                        writer.Dispose();
                    }
                }                
            }
            else
            {
                throw new Exception(Errores.CONFIGURAR_GENERADOR,null);
            }           
        }

        public void generarFormatoAnticipo(FormatoMovimientoAlmacen origen, Anticipo anti, bool esReimpresionVale = false)
        {
            if (ruta != null)
            {
                Document doc = null;
                PdfWriter writer = null;

                try
                {
                   
                        
                            PlantillaVale valeAnti = new PlantillaVale(origen, font, esReimpresionVale);
                            doc = new Document(PageSize.LETTER, 1, 1, 1, 1);
                            writer = PdfWriter.GetInstance(doc, new FileStream(ruta, FileMode.Create));
                            doc.Open();
                            doc.Add(valeAnti.getPlantillaAnticipo(anti));

                            doc.Close();
                            writer.Close();
                            
                    
                }
                finally
                {
                    if (doc != null && writer != null)
                    {
                        doc.Dispose();
                        writer.Dispose();
                    }
                }
            }
            else
            {
                throw new Exception(Errores.CONFIGURAR_GENERADOR, null);
            }
        }


        //TicketViejo
        //public void generarFormato(FormatoVenta formato)
        //{
        //    if (ruta != null)
        //    {
        //        Document document = new Document(PageSize.LETTER, 10, 1, 1, 1);
        //        PdfWriter writer  = null;

        //        try
        //        {
        //            PlantillaVenta venta = new PlantillaVenta(formato, font);
        //            writer = PdfWriter.GetInstance(document, new FileStream(ruta, FileMode.OpenOrCreate));

        //            document.Open();

        //            if (formato.esReimpresion)
        //            {

        //                string sMarcaAgua = "REIMPRESIÓN";
        //                float positionX = writer.PageSize.Right / 4.5f;
        //                float positionY = 600;
        //                float fontSize = 45f;
        //                float rotation = 90f;

        //                PdfContentByte cb = writer.DirectContent;
        //                BaseFont bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1250, BaseFont.EMBEDDED);
        //                cb.BeginText();
        //                cb.SetColorFill(BaseColor.LIGHT_GRAY);
        //                cb.SetFontAndSize(bf, fontSize);
        //                cb.ShowTextAligned(PdfContentByte.ALIGN_CENTER, sMarcaAgua, positionX, positionY, rotation);
        //                cb.EndText();

        //                cb.SetColorFill(BaseColor.BLACK);

        //            }


        //            document.Add(venta.getPlantilla());


        //        }
        //        finally
        //        {
        //            document.Close();
        //            document.Dispose();

        //            if (writer != null)
        //            {
        //                writer.Close();
        //                writer.Dispose();
        //            }                    
        //        }
        //    }
        //    else
        //    {
        //        throw new Exception(Errores.CONFIGURAR_GENERADOR, null);
        //    }            
        //}


        //TicketNuevo
        public void generarFormato2(FormatoVenta formato)
        {
            if (ruta != null)
            {
                Document document = new Document(PageSize.LETTER, 10, 1, 1, 1);
                PdfWriter writer = null;

                try
                {
                    PlantillaVentaTest venta = new PlantillaVentaTest(formato, font);
                    writer = PdfWriter.GetInstance(document, new FileStream(ruta, FileMode.OpenOrCreate));

                    document.Open();

                    if (formato.esReimpresion)
                    {

                        string sMarcaAgua = "REIMPRESIÓN";
                        float positionX = writer.PageSize.Right / 4.5f;
                        float positionY = 600;
                        float fontSize = 45f;
                        float rotation = 90f;

                        PdfContentByte cb = writer.DirectContent;
                        BaseFont bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1250, BaseFont.EMBEDDED);
                        cb.BeginText();
                        cb.SetColorFill(BaseColor.LIGHT_GRAY);
                        cb.SetFontAndSize(bf, fontSize);
                        cb.ShowTextAligned(PdfContentByte.ALIGN_CENTER, sMarcaAgua, positionX, positionY, rotation);
                        cb.EndText();

                        cb.SetColorFill(BaseColor.BLACK);

                    }


                    document.Add(venta.getPlantilla());


                }
                finally
                {
                    document.Close();
                    document.Dispose();

                    if (writer != null)
                    {
                        writer.Close();
                        writer.Dispose();
                    }
                }
            }
            else
            {
                throw new Exception(Errores.CONFIGURAR_GENERADOR, null);
            }
        }

        public void generarFormato(ParametrosBanamex origen)
        {
            if (ruta != null)
            {
                //Document document = new Document(PageSize.LETTER, 1, 1, 1, 1);
                Document document = new Document(PageSize.LETTER, 1, 1, 1, 1);
                PdfWriter writer  = null;

                try
                {
                    PlantillaTicketBanamex ticket = new PlantillaTicketBanamex(font,origen);
                    writer = PdfWriter.GetInstance(document, new FileStream(ruta, FileMode.OpenOrCreate));

                    document.Open();
                    document.Add(ticket.obtenerPlantilla());
                }
                finally
                {
                    document.Close();
                    document.Dispose();

                    if (writer != null)
                    {
                        writer.Close();
                        writer.Dispose();
                    }
                }
            }
            else
            {
                throw new Exception(Errores.CONFIGURAR_GENERADOR, null);
            }
        }

        public void generarFormato(FormatoPromociones origen)
        {
            if (ruta != null)
            {
                //Document document = new Document(PageSize.LETTER, 1, 1, 1, 1);
                Document document = new Document(PageSize.LETTER, 1, 1, 1, 1);
                PdfWriter writer = null;

                try
                {
                    PlantillaTicketPromociones ticket = new PlantillaTicketPromociones(origen);
                    writer = PdfWriter.GetInstance(document, new FileStream(ruta, FileMode.OpenOrCreate));

                    document.Open();
                    document.Add(ticket.obtenerPlantilla());
                }
                finally
                {
                    document.Close();
                    document.Dispose();

                    if (writer != null)
                    {
                        writer.Close();
                        writer.Dispose();
                    }
                }
            }
            else
            {
                throw new Exception(Errores.CONFIGURAR_GENERADOR, null);
            }
        }


        public void generarFormatoTira(FormatoPromociones origen, String ruta)
        {
            if (ruta != null)
            {
                //Document document = new Document(PageSize.LETTER, 1, 1, 1, 1);
                Document document = new Document(PageSize.LETTER, 1, 1, 1, 1);
                PdfWriter writer = null;

                try
                {
                    PlantillaTicketPromociones ticket = new PlantillaTicketPromociones(origen);
                    writer = PdfWriter.GetInstance(document, new FileStream(ruta, FileMode.OpenOrCreate));

                    document.Open();
                    document.Add(ticket.obtenerPlantilla());
                }
                finally
                {
                    document.Close();
                    document.Dispose();

                    if (writer != null)
                    {
                        writer.Close();
                        writer.Dispose();
                    }
                }
            }
            else
            {
                throw new Exception(Errores.CONFIGURAR_GENERADOR, null);
            }
        }

        public void generarFormatoReimpresion(ParametrosBanamex origen)
        {
            if (ruta != null)
            {
                Document document = new Document(PageSize.LETTER, 1, 1, 1, 1);
                PdfWriter writer = null;

                try
                {
                    PlantillaTicketBanamex ticket = new PlantillaTicketBanamex(font, origen);
                    writer = PdfWriter.GetInstance(document, new FileStream(ruta, FileMode.OpenOrCreate));

                    document.Open();
                    document.Add(ticket.obtenerPlantillaReimpresion());
                }
                finally
                {
                    document.Close();
                    document.Dispose();

                    if (writer != null)
                    {
                        writer.Close();
                        writer.Dispose();
                    }
                }
            }
            else
            {
                throw new Exception(Errores.CONFIGURAR_GENERADOR, null);
            }
        }

        public void configurarGenerador(String ruta, EsquemaImpresion tipoImpresion)
        {
            this.ruta          = ruta;
            this.tipoImpresion = tipoImpresion;
        }

        public String generarFormato(FormatoAjuste formato)
        {
            string ruta    = "C:/Temp/";
            string archivo = "archivoTemp.pdf";
            string doc     = ruta + archivo;

            if (!Directory.Exists(ruta))
            {
                Directory.CreateDirectory(ruta);
            }

            if (File.Exists(doc))
            {
                File.Delete(doc);
            }

            Document document      = new Document(PageSize.LETTER, 1, 1, 1, 1);
            PlantillaAjuste ajuste = new PlantillaAjuste(formato, font);
            PdfWriter writer       = null;

            try
            {
                writer = PdfWriter.GetInstance(document, new FileStream(doc, FileMode.OpenOrCreate));
                document.Open();
                document.Add(ajuste.getPlantilla());
            }
            finally
            {
                document.Close();
                document.Dispose();

                if (writer != null)
                {
                    writer.Close();
                    writer.Dispose();
                }
            }

            return doc;
        }

        public String generarFormato(FormatoTiraBanco formato)
        {
            string ruta    = "C:/Temp/";
            string archivo = "archivoTemp.pdf";
            string doc     = ruta + archivo;

            if (!Directory.Exists(ruta))
            {
                Directory.CreateDirectory(ruta);
            }

            if (File.Exists(doc))
            {
                File.Delete(doc);
            }

            Document document       = new Document(PageSize.LETTER, 1, 1, 1, 1);
            PlantillaTiraBanco tira = new PlantillaTiraBanco(formato, font);
            PdfWriter writer        = null;

            try
            {
                writer = PdfWriter.GetInstance(document, new FileStream(doc, FileMode.OpenOrCreate));
                document.Open();
                document.Add(tira.getPlantilla());
            }
            finally
            {
                document.Close();
                document.Dispose();

                if (writer != null)
                {
                    writer.Close();
                    writer.Dispose();
                }
            }

            return doc;
        }

        public String generarFormato(FormatoCorteCaja formatoCC)
        {
            string ruta    = "C:/Temp/";
            string archivo = "archivoTemp.pdf";
            string doc     = ruta + archivo;

            if (!Directory.Exists(ruta))
            {
                Directory.CreateDirectory(ruta);
            }

            if (File.Exists(doc))
            {
                File.Delete(doc);
            }

            Document document      = new Document(PageSize.LETTER, 1, 1, 1, 1);
            PlantillaCorteCaja pCC = new PlantillaCorteCaja(formatoCC, font);
            PdfWriter writer       = null;

            try
            {
                writer = PdfWriter.GetInstance(document, new FileStream(doc, FileMode.OpenOrCreate));
                document.Open();
                document.Add(pCC.getPlantilla());
            }
            finally
            {
                document.Close();
                document.Dispose();

                if (writer != null)
                {
                    writer.Close();
                    writer.Dispose();
                }
            }

            return doc;
        }

        public String generarFormato(String xml)
        {
            string ruta    = "C:/Temp/";
            string archivo = "archivoFactura.pdf";
            string doc     = ruta + archivo;

            if (!Directory.Exists(ruta))
            {
                Directory.CreateDirectory(ruta);
            }

            if (File.Exists(doc))
            {
                File.Delete(doc);
            }

            Document document      = new Document(PageSize.LETTER, 1, 1, 1, 1);
            PlantillaFactura venta = new PlantillaFactura(xml, font);
            PdfWriter writer       = null;

            try
            {
                writer = PdfWriter.GetInstance(document, new FileStream(doc, FileMode.OpenOrCreate));
                document.Open();
                document.Add(venta.getPlantilla());
            }
            finally
            {
                document.Close();
                document.Dispose();

                if (writer != null)
                {
                    writer.Close();
                    writer.Dispose();
                }
            }

            return doc;
        }

        //public void generarFormato(ParametrosBanamex origen)
        //{
        //    throw new NotImplementedException();
        //}

        public void generarFormato(FormatoTicketBancomer origen)
        {
            throw new NotImplementedException();
        }

        public void generarFormato(ClienteJardines clienteJardines)
        {
           
                if (ruta != null)
                {
                Document document = new Document(PageSize.LETTER, 1, 1, 1, 1);
                PdfWriter writer = null;

                try
                {
                   
                    writer = PdfWriter.GetInstance(document, new FileStream(ruta, FileMode.OpenOrCreate));

                    document.Open();

                    PlantillaBoleto valeAnti = new PlantillaBoleto(clienteJardines);
                    //    doc = new Document(PageSize.LETTER, 1, 1, 1, 1);
                    //    writer = PdfWriter.GetInstance(doc, new FileStream(ruta, FileMode.Create));
                    //    doc.Open();
                        document.Add(valeAnti.getPlantilla());

                        document.Close();
                        writer.Close();


                    }
                catch (Exception ex)
                {

                }
                    finally
                    {
                        if (document != null && writer != null)
                        {
                        document.Dispose();
                            writer.Dispose();
                        }
                    }
                }
                else
                {
                    throw new Exception(Errores.CONFIGURAR_GENERADOR, null);
                }
            
        }
    }
}