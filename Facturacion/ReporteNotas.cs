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
    public partial class ReporteNotas : Form
    {
        private DatosFacturacion.Emisor emisor = new DatosFacturacion.Emisor();
        private GenerarFacturaPDF.GenerarFacturaPDF genPDF = new GenerarFacturaPDF.GenerarFacturaPDF();


        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        const int MOD_CONTROL = 0x0002;
        const int WM_HOTKEY   = 0x0312;

        public ReporteNotas()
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
            dgResultado.CellFormatting += pdf_CellFormatting;
            dgResultado.CellFormatting += xml_CellFormatting;
            dgResultado.CellFormatting += impresion_CellFormatting;
            dgResultado.CellFormatting += correo_CellFormatting;
            dgResultado.CellFormatting += cancelar_CellFormatting;
        }

        private void cancelar_cfdi(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgResultado.Columns["cancelar_column"].Index)
            {
                if (dgResultado.Rows[e.RowIndex].Cells[13].Value.ToString().Trim() == "Cancelado")
                {
                    MessageBox.Show("Nota de crédito ya cancelada", "Opción No Válida", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string yyN  = DateTime.Now.ToString("yyyy");
                string mmN  = DateTime.Now.ToString("MM");
                string[] dt = dgResultado.Rows[e.RowIndex].Cells[1].Value.ToString().Split(new Char[] { ' ' });
                string[] fe = dt[0].Split(new Char[] { '/' });
                string yyF  = fe[2];
                string mmF  = fe[1];

                if (yyN != yyF && mmN != mmF)
                {
                    MessageBox.Show("La nota de crédito ya no esta dentro del período de cancelación", "Opción No Válida", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string rfcEmisor = "AAA010101AAA";
                string clave     = dgResultado.Rows[e.RowIndex].Cells[0].Value.ToString();
                char[] eliminar  = { '$', ',', ' ' };
                string cadena    = dgResultado.Rows[e.RowIndex].Cells[10].Value.ToString();
                string valor     = cadena.TrimStart(eliminar);
                decimal numero   = Convert.ToDecimal(valor);
                Loader loader    = new Loader();
                Thread lda       = new Thread(loader.Abrir);
                Thread ldc       = new Thread(loader.Cerrar);

                try
                {
                    DialogResult opt;

                    if (numero > 5000)
                    {
                        opt = MessageBox.Show("El monto es mayor a $5,000.00 por lo que tiene que esperar a que el cliente acepté la cancelación en su buzon tributario, pero se cancelara en el sistema, ¿Quiere cancerlar el CFDI con clave " + clave + "?", "Cancelar CFDI", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    }
                    else
                    {
                        opt = MessageBox.Show("¿Quiere cancerlar el CFDI con clave " + clave + "?", "Cancelar CFDI", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    }

                    if (opt == DialogResult.Yes)
                    {
                        string coment = Microsoft.VisualBasic.Interaction.InputBox("¿Cuál es el motivo de cancelación?", "Cancelación De Nota De Crédito");

                        if (coment.Length == 0)
                        {
                            return;
                        }

                        if (lda.ThreadState == ThreadState.Unstarted)
                        {
                            lda.Start();
                        }

                        //Obtenemos la configuracion de la facturacion
                        Configuracion config = new Configuracion();

                        // Inicializamos el conector el parámetro indica el ambiente en el que se utilizará
                        //False = Ambiente de pruebas
                        //True  = Ambiente de producción
                        Conector conector = new Conector(config.Conector());

                        //Establecemos las credenciales para el permiso de conexión
                        //Ambiente de pruebas    = mvpNUXmQfK8=
                        //Ambiente de producción = /ysgiRYdb+0frpFenNSbVw==
                        conector.EstableceCredenciales(config.Credencial());

                        //Folio Fiscal - UUID
                        string folioFiscal = dgResultado.Rows[e.RowIndex].Cells[6].Value.ToString().Trim();

                        //Rfc Emisor si es productivo
                        if (config.Conector())
                        {
                            rfcEmisor = emisor.Rfc;
                        }
                       
                        //Verificamos si la cancelacion requiere acuse
                        if (config.requiereAcuse())
                        {
                            //Si requiere acuse cancelamos para obtener el xml del sat
                            Profact.TimbraCFDI.ResultadoCancelacionAck resultadoCancelacion;
                            resultadoCancelacion = conector.CancelaCFDIAck(rfcEmisor, folioFiscal);

                            //Verificamos el resultado
                            if (resultadoCancelacion.Exitoso)
                            {
                                //Variables para guardado
                                string error = "";
                                string ruta  = "C:\\Sinfonia\\Facturas\\Cancelaciones\\";
                                string xml   = ruta + folioFiscal + ".xml";
                                string cor   = config.Correo(dgResultado.Rows[e.RowIndex].Cells[7].Value.ToString().Trim());
                                int longCor  = cor.Length;

                                //Guardamos xml de cancelacion si requiere acuse
                                if (!resultadoCancelacion.GuardaXml(ruta, folioFiscal))
                                {
                                    error = ", pero ocurrio un error al guardar el xml";
                                }

                                //Guardamos en bd los datos de cancelacion
                                if (!guardar_cancelar_nota(clave, coment))
                                {
                                    error = ", pero no se actualizo en la base de datos";
                                }

                                //Enviamos el correo con los resultados
                                if (longCor > 0)
                                {
                                    Correo correo = new Correo(xml, xml, cor);
                                    Thread envio  = new Thread(correo.enviarAcuse);

                                    envio.Start();
                                    envio.Join();

                                    if (correo.Error() != null)
                                    {
                                        error = ", pero no se envío el correo";
                                    }
                                }

                                if (ldc.ThreadState == ThreadState.Unstarted)
                                {
                                    ldc.Start();
                                }

                                Buscar();

                                if (error == "")
                                {
                                    MessageBox.Show("Cancelación exitosa " + resultadoCancelacion.Descripcion, "Confirmacion De Datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else
                                {
                                    MessageBox.Show("Cancelación exitosa " + resultadoCancelacion.Descripcion + error, "Confirmacion De Datos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                }
                            }
                            else
                            {
                                if (ldc.ThreadState == ThreadState.Unstarted)
                                {
                                    ldc.Start();
                                }

                                MessageBox.Show(resultadoCancelacion.Descripcion, "Error De PAC", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        else
                        {
                            //No requiere acuse y solo cancelamos
                            Profact.TimbraCFDI.ResultadoCancelacion resultadoCancelacion;
                            resultadoCancelacion = conector.CancelaCFDI(rfcEmisor, folioFiscal);

                            //Verificamos el resultado
                            if (resultadoCancelacion.Exitoso)
                            {
                                //Variables para guardado
                                string error = "";

                                //Guardamos en bd los datos de cancelacion
                                if (!guardar_cancelar_nota(clave, coment))
                                {
                                    error = ", pero no se actualizo en la base de datos";
                                }

                                if (ldc.ThreadState == ThreadState.Unstarted)
                                {
                                    ldc.Start();
                                }

                                Buscar();

                                if (error == "")
                                {
                                    MessageBox.Show("Cancelación exitosa " + resultadoCancelacion.Descripcion, "Confirmacion De Datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else
                                {
                                    MessageBox.Show("Cancelación exitosa " + resultadoCancelacion.Descripcion + error, "Confirmacion De Datos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                }
                            }
                            else
                            {
                                if (ldc.ThreadState == ThreadState.Unstarted)
                                {
                                    ldc.Start();
                                }

                                MessageBox.Show(resultadoCancelacion.Descripcion, "Error De PAC", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception)
                {
                    if (ldc.ThreadState == ThreadState.Unstarted)
                    {
                        ldc.Start();
                    }

                    MessageBox.Show("Error para cancelación", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private Boolean guardar_cancelar_nota(string id_nota, string comentario)
        {
            Conexion.SqlServer bd = new Conexion.SqlServer();

            try
            {
                string sql = "UPDATE nota_credito SET estado=0, comentario='" + comentario + "' WHERE id_nota=" + id_nota + ";";

                bd.Conectar();
                bd.Begin();
                bd.Command(sql);
                bd.Transaccion(sql);
                bd.Commit();
                bd.Cerrar();

                return true;
            }
            catch (Exception)
            {
                bd.Rollback();
                bd.Cerrar();

                return false;
            }
        }

        private void enviar_correo(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgResultado.Columns["correo_column"].Index)
            {
                if (dgResultado.Rows[e.RowIndex].Cells[13].Value.ToString().Trim() == "Cancelado")
                {
                    MessageBox.Show("Nota de crédito ya cancelada", "Opción No Válida", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                try
                {
                    string pdf = dgResultado.Rows[e.RowIndex].Cells[11].Value.ToString();
                    string xml = dgResultado.Rows[e.RowIndex].Cells[12].Value.ToString();
                    string cor = dgResultado.Rows[e.RowIndex].Cells[5].Value.ToString().Trim();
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

                            MessageBox.Show(correo.Error().Message, "Error De Envío", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                        MessageBox.Show("El cliente no tiene un correo registrado", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Valor no válido para envío", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    string xml     = dgResultado.Rows[e.RowIndex].Cells[12].Value.ToString();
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
                    PdfWriter writer               = null;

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
                            Copies      = 1,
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
                                printDocument.PrinterSettings = printerSettings;
                                printDocument.DefaultPageSettings = pageSettings;
                                printDocument.PrintController = new System.Drawing.Printing.StandardPrintController();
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

        private void view_pdf(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgResultado.Columns["pdf_column"].Index)
            {
                try
                {
                    //    string ruta                     = dgResultado.Rows[e.RowIndex].Cells[11].Value.ToString();
                    //    System.Diagnostics.Process proc = new System.Diagnostics.Process();
                    //    proc.StartInfo.FileName         = ruta;

                    //    proc.Start();
                    //    proc.Close();
                    //}

                    string ruta = dgResultado.Rows[e.RowIndex].Cells[11].Value.ToString();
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
                    MessageBox.Show("Error al abrir el archivo PDF", "Error De Archivo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool generarNuevoPDF(int rowIndex, string pdf)
        {
            bool resultado = false;
            try
            {
                string xml = pdf.Replace(".pdf", ".xml");
                string qr = pdf.Replace(".pdf", ".jpg");
                string FolioFiscal = dgResultado.Rows[rowIndex].Cells[6].Value.ToString();
                string formaPago = dgResultado.Rows[rowIndex].Cells[9].Value.ToString().Trim();

                //Consulta regresa forma de pago dependiendo el folio de la venta
                string metodoPago = String.Empty;

                Conexion.SqlServer bd = new Conexion.SqlServer();

                 
                string sql = "select forma_pago from nota_credito " +
                    "where folio_fiscal = '" + FolioFiscal + "';";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    metodoPago = dr[0].ToString();
                }

                bd.Cerrar();

                if(genPDF.GenerarPDF(pdf, xml, qr, formaPago, metodoPago, "nota","")) { resultado= true; }
            }
            catch (Exception e)
            {
                return false;
            }

            return resultado;
        }

        private void view_xml(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgResultado.Columns["xml_column"].Index)
            {
                try
                {
                    string ruta                     = dgResultado.Rows[e.RowIndex].Cells[12].Value.ToString();
                    System.Diagnostics.Process proc = new System.Diagnostics.Process();
                    proc.StartInfo.FileName         = ruta;

                    proc.Start();
                    proc.Close();
                }
                catch (Exception)
                {
                    MessageBox.Show("Error al abrir el archivo XML", "Error De Archivo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static void cancelar_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 18)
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
            if (e.ColumnIndex == 17)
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
            if (e.ColumnIndex == 16)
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
            if (e.ColumnIndex == 15)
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
            if (e.ColumnIndex == 14)
            {
                System.Drawing.Image someImage = new Bitmap(Properties.Resources.pdf);
                e.Value = someImage;
            }

            if (e.RowIndex < 0)
            {
                return;
            }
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

        private void ReporteNotas_Load(object sender, EventArgs e)
        {
            RegisterHotKey(this.Handle, 0, MOD_CONTROL, (int)Keys.B);
            var bmp   = new Bitmap(Facturacion.Properties.Resources.sinfonia);
            this.Icon = Icon.FromHandle(bmp.GetHicon());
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

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_HOTKEY && (int)m.WParam == 0)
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
                        str = "WHERE df.rfc='" + rfc + "'";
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
                        str = "WHERE CONVERT(DATE, nc.fecha_generado) BETWEEN '" + fi + "' AND '" + ff + "' AND df.rfc='" + rfc + "'";
                    }
                    else
                    {
                        str = "WHERE CONVERT(DATE, nc.fecha_generado) BETWEEN '" + fi + "' AND '" + ff + "'";
                    }
                }

                dgResultado.Columns.Add("clave", "Clave");
                dgResultado.Columns.Add("fecha", "Fecha");
                dgResultado.Columns.Add("genero", "Genero");
                dgResultado.Columns.Add("rfc", "RFC");
                dgResultado.Columns.Add("razon_social", "Razón Social");
                dgResultado.Columns.Add("correo", "Correo");
                dgResultado.Columns.Add("uuid", "UUID");
                dgResultado.Columns.Add("documento", "Documento Relacionado");
                dgResultado.Columns.Add("uuidRel", "UUID Relacionado");
                dgResultado.Columns.Add("rel_cfdi", "Relación Entre CFDI");
                dgResultado.Columns.Add("total", "Total");
                dgResultado.Columns.Add("pdf", "PDF");
                dgResultado.Columns.Add("xml", "XML");
                dgResultado.Columns.Add("estado", "Estado");

                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "SELECT nc.id_nota AS 'Clave',CONCAT(CONVERT(NVARCHAR, nc.fecha_generado, 103),' ',FORMAT(CONVERT(DATETIME, nc.fecha_generado), 'hh:mm tt')) AS 'Fecha', " +
                             "usr.clave AS 'Genero',df.rfc AS 'RFC',df.razon_social AS 'Razon Social',df.email AS 'Correo',nc.folio_fiscal AS 'UUID',CASE WHEN estado = 1 THEN " +
                             "dbo.fnDocFactura(fac.id_facturacion) ELSE comentario END AS 'Documento Relacionado',fac.folio_fiscal AS 'UUID Relacionado',rcfdi.descripcion AS 'Relacion Entre CFDI', " +
                             "nc.total AS 'Total',CONCAT('C:\\Sinfonia\\Facturas\\', nc.folio_fiscal, '.pdf') AS 'PDF',CONCAT('C:\\Sinfonia\\Facturas\\', nc.folio_fiscal, '.xml') AS 'XML',nc.estado AS 'Estado' " +
                             "FROM nota_credito nc INNER JOIN relacion_cfdi rcfdi ON nc.id_relacion_cfdi = rcfdi.id_relacion_cfdi INNER JOIN usuario usr ON nc.id_usuario = usr.id_usuario " +
                             "INNER JOIN facturacion fac ON nc.id_facturacion = fac.id_facturacion INNER JOIN cliente cnt ON fac.id_cliente = cnt.id_cliente INNER JOIN datos_facturacion df " +
                             "ON cnt.id_datos_facturacion = df.id_datos_facturacion " + str + " ORDER BY nc.fecha_generado DESC; ";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    string est = "Cancelado";

                    if (dr[13].ToString() == "1")
                    {
                        est = "Vigente";
                    }

                    int rowId = dgResultado.Rows.Add(
                        dr[0].ToString(),
                        dr[1].ToString(),
                        dr[2].ToString(),
                        dr[3].ToString(),
                        dr[4].ToString(),
                        dr[5].ToString(),
                        dr[6].ToString(),
                        dr[7].ToString(),
                        dr[8].ToString(),
                        dr[9].ToString(),
                        string.Format("{0:C2}", dr[10]),
                        dr[11].ToString(),
                        dr[12].ToString(),
                        est
                    );

                    if (est == "Cancelado")
                    {
                        dgResultado.Rows[rowId].DefaultCellStyle.BackColor = Color.Red;
                        dgResultado.Rows[rowId].DefaultCellStyle.ForeColor = Color.White;
                    }
                    else
                    {
                        dgResultado.Rows[rowId].Cells[13].Style.ForeColor = Color.Green;
                    }
                }

                dgResultado.Columns[11].Visible = false;
                dgResultado.Columns[12].Visible = false;
                dgResultado.Columns[13].Visible = false;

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

        private void picBuscar_Click(object sender, EventArgs e)
        {
            BuscarCliente bc = new BuscarCliente("nota");
            bc.StartPosition = FormStartPosition.CenterScreen;
            bc.ShowDialog();
        }

        private void cmdBuscar_Click(object sender, EventArgs e)
        {
            Buscar();
        }
    }
}