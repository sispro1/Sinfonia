namespace Reportes
{
    partial class Kardex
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
            this.lblArticulo = new System.Windows.Forms.Label();
            this.lblAlmacen = new System.Windows.Forms.Label();
            this.lblFI = new System.Windows.Forms.Label();
            this.lblFF = new System.Windows.Forms.Label();
            this.cbAlmacen = new System.Windows.Forms.ComboBox();
            this.txtArticulo = new System.Windows.Forms.TextBox();
            this.dtpFi = new System.Windows.Forms.DateTimePicker();
            this.dtpFf = new System.Windows.Forms.DateTimePicker();
            this.rvReporte = new Microsoft.Reporting.WinForms.ReportViewer();
            this.cmdGenerar = new System.Windows.Forms.Button();
            this.cmdLimpiar = new System.Windows.Forms.Button();
            this.DatosKardexBindingSource = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.DatosKardexBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // lblArticulo
            // 
            this.lblArticulo.AutoSize = true;
            this.lblArticulo.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblArticulo.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblArticulo.Location = new System.Drawing.Point(12, 17);
            this.lblArticulo.Name = "lblArticulo";
            this.lblArticulo.Size = new System.Drawing.Size(59, 18);
            this.lblArticulo.TabIndex = 8;
            this.lblArticulo.Text = "Artículo";
            // 
            // lblAlmacen
            // 
            this.lblAlmacen.AutoSize = true;
            this.lblAlmacen.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAlmacen.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblAlmacen.Location = new System.Drawing.Point(12, 56);
            this.lblAlmacen.Name = "lblAlmacen";
            this.lblAlmacen.Size = new System.Drawing.Size(69, 18);
            this.lblAlmacen.TabIndex = 9;
            this.lblAlmacen.Text = "Almacén";
            // 
            // lblFI
            // 
            this.lblFI.AutoSize = true;
            this.lblFI.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFI.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblFI.Location = new System.Drawing.Point(382, 17);
            this.lblFI.Name = "lblFI";
            this.lblFI.Size = new System.Drawing.Size(92, 18);
            this.lblFI.TabIndex = 10;
            this.lblFI.Text = "Fecha Inicio";
            // 
            // lblFF
            // 
            this.lblFF.AutoSize = true;
            this.lblFF.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFF.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblFF.Location = new System.Drawing.Point(382, 56);
            this.lblFF.Name = "lblFF";
            this.lblFF.Size = new System.Drawing.Size(78, 18);
            this.lblFF.TabIndex = 11;
            this.lblFF.Text = "Fecha Fin";
            // 
            // cbAlmacen
            // 
            this.cbAlmacen.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbAlmacen.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbAlmacen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbAlmacen.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbAlmacen.FormattingEnabled = true;
            this.cbAlmacen.Location = new System.Drawing.Point(93, 56);
            this.cbAlmacen.Name = "cbAlmacen";
            this.cbAlmacen.Size = new System.Drawing.Size(250, 26);
            this.cbAlmacen.TabIndex = 2;
            // 
            // txtArticulo
            // 
            this.txtArticulo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtArticulo.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtArticulo.Location = new System.Drawing.Point(93, 14);
            this.txtArticulo.Name = "txtArticulo";
            this.txtArticulo.Size = new System.Drawing.Size(250, 26);
            this.txtArticulo.TabIndex = 1;
            // 
            // dtpFi
            // 
            this.dtpFi.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFi.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFi.Location = new System.Drawing.Point(480, 14);
            this.dtpFi.Name = "dtpFi";
            this.dtpFi.Size = new System.Drawing.Size(250, 26);
            this.dtpFi.TabIndex = 3;
            this.dtpFi.Value = new System.DateTime(2019, 12, 6, 17, 35, 18, 0);
            // 
            // dtpFf
            // 
            this.dtpFf.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFf.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFf.Location = new System.Drawing.Point(480, 56);
            this.dtpFf.Name = "dtpFf";
            this.dtpFf.Size = new System.Drawing.Size(250, 26);
            this.dtpFf.TabIndex = 4;
            // 
            // rvReporte
            // 
            reportDataSource1.Name = "DataSetKardex";
            reportDataSource1.Value = this.DatosKardexBindingSource;
            this.rvReporte.LocalReport.DataSources.Add(reportDataSource1);
            this.rvReporte.LocalReport.ReportEmbeddedResource = "Reportes.Kardex.rdlc";
            this.rvReporte.Location = new System.Drawing.Point(12, 101);
            this.rvReporte.Name = "rvReporte";
            this.rvReporte.Size = new System.Drawing.Size(1000, 550);
            this.rvReporte.TabIndex = 7;
            // 
            // cmdGenerar
            // 
            this.cmdGenerar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.cmdGenerar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.cmdGenerar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdGenerar.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdGenerar.ForeColor = System.Drawing.SystemColors.Window;
            this.cmdGenerar.Location = new System.Drawing.Point(769, 11);
            this.cmdGenerar.Name = "cmdGenerar";
            this.cmdGenerar.Size = new System.Drawing.Size(100, 30);
            this.cmdGenerar.TabIndex = 5;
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
            this.cmdLimpiar.Location = new System.Drawing.Point(769, 56);
            this.cmdLimpiar.Name = "cmdLimpiar";
            this.cmdLimpiar.Size = new System.Drawing.Size(100, 30);
            this.cmdLimpiar.TabIndex = 6;
            this.cmdLimpiar.Text = "Limpiar";
            this.cmdLimpiar.UseVisualStyleBackColor = false;
            this.cmdLimpiar.Click += new System.EventHandler(this.cmdLimpiar_Click);
            // 
            // DatosKardexBindingSource
            // 
            this.DatosKardexBindingSource.DataSource = typeof(Reportes.DatosKardex);
            // 
            // Kardex
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1024, 661);
            this.Controls.Add(this.cmdLimpiar);
            this.Controls.Add(this.cmdGenerar);
            this.Controls.Add(this.rvReporte);
            this.Controls.Add(this.dtpFf);
            this.Controls.Add(this.dtpFi);
            this.Controls.Add(this.txtArticulo);
            this.Controls.Add(this.cbAlmacen);
            this.Controls.Add(this.lblFF);
            this.Controls.Add(this.lblFI);
            this.Controls.Add(this.lblAlmacen);
            this.Controls.Add(this.lblArticulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Kardex";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reporte De Kardex";
            this.Load += new System.EventHandler(this.Kardex_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DatosKardexBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblArticulo;
        private System.Windows.Forms.Label lblAlmacen;
        private System.Windows.Forms.Label lblFI;
        private System.Windows.Forms.Label lblFF;
        private System.Windows.Forms.ComboBox cbAlmacen;
        private System.Windows.Forms.TextBox txtArticulo;
        private System.Windows.Forms.DateTimePicker dtpFi;
        private System.Windows.Forms.DateTimePicker dtpFf;
        private System.Windows.Forms.Button cmdGenerar;
        private System.Windows.Forms.Button cmdLimpiar;
        private System.Windows.Forms.BindingSource DatosKardexBindingSource;
        private Microsoft.Reporting.WinForms.ReportViewer rvReporte;
    }
}