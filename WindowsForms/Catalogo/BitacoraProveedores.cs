using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FunGenerales;
using System.Data.SqlClient;
using Gma.QrCodeNet.Encoding;
using Gma.QrCodeNet.Encoding.Windows.Render;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Web.Services.Description;
using Core.Auxiliares;


namespace WindowsForms.Catalogo
{
    public partial class BitacoraProveedores : Form
    {
        SqlDataReader TB, TD;



        string qr1 = "?re=";
        string qr2 = "&tt=";
        string qr3 = "&id=";


        private String rfcProveedor = "";
        int id_Proveedor = 0;
        int id_datos_Facturacion = 0;
        String claveProvedor = "";
        String Totalqr = "";

        private String importe = "";
        private String folioFiscal = "";

        public BitacoraProveedores()
        {
            InitializeComponent();
        }

        private void BitacoraProveedores_Load(object sender, EventArgs e)
        {
            this.CenterToScreen();
            Variables.CadCon = Core.Auxiliares.CadenaConexionBD.obtenerCadenaConexion();

            BD.FCombo(cmbProveedores, "select nombre from proveedor order by clave asc");

            txtNombre.Enabled = false;
            txtClave.Enabled = false;
            txtRFC.Enabled = false;
            txtImporte.Enabled = false;
            txtFolioFiscal.Enabled = false;

        }

        private void cmbProveedores_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!cmbProveedores.Text.Equals(""))
            {
                
                txtNombre.Text = cmbProveedores.Text.ToString();

                TB = BD.Tabla("select id_proveedor,id_datos_facturacion from proveedor where nombre='" + cmbProveedores.Text + "' order by clave asc");
                TB.Read();
                id_Proveedor = Convert.ToInt32(TB.GetValue(0));
                id_datos_Facturacion = Convert.ToInt32(TB.GetValue(1));


                TB = BD.Tabla("select clave from proveedor where id_proveedor='" + id_Proveedor + "' order by clave asc");
                TB.Read();
                claveProvedor = Convert.ToString(TB.GetValue(0));

                txtClave.Text = Convert.ToString(claveProvedor);

                TB = BD.Tabla("select rfc from datos_facturacion where id_datos_facturacion ='" + id_datos_Facturacion + "' order by 1 asc");
                TB.Read();
                rfcProveedor = Convert.ToString(TB.GetValue(0));
                txtRFC.Text = rfcProveedor;                
            }

            txtImporte.Enabled = true;
            txtFolioFiscal.Enabled = true;

            Totalqr =Convert.ToString(qr1 + rfcProveedor + qr2 + importe + qr3 + folioFiscal);
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtClave.Clear();
            txtRFC.Clear();
            txtImporte.Clear();
            txtFolioFiscal.Clear();
            panelQr.Visible = false;
            cmbProveedores.Text = "";

        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            dgRegistro.Rows.Clear();
            TB = BD.Tabla("SELECT DISTINCT id, Fecha_entrada,Nombre_porveedor,Clave_proveedor,Numero_Factura,observaciones FROM bitacora_proveedor");

            while (TB.Read())
            {

                dgRegistro.Rows.Add(TB.GetValue(1).ToString(), TB.GetValue(2), TB.GetValue(3), TB.GetValue(4), TB.GetValue(5).ToString());
            }

        }

        private void btnGenerar_Click_1(object sender, EventArgs e)

        {
            panelQr.Visible = true;

            folioFiscal = Convert.ToString(txtFolioFiscal.Text);
            importe = Convert.ToString(txtImporte.Text);

            Totalqr = Convert.ToString(qr1 + rfcProveedor + qr2 + importe + qr3 + folioFiscal);

            QrEncoder qrEncoder = new QrEncoder(ErrorCorrectionLevel.H);
            QrCode qrCode = new QrCode();
            qrEncoder.TryEncode(Totalqr, out qrCode);
            GraphicsRenderer renderer = new GraphicsRenderer(new FixedCodeSize(400,QuietZoneModules.Zero),Brushes.Black,Brushes.AliceBlue);
            MemoryStream ms = new MemoryStream();

            renderer.WriteToStream(qrCode.Matrix,ImageFormat.Png,ms);
            var imagenTemporal = new Bitmap(ms);
            var imagen = new Bitmap(imagenTemporal,new Size(new Point(193,195)));
            panelQr.BackgroundImage = imagen;

            txtImporte.Enabled = false;
            txtFolioFiscal.Enabled = false;
        }
    }
}
