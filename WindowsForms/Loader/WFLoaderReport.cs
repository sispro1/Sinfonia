using Reports;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsForms.Loader
{
    public partial class WFLoaderReport : Form
    {
        public delegate void delegadoRetorno(WFReporteGerencial rg);
        public event delegadoRetorno reporteCargado;
        BackgroundWorker hCodigo;
        public WFLoaderReport(int reporte)
        {
            InitializeComponent();
            crearHilo(reporte);
        }
        private void crearHilo(int r)
        {
            hCodigo = new BackgroundWorker();
            hCodigo.DoWork += new DoWorkEventHandler(cargarReporte);
            hCodigo.RunWorkerAsync(r);
            //hCodigo.ProgressChanged += new ProgressChangedEventHandler(hCodigo_ProgressChanged);
            hCodigo.RunWorkerCompleted += new RunWorkerCompletedEventHandler(hCodigo_RunWorkerCompleted);
            hCodigo.WorkerReportsProgress = true;
        }
        private void cargarReporte(object sender, DoWorkEventArgs e)
        {
            int report = (int)e.Argument;
            switch (report)
            {
                case 1: 
                    WFReporteGerencial RG = new WFReporteGerencial();
                    e.Result = RG;
                    break;
            }
        }
        void hCodigo_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            this.Close();
            reporteCargado((WFReporteGerencial)e.Result);
        }
    }
}
