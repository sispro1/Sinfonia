using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Threading;
using Core.Modelos;
using Microsoft.Reporting.WinForms;

namespace Reportes
{
    public partial class ReporteCompras : Form
    {
        static Loader loader = new Loader();
        Thread lda           = new Thread(loader.Abrir);
        Thread ldc           = new Thread(loader.Cerrar);

        public ReporteCompras()
        {
            InitializeComponent();
        }

        private void ReporteCompras_Load(object sender, EventArgs e)
        {
            dtpFi.Value = DateTime.Now;
            dtpFf.Value = DateTime.Now;
            var bmp     = new Bitmap(Reportes.Properties.Resources.sinfonia);
            this.Icon   = Icon.FromHandle(bmp.GetHicon());
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                this.Close();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void cmdLimpiar_Click(object sender, EventArgs e)
        {
            if (ldc.ThreadState == ThreadState.Unstarted)
            {
                ldc.Start();
            }

            if (ldc.ThreadState == ThreadState.Stopped)
            {
                ldc              = new Thread(loader.Cerrar);
                ldc.IsBackground = true;
                ldc.Start();
            }

            dtpFi.Value = DateTime.Now;
            dtpFf.Value = DateTime.Now;
            rvReporte.Clear();
        }

        private static List<DatosCompras> GenerarCompras(string fi, string ff)
        {
            List<DatosCompras> compras = new List<DatosCompras>();

            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "SELECT *,ROW_NUMBER() OVER(ORDER BY fecha_registro ASC) AS 'RowNum' FROM(SELECT fecha_registro,FORMAT(fecha_registro, 'dd/MM/yyyy') AS 'Fecha', " +
                             "FORMAT(fecha_registro,'HH:mm') AS 'Hora',folio AS 'Documento',ma.codigo_autorizacion AS 'No Factura',referencia AS 'Referencia',prov.clave AS 'Clave Prov', " +
                             "prov.nombre AS 'Nombre Prov',total_neto AS 'Importe Neto',REPLACE(REPLACE(REPLACE(observaciones, CHAR(9),''), CHAR(10),''), CHAR(13),'') AS 'Observaciones', " +
                             "FORMAT(RF_FECREG,'HH:mm') AS 'Hora Registro',RF_IMPORT AS 'Importe Factura' FROM movimiento_almacen ma INNER JOIN proveedor prov ON ma.id_proveedor = prov.id_proveedor " +
                             "INNER JOIN REGFACTCOMPRAS regfac ON ma.folio_fiscal = regfac.RF_FOLFIS WHERE id_movimiento_almacen_tipo = 1 " +
                             "UNION " +
                             "SELECT fecha_registro,FORMAT(fecha_registro, 'dd/MM/yyyy') AS 'Fecha',FORMAT(fecha_registro, 'HH:mm') AS 'Hora',folio AS 'Documento',ma.codigo_autorizacion AS 'No Factura', " +
                             "referencia AS 'Referencia',prov.clave AS 'Clave Prov',prov.nombre AS 'Nombre Prov',total_neto * (-1) AS 'Importe Neto', " +
                             "REPLACE(REPLACE(REPLACE(observaciones, CHAR(9), ''), CHAR(10), ''), CHAR(13), '') AS 'Observaciones',FORMAT(fecha_registro, 'HH:mm') AS 'Hora Registro',total_neto * (-1) AS 'Importe Factura' " +
                             "FROM movimiento_almacen ma INNER JOIN proveedor prov ON ma.id_proveedor = prov.id_proveedor WHERE id_movimiento_almacen_tipo = 10) tabla WHERE " +
                             "CONVERT(DATE, fecha_registro) >= '" + fi + "' AND CONVERT(DATE, fecha_registro)<= '" + ff + "' ORDER BY fecha_registro ASC";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    DatosCompras item = new DatosCompras
                    {
                        fecha      = dr[1].ToString(),
                        hora       = dr[2].ToString(),
                        folio      = dr[3].ToString(),
                        factura    = dr[4].ToString(),
                        referencia = dr[5].ToString(),
                        claveProv  = dr[6].ToString(),
                        nomProv    = dr[7].ToString(),
                        ImpNeto    = Convert.ToDecimal(dr[8].ToString()),
                        Obs        = dr[9].ToString(),
                        HoraBit    = dr[10].ToString(),
                        ImpFact    = Convert.ToDecimal(dr[11].ToString()),
                        row        = dr[12].ToString()
                    };

                    compras.Add(item);
                }

                bd.Cerrar();
            }
            catch (Exception ex)
            {
                throw new Exception("No se cargo los datos de compras");
            }

            return compras;
        }

        private void cmdGenerar_Click(object sender, EventArgs e)
        {
            try
            {
                if (lda.ThreadState == ThreadState.Unstarted)
                {
                    lda.Start();
                }

                if (lda.ThreadState == ThreadState.Stopped)
                {
                    lda              = new Thread(loader.Abrir);
                    lda.IsBackground = true;
                    lda.Start();
                }

                rvReporte.Clear();

                DateTime dfi    = dtpFi.Value;
                DateTime dff    = dtpFf.Value;
                string fi       = dfi.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture);
                string ff       = dff.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture);
                string sucursal = "Abarrotes Casa Vargas Suc. " + Sesion.usuario.sucursal;

                List<ReportParameter> param = new List<ReportParameter>();

                param.Add(new ReportParameter("sucursal", sucursal));
                param.Add(new ReportParameter("fi", dtpFi.Text));
                param.Add(new ReportParameter("ff", dtpFf.Text));

                rvReporte.LocalReport.SetParameters(param);
                DatosComprasBindingSource.DataSource = GenerarCompras(fi, ff);

                rvReporte.SetDisplayMode(DisplayMode.PrintLayout);
                rvReporte.ZoomMode    = ZoomMode.Percent;
                rvReporte.ZoomPercent = 100;
                rvReporte.RefreshReport();

                if (ldc.ThreadState == ThreadState.Unstarted)
                {
                    ldc.Start();
                }

                if (ldc.ThreadState == ThreadState.Stopped)
                {
                    ldc              = new Thread(loader.Cerrar);
                    ldc.IsBackground = true;
                    ldc.Start();
                }
            }
            catch (Exception)
            {
                if (ldc.ThreadState == ThreadState.Unstarted)
                {
                    ldc.Start();
                }

                if (ldc.ThreadState == ThreadState.Stopped)
                {
                    ldc              = new Thread(loader.Cerrar);
                    ldc.IsBackground = true;
                    ldc.Start();
                }

                MessageBox.Show("No se genero el reporte de compras", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}