using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WindowsForms.PuntoDeVenta;

namespace WindowsForms.Recargas
{
    public partial class frmNumero : Form
    {
        private string clave;
        Core.Modelos.ProductoRecargas rec;

        public frmNumero(string _clave)
        {
            InitializeComponent();
            txtNum1.KeyPress += txtNum_KeyPress;
            txtNum2.KeyPress += txtNum_KeyPress;
            txtNum2.Enter    += new EventHandler(ocultar_numero);
            clave             = _clave;
        }

        private void frmNumero_Load(object sender, EventArgs e)
        {
            var bmp   = new Bitmap(WindowsForms.Properties.Resources.LogoSinfonia_95X95);
            this.Icon = Icon.FromHandle(bmp.GetHicon());
            txtNum1.Focus();
            getProducto();
        }

        private void getProducto()
        {
            try
            {
                DataTable ventas = new DataTable();
                Conexion bd      = new Conexion();

                string sql = "SELECT art.id_articulo AS 'idArt',art.clave,sku,desc_super AS 'nom',precio_venta AS 'precio', " +
                             "'' AS 'tel',0 AS 'id_recarga',prod.id_prod,0 AS 'id_MA',monto FROM recargas_prods prod " +
                             "INNER JOIN articulo art ON art.id_articulo = prod.id_articulo " +
                             "INNER JOIN articulo_precio pre ON art.id_articulo = pre.id_articulo " +
                             "WHERE no_orden = 1 AND art.clave = '" + clave + "';";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                if (dr.HasRows)
                {
                    dr.Read();

                    lblServicio.Text = dr[3].ToString();

                    rec = new Core.Modelos.ProductoRecargas(Convert.ToInt32(dr[0].ToString()), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), Convert.ToDecimal(dr[4].ToString()), dr[5].ToString(), Convert.ToInt32(dr[6].ToString()), Convert.ToInt32(dr[7].ToString()), Convert.ToInt32(dr[8].ToString()), float.Parse(dr[9].ToString()));

                    dr.Close();
                    bd.Cerrar();
                }
                else
                {
                    dr.Close();
                    bd.Cerrar();
                    MessageBox.Show("Este servicio de recarga no se encuentra disponible", "Error De Servicio", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                }
            }
            catch(Exception)
            {
                MessageBox.Show("No se pudo obtener el servicio de recarga", "Error De Servicio", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        protected void ocultar_numero(Object sender, EventArgs e)
        {
            if (txtNum1.Text.Length > 0)
            {
                txtNum1.PasswordChar = '*';
            }
            else
            {
                txtNum1.Focus();
            }
        }

        private void limpiar()
        {
            txtNum1.PasswordChar = '\0';
            txtNum1.Clear();
            txtNum2.Clear();
            txtNum1.Focus();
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

        private void txtNum_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            string num1 = txtNum1.Text;
            string num2 = txtNum2.Text;

            if (num1.Length > 0 && num2.Length > 0)
            {
                if (num1 == num2)
                {
                    if (num1.Length == 10)
                    {
                        this.Hide();

                        WFPuntoDeVenta pv = Application.OpenForms.OfType<WFPuntoDeVenta>().SingleOrDefault();
                        rec.name          = rec.name + " - " + num1;
                        rec.telefono      = num1;

                        pv.addRecargaGrid(rec);
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("La longitud del número telefónico debe ser de 10", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        limpiar();
                    }
                }
                else
                {
                    MessageBox.Show("Los números telefónicos no son iguales", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    limpiar();
                }
            }
            else
            {
                MessageBox.Show("Existen campos vacíos", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                limpiar();
            }
        }
    }
}