namespace Reports
{
    partial class WFReporteVenta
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
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource2 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.spConsultaReporteVentaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.ReporteVenta = new Reports.ReporteVenta();
            this.button1 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.tbFechaFin = new System.Windows.Forms.DateTimePicker();
            this.tbFechaIni = new System.Windows.Forms.DateTimePicker();
            this.cmbSucursal = new System.Windows.Forms.ComboBox();
            this.spSucursalesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.auxiliares = new Reports.Auxiliares();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbCaja = new System.Windows.Forms.ComboBox();
            this.spComboCajaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.spConsultaReporteVentaTableAdapter = new Reports.ReporteVentaTableAdapters.spConsultaReporteVentaTableAdapter();
            this.spSucursalesTableAdapter = new Reports.AuxiliaresTableAdapters.spSucursalesTableAdapter();
            this.spComboCajaTableAdapter = new Reports.AuxiliaresTableAdapters.spComboCajaTableAdapter();
            this.btnLimpiar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.spConsultaReporteVentaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ReporteVenta)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spSucursalesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.auxiliares)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboCajaBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // spConsultaReporteVentaBindingSource
            // 
            this.spConsultaReporteVentaBindingSource.DataMember = "spConsultaReporteVenta";
            this.spConsultaReporteVentaBindingSource.DataSource = this.ReporteVenta;
            // 
            // ReporteVenta
            // 
            this.ReporteVenta.DataSetName = "ReporteVenta";
            this.ReporteVenta.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.button1.Location = new System.Drawing.Point(711, 51);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(156, 26);
            this.button1.TabIndex = 43;
            this.button1.Text = "Buscar";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label2.Location = new System.Drawing.Point(40, 19);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(51, 13);
            this.label2.TabIndex = 42;
            this.label2.Text = "Sucursal:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label6.Location = new System.Drawing.Point(387, 58);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(57, 13);
            this.label6.TabIndex = 41;
            this.label6.Text = "Fecha Fin:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label5.Location = new System.Drawing.Point(387, 17);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(68, 13);
            this.label5.TabIndex = 40;
            this.label5.Text = "Fecha Inicio:";
            // 
            // tbFechaFin
            // 
            this.tbFechaFin.CustomFormat = "dd-MM-yyyy";
            this.tbFechaFin.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.tbFechaFin.Location = new System.Drawing.Point(461, 53);
            this.tbFechaFin.Name = "tbFechaFin";
            this.tbFechaFin.Size = new System.Drawing.Size(178, 20);
            this.tbFechaFin.TabIndex = 39;
            // 
            // tbFechaIni
            // 
            this.tbFechaIni.CustomFormat = "dd-MM-yyyy";
            this.tbFechaIni.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.tbFechaIni.Location = new System.Drawing.Point(461, 12);
            this.tbFechaIni.Name = "tbFechaIni";
            this.tbFechaIni.Size = new System.Drawing.Size(178, 20);
            this.tbFechaIni.TabIndex = 38;
            // 
            // cmbSucursal
            // 
            this.cmbSucursal.DataSource = this.spSucursalesBindingSource;
            this.cmbSucursal.DisplayMember = "nombreSuc";
            this.cmbSucursal.FormattingEnabled = true;
            this.cmbSucursal.Location = new System.Drawing.Point(97, 14);
            this.cmbSucursal.Name = "cmbSucursal";
            this.cmbSucursal.Size = new System.Drawing.Size(218, 21);
            this.cmbSucursal.TabIndex = 44;
            this.cmbSucursal.ValueMember = "idSuc";
            this.cmbSucursal.SelectedIndexChanged += new System.EventHandler(this.cambioTipo);
            this.cmbSucursal.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cb_KeyPress);
            // 
            // spSucursalesBindingSource
            // 
            this.spSucursalesBindingSource.DataMember = "spSucursales";
            this.spSucursalesBindingSource.DataSource = this.auxiliares;
            // 
            // auxiliares
            // 
            this.auxiliares.DataSetName = "Auxiliares";
            this.auxiliares.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(40, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(31, 13);
            this.label1.TabIndex = 45;
            this.label1.Text = "Caja:";
            // 
            // cmbCaja
            // 
            this.cmbCaja.DataSource = this.spComboCajaBindingSource;
            this.cmbCaja.DisplayMember = "nombre";
            this.cmbCaja.FormattingEnabled = true;
            this.cmbCaja.Location = new System.Drawing.Point(97, 57);
            this.cmbCaja.Name = "cmbCaja";
            this.cmbCaja.Size = new System.Drawing.Size(218, 21);
            this.cmbCaja.TabIndex = 46;
            this.cmbCaja.ValueMember = "idCaja";
            this.cmbCaja.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cb_KeyPress);
            // 
            // spComboCajaBindingSource
            // 
            this.spComboCajaBindingSource.DataMember = "spComboCaja";
            this.spComboCajaBindingSource.DataSource = this.auxiliares;
            // 
            // reportViewer1
            // 
            reportDataSource2.Name = "DataSet1";
            reportDataSource2.Value = this.spConsultaReporteVentaBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource2);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "Reports.ReporteVenta.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(15, 96);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Size = new System.Drawing.Size(877, 622);
            this.reportViewer1.TabIndex = 47;
            // 
            // spConsultaReporteVentaTableAdapter
            // 
            this.spConsultaReporteVentaTableAdapter.ClearBeforeFill = true;
            // 
            // spSucursalesTableAdapter
            // 
            this.spSucursalesTableAdapter.ClearBeforeFill = true;
            // 
            // spComboCajaTableAdapter
            // 
            this.spComboCajaTableAdapter.ClearBeforeFill = true;
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnLimpiar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLimpiar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnLimpiar.Location = new System.Drawing.Point(711, 14);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(156, 26);
            this.btnLimpiar.TabIndex = 48;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // WFReporteVenta
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(904, 742);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.reportViewer1);
            this.Controls.Add(this.cmbCaja);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbSucursal);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.tbFechaFin);
            this.Controls.Add(this.tbFechaIni);
            this.KeyPreview = true;
            this.Name = "WFReporteVenta";
            this.Text = "Reporte Venta";
            this.Load += new System.EventHandler(this.WFReporteVenta_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.WF_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.spConsultaReporteVentaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ReporteVenta)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spSucursalesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.auxiliares)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboCajaBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker tbFechaFin;
        private System.Windows.Forms.DateTimePicker tbFechaIni;
        private System.Windows.Forms.ComboBox cmbSucursal;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbCaja;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.BindingSource spConsultaReporteVentaBindingSource;
        private ReporteVenta ReporteVenta;
        private ReporteVentaTableAdapters.spConsultaReporteVentaTableAdapter spConsultaReporteVentaTableAdapter;
        private Auxiliares auxiliares;
        private System.Windows.Forms.BindingSource spSucursalesBindingSource;
        private AuxiliaresTableAdapters.spSucursalesTableAdapter spSucursalesTableAdapter;
        private System.Windows.Forms.BindingSource spComboCajaBindingSource;
        private AuxiliaresTableAdapters.spComboCajaTableAdapter spComboCajaTableAdapter;
        private System.Windows.Forms.Button btnLimpiar;
    }
}