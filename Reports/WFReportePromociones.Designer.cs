namespace Reports
{
    partial class WFReportePromociones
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
            this.spConsultaReportePromocionBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.ReportePromocion = new Reports.ReportePromocion();
            this.cmbSucursal = new System.Windows.Forms.ComboBox();
            this.spSucursalesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.auxiliares = new Reports.Auxiliares();
            this.label2 = new System.Windows.Forms.Label();
            this.spSucursalesTableAdapter = new Reports.AuxiliaresTableAdapters.spSucursalesTableAdapter();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbTipo = new System.Windows.Forms.ComboBox();
            this.spComboTipoPromocionBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.label3 = new System.Windows.Forms.Label();
            this.cmbAplica = new System.Windows.Forms.ComboBox();
            this.spComboAplicaPromocionBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.spComboTipoPromocionTableAdapter = new Reports.AuxiliaresTableAdapters.spComboTipoPromocionTableAdapter();
            this.spComboAplicaPromocionTableAdapter = new Reports.AuxiliaresTableAdapters.spComboAplicaPromocionTableAdapter();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.button1 = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.tbFechaFin = new System.Windows.Forms.DateTimePicker();
            this.tbFechaIni = new System.Windows.Forms.DateTimePicker();
            this.spConsultaReportePromocionTableAdapter = new Reports.ReportePromocionTableAdapters.spConsultaReportePromocionTableAdapter();
            this.btnLimpiar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.spConsultaReportePromocionBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ReportePromocion)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spSucursalesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.auxiliares)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboTipoPromocionBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboAplicaPromocionBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // spConsultaReportePromocionBindingSource
            // 
            this.spConsultaReportePromocionBindingSource.DataMember = "spConsultaReportePromocion";
            this.spConsultaReportePromocionBindingSource.DataSource = this.ReportePromocion;
            // 
            // ReportePromocion
            // 
            this.ReportePromocion.DataSetName = "ReportePromocion";
            this.ReportePromocion.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // cmbSucursal
            // 
            this.cmbSucursal.DataSource = this.spSucursalesBindingSource;
            this.cmbSucursal.DisplayMember = "nombreSuc";
            this.cmbSucursal.FormattingEnabled = true;
            this.cmbSucursal.Location = new System.Drawing.Point(542, 29);
            this.cmbSucursal.Name = "cmbSucursal";
            this.cmbSucursal.Size = new System.Drawing.Size(224, 21);
            this.cmbSucursal.TabIndex = 21;
            this.cmbSucursal.ValueMember = "idSuc";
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
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label2.Location = new System.Drawing.Point(539, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(51, 13);
            this.label2.TabIndex = 20;
            this.label2.Text = "Sucursal:";
            // 
            // spSucursalesTableAdapter
            // 
            this.spSucursalesTableAdapter.ClearBeforeFill = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(34, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 13);
            this.label1.TabIndex = 22;
            this.label1.Text = "Tipo Promoción:";
            // 
            // cmbTipo
            // 
            this.cmbTipo.DataSource = this.spComboTipoPromocionBindingSource;
            this.cmbTipo.DisplayMember = "nombre";
            this.cmbTipo.FormattingEnabled = true;
            this.cmbTipo.Location = new System.Drawing.Point(37, 29);
            this.cmbTipo.Name = "cmbTipo";
            this.cmbTipo.Size = new System.Drawing.Size(237, 21);
            this.cmbTipo.TabIndex = 23;
            this.cmbTipo.ValueMember = "idPromTipo";
            this.cmbTipo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cb_KeyPress);
            // 
            // spComboTipoPromocionBindingSource
            // 
            this.spComboTipoPromocionBindingSource.DataMember = "spComboTipoPromocion";
            this.spComboTipoPromocionBindingSource.DataSource = this.auxiliares;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label3.Location = new System.Drawing.Point(34, 63);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(92, 13);
            this.label3.TabIndex = 24;
            this.label3.Text = "Aplica Promoción:";
            // 
            // cmbAplica
            // 
            this.cmbAplica.DataSource = this.spComboAplicaPromocionBindingSource;
            this.cmbAplica.DisplayMember = "nombre";
            this.cmbAplica.FormattingEnabled = true;
            this.cmbAplica.Location = new System.Drawing.Point(37, 80);
            this.cmbAplica.Name = "cmbAplica";
            this.cmbAplica.Size = new System.Drawing.Size(237, 21);
            this.cmbAplica.TabIndex = 25;
            this.cmbAplica.ValueMember = "idPromAplica";
            this.cmbAplica.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cb_KeyPress);
            // 
            // spComboAplicaPromocionBindingSource
            // 
            this.spComboAplicaPromocionBindingSource.DataMember = "spComboAplicaPromocion";
            this.spComboAplicaPromocionBindingSource.DataSource = this.auxiliares;
            // 
            // spComboTipoPromocionTableAdapter
            // 
            this.spComboTipoPromocionTableAdapter.ClearBeforeFill = true;
            // 
            // spComboAplicaPromocionTableAdapter
            // 
            this.spComboAplicaPromocionTableAdapter.ClearBeforeFill = true;
            // 
            // reportViewer1
            // 
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.spConsultaReportePromocionBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "Reports.ReportePromocion.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(28, 114);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Size = new System.Drawing.Size(738, 601);
            this.reportViewer1.TabIndex = 26;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.button1.Location = new System.Drawing.Point(666, 77);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(105, 23);
            this.button1.TabIndex = 31;
            this.button1.Text = "Buscar";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label6.Location = new System.Drawing.Point(327, 61);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(57, 13);
            this.label6.TabIndex = 30;
            this.label6.Text = "Fecha Fin:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label5.Location = new System.Drawing.Point(327, 10);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(68, 13);
            this.label5.TabIndex = 29;
            this.label5.Text = "Fecha Inicio:";
            // 
            // tbFechaFin
            // 
            this.tbFechaFin.CustomFormat = "dd-MM-yyyy";
            this.tbFechaFin.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.tbFechaFin.Location = new System.Drawing.Point(329, 80);
            this.tbFechaFin.Name = "tbFechaFin";
            this.tbFechaFin.Size = new System.Drawing.Size(171, 20);
            this.tbFechaFin.TabIndex = 28;
            // 
            // tbFechaIni
            // 
            this.tbFechaIni.CustomFormat = "dd-MM-yyyy";
            this.tbFechaIni.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.tbFechaIni.Location = new System.Drawing.Point(329, 30);
            this.tbFechaIni.Name = "tbFechaIni";
            this.tbFechaIni.Size = new System.Drawing.Size(171, 20);
            this.tbFechaIni.TabIndex = 27;
            // 
            // spConsultaReportePromocionTableAdapter
            // 
            this.spConsultaReportePromocionTableAdapter.ClearBeforeFill = true;
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnLimpiar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLimpiar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnLimpiar.Location = new System.Drawing.Point(542, 77);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(105, 23);
            this.btnLimpiar.TabIndex = 39;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // WFReportePromociones
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(798, 742);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.tbFechaFin);
            this.Controls.Add(this.tbFechaIni);
            this.Controls.Add(this.reportViewer1);
            this.Controls.Add(this.cmbAplica);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmbTipo);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbSucursal);
            this.Controls.Add(this.label2);
            this.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.KeyPreview = true;
            this.Name = "WFReportePromociones";
            this.Text = "Reporte Promociones";
            this.Load += new System.EventHandler(this.ReportePromociones_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.WF_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.spConsultaReportePromocionBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ReportePromocion)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spSucursalesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.auxiliares)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboTipoPromocionBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboAplicaPromocionBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbSucursal;
        private System.Windows.Forms.Label label2;
        private Auxiliares auxiliares;
        private System.Windows.Forms.BindingSource spSucursalesBindingSource;
        private AuxiliaresTableAdapters.spSucursalesTableAdapter spSucursalesTableAdapter;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbTipo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbAplica;
        private System.Windows.Forms.BindingSource spComboTipoPromocionBindingSource;
        private AuxiliaresTableAdapters.spComboTipoPromocionTableAdapter spComboTipoPromocionTableAdapter;
        private System.Windows.Forms.BindingSource spComboAplicaPromocionBindingSource;
        private AuxiliaresTableAdapters.spComboAplicaPromocionTableAdapter spComboAplicaPromocionTableAdapter;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.BindingSource spConsultaReportePromocionBindingSource;
        private ReportePromocion ReportePromocion;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker tbFechaFin;
        private System.Windows.Forms.DateTimePicker tbFechaIni;
        private ReportePromocionTableAdapters.spConsultaReportePromocionTableAdapter spConsultaReportePromocionTableAdapter;
        private System.Windows.Forms.Button btnLimpiar;
    }
}