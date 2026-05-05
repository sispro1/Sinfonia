using Core.Modelos;
using DocumentFormat.OpenXml.Drawing.Charts;
using Profact.TimbraCFDI.Complementos.Ecc.Ecc11;
using Recargas.Modelos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Services.Description;
using System.Windows.Forms;
using WindowsForms.PuntoDeVenta;
using WindowsForms.Recargas;
using Message = System.Windows.Forms.Message;

namespace WindowsForms.PagoServicios
{
    public partial class WFPagoDeServicios : Form
    {

        infoPagoServicios rec;
        public WFPagoDeServicios()
        {
            InitializeComponent();

          //  lblAyuda.Visible = false;

            llenarDatosServicios();
            this.KeyPreview = true; // MUY importante

            // Eventos
            //this.KeyDown += WFPagoDeServicios_KeyDown;
            //this.Shown += WFVisorImagen_Shown;

            //cmbServicios.DrawMode = DrawMode.OwnerDrawFixed;
            //cmbServicios.DrawItem += new DrawItemEventHandler(cmbServicios_DrawItem);
            //cmbServicios.MeasureItem += new MeasureItemEventHandler(cmbServicios_MeasureItem);

            txtMonto.KeyPress += txtMonto_KeyPress;
            txtConfirmarMonto.KeyPress += txtConfirmarMonto_KeyPress;
            txtConfirmarMonto.TextChanged += txtConfirmarMonto_TextChanged;
        }

        private void llenarDatosServicios()
        {
            List<ServicioPago> servicios = GetServicios();

            cmbServicios.DisplayMember = "producto";
            cmbServicios.ValueMember = "idArticuloPagoServicio";
            cmbServicios.DataSource = servicios;
        }
        private List<ServicioPago> GetServicios()
        {
            
             List<ServicioPago> listaServicios = new List<ServicioPago>();

            try
            {
                Conexion bd = new Conexion();
                string sql = "select idArticuloPagoServicio,claveproducto,producto,costo from articuloPagoServicio where activo = 1 order by producto";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    ServicioPago obj = new ServicioPago();
                    obj.idArticuloPagoServicio = Convert.ToInt32(dr["idArticuloPagoServicio"].ToString());
                    obj.claveproducto = dr["claveproducto"].ToString();
                    obj.producto = dr["producto"].ToString();
                    obj.Costo = Convert.ToDecimal(dr["costo"].ToString());
                    listaServicios.Add(obj);
                }

                bd.Cerrar();
            }
            catch (Exception)
            {
                throw new Exception("No se cargaron los datos de conexión con el proveedor de servicio de recargas");
            }

            return listaServicios;
        }
        private void cmbServicios_MeasureItem(object sender, MeasureItemEventArgs e)
        {
            e.ItemHeight = 30;
        }
        private void cmbServicios_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            ServicioPago proveedor = (ServicioPago)cmbServicios.Items[e.Index];

            // Dibujar fondo
            e.DrawBackground();

            // Dibujar texto
            e.Graphics.DrawString(proveedor.producto, e.Font, Brushes.Black, e.Bounds.Left + 5, e.Bounds.Top + 5);

            // Dibujar borde
            e.DrawFocusRectangle();
        }



       

        private void cargarDatosProveedor()
        {
            throw new NotImplementedException();
        }

  
        private void cmbServicios_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbServicios.SelectedItem is ServicioPago servicioSeleccionado)
            {


                string rutaImagen = $@"C:\Ejecutable\Servicios\L{servicioSeleccionado.claveproducto}.jpg";

                if (System.IO.File.Exists(rutaImagen))
                {
                    // Liberar imagen previa para evitar error de archivo en uso
                    if (pctbox1.Image != null)
                    {
                        pctbox1.Image.Dispose();
                        pctbox1.Image = null;
                    }

                    pctbox1.Image = Image.FromFile(rutaImagen);
                    pctbox1.SizeMode = PictureBoxSizeMode.StretchImage; // ajusta la imagen al PictureBox
                }
                else
                {
                    // Si no existe la imagen, opcionalmente puedes limpiar o poner un placeholder
                    pctbox1.Image = null;
                    MessageBox.Show($"No se encontró la imagen: {rutaImagen}");
                }


                txtCosto.Text = servicioSeleccionado.Costo.ToString("C");



            }
        }
        // Backup: captura teclas a bajo nivel (útil si KeyDown falla por algún motivo)
        //protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        //{
        //    if (keyData == Keys.Escape)
        //    {
        //        this.Close();
        //        return true;
        //    }
        //    return base.ProcessCmdKey(ref msg, keyData);
        //}
      

        private void WFPagoDeServicios_KeyDown_1(object sender, KeyEventArgs e)
        {
            // Tecla ESC -> cerrar formulario
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }

            // Ctrl + I -> mostrar mensaje
            if (e.Control && e.KeyCode == Keys.I)
            {
                if (cmbServicios.SelectedItem is ServicioPago servicioSeleccionado)
                {


                    string rutaImagen = $@"C:\Ejecutable\Servicios\{servicioSeleccionado.claveproducto}.jpg";

                    if (System.IO.File.Exists(rutaImagen))
                    {
                        // Liberar imagen previa para evitar error de archivo en uso
                        WFVisorImagen visor = new WFVisorImagen(rutaImagen);
                        visor.ShowDialog();// ajusta la imagen al PictureBox
                    }
                    else
                    {

                        MessageBox.Show("No existe ayuda disponible para este Servicio");
                    }


                    txtCosto.Text = servicioSeleccionado.Costo.ToString("C");



                }
            }
        }

        private void btnPagar_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                // Lógica para recargar


                rec = obtenerDatos();
              
                int idArticulo = 0;

               // getProducto(articuloRecarga.IdArticuloRecarga);


                WFPuntoDeVenta pv = Application.OpenForms.OfType<WFPuntoDeVenta>().SingleOrDefault();
                

               // pv.addRecargaGrid(rec);
                pv.addServicioGrid(rec);
                //this.Close();



                this.Dispose();
                this.Close();
            }
        }

        private infoPagoServicios obtenerDatos()
        {
            infoPagoServicios obj=new infoPagoServicios();

            if (cmbServicios.SelectedItem is ServicioPago servicioSeleccionado)
            {


                obj.sku = servicioSeleccionado.claveproducto;
                obj.transaccion_servicio = 0;
                obj.no_autorizacion = 0;
                obj.referencia=txtReferencia.Text;
                obj.descripcion = "";
                obj.costo = servicioSeleccionado.Costo;
                obj.id_movimiento_almacen = 0;
                obj.id_producto = servicioSeleccionado.idArticuloPagoServicio;
                obj.monto = Convert.ToDecimal(txtConfirmarMonto.Text);
                obj.total=Convert.ToDecimal(txtTotal.Text);
                obj.producto = servicioSeleccionado.producto;



            }



            return obj;
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtReferencia.Text))
            {
                MessageBox.Show("Debe ingresar la referencia.");
                txtReferencia.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtMonto.Text))
            {
                MessageBox.Show("Debe ingresar el monto.");
                txtMonto.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtConfirmarMonto.Text))
            {
                MessageBox.Show("Debe confirmar el monto.");
                txtConfirmarMonto.Focus();
                return false;
            }

            if (txtMonto.Text != txtConfirmarMonto.Text)
            {
                MessageBox.Show("El monto y la confirmación no coinciden.");
                txtConfirmarMonto.Focus();
                return false;
            }

            return true;
        }

        private void txtMonto_KeyPress(object sender, KeyPressEventArgs e)
            {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            // Solo permitir un punto decimal
            if (e.KeyChar == '.' && (sender as TextBox).Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void txtConfirmarMonto_KeyPress(object sender, KeyPressEventArgs e)
        {
            txtMonto_KeyPress(sender, e);
        }

        private void txtConfirmarMonto_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtConfirmarMonto.Text, out decimal valor))
            {
                txtConfirmarMonto.TextChanged -= txtConfirmarMonto_TextChanged; // evitar bucle
                txtTotal.Text = (valor + Convert.ToDecimal(txtCosto.Text.Replace("$", ""))).ToString();
                txtConfirmarMonto.SelectionStart = txtConfirmarMonto.Text.Length; // cursor al final
                txtConfirmarMonto.TextChanged += txtConfirmarMonto_TextChanged;
            }
        }

       
    }


   
}
