namespace WindowsForms.Articulo
{
    partial class WFOfertaBandaVolante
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.tbHoraInicio = new System.Windows.Forms.DateTimePicker();
            this.tbFechaInicio = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.tbHoraFin = new System.Windows.Forms.DateTimePicker();
            this.tbFechaFin = new System.Windows.Forms.DateTimePicker();
            this.label7 = new System.Windows.Forms.Label();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.chkCantidadUnidadCompra = new System.Windows.Forms.CheckBox();
            this.lblRelacion = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(73, 31);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(48, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Precio";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(251, 31);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 17);
            this.label2.TabIndex = 1;
            this.label2.Text = "Cant. Min.";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(456, 31);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(74, 17);
            this.label3.TabIndex = 2;
            this.label3.Text = "Cant. Max.";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label5.Location = new System.Drawing.Point(172, 55);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(75, 17);
            this.label5.TabIndex = 41;
            this.label5.Text = "Hora Inicio";
            // 
            // tbHoraInicio
            // 
            this.tbHoraInicio.CustomFormat = "HH:mm";
            this.tbHoraInicio.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.tbHoraInicio.Location = new System.Drawing.Point(176, 75);
            this.tbHoraInicio.Margin = new System.Windows.Forms.Padding(4);
            this.tbHoraInicio.Name = "tbHoraInicio";
            this.tbHoraInicio.ShowUpDown = true;
            this.tbHoraInicio.Size = new System.Drawing.Size(93, 22);
            this.tbHoraInicio.TabIndex = 40;
            // 
            // tbFechaInicio
            // 
            this.tbFechaInicio.CustomFormat = "dd/MM/yyyy";
            this.tbFechaInicio.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.tbFechaInicio.Location = new System.Drawing.Point(36, 75);
            this.tbFechaInicio.Margin = new System.Windows.Forms.Padding(4);
            this.tbFechaInicio.Name = "tbFechaInicio";
            this.tbFechaInicio.Size = new System.Drawing.Size(131, 22);
            this.tbFechaInicio.TabIndex = 39;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label6.Location = new System.Drawing.Point(32, 55);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(87, 17);
            this.label6.TabIndex = 38;
            this.label6.Text = "Fecha Inicio ";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label8.Location = new System.Drawing.Point(463, 55);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(62, 17);
            this.label8.TabIndex = 45;
            this.label8.Text = "Hora Fin";
            // 
            // tbHoraFin
            // 
            this.tbHoraFin.CustomFormat = "HH:mm";
            this.tbHoraFin.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.tbHoraFin.Location = new System.Drawing.Point(467, 75);
            this.tbHoraFin.Margin = new System.Windows.Forms.Padding(4);
            this.tbHoraFin.Name = "tbHoraFin";
            this.tbHoraFin.ShowUpDown = true;
            this.tbHoraFin.Size = new System.Drawing.Size(92, 22);
            this.tbHoraFin.TabIndex = 44;
            // 
            // tbFechaFin
            // 
            this.tbFechaFin.CustomFormat = "dd/MM/yyyy";
            this.tbFechaFin.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.tbFechaFin.Location = new System.Drawing.Point(319, 75);
            this.tbFechaFin.Margin = new System.Windows.Forms.Padding(4);
            this.tbFechaFin.Name = "tbFechaFin";
            this.tbFechaFin.Size = new System.Drawing.Size(135, 22);
            this.tbFechaFin.TabIndex = 43;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label7.Location = new System.Drawing.Point(315, 55);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(70, 17);
            this.label7.TabIndex = 42;
            this.label7.Text = "Fecha Fin";
            // 
            // btnCerrar
            // 
            this.btnCerrar.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btnCerrar.FlatAppearance.BorderColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrar.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCerrar.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnCerrar.Location = new System.Drawing.Point(352, 144);
            this.btnCerrar.Margin = new System.Windows.Forms.Padding(4);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(100, 31);
            this.btnCerrar.TabIndex = 47;
            this.btnCerrar.Text = "Salir";
            this.btnCerrar.UseVisualStyleBackColor = true;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnGuardar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnGuardar.Location = new System.Drawing.Point(460, 144);
            this.btnGuardar.Margin = new System.Windows.Forms.Padding(4);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(100, 31);
            this.btnGuardar.TabIndex = 46;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider1.ContainerControl = this;
            // 
            // chkCantidadUnidadCompra
            // 
            this.chkCantidadUnidadCompra.AutoSize = true;
            this.chkCantidadUnidadCompra.Location = new System.Drawing.Point(36, 150);
            this.chkCantidadUnidadCompra.Name = "chkCantidadUnidadCompra";
            this.chkCantidadUnidadCompra.Size = new System.Drawing.Size(231, 21);
            this.chkCantidadUnidadCompra.TabIndex = 48;
            this.chkCantidadUnidadCompra.Text = "Cantidades a unidad de compra";
            this.chkCantidadUnidadCompra.UseVisualStyleBackColor = true;
            this.chkCantidadUnidadCompra.CheckedChanged += new System.EventHandler(this.chkCantidadUnidadCompra_CheckedChanged);
            // 
            // lblRelacion
            // 
            this.lblRelacion.AutoSize = true;
            this.lblRelacion.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRelacion.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblRelacion.Location = new System.Drawing.Point(33, 117);
            this.lblRelacion.Name = "lblRelacion";
            this.lblRelacion.Size = new System.Drawing.Size(46, 16);
            this.lblRelacion.TabIndex = 49;
            this.lblRelacion.Text = "label4";
            // 
            // WFOfertaBandaVolante
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(652, 311);
            this.ControlBox = false;
            this.Controls.Add(this.lblRelacion);
            this.Controls.Add(this.chkCantidadUnidadCompra);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.tbHoraFin);
            this.Controls.Add(this.tbFechaFin);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.tbHoraInicio);
            this.Controls.Add(this.tbFechaInicio);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "WFOfertaBandaVolante";
            this.Text = "OfertaBandaVolante";
            this.Load += new System.EventHandler(this.OfertaBandaVolante_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.accionAtajos);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker tbHoraInicio;
        private System.Windows.Forms.DateTimePicker tbFechaInicio;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DateTimePicker tbHoraFin;
        private System.Windows.Forms.DateTimePicker tbFechaFin;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.CheckBox chkCantidadUnidadCompra;
        private System.Windows.Forms.Label lblRelacion;
    }
}