using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace Reports
{
	public partial class WFReporteAuditoriaNegativa : Form
	{
		public List<FamiliasAuditoria> familias;
		public List<ReporteAuditoriaNegativa> reporteAuditoriaNegativas;
		public WFReporteAuditoriaNegativa()
		{
			InitializeComponent();
		}

		private void WFReporteAuditoriaNegativa_Load(object sender, EventArgs e)
		{
			reportViewer1.LocalReport.DataSources.Clear();

			
			reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("ReporteAuditoriaNegativaDS", reporteAuditoriaNegativas));
			reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("FamiliasDS", familias));
			
			this.reportViewer1.RefreshReport();
		}
	}
}
