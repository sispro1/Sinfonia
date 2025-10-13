using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;
using MySql.Data.MySqlClient;
using System.Threading;

namespace Utileria
{
    public partial class FrmAutorizaciones : Form
    {
        public FrmAutorizaciones()
        {
            InitializeComponent();
        }

        private void Autorizaciones_Load(object sender, EventArgs e)
        {
            GetComboBox();

            txtlimite.KeyPress       += new KeyPressEventHandler(txtlimite_KeyPress);
            dgvDatos.CellDoubleClick += dgvDatos_CellDoubleClick;

            var bmp   = new Bitmap(Utileria.Properties.Resources.sinfonia);
            this.Icon = Icon.FromHandle(bmp.GetHicon());
        }

        private void dgvDatos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                DialogResult dr = MessageBox.Show("¿Cancelar el código de autorización?", "Confirmación De Datos", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if (dr == DialogResult.OK)
                {
                    MySQL bd     = new MySQL();
                    string idExp = dgvDatos.Rows[e.RowIndex].Cells[0].Value.ToString();
                    string sql   = "UPDATE expense SET aplicado=1 WHERE expense_id=" + idExp;

                    bd.conectar();

                    MySqlDataReader rd = bd.consulta(sql);

                    dgvDatos.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Red;
                    dgvDatos.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.White;

                    rd.Close();
                    bd.cerrar();

                    MessageBox.Show("Se cancelo correctamente el código de autorización", "Confirmación De Datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("No se puede obtener cancelar la autorización", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GetComboBox()
        {
            ComboboxItem item0 = new ComboboxItem();
            ComboboxItem item1 = new ComboboxItem();
            ComboboxItem item2 = new ComboboxItem();

            item0.Text  = "Sin Aplicar";
            item0.Value = "0";
            item1.Text  = "Aplicado";
            item1.Value = "1";
            item2.Text  = "Todos";
            item2.Value = "2";

            cbEstado.Items.Add(item0);
            cbEstado.Items.Add(item1);
            cbEstado.Items.Add(item2);

            cbEstado.SelectedIndex = 2;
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

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                this.Close();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void GetCodigos(string param, string limit)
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

                MySQL bd          = new MySQL();
                DataTable codigos = new DataTable();
                bd.conectar();

                codigos.Columns.Add("expense_id");
                codigos.Columns.Add("Rol");
                codigos.Columns.Add("Usuario");
                codigos.Columns.Add("Nombre");
                codigos.Columns.Add("Correo");
                codigos.Columns.Add("Fecha");
                codigos.Columns.Add("Sucursal");
                codigos.Columns.Add("Importe");
                codigos.Columns.Add("Concepto");
                codigos.Columns.Add("Descripción");
                codigos.Columns.Add("Código");
                codigos.Columns.Add("Aplicado");

                string sql = "SELECT expense_id,rol.name AS 'Rol',user AS 'Usuario',user.name AS 'Nombre',email AS 'Correo', " +
                             "DATE_FORMAT(date_authorized,'%d/%m/%Y %h:%m %p') AS 'Fecha',sucursal.nombre AS 'Sucursal', " +
                             "amount AS 'Importe',concept AS 'Concepto',exp_description AS 'Descripcion',code AS 'Codigo'," +
                             "aplicado FROM user,rol,expense,sucursal WHERE user.rol_id = rol.rol_id AND " +
                             "user.user_id = expense.user_id AND expense.sucursal_id = sucursal.id_sucursal " + param +
                             "ORDER BY date_authorized DESC "+limit;

                MySqlDataReader rd = bd.consulta(sql);

                if ( rd.HasRows)
                {
                    while (rd.Read())
                    {
                        codigos.Rows.Add(new object[] {
                            rd.GetString(0),
                            rd.GetString(1),
                            rd.GetString(2),
                            rd.GetString(3),
                            rd.GetString(4),
                            rd.GetString(5),
                            rd.GetString(6),
                            rd.GetString(7),
                            rd.GetString(8),
                            rd.GetString(9),
                            rd.GetString(10),
                            rd.GetString(11)
                        });
                    }
                }

                rd.Close();
                bd.cerrar();

                dgvDatos.DataSource          = null;
                dgvDatos.DataSource          = codigos;
                dgvDatos.Columns[0].Visible  = false;
                dgvDatos.Columns[4].Visible  = false;
                dgvDatos.Columns[11].Visible = false;

                foreach (DataGridViewRow row in dgvDatos.Rows)
                {
                    if (Convert.ToDecimal(row.Cells[11].Value.ToString()) != 0)
                    {
                        row.DefaultCellStyle.BackColor = Color.Red;
                        row.DefaultCellStyle.ForeColor = Color.White;
                    }
                }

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

                MessageBox.Show("No se puede obtener los códigos de autorización", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmdBuscar_Click(object sender, EventArgs e)
        {
            string param = "";
            string limit = "";
            string tipo  = (cbEstado.SelectedItem as ComboboxItem).Value.ToString();


            switch (tipo)
            {
                case "0":
                    param = " AND aplicado = 0 ";
                    break;

                case "1":
                    param = " AND aplicado = 1 ";
                    break;
            }

            if (txtlimite.Text.Length > 0)
            {
                limit = " LIMIT " + txtlimite.Text;
            }

            GetCodigos(param,limit);
        }

        private void txtlimite_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }
    }
}