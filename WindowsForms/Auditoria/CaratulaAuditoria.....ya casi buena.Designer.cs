namespace WindowsForms.Auditoria
{
	partial class CaratulaAuditoria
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
			Microsoft.Reporting.WinForms.ReportDataSource reportDataSource1 = new Microsoft.Reporting.WinForms.ReportDataSource();
			this.rvReporte = new Microsoft.Reporting.WinForms.ReportViewer();
			this.DatosCaratulaBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.datosCaratulaBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
			((System.ComponentModel.ISupportInitialize)(this.DatosCaratulaBindingSource)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.datosCaratulaBindingSource1)).BeginInit();
			this.SuspendLayout();
			// 
			// rvReporte
			// 
			this.rvReporte.DocumentMapWidth = 8;
			reportDataSource1.Name = "DataSetAuditoria";
			reportDataSource1.Value = this.DatosCaratulaBindingSource;
			this.rvReporte.LocalReport.DataSources.Add(reportDataSource1);
			this.rvReporte.LocalReport.ReportEmbeddedResource = "WindowsForms.Auditoria.ReporteCaratula.rdlc";
			this.rvReporte.Location = new System.Drawing.Point(12, 12);
			this.rvReporte.Name = "rvReporte";
			this.rvReporte.Size = new System.Drawing.Size(1120, 574);
			this.rvReporte.TabIndex = 6;
			// 
			// DatosCaratulaBindingSource
			// 
			this.DatosCaratulaBindingSource.DataSource = typeof(WindowsForms.Auditoria.DatosCaratula);
			// 
			// datosCaratulaBindingSource1
			// 
			this.datosCaratulaBindingSource1.DataSource = typeof(WindowsForms.Auditoria.DatosCaratula);
			// 
			// CaratulaAuditoria
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1144, 598);
			this.Controls.Add(this.rvReporte);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "CaratulaAuditoria";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "CaratulaAuditoria";
			this.Load += new System.EventHandler(this.CaratulaAuditoria_Load);
			((System.ComponentModel.ISupportInitialize)(this.DatosCaratulaBindingSource)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.datosCaratulaBindingSource1)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion
		private Microsoft.Reporting.WinForms.ReportViewer rvReporte;
		private System.Windows.Forms.BindingSource DatosCaratulaBindingSource;
		private System.Windows.Forms.BindingSource datosCaratulaBindingSource1;
	}
}