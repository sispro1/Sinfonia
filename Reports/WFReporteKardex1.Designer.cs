namespace Reports
{
    partial class WFReporteKardex1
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
            this.spConsultaReporteKardexBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.ReporteKardex = new Reports.ReporteKardex();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.spSucursalesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.auxiliares = new Reports.Auxiliares();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.spComboArticuloBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.comboBox3 = new System.Windows.Forms.ComboBox();
            this.spComboArticuloBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.spSucursalesTableAdapter = new Reports.AuxiliaresTableAdapters.spSucursalesTableAdapter();
            this.spComboArticuloTableAdapter = new Reports.AuxiliaresTableAdapters.spComboArticuloTableAdapter();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.button1 = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.tbFechaFin = new System.Windows.Forms.DateTimePicker();
            this.tbFechaIni = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.spConsultaReporteKardexTableAdapter = new Reports.ReporteKardexTableAdapters.spConsultaReporteKardexTableAdapter();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.ReporteListaPrecios = new Reports.ReporteListaPrecios();
            this.spConsultaReporteListaPreciosBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.spConsultaReporteListaPreciosTableAdapter = new Reports.ReporteListaPreciosTableAdapters.spConsultaReporteListaPreciosTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.spConsultaReporteKardexBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ReporteKardex)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spSucursalesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.auxiliares)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboArticuloBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboArticuloBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ReporteListaPrecios)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spConsultaReporteListaPreciosBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // spConsultaReporteKardexBindingSource
            // 
            this.spConsultaReporteKardexBindingSource.DataMember = "spConsultaReporteKardex";
            this.spConsultaReporteKardexBindingSource.DataSource = this.ReporteKardex;
            // 
            // ReporteKardex
            // 
            this.ReporteKardex.DataSetName = "ReporteKardex";
            this.ReporteKardex.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // comboBox1
            // 
            this.comboBox1.DataSource = this.spSucursalesBindingSource;
            this.comboBox1.DisplayMember = "nombreSuc";
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(791, 18);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(257, 21);
            this.comboBox1.TabIndex = 0;
            this.comboBox1.ValueMember = "idSuc";
            this.comboBox1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cb_KeyPress);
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
            // comboBox2
            // 
            this.comboBox2.DataSource = this.spComboArticuloBindingSource;
            this.comboBox2.DisplayMember = "nombre";
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Location = new System.Drawing.Point(444, 20);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(247, 21);
            this.comboBox2.TabIndex = 1;
            this.comboBox2.ValueMember = "nombre";
            // 
            // spComboArticuloBindingSource
            // 
            this.spComboArticuloBindingSource.DataMember = "spComboArticulo";
            this.spComboArticuloBindingSource.DataSource = this.auxiliares;
            // 
            // comboBox3
            // 
            this.comboBox3.DataSource = this.spComboArticuloBindingSource1;
            this.comboBox3.DisplayMember = "nombre";
            this.comboBox3.FormattingEnabled = true;
            this.comboBox3.Location = new System.Drawing.Point(444, 70);
            this.comboBox3.Name = "comboBox3";
            this.comboBox3.Size = new System.Drawing.Size(247, 21);
            this.comboBox3.TabIndex = 2;
            this.comboBox3.ValueMember = "nombre";
            // 
            // spComboArticuloBindingSource1
            // 
            this.spComboArticuloBindingSource1.DataMember = "spComboArticulo";
            this.spComboArticuloBindingSource1.DataSource = this.auxiliares;
            // 
            // spSucursalesTableAdapter
            // 
            this.spSucursalesTableAdapter.ClearBeforeFill = true;
            // 
            // spComboArticuloTableAdapter
            // 
            this.spComboArticuloTableAdapter.ClearBeforeFill = true;
            // 
            // reportViewer1
            // 
            reportDataSource1.Name = "DataSet2";
            reportDataSource1.Value = this.spConsultaReporteKardexBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "Reports.ReporteKardex.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(27, 105);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Size = new System.Drawing.Size(1021, 614);
            this.reportViewer1.TabIndex = 3;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.button1.Location = new System.Drawing.Point(936, 69);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(112, 24);
            this.button1.TabIndex = 35;
            this.button1.Text = "Buscar";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label6.Location = new System.Drawing.Point(35, 73);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(57, 13);
            this.label6.TabIndex = 34;
            this.label6.Text = "Fecha Fin:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label5.Location = new System.Drawing.Point(35, 23);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(68, 13);
            this.label5.TabIndex = 33;
            this.label5.Text = "Fecha Inicio:";
            // 
            // tbFechaFin
            // 
            this.tbFechaFin.CustomFormat = "dd-MM-yyyy";
            this.tbFechaFin.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.tbFechaFin.Location = new System.Drawing.Point(114, 69);
            this.tbFechaFin.Name = "tbFechaFin";
            this.tbFechaFin.Size = new System.Drawing.Size(239, 20);
            this.tbFechaFin.TabIndex = 32;
            // 
            // tbFechaIni
            // 
            this.tbFechaIni.CustomFormat = "dd-MM-yyyy";
            this.tbFechaIni.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.tbFechaIni.Location = new System.Drawing.Point(114, 21);
            this.tbFechaIni.Name = "tbFechaIni";
            this.tbFechaIni.Size = new System.Drawing.Size(239, 20);
            this.tbFechaIni.TabIndex = 31;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(712, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 13);
            this.label1.TabIndex = 30;
            this.label1.Text = "Sucursal:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label3.Location = new System.Drawing.Point(365, 23);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 13);
            this.label3.TabIndex = 36;
            this.label3.Text = "Articulo Inicio:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label2.Location = new System.Drawing.Point(369, 73);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 13);
            this.label2.TabIndex = 37;
            this.label2.Text = "Articulo Fin:";
            // 
            // spConsultaReporteKardexTableAdapter
            // 
            this.spConsultaReporteKardexTableAdapter.ClearBeforeFill = true;
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnLimpiar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLimpiar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnLimpiar.Location = new System.Drawing.Point(791, 69);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(112, 24);
            this.btnLimpiar.TabIndex = 38;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // ReporteListaPrecios
            // 
            this.ReporteListaPrecios.DataSetName = "ReporteListaPrecios";
            this.ReporteListaPrecios.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // spConsultaReporteListaPreciosBindingSource
            // 
            this.spConsultaReporteListaPreciosBindingSource.DataMember = "spConsultaReporteListaPrecios";
            this.spConsultaReporteListaPreciosBindingSource.DataSource = this.ReporteListaPrecios;
            // 
            // spConsultaReporteListaPreciosTableAdapter
            // 
            this.spConsultaReporteListaPreciosTableAdapter.ClearBeforeFill = true;
            // 
            // WFReporteKardex1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1135, 742);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.tbFechaFin);
            this.Controls.Add(this.tbFechaIni);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.reportViewer1);
            this.Controls.Add(this.comboBox3);
            this.Controls.Add(this.comboBox2);
            this.Controls.Add(this.comboBox1);
            this.KeyPreview = true;
            this.Name = "WFReporteKardex1";
            this.Text = "Kardex";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.WF_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.spConsultaReporteKardexBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ReporteKardex)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spSucursalesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.auxiliares)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboArticuloBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboArticuloBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ReporteListaPrecios)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spConsultaReporteListaPreciosBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.ComboBox comboBox3;
        private Auxiliares auxiliares;
        private System.Windows.Forms.BindingSource spSucursalesBindingSource;
        private AuxiliaresTableAdapters.spSucursalesTableAdapter spSucursalesTableAdapter;
        private System.Windows.Forms.BindingSource spComboArticuloBindingSource;
        private AuxiliaresTableAdapters.spComboArticuloTableAdapter spComboArticuloTableAdapter;
        private System.Windows.Forms.BindingSource spComboArticuloBindingSource1;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.BindingSource spConsultaReporteKardexBindingSource;
        private ReporteKardex ReporteKardex;
        private ReporteKardexTableAdapters.spConsultaReporteKardexTableAdapter spConsultaReporteKardexTableAdapter;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker tbFechaFin;
        private System.Windows.Forms.DateTimePicker tbFechaIni;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.BindingSource spConsultaReporteListaPreciosBindingSource;
        private ReporteListaPrecios ReporteListaPrecios;
        private ReporteListaPreciosTableAdapters.spConsultaReporteListaPreciosTableAdapter spConsultaReporteListaPreciosTableAdapter;
    }
}