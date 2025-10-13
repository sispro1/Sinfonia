using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsForms.PuntoDeVenta;

namespace WindowsForms.Recargas
{
    public partial class WFRecargasNuevo : Form
    {

        List<ArticuloRecargas> listaArticulos =null;
        ArticuloRecargas articuloRecarga = null;
        Core.Modelos.ProductoRecargas rec;

        public WFRecargasNuevo()
        {
            InitializeComponent();
            listaArticulos= new List<ArticuloRecargas>();

            articuloRecarga=new ArticuloRecargas();
            LlenarComboBoxProveedor();

            comboBoxProveedor.DrawMode = DrawMode.OwnerDrawFixed;
            comboBoxProveedor.DrawItem += new DrawItemEventHandler(comboBoxProveedor_DrawItem);
            comboBoxProveedor.MeasureItem += new MeasureItemEventHandler(comboBoxProveedor_MeasureItem);

            ConfigurarEventosTextBox();
        }

        private void LlenarComboBoxProveedor()
        {
            List<ProvedorRecargas> proveedores = GetProveedorRecargas();

            comboBoxProveedor.DisplayMember = "NombreProveedor";
            comboBoxProveedor.ValueMember = "IdProvedorRecargas";
            comboBoxProveedor.DataSource = proveedores;
        }

        // Evento para medir el tamaño de los elementos
        private void comboBoxProveedor_MeasureItem(object sender, MeasureItemEventArgs e)
        {
            e.ItemHeight = 30; // Ajustar la altura del ítem
        }

        // Evento para dibujar los elementos
        private void comboBoxProveedor_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            ProvedorRecargas proveedor = (ProvedorRecargas)comboBoxProveedor.Items[e.Index];

            // Dibujar fondo
            e.DrawBackground();

            // Dibujar texto
            e.Graphics.DrawString(proveedor.NombreProveedor, e.Font, Brushes.Black, e.Bounds.Left + 5, e.Bounds.Top + 5);

            // Dibujar borde
            e.DrawFocusRectangle();
        }

        private void ComboBoxProveedor_SelectedIndexChanged(object sender, EventArgs e)
        {

                if (comboBoxProveedor.SelectedItem != null)
                {
                    int idProveedorSeleccionado = (int)comboBoxProveedor.SelectedValue;
                //MessageBox.Show("ID del Proveedor Seleccionado: " + idProveedorSeleccionado);

                // Obtener los artículos de recarga para el proveedor seleccionado
                listaArticulos = GetArticuloRecargas(idProveedorSeleccionado);

                    // Llenar el panel de montos con los artículos obtenidos
                    LlenarPanelMontos(listaArticulos);
                //panelMontos.Focus();
            }

        }

    

        private Button botonConFoco = null; // Mantener referencia al botón que tiene el foco

        private void LlenarPanelMontos(List<ArticuloRecargas> articulos)
        {
            panelMontos.Controls.Clear();

            // Ordenar la lista de artículos por el importe
            articulos.Sort((x, y) => x.Importe.CompareTo(y.Importe));

            int cantidad= articulos.Count;

           

            int numColumns = cantidad>=15?5:4; // Número de columnas de botones (puedes ajustar esto según tus necesidades)
            int buttonWidth = panelMontos.Width / numColumns - 10; // Ancho del botón
            int buttonHeight = 50; // Altura fija del botón (puedes ajustar esto según tus necesidades)

            foreach (var articulo in articulos)
            {
                Button buttonMonto = new Button();
                buttonMonto.Text = $"${articulo.Importe}";
                buttonMonto.Tag = articulo.IdArticuloRecarga; // Asignar el ID del artículo al botón

                // Establecer el tamaño del botón
                buttonMonto.Size = new Size(buttonWidth, buttonHeight);
                //buttonMonto.TabStop = true; // Asegurar que el botón puede recibir foco
                //buttonMonto.TabIndex = articulos.IndexOf(articulo); // Establecer el índice de tabulación

                buttonMonto.BackColor = Color.Orange;
                buttonMonto.ForeColor = Color.White;
                buttonMonto.Font = new Font(buttonMonto.Font.Name, buttonMonto.Font.Size, FontStyle.Bold);

                // Cambiar el estilo del botón seleccionado y pasar el monto al campo textBoxNumero
                //buttonMonto.Click += (s, ea) => {
                //    foreach (Button btn in panelMontos.Controls)
                //    {
                //        //btn.BackColor = SystemColors.Control;
                //        buttonMonto.BackColor = Color.Orange;
                //        buttonMonto.ForeColor = Color.White;
                //    }
                //    buttonMonto.BackColor = Color.LightBlue;
                //    buttonMonto.ForeColor = Color.Black;
                //    //buttonMonto.Font = ; 
                //    //textBoxNumero1.Text = articulo.Importe.ToString();
                //    textBoxNumero1.Focus();
                //};


                //buttonMonto.KeyDown += (s, ea) => {

                //    if (ea.KeyCode == Keys.Enter)
                //    {
                //        foreach (Button btn in panelMontos.Controls)
                //        {
                //            //btn.BackColor = SystemColors.Control;
                //            buttonMonto.BackColor = Color.Orange;
                //            buttonMonto.ForeColor = Color.White;
                //        }
                //        buttonMonto.BackColor = Color.LightBlue;
                //        buttonMonto.ForeColor = Color.Black;
                //        //buttonMonto.Font = ; 
                //        //textBoxNumero1.Text = articulo.Importe.ToString();
                //        textBoxNumero1.Focus();
                //    }

                //    };


                // Evento GotFocus para detectar cuando el botón recibe el foco
                //buttonMonto.GotFocus += (s, ea) => {
                //    if (botonConFoco != buttonMonto)
                //    {
                //        botonConFoco = buttonMonto; // Actualizar el botón con foco
                //        //MessageBox.Show($"El botón con ID: {buttonMonto.Tag} y Monto: ${articulo.Importe} tiene el foco.");
                //        textBoxDescripcion.Text = articulo.Producto;
                //    }
                //};

                panelMontos.Controls.Add(buttonMonto);
            }
        }


 
        private void ButtonRecargar_Click(object sender, EventArgs e)
        {
            if (ValidarNumero())
            {
                // Lógica para recargar

                VariablesGlobales.articuloRecarga = articuloRecarga;



                int idArticulo = 0;

                    getProducto(articuloRecarga.IdArticuloRecarga);


                    WFPuntoDeVenta pv = Application.OpenForms.OfType<WFPuntoDeVenta>().SingleOrDefault();
                    rec.name = rec.name + " - " + textBoxNumero1.Text;
                    rec.telefono = textBoxNumero1.Text;

                    pv.addRecargaGrid(rec);
                    //this.Close();


              
                this.Dispose();
                this.Close();
            }
        }

        private void getProducto(int id_articulo)
        {
            try
            {
                DataTable ventas = new DataTable();
                Conexion bd = new Conexion();

                string sql = "SELECT art.id_articulo AS 'idArt',art.clave,ar.ClaveProducto,ar.Producto AS 'nom',precio_venta AS 'precio', '' AS 'tel',0 AS 'id_recarga',ar.idArticuloRecarga,0 AS 'id_MA',ar.importe FROM relacionProductoRecargaArticulo rel INNER JOIN articulo art ON rel.idArticulo = art.id_articulo inner join articuloRecargas ar on rel.idArticuloRecarga=ar.idArticuloRecarga INNER JOIN articulo_precio pre ON art.id_articulo = pre.id_articulo WHERE no_orden = 1 AND ar.idArticuloRecarga=" + id_articulo;

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                if (dr.HasRows)
                {
                    dr.Read();

                    //lblServicio.Text = dr[3].ToString();

                    rec = new Core.Modelos.ProductoRecargas(Convert.ToInt32(dr[0].ToString()), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), Convert.ToDecimal(dr[4].ToString()), dr[5].ToString(), Convert.ToInt32(dr[6].ToString()), Convert.ToInt32(dr[7].ToString()), Convert.ToInt32(dr[8].ToString()), float.Parse(dr[9].ToString()));

                    //dr.Close();
                    //bd.Cerrar();
                }
                else
                {
                    dr.Close();
                    bd.Cerrar();
                    MessageBox.Show("Este servicio de recarga no se encuentra disponible", "Error De Servicio", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("No se pudo obtener el servicio de recarga", "Error De Servicio", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void TextBoxNumero_TextChanged(object sender, EventArgs e)
        {
            // Mantener solo caracteres numéricos
            if (!System.Text.RegularExpressions.Regex.IsMatch(textBoxNumero1.Text, @"^\d*$"))
            {
                textBoxNumero1.Text = System.Text.RegularExpressions.Regex.Replace(textBoxNumero1.Text, @"\D", "");
            }
        }


        private void TextBoxNumero2_TextChanged(object sender, EventArgs e)
        {
            // Mantener solo caracteres numéricos
            if (!System.Text.RegularExpressions.Regex.IsMatch(textBoxNumero1.Text, @"^\d*$"))
            {
                textBoxNumero2.Text = System.Text.RegularExpressions.Regex.Replace(textBoxNumero1.Text, @"\D", "");
            }
        }



        private void ButtonCancelar_Click(object sender, EventArgs e)
        {
            comboBoxProveedor.SelectedIndex = -1;
            panelMontos.Controls.Clear();
            textBoxNumero1.Clear();
            textBoxNumero2.Clear();
            articuloRecarga = null;

            this.Close();
            
        }


        private bool ValidarNumero()
        {
            string numero = textBoxNumero1.Text;
            string numero2 = textBoxNumero2.Text;

            // Verificar que no esté vacío
            if (string.IsNullOrWhiteSpace(numero))
            {
                MessageBox.Show("El campo número no puede estar vacío.");
                return false;
            }

            // Verificar que solo contenga números
            if (!System.Text.RegularExpressions.Regex.IsMatch(numero, @"^\d+$"))
            {
                MessageBox.Show("El campo número solo debe contener números.");
                return false;
            }

            // Verificar la longitud de 10 caracteres
            if (numero.Length != 10)
            {
                MessageBox.Show("El número debe tener una longitud de 10 caracteres.");
                return false;
            }



            // Verificar que no esté vacío
            if (string.IsNullOrWhiteSpace(numero2))
            {
                MessageBox.Show("El campo número no puede estar vacío.");
                return false;
            }

            // Verificar que solo contenga números
            if (!System.Text.RegularExpressions.Regex.IsMatch(numero2, @"^\d+$"))
            {
                MessageBox.Show("El campo número solo debe contener números.");
                return false;
            }

            // Verificar la longitud de 10 caracteres
            if (numero2.Length != 10)
            {
                MessageBox.Show("El número debe tener una longitud de 10 caracteres.");
                return false;
            }


            if (numero != numero2)
            {
                MessageBox.Show("Ambos Numeros Deben ser Iguales");
                return false;
            }

            return true;
        }



 
        private void ConfigurarEventosTextBox()
        {
            // Configurar eventos de foco para los TextBox
            textBoxNumero1.GotFocus += new EventHandler(this.TextBoxNumero1_GotFocus);
            textBoxNumero2.GotFocus += new EventHandler(this.TextBoxNumero2_GotFocus);
            textBox3.Leave += new EventHandler(this.TextBox3_Leave);
            textBox3.KeyDown += new KeyEventHandler(this.TextBox3_KeyDown);
            textBoxNumero1.Enabled = false;
            textBoxNumero2.Enabled = false;
        }

        private void TextBox3_Leave(object sender, EventArgs e)
        {
            BuscarArticuloPorMonto();
        }

        private void TextBox3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; 
                BuscarArticuloPorMonto();
            }
        }

        private void TextBoxNumero1_GotFocus(object sender, EventArgs e)
        {
            // Regresar el textBoxNumero1 a modo texto normal
            textBoxNumero1.UseSystemPasswordChar = false;
        }

        private void TextBoxNumero2_GotFocus(object sender, EventArgs e)
        {
            // Cambiar el textBoxNumero1 a modo contraseña
            textBoxNumero1.UseSystemPasswordChar = true;
        }




        public List<ProvedorRecargas> GetProveedorRecargas()
        {
            List<ProvedorRecargas> listaProveedores = new List<ProvedorRecargas>();

            try
            {
                Conexion bd = new Conexion();
                string sql = "SELECT idProvedorRecargas, nombreProveedor, activo FROM provedorRecargas where activo=1;";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    ProvedorRecargas obj = new ProvedorRecargas();
                    obj.IdProvedorRecargas = Convert.ToInt32(dr["idProvedorRecargas"].ToString());
                    obj.NombreProveedor = dr["nombreProveedor"].ToString();
                    obj.Activo = Convert.ToBoolean(dr["activo"].ToString());
                    listaProveedores.Add(obj);
                }

                bd.Cerrar();
            }
            catch (Exception)
            {
                throw new Exception("No se cargaron los datos de conexión con el proveedor de servicio de recargas");
            }

            return listaProveedores;
        }



        /**/



       

        private void BuscarArticuloPorMonto()
        {
            if (decimal.TryParse(textBox3.Text, out decimal montoBuscado))
            {
                articuloRecarga = listaArticulos.SingleOrDefault(articulo => articulo.Importe == montoBuscado);

                if (articuloRecarga != null)
                {
                    
                    textBoxNumero1.Enabled = true;
                    textBoxNumero2.Enabled = true;
                    textBoxDescripcion.Text = articuloRecarga.Producto;
                    textBoxNumero1.Focus();

                    foreach (Button btn in panelMontos.Controls)
                    {
                        if (Convert.ToInt32(btn.Tag) == articuloRecarga.IdArticuloRecarga)
                        {
                            //btn.BackColor = SystemColors.Control;
                            btn.BackColor = Color.LightBlue;
                            btn.ForeColor = Color.Black;
                        }
                    }

                    //MessageBox.Show($"ID: {articuloEncontrado.IdArticuloRecarga}, Monto: {articuloEncontrado.Importe}");
                }
                else
                {
                    MessageBox.Show("No se encontró ningún artículo con el monto especificado.");
                    textBoxNumero1.Enabled = false;
                    textBoxNumero2.Enabled = false;
                    textBox3.Text = "";
                    textBox3.Focus();
                }
            }
            else
            {
                MessageBox.Show("Por favor, ingrese un monto válido.");
                textBoxNumero1.Enabled = false;
                textBoxNumero2.Enabled = false;
                textBox3.Text = "";
                //textBox3.Focus();
            }
        }



        /**/





        public List<ArticuloRecargas> GetArticuloRecargas(int idProvedorRecargas)
        {
            List<ArticuloRecargas> listaArticulos = new List<ArticuloRecargas>();

            try
            {
                Conexion bd = new Conexion();
                string sql = "SELECT idArticuloRecarga, idProvedorRecargas, Servicio, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima " +
                             "FROM articuloRecargas " +
                             "WHERE idProvedorRecargas = @idProvedorRecargas;";

                bd.Conectar();

                SqlCommand cmd = new SqlCommand(sql, bd.con);
                cmd.Parameters.AddWithValue("@idProvedorRecargas", idProvedorRecargas);

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    ArticuloRecargas obj = new ArticuloRecargas();
                    obj.IdArticuloRecarga = Convert.ToInt32(dr["idArticuloRecarga"].ToString());
                    obj.IdProvedorRecargas = Convert.ToInt32(dr["idProvedorRecargas"].ToString());
                    obj.Servicio = dr["Servicio"].ToString();
                    obj.ClaveProducto = dr["ClaveProducto"].ToString();
                    obj.Producto = dr["Producto"].ToString();
                    obj.Importe = Convert.ToDecimal(dr["importe"].ToString());
                    obj.MaxImporte = Convert.ToDecimal(dr["MaxImporte"].ToString());
                    obj.Costo = Convert.ToDecimal(dr["Costo"].ToString());
                    obj.TipoReferencia = dr["TipoReferencia"].ToString();
                    obj.Regex = dr["Regex"].ToString();
                    obj.LongitudMaxima = Convert.ToInt32(dr["LongitudMaxima"].ToString());
                    listaArticulos.Add(obj);
                }

                bd.Cerrar();
            }
            catch (Exception)
            {
                throw new Exception("No se cargaron los datos de los artículos de recarga");
            }

            return listaArticulos;
        }



        public RelacionProductoRecargaArticulo GetRelacionProductoRecargaArticulo(int idArticuloRecarga)
        {
            RelacionProductoRecargaArticulo obj = null;

            try
            {
                Conexion bd = new Conexion();
                string sql = "SELECT TOP 1 idProductoRecargaArticulo, idArticuloRecarga, idArticulo " +
                             "FROM relacionProductoRecargaArticulo " +
                             "WHERE idArticuloRecarga = @idArticuloRecarga;";

                bd.Conectar();

                SqlCommand cmd = new SqlCommand(sql, bd.con);
                cmd.Parameters.AddWithValue("@idArticuloRecarga", idArticuloRecarga);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    obj = new RelacionProductoRecargaArticulo();
                    obj.IdProductoRecargaArticulo = Convert.ToInt32(dr["idProductoRecargaArticulo"].ToString());
                    obj.IdArticuloRecarga = Convert.ToInt32(dr["idArticuloRecarga"].ToString());
                    obj.IdArticulo = Convert.ToInt32(dr["idArticulo"].ToString());
                }

                bd.Cerrar();
            }
            catch (Exception)
            {
                throw new Exception("No se cargaron los datos de la relación de productos de recarga");
            }

            return obj;
        }

        private void textBoxNumero1_Enter(object sender, EventArgs e)
        {
            textBoxNumero2.Focus();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void WFRecargasNuevo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) { 
                DialogResult result = MessageBox.Show("¿Está seguro de que desea cerrar la ventana?", "Confirmar cierre", MessageBoxButtons.YesNo, MessageBoxIcon.Question); 
                if (result == DialogResult.Yes) { 
                    this.Close(); 
                } 
            }
        }

        //private void buscarArticuloPorMonto()
        //{
        //    decimal montoBuscado = 100; // Monto que estás buscando
        //    ArticuloRecargas articuloEncontrado = listaArticulos.SingleOrDefault(articulo => articulo.Importe == montoBuscado);

        //    if (articuloEncontrado != null)
        //    {

        //    }
        //    else
        //    {
        //        MessageBox.Show("Ingresa un monto Valido.");
        //    }

        //}

        //private bool ValidarMonto()
        //{


        //    // Verificar que no esté vacío
        //    if (string.IsNullOrWhiteSpace(textBox3.Text))
        //    {
        //        MessageBox.Show("El campo número no puede estar vacío.");
        //        return false;
        //    }

        //    // Verificar que solo contenga números
        //    if (!System.Text.RegularExpressions.Regex.IsMatch(textBox3.Text, @"^\d+$"))
        //    {
        //        MessageBox.Show("El campo número solo debe contener números.");
        //        return false;
        //    }

        //    // Verificar la longitud de 10 caracteres


        //    return true;
        //}
    }

    public class ProvedorRecargas
    {
        public int IdProvedorRecargas { get; set; }
        public string NombreProveedor { get; set; }
        public bool Activo { get; set; }
    }

    public class ArticuloRecargas
    {
        public int IdArticuloRecarga { get; set; }
        public int IdProvedorRecargas { get; set; }
        public string Servicio { get; set; }
        public string ClaveProducto { get; set; }
        public string Producto { get; set; }
        public decimal Importe { get; set; }
        public decimal MaxImporte { get; set; }
        public decimal Costo { get; set; }
        public string TipoReferencia { get; set; }
        public string Regex { get; set; }
        public int LongitudMaxima { get; set; }
    }

    public class RelacionProductoRecargaArticulo
    {
        public int IdProductoRecargaArticulo { get; set; }
        public int IdArticuloRecarga { get; set; }
        public int IdArticulo { get; set; }
    }




public class RoundButton : Button
    {
        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics graphics = pevent.Graphics;
            Pen pen = new Pen(Color.Transparent, 0);

            Rectangle rect = this.ClientRectangle;
            Rectangle rectInner = rect;
            rectInner.Inflate(-1, -1);          
            int diameter = 20;

            GraphicsPath path = new GraphicsPath();
            path.AddArc(rect.Left, rect.Top, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Top, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.Left, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            this.Region = new Region(path);
            graphics.DrawPath(pen, path);
            base.OnPaint(pevent);
        }

        
    }


















}










//[STAThread]
//public static void Main()
//{
//    Application.EnableVisualStyles();
//    Application.SetCompatibleTextRenderingDefault(false);
//    Application.Run(new FormRecargas());
//}

