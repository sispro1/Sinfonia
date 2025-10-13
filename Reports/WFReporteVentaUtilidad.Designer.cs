namespace Reports
{
    partial class WFReporteVentaUtilidad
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
            this.spConsultaReporteVentaUtilidadBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.ReporteVentaUtilidad = new Reports.ReporteVentaUtilidad();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbSucursal = new System.Windows.Forms.ComboBox();
            this.spSucursalesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.auxiliares = new Reports.Auxiliares();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbLinea = new System.Windows.Forms.ComboBox();
            this.spComboLineaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.label2 = new System.Windows.Forms.Label();
            this.cmbAgrupador = new System.Windows.Forms.ComboBox();
            this.spComboAgrupadorBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.label3 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.tbFechaFin = new System.Windows.Forms.DateTimePicker();
            this.tbFechaIni = new System.Windows.Forms.DateTimePicker();
            this.button1 = new System.Windows.Forms.Button();
            this.spSucursalesTableAdapter = new Reports.AuxiliaresTableAdapters.spSucursalesTableAdapter();
            this.spComboLineaTableAdapter = new Reports.AuxiliaresTableAdapters.spComboLineaTableAdapter();
            this.spComboAgrupadorTableAdapter = new Reports.AuxiliaresTableAdapters.spComboAgrupadorTableAdapter();
            this.spConsultaReporteVentaUtilidadTableAdapter = new Reports.ReporteVentaUtilidadTableAdapters.spConsultaReporteVentaUtilidadTableAdapter();
            this.auxiliaresBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.cmbAlmacen = new System.Windows.Forms.ComboBox();
            this.spComboAlmacen1BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.spComboAlmacen1TableAdapter = new Reports.AuxiliaresTableAdapters.spComboAlmacen1TableAdapter();
            this.btnLimpiar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.spConsultaReporteVentaUtilidadBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ReporteVentaUtilidad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spSucursalesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.auxiliares)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboLineaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboAgrupadorBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.auxiliaresBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboAlmacen1BindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // spConsultaReporteVentaUtilidadBindingSource
            // 
            this.spConsultaReporteVentaUtilidadBindingSource.DataMember = "spConsultaReporteVentaUtilidad";
            this.spConsultaReporteVentaUtilidadBindingSource.DataSource = this.ReporteVentaUtilidad;
            // 
            // ReporteVentaUtilidad
            // 
            this.ReporteVentaUtilidad.DataSetName = "ReporteVentaUtilidad";
            this.ReporteVentaUtilidad.EnforceConstraints = false;
            this.ReporteVentaUtilidad.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // reportViewer1
            // 
            reportDataSource2.Name = "DataSet1";
            reportDataSource2.Value = this.spConsultaReporteVentaUtilidadBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource2);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "Reports.ReporteVentaUtilidad.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(24, 118);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Size = new System.Drawing.Size(1129, 599);
            this.reportViewer1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(26, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 13);
            this.label1.TabIndex = 8;
            this.label1.Text = "Sucursal:";
            // 
            // cmbSucursal
            // 
            this.cmbSucursal.DataSource = this.spSucursalesBindingSource;
            this.cmbSucursal.DisplayMember = "nombreSuc";
            this.cmbSucursal.FormattingEnabled = true;
            this.cmbSucursal.Location = new System.Drawing.Point(29, 29);
            this.cmbSucursal.Name = "cmbSucursal";
            this.cmbSucursal.Size = new System.Drawing.Size(274, 21);
            this.cmbSucursal.TabIndex = 7;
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
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label4.Location = new System.Drawing.Point(361, 9);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(94, 13);
            this.label4.TabIndex = 11;
            this.label4.Text = "Linea de Negocio:";
            // 
            // cmbLinea
            // 
            this.cmbLinea.DataSource = this.spComboLineaBindingSource;
            this.cmbLinea.DisplayMember = "nombre";
            this.cmbLinea.FormattingEnabled = true;
            this.cmbLinea.Location = new System.Drawing.Point(364, 29);
            this.cmbLinea.Name = "cmbLinea";
            this.cmbLinea.Size = new System.Drawing.Size(284, 21);
            this.cmbLinea.TabIndex = 10;
            this.cmbLinea.ValueMember = "idLinea";
            this.cmbLinea.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cb_KeyPress);
            // 
            // spComboLineaBindingSource
            // 
            this.spComboLineaBindingSource.DataMember = "spComboLinea";
            this.spComboLineaBindingSource.DataSource = this.auxiliares;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label2.Location = new System.Drawing.Point(361, 63);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 13);
            this.label2.TabIndex = 13;
            this.label2.Text = "Agrupador:";
            // 
            // cmbAgrupador
            // 
            this.cmbAgrupador.DataSource = this.spComboAgrupadorBindingSource;
            this.cmbAgrupador.DisplayMember = "nombre";
            this.cmbAgrupador.FormattingEnabled = true;
            this.cmbAgrupador.Location = new System.Drawing.Point(364, 84);
            this.cmbAgrupador.Name = "cmbAgrupador";
            this.cmbAgrupador.Size = new System.Drawing.Size(284, 21);
            this.cmbAgrupador.TabIndex = 12;
            this.cmbAgrupador.ValueMember = "idAgrup";
            this.cmbAgrupador.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cb_KeyPress);
            // 
            // spComboAgrupadorBindingSource
            // 
            this.spComboAgrupadorBindingSource.DataMember = "spComboAgrupador";
            this.spComboAgrupadorBindingSource.DataSource = this.auxiliares;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label3.Location = new System.Drawing.Point(26, 63);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 13);
            this.label3.TabIndex = 15;
            this.label3.Text = "Almacen:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label6.Location = new System.Drawing.Point(714, 60);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(57, 13);
            this.label6.TabIndex = 20;
            this.label6.Text = "Fecha Fin:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label5.Location = new System.Drawing.Point(714, 9);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(68, 13);
            this.label5.TabIndex = 19;
            this.label5.Text = "Fecha Inicio:";
            // 
            // tbFechaFin
            // 
            this.tbFechaFin.CustomFormat = "dd-MM-yyyy";
            this.tbFechaFin.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.tbFechaFin.Location = new System.Drawing.Point(717, 81);
            this.tbFechaFin.Name = "tbFechaFin";
            this.tbFechaFin.Size = new System.Drawing.Size(227, 20);
            this.tbFechaFin.TabIndex = 18;
            // 
            // tbFechaIni
            // 
            this.tbFechaIni.CustomFormat = "dd-MM-yyyy";
            this.tbFechaIni.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.tbFechaIni.Location = new System.Drawing.Point(717, 26);
            this.tbFechaIni.Name = "tbFechaIni";
            this.tbFechaIni.Size = new System.Drawing.Size(227, 20);
            this.tbFechaIni.TabIndex = 17;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.button1.Location = new System.Drawing.Point(997, 74);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(156, 30);
            this.button1.TabIndex = 16;
            this.button1.Text = "Buscar";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // spSucursalesTableAdapter
            // 
            this.spSucursalesTableAdapter.ClearBeforeFill = true;
            // 
            // spComboLineaTableAdapter
            // 
            this.spComboLineaTableAdapter.ClearBeforeFill = true;
            // 
            // spComboAgrupadorTableAdapter
            // 
            this.spComboAgrupadorTableAdapter.ClearBeforeFill = true;
            // 
            // spConsultaReporteVentaUtilidadTableAdapter
            // 
            this.spConsultaReporteVentaUtilidadTableAdapter.ClearBeforeFill = true;
            // 
            // auxiliaresBindingSource
            // 
            this.auxiliaresBindingSource.DataSource = this.auxiliares;
            this.auxiliaresBindingSource.Position = 0;
            // 
            // cmbAlmacen
            // 
            this.cmbAlmacen.DataSource = this.spComboAlmacen1BindingSource;
            this.cmbAlmacen.DisplayMember = "nombre";
            this.cmbAlmacen.Location = new System.Drawing.Point(29, 84);
            this.cmbAlmacen.Name = "cmbAlmacen";
            this.cmbAlmacen.Size = new System.Drawing.Size(274, 21);
            this.cmbAlmacen.TabIndex = 0;
            this.cmbAlmacen.ValueMember = "idAlmacen";
            this.cmbAlmacen.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cb_KeyPress);
            // 
            // spComboAlmacen1BindingSource
            // 
            this.spComboAlmacen1BindingSource.DataMember = "spComboAlmacen1";
            this.spComboAlmacen1BindingSource.DataSource = this.auxiliares;
            // 
            // spComboAlmacen1TableAdapter
            // 
            this.spComboAlmacen1TableAdapter.ClearBeforeFill = true;
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnLimpiar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLimpiar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnLimpiar.Location = new System.Drawing.Point(997, 23);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(156, 30);
            this.btnLimpiar.TabIndex = 40;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // WFReporteVentaUtilidad
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1165, 742);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.cmbAlmacen);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.tbFechaFin);
            this.Controls.Add(this.tbFechaIni);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmbAgrupador);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cmbLinea);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbSucursal);
            this.Controls.Add(this.reportViewer1);
            this.KeyPreview = true;
            this.Name = "WFReporteVentaUtilidad";
            this.Text = "Reporte Venta Utilidad";
            this.Load += new System.EventHandler(this.WFReporteVentaUtilidad_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.WF_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.spConsultaReporteVentaUtilidadBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ReporteVentaUtilidad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spSucursalesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.auxiliares)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboLineaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboAgrupadorBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.auxiliaresBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboAlmacen1BindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbSucursal;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbLinea;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbAgrupador;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker tbFechaFin;
        private System.Windows.Forms.DateTimePicker tbFechaIni;
        private System.Windows.Forms.Button button1;
        private Auxiliares auxiliares;
        private System.Windows.Forms.BindingSource spSucursalesBindingSource;
        private AuxiliaresTableAdapters.spSucursalesTableAdapter spSucursalesTableAdapter;
        private System.Windows.Forms.BindingSource spComboLineaBindingSource;
        private AuxiliaresTableAdapters.spComboLineaTableAdapter spComboLineaTableAdapter;
        private System.Windows.Forms.BindingSource spComboAgrupadorBindingSource;
        private AuxiliaresTableAdapters.spComboAgrupadorTableAdapter spComboAgrupadorTableAdapter;
        private System.Windows.Forms.BindingSource spConsultaReporteVentaUtilidadBindingSource;
        private ReporteVentaUtilidad ReporteVentaUtilidad;
        private ReporteVentaUtilidadTableAdapters.spConsultaReporteVentaUtilidadTableAdapter spConsultaReporteVentaUtilidadTableAdapter;
        private System.Windows.Forms.BindingSource auxiliaresBindingSource;
        private System.Windows.Forms.ComboBox cmbAlmacen;
        private System.Windows.Forms.BindingSource spComboAlmacen1BindingSource;
        private AuxiliaresTableAdapters.spComboAlmacen1TableAdapter spComboAlmacen1TableAdapter;
        private System.Windows.Forms.Button btnLimpiar;
    }
}