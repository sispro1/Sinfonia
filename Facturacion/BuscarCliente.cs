using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Facturacion
{
    public partial class BuscarCliente : Form
    {
        public string opt = "";

        DataTable clientes = new DataTable();

        public BuscarCliente(string opt)
        {
            InitializeComponent();
            GetClientes();
            txtFiltro.TextChanged     += txtFiltro_TextChanged;
            dgClientes.CellClick      += dgClientes_CellClick;
            dgClientes.PreviewKeyDown += dgClientes_KeyPressEnter;
            this.opt = opt;
        }

        private void Seleccionar_Cliente(string rfc)
        {
            switch (opt)
            {
                //case "factura":
                //    FacturarVenta fv = Application.OpenForms.OfType<FacturarVenta>().SingleOrDefault();
                //    fv.txtRFC.Text   = rfc;
                //    this.Close();
                //    break;
                case "factura":
                case "factura4":
                    
                        FacturarVenta4 fv4 = Application.OpenForms.OfType<FacturarVenta4>().SingleOrDefault();
                        if (fv4 != null)
                        {
                            fv4.txtRFC.Text = rfc;
                        }
                        else
                        {
                            SustituirFactura fv5 = Application.OpenForms.OfType<SustituirFactura>().SingleOrDefault();
                            fv5.txtRFC.Text = rfc;
                            
                        }
                        this.Close();
                    
                    break;

                case "nota":
                    ReporteNotas rn = Application.OpenForms.OfType<ReporteNotas>().SingleOrDefault();
                    rn.txtRFC.Text  = rfc;
                    this.Close();
                    break;

                case "buscador":
                    ReporteFacturas rf = Application.OpenForms.OfType<ReporteFacturas>().SingleOrDefault();
                    rf.txtRFC.Text = rfc;
                    this.Close();
                    break;

                default:
                    MessageBox.Show("Opción no válida", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }
        }

        private void dgClientes_KeyPressEnter(object sender, PreviewKeyDownEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    int index  = dgClientes.CurrentRow.Index;
                    string rfc = dgClientes.Rows[index].Cells[0].Value.ToString();

                    Seleccionar_Cliente(rfc);

                    /*dgClientes.Rows[index].Selected = true;
                    SendKeys.Send("{UP}");*/
                }
            }
            catch (Exception)
            {
                MessageBox.Show("No se puede obtener el RFC", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                string rfc = dgClientes.Rows[e.RowIndex].Cells[0].Value.ToString();

                Seleccionar_Cliente(rfc);
            }
            catch (Exception)
            {
                MessageBox.Show("No se puede obtener el RFC", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmBuscarCliente_Load(object sender, EventArgs e)
        {
            var bmp            = new Bitmap(Facturacion.Properties.Resources.sinfonia);
            this.Icon          = Icon.FromHandle(bmp.GetHicon());
            this.ActiveControl = txtFiltro;
        }

        private void txtFiltro_TextChanged(object sender, EventArgs e)
        {
            try
            {
                clientes.DefaultView.RowFilter = "Nombre LIKE '%"+ txtFiltro.Text + "%'";
            }
            catch(Exception)
            {
                MessageBox.Show("Error en filtrado", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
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