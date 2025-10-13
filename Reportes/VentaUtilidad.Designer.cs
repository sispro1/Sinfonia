namespace Reportes
{
    partial class RepVentUtil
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
            this.cmdLimpiar = new System.Windows.Forms.Button();
            this.cmdGenerar = new System.Windows.Forms.Button();
            this.dtpFf = new System.Windows.Forms.DateTimePicker();
            this.dtpFi = new System.Windows.Forms.DateTimePicker();
            this.lblFF = new System.Windows.Forms.Label();
            this.lblFI = new System.Windows.Forms.Label();
            this.DatosVentaUtilidadBindingSource = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.DatosVentaUtilidadBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // rvReporte
            // 
            reportDataSource1.Name = "DataSetVentaUtilidad";
            reportDataSource1.Value = this.DatosVentaUtilidadBindingSource;
            this.rvReporte.LocalReport.DataSources.Add(reportDataSource1);
            this.rvReporte.LocalReport.ReportEmbeddedResource = "Reportes.VentaUtilidad.rdlc";
            this.rvReporte.Location = new System.Drawing.Point(14, 100);
            this.rvReporte.Name = "rvReporte";
            this.rvReporte.Size = new System.Drawing.Size(1137, 498);
            this.rvReporte.TabIndex = 4;
            // 
            // cmdLimpiar
            // 
            this.cmdLimpiar.BackColor = System.Drawing.SystemColors.HotTrack;
            this.cmdLimpiar.FlatAppearance.BorderColor = System.Drawing.SystemColors.HotTrack;
            this.cmdLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdLimpiar.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdLimpiar.ForeColor = System.Drawing.SystemColors.Window;
            this.cmdLimpiar.Location = new System.Drawing.Point(292, 53);
            this.cmdLimpiar.Name = "cmdLimpiar";
            this.cmdLimpiar.Size = new System.Drawing.Size(100, 30);
            this.cmdLimpiar.TabIndex = 3;
            this.cmdLimpiar.Text = "Limpiar";
            this.cmdLimpiar.UseVisualStyleBackColor = false;
            this.cmdLimpiar.Click += new System.EventHandler(this.cmdLimpiar_Click);
            // 
            // cmdGenerar
            // 
            this.cmdGenerar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.cmdGenerar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.cmdGenerar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdGenerar.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdGenerar.ForeColor = System.Drawing.SystemColors.Window;
            this.cmdGenerar.Location = new System.Drawing.Point(292, 12);
            this.cmdGenerar.Name = "cmdGenerar";
            this.cmdGenerar.Size = new System.Drawing.Size(100, 30);
            this.cmdGenerar.TabIndex = 2;
            this.cmdGenerar.Text = "Generar";
            this.cmdGenerar.UseVisualStyleBackColor = false;
            this.cmdGenerar.Click += new System.EventHandler(this.cmdGenerar_Click);
            // 
            // dtpFf
            // 
            this.dtpFf.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFf.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFf.Location = new System.Drawing.Point(116, 57);
            this.dtpFf.Name = "dtpFf";
            this.dtpFf.Size = new System.Drawing.Size(150, 26);
            this.dtpFf.TabIndex = 1;
            // 
            // dtpFi
            // 
            this.dtpFi.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFi.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFi.Location = new System.Drawing.Point(116, 12);
            this.dtpFi.Name = "dtpFi";
            this.dtpFi.Size = new System.Drawing.Size(150, 26);
            this.dtpFi.TabIndex = 0;
            // 
            // lblFF
            // 
            this.lblFF.AutoSize = true;
            this.lblFF.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFF.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblFF.Location = new System.Drawing.Point(13, 63);
            this.lblFF.Name = "lblFF";
            this.lblFF.Size = new System.Drawing.Size(78, 18);
            this.lblFF.TabIndex = 6;
            this.lblFF.Text = "Fecha Fin";
            // 
            // lblFI
            // 
            this.lblFI.AutoSize = true;
            this.lblFI.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFI.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblFI.Location = new System.Drawing.Point(13, 14);
            this.lblFI.Name = "lblFI";
            this.lblFI.Size = new System.Drawing.Size(92, 18);
            this.lblFI.TabIndex = 5;
            this.lblFI.Text = "Fecha Inicio";
            // 
            // DatosVentaUtilidadBindingSource
            // 
            this.DatosVentaUtilidadBindingSource.DataSource = typeof(Reportes.DatosVentaUtilidad);
            // 
            // RepVentUtil
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1164, 611);
            this.Controls.Add(this.rvReporte);
            this.Controls.Add(this.cmdLimpiar);
            this.Controls.Add(this.cmdGenerar);
            this.Controls.Add(this.dtpFf);
            this.Controls.Add(this.dtpFi);
            this.Controls.Add(this.lblFF);
            this.Controls.Add(this.lblFI);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RepVentUtil";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reporte De Venta Utilidad";
            this.Load += new System.EventHandler(this.RepVentUtil_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DatosVentaUtilidadBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer rvReporte;
        private System.Windows.Forms.Button cmdLimpiar;
        private System.Windows.Forms.Button cmdGenerar;
        private System.Windows.Forms.DateTimePicker dtpFf;
        private System.Windows.Forms.DateTimePicker dtpFi;
        private System.Windows.Forms.Label lblFF;
        private System.Windows.Forms.Label lblFI;
        private System.Windows.Forms.BindingSource DatosVentaUtilidadBindingSource;
    }
}