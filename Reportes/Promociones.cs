using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using System.Data.SqlClient;
using Microsoft.Office.Interop.Excel;
using System.Text.RegularExpressions;

namespace Reportes
{
    public partial class Promociones : Form
    {
        public Promociones()
        {
            InitializeComponent();
        }

        private void Promociones_Load(object sender, EventArgs e)
        {
            dtpFi.Value = DateTime.Now;
            dtpFf.Value = DateTime.Now;
            var bmp     = new Bitmap(Reportes.Properties.Resources.sinfonia);
            this.Icon   = System.Drawing.Icon.FromHandle(bmp.GetHicon());

            dgResultado.CellDoubleClick += dgResultado_CellDoubleClick;
        }


        private void dgResultado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                string idProm = dgResultado.Rows[e.RowIndex].Cells[0].Value.ToString();

                PromocionDetalle pd = new PromocionDetalle(idProm);
                pd.StartPosition    = FormStartPosition.CenterScreen;
                pd.ShowDialog();
            }
            catch (Exception)
            {
                MessageBox.Show("No se puede obtener información de la promoción", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
            dtpFi.Value = DateTime.Now;
            dtpFf.Value = DateTime.Now;

            dgResultado.Rows.Clear();
            dgResultado.Columns.Clear();
        }

        private void cmdBuscar_Click(object sender, EventArgs e)
        {
            string str   = "";
            string param = "";

            if (txtClaves.Text.Length > 0)
            {
                string[] claves = Regex.Split(txtClaves.Text, ",");

                foreach (string clave in claves)
                {
                    if (clave.Length > 0)
                    {
                        str = str + "'" + clave + "',";
                    }
                }

                str   = str.Substring(0, str.Length - 1);
                param = "AND pro.clave IN ( " + str + ") ";
            }

            GenerarReporte(param);
        }

        private void GenerarReporte(string param)
        {
            Loader loader = new Loader();
            Thread lda    = new Thread(loader.Abrir);
            Thread ldc    = new Thread(loader.Cerrar);

            Thread.Sleep(1000);

            try
            {
                dgResultado.Rows.Clear();
                dgResultado.Columns.Clear();

                lda.Start();

                DateTime dfi = dtpFi.Value;
                DateTime dff = dtpFf.Value;
                string fi    = dfi.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture);
                string ff    = dff.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture);

                dgResultado.Columns.Add("id_promocion", "id_promocion");
                dgResultado.Columns.Add("Clave", "Clave");
                dgResultado.Columns.Add("Fecha Inicio", "Fecha Inicio");
                dgResultado.Columns.Add("Fecha Fin", "Fecha Fin");
                dgResultado.Columns.Add("Proveedor", "Proveedor");
                dgResultado.Columns.Add("Regalo", "Regalo");
                dgResultado.Columns.Add("Cantidad", "Cantidad");
                dgResultado.Columns.Add("Unidad", "Unidad");

                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "SELECT pro.id_promocion,pro.clave AS 'Clave',FORMAT(pro.vigencia_inicio,'dd/MM/yyyy') AS 'Fecha Inicio',FORMAT(pro.vigencia_fin,'dd/MM/yyyy') AS 'Fecha Fin', " +
                             "CONCAT(prov.clave,' - ',prov.nombre) AS 'Proveedor',CONCAT(artr.clave,' - ',artr.desc_super) AS 'Regalo',SUM(pv.monto_cantidad * pv.aplicadas) AS 'Cantidad', " +
                             "ISNULL(umr.descripcion,'-') AS 'Unidad' FROM promocion pro INNER JOIN proveedor prov ON pro.id_proveedor = prov.id_proveedor INNER JOIN promocion_venta pv " +
                             "ON pro.id_promocion = pv.id_promocion LEFT JOIN promocion_regalo pr ON pro.id_promocion = pr.id_promocion LEFT JOIN articulo artr ON pr.id_articulo = artr.id_articulo " +
                             "LEFT JOIN unidad_medida umr ON pr.id_unidad_medida = umr.id_unidad_medida WHERE CONVERT(DATE, pv.fecha_registro) BETWEEN '" + fi + "' AND '" + ff + "' " + param +
                             "GROUP BY pro.id_promocion,pro.clave,pro.vigencia_inicio,pro.vigencia_fin,pro.nombre,prov.clave,prov.nombre,artr.clave,artr.desc_super,umr.descripcion ORDER BY pro.clave ASC;";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    dgResultado.Rows.Add(
                        dr[0].ToString(),
                        dr[1].ToString(),
                        dr[2].ToString(),
                        dr[3].ToString(),
                        dr[4].ToString(),
                        dr[5].ToString(),
                        dr[6].ToString(),
                        dr[7].ToString()
                    );
                }

                bd.Cerrar();

                dgResultado.Columns[0].Visible = false;

                foreach (DataGridViewColumn column in dgResultado.Columns)
                {
                    column.SortMode = DataGridViewColumnSortMode.NotSortable;
                }

                for (int i = 0; i < dgResultado.Columns.Count - 1; i++)
                {
                    dgResultado.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }

                dgResultado.Columns[dgResultado.Columns.Count - 1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                for (int i = 0; i < dgResultado.Columns.Count; i++)
                {
                    int colw = dgResultado.Columns[i].Width;
                    dgResultado.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    dgResultado.Columns[i].Width        = colw;
                }
                
                ldc.Start();
            }
            catch (Exception)
            {
                ldc.Start();
                MessageBox.Show("No se pudo generar la consulta o tabla", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmdExportarExcel_Click(object sender, EventArgs e)
        {
            int row = dgResultado.Rows.Count;

            if (row > 0)
            {
                ExportarExcel();
            }
            else
            {
                MessageBox.Show("No hay resultados para exportar", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void ExportarExcel()
        {
            try
            {
                _Application app     = new Microsoft.Office.Interop.Excel.Application();
                _Workbook workbook   = app.Workbooks.Add(Type.Missing);
                _Worksheet worksheet = null;
                app.Visible          = false;
                worksheet            = workbook.Sheets["Hoja1"];
                worksheet            = workbook.ActiveSheet;
                worksheet.Name       = "Hoja1";

                //Cabeceras
                for (int i = 0; i < dgResultado.Columns.Count; i++)
                {
                    worksheet.Cells[1, i + 1] = dgResultado.Columns[i].HeaderText.Trim();
                }

                //Valores
                for (int i = 0; i < dgResultado.Rows.Count; i++)
                {
                    for (int j = 0; j < dgResultado.Columns.Count; j++)
                    {
                        worksheet.Cells[i + 2, j + 1] = dgResultado.Rows[i].Cells[j].Value.ToString().Trim();
                    }
                }

                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter         = "Archivos de Excel|*.xlsx";
                saveFileDialog.Title          = "Guardar archivo";
                saveFileDialog.FileName       = "Reporte De Promociones";
                saveFileDialog.ShowDialog();

                if (saveFileDialog.FileName != "")
                {
                    workbook.SaveAs(saveFileDialog.FileName, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, XlSaveAsAccessMode.xlExclusive, Type.Missing, Type.Missing, Type.Missing, Type.Missing);
                    app.Quit();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error al exportar a excel", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}