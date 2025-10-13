using System.Windows.Forms;
namespace Reports
{
    partial class WFReporteFormasDePago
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
            this.spConsultaReporteFormasPagoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.ReporteFormadePagos = new Reports.ReporteFormadePagos();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.spConsultaReporteFormasPagoTableAdapter = new Reports.ReporteFormadePagosTableAdapters.spConsultaReporteFormasPagoTableAdapter();
            this.button1 = new System.Windows.Forms.Button();
            this.cmbFormaPago = new System.Windows.Forms.ComboBox();
            this.spComboFormaPagoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.auxiliares = new Reports.Auxiliares();
            this.spComboFormaPagoTableAdapter = new Reports.AuxiliaresTableAdapters.spComboFormaPagoTableAdapter();
            this.tbFechaIni = new System.Windows.Forms.DateTimePicker();
            this.tbFechaFin = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbSucursal = new System.Windows.Forms.ComboBox();
            this.spSucursalesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.spSucursalesTableAdapter = new Reports.AuxiliaresTableAdapters.spSucursalesTableAdapter();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbTipo = new System.Windows.Forms.ComboBox();
            this.spComboMovCajaTipoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.cmbConcepto = new System.Windows.Forms.ComboBox();
            this.spComboMovCajaConceptoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.label4 = new System.Windows.Forms.Label();
            this.spComboMovCajaConceptoTableAdapter = new Reports.AuxiliaresTableAdapters.spComboMovCajaConceptoTableAdapter();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.spComboMovCajaTipoTableAdapter = new Reports.AuxiliaresTableAdapters.spComboMovCajaTipoTableAdapter();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.cmbActivo = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.spConsultaReporteFormasPagoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ReporteFormadePagos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboFormaPagoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.auxiliares)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spSucursalesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboMovCajaTipoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboMovCajaConceptoBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // spConsultaReporteFormasPagoBindingSource
            // 
            this.spConsultaReporteFormasPagoBindingSource.DataMember = "spConsultaReporteFormasPago";
            this.spConsultaReporteFormasPagoBindingSource.DataSource = this.ReporteFormadePagos;
            // 
            // ReporteFormadePagos
            // 
            this.ReporteFormadePagos.DataSetName = "ReporteFormadePagos";
            this.ReporteFormadePagos.EnforceConstraints = false;
            this.ReporteFormadePagos.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // reportViewer1
            // 
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.spConsultaReporteFormasPagoBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "Reports.ReporteFormaPago.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(35, 135);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ShowPrintButton = false;
            this.reportViewer1.Size = new System.Drawing.Size(828, 582);
            this.reportViewer1.TabIndex = 0;
            // 
            // spConsultaReporteFormasPagoTableAdapter
            // 
            this.spConsultaReporteFormasPagoTableAdapter.ClearBeforeFill = true;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.button1.Location = new System.Drawing.Point(751, 85);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(112, 23);
            this.button1.TabIndex = 1;
            this.button1.Text = "Buscar";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // cmbFormaPago
            // 
            this.cmbFormaPago.DataSource = this.spComboFormaPagoBindingSource;
            this.cmbFormaPago.DisplayMember = "nombre";
            this.cmbFormaPago.FormattingEnabled = true;
            this.cmbFormaPago.Location = new System.Drawing.Point(311, 37);
            this.cmbFormaPago.Name = "cmbFormaPago";
            this.cmbFormaPago.Size = new System.Drawing.Size(186, 21);
            this.cmbFormaPago.TabIndex = 2;
            this.cmbFormaPago.ValueMember = "idPago";
            this.cmbFormaPago.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cb_KeyPress);
            // 
            // spComboFormaPagoBindingSource
            // 
            this.spComboFormaPagoBindingSource.DataMember = "spComboFormaPago";
            this.spComboFormaPagoBindingSource.DataSource = this.auxiliares;
            // 
            // auxiliares
            // 
            this.auxiliares.DataSetName = "Auxiliares";
            this.auxiliares.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // spComboFormaPagoTableAdapter
            // 
            this.spComboFormaPagoTableAdapter.ClearBeforeFill = true;
            // 
            // tbFechaIni
            // 
            this.tbFechaIni.CustomFormat = "dd-MM-yyyy";
            this.tbFechaIni.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.tbFechaIni.Location = new System.Drawing.Point(623, 34);
            this.tbFechaIni.Name = "tbFechaIni";
            this.tbFechaIni.Size = new System.Drawing.Size(100, 20);
            this.tbFechaIni.TabIndex = 3;
            // 
            // tbFechaFin
            // 
            this.tbFechaFin.CustomFormat = "dd-MM-yyyy";
            this.tbFechaFin.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.tbFechaFin.Location = new System.Drawing.Point(623, 85);
            this.tbFechaFin.Name = "tbFechaFin";
            this.tbFechaFin.Size = new System.Drawing.Size(100, 20);
            this.tbFechaFin.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(308, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "Forma de Pago:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label2.Location = new System.Drawing.Point(31, 14);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(51, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "Sucursal:";
            // 
            // cmbSucursal
            // 
            this.cmbSucursal.DataSource = this.spSucursalesBindingSource;
            this.cmbSucursal.DisplayMember = "nombreSuc";
            this.cmbSucursal.FormattingEnabled = true;
            this.cmbSucursal.Location = new System.Drawing.Point(35, 37);
            this.cmbSucursal.Name = "cmbSucursal";
            this.cmbSucursal.Size = new System.Drawing.Size(246, 21);
            this.cmbSucursal.TabIndex = 7;
            this.cmbSucursal.ValueMember = "idSuc";
            this.cmbSucursal.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cb_KeyPress);
            // 
            // spSucursalesBindingSource
            // 
            this.spSucursalesBindingSource.DataMember = "spSucursales";
            this.spSucursalesBindingSource.DataSource = this.auxiliares;
            // 
            // spSucursalesTableAdapter
            // 
            this.spSucursalesTableAdapter.ClearBeforeFill = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label3.Location = new System.Drawing.Point(32, 68);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(31, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "Tipo:";
            // 
            // cmbTipo
            // 
            this.cmbTipo.DataSource = this.spComboMovCajaTipoBindingSource;
            this.cmbTipo.DisplayMember = "descripcion";
            this.cmbTipo.FormattingEnabled = true;
            this.cmbTipo.Location = new System.Drawing.Point(34, 88);
            this.cmbTipo.Name = "cmbTipo";
            this.cmbTipo.Size = new System.Drawing.Size(247, 21);
            this.cmbTipo.TabIndex = 9;
            this.cmbTipo.ValueMember = "idMov";
            this.cmbTipo.SelectedIndexChanged += new System.EventHandler(this.cambioTipo);
            this.cmbTipo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cb_KeyPress);
            // 
            // spComboMovCajaTipoBindingSource
            // 
            this.spComboMovCajaTipoBindingSource.DataMember = "spComboMovCajaTipo";
            this.spComboMovCajaTipoBindingSource.DataSource = this.auxiliares;
            // 
            // cmbConcepto
            // 
            this.cmbConcepto.DataSource = this.spComboMovCajaConceptoBindingSource;
            this.cmbConcepto.DisplayMember = "descripcion";
            this.cmbConcepto.Enabled = false;
            this.cmbConcepto.FormattingEnabled = true;
            this.cmbConcepto.Location = new System.Drawing.Point(311, 88);
            this.cmbConcepto.Name = "cmbConcepto";
            this.cmbConcepto.Size = new System.Drawing.Size(287, 21);
            this.cmbConcepto.TabIndex = 10;
            this.cmbConcepto.ValueMember = "idMov";
            this.cmbConcepto.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cb_KeyPress);
            // 
            // spComboMovCajaConceptoBindingSource
            // 
            this.spComboMovCajaConceptoBindingSource.DataMember = "spComboMovCajaConcepto";
            this.spComboMovCajaConceptoBindingSource.DataSource = this.auxiliares;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label4.Location = new System.Drawing.Point(308, 70);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(56, 13);
            this.label4.TabIndex = 11;
            this.label4.Text = "Concepto:";
            // 
            // spComboMovCajaConceptoTableAdapter
            // 
            this.spComboMovCajaConceptoTableAdapter.ClearBeforeFill = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label5.Location = new System.Drawing.Point(620, 14);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(68, 13);
            this.label5.TabIndex = 12;
            this.label5.Text = "Fecha Inicio:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label6.Location = new System.Drawing.Point(620, 68);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(57, 13);
            this.label6.TabIndex = 13;
            this.label6.Text = "Fecha Fin:";
            // 
            // spComboMovCajaTipoTableAdapter
            // 
            this.spComboMovCajaTipoTableAdapter.ClearBeforeFill = true;
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnLimpiar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLimpiar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnLimpiar.Location = new System.Drawing.Point(751, 31);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(112, 23);
            this.btnLimpiar.TabIndex = 33;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label7.Location = new System.Drawing.Point(514, 14);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(40, 13);
            this.label7.TabIndex = 34;
            this.label7.Text = "Activo:";
            // 
            // cmbActivo
            // 
            this.cmbActivo.FormattingEnabled = true;
            this.cmbActivo.Location = new System.Drawing.Point(517, 37);
            this.cmbActivo.Name = "cmbActivo";
            this.cmbActivo.Size = new System.Drawing.Size(81, 21);
            this.cmbActivo.TabIndex = 35;
            // 
            // WFReporteFormasDePago
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(892, 742);
            this.Controls.Add(this.cmbActivo);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cmbConcepto);
            this.Controls.Add(this.cmbTipo);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmbSucursal);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbFechaFin);
            this.Controls.Add(this.tbFechaIni);
            this.Controls.Add(this.cmbFormaPago);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.reportViewer1);
            this.KeyPreview = true;
            this.Name = "WFReporteFormasDePago";
            this.Text = "Reporte Formas de Pago";
            this.Load += new System.EventHandler(this.WFReporteFormasDePago_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.WF_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.spConsultaReporteFormasPagoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ReporteFormadePagos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboFormaPagoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.auxiliares)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spSucursalesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboMovCajaTipoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spComboMovCajaConceptoBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }


        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.BindingSource spConsultaReporteFormasPagoBindingSource;
        private ReporteFormadePagos ReporteFormadePagos;
        private ReporteFormadePagosTableAdapters.spConsultaReporteFormasPagoTableAdapter spConsultaReporteFormasPagoTableAdapter;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ComboBox cmbFormaPago;
        private Auxiliares auxiliares;
        private System.Windows.Forms.BindingSource spComboFormaPagoBindingSource;
        private AuxiliaresTableAdapters.spComboFormaPagoTableAdapter spComboFormaPagoTableAdapter;
        private System.Windows.Forms.DateTimePicker tbFechaIni;
        private System.Windows.Forms.DateTimePicker tbFechaFin;
        private Label label1;
        private Label label2;
        private ComboBox cmbSucursal;
        private BindingSource spSucursalesBindingSource;
        private AuxiliaresTableAdapters.spSucursalesTableAdapter spSucursalesTableAdapter;
        private Label label3;
        private ComboBox cmbTipo;
        private ComboBox cmbConcepto;
        private Label label4;
        private BindingSource spComboMovCajaConceptoBindingSource;
        private AuxiliaresTableAdapters.spComboMovCajaConceptoTableAdapter spComboMovCajaConceptoTableAdapter;
        private Label label5;
        private Label label6;
        private BindingSource spComboMovCajaTipoBindingSource;
        private AuxiliaresTableAdapters.spComboMovCajaTipoTableAdapter spComboMovCajaTipoTableAdapter;
        private Button btnLimpiar;
        private Label label7;
        private ComboBox cmbActivo;
    }
}