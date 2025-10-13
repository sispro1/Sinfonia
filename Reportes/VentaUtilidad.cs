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
    public partial class RepVentUtil : Form
    {
        static Loader loader = new Loader();
        Thread lda           = new Thread(loader.Abrir);
        Thread ldc           = new Thread(loader.Cerrar);

        public RepVentUtil()
        {
            InitializeComponent();
        }

        private void RepVentUtil_Load(object sender, EventArgs e)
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

        private static List<DatosVentaUtilidad> GenerarReporte(string fi, string ff)
        {
            List<DatosVentaUtilidad> reporte = new List<DatosVentaUtilidad>();

            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                bd.Conectar();

                SqlParameter[] param =
                {
                    new SqlParameter("@fi", fi),
                    new SqlParameter("@ff", ff)
                };

                SqlDataReader dr = bd.consulta_sp("spReporteVentaUtilidad", param);

                while (dr.Read())
                {
                    DatosVentaUtilidad item = new DatosVentaUtilidad
                    {
                        alm   = dr[0].ToString(),
                        cat   = dr[1].ToString(),
                        art   = dr[2].ToString(),
                        descr = dr[3].ToString(),
                        fven  = Convert.ToDecimal(dr[4].ToString()),
                        cant  = Convert.ToDecimal(dr[5].ToString()),
                        cajas = Convert.ToDecimal(dr[6].ToString()),
                        costo = Convert.ToDecimal(dr[7].ToString()),
                        sub   = Convert.ToDecimal(dr[8].ToString()),
                        tiva  = Convert.ToDecimal(dr[9].ToString()),
                        iva   = Convert.ToDecimal(dr[10].ToString()),
                        tieps = Convert.ToDecimal(dr[11].ToString()),
                        ieps  = Convert.ToDecimal(dr[12].ToString()),
                        total = Convert.ToDecimal(dr[13].ToString())
                    };

                    reporte.Add(item);
                }

                bd.Cerrar();
            }
            catch (Exception)
            {
                throw new Exception("No se cargo los datos de venta utilidad");
            }

            return reporte;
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

                DatosVentaUtilidadBindingSource.DataSource = GenerarReporte(fi, ff);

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

                MessageBox.Show("No se genero el reporte gerencial", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}