using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsForms.PuntoDeVenta
{
    public class ControladorVistaPuntoDeVenta
    {
        List<Control> lstControles = new List<Control>();
        public ControladorVistaPuntoDeVenta(List<Control> lstControles)
        {
            if (lstControles != null)
            {
                this.lstControles = lstControles; 
            }
        }
        public void pintarControles()
        {
            foreach (Control control in lstControles)
            {
                control.Visible = true;
            }
        }
        public void limpiarPantalla() {
            foreach (Control control in lstControles)
            {
                control.Visible = false;
            }
        }
    }
}
