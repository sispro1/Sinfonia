using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsForms.PagoServicios
{
    public partial class WFVisorImagen : Form
    {
        public WFVisorImagen(string rutaImagen)
        {
            InitializeComponent();


            // Ajustes del formulario
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized; // que ocupe toda la pantalla
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            // Crear el PictureBox
            PictureBox pctImagen = new PictureBox();
            pctImagen.Dock = DockStyle.Fill; // que abarque todo el form
            pctImagen.SizeMode = PictureBoxSizeMode.Zoom; // ajusta sin deformar la imagen

            if (System.IO.File.Exists(rutaImagen))
            {
                pctImagen.Image = Image.FromFile(rutaImagen);
            }
            else
            {
                MessageBox.Show("No se encontró la imagen: " + rutaImagen);
            }

            // Agregar el PictureBox al formulario
            this.Controls.Add(pctImagen);
        }

        private void WFVisorImagen_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }
    }
}
