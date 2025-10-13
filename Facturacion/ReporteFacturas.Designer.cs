namespace Facturacion
{
    partial class ReporteFacturas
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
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
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgResultado.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgResultado.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgResultado.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.dgResultado.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgResultado.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgResultado.ColumnHeadersHeight = 50;
            this.dgResultado.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgResultado.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgResultado.EnableHeadersVisualStyles = false;
            this.dgResultado.Location = new System.Drawing.Point(12, 99);
            this.dgResultado.Name = "dgResultado";
            this.dgResultado.ReadOnly = true;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgResultado.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgResultado.RowHeadersWidth = 40;
            this.dgResultado.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
            this.dgResultado.RowsDefaultCellStyle = dataGridViewCellStyle5;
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
            this.picBuscar.Image = global::Facturacion.Properties.Resources.buscar;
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
            // ReporteFacturas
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
            this.Name = "ReporteFacturas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reporte De Facturas";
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