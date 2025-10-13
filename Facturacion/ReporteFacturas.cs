using System;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Threading;
using System.Runtime.InteropServices;
using Profact.TimbraCFDI33;
using System.IO;

namespace Facturacion
{
    public partial class ReporteFacturas : Form
    {
        private DatosFacturacion.Emisor emisor = new DatosFacturacion.Emisor();   
        private GenerarFacturaPDF.GenerarFacturaPDF genPDF = new GenerarFacturaPDF.GenerarFacturaPDF();

        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        const int MOD_CONTROL = 0x0002;
        const int WM_HOTKEY   = 0x0312;

        public ReporteFacturas()
        {
            InitializeComponent();
            GetEmisor();

            dtpFi.Value = DateTime.Now;
            dtpFf.Value = DateTime.Now;

            dgResultado.CellClick      += view_pdf;
            dgResultado.CellClick      += view_xml;
            dgResultado.CellClick      += impresion_termica;
            dgResultado.CellClick      += enviar_correo;
            dgResultado.CellClick      += cancelar_cfdi;
            dgResultado.CellClick      += nota_cfdi;
            dgResultado.CellClick      += sustituir_cfdi;
            dgResultado.CellFormatting += pdf_CellFormatting;
            dgResultado.CellFormatting += xml_CellFormatting;
            dgResultado.CellFormatting += impresion_CellFormatting;
            dgResultado.CellFormatting += correo_CellFormatting;
            dgResultado.CellFormatting += cancelar_CellFormatting;
            dgResultado.CellFormatting += nota_CellFormatting;
            dgResultado.CellFormatting += sustituir_CellFormatting;
        }

        private void nota_cfdi(object sender, DataGridViewCellEventArgs e)
        {
            //if (e.ColumnIndex == dgResultado.Columns["nota_column"].Index)
            //{
            //    if (dgResultado.Rows[e.RowIndex].Cells[12].Value.ToString().Trim() == "Cancelado")
            //    {
            //        MessageBox.Show("Factura ya cancelada", "Opción No Válida", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        return;
            //    }
            //    else
            //    {
            //        string clave = dgResultado.Rows[e.RowIndex].Cells[0].Value.ToString();
            //        string tipo  = dgResultado.Rows[e.RowIndex].Cells[9].Value.ToString().Substring(0, 4);
            //        string rfc   = dgResultado.Rows[e.RowIndex].Cells[5].Value.ToString().Trim();
            //        string rz    = dgResultado.Rows[e.RowIndex].Cells[6].Value.ToString().Trim();
            //        string cor   = dgResultado.Rows[e.RowIndex].Cells[7].Value.ToString().Trim();
            //        string uuid  = dgResultado.Rows[e.RowIndex].Cells[8].Value.ToString().Trim();
            //        string folio = dgResultado.Rows[e.RowIndex].Cells[9].Value.ToString().Trim();

            //        if (tipo == "CONS")
            //        {
            //            NotaGlobal ng    = new NotaGlobal();
            //            ng.txtRFC.Text   = rfc;
            //            ng.txtRZ.Text    = rz;
            //            ng.txtCor.Text   = cor;
            //            ng.txtUUID.Text  = uuid;
            //            ng.StartPosition = FormStartPosition.CenterScreen;
            //            ng.ShowDialog();
            //        }
            //        else
            //        {
            //            if (BuscarFactEnNota(clave))
            //            {
            //                MessageBox.Show("La factura ya tiene nota de crédito", "Opción No Válida", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //            }
            //            else
            //            {
            //                NotaVenta nv     = new NotaVenta(folio);
            //                nv.txtRFC.Text   = rfc;
            //                nv.txtRZ.Text    = rz;
            //                nv.txtCor.Text   = cor;
            //                nv.txtUUID.Text  = uuid;
            //                nv.StartPosition = FormStartPosition.CenterScreen;
            //                nv.ShowDialog();
            //            }
            //        }
            //    }
            //}

            if (e.ColumnIndex == dgResultado.Columns["nota_column"].Index)
            {
                MessageBox.Show("Función no soportada actualmente", "Opción No Válida", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void sustituir_cfdi(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgResultado.Columns["sustituir_column"].Index)
            {
                if (dgResultado.Rows[e.RowIndex].Cells[12].Value.ToString().Trim() == "Cancelado")
                {
                    MessageBox.Show("Factura ya cancelada", "Opción No Válida", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    //string clave = dgResultado.Rows[e.RowIndex].Cells[0].Value.ToString();
                    //string tipo = dgResultado.Rows[e.RowIndex].Cells[9].Value.ToString().Substring(0, 4);
                    //string rfc = dgResultado.Rows[e.RowIndex].Cells[5].Value.ToString().Trim();
                    //string rz = dgResultado.Rows[e.RowIndex].Cells[6].Value.ToString().Trim();
                    //string cor = dgResultado.Rows[e.RowIndex].Cells[7].Value.ToString().Trim();
                    string uuid = dgResultado.Rows[e.RowIndex].Cells[8].Value.ToString().Trim();
                    string folio = dgResultado.Rows[e.RowIndex].Cells[9].Value.ToString().Trim();

                   
                        

                        SustituirFactura sustituir = new SustituirFactura(uuid);
                           
                            sustituir.StartPosition = FormStartPosition.CenterScreen;
                            sustituir.ShowDialog();
                        
                    
                }
            }


            //if (e.ColumnIndex == dgResultado.Columns["sustituir_column"].Index)
            //{
            //    MessageBox.Show("Función no soportada actualmente", "Opción No Válida", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
        }

        private void GetEmisor()
        {
            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "SELECT rfc,razon_social,regimen,usuario,contrasena,ruta_file_cer,ruta_file_key,ruta_guardado," +
                             "password_key FROM configuracion_facturacion WHERE id_configuracion_facturacion = 1;";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    emisor.Rfc           = dr[0].ToString();
                    emisor.Nombre        = dr[1].ToString();
                    emisor.RegimenFiscal = dr[2].ToString();
                    emisor.Credencial    = dr[3].ToString();
                    emisor.Contrasena    = dr[4].ToString();
                    emisor.RutaCer       = dr[5].ToString();
                    emisor.RutaKey       = dr[6].ToString();
                    emisor.RutaGuardado  = dr[7].ToString();
                    emisor.PwdKey        = dr[8].ToString();
                }

                bd.Cerrar();
            }
            catch (Exception)
            {
                MessageBox.Show("No se cargo los datos del emisor", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void nota_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 18)
            {
                System.Drawing.Image someImage = new Bitmap(Properties.Resources.nota);
                e.Value = someImage;
            }

            if (e.RowIndex < 0)
            {
                return;
            }
        }

        private static void sustituir_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 19)
            {
                System.Drawing.Image someImage = new Bitmap(Properties.Resources.nota);
                e.Value = someImage;
            }

            if (e.RowIndex < 0)
            {
                return;
            }
        }

        private static void cancelar_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 17)
            {
                System.Drawing.Image someImage = new Bitmap(Properties.Resources.cancelar);
                e.Value = someImage;
            }

            if (e.RowIndex < 0)
            {
                return;
            }
        }

        private static void correo_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 16)
            {
                System.Drawing.Image someImage = new Bitmap(Properties.Resources.email);
                e.Value = someImage;
            }

            if (e.RowIndex < 0)
            {
                return;
            }
        }

        private static void impresion_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 15)
            {
                System.Drawing.Image someImage = new Bitmap(Properties.Resources.impresion);
                e.Value = someImage;
            }

            if (e.RowIndex < 0)
            {
                return;
            }
        }

        private static void xml_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 14)
            {
                System.Drawing.Image someImage = new Bitmap(Properties.Resources.xml);
                e.Value = someImage;
            }

            if (e.RowIndex < 0)
            {
                return;
            }
        }

        private static void pdf_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 13)
            {
                System.Drawing.Image someImage = new Bitmap(Properties.Resources.pdf);
                e.Value = someImage;
            }

            if (e.RowIndex < 0)
            {
                return;
            }
        }

        private Boolean guardar_cancelar_cfdi(string id_facturacion, string comment)
        {
            string val = "";
            bool res   = false;

            Conexion.SqlServer bd = new Conexion.SqlServer();

            try
            {
                bd.Conectar();

                SqlParameter[] param =
                {
                    new SqlParameter("@id_facturacion", id_facturacion),
                    new SqlParameter("@comment", comment)
                };

                SqlDataReader dr = bd.consulta_sp("spActualizarCancelacionFactura", param);

                while (dr.Read())
                {
                    val = dr[0].ToString();
                }

                dr.Close();
                bd.Cerrar();

                if ( val == "1" )
                {
                    res = true;
                }

                return res;
            }
            catch (Exception)
            {
                bd.Cerrar();
                return res;
            }
        }

        private Boolean BuscarFactEnNota(string idfact)
        {
            int count = 0;
            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "SELECT COUNT(*) FROM nota_credito nc INNER JOIN nota_credito_detalle ncd " +
                             "ON nc.id_nota = ncd.id_nota WHERE estado = 1 AND id_facturacion = " + idfact + ";";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    count = Convert.ToInt32(dr[0].ToString());
                }

                bd.Cerrar();

                if (count > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        private void cancelar_cfdi(object sender, DataGridViewCellEventArgs e)
        {
            //if (e.ColumnIndex == dgResultado.Columns["cancelar_column"].Index)
            //{
            //    if (dgResultado.Rows[e.RowIndex].Cells[12].Value.ToString().Trim() == "Cancelado")
            //    {
            //        MessageBox.Show("Factura ya cancelada", "Opción No Válida", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        return;
            //    }

            //    string clave = dgResultado.Rows[e.RowIndex].Cells[0].Value.ToString();

            //    if (BuscarFactEnNota(clave))
            //    {
            //        MessageBox.Show("La factura tiene nota de crédito y no puede ser cancelada", "Opción No Válida", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        return;
            //    }

            //    string yyN  = DateTime.Now.ToString("yyyy");
            //    string mmN  = DateTime.Now.ToString("MM");
            //    string[] dt = dgResultado.Rows[e.RowIndex].Cells[3].Value.ToString().Split(new Char[] { ' ' });
            //    string[] fe = dt[0].Split(new Char[] { '/' });
            //    string yyF  = fe[2];
            //    string mmF  = fe[1];

            //    if (yyN != yyF && mmN != mmF)
            //    {
            //        MessageBox.Show("La factura ya no esta dentro del período de cancelación", "Opción No Válida", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        return;
            //    }

            //    string rfcEmisor = "AAA010101AAA";
            //    char[] eliminar  = { '$', ',', ' ' };
            //    string cadena    = dgResultado.Rows[e.RowIndex].Cells[11].Value.ToString();
            //    string valor     = cadena.TrimStart(eliminar);
            //    decimal numero   =  Convert.ToDecimal(valor);
            //    Loader loader    = new Loader();
            //    Thread lda       = new Thread(loader.Abrir);
            //    Thread ldc       = new Thread(loader.Cerrar);

            //    try
            //    {
            //        DialogResult opt;

            //        if (numero > 5000)
            //        {
            //            opt = MessageBox.Show("El monto es mayor a $5,000.00 por lo que tiene que esperar a que el cliente acepté la cancelación en su buzon tributario, pero se cancelara en el sistema, ¿Quiere cancerlar el CFDI con clave " + clave + "?", "Cancelar CFDI", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            //        }
            //        else
            //        {
            //            opt = MessageBox.Show("¿Quiere cancerlar el CFDI con clave " + clave + "?", "Cancelar CFDI", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            //        }

            //        if ( opt == DialogResult.Yes)
            //        {
            //            string coment = Microsoft.VisualBasic.Interaction.InputBox("¿Cuál es el motivo de cancelación?", "Cancelación De Factura");

            //            if (coment.Length == 0)
            //            {
            //                return;
            //            }

            //            if (lda.ThreadState == ThreadState.Unstarted)
            //            {
            //                lda.Start();
            //            }

            //            //Obtenemos la configuracion de la facturacion
            //            Configuracion config = new Configuracion();

            //            // Inicializamos el conector el parámetro indica el ambiente en el que se utilizará
            //            //False = Ambiente de pruebas
            //            //True  = Ambiente de producción
            //            Conector conector = new Conector(config.Conector());

            //            //Establecemos las credenciales para el permiso de conexión
            //            //Ambiente de pruebas    = mvpNUXmQfK8=
            //            //Ambiente de producción = /ysgiRYdb+0frpFenNSbVw==
            //            conector.EstableceCredenciales(config.Credencial());

            //            //Folio Fiscal - UUID
            //            string folioFiscal = dgResultado.Rows[e.RowIndex].Cells[8].Value.ToString().Trim();

            //            //Rfc Emisor si es productivo
            //            if (config.Conector())
            //            {
            //                rfcEmisor = emisor.Rfc;
            //            }

            //            //Verificamos si la cancelacion requiere acuse
            //            if (config.requiereAcuse())
            //            {
            //                //Si requiere acuse cancelamos para obtener el xml del sat
            //                Profact.TimbraCFDI.ResultadoCancelacionAck resultadoCancelacion;
            //                resultadoCancelacion = conector.CancelaCFDIAck(rfcEmisor, folioFiscal);

            //                //Verificamos el resultado
            //                if (resultadoCancelacion.Exitoso)
            //                {
            //                    //Variables para guardado
            //                    string error = "";
            //                    string ruta  = "C:\\Sinfonia\\Facturas\\Cancelaciones\\";
            //                    string xml   = ruta + folioFiscal + ".xml";
            //                    string cor   = config.Correo(dgResultado.Rows[e.RowIndex].Cells[7].Value.ToString().Trim());
            //                    int longCor  = cor.Length;

            //                    //Guardamos xml de cancelacion si requiere acuse
            //                    if (!resultadoCancelacion.GuardaXml(ruta, folioFiscal))
            //                    {
            //                        error = ", pero ocurrio un error al guardar el xml";
            //                    }

            //                    //Guardamos en bd los datos de cancelacion
            //                    if (!guardar_cancelar_cfdi(clave, coment))
            //                    {
            //                        error = ", pero no se actualizo en la base de datos";
            //                    }

            //                    //Enviamos el correo con los resultados
            //                    if (longCor > 0)
            //                    {
            //                        Correo correo = new Correo(xml, xml, cor);
            //                        Thread envio  = new Thread(correo.enviarAcuse);

            //                        envio.Start();
            //                        envio.Join();

            //                        if (correo.Error() != null)
            //                        {
            //                            error = ", pero no se envío el correo";
            //                        }
            //                    }

            //                    if (ldc.ThreadState == ThreadState.Unstarted)
            //                    {
            //                        ldc.Start();
            //                    }

            //                    Buscar();

            //                    if (error == "")
            //                    {
            //                        MessageBox.Show("Cancelación exitosa " + resultadoCancelacion.Descripcion, "Confirmacion De Datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //                    }
            //                    else
            //                    {
            //                        MessageBox.Show("Cancelación exitosa " + resultadoCancelacion.Descripcion + error, "Confirmacion De Datos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            //                    }
            //                }
            //                else
            //                {
            //                    if (ldc.ThreadState == ThreadState.Unstarted)
            //                    {
            //                        ldc.Start();
            //                    }

            //                    MessageBox.Show(resultadoCancelacion.Descripcion, "Error De PAC", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //                }
            //            }
            //            else
            //            {
            //                //No requiere acuse y solo cancelamos
            //                Profact.TimbraCFDI.ResultadoCancelacion resultadoCancelacion;
            //                resultadoCancelacion = conector.CancelaCFDI(rfcEmisor, folioFiscal);

            //                //Verificamos el resultado
            //                if (resultadoCancelacion.Exitoso)
            //                {
            //                    //Variables para guardado
            //                    string error = "";

            //                    //Guardamos en bd los datos de cancelacion
            //                    if (!guardar_cancelar_cfdi(clave, coment))
            //                    {
            //                        error = ", pero no se actualizo en la base de datos";
            //                    }

            //                    if (ldc.ThreadState == ThreadState.Unstarted)
            //                    {
            //                        ldc.Start();
            //                    }

            //                    Buscar();

            //                    if (error == "")
            //                    {
            //                        MessageBox.Show("Cancelación exitosa " + resultadoCancelacion.Descripcion, "Confirmacion De Datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //                    }
            //                    else
            //                    {
            //                        MessageBox.Show("Cancelación exitosa " + resultadoCancelacion.Descripcion + error, "Confirmacion De Datos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            //                    }
            //                }
            //                else
            //                {
            //                    if (ldc.ThreadState == ThreadState.Unstarted)
            //                    {
            //                        ldc.Start();
            //                    }

            //                    MessageBox.Show(resultadoCancelacion.Descripcion, "Error De PAC", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //                }
            //            }
            //        }
            //    }
            //    catch (Exception)
            //    {
            //        if (ldc.ThreadState == ThreadState.Unstarted)
            //        {
            //            ldc.Start();
            //        }

            //        MessageBox.Show("Error para cancelación", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    }
            //}

            if (e.ColumnIndex == dgResultado.Columns["cancelar_column"].Index)
            {
                MessageBox.Show("Función no soportada actualmente", "Opción No Válida", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void enviar_correo(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgResultado.Columns["correo_column"].Index)
            {
                if (dgResultado.Rows[e.RowIndex].Cells[12].Value.ToString().Trim() == "Cancelado")
                {
                    MessageBox.Show("Factura ya cancelada", "Opción No Válida", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                try
                {
                    string pdf = dgResultado.Rows[e.RowIndex].Cells[1].Value.ToString();
                    string xml = dgResultado.Rows[e.RowIndex].Cells[2].Value.ToString();
                    string cor = dgResultado.Rows[e.RowIndex].Cells[7].Value.ToString().Trim();
                    int length = cor.Length;

                    if (length > 0)
                    {
                        Configuracion config = new Configuracion();
                        Loader loader        = new Loader();
                        Thread lda           = new Thread(loader.Abrir);
                        Thread ldc           = new Thread(loader.Cerrar);
                        Correo correo        = new Correo(pdf, xml, config.Correo(cor));
                        Thread envio         = new Thread(correo.enviar);

                        if (lda.ThreadState == ThreadState.Unstarted)
                        {
                            lda.Start();
                        }

                        envio.Start();
                        envio.Join();

                        if (correo.Error() != null)
                        {
                            if (ldc.ThreadState == ThreadState.Unstarted)
                            {
                                ldc.Start();
                            }

                            MessageBox.Show(correo.Error().Message,"Error De Envío", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            if (ldc.ThreadState == ThreadState.Unstarted)
                            {
                                ldc.Start();
                            }

                            MessageBox.Show("Se envío correctamente", "Confirmacion De Datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    else
                    {
                        MessageBox.Show("El cliente no tiene un correo registrado", "Error De Datos",MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Valor no válido para envío", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void view_pdf(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgResultado.Columns["pdf_column"].Index)
            {
                try
                {
                    string ruta                     = dgResultado.Rows[e.RowIndex].Cells[1].Value.ToString();
                    if (File.Exists(ruta))
                    {
                        System.Diagnostics.Process proc = new System.Diagnostics.Process();
                        proc.StartInfo.FileName = ruta;

                        proc.Start();
                        proc.Close();

                    }
                    else
                    {
                        if (generarNuevoPDF(e.RowIndex, ruta))
                        {
                            view_pdf(this, e);
                        }
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Error al abrir el archivo PDF", "Error De Archivo", MessageBoxButtons.OK,MessageBoxIcon.Error);
                }
            }
        }

        private bool generarNuevoPDF(int rowIndex,string pdf)
        {

            bool resultado = false;
            try
            {
                string xml = pdf.Replace(".pdf", ".xml");
                string qr = pdf.Replace(".pdf", ".jpg");
                string Folio = dgResultado.Rows[rowIndex].Cells[9].Value.ToString();
                string formaPago = dgResultado.Rows[rowIndex].Cells[10].Value.ToString();

                //Consulta regresa forma de pago dependiendo el folio de la venta
                string metodoPago = String.Empty;

                Conexion.SqlServer bd = new Conexion.SqlServer() ;


                string sql = "select fp.descripcion from forma_pago fp inner join movimiento_caja mc on fp.id_forma_pago=mc.id_forma_pago " +
                    "where folio_venta = '" + Folio + "';";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    metodoPago = dr[0].ToString();
                }

                bd.Cerrar();

                //if(!genPDF.GenerarPDF(pdf, xml, qr, formaPago, metodoPago, "factura",""))
                //{
                //    return false;
                //}

                if (!genPDF.GenerarPDFiText(pdf, xml, qr, formaPago, metodoPago, "factura", ""))
                {
                    return false;
                }

            }
            catch(Exception e)
            {
                return false;
            }

            return true;
        }

        private void view_xml(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgResultado.Columns["xml_column"].Index)
            {
                try
                {
                    string ruta                     = dgResultado.Rows[e.RowIndex].Cells[2].Value.ToString();
                    System.Diagnostics.Process proc = new System.Diagnostics.Process();
                    proc.StartInfo.FileName         = ruta;

                    proc.Start();
                    proc.Close();
                }
                catch (Exception)
                {
                    MessageBox.Show("Error al abrir el archivo XML", "Error De Archivo", MessageBoxButtons.OK,MessageBoxIcon.Error);
                }
            }
        }

        private void impresion_termica(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgResultado.Columns["impresion_column"].Index)
            {
                try
                {
                    iTextSharp.text.Font font = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 9, iTextSharp.text.Font.NORMAL);
                    string print   = "";
                    string xml     = dgResultado.Rows[e.RowIndex].Cells[2].Value.ToString();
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

                    Document document             = new Document(PageSize.LETTER, 1, 1, 1, 1);
                    PlantillaFacturaTermica venta = new PlantillaFacturaTermica(xml, font);
                    PdfWriter writer              = null;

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

                    PrintDialog pd      = new PrintDialog();
                    DialogResult result = pd.ShowDialog();
                  


                    if (result == DialogResult.OK)
                    {
                        print = pd.PrinterSettings.PrinterName;

                        var printerSettings = new System.Drawing.Printing.PrinterSettings
                        {
                            PrinterName = print,
                            Copies = 1,
                        };

                        var pageSettings = new System.Drawing.Printing.PageSettings(printerSettings)
                        {
                            Margins   = new System.Drawing.Printing.Margins(0, 0, 0, 0),
                            PaperSize = new System.Drawing.Printing.PaperSize("Letter", 850, 1100),
                        };

                        using (var docume = PdfiumViewer.PdfDocument.Load(doc))
                        {
                            using (var printDocument = docume.CreatePrintDocument())
                            {
                                printDocument.PrinterSettings     = printerSettings;
                                printDocument.DefaultPageSettings = pageSettings;
                                printDocument.PrintController     = new System.Drawing.Printing.StandardPrintController();
                                printDocument.Print();
                            }
                        }
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Error en impresión térmica", "Error De Proceso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void facturacionTimbrada_Load(object sender, EventArgs e)
        {
            RegisterHotKey(this.Handle, 0, MOD_CONTROL, (int)Keys.B);
            var bmp   = new Bitmap(Facturacion.Properties.Resources.sinfonia);
            this.Icon = Icon.FromHandle(bmp.GetHicon());
        }

        private void cmdBuscar_Click(object sender, EventArgs e)
        {
            Buscar();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter)
            {
                Buscar();
                return true;
            }
            
            if (keyData == Keys.Escape)
            {
                this.Close();
                return true;
            }
            
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            UnregisterHotKey(this.Handle, 0);
        }

        private void picBuscar_Click(object sender, EventArgs e)
        {
            BuscarCliente bc = new BuscarCliente("buscador");
            bc.StartPosition = FormStartPosition.CenterScreen;
            bc.ShowDialog();
        }
        
        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_HOTKEY && (int) m.WParam == 0)
            {
                BuscarCliente bc = new BuscarCliente("buscador");
                bc.StartPosition = FormStartPosition.CenterScreen;
                bc.ShowDialog();
            }

            base.WndProc(ref m);
        }

        private void Buscar()
        {
            Loader loader = new Loader();
            Thread lda    = new Thread(loader.Abrir);
            Thread ldc    = new Thread(loader.Cerrar);

            try
            {
                dgResultado.Rows.Clear();
                dgResultado.Columns.Clear();

                lda.Start();

                DateTime dfi = dtpFi.Value;
                DateTime dff = dtpFf.Value;
                string fi    = dfi.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture);
                string ff    = dff.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture);
                string rfc   = txtRFC.Text;
                string str   = "";

                if (chkRFC.Checked)
                {
                    if (txtRFC.Text.Length > 0)
                    {
                        str = "AND rfc='" + rfc + "'";
                    }
                    else
                    {
                        ldc.Start();
                        MessageBox.Show("Escriba un RFC", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                else
                {
                    if (txtRFC.Text.Length > 0)
                    {
                        str = "AND CONVERT(DATE, fecha_generado) BETWEEN '" + fi + "' AND '" + ff + "' AND rfc='" + rfc + "'";
                    }
                    else
                    {
                        str = "AND CONVERT(DATE, fecha_generado) BETWEEN '" + fi + "' AND '" + ff + "'";
                    }
                }
                
                dgResultado.Columns.Add("clave", "Clave");
                dgResultado.Columns.Add("pdf", "PDF");
                dgResultado.Columns.Add("xml", "XML");
                dgResultado.Columns.Add("fecha", "Fecha");
                dgResultado.Columns.Add("genero", "Genero");
                dgResultado.Columns.Add("rfc", "RFC");
                dgResultado.Columns.Add("razon_social", "Razón Social");
                dgResultado.Columns.Add("correo", "Correo");
                dgResultado.Columns.Add("uuid", "UUID");
                dgResultado.Columns.Add("documento", "Documento");
                dgResultado.Columns.Add("uso_cfdi", "Uso CFDI");
                dgResultado.Columns.Add("total", "Total");
                dgResultado.Columns.Add("estado", "Estado");

                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "SELECT f.id_facturacion,ISNULL(dbo.fnObtenerErrorConsolidacion(f.id_facturacion),ISNULL((CASE WHEN(con.id_consolidacion IS NOT NULL)THEN " +
                             "(SELECT folio FROM consolidacion WHERE id_consolidacion = con.id_consolidacion) " +
                             "WHEN(con.id_consolidacion IS NULL) THEN(STUFF((SELECT ',' + folio FROM movimiento_almacen " +
                             "WHERE id_facturacion = f.id_facturacion FOR XML PATH('')), 1, 1, '')) END),error)) AS documento," +
                             "CONVERT(NVARCHAR, fecha_generado, 103) AS fecha, FORMAT(CONVERT(DATETIME, fecha_generado), 'hh:mm tt') AS hora," +
                             "usuario.clave,folio_fiscal,CONCAT('C:\\Sinfonia\\Facturas\\',folio_fiscal,'.pdf') AS ruta_pdf," +
                             "CONCAT('C:\\Sinfonia\\Facturas\\',folio_fiscal,'.xml') AS ruta_xml,subtotal,iva,ieps,descuento,total,clave_sat,descripcion," +
                             "cliente.id_cliente,rfc, razon_social, email, ISNULL(CONVERT(NVARCHAR(50),fecha_cancelado,103),'x') AS 'cancelado' " +
                             "FROM facturacion f LEFT JOIN consolidacion con ON con.id_facturacion = f.id_facturacion, uso_cfdi, cliente, " +
                             "datos_facturacion, usuario WHERE f.id_cliente = cliente.id_cliente AND f.id_uso_cfdi = uso_cfdi.id_uso_cfdi AND " +
                             "cliente.id_datos_facturacion = datos_facturacion.id_datos_facturacion AND f.id_usuario = usuario.id_usuario AND " +
                             "folio_fiscal IS NOT NULL " + str + " ORDER BY fecha_generado DESC";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    string est = "Cancelado";

                    if (dr[19].ToString() == "x")
                    {
                        est = "Vigente";
                    }

                    int rowId =  dgResultado.Rows.Add(
                        dr[0].ToString(),
                        dr[6].ToString(),
                        dr[7].ToString(),
                        dr[2] + " " + dr[3],
                        dr[4].ToString(),
                        dr[16].ToString(),
                        dr[17].ToString(),
                        dr[18].ToString(),
                        dr[5].ToString(),
                        dr[1].ToString(),
                        dr[14].ToString(),
                        string.Format("{0:C2}", dr[12]),
                        est
                    );

                    if(est == "Cancelado")
                    {
                        dgResultado.Rows[rowId].DefaultCellStyle.BackColor = Color.Red;
                        dgResultado.Rows[rowId].DefaultCellStyle.ForeColor = Color.White;
                    }
                    else
                    {
                        dgResultado.Rows[rowId].Cells[12].Style.ForeColor = Color.Green;
                    }
                }

                dgResultado.Columns[1].Visible  = false;
                dgResultado.Columns[2].Visible  = false;
                dgResultado.Columns[12].Visible = false;

                DataGridViewImageColumn pdfButtonColumn = new DataGridViewImageColumn()
                {
                    Name        = "pdf_column",
                    HeaderText  = "Visualizar PDF",
                    ImageLayout = DataGridViewImageCellLayout.Normal
                };
                dgResultado.Columns.Add(pdfButtonColumn);

                DataGridViewImageColumn xmlButtonColumn = new DataGridViewImageColumn()
                {
                    Name        = "xml_column",
                    HeaderText  = "Visualizar XML",
                    ImageLayout = DataGridViewImageCellLayout.Normal
                };
                dgResultado.Columns.Add(xmlButtonColumn);

                DataGridViewImageColumn impresionButtonColumn = new DataGridViewImageColumn()
                {
                    Name        = "impresion_column",
                    HeaderText  = "Impresión Térmica",
                    ImageLayout = DataGridViewImageCellLayout.Normal
                };
                dgResultado.Columns.Add(impresionButtonColumn);

                DataGridViewImageColumn correoButtonColumn = new DataGridViewImageColumn()
                {
                    Name        = "correo_column",
                    HeaderText  = "Enviar Por Correo",
                    ImageLayout = DataGridViewImageCellLayout.Normal
                };

                dgResultado.Columns.Add(correoButtonColumn);

                DataGridViewImageColumn cancelButtonColumn = new DataGridViewImageColumn()
                {
                    Name        = "cancelar_column",
                    HeaderText  = "Cancelar CFDI",
                    ImageLayout = DataGridViewImageCellLayout.Normal
                };
                dgResultado.Columns.Add(cancelButtonColumn);

                DataGridViewImageColumn notaButtonColumn = new DataGridViewImageColumn()
                {
                    Name        = "nota_column",
                    HeaderText  = "Nota De Crédito",
                    ImageLayout = DataGridViewImageCellLayout.Normal
                };
                dgResultado.Columns.Add(notaButtonColumn);

                DataGridViewImageColumn SustitucionButtonColumn = new DataGridViewImageColumn()
                {
                    Name = "sustituir_column",
                    HeaderText = "Sustituir CFDI",
                    ImageLayout = DataGridViewImageCellLayout.Normal
                };
                dgResultado.Columns.Add(SustitucionButtonColumn);

                bd.Cerrar();
                ldc.Start();
            }
            catch (Exception)
            {
                ldc.Start();
                MessageBox.Show("No se pudo generar la consulta o tabla", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmdLimpiar_Click(object sender, EventArgs e)
        {
            dtpFi.Value    = DateTime.Now;
            dtpFf.Value    = DateTime.Now;
            chkRFC.Checked = false;

            txtRFC.Clear();
            txtRFC.Focus();

            dgResultado.Rows.Clear();
            dgResultado.Columns.Clear();
        }
    }
}