using Core.Auxiliares;
using Core.Interfaces.GeneradorFormatos;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using DocumentFormat.OpenXml.Presentation;
using GeneradorFormatos.MovimientosAlmacen;
using iTextSharp.text.pdf;
using PdfiumViewer;
using Repositorio.Repositorio;
using System;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;

namespace WindowsForms.Auxiliares
{
    public class ControlImpresion
    {
        public String nombreArchivo;
        public FormatoMovimientoAlmacen formatoMovimiento;
        public FormatoVenta formatoVenta;
        public IGeneradorFormatos generador;
        EsquemaImpresion tipoImpresion;
        public EsquemaModulos modulo;
        public IBitacoraImpresionDAO iBitacora;
        public bool confirmacion;
        public String impresion;
        public String archivo;
        public bool impresoraPredeterminada;
        public EsquemaModulos moduloNuevo;
        public String folio;
        private FormatoTicketBancomer formatoBancomer;
        private ParametrosBanamex formatoBanamex;
        private FormatoPromociones formatoPromociones;
        public Anticipo anti;


        public ClienteJardines ClienteJardines { get; }

        public ControlImpresion(String archivo, bool confirmacion, bool impresoraPredeterminada, EsquemaModulos moduloNuevo, String impresion)
        {
            this.archivo = archivo;
            this.confirmacion = confirmacion;
            this.impresoraPredeterminada = impresoraPredeterminada;
            this.moduloNuevo = moduloNuevo;
            this.iBitacora = new DAOBitacoraImpresion();
            this.impresion = impresion;
        }

        public ControlImpresion(EsquemaImpresion tipoImpresion, FormatoMovimientoAlmacen formato, IGeneradorFormatos generador, IBitacoraImpresionDAO iBitacora)
        {
            this.formatoMovimiento = formato;
            this.generador = generador;
            this.tipoImpresion = tipoImpresion;
            this.iBitacora = iBitacora;
        }

        public ControlImpresion(EsquemaImpresion tipoImpresion, FormatoMovimientoAlmacen formato, IGeneradorFormatos generador, IBitacoraImpresionDAO iBitacora, Anticipo _anti)
        {
            this.formatoMovimiento = formato;
            this.generador = generador;
            this.tipoImpresion = tipoImpresion;
            this.iBitacora = iBitacora;
            this.anti = _anti;
        }

        public ControlImpresion(EsquemaImpresion tipoImpresion, FormatoVenta formato, IGeneradorFormatos generador, IBitacoraImpresionDAO iBitacora, EsquemaModulos _modulo)
        {
            this.formatoVenta = formato;
            this.generador = generador;
            this.tipoImpresion = tipoImpresion;
            this.iBitacora = iBitacora;
            this.modulo = _modulo;
        }



        public ControlImpresion(String folio, String archivo, String impresion, EsquemaModulos moduloNuevo, bool confirmacion, bool impresoraPredeterminada)
        {
            this.folio = folio;
            this.archivo = archivo;
            this.impresion = impresion;
            this.confirmacion = confirmacion;
            this.impresoraPredeterminada = impresoraPredeterminada;
            this.moduloNuevo = moduloNuevo;
            this.iBitacora = new DAOBitacoraImpresion();
        }

        public ControlImpresion(String archivo, String impresion, EsquemaModulos moduloNuevo, bool confirmacion, bool impresoraPredeterminada)
        {
            this.archivo = archivo;
            this.impresion = impresion;
            this.confirmacion = confirmacion;
            this.impresoraPredeterminada = impresoraPredeterminada;
            this.moduloNuevo = moduloNuevo;
            this.iBitacora = new DAOBitacoraImpresion();
        }

        public ControlImpresion(String archivo, bool impresoraPredeterminada)
        {
            this.archivo = archivo;
            this.impresoraPredeterminada = impresoraPredeterminada;
        }

        public ControlImpresion(FormatoTicketBancomer formato, IGeneradorFormatos generador)
        {
            formatoBancomer = formato;
            this.generador = generador;
            this.tipoImpresion = EsquemaImpresion.ticketBancomer;
        }

        public ControlImpresion(ParametrosBanamex formato, IGeneradorFormatos generador)
        {
            formatoBanamex = formato;
            this.generador = generador;
            this.tipoImpresion = EsquemaImpresion.ticketBancomer;
        }

        public ControlImpresion(FormatoPromociones formato, IGeneradorFormatos generador)
        {
            formatoPromociones = formato;
            this.generador = generador;
            this.tipoImpresion = EsquemaImpresion.Promociones;
        }

        public ControlImpresion(ClienteJardines clienteJardines, IGeneradorFormatos generador, IBitacoraImpresionDAO iBitacora)
        {
            ClienteJardines = clienteJardines;
            this.generador = generador;
            this.iBitacora = iBitacora;
        }

        public ControlImpresion(FormatoPromociones formato, GenerarPDF generador)
        {
            formatoPromociones = formato;
            this.generador = generador;
            this.tipoImpresion = EsquemaImpresion.Promociones;
        }

        public void imprimirTicketBancomer()
        {
            nombreArchivo = obtenerNombreArchivoTicketBancomer();

            Console.WriteLine("FileName: " + nombreArchivo);

            if (!nombreArchivo.Equals(""))
            {
                generarFormato(nombreArchivo);
                enviarImprimir(nombreArchivo);
            }
        }

        //public void imprimirTicketBanamex()
        //{
        //    nombreArchivo = obtenerNombreArchivoTicketBancomer();

        //    Console.WriteLine("FileName: " + nombreArchivo);

        //    if (!nombreArchivo.Equals(""))
        //    {
        //        generarFormato(nombreArchivo);
        //        enviarImprimir(nombreArchivo);
        //    }
        //}

        public void imprimirTicketBanamex()
        {
            nombreArchivo = obtenerNombreArchivoTicketBancomer();

            Console.WriteLine("FileName: " + nombreArchivo);

            if (!nombreArchivo.Equals(""))
            {
                generarFormatoBanamex(nombreArchivo);
                //enviarImprimir(nombreArchivo);
                enviarImprimirDotMatrix(nombreArchivo);
            }
        }



        public void imprimirPromociones()
        {
            nombreArchivo = obtenerNombreArchivoPromociones();

            Console.WriteLine("FileName: " + nombreArchivo);

            if (!nombreArchivo.Equals(""))
            {
                generarFormatoPromociones(nombreArchivo);
                //enviarImprimir(nombreArchivo);
                enviarImprimirDotMatrix(nombreArchivo);
            }
        }


        public void imprimirTira()
        {
            nombreArchivo = obtenerNombreArchivoPromociones();

            Console.WriteLine("FileName: " + nombreArchivo);

            if (!nombreArchivo.Equals(""))
            {
                generarFormatoPromocionesTira(nombreArchivo);
                //enviarImprimir(nombreArchivo);
                enviarImprimirDotMatrix(nombreArchivo);
            }
        }


        public void ReimprimirTicketBanamex()
        {
            nombreArchivo = obtenerNombreArchivoTicketBancomer();

            Console.WriteLine("FileName: " + nombreArchivo);

            if (!nombreArchivo.Equals(""))
            {
                generarFormatoBanamexReimprimir(nombreArchivo);
                //enviarImprimir(nombreArchivo);
                enviarImprimirDotMatrix(nombreArchivo);
            }
        }

        private String obtenerNombreArchivo(String titulo)
        {
            String ruta = "C:/Temp/";
            String archivo = "movimiento" + DateTime.Now.ToString("ddMMyyyyhhmmss") + ".txt";

            if (tipoImpresion.Equals(EsquemaImpresion.ventaTicket))
            {
                archivo = "ticket" + DateTime.Now.ToString("ddMMyyyyhhmmss") + ".pdf";
                //archivo = "Ticket.pdf";
            }
            //else
            //{
            //    SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            //    saveFileDialog1.Filter = "PDF Document|*.pdf";
            //    saveFileDialog1.Title = "Guardar " + titulo;
            //    saveFileDialog1.ShowDialog();

            //    // If the file name is not an empty string open it for saving.  
            //    return saveFileDialog1.FileName;
            //}
            if (!Directory.Exists(ruta))
            {
                Directory.CreateDirectory(ruta);
            }

            // Try to create the directory.

            return ruta + archivo;
        }

        private String obtenerNombreArchivoTicketBancomer()
        {
            String ruta = "C:/Temp/";
            String archivo = "TicketBancomer.pdf";

            if (!Directory.Exists(ruta))
            {
                Directory.CreateDirectory(ruta);
            }

            return ruta + archivo;
        }


        private String obtenerNombreArchivoPromociones()
        {
            String ruta = "C:/Temp/";
            String archivo = "Promociones.pdf";

            if (!Directory.Exists(ruta))
            {
                Directory.CreateDirectory(ruta);
            }

            return ruta + archivo;
        }

        private String obtenerNombreBoleto()
        {
            String ruta = "C:/Temp/";
            String archivo = "Boleto.pdf";

            if (!Directory.Exists(ruta))
            {
                Directory.CreateDirectory(ruta);
            }

            return ruta + archivo;
        }

        public void imprimir(bool esReimpresionVale = false)
        {
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            String mensaje = "¿Desea imprimir el movimiento?";
            bool permiso = false;

            if (tipoImpresion.Equals(EsquemaImpresion.valeDevolucionTransaccion) || tipoImpresion.Equals(EsquemaImpresion.valeDevolucion))
            {
                if (esReimpresionVale)
                {
                    mensaje = "¿Desea reimprimir el vale de devolución?";
                    buttons = MessageBoxButtons.YesNo;
                }
                else
                {
                    mensaje = "Imprimir el vale de devolución";
                    buttons = MessageBoxButtons.OK;
                }
            }

            if (!tipoImpresion.Equals(EsquemaImpresion.ventaTicket))
            {
                DialogResult dRes = MessageBox.Show(mensaje, "Imprimir", buttons, MessageBoxIcon.Question);

                if (dRes == DialogResult.Yes || dRes == DialogResult.OK)
                {
                    permiso = true;
                }
            }
            else
            {
                permiso = true;
            }

            if (permiso)
            {
                if (formatoMovimiento != null)
                {
                    obtenerModulo(formatoMovimiento.movimiento);
                }

                if (tipoImpresion.Equals(EsquemaImpresion.Anticipo))
                {
                    try
                    {
                        nombreArchivo = obtenerNombreArchivo("Movimiento");
                        Console.WriteLine("FileName: " + nombreArchivo);

                        if (!nombreArchivo.Equals(""))
                        {
                            generarFormatoAnticipo(nombreArchivo, anti, esReimpresionVale);
                            enviarImprimirDotMatrix(nombreArchivo);
                            File.Delete(nombreArchivo);
                        }
                        else
                        {
                            MessageBox.Show("Nombre de archivo a imprimir vacio.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("Excepcion al imprimir: " + e);
                        MessageBox.Show("Ocurrio un error al imprimir. " + e.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {

                    ControlAutorizacionesIU control = new ControlAutorizacionesIU(modulo, EsquemaPermisos.imprimir, "Autorizacion para imprimir");

                    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(autorizacion =>
                    {
                        if (autorizacion)
                        {
                            try
                            {
                                nombreArchivo = obtenerNombreArchivo("Movimiento");
                                Console.WriteLine("FileName: " + nombreArchivo);

                                if (!nombreArchivo.Equals(""))
                                {
                                    generarFormato(nombreArchivo, esReimpresionVale);
                                    enviarImprimirDotMatrix(nombreArchivo);
                                    //File.Delete(nombreArchivo);
                                }
                                else
                                {
                                    MessageBox.Show("Nombre de archivo a imprimir vacio.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                            catch (Exception e)
                            {
                                Console.WriteLine("Excepcion al imprimir: " + e);
                                MessageBox.Show("Ocurrio un error al imprimir. " + e.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    });

                    control.verificaAutorizacion();

                    int idUsuario = control.obtenerIdUsuarioAutorizo();

                    if (idUsuario > 0)
                    {
                        //enviarBitacoraImpresion(formatoMovimiento != null ? formatoMovimiento.referencia : formatoVenta.folioVenta,idUsuario);
                    }

                }
            }
        }

        private void enviarImprimir(String fileName)
        {
            PdfiumViewer.PdfDocument doc = PdfiumViewer.PdfDocument.Load(fileName);
            PrintDocument pd = new PrintDocument();
            var docToPrint = doc.CreatePrintDocument();

            try
            {
                //Set the printer and select the pages you want to print 
                switch (tipoImpresion)
                {
                    case EsquemaImpresion.movimientoAlmacen:
                        using (StreamReader sr = new StreamReader(fileName))
                        {
                            String str = sr.ReadToEnd();
                            pd.PrintPage += (Object sender, System.Drawing.Printing.PrintPageEventArgs e) =>
                            {
                                e.Graphics.DrawString(str, new System.Drawing.Font("Arial", 10), Brushes.Black, 100, 10);
                            };
                        }

                        //PrintDialog dialogPrint = new PrintDialog();
                        //dialogPrint.AllowPrintToFile = false;
                        //dialogPrint.AllowSomePages = false;
                        //dialogPrint.AllowCurrentPage = false;
                        //dialogPrint.AllowSelection = false;

                        //if (dialogPrint.ShowDialog() == DialogResult.OK)
                        //{
                        //    docToPrint.PrinterSettings.PrinterName = dialogPrint.PrinterSettings.PrinterName;
                        //    docToPrint.Print();
                        //}

                        break;
                    default:
                        //docToPrint.PrintController = new System.Drawing.Printing.StandardPrintController();
                        //docToPrint.Print();

                        //PrintDialog dialogPrint = new PrintDialog();
                        //dialogPrint.AllowPrintToFile = false;
                        //dialogPrint.AllowSomePages = false;
                        //dialogPrint.AllowCurrentPage = false;
                        //dialogPrint.AllowSelection = false;

                        //if (dialogPrint.ShowDialog() == DialogResult.OK)
                        //{
                        //    docToPrint.PrinterSettings.PrinterName = dialogPrint.PrinterSettings.PrinterName;
                        //    docToPrint.Print();
                        //}


                        PrintDialog pdi = new PrintDialog();
                        DialogResult result = pdi.ShowDialog();

                        if (result == DialogResult.OK)
                        {
                            string print = pdi.PrinterSettings.PrinterName;

                            var printerSettings = new System.Drawing.Printing.PrinterSettings
                            {
                                PrinterName = print,
                                Copies = 1,
                            };

                            var pageSettings = new System.Drawing.Printing.PageSettings(printerSettings)
                            {
                                Margins = new System.Drawing.Printing.Margins(0, 0, 0, 0),
                                PaperSize = new System.Drawing.Printing.PaperSize("Letter", 850, 1100),
                            };

                            using (var docume = PdfiumViewer.PdfDocument.Load(fileName))
                            {
                                using (var printDocument = docume.CreatePrintDocument())
                                {
                                    printDocument.PrinterSettings = printerSettings;
                                    printDocument.DefaultPageSettings = pageSettings;
                                    printDocument.PrintController = new System.Drawing.Printing.StandardPrintController();
                                    printDocument.Print();
                                }
                            }
                        }

                        break;
                }
            }
            finally
            {
                doc.Dispose();
                docToPrint.Dispose();
            }
        }

        private void enviarImprimirDotMatrix(String fileName)
        {
            try
            {
                if (tipoImpresion == EsquemaImpresion.ventaTicket || tipoImpresion == EsquemaImpresion.ticketBancomer || tipoImpresion==EsquemaImpresion.Promociones)
                {
                    if (Sesion.usuario.idPerfil == 1 || Sesion.usuario.idPerfil == 2 || Sesion.usuario.idPerfil == 3)
                    {
                        PrintDialog pd = new PrintDialog();
                        DialogResult result = pd.ShowDialog();

                        if (result == DialogResult.OK)
                        {
                            string print = pd.PrinterSettings.PrinterName;

                            var printerSettings = new System.Drawing.Printing.PrinterSettings
                            {
                                PrinterName = print,
                                Copies = 1,
                            };

                            var pageSettings = new System.Drawing.Printing.PageSettings(printerSettings)
                            {
                                Margins = new System.Drawing.Printing.Margins(0, 0, 0, 0),
                                PaperSize = new System.Drawing.Printing.PaperSize("Letter", 850, 1100),
                            };

                            using (var docume = PdfiumViewer.PdfDocument.Load(fileName))
                            {
                                using (var printDocument = docume.CreatePrintDocument())
                                {
                                    printDocument.PrinterSettings = printerSettings;
                                    printDocument.DefaultPageSettings = pageSettings;
                                    printDocument.PrintController = new System.Drawing.Printing.StandardPrintController();
                                    printDocument.Print();
                                }
                            }
                        }
                    }
                    else
                    {
                        var printerSettings = new System.Drawing.Printing.PrinterSettings
                        {
                            Copies = 1,
                        };

                        var pageSettings = new System.Drawing.Printing.PageSettings(printerSettings)
                        {
                            Margins = new System.Drawing.Printing.Margins(0, 0, 0, 0),
                            PaperSize = new System.Drawing.Printing.PaperSize("Letter", 850, 1100),
                        };

                        using (var docume = PdfiumViewer.PdfDocument.Load(fileName))
                        {
                            using (var printDocument = docume.CreatePrintDocument())
                            {
                                printDocument.PrinterSettings = printerSettings;
                                printDocument.DefaultPageSettings = pageSettings;
                                printDocument.PrintController = new System.Drawing.Printing.StandardPrintController();
                                printDocument.Print();
                            }
                        }
                    }
                }
                else
                {
                    //if (tipoImpresion == EsquemaImpresion.movimientoAlmacen)
                    //{

                    //    string uno = "";


                    //    for (int i = 0; i < 4; i++)
                    //    {

                    //        PrintDialog print = new PrintDialog();
                    //        DialogResult result = print.ShowDialog();



                    //        if (result == DialogResult.OK)
                    //        {
                    //            string name = print.PrinterSettings.PrinterName;
                    //            PrintDocument pd = new PrintDocument();

                    //            pd.PrinterSettings.PrinterName = name;









                    //            pd.PrintPage += (Object sender, System.Drawing.Printing.PrintPageEventArgs e) =>
                    //            {
                    //                e.Graphics.DrawString(uno, new Font(FontFamily.GenericMonospace, 9), Brushes.Black, 10, 10);
                    //            };

                    //            pd.Print();
                    //            //pd = new PrintDocument();

                    //            //pd.PrintPage += (Object sender, System.Drawing.Printing.PrintPageEventArgs e) =>
                    //            //{
                    //            //    e.Graphics.DrawString(dos, new Font(FontFamily.GenericMonospace, 9), Brushes.Black, 10, 10);
                    //            //};

                    //            //pd.Print();
                    //            //pd = new PrintDocument();

                    //            //pd.PrintPage += (Object sender, System.Drawing.Printing.PrintPageEventArgs e) =>
                    //            //{
                    //            //    e.Graphics.DrawString(tres, new Font(FontFamily.GenericMonospace, 9), Brushes.Black, 10, 10);
                    //            //};

                    //            //pd.Print();

                    //        }
                    //    }


                    //}
                    if (tipoImpresion == EsquemaImpresion.movimientoAlmacen)
                    {
                        PrintDialog print = new PrintDialog();
                        DialogResult result = print.ShowDialog();

                        if (result == DialogResult.OK)
                        {
                            string name = print.PrinterSettings.PrinterName;
                            PrintDocument pd = new PrintDocument();

                            pd.PrinterSettings.PrinterName = name;

                            using (StreamReader sr = new StreamReader(fileName))
                            {
                                String str = sr.ReadToEnd();

                                pd.PrintPage += (Object sender, System.Drawing.Printing.PrintPageEventArgs e) =>
                                {
                                    e.Graphics.DrawString(str, new System.Drawing.Font(FontFamily.GenericMonospace, 9), Brushes.Black, 10, 10);
                                };

                                pd.Print();
                            }
                        }
                    }
                    else
                    {
                        PrintDialog pd = new PrintDialog();
                        DialogResult result = pd.ShowDialog();

                        if (result == DialogResult.OK)
                        {
                            string print = pd.PrinterSettings.PrinterName;

                            var printerSettings = new System.Drawing.Printing.PrinterSettings
                            {
                                PrinterName = print,
                                Copies = 1,
                            };

                            var pageSettings = new System.Drawing.Printing.PageSettings(printerSettings)
                            {
                                Margins = new System.Drawing.Printing.Margins(0, 0, 0, 0),
                                PaperSize = new System.Drawing.Printing.PaperSize("Letter", 850, 1100),
                            };

                            using (var docume = PdfiumViewer.PdfDocument.Load(fileName))
                            {
                                using (var printDocument = docume.CreatePrintDocument())
                                {
                                    printDocument.PrinterSettings = printerSettings;
                                    printDocument.DefaultPageSettings = pageSettings;
                                    printDocument.PrintController = new System.Drawing.Printing.StandardPrintController();
                                    printDocument.Print();
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                /* Todo este codigo del bloque es el original de impresion */
                if (tipoImpresion == EsquemaImpresion.movimientoAlmacen)
                {
                    PrintDocument pd = new PrintDocument();

                    try
                    {
                        using (StreamReader sr = new StreamReader(fileName))
                        {
                            String str = sr.ReadToEnd();

                            pd.PrintPage += (Object sender, System.Drawing.Printing.PrintPageEventArgs e) =>
                            {
                                e.Graphics.DrawString(str, new System.Drawing.Font(FontFamily.GenericMonospace, 9), Brushes.Black, 10, 10);
                            };

                            pd.Print();
                        }
                    }
                    catch (Exception)
                    {

                    }
                }
                else
                {
                    PdfiumViewer.PdfDocument doc = PdfiumViewer.PdfDocument.Load(fileName);
                    var docToPrint = doc.CreatePrintDocument();

                    try
                    {
                        docToPrint.PrintController = new System.Drawing.Printing.StandardPrintController();
                        docToPrint.Print();
                    }
                    catch (Exception)
                    {

                    }
                    finally
                    {
                        doc.Dispose();
                        docToPrint.Dispose();
                    }
                }
            }
        }

        public void imprimirCorte(bool opcion, int noImpresiones)
        {

            if (Sesion.usuario.idSucursal == 54)
            {
                PrintDialog pd = new PrintDialog();
                DialogResult result = pd.ShowDialog();

                if (result == DialogResult.OK)
                {
                    string print = pd.PrinterSettings.PrinterName;

                    var printerSettings = new System.Drawing.Printing.PrinterSettings
                    {
                        PrinterName = print,
                        Copies = 1,
                    };

                    var pageSettings = new System.Drawing.Printing.PageSettings(printerSettings)
                    {
                        Margins = new System.Drawing.Printing.Margins(0, 0, 0, 0),
                        PaperSize = new System.Drawing.Printing.PaperSize("Letter", 850, 1100),
                    };

                    using (var docume = PdfiumViewer.PdfDocument.Load(archivo))
                    {
                        using (var printDocument = docume.CreatePrintDocument())
                        {
                            printDocument.PrinterSettings = printerSettings;
                            printDocument.DefaultPageSettings = pageSettings;
                            printDocument.PrintController = new System.Drawing.Printing.StandardPrintController();
                            printDocument.Print();
                        }
                    }
                }
            }
            else
            {


                if (opcion)
                {
                    bool permiso = confirmacionImpresion();

                    if (permiso)
                    {
                        int idAutorizador = obtenerIdAutorizador();

                        if (idAutorizador > 0)
                        {
                            try
                            {
                                PrintDialog pd = new PrintDialog();

                                var printerSettings = new System.Drawing.Printing.PrinterSettings
                                {
                                    Copies = 1,
                                };

                                var pageSettings = new System.Drawing.Printing.PageSettings(printerSettings)
                                {
                                    Margins = new System.Drawing.Printing.Margins(0, 0, 0, 0),
                                    PaperSize = new System.Drawing.Printing.PaperSize("Letter", 850, 1100),
                                };

                                using (var docume = PdfiumViewer.PdfDocument.Load(archivo))
                                {
                                    using (var printDocument = docume.CreatePrintDocument())
                                    {
                                        printDocument.PrinterSettings = printerSettings;
                                        printDocument.DefaultPageSettings = pageSettings;
                                        printDocument.PrintController = new System.Drawing.Printing.StandardPrintController();

                                        for (int i = 0; i < noImpresiones; i++)
                                        {
                                            printDocument.Print();
                                        }
                                    }
                                }
                            }
                            catch (Exception e)
                            {
                                MessageBox.Show("Ocurrio un error al imprimir." + e.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                else
                {
                    try
                    {
                        PrintDialog pd = new PrintDialog();

                        var printerSettings = new System.Drawing.Printing.PrinterSettings
                        {
                            Copies = 1,
                        };

                        var pageSettings = new System.Drawing.Printing.PageSettings(printerSettings)
                        {
                            Margins = new System.Drawing.Printing.Margins(0, 0, 0, 0),
                            PaperSize = new System.Drawing.Printing.PaperSize("Letter", 850, 1100),
                        };

                        using (var docume = PdfiumViewer.PdfDocument.Load(archivo))
                        {
                            using (var printDocument = docume.CreatePrintDocument())
                            {
                                printDocument.PrinterSettings = printerSettings;
                                printDocument.DefaultPageSettings = pageSettings;
                                printDocument.PrintController = new System.Drawing.Printing.StandardPrintController();

                                for (int i = 0; i < noImpresiones; i++)
                                {
                                    printDocument.Print();
                                }
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        MessageBox.Show("Ocurrio un error al imprimir." + e.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        public void imprimirDefault()
        {
            bool permiso = confirmacionImpresion();

            if (Sesion.usuario.idSucursal == 54)
            {
                PrintDialog pd = new PrintDialog();
                DialogResult result = pd.ShowDialog();

                if (result == DialogResult.OK)
                {
                    string print = pd.PrinterSettings.PrinterName;

                    var printerSettings = new System.Drawing.Printing.PrinterSettings
                    {
                        PrinterName = print,
                        Copies = 1,
                    };

                    var pageSettings = new System.Drawing.Printing.PageSettings(printerSettings)
                    {
                        Margins = new System.Drawing.Printing.Margins(0, 0, 0, 0),
                        PaperSize = new System.Drawing.Printing.PaperSize("Letter", 850, 1100),
                    };

                    using (var docume = PdfiumViewer.PdfDocument.Load(archivo))
                    {
                        using (var printDocument = docume.CreatePrintDocument())
                        {
                            printDocument.PrinterSettings = printerSettings;
                            printDocument.DefaultPageSettings = pageSettings;
                            printDocument.PrintController = new System.Drawing.Printing.StandardPrintController();
                            printDocument.Print();
                        }
                    }
                }
            }
            else
            {


                if (permiso)
                {
                    int idAutorizador = obtenerIdAutorizador();

                    if (idAutorizador > 0)
                    {
                        try
                        {
                            PrintDialog pd = new PrintDialog();

                            var printerSettings = new System.Drawing.Printing.PrinterSettings
                            {
                                Copies = 1,
                            };

                            var pageSettings = new System.Drawing.Printing.PageSettings(printerSettings)
                            {
                                Margins = new System.Drawing.Printing.Margins(0, 0, 0, 0),
                                PaperSize = new System.Drawing.Printing.PaperSize("Letter", 850, 1100),
                            };

                            using (var docume = PdfiumViewer.PdfDocument.Load(archivo))
                            {
                                using (var printDocument = docume.CreatePrintDocument())
                                {
                                    printDocument.PrinterSettings = printerSettings;
                                    printDocument.DefaultPageSettings = pageSettings;
                                    printDocument.PrintController = new System.Drawing.Printing.StandardPrintController();
                                    printDocument.Print();
                                }
                            }

                            //enviarBitacoraImpresion(folio, idAutorizador,40);
                        }
                        catch (Exception e)
                        {
                            MessageBox.Show("Ocurrio un error al imprimir. " + e.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }

            }
        }

        public void imprimirBoleto()
        {
            nombreArchivo = obtenerNombreBoleto();

            Console.WriteLine("FileName: " + nombreArchivo);

            if (!nombreArchivo.Equals(""))
            {
                generarFormatoBoleto(nombreArchivo);
                enviarImprimir(nombreArchivo);
            }
        }

        public void imprimirRetiro(int noImpresiones)
        {
            try
            {

                if (Sesion.usuario.idSucursal == 54)
                {
                    PrintDialog pd = new PrintDialog();
                    DialogResult result = pd.ShowDialog();

                    if (result == DialogResult.OK)
                    {
                        string print = pd.PrinterSettings.PrinterName;

                        var printerSettings = new System.Drawing.Printing.PrinterSettings
                        {
                            PrinterName = print,
                            Copies = 1,
                        };

                        var pageSettings = new System.Drawing.Printing.PageSettings(printerSettings)
                        {
                            Margins = new System.Drawing.Printing.Margins(0, 0, 0, 0),
                            PaperSize = new System.Drawing.Printing.PaperSize("Letter", 850, 1100),
                        };

                        using (var docume = PdfiumViewer.PdfDocument.Load(archivo))
                        {
                            using (var printDocument = docume.CreatePrintDocument())
                            {
                                printDocument.PrinterSettings = printerSettings;
                                printDocument.DefaultPageSettings = pageSettings;
                                printDocument.PrintController = new System.Drawing.Printing.StandardPrintController();
                                printDocument.Print();
                            }
                        }
                    }
                }
                else
                {

                    PrintDialog pd = new PrintDialog();

                var printerSettings = new System.Drawing.Printing.PrinterSettings
                {
                    Copies = 1,
                };

                var pageSettings = new System.Drawing.Printing.PageSettings(printerSettings)
                {
                    Margins = new System.Drawing.Printing.Margins(0, 0, 0, 0),
                    PaperSize = new System.Drawing.Printing.PaperSize("Letter", 850, 1100),
                };

                using (var docume = PdfiumViewer.PdfDocument.Load(archivo))
                {
                    using (var printDocument = docume.CreatePrintDocument())
                    {
                        printDocument.PrinterSettings = printerSettings;
                        printDocument.DefaultPageSettings = pageSettings;
                        printDocument.PrintController = new System.Drawing.Printing.StandardPrintController();

                        for (int i = 0; i < noImpresiones; i++)
                        {
                            printDocument.Print();
                        }
                    }
                }

            }
            }
            catch (Exception e)
            {
                MessageBox.Show("Ocurrio un error al imprimir." + e.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void imprimirMovimientoCaja(string ruta)
        {

            PrintAction pa = new PrintAction();

            try
            {

                if (Sesion.usuario.idSucursal == 54)
                {
                    PrintDialog pd = new PrintDialog();
                    DialogResult result = pd.ShowDialog();

                    if (result == DialogResult.OK)
                    {
                        string print = pd.PrinterSettings.PrinterName;

                        var printerSettings = new System.Drawing.Printing.PrinterSettings
                        {
                            PrinterName = print,
                            Copies = 1,
                        };

                        var pageSettings = new System.Drawing.Printing.PageSettings(printerSettings)
                        {
                            Margins = new System.Drawing.Printing.Margins(0, 0, 0, 0),
                            PaperSize = new System.Drawing.Printing.PaperSize("Letter", 850, 1100),
                        };

                        using (var docume = PdfiumViewer.PdfDocument.Load(archivo))
                        {
                            using (var printDocument = docume.CreatePrintDocument())
                            {
                                printDocument.PrinterSettings = printerSettings;
                                printDocument.DefaultPageSettings = pageSettings;
                                printDocument.PrintController = new System.Drawing.Printing.StandardPrintController();
                                printDocument.Print();
                            }
                        }
                    }
                }
                else
                {
                    PrintDialog pd = new PrintDialog();

                var printerSettings = new System.Drawing.Printing.PrinterSettings
                {
                    Copies = 1,
                };

                var pageSettings = new System.Drawing.Printing.PageSettings(printerSettings)
                {
                    Margins = new System.Drawing.Printing.Margins(0, 0, 0, 0),
                    PaperSize = new System.Drawing.Printing.PaperSize("Letter", 850, 1100),
                };

                using (var docume = PdfiumViewer.PdfDocument.Load(ruta))
                {
                    using (var printDocument = docume.CreatePrintDocument())
                    {
                        printDocument.PrinterSettings = printerSettings;
                        printDocument.DefaultPageSettings = pageSettings;
                        printDocument.PrintController = new System.Drawing.Printing.StandardPrintController();


                        printDocument.Print();

                    }
                }

            }
            }
            catch (Exception e)
            {
                MessageBox.Show("Ocurrio un error al abrir el cajón." + e.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }





        public void imprimirDefaultRetiroTira(int noImpresiones)
        {
            bool permiso = confirmacionImpresion();

            if (Sesion.usuario.idSucursal == 54)
            {
                PrintDialog pd = new PrintDialog();
                DialogResult result = pd.ShowDialog();

                if (result == DialogResult.OK)
                {
                    string print = pd.PrinterSettings.PrinterName;

                    var printerSettings = new System.Drawing.Printing.PrinterSettings
                    {
                        PrinterName = print,
                        Copies = 1,
                    };

                    var pageSettings = new System.Drawing.Printing.PageSettings(printerSettings)
                    {
                        Margins = new System.Drawing.Printing.Margins(0, 0, 0, 0),
                        PaperSize = new System.Drawing.Printing.PaperSize("Letter", 850, 1100),
                    };

                    using (var docume = PdfiumViewer.PdfDocument.Load(archivo))
                    {
                        using (var printDocument = docume.CreatePrintDocument())
                        {
                            printDocument.PrinterSettings = printerSettings;
                            printDocument.DefaultPageSettings = pageSettings;
                            printDocument.PrintController = new System.Drawing.Printing.StandardPrintController();
                            printDocument.Print();
                        }
                    }
                }
            }
            else
            {

                if (permiso)
            {
                int idAutorizador = obtenerIdAutorizador();
                if (idAutorizador > 0)
                {
                    try
                    {
                        PrintDialog pd = new PrintDialog();

                        var printerSettings = new System.Drawing.Printing.PrinterSettings
                        {
                            Copies = 1,
                        };

                        var pageSettings = new System.Drawing.Printing.PageSettings(printerSettings)
                        {
                            Margins = new System.Drawing.Printing.Margins(0, 0, 0, 0),
                            PaperSize = new System.Drawing.Printing.PaperSize("Letter", 850, 1100),
                        };



                        using (var docume = PdfiumViewer.PdfDocument.Load(archivo))
                        {
                            using (var printDocument = docume.CreatePrintDocument())
                            {
                                printDocument.PrinterSettings = printerSettings;
                                printDocument.DefaultPageSettings = pageSettings;
                                printDocument.PrintController = new System.Drawing.Printing.StandardPrintController();

                                for (int i = 0; i < noImpresiones; i++)
                                {
                                    printDocument.Print();
                                }

                            }
                        }

                        //enviarBitacoraImpresion(folio, idAutorizador);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("Excepcion al imprimir: " + e.Message);
                        MessageBox.Show("Ocurrio un error al imprimir." + e.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        }

        private bool confirmacionImpresion()
        {
            bool valido = true;

            if (confirmacion)
            {
                String mensaje = "¿Desea imprimir " + impresion + "?";
                DialogResult dRes = MessageBox.Show(mensaje, "Imprimir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                valido = dRes == DialogResult.Yes;
            }

            return valido;
        }

        private int obtenerIdAutorizador()
        {
            bool autorizado;

            ControlAutorizacionesIU control = new ControlAutorizacionesIU(moduloNuevo, EsquemaPermisos.imprimir, "Autorizacion para imprimir");

            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(autorizacion =>
            {
                autorizado = autorizacion;
            });

            control.verificaAutorizacion();

            int idUsuario = control.obtenerIdUsuarioAutorizo();

            return idUsuario;
        }

        private void generarFormato(String ruta, bool esReimpresionVale = false)
        {
            generador.configurarGenerador(ruta, tipoImpresion);

            if (formatoMovimiento != null)
            {
                generador.generarFormato(formatoMovimiento, esReimpresionVale);
            }
            else
            {
                if (tipoImpresion == EsquemaImpresion.ticketBancomer)
                {
                    generador.generarFormato(formatoBancomer);
                }

                else
                {
                    //generador.generarFormato(formatoVenta);//TICKETVIEJO

                    generador.generarFormato2(formatoVenta);//TICKETVIEJO
                }
            }
        }

        private void generarFormatoBanamex(String ruta, bool esReimpresionVale = false)
        {
            generador.configurarGenerador(ruta, tipoImpresion);

            if (formatoMovimiento != null)
            {
                generador.generarFormato(formatoMovimiento, esReimpresionVale);
            }
            else
            {
               
                    generador.generarFormato(formatoBanamex);
                
            }
        }


        private void generarFormatoPromociones(String ruta, bool esReimpresionVale = false)
        {
            generador.configurarGenerador(ruta, tipoImpresion);

            if (formatoMovimiento != null)
            {
                generador.generarFormato(formatoMovimiento, esReimpresionVale);
            }
            else
            {

                generador.generarFormato(formatoPromociones);

            }
        }



        private void generarFormatoPromocionesTira(String ruta, bool esReimpresionVale = false)
        {
            generador.generarFormatoTira(formatoPromociones, ruta);

        }




        private void generarFormatoBoleto(String ruta, bool esReimpresionVale = false)
        {
            generador.configurarGenerador(ruta, tipoImpresion);

           

                generador.generarFormato(ClienteJardines);

            }        
        private void generarFormatoBanamexReimprimir(String ruta, bool esReimpresionVale = false)
        {
            generador.configurarGenerador(ruta, tipoImpresion);

            if (formatoMovimiento != null)
            {
                generador.generarFormato(formatoMovimiento, esReimpresionVale);
            }
            else
            {

                generador.generarFormatoReimpresion(formatoBanamex);

            }
        }

        private void generarFormatoAnticipo(String ruta, Anticipo anti, bool esReimpresionVale = false)
        {
            generador.configurarGenerador(ruta, tipoImpresion);
            generador.generarFormatoAnticipo(formatoMovimiento, anti, esReimpresionVale);

        }

        private void obtenerModulo(EsquemaMovimientosAlmacen movimiento)
        {
            switch (movimiento)
            {
                case EsquemaMovimientosAlmacen.Compra:
                    modulo = EsquemaModulos.compras;
                    break;

                case EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada:
                    modulo = EsquemaModulos.transfernciaSuccursalEntrada;
                    break;

                case EsquemaMovimientosAlmacen.AjusteInventarioEntrada:
                case EsquemaMovimientosAlmacen.AjusteInventarioSalida:
                case EsquemaMovimientosAlmacen.AjusteInventario:
                case EsquemaMovimientosAlmacen.Caducado:
                    modulo = EsquemaModulos.ajusteInventario;
                    break;

                case EsquemaMovimientosAlmacen.DevolucionProveedor:
                    modulo = EsquemaModulos.devolucionProveedor;
                    break;

                case EsquemaMovimientosAlmacen.AuditoriaSalida:
                    modulo = EsquemaModulos.consumoInterno;
                    break;

                case EsquemaMovimientosAlmacen.TransferenciaSucursalSalida:
                    modulo = EsquemaModulos.transferenciaSucursalSalida;
                    break;

                case EsquemaMovimientosAlmacen.ConsumoInterno:
                    modulo = EsquemaModulos.consumoInterno;
                    break;

                case EsquemaMovimientosAlmacen.TransferenciaAlmacenes:
                case EsquemaMovimientosAlmacen.TransferenciaAlmacenEntrada:
                case EsquemaMovimientosAlmacen.TransferenciaAlmacenSalida:
                    modulo = EsquemaModulos.transferenciaAlmacen;
                    break;

                case EsquemaMovimientosAlmacen.AuditoriaEntrada:
                    modulo = EsquemaModulos.transferenciaA;
                    break;

                case EsquemaMovimientosAlmacen.ReversaConsumoMerma:
                    modulo = EsquemaModulos.transferenciaA;
                    break;

                case EsquemaMovimientosAlmacen.Venta:
                    modulo = EsquemaModulos.venta;
                    break;

                case EsquemaMovimientosAlmacen.DevolucionCliente:
                    modulo = EsquemaModulos.devolucionCliente;
                    break;

                case EsquemaMovimientosAlmacen.Merma:
                    modulo = EsquemaModulos.ajusteInventario;
                    break;

            }
        }




        /*private void enviarBitacoraImpresion(String referencia, int idUsuario, int idModulo)
        {
            Result<BitacoraImpresion> consulta = iBitacora.consultaPorReferencia(referencia);
            Result<int> result                 = null;
            BitacoraImpresion bitacora         = null;

            if (consulta.isSuccess())
            {
                bitacora = consulta.getResult();
                bitacora.incrementarContador();
                result = iBitacora.actualizar(bitacora);
            }
            else
            {
                bitacora = new BitacoraImpresion(idUsuario,idModulo,referencia);
                result = iBitacora.guardar(bitacora);
            }

            if(!result.isSuccess())
            {
                Console.WriteLine("Error al salvar bitacora: " + result.getError()._message);
            }
        }*/
    }
}