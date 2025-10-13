using Core.Interfaces.Monitoreo;
using Core.Modelos;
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

namespace WindowsForms.Monitoreo
{
    public partial class WFEvidenciasMonitoreo : Form
    {
        IEvMoniDetalle iEvMoniDetalle;
        List<Image> fotos;
        List<EvMonDetalle> listaDetalle;
        int idEvMon = 0;
        const int KEY_25 = 1;
        const int KEY_50 = 2;
        const int KEY_75 = 3;
        const int KEY_100 = 4;
        public WFEvidenciasMonitoreo(IEvMoniDetalle _iEvMonDetalle, int _idEvMon, string titulo)
        {
            InitializeComponent();
            this.Text = titulo;
            iEvMoniDetalle = _iEvMonDetalle;
            idEvMon = _idEvMon;
            fotos = obtenerEvidencias();
            llenarCombo();
            lblTotalFotos.Text = fotos.Count + " fotos";
        }

        private void llenarCombo(){
            Dictionary<int, string> userCache = new Dictionary<int, string>
            {
              {KEY_25, "25%"},
              {KEY_50, "50%"},
              {KEY_75, "75%"},
              {KEY_100, "100%"}
            };
            cmbZoom.DataSource = new BindingSource(userCache, null);
            cmbZoom.DisplayMember = "Value";
            cmbZoom.ValueMember = "Key";

            cmbZoom.SelectedValue = KEY_50;
        }
        private List<Image> obtenerEvidencias()
        {
            List<Image> fotos = new List<Image>();
            Result<List<EvMonDetalle>> result = iEvMoniDetalle.obtenerEvidencias(idEvMon);
            Image foto;
            if (result.isSuccess()) {
                listaDetalle = result.getResult();
                foreach (EvMonDetalle detalle in listaDetalle)
                { 
                    using (MemoryStream ms = new MemoryStream(detalle.evidencia))
                    {
                        foto = Image.FromStream(ms);
                    }
                    fotos.Add(foto);
                }
            }
            return fotos;
        }
        private void mostrarFotos(ImageList evidencias) {
            listView.Clear();
            evidencias.Images.Clear();
            evidencias.Images.AddRange(fotos.ToArray());
            for (int j = 0; j < evidencias.Images.Count; j++)
            {
                ListViewItem item = new ListViewItem();
                item.ImageIndex = j;
                item.Name = listaDetalle[j].fechaRegistro.ToString();
                item.ToolTipText = listaDetalle[j].fechaRegistro.ToString();
                item.Text = listaDetalle[j].fechaRegistro.ToString();
                listView.Items.Add(item);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            KeyValuePair<int, string> x = (KeyValuePair<int, string>)cmbZoom.SelectedItem;
            
            switch (x.Key) {
                case KEY_25:
                    listView.LargeImageList = listaEvidencias25;
                    mostrarFotos(listaEvidencias25);
                    break;
                case KEY_50:
                    listView.LargeImageList = listaEvidencias50;
                    mostrarFotos(listaEvidencias50);
                    break;
                case KEY_75:
                    listView.LargeImageList = listaEvidencias75;
                    mostrarFotos(listaEvidencias75);
                    break;
                case KEY_100:
                    listView.LargeImageList = listaEvidencias100;
                    mostrarFotos(listaEvidencias100);
                    break;
            }
        }

        private void listView_DoubleClick(object sender, EventArgs e)
        {
            int indice = listView.SelectedIndices[listView.SelectedIndices.Count - 1];
            try
            {
                ImageFormat format = ImageFormat.Png;
                SaveFileDialog saveFileDialog1 = new SaveFileDialog();

                saveFileDialog1.Filter = "Images|*.png;*.jpg";
                saveFileDialog1.FilterIndex = 2;
                saveFileDialog1.RestoreDirectory = true;

                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    string ext = System.IO.Path.GetExtension(saveFileDialog1.FileName);
                    switch (ext)
                    {
                        case ".jpg":
                            format = ImageFormat.Jpeg;
                            break;
                        case ".bmp":
                            format = ImageFormat.Bmp;
                            break;
                    }
                    Bitmap bm = new Bitmap(fotos[indice]);
                    bm.Save(saveFileDialog1.FileName, format);
                }
            }
            catch (IOException exc)
            {
                var m = exc.Message;
            }
        }
    }
}
