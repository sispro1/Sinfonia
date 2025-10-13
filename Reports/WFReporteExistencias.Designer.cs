namespace Reports
{
    partial class WFReporteExistencias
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
            this.spConsultaReporteExistenciasBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.ReporteExistencia = new Reports.ReporteExistencia();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.spConsultaReporteExistenciasTableAdapter = new Reports.ReporteExistenciaTableAdapters.spConsultaReporteExistenciasTableAdapter();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbArticuloF = new System.Windows.Forms.ComboBox();
            this.spComboArticuloBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.auxiliares = new Reports.Auxiliares();
            this.cmbArticuloI = new System.Windows.Forms.ComboBox();
            this.spComboArticuloBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.cmbSucursal = new System.Windows.Forms.ComboBox();
            this.spSucursalesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.label4 = new System.Windows.Forms.Label();
            this.cmbProvedor = new System.Windows.Forms.ComboBox();
            this.spComboProveedorBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.spComboProveedorTableAdapter = new Reports.AuxiliaresTableAdapters.spComboProveedorTableAdapter();
            this.spSucursalesTableAdapter = new Reports.AuxiliaresTableAdapters.spSucursalesTableAdapter();
            this.auxiliaresBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.spComboArticuloTableAdapter = new Reports.AuxiliaresTableAdapters.spComboArticuloTableAdapter();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.spConsultaReporteExistenciasBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ReporteExistencia)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboArticuloBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.auxiliares)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboArticuloBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spSucursalesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboProveedorBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.auxiliaresBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // spConsultaReporteExistenciasBindingSource
            // 
            this.spConsultaReporteExistenciasBindingSource.DataMember = "spConsultaReporteExistencias";
            this.spConsultaReporteExistenciasBindingSource.DataSource = this.ReporteExistencia;
            // 
            // ReporteExistencia
            // 
            this.ReporteExistencia.DataSetName = "ReporteExistencia";
            this.ReporteExistencia.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // reportViewer1
            // 
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.spConsultaReporteExistenciasBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "Reports.ReporteExistencias.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(37, 168);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Size = new System.Drawing.Size(856, 555);
            this.reportViewer1.TabIndex = 0;
            // 
            // spConsultaReporteExistenciasTableAdapter
            // 
            this.spConsultaReporteExistenciasTableAdapter.ClearBeforeFill = true;
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnLimpiar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLimpiar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnLimpiar.Location = new System.Drawing.Point(738, 84);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(155, 24);
            this.btnLimpiar.TabIndex = 46;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label2.Location = new System.Drawing.Point(30, 90);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 13);
            this.label2.TabIndex = 45;
            this.label2.Text = "Articulo Fin:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label3.Location = new System.Drawing.Point(26, 40);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 13);
            this.label3.TabIndex = 44;
            this.label3.Text = "Articulo Inicio:";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.button1.Location = new System.Drawing.Point(738, 32);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(155, 24);
            this.button1.TabIndex = 43;
            this.button1.Text = "Buscar";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(303, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 13);
            this.label1.TabIndex = 42;
            this.label1.Text = "Sucursal:";
            // 
            // cmbArticuloF
            // 
            this.cmbArticuloF.DataSource = this.spComboArticuloBindingSource1;
            this.cmbArticuloF.DisplayMember = "nombre";
            this.cmbArticuloF.FormattingEnabled = true;
            this.cmbArticuloF.Location = new System.Drawing.Point(105, 87);
            this.cmbArticuloF.Name = "cmbArticuloF";
            this.cmbArticuloF.Size = new System.Drawing.Size(164, 21);
            this.cmbArticuloF.TabIndex = 41;
            this.cmbArticuloF.ValueMember = "nombre";
            // 
            // spComboArticuloBindingSource1
            // 
            this.spComboArticuloBindingSource1.DataMember = "spComboArticulo";
            this.spComboArticuloBindingSource1.DataSource = this.auxiliares;
            // 
            // auxiliares
            // 
            this.auxiliares.DataSetName = "Auxiliares";
            this.auxiliares.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // cmbArticuloI
            // 
            this.cmbArticuloI.DataSource = this.spComboArticuloBindingSource;
            this.cmbArticuloI.DisplayMember = "nombre";
            this.cmbArticuloI.FormattingEnabled = true;
            this.cmbArticuloI.Location = new System.Drawing.Point(105, 37);
            this.cmbArticuloI.Name = "cmbArticuloI";
            this.cmbArticuloI.Size = new System.Drawing.Size(164, 21);
            this.cmbArticuloI.TabIndex = 40;
            this.cmbArticuloI.ValueMember = "nombre";
            // 
            // spComboArticuloBindingSource
            // 
            this.spComboArticuloBindingSource.DataMember = "spComboArticulo";
            this.spComboArticuloBindingSource.DataSource = this.auxiliares;
            // 
            // cmbSucursal
            // 
            this.cmbSucursal.DataSource = this.spSucursalesBindingSource;
            this.cmbSucursal.DisplayMember = "nombreSuc";
            this.cmbSucursal.FormattingEnabled = true;
            this.cmbSucursal.Location = new System.Drawing.Point(382, 37);
            this.cmbSucursal.Name = "cmbSucursal";
            this.cmbSucursal.Size = new System.Drawing.Size(168, 21);
            this.cmbSucursal.TabIndex = 39;
            this.cmbSucursal.ValueMember = "idSuc";
            this.cmbSucursal.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cb_KeyPress);
            // 
            // spSucursalesBindingSource
            // 
            this.spSucursalesBindingSource.DataMember = "spSucursales";
            this.spSucursalesBindingSource.DataSource = this.auxiliares;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label4.Location = new System.Drawing.Point(303, 90);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(56, 13);
            this.label4.TabIndex = 48;
            this.label4.Text = "Proveedor";
            // 
            // cmbProvedor
            // 
            this.cmbProvedor.DataSource = this.spComboProveedorBindingSource;
            this.cmbProvedor.DisplayMember = "nombre";
            this.cmbProvedor.FormattingEnabled = true;
            this.cmbProvedor.Location = new System.Drawing.Point(382, 87);
            this.cmbProvedor.Name = "cmbProvedor";
            this.cmbProvedor.Size = new System.Drawing.Size(326, 21);
            this.cmbProvedor.TabIndex = 47;
            this.cmbProvedor.ValueMember = "idProve";
            this.cmbProvedor.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cb_KeyPress);
            // 
            // spComboProveedorBindingSource
            // 
            this.spComboProveedorBindingSource.DataMember = "spComboProveedor";
            this.spComboProveedorBindingSource.DataSource = this.auxiliares;
            // 
            // spComboProveedorTableAdapter
            // 
            this.spComboProveedorTableAdapter.ClearBeforeFill = true;
            // 
            // spSucursalesTableAdapter
            // 
            this.spSucursalesTableAdapter.ClearBeforeFill = true;
            // 
            // auxiliaresBindingSource
            // 
            this.auxiliaresBindingSource.DataSource = this.auxiliares;
            this.auxiliaresBindingSource.Position = 0;
            // 
            // spComboArticuloTableAdapter
            // 
            this.spComboArticuloTableAdapter.ClearBeforeFill = true;
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.checkBox1.Location = new System.Drawing.Point(580, 40);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(128, 17);
            this.checkBox1.TabIndex = 49;
            this.checkBox1.Text = "Buscar por proveedor";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // WFReporteExistencias
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(928, 749);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cmbProvedor);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbArticuloF);
            this.Controls.Add(this.cmbArticuloI);
            this.Controls.Add(this.cmbSucursal);
            this.Controls.Add(this.reportViewer1);
            this.KeyPreview = true;
            this.Name = "WFReporteExistencias";
            this.Text = "Reporte Existencias";
            this.Load += new System.EventHandler(this.WFReporteExistencias_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.WF_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.spConsultaReporteExistenciasBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ReporteExistencia)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboArticuloBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.auxiliares)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboArticuloBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spSucursalesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboProveedorBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.auxiliaresBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.BindingSource spConsultaReporteExistenciasBindingSource;
        private ReporteExistencia ReporteExistencia;
        private ReporteExistenciaTableAdapters.spConsultaReporteExistenciasTableAdapter spConsultaReporteExistenciasTableAdapter;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbArticuloF;
        private System.Windows.Forms.ComboBox cmbArticuloI;
        private System.Windows.Forms.ComboBox cmbSucursal;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbProvedor;
        private Auxiliares auxiliares;
        private System.Windows.Forms.BindingSource spComboProveedorBindingSource;
        private AuxiliaresTableAdapters.spComboProveedorTableAdapter spComboProveedorTableAdapter;
        private System.Windows.Forms.BindingSource spSucursalesBindingSource;
        private AuxiliaresTableAdapters.spSucursalesTableAdapter spSucursalesTableAdapter;
        private System.Windows.Forms.BindingSource auxiliaresBindingSource;
        private System.Windows.Forms.BindingSource spComboArticuloBindingSource;
        private AuxiliaresTableAdapters.spComboArticuloTableAdapter spComboArticuloTableAdapter;
        private System.Windows.Forms.BindingSource spComboArticuloBindingSource1;
        private System.Windows.Forms.CheckBox checkBox1;
    }
}