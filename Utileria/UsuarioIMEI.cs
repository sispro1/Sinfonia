using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace Utileria
{
    public partial class UsuarioIMEI : Form
    {
        private string strOri = "";
        private string strNue = "";

        public UsuarioIMEI()
        {
            InitializeComponent();
            dgwDatos.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgwDatos_CellBeginEdit);
            dgwDatos.CellEndEdit   += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgwDatos_CellEndEdit);
        }

        private void UsuarioIMEI_Load(object sender, EventArgs e)
        {
            getReporte();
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

        private void dgwDatos_CellBeginEdit(object sender,DataGridViewCellCancelEventArgs e)
        {
            try
            {
                strOri = dgwDatos.CurrentCell.Value.ToString().Trim();
            }
            catch (Exception)
            {
                MessageBox.Show("No se puede editar la celda", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgwDatos_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                strNue = dgwDatos.CurrentCell.Value.ToString().Trim();

                DialogResult opc = MessageBox.Show("¿Actualizar el IMEI de " + dgwDatos.CurrentRow.Cells[3].Value.ToString() + "?", "Confirmación De Datos", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if (opc == DialogResult.OK)
                {
                    Conexion bd = new Conexion();

                    bd.Conectar();

                    SqlParameter[] param =
                    {
                        new SqlParameter("@id_usuario", dgwDatos.CurrentRow.Cells[0].Value.ToString()),
                        new SqlParameter("@imei", strNue)
                    };

                    SqlDataReader dr = bd.consulta_sp("spActualizarUsrIMEI", param);

                    dr.Read();

                    string res = dr[0].ToString();

                    bd.Cerrar();

                    if ( res == "1")
                    {
                        dgwDatos.CurrentCell.Value = strNue;
                        MessageBox.Show("Se actualizó correctamente el registro", "Confirmación De Datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        dgwDatos.CurrentCell.Value = strOri;
                        MessageBox.Show("No se actualizó el registro", "Confirmación De Datos", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    }
                }
                else
                {
                    dgwDatos.CurrentCell.Value = strOri;
                    MessageBox.Show("No se actualizó el registro", "Confirmación De Datos", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("No se puede editar la celda", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void getReporte()
        {
            Loader loader = new Loader();
            Thread lda = new Thread(loader.Abrir);
            Thread ldc = new Thread(loader.Cerrar);

            try
            {
                dgwDatos.Rows.Clear();

                Conexion bd = new Conexion();

                string sql = "SELECT usr.id_usuario,per.nombre AS 'Perfil',usr.clave AS 'Clave',usr.nombre AS 'Nombre',ISNULL(ui.imei, '') AS 'IMEI' " +
                             "FROM usuario usr INNER JOIN perfil per ON usr.id_perfil = per.id_perfil LEFT JOIN usr_imei ui ON usr.id_usuario = ui.id_usuario " +
                             "WHERE per.id_perfil IN (10, 14, 15) ORDER BY per.nombre ASC, usr.clave ASC;";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    dgwDatos.Rows.Add(
                        dr[0].ToString(),
                        dr[1].ToString(),
                        dr[2].ToString(),
                        dr[3].ToString(),
                        dr[4].ToString()
                    );
                }

                bd.Cerrar();

                foreach (DataGridViewColumn column in dgwDatos.Columns)
                {
                    column.SortMode = DataGridViewColumnSortMode.NotSortable;
                }

                for (int i = 0; i < dgwDatos.Columns.Count - 1; i++)
                {
                    dgwDatos.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }

                dgwDatos.Columns[dgwDatos.Columns.Count - 1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                for (int i = 0; i < dgwDatos.Columns.Count; i++)
                {
                    int colw                         = dgwDatos.Columns[i].Width;
                    dgwDatos.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    dgwDatos.Columns[i].Width        = colw;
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

                MessageBox.Show("No se puede obtener los datos del reporte", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmdActualizar_Click(object sender, EventArgs e)
        {
            getReporte();
        }
    }
}