namespace Reportes
{
    partial class facturacionTimbrada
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle21 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle22 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle23 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle24 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle25 = new System.Windows.Forms.DataGridViewCellStyle();
            this.cmdBuscar = new System.Windows.Forms.Button();
            this.lblfi = new System.Windows.Forms.Label();
            this.lblff = new System.Windows.Forms.Label();
            this.dtpFi = new System.Windows.Forms.DateTimePicker();
            this.dtpFf = new System.Windows.Forms.DateTimePicker();
            this.dgResultado = new System.Windows.Forms.DataGridView();
            this.lblRFC = new System.Windows.Forms.Label();
            this.txtRFC = new System.Windows.Forms.TextBox();
            this.picBuscar = new System.Windows.Forms.PictureBox();
            this.chkRFC = new System.Windows.Forms.CheckBox();
            this.cmdLimpiar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgResultado)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBuscar)).BeginInit();
            this.SuspendLayout();
            // 
            // cmdBuscar
            // 
            this.cmdBuscar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.cmdBuscar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.cmdBuscar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.cmdBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdBuscar.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdBuscar.ForeColor = System.Drawing.Color.White;
            this.cmdBuscar.Location = new System.Drawing.Point(982, 46);
            this.cmdBuscar.Name = "cmdBuscar";
            this.cmdBuscar.Size = new System.Drawing.Size(85, 30);
            this.cmdBuscar.TabIndex = 0;
            this.cmdBuscar.Text = "Buscar";
            this.cmdBuscar.UseVisualStyleBackColor = false;
            this.cmdBuscar.Click += new System.EventHandler(this.cmdBuscar_Click);
            // 
            // lblfi
            // 
            this.lblfi.AutoSize = true;
            this.lblfi.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblfi.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblfi.Location = new System.Drawing.Point(496, 29);
            this.lblfi.Name = "lblfi";
            this.lblfi.Size = new System.Drawing.Size(96, 18);
            this.lblfi.TabIndex = 1;
            this.lblfi.Text = "Fecha Inicio:";
            // 
            // lblff
            // 
            this.lblff.AutoSize = true;
            this.lblff.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblff.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblff.Location = new System.Drawing.Point(686, 29);
            this.lblff.Name = "lblff";
            this.lblff.Size = new System.Drawing.Size(82, 18);
            this.lblff.TabIndex = 2;
            this.lblff.Text = "Fecha Fin:";
            // 
            // dtpFi
            // 
            this.dtpFi.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFi.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFi.Location = new System.Drawing.Point(499, 49);
            this.dtpFi.Name = "dtpFi";
            this.dtpFi.Size = new System.Drawing.Size(150, 26);
            this.dtpFi.TabIndex = 3;
            this.dtpFi.Value = new System.DateTime(2019, 10, 28, 17, 44, 51, 0);
            // 
            // dtpFf
            // 
            this.dtpFf.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFf.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFf.Location = new System.Drawing.Point(689, 49);
            this.dtpFf.Name = "dtpFf";
            this.dtpFf.Size = new System.Drawing.Size(150, 26);
            this.dtpFf.TabIndex = 4;
            this.dtpFf.Value = new System.DateTime(2019, 10, 28, 17, 44, 47, 0);
            // 
            // dgResultado
            // 
            this.dgResultado.AllowUserToAddRows = false;
            this.dgResultado.AllowUserToDeleteRows = false;
            this.dgResultado.AllowUserToResizeColumns = false;
            this.dgResultado.AllowUserToResizeRows = false;
            dataGridViewCellStyle21.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle21.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle21.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle21.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle21.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle21.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgResultado.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle21;
            this.dgResultado.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgResultado.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.dgResultado.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            dataGridViewCellStyle22.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle22.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle22.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle22.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle22.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle22.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle22.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgResultado.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle22;
            this.dgResultado.ColumnHeadersHeight = 50;
            this.dgResultado.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle23.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle23.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle23.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle23.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle23.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle23.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle23.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgResultado.DefaultCellStyle = dataGridViewCellStyle23;
            this.dgResultado.EnableHeadersVisualStyles = false;
            this.dgResultado.Location = new System.Drawing.Point(12, 99);
            this.dgResultado.Name = "dgResultado";
            this.dgResultado.ReadOnly = true;
            dataGridViewCellStyle24.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle24.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle24.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle24.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle24.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle24.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgResultado.RowHeadersDefaultCellStyle = dataGridViewCellStyle24;
            this.dgResultado.RowHeadersWidth = 40;
            this.dgResultado.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridViewCellStyle25.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle25.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle25.ForeColor = System.Drawing.Color.Black;
            this.dgResultado.RowsDefaultCellStyle = dataGridViewCellStyle25;
            this.dgResultado.RowTemplate.Height = 50;
            this.dgResultado.Size = new System.Drawing.Size(1260, 550);
            this.dgResultado.TabIndex = 5;
            // 
            // lblRFC
            // 
            this.lblRFC.AutoSize = true;
            this.lblRFC.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRFC.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblRFC.Location = new System.Drawing.Point(177, 28);
            this.lblRFC.Name = "lblRFC";
            this.lblRFC.Size = new System.Drawing.Size(94, 18);
            this.lblRFC.TabIndex = 6;
            this.lblRFC.Text = "RFC Cliente";
            // 
            // txtRFC
            // 
            this.txtRFC.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRFC.Location = new System.Drawing.Point(180, 49);
            this.txtRFC.Name = "txtRFC";
            this.txtRFC.Size = new System.Drawing.Size(250, 26);
            this.txtRFC.TabIndex = 7;
            // 
            // picBuscar
            // 
            this.picBuscar.Image = global::Reportes.Properties.Resources.buscar;
            this.picBuscar.Location = new System.Drawing.Point(433, 49);
            this.picBuscar.Name = "picBuscar";
            this.picBuscar.Size = new System.Drawing.Size(26, 26);
            this.picBuscar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picBuscar.TabIndex = 8;
            this.picBuscar.TabStop = false;
            this.picBuscar.Click += new System.EventHandler(this.picBuscar_Click);
            // 
            // chkRFC
            // 
            this.chkRFC.AutoSize = true;
            this.chkRFC.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkRFC.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.chkRFC.Location = new System.Drawing.Point(327, 29);
            this.chkRFC.Name = "chkRFC";
            this.chkRFC.Size = new System.Drawing.Size(105, 20);
            this.chkRFC.TabIndex = 9;
            this.chkRFC.Text = "Solo por RFC";
            this.chkRFC.UseVisualStyleBackColor = true;
            // 
            // cmdLimpiar
            // 
            this.cmdLimpiar.BackColor = System.Drawing.SystemColors.HotTrack;
            this.cmdLimpiar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.cmdLimpiar.FlatAppearance.BorderColor = System.Drawing.SystemColors.HotTrack;
            this.cmdLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdLimpiar.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdLimpiar.ForeColor = System.Drawing.Color.White;
            this.cmdLimpiar.Location = new System.Drawing.Point(868, 46);
            this.cmdLimpiar.Name = "cmdLimpiar";
            this.cmdLimpiar.Size = new System.Drawing.Size(85, 30);
            this.cmdLimpiar.TabIndex = 10;
            this.cmdLimpiar.Text = "Limpiar";
            this.cmdLimpiar.UseVisualStyleBackColor = false;
            this.cmdLimpiar.Click += new System.EventHandler(this.cmdLimpiar_Click);
            // 
            // facturacionTimbrada
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1284, 661);
            this.Controls.Add(this.cmdLimpiar);
            this.Controls.Add(this.chkRFC);
            this.Controls.Add(this.picBuscar);
            this.Controls.Add(this.txtRFC);
            this.Controls.Add(this.lblRFC);
            this.Controls.Add(this.dgResultado);
            this.Controls.Add(this.dtpFf);
            this.Controls.Add(this.dtpFi);
            this.Controls.Add(this.lblff);
            this.Controls.Add(this.lblfi);
            this.Controls.Add(this.cmdBuscar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "facturacionTimbrada";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Facturación Timbrada";
            this.Load += new System.EventHandler(this.facturacionTimbrada_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgResultado)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBuscar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button cmdBuscar;
        private System.Windows.Forms.Label lblfi;
        private System.Windows.Forms.Label lblff;
        private System.Windows.Forms.DateTimePicker dtpFi;
        private System.Windows.Forms.DateTimePicker dtpFf;
        private System.Windows.Forms.DataGridView dgResultado;
        private System.Windows.Forms.Label lblRFC;
        private System.Windows.Forms.PictureBox picBuscar;
        private System.Windows.Forms.CheckBox chkRFC;
        public System.Windows.Forms.TextBox txtRFC;
        private System.Windows.Forms.Button cmdLimpiar;
    }
}