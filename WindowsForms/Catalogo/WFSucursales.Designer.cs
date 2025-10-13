namespace WindowsForms.Catalogo
{
    partial class WFSucursales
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
            this.tbClaveSucursal = new System.Windows.Forms.TextBox();
            this.tbDescripcionSucursal = new System.Windows.Forms.TextBox();
            this.chkActivo = new System.Windows.Forms.CheckBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.cmbZona = new System.Windows.Forms.ComboBox();
            this.tbDirIp = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblContraActual = new System.Windows.Forms.Label();
            this.tbNombreBD = new System.Windows.Forms.TextBox();
            this.tbContraBD = new System.Windows.Forms.TextBox();
            this.tbUsuBD = new System.Windows.Forms.TextBox();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.tbAfiliacionBancomer = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(18, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(103, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Clave Sucursal";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label2.Location = new System.Drawing.Point(137, 31);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(82, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Descripción";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label3.Location = new System.Drawing.Point(352, 31);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 16);
            this.label3.TabIndex = 10;
            this.label3.Text = "Activo";
            // 
            // tbClaveSucursal
            // 
            this.tbClaveSucursal.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbClaveSucursal.Location = new System.Drawing.Point(21, 48);
            this.tbClaveSucursal.MaxLength = 5;
            this.tbClaveSucursal.Name = "tbClaveSucursal";
            this.tbClaveSucursal.Size = new System.Drawing.Size(100, 23);
            this.tbClaveSucursal.TabIndex = 1;
            this.tbClaveSucursal.TextChanged += new System.EventHandler(this.tb_TextChanged);
            this.tbClaveSucursal.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tbClaveSucursal_KeyDown);
            this.tbClaveSucursal.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbClaveSucursal_Press);
            this.tbClaveSucursal.Leave += new System.EventHandler(this.tbClaveSucursal_Leave);
            // 
            // tbDescripcionSucursal
            // 
            this.tbDescripcionSucursal.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbDescripcionSucursal.Location = new System.Drawing.Point(140, 48);
            this.tbDescripcionSucursal.MaxLength = 50;
            this.tbDescripcionSucursal.Name = "tbDescripcionSucursal";
            this.tbDescripcionSucursal.Size = new System.Drawing.Size(202, 23);
            this.tbDescripcionSucursal.TabIndex = 2;
            this.tbDescripcionSucursal.TextChanged += new System.EventHandler(this.tb_TextChanged);
            this.tbDescripcionSucursal.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tbDescripcionSucursal_KeyDown);
            this.tbDescripcionSucursal.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbDescripcionSucursal_Press);
            this.tbDescripcionSucursal.Leave += new System.EventHandler(this.tbDescripcionSucursal_Leave);
            // 
            // chkActivo
            // 
            this.chkActivo.AutoSize = true;
            this.chkActivo.Checked = true;
            this.chkActivo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActivo.Enabled = false;
            this.chkActivo.Location = new System.Drawing.Point(364, 51);
            this.chkActivo.Name = "chkActivo";
            this.chkActivo.Size = new System.Drawing.Size(18, 17);
            this.chkActivo.TabIndex = 3;
            this.chkActivo.UseVisualStyleBackColor = true;
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnGuardar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnGuardar.Location = new System.Drawing.Point(143, 278);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(75, 25);
            this.btnGuardar.TabIndex = 10;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnLimpiar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnLimpiar.Location = new System.Drawing.Point(223, 278);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(75, 25);
            this.btnLimpiar.TabIndex = 11;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btnCancelar.FlatAppearance.BorderColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Location = new System.Drawing.Point(303, 278);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(75, 25);
            this.btnCancelar.TabIndex = 12;
            this.btnCancelar.Text = "Salir";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // cmbZona
            // 
            this.cmbZona.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbZona.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbZona.FormattingEnabled = true;
            this.cmbZona.Location = new System.Drawing.Point(21, 93);
            this.cmbZona.Name = "cmbZona";
            this.cmbZona.Size = new System.Drawing.Size(154, 24);
            this.cmbZona.TabIndex = 4;
            this.cmbZona.Leave += new System.EventHandler(this.controlLeave);
            // 
            // tbDirIp
            // 
            this.tbDirIp.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbDirIp.Location = new System.Drawing.Point(196, 93);
            this.tbDirIp.MaxLength = 15;
            this.tbDirIp.Name = "tbDirIp";
            this.tbDirIp.Size = new System.Drawing.Size(145, 23);
            this.tbDirIp.TabIndex = 5;
            this.tbDirIp.TextChanged += new System.EventHandler(this.tb_TextChanged);
            this.tbDirIp.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbDirIp_KeyPress);
            this.tbDirIp.Leave += new System.EventHandler(this.tbDirIp_Leave);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label5.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label5.Location = new System.Drawing.Point(18, 76);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(40, 16);
            this.label5.TabIndex = 13;
            this.label5.Text = "Zona";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label6.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label6.Location = new System.Drawing.Point(194, 76);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(83, 16);
            this.label6.TabIndex = 14;
            this.label6.Text = "Dirección IP";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label7.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label7.Location = new System.Drawing.Point(18, 124);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(80, 16);
            this.label7.TabIndex = 15;
            this.label7.Text = "Nombre BD";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label8.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label8.Location = new System.Drawing.Point(18, 171);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(79, 16);
            this.label8.TabIndex = 16;
            this.label8.Text = "Usuario BD";
            // 
            // lblContraActual
            // 
            this.lblContraActual.AutoSize = true;
            this.lblContraActual.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblContraActual.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblContraActual.Location = new System.Drawing.Point(193, 171);
            this.lblContraActual.Name = "lblContraActual";
            this.lblContraActual.Size = new System.Drawing.Size(82, 16);
            this.lblContraActual.TabIndex = 17;
            this.lblContraActual.Text = "Contraseña";
            // 
            // tbNombreBD
            // 
            this.tbNombreBD.Location = new System.Drawing.Point(21, 141);
            this.tbNombreBD.MaxLength = 50;
            this.tbNombreBD.Name = "tbNombreBD";
            this.tbNombreBD.Size = new System.Drawing.Size(154, 23);
            this.tbNombreBD.TabIndex = 6;
            this.tbNombreBD.TextChanged += new System.EventHandler(this.tb_TextChanged);
            this.tbNombreBD.Leave += new System.EventHandler(this.controlLeave);
            // 
            // tbContraBD
            // 
            this.tbContraBD.Location = new System.Drawing.Point(196, 188);
            this.tbContraBD.MaxLength = 50;
            this.tbContraBD.Name = "tbContraBD";
            this.tbContraBD.Size = new System.Drawing.Size(145, 23);
            this.tbContraBD.TabIndex = 8;
            this.tbContraBD.TextChanged += new System.EventHandler(this.tb_TextChanged);
            this.tbContraBD.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.noEspacio);
            this.tbContraBD.Leave += new System.EventHandler(this.controlLeave);
            // 
            // tbUsuBD
            // 
            this.tbUsuBD.Location = new System.Drawing.Point(20, 188);
            this.tbUsuBD.MaxLength = 50;
            this.tbUsuBD.Name = "tbUsuBD";
            this.tbUsuBD.Size = new System.Drawing.Size(155, 23);
            this.tbUsuBD.TabIndex = 7;
            this.tbUsuBD.TextChanged += new System.EventHandler(this.tb_TextChanged);
            this.tbUsuBD.Leave += new System.EventHandler(this.controlLeave);
            // 
            // errorProvider1
            // 
            this.errorProvider1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider1.ContainerControl = this;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::WindowsForms.Properties.Resources.iconoCR;
            this.pictureBox1.Location = new System.Drawing.Point(327, 31);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(15, 15);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 18;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::WindowsForms.Properties.Resources.iconoCR;
            this.pictureBox2.Location = new System.Drawing.Point(106, 31);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(15, 15);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 19;
            this.pictureBox2.TabStop = false;
            // 
            // tbAfiliacionBancomer
            // 
            this.tbAfiliacionBancomer.Location = new System.Drawing.Point(20, 235);
            this.tbAfiliacionBancomer.MaxLength = 8;
            this.tbAfiliacionBancomer.Name = "tbAfiliacionBancomer";
            this.tbAfiliacionBancomer.Size = new System.Drawing.Size(155, 23);
            this.tbAfiliacionBancomer.TabIndex = 9;
            this.tbAfiliacionBancomer.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbAfiliacionBancomer_KeyPress);
            this.tbAfiliacionBancomer.Leave += new System.EventHandler(this.controlLeave);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label4.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label4.Location = new System.Drawing.Point(18, 218);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(132, 16);
            this.label4.TabIndex = 21;
            this.label4.Text = "Afiliación Bancomer";
            // 
            // WFSucursales
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(407, 324);
            this.ControlBox = false;
            this.Controls.Add(this.tbAfiliacionBancomer);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.tbUsuBD);
            this.Controls.Add(this.tbContraBD);
            this.Controls.Add(this.tbNombreBD);
            this.Controls.Add(this.lblContraActual);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.tbDirIp);
            this.Controls.Add(this.cmbZona);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.chkActivo);
            this.Controls.Add(this.tbDescripcionSucursal);
            this.Controls.Add(this.tbClaveSucursal);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "WFSucursales";
            this.Text = "Sucursal";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.WFSucursales_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbClaveSucursal;
        private System.Windows.Forms.TextBox tbDescripcionSucursal;
        private System.Windows.Forms.CheckBox chkActivo;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.ComboBox cmbZona;
        private System.Windows.Forms.TextBox tbDirIp;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblContraActual;
        private System.Windows.Forms.TextBox tbNombreBD;
        private System.Windows.Forms.TextBox tbContraBD;
        private System.Windows.Forms.TextBox tbUsuBD;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox tbAfiliacionBancomer;
        private System.Windows.Forms.Label label4;
    }
}