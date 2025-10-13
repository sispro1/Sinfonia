using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Office.Interop.Excel;

namespace Reportes
{
    public partial class FrmMovimientosCaja : Form
    {
        public FrmMovimientosCaja()
        {
            InitializeComponent();
            getCajas();
            getTipos();
        }

        private void MovimientosCaja_Load(object sender, EventArgs e)
        {
            var bmp          = new Bitmap(Reportes.Properties.Resources.sinfonia);
            this.Icon        = System.Drawing.Icon.FromHandle(bmp.GetHicon());
            dtpFecha.Value   = DateTime.Now;
            cmdExcel.Visible = false;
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

        private void getCajas()
        {
            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();
                ComboboxItem items    = new ComboboxItem();
                ComboboxItem item0    = new ComboboxItem();

                item0.Text = "TODAS LAS CAJAS";
                item0.Value = "0";

                cbCaja.Items.Add(item0);

                string sql = "SELECT id_caja,no_caja FROM caja ORDER BY no_caja ASC;";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    ComboboxItem item = new ComboboxItem();
                    item.Text         = dr[1].ToString();
                    item.Value        = dr[0].ToString();

                    cbCaja.Items.Add(item);
                }

                cbCaja.SelectedIndex = 0;

                bd.Cerrar();
            }
            catch (Exception)
            {
                MessageBox.Show("No se cargo el catálogo de cajas", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void getTipos()
        {
            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();
                ComboboxItem items    = new ComboboxItem();
                ComboboxItem item0    = new ComboboxItem();

                item0.Text  = "TODAS LOS TIPOS";
                item0.Value = "0";

                cbTipo.Items.Add(item0);

                string sql = "SELECT id_movimiento_caja_tipo,nombre FROM movimiento_caja_tipo ORDER BY nombre ASC;";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    ComboboxItem item = new ComboboxItem();
                    item.Text         = dr[1].ToString();
                    item.Value        = dr[0].ToString();

                    cbTipo.Items.Add(item);
                }

                cbTipo.SelectedIndex = 0;

                bd.Cerrar();
            }
            catch (Exception)
            {
                MessageBox.Show("No se cargo los tipos de movimientos de cajas", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmdLimpiar_Click(object sender, EventArgs e)
        {
            dtpFecha.Value       = DateTime.Now;
            cbCaja.SelectedIndex = 0;
            cbTipo.SelectedIndex = 0;
            dgvDatos.DataSource  = null;
            cmdExcel.Visible     = false;
        }

        private void cmdGenerar_Click(object sender, EventArgs e)
        {
            DateTime date = dtpFecha.Value;
            string fecha  = date.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture);
            string param  = "";
            string caja   = (cbCaja.SelectedItem as ComboboxItem).Value.ToString();
            string tipo   = (cbTipo.SelectedItem as ComboboxItem).Value.ToString();

            if (caja == "0")
            {
                param = param + "";
            }
            else
            {
                param = param + " cj.id_caja = " + caja + " AND ";
            }

            if (tipo == "0")
            {
                param = param + "";
            }
            else
            {
                param = param + " mct.id_movimiento_caja_tipo = " + tipo + " AND ";
            }

            GetMovimientos(param, fecha);
        }

        private void GetMovimientos(string param, string fecha)
        {
            Loader loader = new Loader();
            Thread lda    = new Thread(loader.Abrir);
            Thread ldc    = new Thread(loader.Cerrar);

            try
            {
                if (lda.ThreadState == ThreadState.Unstarted)
                {
                    lda.Start();
                }

                Conexion.SqlServer bd      = new Conexion.SqlServer();
                System.Data.DataTable movs = new System.Data.DataTable();

                movs.Columns.Add("Fecha");
                movs.Columns.Add("Hora");
                movs.Columns.Add("Caja");
                movs.Columns.Add("Cajero");
                movs.Columns.Add("Autorizo");
                movs.Columns.Add("Tipo");
                movs.Columns.Add("Folio");
                movs.Columns.Add("Monto");
                movs.Columns.Add("FormaDePago");
                movs.Columns.Add("Observaciones");

                string sql = "SELECT FORMAT(mc.fecha_registro, 'dd/MM/yyyy') AS 'Fecha',FORMAT(mc.fecha_registro, 'hh:mm tt') AS 'Hora',no_caja AS 'Caja',usrCj.clave AS 'Cajero',usrAu.clave AS 'Autorizo',CONCAT(mct.nombre, ' - ', mcc.nombre) AS 'Tipo',RIGHT(mc.folio, LEN(ISNULL(folio_venta, folio)) - 5) AS 'Folio', " +
                             "'$ ' + CONVERT(VARCHAR, CONVERT(VARCHAR, CAST((CASE WHEN mc.id_forma_pago = 1 AND mc.id_movimiento_caja_concepto = 7 THEN(SELECT SUM(importe_total) FROM movimiento_caja WHERE id_forma_pago = 1 AND folio_venta = mc.folio_venta) ELSE ABS(importe_total) END) AS MONEY), 1)) AS 'Monto', " +
                             "descripcion AS 'FormaDePago',ISNULL(ISNULL(REPLACE(REPLACE(REPLACE(observaciones, CHAR(9), ''), CHAR(10), ''), CHAR(13), ''), ''), '') AS 'Observaciones' FROM movimiento_caja mc INNER JOIN forma_pago fp ON mc.id_forma_pago = fp.id_forma_pago " +
                             "INNER JOIN caja cj ON mc.id_caja = cj.id_caja INNER JOIN usuario usrCj ON mc.id_usuario_logueado = usrCj.id_usuario INNER JOIN usuario usrAu ON mc.id_usuario_autorizo = usrAu.id_usuario INNER JOIN movimiento_caja_tipo mct ON mc.id_movimiento_caja_tipo = mct.id_movimiento_caja_tipo " +
                             "INNER JOIN movimiento_caja_concepto mcc ON mc.id_movimiento_caja_concepto = mcc.id_movimiento_caja_concepto WHERE " + param + " mc.id_movimiento_caja_concepto NOT IN(10) AND CONVERT(DATE, mc.fecha_registro) = '" + fecha + "' ORDER BY no_caja ASC, mc.fecha_registro ASC;";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                if (dr.HasRows)
                {
                    cmdExcel.Visible = true;
                }

                while (dr.Read())
                {
                    movs.Rows.Add(new object[] {
                        dr[0].ToString(),
                        dr[1].ToString(),
                        dr[2].ToString(),
                        dr[3].ToString(),
                        dr[4].ToString(),
                        dr[5].ToString(),
                        dr[6].ToString(),
                        dr[7].ToString(),
                        dr[8].ToString(),
                        dr[9].ToString()
                    });
                }

                dr.Close();
                bd.Cerrar();

                dgvDatos.DataSource = null;
                dgvDatos.DataSource = movs;

                foreach (DataGridViewColumn column in dgvDatos.Columns)
                {
                    column.SortMode = DataGridViewColumnSortMode.NotSortable;
                }

                for (int i = 0; i < dgvDatos.Columns.Count - 1; i++)
                {
                    dgvDatos.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }

                dgvDatos.Columns[dgvDatos.Columns.Count - 1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                for (int i = 0; i < dgvDatos.Columns.Count; i++)
                {
                    int colw                         = dgvDatos.Columns[i].Width;
                    dgvDatos.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    dgvDatos.Columns[i].Width        = colw;
                }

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

                MessageBox.Show("No se puede obtener los movimientos de caja", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmdExcel_Click(object sender, EventArgs e)
        {
            int row = dgvDatos.Rows.Count;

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
                for (int i = 0; i < dgvDatos.Columns.Count; i++)
                {
                    worksheet.Cells[1, i + 1] = dgvDatos.Columns[i].HeaderText.Trim();
                }

                //Valores
                for (int i = 0; i < dgvDatos.Rows.Count; i++)
                {
                    for (int j = 0; j < dgvDatos.Columns.Count; j++)
                    {
                        worksheet.Cells[i + 2, j + 1] = dgvDatos.Rows[i].Cells[j].Value.ToString().Trim();
                    }
                }

                DateTime date = dtpFecha.Value;
                string fecha  = date.ToString("dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                string nombre = "Movimientos De Caja Del " + fecha;

                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter         = "Archivos de Excel|*.xlsx";
                saveFileDialog.Title          = "Guardar archivo";
                saveFileDialog.FileName       = nombre;
                saveFileDialog.ShowDialog();

                if (saveFileDialog.FileName != "")
                {
                    workbook.SaveAs(saveFileDialog.FileName, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, XlSaveAsAccessMode.xlExclusive, Type.Missing, Type.Missing, Type.Missing, Type.Missing);
                    app.Quit();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("No se pudo exportar a excel los resultados", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}