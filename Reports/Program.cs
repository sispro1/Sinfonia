using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Reports
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new WFReporteRetiro());
            //Application.Run(new Form1());
            //Application.Run(new WFReporteCompra());
            //Application.Run(new WFReporteListaPrecios());
            //Application.Run(new WFReporteFormasDePago());
            //Application.Run(new WFReporteGerencial());
            //Application.Run(new WFReportePromociones());
            //Application.Run(new WFReporteVentaUtilidad());
            //Application.Run(new WFReporteRecarga());
            //Application.Run(new WFReporteVenta());
            //Application.Run(new WFReporteRetiro());
            Application.Run(new WFReporteExistencias());
        }
    }
}
