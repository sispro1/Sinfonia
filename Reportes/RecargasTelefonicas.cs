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
    public partial class RecargasTelefonicas : Form
    {
        static Loader loader = new Loader();
        Thread lda           = new Thread(loader.Abrir);
        Thread ldc           = new Thread(loader.Cerrar);

        public RecargasTelefonicas()
        {
            InitializeComponent();
        }

        private void RecargasTelefonicas_Load(object sender, EventArgs e)
        {
            dtpFi.Value = DateTime.Now;
            dtpFf.Value = DateTime.Now;
            var bmp     = new Bitmap(Reportes.Properties.Resources.sinfonia);
            this.Icon   = Icon.FromHandle(bmp.GetHicon());
            //this.rvReporte.RefreshReport();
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

        private static List<DatosRecarga> GeneraReporte(string fi, string ff)
        {
            List<DatosRecarga> reporte = new List<DatosRecarga>();

            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                //string sql = "SELECT FORMAT(rv.fecha, 'dd/MM/yyyy') AS 'Fecha',FORMAT(rv.fecha, 'HH:mm:ss') AS 'Hora', " +
                //             "ISNULL(cj.no_caja, '0') AS 'Caja',ISNULL(folio, '-----') AS 'Folio',rc.nom AS 'Compañia', " +
                //             "art.clave AS 'Clave',tel AS 'Telefono',ISNULL(ma.total_neto, 0) AS 'Importe',re.nom AS 'Estado', " +
                //             "CASE WHEN rv.op_authorization = '' THEN '-----' ELSE rv.op_authorization END AS 'Autorizacion', " +
                //             "rv.rcode_description AS 'Observaciones',rp.sku AS 'SKU' FROM recargas_ventas rv " +
                //             "INNER JOIN recargas_prods rp ON rv.id_prod = rp.id_prod INNER JOIN recargas_estado re ON rv.id_estado = re.id_estado " +
                //             "INNER JOIN recargas_comp rc ON rp.id_comp = rc.id_comp LEFT JOIN movimiento_almacen ma ON rv.id_movimiento_almacen = ma.id_movimiento_almacen " +
                //             "LEFT JOIN articulo art ON art.id_articulo = rp.id_articulo LEFT JOIN caja cj ON ma.id_caja = cj.id_caja " +
                //             "WHERE CONVERT(DATE, rv.fecha) BETWEEN '" + fi + "' AND '" + ff + "' ORDER BY rv.fecha DESC";

                string sql = "SELECT FORMAT(rv.fecha, 'dd/MM/yyyy') AS 'Fecha',"+
"FORMAT(rv.fecha, 'HH:mm:ss') AS 'Hora'," +
"ISNULL(cj.no_caja, '0') AS 'Caja'," +
"ISNULL(folio, '-----') AS 'Folio'," +
"rc.nombreProveedor AS 'Compañia', " +
"art.clave AS 'Clave'," +
"tel AS 'Telefono'," +
"ISNULL(ma.total_neto, 0) AS 'Importe'," +
"re.nom AS 'Estado', " +
"CASE WHEN rv.id_estado!=0  THEN '-----' ELSE (select Convert(varchar ,no_autorizacion) from Respuesta where no_transaccion=rv.transaccion_recarga and codigo_respuesta=0 and no_autorizacion!=0) END AS 'Autorizacion'," +
" rv.rcode_description AS 'Observaciones'," +
 "rp.ClaveProducto AS 'SKU' " +
 "FROM recargas_ventas rv INNER JOIN articuloRecargas rp ON rv.id_prod = rp.idArticuloRecarga " +
 "INNER JOIN recargas_estado re ON rv.id_estado = re.id_estado " +
 "INNER JOIN provedorRecargas rc ON rp.idProvedorRecargas = rc.idProvedorRecargas " +
 "LEFT JOIN movimiento_almacen ma ON rv.id_movimiento_almacen = ma.id_movimiento_almacen " +
 "LEFT JOIN relacionProductoRecargaArticulo rel ON rv.id_prod = rel.idArticuloRecarga " +
 "LEFT JOIN articulo art ON art.id_articulo = rel.idArticulo " +
 "LEFT JOIN caja cj ON ma.id_caja = cj.id_caja " +
 "WHERE CONVERT(DATE, rv.fecha) BETWEEN '" + fi + "' AND '" + ff + "' ORDER BY rv.fecha DESC";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    DatosRecarga item = new DatosRecarga
                    {
                        fecha = dr[0].ToString(),
                        hora  = dr[1].ToString(),
                        caja  = dr[2].ToString(),
                        folio = dr[3].ToString(),
                        comp  = dr[4].ToString(),
                        clave = dr[5].ToString(),
                        tel   = dr[6].ToString(),
                        imp   = Convert.ToDecimal(dr[7].ToString()),
                        est   = dr[8].ToString(),
                        aut   = dr[9].ToString(),
                        obs   = dr[10].ToString(),
                        sku   = dr[11].ToString() 
                    };

                    reporte.Add(item);
                }

                bd.Cerrar();
            }
            catch (Exception)
            {
                throw new Exception("No se cargo los datos de recarga");
            }

            return reporte;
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
                string sucursal = "ABARROTES CASA VARGAS SUCURSAL " + Sesion.usuario.sucursal;

                List<ReportParameter> param = new List<ReportParameter>();

                param.Add(new ReportParameter("sucursal", sucursal));
                param.Add(new ReportParameter("fi", dtpFi.Text));
                param.Add(new ReportParameter("ff", dtpFf.Text));

                rvReporte.LocalReport.SetParameters(param);

                DatosRecargaBindingSource.DataSource = GeneraReporte(fi, ff);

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

                MessageBox.Show("No se genero el reporte de recargas", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}