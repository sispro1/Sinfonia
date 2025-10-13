namespace Utileria
{
    partial class verifExistencia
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
            this.cmdVerifExistencias = new System.Windows.Forms.Button();
            this.DatosVerifExistenciaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.DatosVerifExistenciaBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // rvReporte
            // 
            reportDataSource1.Name = "DataSetVerifExistencia";
            reportDataSource1.Value = this.DatosVerifExistenciaBindingSource;
            this.rvReporte.LocalReport.DataSources.Add(reportDataSource1);
            this.rvReporte.LocalReport.ReportEmbeddedResource = "Utileria.verifExistencia.rdlc";
            this.rvReporte.Location = new System.Drawing.Point(12, 12);
            this.rvReporte.Name = "rvReporte";
            this.rvReporte.Size = new System.Drawing.Size(1000, 500);
            this.rvReporte.TabIndex = 0;
            // 
            // cmdVerifExistencias
            // 
            this.cmdVerifExistencias.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.cmdVerifExistencias.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.cmdVerifExistencias.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdVerifExistencias.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdVerifExistencias.ForeColor = System.Drawing.SystemColors.Window;
            this.cmdVerifExistencias.Location = new System.Drawing.Point(356, 518);
            this.cmdVerifExistencias.Name = "cmdVerifExistencias";
            this.cmdVerifExistencias.Size = new System.Drawing.Size(300, 50);
            this.cmdVerifExistencias.TabIndex = 1;
            this.cmdVerifExistencias.Text = "Verificar Existencias";
            this.cmdVerifExistencias.UseVisualStyleBackColor = false;
            this.cmdVerifExistencias.Click += new System.EventHandler(this.cmdVerifExistencias_Click);
            // 
            // DatosVerifExistenciaBindingSource
            // 
            this.DatosVerifExistenciaBindingSource.DataSource = typeof(Utileria.DatosVerifExistencia);
            // 
            // verifExistencia
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1024, 576);
            this.Controls.Add(this.cmdVerifExistencias);
            this.Controls.Add(this.rvReporte);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "verifExistencia";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Verificador De Existencias";
            this.Load += new System.EventHandler(this.verifExistencia_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DatosVerifExistenciaBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer rvReporte;
        private System.Windows.Forms.Button cmdVerifExistencias;
        private System.Windows.Forms.BindingSource DatosVerifExistenciaBindingSource;
    }
}