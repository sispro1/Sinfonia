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
    public partial class ReporteCartaPorte : Form
    {
        private DatosFacturacion.Emisor emisor = new DatosFacturacion.Emisor();   
        private GenerarFacturaPDF.GenerarFacturaPDF genPDF = new GenerarFacturaPDF.GenerarFacturaPDF();

        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        const int MOD_CONTROL = 0x0002;
        const int WM_HOTKEY   = 0x0312;

        public ReporteCartaPorte()
        {
            InitializeComponent();
            dtpFi.Value = DateTime.Now;
            dtpFf.Value = DateTime.Now;
            dgResultado.CellClick      += view_pdf;
            dgResultado.CellClick      += view_xml;
            dgResultado.CellFormatting += pdf_CellFormatting;
            dgResultado.CellFormatting += xml_CellFormatting;

        }

     



        private static void xml_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 17)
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
            if (e.ColumnIndex == 15)
            {
                System.Drawing.Image someImage = new Bitmap(Properties.Resources.pdf);
                e.Value = someImage;
            }
            if (e.ColumnIndex == 16)
            {
                System.Drawing.Image someImage = new Bitmap(Properties.Resources.pdf);
                e.Value = someImage;
            }

            if (e.RowIndex < 0)
            {
                return;
            }
        }



        private void view_pdf(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgResultado.Columns["pdf_column"].Index)
            {
                try
                {

                    string ruta = "C:\\Sinfonia\\CartaPorte\\";
                    string pdf = ruta + dgResultado.Rows[e.RowIndex].Cells[2].Value.ToString() + ".pdf";

                    string qrCCP = ruta + dgResultado.Rows[e.RowIndex].Cells[3].Value.ToString() + ".jpg";
                    if (File.Exists(pdf))
                    {
                        System.Diagnostics.Process proc = new System.Diagnostics.Process();
                        proc.StartInfo.FileName = pdf;

                        proc.Start();
                        proc.Close();

                    }
                    else
                    {


                        if (generarNuevoPDF(e.RowIndex, pdf, qrCCP))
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


            if (e.ColumnIndex == dgResultado.Columns["pdfCarta_column"].Index)
            {
                try
                {

                    string ruta = "C:\\Sinfonia\\CartaPorte\\";
                   

                    string qrCCP = ruta + dgResultado.Rows[e.RowIndex].Cells[3].Value.ToString() + ".jpg";
                    string pdf = qrCCP.Replace(".jpg", ".pdf");
                    if (File.Exists(pdf))
                    {
                        System.Diagnostics.Process proc = new System.Diagnostics.Process();
                        proc.StartInfo.FileName = pdf;

                        proc.Start();
                        proc.Close();

                    }
                    else
                    {
                         pdf = ruta + dgResultado.Rows[e.RowIndex].Cells[2].Value.ToString() + ".pdf";

                        if (generarNuevoPDF(e.RowIndex, pdf, qrCCP))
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

        private bool generarNuevoPDF(int rowIndex,string pdf,string qrCCP)
        {

           
            try
            {
                string xml = pdf.Replace(".pdf", ".xml");
                string qr = pdf.Replace(".pdf", ".jpg");
                string noCertificado = dgResultado.Rows[rowIndex].Cells[6].Value.ToString();
                string noCertificadoSat = dgResultado.Rows[rowIndex].Cells[7].Value.ToString();
                string selloCFDI = dgResultado.Rows[rowIndex].Cells[8].Value.ToString();
                string selloSAT = dgResultado.Rows[rowIndex].Cells[9].Value.ToString();
                string cadena = dgResultado.Rows[rowIndex].Cells[10].Value.ToString();

                ServicioCartaPorte servicio=new ServicioCartaPorte();


                if(!servicio.GenerarPDFs(pdf,xml,qr,qrCCP,noCertificado,noCertificadoSat,selloCFDI,selloSAT,cadena))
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
                    string ruta = "C:\\Sinfonia\\CartaPorte\\";
                     ruta                     =ruta+ dgResultado.Rows[e.RowIndex].Cells[2].Value.ToString()+".xml";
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
                string str   = "";

             
                
                dgResultado.Columns.Add("clave", "Clave");
                dgResultado.Columns.Add("fecha", "Fecha");
                dgResultado.Columns.Add("folio", "UUID");
                dgResultado.Columns.Add("folioCarta", "FolioCarta");
                dgResultado.Columns.Add("serie", "Serie");
                dgResultado.Columns.Add("folio", "Folio");
                dgResultado.Columns.Add("noCertificado", "noCertificado");
                dgResultado.Columns.Add("noCertificadoSAT", "noCertificadoSAT");
                dgResultado.Columns.Add("selloCFDI", "selloCFDI");
                dgResultado.Columns.Add("selloSaAT", "selloSaAT");
                dgResultado.Columns.Add("cadena", "cadena");
                dgResultado.Columns.Add("camion", "camion");
                dgResultado.Columns.Add("nombreCompleto", "nombreCompleto");
                dgResultado.Columns.Add("Folios", "Folios");
                dgResultado.Columns.Add("ruta", "ruta");
               

                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "SELECT    idCartaPorte,folioFiscalTraslado,fechaGenerado,folioCartaPorte,ccp.serie,folio,noCertificado,noCertificadoSAT,selloCFDI,selloSaAT,cadena,cam.marca+' '+cam.placa as camion , nombreCompleto,  STUFF((SELECT ',' + ma.Folio FROM movimiento_almacen ma WHERE ma.id_facturacion = ccp.idCartaPorte and id_movimiento_almacen_tipo=3  FOR XML PATH('')), 1, 1, '') AS Folios,  ruta FROM   cartaPorte ccp inner join camiones cam on ccp.idcamion=cam.idCamion inner join conductores con on ccp.idConductor=con.idConductor where convert(date,FechaGenerado) BETWEEN '" + fi + "' AND '" + ff + "'";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    

                    int rowId =  dgResultado.Rows.Add(
                        dr[0].ToString(),
                        string.Format("{0:C2}", dr[2].ToString()),
                        dr[1].ToString(),                                     
                        dr[3].ToString(),
                        dr[4].ToString(),
                        dr[5].ToString(),
                        dr[6].ToString(),
                        dr[7].ToString(),
                        dr[8].ToString(),
                        dr[9].ToString(),
                        dr[10].ToString(),
                        dr[11].ToString(),
                        dr[12].ToString(),
                        dr[13].ToString(),
                        dr[14].ToString()


                    );

                   
                }

                dgResultado.Columns[6].Visible  = false;
                dgResultado.Columns[7].Visible = false;
                dgResultado.Columns[8].Visible = false;
                dgResultado.Columns[9].Visible = false;
                dgResultado.Columns[10].Visible = false;
               

                DataGridViewImageColumn pdfButtonColumn = new DataGridViewImageColumn()
                {
                    Name        = "pdf_column",
                    HeaderText  = "Visualizar CFDI",
                    ImageLayout = DataGridViewImageCellLayout.Normal
                };
                dgResultado.Columns.Add(pdfButtonColumn);

                DataGridViewImageColumn pdfCartaButtonColumn = new DataGridViewImageColumn()
                {
                    Name = "pdfCarta_column",
                    HeaderText = "Carta Porte",
                    ImageLayout = DataGridViewImageCellLayout.Normal
                };
                dgResultado.Columns.Add(pdfCartaButtonColumn);

                DataGridViewImageColumn xmlButtonColumn = new DataGridViewImageColumn()
                {
                    Name        = "xml_column",
                    HeaderText  = "Visualizar XML",
                    ImageLayout = DataGridViewImageCellLayout.Normal
                };
                dgResultado.Columns.Add(xmlButtonColumn);

               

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
           

            dgResultado.Rows.Clear();
            dgResultado.Columns.Clear();
        }
    }
}