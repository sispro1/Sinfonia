namespace Reports
{
	partial class WFReporteAuditoriaNegativa
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			Microsoft.Reporting.WinForms.ReportDataSource reportDataSource3 = new Microsoft.Reporting.WinForms.ReportDataSource();
			Microsoft.Reporting.WinForms.ReportDataSource reportDataSource4 = new Microsoft.Reporting.WinForms.ReportDataSource();
			this.ReporteAuditoriaNegativaBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.FamiliasAuditoriaBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
			((System.ComponentModel.ISupportInitialize)(this.ReporteAuditoriaNegativaBindingSource)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.FamiliasAuditoriaBindingSource)).BeginInit();
			this.SuspendLayout();
			// 
			// ReporteAuditoriaNegativaBindingSource
			// 
			this.ReporteAuditoriaNegativaBindingSource.DataSource = typeof(Reports.ReporteAuditoriaNegativa);
			// 
			// FamiliasAuditoriaBindingSource
			// 
			this.FamiliasAuditoriaBindingSource.DataSource = typeof(Reports.FamiliasAuditoria);
			// 
			// reportViewer1
			// 
			this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
			reportDataSource3.Name = "ReporteAuditoriaNegativaDS";
			reportDataSource3.Value = this.ReporteAuditoriaNegativaBindingSource;
			reportDataSource4.Name = "FamiliasDS";
			reportDataSource4.Value = this.FamiliasAuditoriaBindingSource;
			this.reportViewer1.LocalReport.DataSources.Add(reportDataSource3);
			this.reportViewer1.LocalReport.DataSources.Add(reportDataSource4);
			this.reportViewer1.LocalReport.ReportEmbeddedResource = "Reports.ReporteAuditoriaNegativa.rdlc";
			this.reportViewer1.Location = new System.Drawing.Point(0, 0);
			this.reportViewer1.Name = "reportViewer1";
			this.reportViewer1.Size = new System.Drawing.Size(797, 400);
			this.reportViewer1.TabIndex = 0;
			this.reportViewer1.Load += new System.EventHandler(this.WFReporteAuditoriaNegativa_Load);
			// 
			// WFReporteAuditoriaNegativa
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(797, 400);
			this.Controls.Add(this.reportViewer1);
			this.MinimizeBox = false;
			this.Name = "WFReporteAuditoriaNegativa";
			this.ShowIcon = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Diferencias en costo por familia";
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			this.Load += new System.EventHandler(this.WFReporteAuditoriaNegativa_Load);
			((System.ComponentModel.ISupportInitialize)(this.ReporteAuditoriaNegativaBindingSource)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.FamiliasAuditoriaBindingSource)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
		private System.Windows.Forms.BindingSource ReporteAuditoriaNegativaBindingSource;
		private System.Windows.Forms.BindingSource FamiliasAuditoriaBindingSource;
	}
}