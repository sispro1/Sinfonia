using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Office.Interop.Excel;

namespace Reportes
{
    public partial class FacturacionVenta : Form
    {
        public FacturacionVenta()
        {
            InitializeComponent();
        }

        private void FacturacionVenta_Load(object sender, System.EventArgs e)
        {
            dtpFi.Value = DateTime.Now;
            dtpFf.Value = DateTime.Now;
            var bmp     = new Bitmap(Reportes.Properties.Resources.sinfonia);
            this.Icon   = System.Drawing.Icon.FromHandle(bmp.GetHicon());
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
            GenerarReporte();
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

        private void GenerarReporte()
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

                dgResultado.Columns.Add("fecha", "Fecha");
                dgResultado.Columns.Add("facturacion", "Facturación");
                dgResultado.Columns.Add("venta", "Venta");
                dgResultado.Columns.Add("difDinero", "Diferencia Dinero");
                dgResultado.Columns.Add("difPorcentaje", "Diferencia Porcentaje");

                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "SELECT * FROM dbo.fnDifFactVent('" + fi + "','" + ff + "') OPTION (maxrecursion 0);";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    int rowId = dgResultado.Rows.Add(
                        dr[0].ToString(),
                        string.Format(CultureInfo.InvariantCulture, "{0:0,0.00}", Convert.ToDecimal(dr[1].ToString())),
                        string.Format(CultureInfo.InvariantCulture, "{0:0,0.00}", Convert.ToDecimal(dr[2].ToString())),
                        string.Format(CultureInfo.InvariantCulture, "{0:0,0.00}", Convert.ToDecimal(dr[3].ToString())),
                        dr[4].ToString()
                    );

                    if ( Convert.ToDecimal(dr[4].ToString()) > 0)
                    {
                        dgResultado.Rows[rowId].DefaultCellStyle.BackColor = Color.Red;
                        dgResultado.Rows[rowId].DefaultCellStyle.ForeColor = Color.White;
                    }
                }

                bd.Cerrar();
                ldc.Start();
            }
            catch (Exception)
            {
                ldc.Start();
                MessageBox.Show("No se pudo generar la consulta o tabla", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void ExportarExcel()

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
                worksheet.Cells[1, i+1] = dgResultado.Columns[i].HeaderText.Trim();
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
            saveFileDialog.FileName       = "Diferencias Facturacion-Venta";
            saveFileDialog.ShowDialog();

            if (saveFileDialog.FileName != "")
            {
                workbook.SaveAs(saveFileDialog.FileName, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, XlSaveAsAccessMode.xlExclusive, Type.Missing, Type.Missing, Type.Missing, Type.Missing);
                app.Quit();
            }
        }
    }
}