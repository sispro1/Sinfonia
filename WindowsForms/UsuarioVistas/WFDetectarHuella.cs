using Core.Auxiliares;
using Core.Interfaces.Permisos;
using Core.Modelos;
using Repositorio.Auxiliares;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DPUruNet;

namespace WindowsForms.UsuarioVistas
{
    public partial class WFDetectarHuella : Form
    {
        public delegate void delegadoHuella(string fmd);
        public event delegadoHuella huellaInscrita;
        IDetectorHuella detector;
        private int conteoDedos = 1;

        public WFDetectarHuella()
        {
            InitializeComponent();
        }

        private void WFGuardarHuella_Load(object sender, EventArgs e)
        {
            detector = new DetectorHuella();
            Result<EsquemaEstadoDetectorHuella> res = detector.intentarAbrir();
            if (res.isSuccess())
            {
                detector.empezarEscuchar(true);
                detector.enCapturaInfoDedo += new EventHandler<CapturaDedoArgsEvento>(huellaCapturada);
                CheckForIllegalCrossThreadCalls = false;
            }
            else
            {
                MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void huellaCapturada(object sender, EventArgs e)
        {
            try
            {
                Color orangeColor = Color.FromArgb(219, 150, 0);
                switch (conteoDedos)
                {
                    case 1:
                        //pbIntento1.Image = System.Drawing.Image.FromFile(@"..\..\Resources\fingerCheckNaranja.png");
                        pbIntento1.Image = new Bitmap(WindowsForms.Properties.Resources.fingerCheckNaranja);
                        lblDedo1.BackColor = orangeColor;
                        break;
                    case 2:
                        pbIntento2.Image = new Bitmap(WindowsForms.Properties.Resources.fingerCheckNaranja);
                        lblDedo2.BackColor = orangeColor;
                        break;
                    case 3:
                        pbIntento3.Image = new Bitmap(WindowsForms.Properties.Resources.fingerCheckNaranja);
                        lblDedo3.BackColor = orangeColor;
                        break;
                    case 4:
                        pbIntento4.Image = new Bitmap(WindowsForms.Properties.Resources.fingerCheckNaranja);
                        lblDedo4.BackColor = orangeColor;
                        MessageBox.Show("Huella registrada correctamente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        huellaInscrita(Fmd.SerializeXml(detector.obtenerHuellaInscrita()));
                        this.Close();
                        break;
                    default:
                        break;
                }
                conteoDedos++;
            }
            catch (Exception)
            {
                MessageBox.Show("Error al obtener imagen de fondo","Error De Recursos",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        private void WFDetectarHuella_FormClosing(object sender, FormClosingEventArgs e)
        {
            detector.detenerEscuchar();
            detector.Dispose();
        }

        private void WFDetectarHuella_KeyDown(object sender, KeyEventArgs e)
        {
            if((e.Control && e.KeyCode == Keys.Q) || e.KeyCode == Keys.Escape)
            { this.Close(); }
        }
    }
}
