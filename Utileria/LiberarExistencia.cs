using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Utileria
{
    public partial class LiberarExistencia : Form
    {
        public LiberarExistencia()
        {
            InitializeComponent();
        }

        private void LiberarExistencia_Load(object sender, EventArgs e)
        {
            GetExistencias();

            dgvDatos.CellClick      += dgvDatos_CellClick;
            dgvDatos.PreviewKeyDown += dgvDatos_KeyPressEnter;

            var bmp   = new Bitmap(Utileria.Properties.Resources.sinfonia);
            this.Icon = Icon.FromHandle(bmp.GetHicon());
        }

        private void dgvDatos_KeyPressEnter(object sender, PreviewKeyDownEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    int index = dgvDatos.CurrentRow.Index;
                    int idae  = Convert.ToInt32(dgvDatos.Rows[index].Cells[0].Value.ToString());

                    liberar_existencia(idae);

                    dgvDatos.Rows[index].Selected = true;
                    SendKeys.Send("{UP}");
                }
            }
            catch (Exception)
            {
                MessageBox.Show("No se puede obtener el movimiento a liberar", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvDatos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int idae = Convert.ToInt32(dgvDatos.Rows[e.RowIndex].Cells[0].Value.ToString());

                liberar_existencia(idae);
            }
            catch (Exception)
            {
                MessageBox.Show("No se puede obtener el movimiento a liberar", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void GetExistencias()
        {
            try
            {
                DataTable exitencias = new DataTable();
                Conexion bd          = new Conexion();

                exitencias.Columns.Add("idArtEx");
                exitencias.Columns.Add("Artículo");
                exitencias.Columns.Add("Descripción");
                exitencias.Columns.Add("Almacén");
                exitencias.Columns.Add("Existencia Actual");
                exitencias.Columns.Add("Existencia Apartado");
                exitencias.Columns.Add("Existencia Venta");
                exitencias.Columns.Add("Existencia Total");

                string sql = "SELECT ex.id_articulo_existencia,art.clave AS 'articulo',desc_super AS 'descripcion',alm.clave AS 'almacen', " +
                             "existencia_actual,existencia_apartado,existencia_venta,existencia_actual + existencia_apartado + existencia_venta " +
                             "AS 'existencia_total' FROM articulo_existencia ex INNER JOIN articulo art ON art.id_articulo = ex.id_articulo " +
                             "INNER JOIN almacen alm ON ex.id_almacen = alm.id_almacen WHERE existencia_venta != 0 OR existencia_apartado != 0 " +
                             "ORDER BY art.clave ASC";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    exitencias.Rows.Add(new object[] { dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString() });
                }

                dr.Close();
                bd.Cerrar();

                dgvDatos.DataSource         = exitencias;
                dgvDatos.Columns[0].Visible = false;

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
            }
            catch (Exception)
            {
                MessageBox.Show("No se pudo generar la consulta o tabla", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmdActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                dgvDatos.DataSource = null;
                GetExistencias();
            }
            catch (Exception)
            {
                MessageBox.Show("No se pudo generar la consulta o tabla", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void liberar_existencia(int idae)
        {
            Conexion bd = new Conexion();

            try
            {
                int index        = dgvDatos.CurrentRow.Index;
                string clave     = dgvDatos.Rows[index].Cells[1].Value.ToString();
                DialogResult opt = MessageBox.Show("¿Quiere liberar la existencia del artículo " + clave+"?", "Liberar Existencia", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (opt == DialogResult.Yes)
                {
                    string sql = "UPDATE articulo_existencia SET existencia_actual=existencia_actual+existencia_apartado+existencia_venta, existencia_apartado=0, existencia_venta=0 WHERE id_articulo_existencia=" + idae.ToString();

                    bd.Conectar();
                    bd.Begin();
                    bd.Command(sql);
                    bd.Consulta();
                    bd.Commit();
                    bd.Cerrar();

                    dgvDatos.DataSource = null;

                    GetExistencias();

                    MessageBox.Show("Se libero correctamente la existencia", "Liberación Correcta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception)
            {
                bd.Rollback();
                bd.Cerrar();

                MessageBox.Show("No se pudo liberar la existencia", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}