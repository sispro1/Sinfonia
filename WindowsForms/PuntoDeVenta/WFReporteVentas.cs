using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using Core.Modelos;

namespace WindowsForms.PuntoDeVenta
{
    public partial class WFVentasRegistradas : Form
    {
        public WFVentasRegistradas()
        {
            InitializeComponent();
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

        private void WFVentasRegistradas_Load(object sender, EventArgs e)
        {
            GetVentas();
            dgvDatos.Select();
            var bmp       = new Bitmap(WindowsForms.Properties.Resources.LogoSinfonia_95X95);
            this.Icon     = Icon.FromHandle(bmp.GetHicon());
            txtTotal.Text = dgvDatos.RowCount.ToString();
        }

        private void GetVentas()
        {
            try
            {
                DataTable ventas      = new DataTable();
                Conexion.SqlServer bd = new Conexion.SqlServer();

                ventas.Columns.Add("Caja");
                ventas.Columns.Add("Fecha");
                ventas.Columns.Add("Hora");
                ventas.Columns.Add("Folio");
                ventas.Columns.Add("Importe");
                ventas.Columns.Add("Forma De Pago");

                int idUsr  = Sesion.usuario.idUsuario;
                string sql = "SELECT Caja,Usuario,Fecha,Hora,Folio,'$ ' + CONVERT(VARCHAR, CONVERT(VARCHAR, CAST((SUM(importe_total))  AS MONEY), 1)) AS 'Importe', " +
                             "Forma_Pago FROM (SELECT no_caja AS 'Caja', usr.nombre AS 'Usuario', FORMAT(fecha_registro, 'dd/MM/yyyy') AS 'Fecha', " +
                             "FORMAT(fecha_registro, 'hh:mm tt') AS 'Hora', folio_venta AS 'Folio', importe_total, descripcion AS 'Forma_Pago' FROM movimiento_caja mc " +
                             "INNER JOIN forma_pago fp ON mc.id_forma_pago = fp.id_forma_pago INNER JOIN caja cj ON mc.id_caja = cj.id_caja " +
                             "INNER JOIN usuario usr ON mc.id_usuario_logueado = usr.id_usuario WHERE id_movimiento_caja_concepto IN (7,10) AND id_usuario = " + idUsr + " AND " +
                             "CONVERT(DATE, fecha_registro) = CONVERT(DATE, GETDATE())) tbl GROUP BY Caja, Usuario, Fecha, Hora, Folio, Forma_Pago ORDER BY Fecha, Hora DESC;";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    txtUsuario.Text = dr[1].ToString();
                    ventas.Rows.Add(new object[] { dr[0].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString() });
                }

                dr.Close();
                bd.Cerrar();

                dgvDatos.DataSource = ventas;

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
    }
}