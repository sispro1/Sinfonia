namespace Reportes
{
    partial class MovAuditores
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblAuditor = new System.Windows.Forms.Label();
            this.lblFI = new System.Windows.Forms.Label();
            this.cbAuditores = new System.Windows.Forms.ComboBox();
            this.cmdGenerar = new System.Windows.Forms.Button();
            this.cmdLimpiar = new System.Windows.Forms.Button();
            this.rvReporte = new Microsoft.Reporting.WinForms.ReportViewer();
            this.dtpFi = new System.Windows.Forms.DateTimePicker();
            this.lblFF = new System.Windows.Forms.Label();
            this.dtpFf = new System.Windows.Forms.DateTimePicker();
            this.dgvTotales = new System.Windows.Forms.DataGridView();
            this.DatosMovAuditoresBindingSource = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTotales)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DatosMovAuditoresBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // lblAuditor
            // 
            this.lblAuditor.AutoSize = true;
            this.lblAuditor.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAuditor.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblAuditor.Location = new System.Drawing.Point(27, 23);
            this.lblAuditor.Name = "lblAuditor";
            this.lblAuditor.Size = new System.Drawing.Size(58, 18);
            this.lblAuditor.TabIndex = 0;
            this.lblAuditor.Text = "Auditor";
            // 
            // lblFI
            // 
            this.lblFI.AutoSize = true;
            this.lblFI.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFI.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblFI.Location = new System.Drawing.Point(27, 77);
            this.lblFI.Name = "lblFI";
            this.lblFI.Size = new System.Drawing.Size(92, 18);
            this.lblFI.TabIndex = 1;
            this.lblFI.Text = "Fecha Inicio";
            // 
            // cbAuditores
            // 
            this.cbAuditores.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbAuditores.FormattingEnabled = true;
            this.cbAuditores.Location = new System.Drawing.Point(91, 20);
            this.cbAuditores.Name = "cbAuditores";
            this.cbAuditores.Size = new System.Drawing.Size(450, 26);
            this.cbAuditores.TabIndex = 2;
            // 
            // cmdGenerar
            // 
            this.cmdGenerar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.cmdGenerar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.cmdGenerar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdGenerar.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdGenerar.ForeColor = System.Drawing.SystemColors.Window;
            this.cmdGenerar.Location = new System.Drawing.Point(566, 19);
            this.cmdGenerar.Name = "cmdGenerar";
            this.cmdGenerar.Size = new System.Drawing.Size(100, 30);
            this.cmdGenerar.TabIndex = 4;
            this.cmdGenerar.Text = "Generar";
            this.cmdGenerar.UseVisualStyleBackColor = false;
            this.cmdGenerar.Click += new System.EventHandler(this.cmdGenerar_Click);
            // 
            // cmdLimpiar
            // 
            this.cmdLimpiar.BackColor = System.Drawing.SystemColors.HotTrack;
            this.cmdLimpiar.FlatAppearance.BorderColor = System.Drawing.SystemColors.HotTrack;
            this.cmdLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdLimpiar.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdLimpiar.ForeColor = System.Drawing.SystemColors.Window;
            this.cmdLimpiar.Location = new System.Drawing.Point(566, 67);
            this.cmdLimpiar.Name = "cmdLimpiar";
            this.cmdLimpiar.Size = new System.Drawing.Size(100, 30);
            this.cmdLimpiar.TabIndex = 5;
            this.cmdLimpiar.Text = "Limpiar";
            this.cmdLimpiar.UseVisualStyleBackColor = false;
            this.cmdLimpiar.Click += new System.EventHandler(this.cmdLimpiar_Click);
            // 
            // rvReporte
            // 
            reportDataSource1.Name = "DataSetMovAuditores";
            reportDataSource1.Value = this.DatosMovAuditoresBindingSource;
            this.rvReporte.LocalReport.DataSources.Add(reportDataSource1);
            this.rvReporte.LocalReport.ReportEmbeddedResource = "Reportes.MovAuditores.rdlc";
            this.rvReporte.Location = new System.Drawing.Point(12, 184);
            this.rvReporte.Name = "rvReporte";
            this.rvReporte.Size = new System.Drawing.Size(1160, 500);
            this.rvReporte.TabIndex = 6;
            // 
            // dtpFi
            // 
            this.dtpFi.CalendarFont = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFi.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFi.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFi.Location = new System.Drawing.Point(124, 71);
            this.dtpFi.Name = "dtpFi";
            this.dtpFi.Size = new System.Drawing.Size(150, 26);
            this.dtpFi.TabIndex = 7;
            this.dtpFi.Value = new System.DateTime(2019, 12, 11, 17, 46, 20, 0);
            // 
            // lblFF
            // 
            this.lblFF.AutoSize = true;
            this.lblFF.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFF.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblFF.Location = new System.Drawing.Point(307, 77);
            this.lblFF.Name = "lblFF";
            this.lblFF.Size = new System.Drawing.Size(78, 18);
            this.lblFF.TabIndex = 8;
            this.lblFF.Text = "Fecha Fin";
            // 
            // dtpFf
            // 
            this.dtpFf.CalendarFont = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFf.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFf.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFf.Location = new System.Drawing.Point(391, 71);
            this.dtpFf.Name = "dtpFf";
            this.dtpFf.Size = new System.Drawing.Size(150, 26);
            this.dtpFf.TabIndex = 9;
            this.dtpFf.Value = new System.DateTime(2019, 12, 11, 17, 46, 20, 0);
            // 
            // dgvTotales
            // 
            this.dgvTotales.AllowUserToAddRows = false;
            this.dgvTotales.AllowUserToDeleteRows = false;
            this.dgvTotales.AllowUserToResizeColumns = false;
            this.dgvTotales.AllowUserToResizeRows = false;
            this.dgvTotales.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTotales.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            this.dgvTotales.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTotales.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvTotales.ColumnHeadersHeight = 30;
            this.dgvTotales.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvTotales.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvTotales.EnableHeadersVisualStyles = false;
            this.dgvTotales.Location = new System.Drawing.Point(687, 12);
            this.dgvTotales.Name = "dgvTotales";
            this.dgvTotales.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTotales.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvTotales.RowTemplate.Height = 30;
            this.dgvTotales.Size = new System.Drawing.Size(485, 160);
            this.dgvTotales.TabIndex = 10;
            // 
            // DatosMovAuditoresBindingSource
            // 
            this.DatosMovAuditoresBindingSource.DataSource = typeof(Reportes.DatosMovAuditores);
            // 
            // MovAuditores
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 696);
            this.Controls.Add(this.dgvTotales);
            this.Controls.Add(this.dtpFf);
            this.Controls.Add(this.lblFF);
            this.Controls.Add(this.dtpFi);
            this.Controls.Add(this.rvReporte);
            this.Controls.Add(this.cmdLimpiar);
            this.Controls.Add(this.cmdGenerar);
            this.Controls.Add(this.cbAuditores);
            this.Controls.Add(this.lblFI);
            this.Controls.Add(this.lblAuditor);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MovAuditores";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reporte De Movimientos De Inventario";
            this.Load += new System.EventHandler(this.MovAuditores_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTotales)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DatosMovAuditoresBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblAuditor;
        private System.Windows.Forms.Label lblFI;
        private System.Windows.Forms.ComboBox cbAuditores;
        private System.Windows.Forms.Button cmdGenerar;
        private System.Windows.Forms.Button cmdLimpiar;
        private Microsoft.Reporting.WinForms.ReportViewer rvReporte;
        private System.Windows.Forms.DateTimePicker dtpFi;
        private System.Windows.Forms.BindingSource DatosMovAuditoresBindingSource;
        private System.Windows.Forms.Label lblFF;
        private System.Windows.Forms.DateTimePicker dtpFf;
        private System.Windows.Forms.DataGridView dgvTotales;
    }
}