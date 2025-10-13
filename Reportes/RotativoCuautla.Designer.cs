namespace Reportes
{
    partial class RotativoCuautla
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
            this.DatosRotativoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.lblArticulo = new System.Windows.Forms.Label();
            this.lblFamilia = new System.Windows.Forms.Label();
            this.lblLinea = new System.Windows.Forms.Label();
            this.lblProveedor = new System.Windows.Forms.Label();
            this.cmdGenerar = new System.Windows.Forms.Button();
            this.cmdLimpiar = new System.Windows.Forms.Button();
            this.txtArticulo = new System.Windows.Forms.TextBox();
            this.cbFamilia = new System.Windows.Forms.ComboBox();
            this.cbLinea = new System.Windows.Forms.ComboBox();
            this.cbProveedor = new System.Windows.Forms.ComboBox();
            this.rvReporte = new Microsoft.Reporting.WinForms.ReportViewer();
            this.lblCI = new System.Windows.Forms.Label();
            this.lblCF = new System.Windows.Forms.Label();
            this.cbCI = new System.Windows.Forms.ComboBox();
            this.cbCF = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.DatosRotativoBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // DatosRotativoBindingSource
            // 
            this.DatosRotativoBindingSource.DataSource = typeof(Reportes.DatosRotativo);
            // 
            // lblArticulo
            // 
            this.lblArticulo.AutoSize = true;
            this.lblArticulo.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblArticulo.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblArticulo.Location = new System.Drawing.Point(12, 12);
            this.lblArticulo.Name = "lblArticulo";
            this.lblArticulo.Size = new System.Drawing.Size(59, 18);
            this.lblArticulo.TabIndex = 8;
            this.lblArticulo.Text = "Artículo";
            // 
            // lblFamilia
            // 
            this.lblFamilia.AutoSize = true;
            this.lblFamilia.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFamilia.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblFamilia.Location = new System.Drawing.Point(12, 56);
            this.lblFamilia.Name = "lblFamilia";
            this.lblFamilia.Size = new System.Drawing.Size(60, 18);
            this.lblFamilia.TabIndex = 9;
            this.lblFamilia.Text = "Familia";
            // 
            // lblLinea
            // 
            this.lblLinea.AutoSize = true;
            this.lblLinea.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLinea.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblLinea.Location = new System.Drawing.Point(540, 13);
            this.lblLinea.Name = "lblLinea";
            this.lblLinea.Size = new System.Drawing.Size(65, 18);
            this.lblLinea.TabIndex = 10;
            this.lblLinea.Text = "Línea N.";
            // 
            // lblProveedor
            // 
            this.lblProveedor.AutoSize = true;
            this.lblProveedor.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProveedor.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblProveedor.Location = new System.Drawing.Point(540, 57);
            this.lblProveedor.Name = "lblProveedor";
            this.lblProveedor.Size = new System.Drawing.Size(81, 18);
            this.lblProveedor.TabIndex = 11;
            this.lblProveedor.Text = "Proveedor";
            // 
            // cmdGenerar
            // 
            this.cmdGenerar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.cmdGenerar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.cmdGenerar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdGenerar.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdGenerar.ForeColor = System.Drawing.SystemColors.Window;
            this.cmdGenerar.Location = new System.Drawing.Point(1092, 9);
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
            this.cmdLimpiar.Location = new System.Drawing.Point(1092, 51);
            this.cmdLimpiar.Name = "cmdLimpiar";
            this.cmdLimpiar.Size = new System.Drawing.Size(100, 30);
            this.cmdLimpiar.TabIndex = 6;
            this.cmdLimpiar.Text = "Limpiar";
            this.cmdLimpiar.UseVisualStyleBackColor = false;
            this.cmdLimpiar.Click += new System.EventHandler(this.cmdLimpiar_Click);
            // 
            // txtArticulo
            // 
            this.txtArticulo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtArticulo.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtArticulo.Location = new System.Drawing.Point(85, 9);
            this.txtArticulo.Name = "txtArticulo";
            this.txtArticulo.Size = new System.Drawing.Size(442, 26);
            this.txtArticulo.TabIndex = 1;
            // 
            // cbFamilia
            // 
            this.cbFamilia.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbFamilia.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbFamilia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFamilia.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbFamilia.FormattingEnabled = true;
            this.cbFamilia.Location = new System.Drawing.Point(85, 53);
            this.cbFamilia.Name = "cbFamilia";
            this.cbFamilia.Size = new System.Drawing.Size(442, 26);
            this.cbFamilia.TabIndex = 2;
            // 
            // cbLinea
            // 
            this.cbLinea.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbLinea.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbLinea.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbLinea.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbLinea.FormattingEnabled = true;
            this.cbLinea.Location = new System.Drawing.Point(628, 9);
            this.cbLinea.Name = "cbLinea";
            this.cbLinea.Size = new System.Drawing.Size(450, 26);
            this.cbLinea.TabIndex = 3;
            // 
            // cbProveedor
            // 
            this.cbProveedor.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbProveedor.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbProveedor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbProveedor.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbProveedor.FormattingEnabled = true;
            this.cbProveedor.Location = new System.Drawing.Point(628, 55);
            this.cbProveedor.Name = "cbProveedor";
            this.cbProveedor.Size = new System.Drawing.Size(450, 26);
            this.cbProveedor.TabIndex = 4;
            // 
            // rvReporte
            // 
            reportDataSource1.Name = "DataSetRotativo";
            reportDataSource1.Value = this.DatosRotativoBindingSource;
            this.rvReporte.LocalReport.DataSources.Add(reportDataSource1);
            this.rvReporte.LocalReport.ReportEmbeddedResource = "Reportes.RotativoCuautla.rdlc";
            this.rvReporte.Location = new System.Drawing.Point(12, 134);
            this.rvReporte.Name = "rvReporte";
            this.rvReporte.Size = new System.Drawing.Size(1180, 550);
            this.rvReporte.TabIndex = 7;
            // 
            // lblCI
            // 
            this.lblCI.AutoSize = true;
            this.lblCI.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCI.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblCI.Location = new System.Drawing.Point(12, 99);
            this.lblCI.Name = "lblCI";
            this.lblCI.Size = new System.Drawing.Size(67, 18);
            this.lblCI.TabIndex = 12;
            this.lblCI.Text = "C. Inicial";
            // 
            // lblCF
            // 
            this.lblCF.AutoSize = true;
            this.lblCF.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCF.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblCF.Location = new System.Drawing.Point(543, 99);
            this.lblCF.Name = "lblCF";
            this.lblCF.Size = new System.Drawing.Size(62, 18);
            this.lblCF.TabIndex = 13;
            this.lblCF.Text = "C. Final";
            // 
            // cbCI
            // 
            this.cbCI.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbCI.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbCI.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCI.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbCI.FormattingEnabled = true;
            this.cbCI.Location = new System.Drawing.Point(85, 96);
            this.cbCI.Name = "cbCI";
            this.cbCI.Size = new System.Drawing.Size(440, 26);
            this.cbCI.TabIndex = 14;
            // 
            // cbCF
            // 
            this.cbCF.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbCF.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbCF.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCF.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbCF.FormattingEnabled = true;
            this.cbCF.Location = new System.Drawing.Point(628, 96);
            this.cbCF.Name = "cbCF";
            this.cbCF.Size = new System.Drawing.Size(450, 26);
            this.cbCF.TabIndex = 15;
            // 
            // Rotativo
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1204, 696);
            this.Controls.Add(this.cbCF);
            this.Controls.Add(this.cbCI);
            this.Controls.Add(this.lblCF);
            this.Controls.Add(this.lblCI);
            this.Controls.Add(this.rvReporte);
            this.Controls.Add(this.cbProveedor);
            this.Controls.Add(this.cbLinea);
            this.Controls.Add(this.cbFamilia);
            this.Controls.Add(this.txtArticulo);
            this.Controls.Add(this.cmdLimpiar);
            this.Controls.Add(this.cmdGenerar);
            this.Controls.Add(this.lblProveedor);
            this.Controls.Add(this.lblLinea);
            this.Controls.Add(this.lblFamilia);
            this.Controls.Add(this.lblArticulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Rotativo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reporte De Rotativo";
            this.Load += new System.EventHandler(this.Rotativo_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DatosRotativoBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblArticulo;
        private System.Windows.Forms.Label lblFamilia;
        private System.Windows.Forms.Label lblLinea;
        private System.Windows.Forms.Label lblProveedor;
        private System.Windows.Forms.Button cmdGenerar;
        private System.Windows.Forms.Button cmdLimpiar;
        private System.Windows.Forms.TextBox txtArticulo;
        private System.Windows.Forms.ComboBox cbFamilia;
        private System.Windows.Forms.ComboBox cbLinea;
        private System.Windows.Forms.ComboBox cbProveedor;
        private Microsoft.Reporting.WinForms.ReportViewer rvReporte;
        private System.Windows.Forms.BindingSource DatosRotativoBindingSource;
        private System.Windows.Forms.Label lblCI;
        private System.Windows.Forms.Label lblCF;
        private System.Windows.Forms.ComboBox cbCI;
        private System.Windows.Forms.ComboBox cbCF;
    }
}