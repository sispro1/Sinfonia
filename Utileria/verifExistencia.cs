using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Threading;
using Core.Modelos;
using Microsoft.Reporting.WinForms;

namespace Utileria
{
    public partial class verifExistencia : Form
    {
        public verifExistencia()
        {
            InitializeComponent();
        }

        private void verifExistencia_Load(object sender, EventArgs e)
        {
            var bmp   = new Bitmap(Utileria.Properties.Resources.sinfonia);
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

        private static List<DatosVerifExistencia> GenerarReporte()
        {
            List<DatosVerifExistencia> reporte = new List<DatosVerifExistencia>();

            try
            {
                Conexion bd = new Conexion();

                string sql = "SELECT * FROM (SELECT art.clave AS 'Clave',desc_super AS 'Descripcion',alm.clave AS 'Almacen', " +
                             "CONVERT(NUMERIC(10, 2), ROUND(existencia_actual + existencia_apartado + existencia_venta, 2)) AS 'Existencia_Actual', " +
                             "dbo.fnVerificarExistencia(alm.id_almacen, art.id_articulo) AS 'Existencia_Verificada' " +
                             "FROM articulo art INNER JOIN articulo_existencia artex ON art.id_articulo = artex.id_articulo " +
                             "INNER JOIN almacen alm ON artex.id_almacen = alm.id_almacen) tabla WHERE Existencia_Actual != Existencia_Verificada " +
                             "ORDER BY Clave ASC, Descripcion ASC, Almacen ASC;";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    DatosVerifExistencia item = new DatosVerifExistencia
                    {
                        clave        = dr[0].ToString(),
                        descripcion  = dr[1].ToString(),
                        almacen      = dr[2].ToString(),
                        exActual     = Convert.ToDecimal(dr[3].ToString()),
                        exVerificada = Convert.ToDecimal(dr[4].ToString())

                    };

                    reporte.Add(item);
                }

                bd.Cerrar();
            }
            catch (Exception)
            {
                throw new Exception("No se cargo los datos del reporte");
            }

            return reporte;
        }

        private void cmdVerifExistencias_Click(object sender, EventArgs e)
        {
            frmLoader loader = new frmLoader();
            Thread lda       = new Thread(loader.Abrir);
            Thread ldc       = new Thread(loader.Cerrar);

            try
            {
                if (lda.ThreadState == ThreadState.Unstarted)
                {
                    lda.Start();
                }

                rvReporte.Clear();

                string sucursal = "Abarrotes Casa Vargas Suc. " + Sesion.usuario.sucursal;

                List<ReportParameter> param = new List<ReportParameter>();

                param.Add(new ReportParameter("sucursal", sucursal));
               
                rvReporte.LocalReport.SetParameters(param);

                DatosVerifExistenciaBindingSource.DataSource = GenerarReporte();

                rvReporte.SetDisplayMode(DisplayMode.PrintLayout);
                rvReporte.ZoomMode    = ZoomMode.Percent;
                rvReporte.ZoomPercent = 100;

                rvReporte.RefreshReport();

                if (ldc.ThreadState == ThreadState.Unstarted)
                {
                    ldc.Start();
                }
            }
            catch (Exception)
            {
                if (ldc.ThreadState == ThreadState.Unstarted)
                {
                    ldc.Start();
                }

                MessageBox.Show("No se genero el reporte", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}