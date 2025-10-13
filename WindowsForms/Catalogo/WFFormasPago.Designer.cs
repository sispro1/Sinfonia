namespace WindowsForms.Catalogo
{
    partial class WFFormasPago
    {
        /// <summary>
        /// Variable del diseñador requerida.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén utilizando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido del método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.chkActivo = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.fldClave = new System.Windows.Forms.TextBox();
            this.fldDescripcion = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label15 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.fldComisionCredito = new System.Windows.Forms.TextBox();
            this.fldComisionDebito = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.chkRepetir = new System.Windows.Forms.CheckBox();
            this.chkCredito = new System.Windows.Forms.CheckBox();
            this.chkEnlace = new System.Windows.Forms.CheckBox();
            this.chkCambio = new System.Windows.Forms.CheckBox();
            this.chkCambioFormas = new System.Windows.Forms.CheckBox();
            this.chkUsoPunto = new System.Windows.Forms.CheckBox();
            this.chkNombreBanco = new System.Windows.Forms.CheckBox();
            this.chkDebito = new System.Windows.Forms.CheckBox();
            this.chkReferencia = new System.Windows.Forms.CheckBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.label10 = new System.Windows.Forms.Label();
            this.chkAbreCajon = new System.Windows.Forms.CheckBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.pictureBox1);
            this.groupBox1.Controls.Add(this.chkActivo);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.fldClave);
            this.groupBox1.Controls.Add(this.fldDescripcion);
            this.groupBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.groupBox1.Location = new System.Drawing.Point(5, 5);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(1);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(1);
            this.groupBox1.Size = new System.Drawing.Size(477, 83);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Información General";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::WindowsForms.Properties.Resources.iconoCR;
            this.pictureBox1.Location = new System.Drawing.Point(250, 27);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(15, 15);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 33;
            this.pictureBox1.TabStop = false;
            // 
            // chkActivo
            // 
            this.chkActivo.AutoSize = true;
            this.chkActivo.CheckAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.chkActivo.Checked = true;
            this.chkActivo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActivo.Enabled = false;
            this.chkActivo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.chkActivo.Location = new System.Drawing.Point(423, 30);
            this.chkActivo.Margin = new System.Windows.Forms.Padding(1);
            this.chkActivo.Name = "chkActivo";
            this.chkActivo.Size = new System.Drawing.Size(50, 37);
            this.chkActivo.TabIndex = 2;
            this.chkActivo.Text = "Activo";
            this.chkActivo.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label2.Location = new System.Drawing.Point(280, 28);
            this.label2.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "Clave SAT";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(11, 28);
            this.label1.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "Descripción";
            // 
            // fldClave
            // 
            this.fldClave.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.fldClave.Location = new System.Drawing.Point(283, 44);
            this.fldClave.Margin = new System.Windows.Forms.Padding(1);
            this.fldClave.MaxLength = 10;
            this.fldClave.Name = "fldClave";
            this.fldClave.Size = new System.Drawing.Size(124, 23);
            this.fldClave.TabIndex = 1;
            this.fldClave.TextChanged += new System.EventHandler(this.tb_TextChanged);
            this.fldClave.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.fldClave_KeyPress);
            this.fldClave.Leave += new System.EventHandler(this.fldClave_Leave);
            // 
            // fldDescripcion
            // 
            this.fldDescripcion.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.fldDescripcion.Location = new System.Drawing.Point(13, 44);
            this.fldDescripcion.Margin = new System.Windows.Forms.Padding(1);
            this.fldDescripcion.MaxLength = 50;
            this.fldDescripcion.Name = "fldDescripcion";
            this.fldDescripcion.Size = new System.Drawing.Size(252, 23);
            this.fldDescripcion.TabIndex = 0;
            this.fldDescripcion.TextChanged += new System.EventHandler(this.tb_TextChanged);
            this.fldDescripcion.KeyDown += new System.Windows.Forms.KeyEventHandler(this.fldDescripcion_keyDown);
            this.fldDescripcion.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.fldDescripcion_KeyPress);
            this.fldDescripcion.Leave += new System.EventHandler(this.fldDescripcion_Leave);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.chkAbreCajon);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.label15);
            this.groupBox2.Controls.Add(this.label14);
            this.groupBox2.Controls.Add(this.fldComisionCredito);
            this.groupBox2.Controls.Add(this.fldComisionDebito);
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.chkRepetir);
            this.groupBox2.Controls.Add(this.chkCredito);
            this.groupBox2.Controls.Add(this.chkEnlace);
            this.groupBox2.Controls.Add(this.chkCambio);
            this.groupBox2.Controls.Add(this.chkCambioFormas);
            this.groupBox2.Controls.Add(this.chkUsoPunto);
            this.groupBox2.Controls.Add(this.chkNombreBanco);
            this.groupBox2.Controls.Add(this.chkDebito);
            this.groupBox2.Controls.Add(this.chkReferencia);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.groupBox2.Location = new System.Drawing.Point(5, 93);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(1);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(1);
            this.groupBox2.Size = new System.Drawing.Size(477, 302);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Configuraciones";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label15.Location = new System.Drawing.Point(434, 197);
            this.label15.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(20, 16);
            this.label15.TabIndex = 32;
            this.label15.Text = "%";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label14.Location = new System.Drawing.Point(434, 172);
            this.label14.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(20, 16);
            this.label14.TabIndex = 31;
            this.label14.Text = "%";
            // 
            // fldComisionCredito
            // 
            this.fldComisionCredito.Enabled = false;
            this.fldComisionCredito.Location = new System.Drawing.Point(350, 196);
            this.fldComisionCredito.Margin = new System.Windows.Forms.Padding(1);
            this.fldComisionCredito.Name = "fldComisionCredito";
            this.fldComisionCredito.Size = new System.Drawing.Size(80, 23);
            this.fldComisionCredito.TabIndex = 11;
            this.fldComisionCredito.TextChanged += new System.EventHandler(this.tb_TextChanged);
            this.fldComisionCredito.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.fldComisionCredito_KeyPress);
            this.fldComisionCredito.Leave += new System.EventHandler(this.fldComisionCredito_Leave);
            // 
            // fldComisionDebito
            // 
            this.fldComisionDebito.Enabled = false;
            this.fldComisionDebito.Location = new System.Drawing.Point(350, 171);
            this.fldComisionDebito.Margin = new System.Windows.Forms.Padding(1);
            this.fldComisionDebito.Name = "fldComisionDebito";
            this.fldComisionDebito.Size = new System.Drawing.Size(80, 23);
            this.fldComisionDebito.TabIndex = 9;
            this.fldComisionDebito.TextChanged += new System.EventHandler(this.tb_TextChanged);
            this.fldComisionDebito.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.fldComisionDebito_KeyPress);
            this.fldComisionDebito.Leave += new System.EventHandler(this.fldComisionDebito_Leave);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label13.Location = new System.Drawing.Point(11, 247);
            this.label13.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(214, 16);
            this.label13.TabIndex = 28;
            this.label13.Text = "¿Permite repetir forma de pago?";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label12.Location = new System.Drawing.Point(11, 222);
            this.label12.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(161, 16);
            this.label12.TabIndex = 27;
            this.label12.Text = "¿Tiene enlace a banco?";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label5.Location = new System.Drawing.Point(11, 98);
            this.label5.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(331, 16);
            this.label5.TabIndex = 2;
            this.label5.Text = "¿Permite dar cambio de todas las formas de pago?";
            // 
            // chkRepetir
            // 
            this.chkRepetir.AutoSize = true;
            this.chkRepetir.Location = new System.Drawing.Point(298, 244);
            this.chkRepetir.Margin = new System.Windows.Forms.Padding(1);
            this.chkRepetir.Name = "chkRepetir";
            this.chkRepetir.Padding = new System.Windows.Forms.Padding(2);
            this.chkRepetir.Size = new System.Drawing.Size(22, 21);
            this.chkRepetir.TabIndex = 13;
            this.chkRepetir.UseVisualStyleBackColor = true;
            // 
            // chkCredito
            // 
            this.chkCredito.AutoSize = true;
            this.chkCredito.Location = new System.Drawing.Point(298, 195);
            this.chkCredito.Margin = new System.Windows.Forms.Padding(1);
            this.chkCredito.Name = "chkCredito";
            this.chkCredito.Padding = new System.Windows.Forms.Padding(2);
            this.chkCredito.Size = new System.Drawing.Size(22, 21);
            this.chkCredito.TabIndex = 10;
            this.chkCredito.UseVisualStyleBackColor = true;
            this.chkCredito.CheckStateChanged += new System.EventHandler(this.chkCredito_change);
            // 
            // chkEnlace
            // 
            this.chkEnlace.AutoSize = true;
            this.chkEnlace.Location = new System.Drawing.Point(298, 220);
            this.chkEnlace.Margin = new System.Windows.Forms.Padding(1);
            this.chkEnlace.Name = "chkEnlace";
            this.chkEnlace.Padding = new System.Windows.Forms.Padding(2);
            this.chkEnlace.Size = new System.Drawing.Size(22, 21);
            this.chkEnlace.TabIndex = 12;
            this.chkEnlace.UseVisualStyleBackColor = true;
            // 
            // chkCambio
            // 
            this.chkCambio.AutoSize = true;
            this.chkCambio.Location = new System.Drawing.Point(298, 71);
            this.chkCambio.Margin = new System.Windows.Forms.Padding(1);
            this.chkCambio.Name = "chkCambio";
            this.chkCambio.Padding = new System.Windows.Forms.Padding(2);
            this.chkCambio.Size = new System.Drawing.Size(22, 21);
            this.chkCambio.TabIndex = 4;
            this.chkCambio.UseVisualStyleBackColor = true;
            // 
            // chkCambioFormas
            // 
            this.chkCambioFormas.AutoSize = true;
            this.chkCambioFormas.Location = new System.Drawing.Point(298, 96);
            this.chkCambioFormas.Margin = new System.Windows.Forms.Padding(1);
            this.chkCambioFormas.Name = "chkCambioFormas";
            this.chkCambioFormas.Padding = new System.Windows.Forms.Padding(2);
            this.chkCambioFormas.Size = new System.Drawing.Size(22, 21);
            this.chkCambioFormas.TabIndex = 5;
            this.chkCambioFormas.UseVisualStyleBackColor = true;
            // 
            // chkUsoPunto
            // 
            this.chkUsoPunto.AutoSize = true;
            this.chkUsoPunto.Location = new System.Drawing.Point(298, 121);
            this.chkUsoPunto.Margin = new System.Windows.Forms.Padding(1);
            this.chkUsoPunto.Name = "chkUsoPunto";
            this.chkUsoPunto.Padding = new System.Windows.Forms.Padding(2);
            this.chkUsoPunto.Size = new System.Drawing.Size(22, 21);
            this.chkUsoPunto.TabIndex = 6;
            this.chkUsoPunto.UseVisualStyleBackColor = true;
            // 
            // chkNombreBanco
            // 
            this.chkNombreBanco.AutoSize = true;
            this.chkNombreBanco.Location = new System.Drawing.Point(298, 145);
            this.chkNombreBanco.Margin = new System.Windows.Forms.Padding(1);
            this.chkNombreBanco.Name = "chkNombreBanco";
            this.chkNombreBanco.Padding = new System.Windows.Forms.Padding(2);
            this.chkNombreBanco.Size = new System.Drawing.Size(22, 21);
            this.chkNombreBanco.TabIndex = 7;
            this.chkNombreBanco.UseVisualStyleBackColor = true;
            // 
            // chkDebito
            // 
            this.chkDebito.AutoSize = true;
            this.chkDebito.Location = new System.Drawing.Point(298, 170);
            this.chkDebito.Margin = new System.Windows.Forms.Padding(1);
            this.chkDebito.Name = "chkDebito";
            this.chkDebito.Padding = new System.Windows.Forms.Padding(2);
            this.chkDebito.Size = new System.Drawing.Size(22, 21);
            this.chkDebito.TabIndex = 8;
            this.chkDebito.UseVisualStyleBackColor = true;
            this.chkDebito.CheckStateChanged += new System.EventHandler(this.chkDebito_change);
            // 
            // chkReferencia
            // 
            this.chkReferencia.AutoSize = true;
            this.chkReferencia.Location = new System.Drawing.Point(298, 46);
            this.chkReferencia.Margin = new System.Windows.Forms.Padding(1);
            this.chkReferencia.Name = "chkReferencia";
            this.chkReferencia.Padding = new System.Windows.Forms.Padding(2);
            this.chkReferencia.Size = new System.Drawing.Size(22, 21);
            this.chkReferencia.TabIndex = 3;
            this.chkReferencia.UseVisualStyleBackColor = true;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label9.Location = new System.Drawing.Point(11, 197);
            this.label9.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(152, 16);
            this.label9.TabIndex = 6;
            this.label9.Text = "¿Es tarjeta de crédito?";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label8.Location = new System.Drawing.Point(11, 172);
            this.label8.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(148, 16);
            this.label8.TabIndex = 5;
            this.label8.Text = "¿Es tarjeta de débito?";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label7.Location = new System.Drawing.Point(11, 148);
            this.label7.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(171, 16);
            this.label7.TabIndex = 4;
            this.label7.Text = "¿Pide nombre del banco?";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label6.Location = new System.Drawing.Point(11, 123);
            this.label6.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(279, 16);
            this.label6.TabIndex = 3;
            this.label6.Text = "¿Puede ser utilizado en el punto de venta?";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label4.Location = new System.Drawing.Point(11, 73);
            this.label4.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(92, 16);
            this.label4.TabIndex = 1;
            this.label4.Text = "¿Da cambio?";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.label3.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label3.Location = new System.Drawing.Point(11, 46);
            this.label3.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(120, 17);
            this.label3.TabIndex = 0;
            this.label3.Text = "¿Pide referencia?";
            // 
            // btnCerrar
            // 
            this.btnCerrar.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btnCerrar.FlatAppearance.BorderColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrar.Location = new System.Drawing.Point(414, 412);
            this.btnCerrar.Margin = new System.Windows.Forms.Padding(1);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(68, 30);
            this.btnCerrar.TabIndex = 16;
            this.btnCerrar.Text = "Salir";
            this.btnCerrar.UseVisualStyleBackColor = false;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnLimpiar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnLimpiar.Location = new System.Drawing.Point(344, 412);
            this.btnLimpiar.Margin = new System.Windows.Forms.Padding(1);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(68, 30);
            this.btnLimpiar.TabIndex = 15;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnGuardar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnGuardar.Location = new System.Drawing.Point(273, 412);
            this.btnGuardar.Margin = new System.Windows.Forms.Padding(1);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(68, 30);
            this.btnGuardar.TabIndex = 14;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider1.ContainerControl = this;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label10.Location = new System.Drawing.Point(11, 271);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(93, 16);
            this.label10.TabIndex = 33;
            this.label10.Text = "¿Abre cajón?";
            // 
            // chkAbreCajon
            // 
            this.chkAbreCajon.AutoSize = true;
            this.chkAbreCajon.Location = new System.Drawing.Point(300, 270);
            this.chkAbreCajon.Name = "chkAbreCajon";
            this.chkAbreCajon.Size = new System.Drawing.Size(18, 17);
            this.chkAbreCajon.TabIndex = 34;
            this.chkAbreCajon.UseVisualStyleBackColor = true;
            // 
            // WFFormasPago
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(492, 456);
            this.ControlBox = false;
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "WFFormasPago";
            this.Text = "Forma de Pago";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.WFFormaDePago1_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        
        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox chkActivo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox fldClave;
        private System.Windows.Forms.TextBox fldDescripcion;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox fldComisionCredito;
        private System.Windows.Forms.TextBox fldComisionDebito;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.CheckBox chkRepetir;
        private System.Windows.Forms.CheckBox chkCredito;
        private System.Windows.Forms.CheckBox chkEnlace;
        private System.Windows.Forms.CheckBox chkCambio;
        private System.Windows.Forms.CheckBox chkCambioFormas;
        private System.Windows.Forms.CheckBox chkUsoPunto;
        private System.Windows.Forms.CheckBox chkNombreBanco;
        private System.Windows.Forms.CheckBox chkDebito;
        private System.Windows.Forms.CheckBox chkReferencia;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.CheckBox chkAbreCajon;
        private System.Windows.Forms.Label label10;
    }
}

