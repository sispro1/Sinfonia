using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsForms.PuntoDeVenta
{
    public partial class WFVentaTerminada : Form
    {
        public WFVentaTerminada(decimal cambio)
        {
            InitializeComponent();
            if (cambio < 0)
            {
                cambio *= -1;
                lblMensaje.Text = "Venta Terminada\n Cambio: " + cambio.ToString("C");
            }
            var t = new System.Windows.Forms.Timer();
            t.Interval = 2000;
            t.Tick += (s, e) =>
            {
                t.Stop();
                this.Close();
            };
            t.Start();
        }
    }
}
