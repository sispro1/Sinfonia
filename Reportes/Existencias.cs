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
    public partial class Existencias : Form
    {
        static Loader loader = new Loader();
        Thread lda           = new Thread(loader.Abrir);
        Thread ldc           = new Thread(loader.Cerrar);

        public Existencias()
        {
            InitializeComponent();
        }

        private void Existencias_Load(object sender, EventArgs e)
        {
            var bmp   = new Bitmap(Reportes.Properties.Resources.sinfonia);
            this.Icon = Icon.FromHandle(bmp.GetHicon());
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

        private static List<DatosExistencias> GenerarReporte()
        {
            List<DatosExistencias> reporte = new List<DatosExistencias>();

            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                bd.Conectar();

                SqlParameter[] param = { };
                SqlDataReader dr     = bd.consulta_sp("spReporteExistencias", param);

                while (dr.Read())
                {
                    DatosExistencias item = new DatosExistencias
                    {
                        clave      = dr[0].ToString(),
                        dsuper     = dr[1].ToString(),
                        dmayoreo   = dr[2].ToString(),
                        rcompra    = dr[3].ToString(),
                        rventa     = dr[4].ToString(),
                        existencia = dr[5].ToString()
                    };

                    reporte.Add(item);
                }

                bd.Cerrar();
            }
            catch (Exception)
            {
                throw new Exception("No se cargo los datos de existencias");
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

                string sucursal = "Abarrotes Casa Vargas Suc. " + Sesion.usuario.sucursal;

                List<ReportParameter> param = new List<ReportParameter>();

                param.Add(new ReportParameter("sucursal", sucursal));

                rvReporte.LocalReport.SetParameters(param);

                DatosExistenciasBindingSource.DataSource = GenerarReporte();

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

                MessageBox.Show("No se genero el reporte de existencia", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}