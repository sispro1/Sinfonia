using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace WindowsForms.PuntoDeVenta
{
    public partial class WFProgresoProductos : Form
    {
        public WFProgresoProductos(String titulo, String style)
        {            
            InitializeComponent();
            this.Text = titulo;
            switch (style)
            {
                case "marquee":
                    pbProductos.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
                    lbProgreso.Visible = false;
                    break;
                case "blocks":
                    pbProductos.Style = System.Windows.Forms.ProgressBarStyle.Blocks;
                    break;
                case "continous":
                    pbProductos.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
                    break;
                default:
                    pbProductos.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
                    break;
            }
        }

        public void actualizar(int progreso)
        {
            pbProductos.Value = progreso;
            lbProgreso.Text = progreso + " %";

            if (progreso == 100)
            {
                Thread.Sleep(1000);
                this.Close();
            }
        }
    }
}
