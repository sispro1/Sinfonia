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
    public partial class CambioPrecios : Form
    {
        static Loader loader = new Loader();
        Thread lda           = new Thread(loader.Abrir);
        Thread ldc           = new Thread(loader.Cerrar);

        public CambioPrecios()
        {
            InitializeComponent();
        }

        private void CambioPrecios_Load(object sender, EventArgs e)
        {
            getTipos();

            dtpFi.Value = DateTime.Now;
            dtpFf.Value = DateTime.Now;
            var bmp     = new Bitmap(Reportes.Properties.Resources.sinfonia);
            this.Icon   = Icon.FromHandle(bmp.GetHicon());
        }

        private void getTipos()
        {
            ComboboxItem item1 = new ComboboxItem();

            item1.Text  = "Cambio De Precio";
            item1.Value = "1";

            cbTipo.Items.Add(item1);

            ComboboxItem item2 = new ComboboxItem();

            item2.Text  = "Cambio De Oferta";
            item2.Value = "2";

            cbTipo.Items.Add(item2);

            cbTipo.SelectedIndex = 0;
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

        public class ComboboxItem
        {
            public string Text { get; set; }
            public object Value { get; set; }

            public override string ToString()
            {
                return Text;
            }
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

            cbTipo.SelectedIndex = 0;
            dtpFi.Value          = DateTime.Now;
            dtpFf.Value          = DateTime.Now;
            rvReporte.Clear();
        }

        private static List<DatosCambioPrecio> GeneraReporte(string sql)
        {
            List<DatosCambioPrecio> reporte = new List<DatosCambioPrecio>();

            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    DatosCambioPrecio item = new DatosCambioPrecio
                    {
                        fecha  = dr[0].ToString(),
                        clave  = dr[1].ToString(),
                        descr  = dr[2].ToString(),
                        factor = dr[3].ToString(),
                        noOrd  = dr[4].ToString(),
                        precio = Convert.ToDecimal(dr[5].ToString())
                    };

                    reporte.Add(item);
                }

                bd.Cerrar();
            }
            catch (Exception)
            {
                throw new Exception("No se cargo los datos de cambio de precios");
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

                DateTime dfi = dtpFi.Value;
                DateTime dff = dtpFf.Value;
                string fi    = dfi.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture);
                string ff    = dff.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture);
                string suc   = "Abarrotes Casa Vargas Suc. " + Sesion.usuario.sucursal;
                string tipo  = (cbTipo.SelectedItem as ComboboxItem).Value.ToString();
                string nom   = cbTipo.Text; 
                string sql   = "";

                if (tipo == "1")
                {
                    sql = "SELECT FORMAT(fecha_modificacion, 'dd/MM/yyyy') AS 'Fecha',clave AS 'Clave',desc_mayoreo AS 'Descrpcion',relacion_venta AS 'Factor', " +
                          "no_orden AS 'No Orden',CONVERT(NUMERIC(10, 2), ROUND(precio_venta, 2)) AS 'Precio' FROM articulo art INNER JOIN articulo_precio pre " +
                          "ON art.id_articulo = pre.id_articulo WHERE FORMAT(fecha_modificacion, 'dd/MM/yyyy') BETWEEN '" + fi + "' AND '" + ff + "' ORDER BY clave ASC, no_orden ASC;";
                }
                else
                {
                    sql = "SELECT FORMAT(fecha_modificacion, 'dd/MM/yyyy') AS 'Fecha',clave AS 'Clave',desc_mayoreo AS 'Descrpcion',relacion_venta AS 'Factor', " +
                          "no_orden AS 'No Orden',CONVERT(NUMERIC(10, 2), ROUND(precio_venta, 2)) AS 'Precio' FROM articulo art INNER JOIN articulo_oferta ofe " +
                          "ON art.id_articulo = ofe.id_articulo WHERE FORMAT(fecha_modificacion, 'dd/MM/yyyy') BETWEEN '" + fi + "' AND '" + ff + "' ORDER BY clave ASC, no_orden ASC;";
                }

                List<ReportParameter> param = new List<ReportParameter>();

                param.Add(new ReportParameter("suc", suc));
                param.Add(new ReportParameter("nom", nom));
                param.Add(new ReportParameter("fi", dtpFi.Text));
                param.Add(new ReportParameter("ff", dtpFf.Text));

                rvReporte.LocalReport.SetParameters(param);

                DatosCambioPrecioBindingSource.DataSource = GeneraReporte(sql);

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

                MessageBox.Show("No se genero el reporte de devoluciones de cliente", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}