using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Reportes
{
    public partial class PromocionDetalle : Form
    {
        private string idProm;

        public PromocionDetalle(string idProm)
        {
            InitializeComponent();

            this.idProm = idProm;
        }

        private void PromocionDetalle_Load(object sender, EventArgs e)
        {
            var bmp   = new Bitmap(Reportes.Properties.Resources.sinfonia);
            this.Icon = System.Drawing.Icon.FromHandle(bmp.GetHicon());

            Consultar();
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

        private void Consultar()
        {
            try
            {
                dgResultado.Rows.Clear();
                dgResultado.Columns.Clear();

                dgResultado.Columns.Add("Clave", "Clave");
                dgResultado.Columns.Add("Articulo", "Artículo");
                dgResultado.Columns.Add("Cantidad", "Cantidad");
                dgResultado.Columns.Add("Unidad", "Unidad");

                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "SELECT pt.descripcion AS 'Tipo',pcd.descripcion AS 'Condicion',pc.clave AS 'Clave',pc.descripcion AS 'Articulo', " +
                             "ISNULL(pc.cantidad, (SELECT cantidad FROM promocion WHERE clave = pro.clave)) AS 'Cantidad',umc.descripcion AS 'Unidad' " +
                             "FROM promocion pro INNER JOIN promocion_tipo pt ON pro.id_promocion_tipo = pt.id_promocion_tipo " +
                             "INNER JOIN promocion_condicion pcd ON pro.id_promocion_condicion = pcd.id_promocion_condicion " +
                             "INNER JOIN promocion_compra pc ON pro.id_promocion = pc.id_promocion " +
                             "INNER JOIN unidad_medida umc ON pc.id_unidad_medida = umc.id_unidad_medida WHERE pro.id_promocion = " + idProm;

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    txtTipo.Text      = dr[0].ToString();
                    txtCondicion.Text = dr[1].ToString();

                    dgResultado.Rows.Add(
                        dr[2].ToString(),
                        dr[3].ToString(),
                        dr[4].ToString(),
                        dr[5].ToString()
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
            }
            catch (Exception)
            {
                MessageBox.Show("No se pudo generar la consulta o tabla", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}