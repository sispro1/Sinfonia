using Gma.QrCodeNet.Encoding;
using Gma.QrCodeNet.Encoding.Windows.Render;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsForms.MovimientosAlmacen
{
    public partial class WFQR : Form
    {
        public string Folio;
        public WFQR(string _Folio)
        {
            InitializeComponent();
            this.Folio = _Folio;
        }

        private void WFQR_Load(object sender, EventArgs e)
        {

            
            QrEncoder qrEncoder = new QrEncoder(ErrorCorrectionLevel.L);
            QrCode qrCode = new QrCode();
            qrEncoder.TryEncode(Folio, out qrCode);
            GraphicsRenderer renderer = new GraphicsRenderer(new FixedCodeSize(400, QuietZoneModules.Zero), Brushes.Black, Brushes.AliceBlue);
            MemoryStream ms = new MemoryStream();

            renderer.WriteToStream(qrCode.Matrix, ImageFormat.Png, ms);
            var imagenTemporal = new Bitmap(ms);
            var imagen = new Bitmap(imagenTemporal, new Size((Point)pictureBox1.Size));
            pictureBox1.Image = imagen;


        }
    }
}
