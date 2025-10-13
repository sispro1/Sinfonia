namespace Reports
{
    partial class WFReporteListaPrecios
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
            this.spConsultaReporteListaPreciosBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.ReporteListaPrecios = new Reports.ReporteListaPrecios();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.spConsultaReporteListaPreciosTableAdapter = new Reports.ReporteListaPreciosTableAdapters.spConsultaReporteListaPreciosTableAdapter();
            this.cmbSucursal = new System.Windows.Forms.ComboBox();
            this.spSucursalesBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.auxiliares = new Reports.Auxiliares();
            this.reporteCompra = new Reports.ReporteCompra();
            this.cmbFamilia = new System.Windows.Forms.ComboBox();
            this.spComboFamilias1BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.auxiliaresBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.cmbProv = new System.Windows.Forms.ComboBox();
            this.spComboProveedorBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.cmbLinea = new System.Windows.Forms.ComboBox();
            this.spComboLineaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.spComboProveedorTableAdapter = new Reports.AuxiliaresTableAdapters.spComboProveedorTableAdapter();
            this.spComboLineaTableAdapter = new Reports.AuxiliaresTableAdapters.spComboLineaTableAdapter();
            this.button1 = new System.Windows.Forms.Button();
            this.spSucursalesTableAdapter = new Reports.AuxiliaresTableAdapters.spSucursalesTableAdapter();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.spComboFamilias1TableAdapter = new Reports.AuxiliaresTableAdapters.spComboFamilias1TableAdapter();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.tbFechaFin = new System.Windows.Forms.DateTimePicker();
            this.tbFechaIni = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.spConsultaReporteListaPreciosBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ReporteListaPrecios)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spSucursalesBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.auxiliares)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.reporteCompra)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboFamilias1BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.auxiliaresBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboProveedorBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboLineaBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // spConsultaReporteListaPreciosBindingSource
            // 
            this.spConsultaReporteListaPreciosBindingSource.DataMember = "spConsultaReporteListaPrecios";
            this.spConsultaReporteListaPreciosBindingSource.DataSource = this.ReporteListaPrecios;
            // 
            // ReporteListaPrecios
            // 
            this.ReporteListaPrecios.DataSetName = "ReporteListaPrecios";
            this.ReporteListaPrecios.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // reportViewer1
            // 
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.spConsultaReporteListaPreciosBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "Reports.ReporteListaPrecios.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(39, 121);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Size = new System.Drawing.Size(1092, 594);
            this.reportViewer1.TabIndex = 0;
            // 
            // spConsultaReporteListaPreciosTableAdapter
            // 
            this.spConsultaReporteListaPreciosTableAdapter.ClearBeforeFill = true;
            // 
            // cmbSucursal
            // 
            this.cmbSucursal.DataSource = this.spSucursalesBindingSource1;
            this.cmbSucursal.DisplayMember = "nombreSuc";
            this.cmbSucursal.FormattingEnabled = true;
            this.cmbSucursal.Location = new System.Drawing.Point(110, 29);
            this.cmbSucursal.Name = "cmbSucursal";
            this.cmbSucursal.Size = new System.Drawing.Size(233, 21);
            this.cmbSucursal.TabIndex = 1;
            this.cmbSucursal.ValueMember = "idSuc";
            this.cmbSucursal.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cb_KeyPress);
            // 
            // spSucursalesBindingSource1
            // 
            this.spSucursalesBindingSource1.DataMember = "spSucursales";
            this.spSucursalesBindingSource1.DataSource = this.auxiliares;
            // 
            // auxiliares
            // 
            this.auxiliares.DataSetName = "Auxiliares";
            this.auxiliares.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // reporteCompra
            // 
            this.reporteCompra.DataSetName = "DataSet2";
            this.reporteCompra.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // cmbFamilia
            // 
            this.cmbFamilia.DataSource = this.spComboFamilias1BindingSource;
            this.cmbFamilia.DisplayMember = "nombre";
            this.cmbFamilia.FormattingEnabled = true;
            this.cmbFamilia.Location = new System.Drawing.Point(456, 29);
            this.cmbFamilia.Name = "cmbFamilia";
            this.cmbFamilia.Size = new System.Drawing.Size(233, 21);
            this.cmbFamilia.TabIndex = 2;
            this.cmbFamilia.ValueMember = "idFam";
            this.cmbFamilia.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cb_KeyPress);
            // 
            // spComboFamilias1BindingSource
            // 
            this.spComboFamilias1BindingSource.DataMember = "spComboFamilias1";
            this.spComboFamilias1BindingSource.DataSource = this.auxiliares;
            // 
            // auxiliaresBindingSource
            // 
            this.auxiliaresBindingSource.DataSource = this.auxiliares;
            this.auxiliaresBindingSource.Position = 0;
            // 
            // cmbProv
            // 
            this.cmbProv.DataSource = this.spComboProveedorBindingSource;
            this.cmbProv.DisplayMember = "nombre";
            this.cmbProv.FormattingEnabled = true;
            this.cmbProv.Location = new System.Drawing.Point(110, 66);
            this.cmbProv.Name = "cmbProv";
            this.cmbProv.Size = new System.Drawing.Size(233, 21);
            this.cmbProv.TabIndex = 3;
            this.cmbProv.ValueMember = "idProve";
            this.cmbProv.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cb_KeyPress);
            // 
            // spComboProveedorBindingSource
            // 
            this.spComboProveedorBindingSource.DataMember = "spComboProveedor";
            this.spComboProveedorBindingSource.DataSource = this.auxiliaresBindingSource;
            // 
            // cmbLinea
            // 
            this.cmbLinea.DataSource = this.spComboLineaBindingSource;
            this.cmbLinea.DisplayMember = "nombre";
            this.cmbLinea.FormattingEnabled = true;
            this.cmbLinea.Location = new System.Drawing.Point(456, 66);
            this.cmbLinea.Name = "cmbLinea";
            this.cmbLinea.Size = new System.Drawing.Size(233, 21);
            this.cmbLinea.TabIndex = 4;
            this.cmbLinea.ValueMember = "idLinea";
            this.cmbLinea.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cb_KeyPress);
            // 
            // spComboLineaBindingSource
            // 
            this.spComboLineaBindingSource.DataMember = "spComboLinea";
            this.spComboLineaBindingSource.DataSource = this.auxiliaresBindingSource;
            // 
            // spComboProveedorTableAdapter
            // 
            this.spComboProveedorTableAdapter.ClearBeforeFill = true;
            // 
            // spComboLineaTableAdapter
            // 
            this.spComboLineaTableAdapter.ClearBeforeFill = true;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.button1.Location = new System.Drawing.Point(1009, 66);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(122, 23);
            this.button1.TabIndex = 5;
            this.button1.Text = "Buscar";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // spSucursalesTableAdapter
            // 
            this.spSucursalesTableAdapter.ClearBeforeFill = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(44, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "Sucursal:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label2.Location = new System.Drawing.Point(360, 33);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Familia:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label3.Location = new System.Drawing.Point(44, 71);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "Proveedor:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label4.Location = new System.Drawing.Point(360, 69);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(94, 13);
            this.label4.TabIndex = 9;
            this.label4.Text = "Linea de Negocio:";
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnLimpiar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLimpiar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnLimpiar.Location = new System.Drawing.Point(1009, 29);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(122, 24);
            this.btnLimpiar.TabIndex = 39;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // spComboFamilias1TableAdapter
            // 
            this.spComboFamilias1TableAdapter.ClearBeforeFill = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label6.Location = new System.Drawing.Point(706, 69);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(57, 13);
            this.label6.TabIndex = 43;
            this.label6.Text = "Fecha Fin:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label5.Location = new System.Drawing.Point(706, 33);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(68, 13);
            this.label5.TabIndex = 42;
            this.label5.Text = "Fecha Inicio:";
            // 
            // tbFechaFin
            // 
            this.tbFechaFin.CustomFormat = "dd-MM-yyyy";
            this.tbFechaFin.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.tbFechaFin.Location = new System.Drawing.Point(780, 67);
            this.tbFechaFin.Name = "tbFechaFin";
            this.tbFechaFin.Size = new System.Drawing.Size(171, 20);
            this.tbFechaFin.TabIndex = 41;
            // 
            // tbFechaIni
            // 
            this.tbFechaIni.CustomFormat = "dd-MM-yyyy";
            this.tbFechaIni.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.tbFechaIni.Location = new System.Drawing.Point(780, 30);
            this.tbFechaIni.Name = "tbFechaIni";
            this.tbFechaIni.Size = new System.Drawing.Size(171, 20);
            this.tbFechaIni.TabIndex = 40;
            // 
            // WFReporteListaPrecios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1170, 742);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.tbFechaFin);
            this.Controls.Add(this.tbFechaIni);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.cmbLinea);
            this.Controls.Add(this.cmbProv);
            this.Controls.Add(this.cmbFamilia);
            this.Controls.Add(this.cmbSucursal);
            this.Controls.Add(this.reportViewer1);
            this.KeyPreview = true;
            this.Name = "WFReporteListaPrecios";
            this.Text = "Reporte Lista Precios";
            this.Load += new System.EventHandler(this.WFReporteListaPrecios_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.WF_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.spConsultaReporteListaPreciosBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ReporteListaPrecios)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spSucursalesBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.auxiliares)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.reporteCompra)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboFamilias1BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.auxiliaresBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboProveedorBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboLineaBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.BindingSource spConsultaReporteListaPreciosBindingSource;
        private ReporteListaPrecios ReporteListaPrecios;
        private ReporteListaPreciosTableAdapters.spConsultaReporteListaPreciosTableAdapter spConsultaReporteListaPreciosTableAdapter;
        private System.Windows.Forms.ComboBox cmbSucursal;
        private ReporteCompra reporteCompra;
        private System.Windows.Forms.ComboBox cmbFamilia;
        private System.Windows.Forms.ComboBox cmbProv;
        private System.Windows.Forms.ComboBox cmbLinea;
        private System.Windows.Forms.BindingSource auxiliaresBindingSource;
        private Auxiliares auxiliares;
        private System.Windows.Forms.BindingSource spComboProveedorBindingSource;
        private AuxiliaresTableAdapters.spComboProveedorTableAdapter spComboProveedorTableAdapter;
        private System.Windows.Forms.BindingSource spComboLineaBindingSource;
        private AuxiliaresTableAdapters.spComboLineaTableAdapter spComboLineaTableAdapter;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.BindingSource spSucursalesBindingSource1;
        private AuxiliaresTableAdapters.spSucursalesTableAdapter spSucursalesTableAdapter;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.BindingSource spComboFamilias1BindingSource;
        private AuxiliaresTableAdapters.spComboFamilias1TableAdapter spComboFamilias1TableAdapter;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker tbFechaFin;
        private System.Windows.Forms.DateTimePicker tbFechaIni;
    }
}