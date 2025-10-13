namespace WindowsForms.Consolidacion
{
    partial class WFConsolidacion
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
            this.label1 = new System.Windows.Forms.Label();
            this.FechaIni = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.FechaFin = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lbTotMov = new System.Windows.Forms.Label();
            this.DgvConsolidacion = new System.Windows.Forms.DataGridView();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.btnConsolidar = new System.Windows.Forms.Button();
            this.HoraIni = new System.Windows.Forms.Label();
            this.HoraFin = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.DgvConsolidacion)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(24, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(160, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "Fecha Inicial";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // FechaIni
            // 
            this.FechaIni.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FechaIni.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.FechaIni.Location = new System.Drawing.Point(24, 43);
            this.FechaIni.Name = "FechaIni";
            this.FechaIni.Size = new System.Drawing.Size(160, 23);
            this.FechaIni.TabIndex = 1;
            this.FechaIni.Text = "--";
            this.FechaIni.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label3.Location = new System.Drawing.Point(205, 18);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(160, 23);
            this.label3.TabIndex = 2;
            this.label3.Text = "Fecha Final";
            this.label3.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // FechaFin
            // 
            this.FechaFin.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FechaFin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.FechaFin.Location = new System.Drawing.Point(205, 43);
            this.FechaFin.Name = "FechaFin";
            this.FechaFin.Size = new System.Drawing.Size(160, 23);
            this.FechaFin.TabIndex = 3;
            this.FechaFin.Text = "--";
            this.FechaFin.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label5.Location = new System.Drawing.Point(371, 18);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(160, 23);
            this.label5.TabIndex = 4;
            this.label5.Text = "Total Movimientos";
            this.label5.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbTotMov
            // 
            this.lbTotMov.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F);
            this.lbTotMov.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lbTotMov.Location = new System.Drawing.Point(371, 43);
            this.lbTotMov.Name = "lbTotMov";
            this.lbTotMov.Size = new System.Drawing.Size(160, 50);
            this.lbTotMov.TabIndex = 5;
            this.lbTotMov.Text = "--";
            this.lbTotMov.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // DgvConsolidacion
            // 
            this.DgvConsolidacion.AllowUserToAddRows = false;
            this.DgvConsolidacion.AllowUserToDeleteRows = false;
            this.DgvConsolidacion.AllowUserToResizeColumns = false;
            this.DgvConsolidacion.AllowUserToResizeRows = false;
            this.DgvConsolidacion.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DgvConsolidacion.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.DgvConsolidacion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DgvConsolidacion.DefaultCellStyle = dataGridViewCellStyle2;
            this.DgvConsolidacion.EnableHeadersVisualStyles = false;
            this.DgvConsolidacion.Location = new System.Drawing.Point(27, 105);
            this.DgvConsolidacion.Name = "DgvConsolidacion";
            this.DgvConsolidacion.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.DgvConsolidacion.Size = new System.Drawing.Size(504, 498);
            this.DgvConsolidacion.TabIndex = 6;
            // 
            // btnCerrar
            // 
            this.btnCerrar.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btnCerrar.FlatAppearance.BorderColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrar.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnCerrar.Location = new System.Drawing.Point(324, 625);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(99, 23);
            this.btnCerrar.TabIndex = 9;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = false;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // btnConsolidar
            // 
            this.btnConsolidar.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnConsolidar.FlatAppearance.BorderColor = System.Drawing.SystemColors.HotTrack;
            this.btnConsolidar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConsolidar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnConsolidar.Location = new System.Drawing.Point(429, 625);
            this.btnConsolidar.Name = "btnConsolidar";
            this.btnConsolidar.Size = new System.Drawing.Size(99, 23);
            this.btnConsolidar.TabIndex = 10;
            this.btnConsolidar.Text = "Consolidar";
            this.btnConsolidar.UseVisualStyleBackColor = false;
            this.btnConsolidar.Click += new System.EventHandler(this.btnConsolidar_Click);
            // 
            // HoraIni
            // 
            this.HoraIni.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.HoraIni.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.HoraIni.Location = new System.Drawing.Point(24, 70);
            this.HoraIni.Name = "HoraIni";
            this.HoraIni.Size = new System.Drawing.Size(160, 23);
            this.HoraIni.TabIndex = 11;
            this.HoraIni.Text = "--";
            this.HoraIni.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // HoraFin
            // 
            this.HoraFin.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.HoraFin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.HoraFin.Location = new System.Drawing.Point(205, 70);
            this.HoraFin.Name = "HoraFin";
            this.HoraFin.Size = new System.Drawing.Size(157, 23);
            this.HoraFin.TabIndex = 12;
            this.HoraFin.Text = "--";
            this.HoraFin.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // WFConsolidacion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(550, 661);
            this.ControlBox = false;
            this.Controls.Add(this.HoraFin);
            this.Controls.Add(this.HoraIni);
            this.Controls.Add(this.btnConsolidar);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.DgvConsolidacion);
            this.Controls.Add(this.lbTotMov);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.FechaFin);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.FechaIni);
            this.Controls.Add(this.label1);
            this.KeyPreview = true;
            this.Name = "WFConsolidacion";
            this.Text = "Consolidación y Facturación Global";
            this.Load += new System.EventHandler(this.WFConsolidacion_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.WFConsolidacion_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.DgvConsolidacion)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label FechaIni;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label FechaFin;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lbTotMov;
        private System.Windows.Forms.DataGridView DgvConsolidacion;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Button btnConsolidar;
        private System.Windows.Forms.Label HoraIni;
        private System.Windows.Forms.Label HoraFin;
    }
}