using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Reportes
{
    public partial class frmBuscarCliente : Form
    {
        DataTable clientes = new DataTable();

        public frmBuscarCliente()
        {
            InitializeComponent();
            GetClientes();
            txtFiltro.TextChanged += txtFiltro_TextChanged;
            dgClientes.CellClick += dgClientes_CellClick;
            dgClientes.PreviewKeyDown += dgClientes_KeyPressEnter;
        }

        private void dgClientes_KeyPressEnter(object sender, PreviewKeyDownEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    int index  = dgClientes.CurrentRow.Index;
                    string rfc = dgClientes.Rows[index].Cells[0].Value.ToString();
                    facturacionTimbrada ft = Application.OpenForms.OfType<facturacionTimbrada>().SingleOrDefault();
                    ft.txtRFC.Text = rfc;

                    //dgClientes.CurrentCell = dgClientes.Rows[index].Cells[0];
                    dgClientes.Rows[index].Selected = true;
                    SendKeys.Send("{UP}");

                    this.Close();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("No se puede obtener el RFC", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmBuscarCliente_Load(object sender, EventArgs e)
        {
            var bmp   = new Bitmap(Reportes.Properties.Resources.sinfonia);
            this.Icon = Icon.FromHandle(bmp.GetHicon());
            this.ActiveControl = txtFiltro;
        }

        private void dgClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                string rfc = dgClientes.Rows[e.RowIndex].Cells[0].Value.ToString();
                facturacionTimbrada ft = Application.OpenForms.OfType<facturacionTimbrada>().SingleOrDefault();
                ft.txtRFC.Text = rfc;

                this.Close();
            }
            catch (Exception)
            {
                MessageBox.Show("No se puede obtener el RFC", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtFiltro_TextChanged(object sender, EventArgs e)
        {
            try
            {
                clientes.DefaultView.RowFilter = "Nombre LIKE '%"+ txtFiltro.Text + "%'";
            }
            catch(Exception)
            {
                MessageBox.Show("Error en filtrado");
            }
        }

        private void GetClientes()
        {
            try
            {
                clientes.Columns.Add("RFC");
                clientes.Columns.Add("Nombre");

                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "SELECT rfc,razon_social FROM cliente,datos_facturacion WHERE " +
                             "cliente.id_datos_facturacion = datos_facturacion.id_datos_facturacion " +
                             "AND activo = 1 ORDER BY razon_social ASC;";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    clientes.Rows.Add(new object[] { dr[0].ToString(), dr[1].ToString() });
                }

                bd.Cerrar();

                dgClientes.DataSource = clientes;
            }
            catch (Exception)
            {
                MessageBox.Show("No se pudo generar la consulta o tabla", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if(keyData == Keys.Escape)
            {
                this.Close();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}