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
    public partial class Kardex : Form
    {
        static Loader loader = new Loader();
        Thread lda           = new Thread(loader.Abrir);
        Thread ldc           = new Thread(loader.Cerrar);

        public Kardex()
        {
            InitializeComponent();
            GetAlmacenes();
        }

        private void Kardex_Load(object sender, EventArgs e)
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

        private void cmdGenerar_Click(object sender, EventArgs e)
        {
            try
            {
                string clave = txtArticulo.Text.Trim();

                if (clave == "")
                {
                    MessageBox.Show("Escriba una clave de artículo", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    if (lda.ThreadState == ThreadState.Unstarted)
                    {
                        lda.Start();
                    }

                    if (lda.ThreadState == ThreadState.Stopped)
                    {
                        lda = new Thread(loader.Abrir);
                        lda.IsBackground = true;
                        lda.Start();
                    }

                    rvReporte.Clear();

                    DateTime dfi    = dtpFi.Value;
                    DateTime dff    = dtpFf.Value;
                    string fi       = dfi.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture);
                    string ff       = dff.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture);
                    string ida      = (cbAlmacen.SelectedItem as ComboboxItem).Value.ToString();
                    string sucursal = "Abarrotes Casa Vargas Suc. " + Sesion.usuario.sucursal;

                    List<ReportParameter> param = new List<ReportParameter>();

                    param.Add(new ReportParameter("sucursal", sucursal));
                    param.Add(new ReportParameter("fi", dtpFi.Text));
                    param.Add(new ReportParameter("ff", dtpFf.Text));

                    rvReporte.LocalReport.SetParameters(param);

                    DatosKardexBindingSource.DataSource = GenerarKardex(clave, ida, fi, ff);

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

                MessageBox.Show("No se genero el reporte del kardex", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static List<DatosKardex> GenerarKardex(string clave, string ida, string fi, string ff)
        {
            List<DatosKardex> kardex = new List<DatosKardex>();

            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                bd.Conectar();

                SqlParameter[] param =
                {
                    new SqlParameter("@clave", clave),
                    new SqlParameter("@id_almacen", ida),
                    new SqlParameter("@fi", fi),
                    new SqlParameter("@ff", ff)
                };

                SqlDataReader dr = bd.consulta_sp("spKardexArticulo", param);
               

                while (dr.Read())
                {
                    DatosKardex item = new DatosKardex
                    {
                        fecha         = dr[0].ToString(),
                        hora          = dr[1].ToString(),
                        tipo          = dr[2].ToString(),
                        articulo      = dr[3].ToString(),
                        almacen       = dr[4].ToString(),
                        folio         = dr[5].ToString(),
                        referencia    = dr[6].ToString(),
                        observaciones = dr[7].ToString(),
                        cantidad      = Convert.ToDecimal(dr[8].ToString()),
                        unidad        = dr[9].ToString(),
                        existencia    = dr[10].ToString(),
                        usuario       = dr[11].ToString(),
                        PrecioUnitario= Convert.ToDecimal(String.Format("{0:0.##}", dr[12].ToString())),
                        valor= Convert.ToDecimal(dr[13].ToString())
                    };

                    kardex.Add(item);
                }

                dr.Close();
                bd.Cerrar();
            }
            catch (Exception ex)
            {
                throw new Exception("No se cargo los datos del kardex"+ex.Message);
            }

            return kardex;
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

        private void GetAlmacenes()
        {
            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();
                ComboboxItem items    = new ComboboxItem();

                items.Text  = "Todos los almacenes";
                items.Value = "0";

                cbAlmacen.Items.Add(items);

                string sql = "SELECT id_almacen,CONCAT(clave,' - ',nombre) FROM almacen ORDER BY clave ASC;";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    ComboboxItem item = new ComboboxItem();
                    item.Text         = dr[1].ToString();
                    item.Value        = dr[0].ToString();

                    cbAlmacen.Items.Add(item);
                }

                cbAlmacen.SelectedIndex = 0;

                bd.Cerrar();
            }
            catch (Exception)
            {
                MessageBox.Show("No se cargo el catálogo de familias", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

            dtpFi.Value = DateTime.Now;
            dtpFf.Value = DateTime.Now;
            txtArticulo.Clear();
            rvReporte.Clear();
        }
    }
}