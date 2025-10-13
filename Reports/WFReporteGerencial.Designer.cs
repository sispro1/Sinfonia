namespace Reports
{
    partial class WFReporteGerencial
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
            this.spConsultaReporteGerencialBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.ReporteGerencial = new Reports.ReporteGerencial();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.tbFechaFin = new System.Windows.Forms.DateTimePicker();
            this.tbFechaIni = new System.Windows.Forms.DateTimePicker();
            this.cmbSucursal = new System.Windows.Forms.ComboBox();
            this.spSucursalesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.auxiliares = new Reports.Auxiliares();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbCaja = new System.Windows.Forms.ComboBox();
            this.spComboCajaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.spComboMCTipoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.button1 = new System.Windows.Forms.Button();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.spConsultaReporteGerencialTableAdapter = new Reports.ReporteGerencialTableAdapters.spConsultaReporteGerencialTableAdapter();
            this.spSucursalesTableAdapter = new Reports.AuxiliaresTableAdapters.spSucursalesTableAdapter();
            this.spComboMCTipoTableAdapter = new Reports.AuxiliaresTableAdapters.spComboMCTipoTableAdapter();
            this.spComboCajaTableAdapter = new Reports.AuxiliaresTableAdapters.spComboCajaTableAdapter();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.chk_12 = new System.Windows.Forms.CheckBox();
            this.chk_15 = new System.Windows.Forms.CheckBox();
            this.chk_2 = new System.Windows.Forms.CheckBox();
            this.chk_14 = new System.Windows.Forms.CheckBox();
            this.chk_5 = new System.Windows.Forms.CheckBox();
            this.chk_4 = new System.Windows.Forms.CheckBox();
            this.chk_13 = new System.Windows.Forms.CheckBox();
            this.chk_10 = new System.Windows.Forms.CheckBox();
            this.chk_7 = new System.Windows.Forms.CheckBox();
            this.chk_1 = new System.Windows.Forms.CheckBox();
            this.chk_11 = new System.Windows.Forms.CheckBox();
            this.chk_3 = new System.Windows.Forms.CheckBox();
            this.chk_6 = new System.Windows.Forms.CheckBox();
            this.chk_9 = new System.Windows.Forms.CheckBox();
            this.chk_8 = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.spConsultaReporteGerencialBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ReporteGerencial)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spSucursalesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.auxiliares)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboCajaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboMCTipoBindingSource)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // spConsultaReporteGerencialBindingSource
            // 
            this.spConsultaReporteGerencialBindingSource.DataMember = "spConsultaReporteGerencial";
            this.spConsultaReporteGerencialBindingSource.DataSource = this.ReporteGerencial;
            // 
            // ReporteGerencial
            // 
            this.ReporteGerencial.DataSetName = "ReporteGerencial";
            this.ReporteGerencial.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label6.Location = new System.Drawing.Point(847, 25);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(57, 13);
            this.label6.TabIndex = 17;
            this.label6.Text = "Fecha Fin:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label5.Location = new System.Drawing.Point(597, 24);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(68, 13);
            this.label5.TabIndex = 16;
            this.label5.Text = "Fecha Inicio:";
            // 
            // tbFechaFin
            // 
            this.tbFechaFin.CustomFormat = "dd-MM-yyyy";
            this.tbFechaFin.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.tbFechaFin.Location = new System.Drawing.Point(923, 22);
            this.tbFechaFin.Name = "tbFechaFin";
            this.tbFechaFin.Size = new System.Drawing.Size(141, 20);
            this.tbFechaFin.TabIndex = 15;
            // 
            // tbFechaIni
            // 
            this.tbFechaIni.CustomFormat = "dd-MM-yyyy";
            this.tbFechaIni.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.tbFechaIni.Location = new System.Drawing.Point(671, 22);
            this.tbFechaIni.Name = "tbFechaIni";
            this.tbFechaIni.Size = new System.Drawing.Size(143, 20);
            this.tbFechaIni.TabIndex = 14;
            // 
            // cmbSucursal
            // 
            this.cmbSucursal.DataSource = this.spSucursalesBindingSource;
            this.cmbSucursal.DisplayMember = "nombreSuc";
            this.cmbSucursal.FormattingEnabled = true;
            this.cmbSucursal.Location = new System.Drawing.Point(99, 27);
            this.cmbSucursal.Name = "cmbSucursal";
            this.cmbSucursal.Size = new System.Drawing.Size(258, 21);
            this.cmbSucursal.TabIndex = 19;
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
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label2.Location = new System.Drawing.Point(28, 28);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(51, 13);
            this.label2.TabIndex = 18;
            this.label2.Text = "Sucursal:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(375, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(31, 13);
            this.label1.TabIndex = 20;
            this.label1.Text = "Caja:";
            // 
            // cmbCaja
            // 
            this.cmbCaja.DataSource = this.spComboCajaBindingSource;
            this.cmbCaja.DisplayMember = "nombre";
            this.cmbCaja.FormattingEnabled = true;
            this.cmbCaja.Location = new System.Drawing.Point(422, 25);
            this.cmbCaja.Name = "cmbCaja";
            this.cmbCaja.Size = new System.Drawing.Size(130, 21);
            this.cmbCaja.TabIndex = 21;
            this.cmbCaja.ValueMember = "idCaja";
            this.cmbCaja.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cb_KeyPress);
            // 
            // spComboCajaBindingSource
            // 
            this.spComboCajaBindingSource.DataMember = "spComboCaja";
            this.spComboCajaBindingSource.DataSource = this.auxiliares;
            // 
            // spComboMCTipoBindingSource
            // 
            this.spComboMCTipoBindingSource.DataMember = "spComboMCTipo";
            this.spComboMCTipoBindingSource.DataSource = this.auxiliares;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.button1.Location = new System.Drawing.Point(907, 142);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(163, 24);
            this.button1.TabIndex = 24;
            this.button1.Text = "Buscar";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // reportViewer1
            // 
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.spConsultaReporteGerencialBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "Reports.ReporteGerencial.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(31, 194);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Size = new System.Drawing.Size(1039, 521);
            this.reportViewer1.TabIndex = 25;
            // 
            // spConsultaReporteGerencialTableAdapter
            // 
            this.spConsultaReporteGerencialTableAdapter.ClearBeforeFill = true;
            // 
            // spSucursalesTableAdapter
            // 
            this.spSucursalesTableAdapter.ClearBeforeFill = true;
            // 
            // spComboMCTipoTableAdapter
            // 
            this.spComboMCTipoTableAdapter.ClearBeforeFill = true;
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
            this.btnLimpiar.Location = new System.Drawing.Point(723, 142);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(163, 24);
            this.btnLimpiar.TabIndex = 33;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.chk_12);
            this.groupBox1.Controls.Add(this.chk_15);
            this.groupBox1.Controls.Add(this.chk_2);
            this.groupBox1.Controls.Add(this.chk_14);
            this.groupBox1.Controls.Add(this.chk_5);
            this.groupBox1.Controls.Add(this.chk_4);
            this.groupBox1.Controls.Add(this.chk_13);
            this.groupBox1.Controls.Add(this.chk_10);
            this.groupBox1.Controls.Add(this.chk_7);
            this.groupBox1.Controls.Add(this.chk_1);
            this.groupBox1.Controls.Add(this.chk_11);
            this.groupBox1.Controls.Add(this.chk_3);
            this.groupBox1.Controls.Add(this.chk_6);
            this.groupBox1.Controls.Add(this.chk_9);
            this.groupBox1.Controls.Add(this.chk_8);
            this.groupBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.groupBox1.Location = new System.Drawing.Point(31, 54);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1039, 82);
            this.groupBox1.TabIndex = 34;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Movimientos de almacén";
            // 
            // chk_12
            // 
            this.chk_12.AutoSize = true;
            this.chk_12.Checked = true;
            this.chk_12.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_12.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.chk_12.Location = new System.Drawing.Point(486, 59);
            this.chk_12.Name = "chk_12";
            this.chk_12.Size = new System.Drawing.Size(54, 17);
            this.chk_12.TabIndex = 14;
            this.chk_12.Text = "Venta";
            this.chk_12.UseVisualStyleBackColor = true;
            this.chk_12.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // chk_15
            // 
            this.chk_15.AutoSize = true;
            this.chk_15.Checked = true;
            this.chk_15.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_15.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.chk_15.Location = new System.Drawing.Point(750, 59);
            this.chk_15.Name = "chk_15";
            this.chk_15.Size = new System.Drawing.Size(119, 17);
            this.chk_15.TabIndex = 13;
            this.chk_15.Text = "Trans sucursal (Sal)";
            this.chk_15.UseVisualStyleBackColor = true;
            this.chk_15.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // chk_2
            // 
            this.chk_2.AutoSize = true;
            this.chk_2.Checked = true;
            this.chk_2.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.chk_2.Location = new System.Drawing.Point(95, 29);
            this.chk_2.Name = "chk_2";
            this.chk_2.Size = new System.Drawing.Size(120, 17);
            this.chk_2.TabIndex = 12;
            this.chk_2.Text = "Trans sucursal (Ent)";
            this.chk_2.UseVisualStyleBackColor = true;
            this.chk_2.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // chk_14
            // 
            this.chk_14.AutoSize = true;
            this.chk_14.Checked = true;
            this.chk_14.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_14.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.chk_14.Location = new System.Drawing.Point(610, 59);
            this.chk_14.Name = "chk_14";
            this.chk_14.Size = new System.Drawing.Size(134, 17);
            this.chk_14.TabIndex = 11;
            this.chk_14.Text = "Trans Auto Super (Ent)";
            this.chk_14.UseVisualStyleBackColor = true;
            this.chk_14.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // chk_5
            // 
            this.chk_5.AutoSize = true;
            this.chk_5.Checked = true;
            this.chk_5.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_5.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.chk_5.Location = new System.Drawing.Point(487, 29);
            this.chk_5.Name = "chk_5";
            this.chk_5.Size = new System.Drawing.Size(120, 17);
            this.chk_5.TabIndex = 10;
            this.chk_5.Text = "Trans almacen (Sal)";
            this.chk_5.UseVisualStyleBackColor = true;
            this.chk_5.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // chk_4
            // 
            this.chk_4.AutoSize = true;
            this.chk_4.Checked = true;
            this.chk_4.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_4.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.chk_4.Location = new System.Drawing.Point(360, 29);
            this.chk_4.Name = "chk_4";
            this.chk_4.Size = new System.Drawing.Size(121, 17);
            this.chk_4.TabIndex = 9;
            this.chk_4.Text = "Trans almacen (Ent)";
            this.chk_4.UseVisualStyleBackColor = true;
            this.chk_4.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // chk_13
            // 
            this.chk_13.AutoSize = true;
            this.chk_13.Checked = true;
            this.chk_13.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_13.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.chk_13.Location = new System.Drawing.Point(546, 59);
            this.chk_13.Name = "chk_13";
            this.chk_13.Size = new System.Drawing.Size(58, 17);
            this.chk_13.TabIndex = 8;
            this.chk_13.Text = "Merma";
            this.chk_13.UseVisualStyleBackColor = true;
            this.chk_13.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // chk_10
            // 
            this.chk_10.AutoSize = true;
            this.chk_10.Checked = true;
            this.chk_10.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_10.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.chk_10.Location = new System.Drawing.Point(246, 59);
            this.chk_10.Name = "chk_10";
            this.chk_10.Size = new System.Drawing.Size(131, 17);
            this.chk_10.TabIndex = 7;
            this.chk_10.Text = "Devolución proveedor";
            this.chk_10.UseVisualStyleBackColor = true;
            this.chk_10.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // chk_7
            // 
            this.chk_7.AutoSize = true;
            this.chk_7.Checked = true;
            this.chk_7.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_7.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.chk_7.Location = new System.Drawing.Point(725, 29);
            this.chk_7.Name = "chk_7";
            this.chk_7.Size = new System.Drawing.Size(114, 17);
            this.chk_7.TabIndex = 6;
            this.chk_7.Text = "Devolución cliente";
            this.chk_7.UseVisualStyleBackColor = true;
            this.chk_7.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // chk_1
            // 
            this.chk_1.AutoSize = true;
            this.chk_1.Checked = true;
            this.chk_1.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.chk_1.Location = new System.Drawing.Point(17, 29);
            this.chk_1.Name = "chk_1";
            this.chk_1.Size = new System.Drawing.Size(62, 17);
            this.chk_1.TabIndex = 5;
            this.chk_1.Text = "Compra";
            this.chk_1.UseVisualStyleBackColor = true;
            this.chk_1.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // chk_11
            // 
            this.chk_11.AutoSize = true;
            this.chk_11.Checked = true;
            this.chk_11.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_11.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.chk_11.Location = new System.Drawing.Point(383, 59);
            this.chk_11.Name = "chk_11";
            this.chk_11.Size = new System.Drawing.Size(97, 17);
            this.chk_11.TabIndex = 4;
            this.chk_11.Text = "Auditoria salida";
            this.chk_11.UseVisualStyleBackColor = true;
            this.chk_11.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // chk_3
            // 
            this.chk_3.AutoSize = true;
            this.chk_3.Checked = true;
            this.chk_3.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_3.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.chk_3.Location = new System.Drawing.Point(221, 29);
            this.chk_3.Name = "chk_3";
            this.chk_3.Size = new System.Drawing.Size(133, 17);
            this.chk_3.TabIndex = 3;
            this.chk_3.Text = "Trans Auto Super (Sal)";
            this.chk_3.UseVisualStyleBackColor = true;
            this.chk_3.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // chk_6
            // 
            this.chk_6.AutoSize = true;
            this.chk_6.Checked = true;
            this.chk_6.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_6.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.chk_6.Location = new System.Drawing.Point(613, 29);
            this.chk_6.Name = "chk_6";
            this.chk_6.Size = new System.Drawing.Size(106, 17);
            this.chk_6.TabIndex = 2;
            this.chk_6.Text = "Auditoria entrada";
            this.chk_6.UseVisualStyleBackColor = true;
            this.chk_6.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // chk_9
            // 
            this.chk_9.AutoSize = true;
            this.chk_9.Checked = true;
            this.chk_9.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_9.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.chk_9.Location = new System.Drawing.Point(106, 59);
            this.chk_9.Name = "chk_9";
            this.chk_9.Size = new System.Drawing.Size(129, 17);
            this.chk_9.TabIndex = 1;
            this.chk_9.Text = "Ajuste Inventario (Sal)";
            this.chk_9.UseVisualStyleBackColor = true;
            this.chk_9.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // chk_8
            // 
            this.chk_8.AutoSize = true;
            this.chk_8.Checked = true;
            this.chk_8.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_8.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.chk_8.Location = new System.Drawing.Point(845, 29);
            this.chk_8.Name = "chk_8";
            this.chk_8.Size = new System.Drawing.Size(130, 17);
            this.chk_8.TabIndex = 0;
            this.chk_8.Text = "Ajuste Inventario (Ent)";
            this.chk_8.UseVisualStyleBackColor = true;
            this.chk_8.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // WFReporteGerencial
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1106, 742);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.reportViewer1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.cmbCaja);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbSucursal);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.tbFechaFin);
            this.Controls.Add(this.tbFechaIni);
            this.KeyPreview = true;
            this.Name = "WFReporteGerencial";
            this.Text = "Reporte Gerencial";
            this.Load += new System.EventHandler(this.WFReporteGerencial_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.WF_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.spConsultaReporteGerencialBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ReporteGerencial)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spSucursalesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.auxiliares)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboCajaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboMCTipoBindingSource)).EndInit();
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
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbCaja;
        private System.Windows.Forms.Button button1;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.BindingSource spConsultaReporteGerencialBindingSource;
        private ReporteGerencial ReporteGerencial;
        private ReporteGerencialTableAdapters.spConsultaReporteGerencialTableAdapter spConsultaReporteGerencialTableAdapter;
        private Auxiliares auxiliares;
        private System.Windows.Forms.BindingSource spSucursalesBindingSource;
        private AuxiliaresTableAdapters.spSucursalesTableAdapter spSucursalesTableAdapter;
        private System.Windows.Forms.BindingSource spComboMCTipoBindingSource;
        private AuxiliaresTableAdapters.spComboMCTipoTableAdapter spComboMCTipoTableAdapter;
        private System.Windows.Forms.BindingSource spComboCajaBindingSource;
        private AuxiliaresTableAdapters.spComboCajaTableAdapter spComboCajaTableAdapter;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox chk_12;
        private System.Windows.Forms.CheckBox chk_15;
        private System.Windows.Forms.CheckBox chk_2;
        private System.Windows.Forms.CheckBox chk_14;
        private System.Windows.Forms.CheckBox chk_5;
        private System.Windows.Forms.CheckBox chk_4;
        private System.Windows.Forms.CheckBox chk_13;
        private System.Windows.Forms.CheckBox chk_10;
        private System.Windows.Forms.CheckBox chk_7;
        private System.Windows.Forms.CheckBox chk_1;
        private System.Windows.Forms.CheckBox chk_11;
        private System.Windows.Forms.CheckBox chk_3;
        private System.Windows.Forms.CheckBox chk_6;
        private System.Windows.Forms.CheckBox chk_9;
        private System.Windows.Forms.CheckBox chk_8;
    }
}