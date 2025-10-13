namespace WindowsForms.Impresiones
{
    partial class Transferencias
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
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource2 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource3 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.rvReporte = new Microsoft.Reporting.WinForms.ReportViewer();
            this.DatosBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.ArticulosBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.TotalesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.DatosBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ArticulosBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TotalesBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // rvReporte
            // 
            reportDataSource1.Name = "DataSetDatos";
            reportDataSource1.Value = this.DatosBindingSource;
            reportDataSource2.Name = "DataSetArticulos";
            reportDataSource2.Value = this.ArticulosBindingSource;
            reportDataSource3.Name = "DataSetTotales";
            reportDataSource3.Value = this.TotalesBindingSource;
            this.rvReporte.LocalReport.DataSources.Add(reportDataSource1);
            this.rvReporte.LocalReport.DataSources.Add(reportDataSource2);
            this.rvReporte.LocalReport.DataSources.Add(reportDataSource3);
            this.rvReporte.LocalReport.ReportEmbeddedResource = "WindowsForms.Impresiones.Transferencias.rdlc";
            this.rvReporte.Location = new System.Drawing.Point(12, 14);
            this.rvReporte.Name = "rvReporte";
            this.rvReporte.Size = new System.Drawing.Size(1160, 535);
            this.rvReporte.TabIndex = 1;
            // 
            // DatosBindingSource
            // 
            this.DatosBindingSource.DataSource = typeof(WindowsForms.Impresiones.DatosCompra.Datos);
            // 
            // ArticulosBindingSource
            // 
            this.ArticulosBindingSource.DataSource = typeof(WindowsForms.Impresiones.DatosCompra.Articulos);
            // 
            // TotalesBindingSource
            // 
            this.TotalesBindingSource.DataSource = typeof(WindowsForms.Impresiones.DatosCompra.Totales);
            // 
            // Transferencias
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 561);
            this.Controls.Add(this.rvReporte);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Transferencias";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Impresión De Transferencias";
            this.Load += new System.EventHandler(this.Transferencias_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DatosBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ArticulosBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TotalesBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer rvReporte;
        private System.Windows.Forms.BindingSource DatosBindingSource;
        private System.Windows.Forms.BindingSource ArticulosBindingSource;
        private System.Windows.Forms.BindingSource TotalesBindingSource;
    }
}