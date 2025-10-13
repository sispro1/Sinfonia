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
    public partial class WFAvisoPV : Form
    {
        public WFAvisoPV()
        {
            InitializeComponent();
        }
        public void mostrarAviso(TipoAvisoPV tipo, String mensaje) {
            switch (tipo) {
                case TipoAvisoPV.ventaTerminada:
                    mostrarAvisoVentaTerminada(mensaje);
                    break;
                case TipoAvisoPV.ventaPorTerminal:
                    mostrarAvisoVentaTerminal(mensaje);
                    break;
            }
        }

        public void ocultarAviso() {
            this.Close();
        }
        private void mostrarAvisoVentaTerminada(string mensaje) {
            lblAviso.Text = mensaje;
            lblAviso.Refresh();

            var t = new System.Windows.Forms.Timer();
            t.Interval = 5000;
            t.Tick += (s, e) =>
            {
                t.Stop();
                this.Close();
            };
            t.Start();
            this.ShowDialog();
        }

        private void mostrarAvisoVentaTerminal(String mensaje){
            lblAviso.Text = mensaje;
            lblAviso.ForeColor = Color.IndianRed;
            this.Show();
        }
    }
    /// <summary>
    /// Enum que indica los tipos de mensajes que se pueden mostrar para el punto de venta
    /// </summary>
    public enum TipoAvisoPV
    {
        ventaTerminada,
        ventaPorTerminal
    }
}
