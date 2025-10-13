namespace Reports
{
    partial class WFReporteRetiro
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
            this.spConsultaReporteRetirosBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.pv_sinfoniaDataSet = new Reports.pv_sinfoniaDataSet();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.tbFechaFin = new System.Windows.Forms.DateTimePicker();
            this.tbFechaIni = new System.Windows.Forms.DateTimePicker();
            this.cmbSucursal = new System.Windows.Forms.ComboBox();
            this.spSucursalesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.auxiliares = new Reports.Auxiliares();
            this.label2 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.check_1 = new System.Windows.Forms.CheckBox();
            this.check_2 = new System.Windows.Forms.CheckBox();
            this.check_3 = new System.Windows.Forms.CheckBox();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.spConsultaReporteRetirosTableAdapter = new Reports.pv_sinfoniaDataSetTableAdapters.spConsultaReporteRetirosTableAdapter();
            this.spSucursalesTableAdapter = new Reports.AuxiliaresTableAdapters.spSucursalesTableAdapter();
            this.check_4 = new System.Windows.Forms.CheckBox();
            this.check_5 = new System.Windows.Forms.CheckBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.spConsultaReporteRetirosBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pv_sinfoniaDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spSucursalesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.auxiliares)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // spConsultaReporteRetirosBindingSource
            // 
            this.spConsultaReporteRetirosBindingSource.DataMember = "spConsultaReporteRetiros";
            this.spConsultaReporteRetirosBindingSource.DataSource = this.pv_sinfoniaDataSet;
            // 
            // pv_sinfoniaDataSet
            // 
            this.pv_sinfoniaDataSet.DataSetName = "pv_sinfoniaDataSet";
            this.pv_sinfoniaDataSet.EnforceConstraints = false;
            this.pv_sinfoniaDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label6.Location = new System.Drawing.Point(62, 61);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(57, 13);
            this.label6.TabIndex = 34;
            this.label6.Text = "Fecha Fin:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label5.Location = new System.Drawing.Point(60, 20);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(68, 13);
            this.label5.TabIndex = 33;
            this.label5.Text = "Fecha Inicio:";
            // 
            // tbFechaFin
            // 
            this.tbFechaFin.CustomFormat = "dd-MM-yyyy";
            this.tbFechaFin.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.tbFechaFin.Location = new System.Drawing.Point(134, 59);
            this.tbFechaFin.Name = "tbFechaFin";
            this.tbFechaFin.Size = new System.Drawing.Size(185, 20);
            this.tbFechaFin.TabIndex = 32;
            // 
            // tbFechaIni
            // 
            this.tbFechaIni.CustomFormat = "dd-MM-yyyy";
            this.tbFechaIni.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.tbFechaIni.Location = new System.Drawing.Point(134, 18);
            this.tbFechaIni.Name = "tbFechaIni";
            this.tbFechaIni.Size = new System.Drawing.Size(185, 20);
            this.tbFechaIni.TabIndex = 31;
            // 
            // cmbSucursal
            // 
            this.cmbSucursal.DataSource = this.spSucursalesBindingSource;
            this.cmbSucursal.DisplayMember = "nombreSuc";
            this.cmbSucursal.FormattingEnabled = true;
            this.cmbSucursal.Location = new System.Drawing.Point(134, 98);
            this.cmbSucursal.Name = "cmbSucursal";
            this.cmbSucursal.Size = new System.Drawing.Size(185, 21);
            this.cmbSucursal.TabIndex = 35;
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
            this.label2.Location = new System.Drawing.Point(60, 101);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(51, 13);
            this.label2.TabIndex = 36;
            this.label2.Text = "Sucursal:";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.button1.Location = new System.Drawing.Point(706, 93);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(134, 28);
            this.button1.TabIndex = 37;
            this.button1.Text = "Buscar";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // check_1
            // 
            this.check_1.AutoSize = true;
            this.check_1.Checked = true;
            this.check_1.CheckState = System.Windows.Forms.CheckState.Checked;
            this.check_1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.check_1.Location = new System.Drawing.Point(17, 30);
            this.check_1.Name = "check_1";
            this.check_1.Size = new System.Drawing.Size(64, 17);
            this.check_1.TabIndex = 38;
            this.check_1.Text = "Habilitar";
            this.check_1.UseVisualStyleBackColor = true;
            this.check_1.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // check_2
            // 
            this.check_2.AutoSize = true;
            this.check_2.Checked = true;
            this.check_2.CheckState = System.Windows.Forms.CheckState.Checked;
            this.check_2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.check_2.Location = new System.Drawing.Point(119, 30);
            this.check_2.Name = "check_2";
            this.check_2.Size = new System.Drawing.Size(54, 17);
            this.check_2.TabIndex = 39;
            this.check_2.Text = "Cerrar";
            this.check_2.UseVisualStyleBackColor = true;
            this.check_2.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // check_3
            // 
            this.check_3.AutoSize = true;
            this.check_3.Checked = true;
            this.check_3.CheckState = System.Windows.Forms.CheckState.Checked;
            this.check_3.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.check_3.Location = new System.Drawing.Point(211, 30);
            this.check_3.Name = "check_3";
            this.check_3.Size = new System.Drawing.Size(79, 17);
            this.check_3.TabIndex = 40;
            this.check_3.Text = "Incremento";
            this.check_3.UseVisualStyleBackColor = true;
            this.check_3.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // reportViewer1
            // 
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.spConsultaReporteRetirosBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "Reports.ReporteMovimientoCaja.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(26, 139);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Size = new System.Drawing.Size(857, 582);
            this.reportViewer1.TabIndex = 41;
            // 
            // spConsultaReporteRetirosTableAdapter
            // 
            this.spConsultaReporteRetirosTableAdapter.ClearBeforeFill = true;
            // 
            // spSucursalesTableAdapter
            // 
            this.spSucursalesTableAdapter.ClearBeforeFill = true;
            // 
            // check_4
            // 
            this.check_4.AutoSize = true;
            this.check_4.Checked = true;
            this.check_4.CheckState = System.Windows.Forms.CheckState.Checked;
            this.check_4.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.check_4.Location = new System.Drawing.Point(328, 30);
            this.check_4.Name = "check_4";
            this.check_4.Size = new System.Drawing.Size(54, 17);
            this.check_4.TabIndex = 42;
            this.check_4.Text = "Retiro";
            this.check_4.UseVisualStyleBackColor = true;
            this.check_4.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // check_5
            // 
            this.check_5.AutoSize = true;
            this.check_5.Checked = true;
            this.check_5.CheckState = System.Windows.Forms.CheckState.Checked;
            this.check_5.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.check_5.Location = new System.Drawing.Point(420, 30);
            this.check_5.Name = "check_5";
            this.check_5.Size = new System.Drawing.Size(54, 17);
            this.check_5.TabIndex = 46;
            this.check_5.Text = "Gasto";
            this.check_5.UseVisualStyleBackColor = true;
            this.check_5.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.check_1);
            this.groupBox1.Controls.Add(this.check_5);
            this.groupBox1.Controls.Add(this.check_2);
            this.groupBox1.Controls.Add(this.check_4);
            this.groupBox1.Controls.Add(this.check_3);
            this.groupBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.groupBox1.Location = new System.Drawing.Point(344, 9);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(498, 70);
            this.groupBox1.TabIndex = 47;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Movimientos";
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnLimpiar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLimpiar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnLimpiar.Location = new System.Drawing.Point(533, 93);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(134, 28);
            this.btnLimpiar.TabIndex = 48;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.checkBox1.Location = new System.Drawing.Point(361, 100);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(164, 17);
            this.checkBox1.TabIndex = 49;
            this.checkBox1.Text = "Mostrar sólo cajas habilitadas";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // WFReporteRetiro
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(906, 742);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.reportViewer1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmbSucursal);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.tbFechaFin);
            this.Controls.Add(this.tbFechaIni);
            this.KeyPreview = true;
            this.Name = "WFReporteRetiro";
            this.Text = "Reporte Movimientos de Caja";
            this.Load += new System.EventHandler(this.WFReporteRetiro_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.WF_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.spConsultaReporteRetirosBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pv_sinfoniaDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spSucursalesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.auxiliares)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker tbFechaFin;
        private System.Windows.Forms.DateTimePicker tbFechaIni;
        private System.Windows.Forms.ComboBox cmbSucursal;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.CheckBox check_1;
        private System.Windows.Forms.CheckBox check_2;
        private System.Windows.Forms.CheckBox check_3;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.BindingSource spConsultaReporteRetirosBindingSource;
        private pv_sinfoniaDataSet pv_sinfoniaDataSet;
        private pv_sinfoniaDataSetTableAdapters.spConsultaReporteRetirosTableAdapter spConsultaReporteRetirosTableAdapter;
        private Auxiliares auxiliares;
        private System.Windows.Forms.BindingSource spSucursalesBindingSource;
        private AuxiliaresTableAdapters.spSucursalesTableAdapter spSucursalesTableAdapter;
        private System.Windows.Forms.CheckBox check_4;
        private System.Windows.Forms.CheckBox check_5;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.CheckBox checkBox1;
    }
}