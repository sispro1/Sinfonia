namespace WindowsForms.Monitoreo
{
    partial class WFConfiguracionMonitoreo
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
            this.dgvNiveles = new System.Windows.Forms.DataGridView();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.tbDiasAlmacenamiento = new System.Windows.Forms.TextBox();
            this.cbForzarMonitoreo = new System.Windows.Forms.CheckBox();
            this.cbActivo = new System.Windows.Forms.CheckBox();
            this.label16 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.btnSalir = new System.Windows.Forms.Button();
            this.proveedorErrores = new System.Windows.Forms.ErrorProvider(this.components);
            this.dgvModNivSeg = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNiveles)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.proveedorErrores)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvModNivSeg)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvNiveles
            // 
            this.dgvNiveles.AllowUserToAddRows = false;
            this.dgvNiveles.AllowUserToDeleteRows = false;
            this.dgvNiveles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNiveles.Location = new System.Drawing.Point(17, 22);
            this.dgvNiveles.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvNiveles.Name = "dgvNiveles";
            this.dgvNiveles.RowTemplate.Height = 24;
            this.dgvNiveles.Size = new System.Drawing.Size(256, 179);
            this.dgvNiveles.TabIndex = 2;
            this.dgvNiveles.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgvNiveles_CellBeginEdit);
            this.dgvNiveles.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNiveles_CellEndEdit);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnGuardar);
            this.groupBox2.Controls.Add(this.tbDiasAlmacenamiento);
            this.groupBox2.Controls.Add(this.cbForzarMonitoreo);
            this.groupBox2.Controls.Add(this.cbActivo);
            this.groupBox2.Controls.Add(this.label16);
            this.groupBox2.Controls.Add(this.label14);
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.groupBox2.Location = new System.Drawing.Point(291, 10);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox2.Size = new System.Drawing.Size(266, 191);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Configuración";
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnGuardar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnGuardar.Location = new System.Drawing.Point(168, 146);
            this.btnGuardar.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(68, 26);
            this.btnGuardar.TabIndex = 9;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // tbDiasAlmacenamiento
            // 
            this.tbDiasAlmacenamiento.Location = new System.Drawing.Point(168, 103);
            this.tbDiasAlmacenamiento.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbDiasAlmacenamiento.Name = "tbDiasAlmacenamiento";
            this.tbDiasAlmacenamiento.Size = new System.Drawing.Size(92, 20);
            this.tbDiasAlmacenamiento.TabIndex = 7;
            this.tbDiasAlmacenamiento.TextChanged += new System.EventHandler(this.validarCampoNumerico);
            this.tbDiasAlmacenamiento.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.keyPress);
            // 
            // cbForzarMonitoreo
            // 
            this.cbForzarMonitoreo.AutoSize = true;
            this.cbForzarMonitoreo.Location = new System.Drawing.Point(168, 67);
            this.cbForzarMonitoreo.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cbForzarMonitoreo.Name = "cbForzarMonitoreo";
            this.cbForzarMonitoreo.Size = new System.Drawing.Size(15, 14);
            this.cbForzarMonitoreo.TabIndex = 5;
            this.cbForzarMonitoreo.UseVisualStyleBackColor = true;
            // 
            // cbActivo
            // 
            this.cbActivo.AutoSize = true;
            this.cbActivo.Location = new System.Drawing.Point(168, 26);
            this.cbActivo.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cbActivo.Name = "cbActivo";
            this.cbActivo.Size = new System.Drawing.Size(15, 14);
            this.cbActivo.TabIndex = 4;
            this.cbActivo.UseVisualStyleBackColor = true;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label16.Location = new System.Drawing.Point(50, 107);
            this.label16.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(113, 13);
            this.label16.TabIndex = 3;
            this.label16.Text = "Días almacenamiento:";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label14.Location = new System.Drawing.Point(19, 67);
            this.label14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(140, 13);
            this.label14.TabIndex = 1;
            this.label14.Text = "Forzar módulos con cámara:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label13.Location = new System.Drawing.Point(72, 26);
            this.label13.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(90, 13);
            this.label13.TabIndex = 0;
            this.label13.Text = "Monitoreo Activo:";
            // 
            // btnSalir
            // 
            this.btnSalir.FlatAppearance.BorderColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalir.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalir.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnSalir.Location = new System.Drawing.Point(472, 653);
            this.btnSalir.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(68, 26);
            this.btnSalir.TabIndex = 8;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // proveedorErrores
            // 
            this.proveedorErrores.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.proveedorErrores.ContainerControl = this;
            // 
            // dgvModNivSeg
            // 
            this.dgvModNivSeg.AllowUserToAddRows = false;
            this.dgvModNivSeg.AllowUserToDeleteRows = false;
            this.dgvModNivSeg.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvModNivSeg.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvModNivSeg.Location = new System.Drawing.Point(15, 34);
            this.dgvModNivSeg.Name = "dgvModNivSeg";
            this.dgvModNivSeg.Size = new System.Drawing.Size(505, 328);
            this.dgvModNivSeg.TabIndex = 9;
            this.dgvModNivSeg.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgvModNivSeg_CellBeginEdit);
            this.dgvModNivSeg.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvModNivSeg_CellEndEdit);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dgvModNivSeg);
            this.groupBox1.Location = new System.Drawing.Point(17, 218);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox1.Size = new System.Drawing.Size(540, 380);
            this.groupBox1.TabIndex = 10;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Asignación de niveles de seguridad";
            // 
            // WFConfiguracionMonitoreo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(576, 609);
            this.ControlBox = false;
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dgvNiveles);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.btnSalir);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "WFConfiguracionMonitoreo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ConfiguracionMonitoreo";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.eventoAtajos);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNiveles)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.proveedorErrores)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvModNivSeg)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.TextBox tbDiasAlmacenamiento;
        private System.Windows.Forms.CheckBox cbForzarMonitoreo;
        private System.Windows.Forms.CheckBox cbActivo;
        private System.Windows.Forms.DataGridView dgvNiveles;
        private System.Windows.Forms.ErrorProvider proveedorErrores;
        private System.Windows.Forms.DataGridView dgvModNivSeg;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}