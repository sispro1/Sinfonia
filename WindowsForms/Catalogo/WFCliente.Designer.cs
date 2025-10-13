//using System.Drawing;
//namespace WindowsForms.Catalogo
//{
//    partial class WFCliente
//    {
//        /// <summary>
//        /// Required designer variable.
//        /// </summary>
//        private System.ComponentModel.IContainer components = null;

//        /// <summary>
//        /// Clean up any resources being used.
//        /// </summary>
//        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
//        protected override void Dispose(bool disposing)
//        {
//            if (disposing && (components != null))
//            {
//                components.Dispose();
//            }
//            base.Dispose(disposing);
//        }

//        #region Windows Form Designer generated code

//        /// <summary>
//        /// Required method for Designer support - do not modify
//        /// the contents of this method with the code editor.
//        /// </summary>
//        private void InitializeComponent()
//        {
//            this.components = new System.ComponentModel.Container();
//            this.btnCerrar = new System.Windows.Forms.Button();
//            this.btnLimpiar = new System.Windows.Forms.Button();
//            this.btnGuardar = new System.Windows.Forms.Button();
//            this.label1 = new System.Windows.Forms.Label();
//            this.tbNombre = new System.Windows.Forms.TextBox();
//            this.label3 = new System.Windows.Forms.Label();
//            this.label21 = new System.Windows.Forms.Label();
//            this.cmbCFDI = new System.Windows.Forms.ComboBox();
//            this.chkActivo = new System.Windows.Forms.CheckBox();
//            this.tbCorreoElectronico = new System.Windows.Forms.TextBox();
//            this.label20 = new System.Windows.Forms.Label();
//            this.label19 = new System.Windows.Forms.Label();
//            this.tbTelefono = new System.Windows.Forms.TextBox();
//            this.cmbColonia = new System.Windows.Forms.ComboBox();
//            this.label18 = new System.Windows.Forms.Label();
//            this.cmbMunicipio = new System.Windows.Forms.ComboBox();
//            this.label17 = new System.Windows.Forms.Label();
//            this.cmbEstado = new System.Windows.Forms.ComboBox();
//            this.label15 = new System.Windows.Forms.Label();
//            this.tbCodigoPostal = new System.Windows.Forms.TextBox();
//            this.label14 = new System.Windows.Forms.Label();
//            this.tbNoInt = new System.Windows.Forms.TextBox();
//            this.label13 = new System.Windows.Forms.Label();
//            this.tbNoExt = new System.Windows.Forms.TextBox();
//            this.label12 = new System.Windows.Forms.Label();
//            this.tbCalle = new System.Windows.Forms.TextBox();
//            this.label11 = new System.Windows.Forms.Label();
//            this.tbRazonSocial = new System.Windows.Forms.TextBox();
//            this.label10 = new System.Windows.Forms.Label();
//            this.tbRFC = new System.Windows.Forms.TextBox();
//            this.label9 = new System.Windows.Forms.Label();
//            this.cmbFormasdePago = new System.Windows.Forms.ComboBox();
//            this.label2 = new System.Windows.Forms.Label();
//            this.label4 = new System.Windows.Forms.Label();
//            this.tbDescripcion = new System.Windows.Forms.TextBox();
//            this.errorCliente = new System.Windows.Forms.ErrorProvider(this.components);
//            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
//            this.lblAyuda = new System.Windows.Forms.Label();
//            this.cmbRegimenFiscal = new System.Windows.Forms.ComboBox();
//            this.label5 = new System.Windows.Forms.Label();
//            ((System.ComponentModel.ISupportInitialize)(this.errorCliente)).BeginInit();
//            this.SuspendLayout();
//            // 
//            // btnCerrar
//            // 
//            this.btnCerrar.BackColor = System.Drawing.SystemColors.ControlLight;
//            this.btnCerrar.FlatAppearance.BorderColor = System.Drawing.SystemColors.ControlDarkDark;
//            this.btnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
//            this.btnCerrar.Location = new System.Drawing.Point(446, 505);
//            this.btnCerrar.Name = "btnCerrar";
//            this.btnCerrar.Size = new System.Drawing.Size(75, 25);
//            this.btnCerrar.TabIndex = 20;
//            this.btnCerrar.Text = "Salir";
//            this.btnCerrar.UseVisualStyleBackColor = false;
//            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
//            // 
//            // btnLimpiar
//            // 
//            this.btnLimpiar.BackColor = System.Drawing.SystemColors.HotTrack;
//            this.btnLimpiar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
//            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
//            this.btnLimpiar.ForeColor = System.Drawing.SystemColors.HighlightText;
//            this.btnLimpiar.Location = new System.Drawing.Point(362, 505);
//            this.btnLimpiar.Name = "btnLimpiar";
//            this.btnLimpiar.Size = new System.Drawing.Size(75, 25);
//            this.btnLimpiar.TabIndex = 19;
//            this.btnLimpiar.Text = "Limpiar";
//            this.btnLimpiar.UseVisualStyleBackColor = false;
//            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click_1);
//            // 
//            // btnGuardar
//            // 
//            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
//            this.btnGuardar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
//            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
//            this.btnGuardar.ForeColor = System.Drawing.SystemColors.HighlightText;
//            this.btnGuardar.Location = new System.Drawing.Point(277, 505);
//            this.btnGuardar.Name = "btnGuardar";
//            this.btnGuardar.Size = new System.Drawing.Size(75, 25);
//            this.btnGuardar.TabIndex = 18;
//            this.btnGuardar.Text = "Guardar";
//            this.btnGuardar.UseVisualStyleBackColor = false;
//            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
//            // 
//            // label1
//            // 
//            this.label1.AutoSize = true;
//            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
//            this.label1.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
//            this.label1.Location = new System.Drawing.Point(24, 82);
//            this.label1.Name = "label1";
//            this.label1.Size = new System.Drawing.Size(44, 14);
//            this.label1.TabIndex = 24;
//            this.label1.Text = "Nombre";
//            // 
//            // tbNombre
//            // 
//            this.tbNombre.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
//            this.tbNombre.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.tbNombre.Location = new System.Drawing.Point(26, 99);
//            this.tbNombre.MaxLength = 100;
//            this.tbNombre.Name = "tbNombre";
//            this.tbNombre.Size = new System.Drawing.Size(495, 20);
//            this.tbNombre.TabIndex = 4;
//            this.tbNombre.TextChanged += new System.EventHandler(this.validaCampo);
//            this.tbNombre.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_KeyPress);
//            this.tbNombre.Leave += new System.EventHandler(this.verificarCampoLeave);
//            // 
//            // label3
//            // 
//            this.label3.AutoSize = true;
//            this.label3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
//            this.label3.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
//            this.label3.Location = new System.Drawing.Point(495, 33);
//            this.label3.Name = "label3";
//            this.label3.Size = new System.Drawing.Size(38, 14);
//            this.label3.TabIndex = 23;
//            this.label3.Text = "Activo";
//            // 
//            // label21
//            // 
//            this.label21.AutoSize = true;
//            this.label21.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
//            this.label21.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.label21.ForeColor = System.Drawing.SystemColors.HotTrack;
//            this.label21.Location = new System.Drawing.Point(300, 132);
//            this.label21.Name = "label21";
//            this.label21.Size = new System.Drawing.Size(51, 14);
//            this.label21.TabIndex = 26;
//            this.label21.Text = "Uso CFDI";
//            // 
//            // cmbCFDI
//            // 
//            this.cmbCFDI.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
//            this.cmbCFDI.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
//            this.cmbCFDI.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.cmbCFDI.ForeColor = System.Drawing.SystemColors.WindowText;
//            this.cmbCFDI.FormattingEnabled = true;
//            this.cmbCFDI.Location = new System.Drawing.Point(303, 149);
//            this.cmbCFDI.Name = "cmbCFDI";
//            this.cmbCFDI.Size = new System.Drawing.Size(218, 22);
//            this.cmbCFDI.TabIndex = 6;
//            this.cmbCFDI.SelectedIndexChanged += new System.EventHandler(this.validaCampo);
//            this.cmbCFDI.Leave += new System.EventHandler(this.verificarCampoLeave);
//            // 
//            // chkActivo
//            // 
//            this.chkActivo.AutoSize = true;
//            this.chkActivo.Checked = true;
//            this.chkActivo.CheckState = System.Windows.Forms.CheckState.Checked;
//            this.chkActivo.Enabled = false;
//            this.chkActivo.Location = new System.Drawing.Point(506, 54);
//            this.chkActivo.Name = "chkActivo";
//            this.chkActivo.Size = new System.Drawing.Size(15, 14);
//            this.chkActivo.TabIndex = 3;
//            this.chkActivo.UseVisualStyleBackColor = true;
//            // 
//            // tbCorreoElectronico
//            // 
//            this.tbCorreoElectronico.CharacterCasing = System.Windows.Forms.CharacterCasing.Lower;
//            this.tbCorreoElectronico.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.tbCorreoElectronico.Location = new System.Drawing.Point(26, 342);
//            this.tbCorreoElectronico.MaxLength = 200;
//            this.tbCorreoElectronico.Name = "tbCorreoElectronico";
//            this.tbCorreoElectronico.Size = new System.Drawing.Size(495, 20);
//            this.tbCorreoElectronico.TabIndex = 16;
//            this.tbCorreoElectronico.TextChanged += new System.EventHandler(this.validaCampo);
//            this.tbCorreoElectronico.Leave += new System.EventHandler(this.verificarCampoLeave);
//            // 
//            // label20
//            // 
//            this.label20.AutoSize = true;
//            this.label20.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
//            this.label20.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.label20.ForeColor = System.Drawing.SystemColors.HotTrack;
//            this.label20.Location = new System.Drawing.Point(23, 325);
//            this.label20.Name = "label20";
//            this.label20.Size = new System.Drawing.Size(96, 14);
//            this.label20.TabIndex = 36;
//            this.label20.Text = "Correo Electrónico";
//            // 
//            // label19
//            // 
//            this.label19.AutoSize = true;
//            this.label19.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
//            this.label19.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.label19.ForeColor = System.Drawing.SystemColors.HotTrack;
//            this.label19.Location = new System.Drawing.Point(361, 276);
//            this.label19.Name = "label19";
//            this.label19.Size = new System.Drawing.Size(48, 14);
//            this.label19.TabIndex = 35;
//            this.label19.Text = "Teléfono";
//            // 
//            // tbTelefono
//            // 
//            this.tbTelefono.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
//            this.tbTelefono.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.tbTelefono.Location = new System.Drawing.Point(365, 298);
//            this.tbTelefono.MaxLength = 20;
//            this.tbTelefono.Name = "tbTelefono";
//            this.tbTelefono.Size = new System.Drawing.Size(156, 20);
//            this.tbTelefono.TabIndex = 15;
//            this.tbTelefono.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbTelefonoKeyPress);
//            // 
//            // cmbColonia
//            // 
//            this.cmbColonia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
//            this.cmbColonia.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
//            this.cmbColonia.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.cmbColonia.ForeColor = System.Drawing.SystemColors.WindowText;
//            this.cmbColonia.FormattingEnabled = true;
//            this.cmbColonia.Location = new System.Drawing.Point(26, 297);
//            this.cmbColonia.Name = "cmbColonia";
//            this.cmbColonia.Size = new System.Drawing.Size(312, 22);
//            this.cmbColonia.TabIndex = 14;
//            // 
//            // label18
//            // 
//            this.label18.AutoSize = true;
//            this.label18.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
//            this.label18.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.label18.ForeColor = System.Drawing.SystemColors.HotTrack;
//            this.label18.Location = new System.Drawing.Point(22, 276);
//            this.label18.Name = "label18";
//            this.label18.Size = new System.Drawing.Size(42, 14);
//            this.label18.TabIndex = 34;
//            this.label18.Text = "Colonia";
//            // 
//            // cmbMunicipio
//            // 
//            this.cmbMunicipio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
//            this.cmbMunicipio.Enabled = false;
//            this.cmbMunicipio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
//            this.cmbMunicipio.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.cmbMunicipio.ForeColor = System.Drawing.SystemColors.WindowText;
//            this.cmbMunicipio.FormattingEnabled = true;
//            this.cmbMunicipio.Location = new System.Drawing.Point(365, 246);
//            this.cmbMunicipio.Name = "cmbMunicipio";
//            this.cmbMunicipio.Size = new System.Drawing.Size(156, 22);
//            this.cmbMunicipio.TabIndex = 13;
//            // 
//            // label17
//            // 
//            this.label17.AutoSize = true;
//            this.label17.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
//            this.label17.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.label17.ForeColor = System.Drawing.SystemColors.HotTrack;
//            this.label17.Location = new System.Drawing.Point(361, 224);
//            this.label17.Name = "label17";
//            this.label17.Size = new System.Drawing.Size(51, 14);
//            this.label17.TabIndex = 33;
//            this.label17.Text = "Municipio";
//            // 
//            // cmbEstado
//            // 
//            this.cmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
//            this.cmbEstado.Enabled = false;
//            this.cmbEstado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
//            this.cmbEstado.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.cmbEstado.FormattingEnabled = true;
//            this.cmbEstado.Location = new System.Drawing.Point(183, 246);
//            this.cmbEstado.Name = "cmbEstado";
//            this.cmbEstado.Size = new System.Drawing.Size(155, 22);
//            this.cmbEstado.TabIndex = 11;
//            // 
//            // label15
//            // 
//            this.label15.AutoSize = true;
//            this.label15.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
//            this.label15.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.label15.ForeColor = System.Drawing.SystemColors.HotTrack;
//            this.label15.Location = new System.Drawing.Point(181, 228);
//            this.label15.Name = "label15";
//            this.label15.Size = new System.Drawing.Size(40, 14);
//            this.label15.TabIndex = 31;
//            this.label15.Text = "Estado";
//            // 
//            // tbCodigoPostal
//            // 
//            this.tbCodigoPostal.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
//            this.tbCodigoPostal.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.tbCodigoPostal.Location = new System.Drawing.Point(26, 246);
//            this.tbCodigoPostal.MaxLength = 10;
//            this.tbCodigoPostal.Name = "tbCodigoPostal";
//            this.tbCodigoPostal.Size = new System.Drawing.Size(126, 20);
//            this.tbCodigoPostal.TabIndex = 10;
//            this.tbCodigoPostal.TextChanged += new System.EventHandler(this.validaCampo);
//            this.tbCodigoPostal.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbCodigoPostal_Press);
//            this.tbCodigoPostal.Leave += new System.EventHandler(this.tbCodigoPostal_Leave);
//            // 
//            // label14
//            // 
//            this.label14.AutoSize = true;
//            this.label14.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
//            this.label14.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.label14.ForeColor = System.Drawing.SystemColors.HotTrack;
//            this.label14.Location = new System.Drawing.Point(23, 228);
//            this.label14.Name = "label14";
//            this.label14.Size = new System.Drawing.Size(72, 14);
//            this.label14.TabIndex = 30;
//            this.label14.Text = "Código Postal";
//            // 
//            // tbNoInt
//            // 
//            this.tbNoInt.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
//            this.tbNoInt.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.tbNoInt.Location = new System.Drawing.Point(461, 197);
//            this.tbNoInt.MaxLength = 6;
//            this.tbNoInt.Name = "tbNoInt";
//            this.tbNoInt.Size = new System.Drawing.Size(60, 20);
//            this.tbNoInt.TabIndex = 9;
//            this.tbNoInt.TextChanged += new System.EventHandler(this.validaCampo);
//            // 
//            // label13
//            // 
//            this.label13.AutoSize = true;
//            this.label13.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
//            this.label13.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.label13.ForeColor = System.Drawing.SystemColors.HotTrack;
//            this.label13.Location = new System.Drawing.Point(460, 180);
//            this.label13.Name = "label13";
//            this.label13.Size = new System.Drawing.Size(37, 14);
//            this.label13.TabIndex = 29;
//            this.label13.Text = "No. Int";
//            // 
//            // tbNoExt
//            // 
//            this.tbNoExt.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
//            this.tbNoExt.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.tbNoExt.Location = new System.Drawing.Point(369, 197);
//            this.tbNoExt.MaxLength = 6;
//            this.tbNoExt.Name = "tbNoExt";
//            this.tbNoExt.Size = new System.Drawing.Size(60, 20);
//            this.tbNoExt.TabIndex = 8;
//            this.tbNoExt.TextChanged += new System.EventHandler(this.validaCampo);
//            this.tbNoExt.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_KeyPress);
//            this.tbNoExt.Leave += new System.EventHandler(this.verificarCampoLeave);
//            // 
//            // label12
//            // 
//            this.label12.AutoSize = true;
//            this.label12.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
//            this.label12.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.label12.ForeColor = System.Drawing.SystemColors.HotTrack;
//            this.label12.Location = new System.Drawing.Point(367, 180);
//            this.label12.Name = "label12";
//            this.label12.Size = new System.Drawing.Size(41, 14);
//            this.label12.TabIndex = 28;
//            this.label12.Text = "No. Ext";
//            // 
//            // tbCalle
//            // 
//            this.tbCalle.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
//            this.tbCalle.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.tbCalle.Location = new System.Drawing.Point(26, 197);
//            this.tbCalle.MaxLength = 50;
//            this.tbCalle.Name = "tbCalle";
//            this.tbCalle.Size = new System.Drawing.Size(312, 20);
//            this.tbCalle.TabIndex = 7;
//            this.tbCalle.TextChanged += new System.EventHandler(this.validaCampo);
//            this.tbCalle.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_KeyPress);
//            this.tbCalle.Leave += new System.EventHandler(this.verificarCampoLeave);
//            // 
//            // label11
//            // 
//            this.label11.AutoSize = true;
//            this.label11.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
//            this.label11.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.label11.ForeColor = System.Drawing.SystemColors.HotTrack;
//            this.label11.Location = new System.Drawing.Point(23, 180);
//            this.label11.Name = "label11";
//            this.label11.Size = new System.Drawing.Size(30, 14);
//            this.label11.TabIndex = 27;
//            this.label11.Text = "Calle";
//            // 
//            // tbRazonSocial
//            // 
//            this.tbRazonSocial.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
//            this.tbRazonSocial.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.tbRazonSocial.Location = new System.Drawing.Point(212, 51);
//            this.tbRazonSocial.MaxLength = 100;
//            this.tbRazonSocial.Name = "tbRazonSocial";
//            this.tbRazonSocial.Size = new System.Drawing.Size(256, 20);
//            this.tbRazonSocial.TabIndex = 2;
//            this.tbRazonSocial.TextChanged += new System.EventHandler(this.validaCampo);
//            this.tbRazonSocial.KeyDown += new System.Windows.Forms.KeyEventHandler(this.abrirBusquedaAvanzada);
//            this.tbRazonSocial.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbRazonSocial_Press);
//            this.tbRazonSocial.Leave += new System.EventHandler(this.verificarCampoLeave);
//            // 
//            // label10
//            // 
//            this.label10.AutoSize = true;
//            this.label10.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.label10.ForeColor = System.Drawing.SystemColors.HotTrack;
//            this.label10.Location = new System.Drawing.Point(209, 34);
//            this.label10.Name = "label10";
//            this.label10.Size = new System.Drawing.Size(70, 14);
//            this.label10.TabIndex = 22;
//            this.label10.Text = "Razón Social";
//            // 
//            // tbRFC
//            // 
//            this.tbRFC.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
//            this.tbRFC.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.tbRFC.Location = new System.Drawing.Point(26, 51);
//            this.tbRFC.MaxLength = 13;
//            this.tbRFC.Name = "tbRFC";
//            this.tbRFC.Size = new System.Drawing.Size(148, 20);
//            this.tbRFC.TabIndex = 1;
//            this.tbRFC.TextChanged += new System.EventHandler(this.validaCampo);
//            this.tbRFC.KeyDown += new System.Windows.Forms.KeyEventHandler(this.abrirBusquedaAvanzada);
//            this.tbRFC.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbRFC_Press);
//            this.tbRFC.Leave += new System.EventHandler(this.verificarCampoLeave);
//            // 
//            // label9
//            // 
//            this.label9.AutoSize = true;
//            this.label9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
//            this.label9.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.label9.ForeColor = System.Drawing.SystemColors.HotTrack;
//            this.label9.Location = new System.Drawing.Point(23, 34);
//            this.label9.Name = "label9";
//            this.label9.Size = new System.Drawing.Size(27, 14);
//            this.label9.TabIndex = 21;
//            this.label9.Text = "RFC";
//            // 
//            // cmbFormasdePago
//            // 
//            this.cmbFormasdePago.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
//            this.cmbFormasdePago.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
//            this.cmbFormasdePago.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.cmbFormasdePago.ForeColor = System.Drawing.SystemColors.WindowText;
//            this.cmbFormasdePago.FormattingEnabled = true;
//            this.cmbFormasdePago.Location = new System.Drawing.Point(26, 149);
//            this.cmbFormasdePago.Name = "cmbFormasdePago";
//            this.cmbFormasdePago.Size = new System.Drawing.Size(218, 22);
//            this.cmbFormasdePago.TabIndex = 5;
//            this.cmbFormasdePago.SelectedIndexChanged += new System.EventHandler(this.validaCampo);
//            this.cmbFormasdePago.Leave += new System.EventHandler(this.verificarCampoLeave);
//            // 
//            // label2
//            // 
//            this.label2.AutoSize = true;
//            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
//            this.label2.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.label2.ForeColor = System.Drawing.SystemColors.HotTrack;
//            this.label2.Location = new System.Drawing.Point(23, 131);
//            this.label2.Name = "label2";
//            this.label2.Size = new System.Drawing.Size(79, 14);
//            this.label2.TabIndex = 25;
//            this.label2.Text = "Forma de Pago";
//            // 
//            // label4
//            // 
//            this.label4.AutoSize = true;
//            this.label4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
//            this.label4.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.label4.ForeColor = System.Drawing.SystemColors.HotTrack;
//            this.label4.Location = new System.Drawing.Point(24, 423);
//            this.label4.Name = "label4";
//            this.label4.Size = new System.Drawing.Size(64, 14);
//            this.label4.TabIndex = 37;
//            this.label4.Text = "Descripción";
//            // 
//            // tbDescripcion
//            // 
//            this.tbDescripcion.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
//            this.tbDescripcion.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.tbDescripcion.Location = new System.Drawing.Point(26, 440);
//            this.tbDescripcion.MaxLength = 255;
//            this.tbDescripcion.Multiline = true;
//            this.tbDescripcion.Name = "tbDescripcion";
//            this.tbDescripcion.Size = new System.Drawing.Size(495, 50);
//            this.tbDescripcion.TabIndex = 17;
//            this.tbDescripcion.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_KeyPress);
//            // 
//            // errorCliente
//            // 
//            this.errorCliente.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
//            this.errorCliente.ContainerControl = this;
//            // 
//            // lblAyuda
//            // 
//            this.lblAyuda.AutoSize = true;
//            this.lblAyuda.Cursor = System.Windows.Forms.Cursors.Hand;
//            this.lblAyuda.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
//            this.lblAyuda.Location = new System.Drawing.Point(161, 34);
//            this.lblAyuda.Name = "lblAyuda";
//            this.lblAyuda.Size = new System.Drawing.Size(13, 14);
//            this.lblAyuda.TabIndex = 39;
//            this.lblAyuda.Text = "?";
//            this.toolTip.SetToolTip(this.lblAyuda, "Validar RFC");
//            this.lblAyuda.Click += new System.EventHandler(this.lblAyuda_Click);
//            // 
//            // cmbRegimenFiscal
//            // 
//            this.cmbRegimenFiscal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
//            this.cmbRegimenFiscal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
//            this.cmbRegimenFiscal.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.cmbRegimenFiscal.ForeColor = System.Drawing.SystemColors.WindowText;
//            this.cmbRegimenFiscal.FormattingEnabled = true;
//            this.cmbRegimenFiscal.Location = new System.Drawing.Point(26, 392);
//            this.cmbRegimenFiscal.Name = "cmbRegimenFiscal";
//            this.cmbRegimenFiscal.Size = new System.Drawing.Size(492, 22);
//            this.cmbRegimenFiscal.TabIndex = 40;
//            // 
//            // label5
//            // 
//            this.label5.AutoSize = true;
//            this.label5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
//            this.label5.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.label5.ForeColor = System.Drawing.SystemColors.HotTrack;
//            this.label5.Location = new System.Drawing.Point(22, 375);
//            this.label5.Name = "label5";
//            this.label5.Size = new System.Drawing.Size(79, 14);
//            this.label5.TabIndex = 41;
//            this.label5.Text = "Regimen Fiscal";
//            // 
//            // WFCliente
//            // 
//            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
//            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
//            this.ClientSize = new System.Drawing.Size(548, 545);
//            this.ControlBox = false;
//            this.Controls.Add(this.cmbRegimenFiscal);
//            this.Controls.Add(this.label5);
//            this.Controls.Add(this.lblAyuda);
//            this.Controls.Add(this.tbDescripcion);
//            this.Controls.Add(this.label4);
//            this.Controls.Add(this.label2);
//            this.Controls.Add(this.btnCerrar);
//            this.Controls.Add(this.cmbFormasdePago);
//            this.Controls.Add(this.btnLimpiar);
//            this.Controls.Add(this.label1);
//            this.Controls.Add(this.btnGuardar);
//            this.Controls.Add(this.tbNombre);
//            this.Controls.Add(this.label3);
//            this.Controls.Add(this.tbCorreoElectronico);
//            this.Controls.Add(this.label21);
//            this.Controls.Add(this.label9);
//            this.Controls.Add(this.cmbCFDI);
//            this.Controls.Add(this.tbRFC);
//            this.Controls.Add(this.chkActivo);
//            this.Controls.Add(this.label10);
//            this.Controls.Add(this.tbRazonSocial);
//            this.Controls.Add(this.label20);
//            this.Controls.Add(this.label11);
//            this.Controls.Add(this.label19);
//            this.Controls.Add(this.tbCalle);
//            this.Controls.Add(this.tbTelefono);
//            this.Controls.Add(this.label12);
//            this.Controls.Add(this.cmbColonia);
//            this.Controls.Add(this.tbNoExt);
//            this.Controls.Add(this.label18);
//            this.Controls.Add(this.label13);
//            this.Controls.Add(this.cmbMunicipio);
//            this.Controls.Add(this.tbNoInt);
//            this.Controls.Add(this.label17);
//            this.Controls.Add(this.label14);
//            this.Controls.Add(this.tbCodigoPostal);
//            this.Controls.Add(this.cmbEstado);
//            this.Controls.Add(this.label15);
//            this.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
//            this.KeyPreview = true;
//            this.Name = "WFCliente";
//            this.Text = "Cliente";
//            this.Load += new System.EventHandler(this.WFCliente_Load);
//            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.accionAtajos);
//            ((System.ComponentModel.ISupportInitialize)(this.errorCliente)).EndInit();
//            this.ResumeLayout(false);
//            this.PerformLayout();

//        }



//        #endregion

//        private System.Windows.Forms.Button btnCerrar;
//        private System.Windows.Forms.Button btnLimpiar;
//        private System.Windows.Forms.Button btnGuardar;
//        private System.Windows.Forms.Label label1;
//        private System.Windows.Forms.TextBox tbNombre;
//        private System.Windows.Forms.Label label3;
//        private System.Windows.Forms.Label label21;
//        private System.Windows.Forms.ComboBox cmbCFDI;
//        private System.Windows.Forms.CheckBox chkActivo;
//        private System.Windows.Forms.TextBox tbCorreoElectronico;
//        private System.Windows.Forms.Label label20;
//        private System.Windows.Forms.Label label19;
//        private System.Windows.Forms.TextBox tbTelefono;
//        private System.Windows.Forms.ComboBox cmbColonia;
//        private System.Windows.Forms.Label label18;
//        private System.Windows.Forms.ComboBox cmbMunicipio;
//        private System.Windows.Forms.Label label17;
//        private System.Windows.Forms.ComboBox cmbEstado;
//        private System.Windows.Forms.Label label15;
//        private System.Windows.Forms.TextBox tbCodigoPostal;
//        private System.Windows.Forms.Label label14;
//        private System.Windows.Forms.TextBox tbNoInt;
//        private System.Windows.Forms.Label label13;
//        private System.Windows.Forms.TextBox tbNoExt;
//        private System.Windows.Forms.Label label12;
//        private System.Windows.Forms.TextBox tbCalle;
//        private System.Windows.Forms.Label label11;
//        private System.Windows.Forms.TextBox tbRazonSocial;
//        private System.Windows.Forms.Label label10;
//        private System.Windows.Forms.TextBox tbRFC;
//        private System.Windows.Forms.Label label9;
//        private System.Windows.Forms.ComboBox cmbFormasdePago;
//        private System.Windows.Forms.Label label2;
//        private System.Windows.Forms.Label label4;
//        private System.Windows.Forms.TextBox tbDescripcion;
//        private System.Windows.Forms.ErrorProvider errorCliente;
//        private System.Windows.Forms.ToolTip toolTip;
//        private System.Windows.Forms.Label lblAyuda;
//        private System.Windows.Forms.ComboBox cmbRegimenFiscal;
//        private System.Windows.Forms.Label label5;
//    }
//}




using System.Drawing;
namespace WindowsForms.Catalogo
{
    partial class WFCliente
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
            this.btnCerrar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.tbNombre = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.cmbCFDI = new System.Windows.Forms.ComboBox();
            this.chkActivo = new System.Windows.Forms.CheckBox();
            this.tbCorreoElectronico = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.tbTelefono = new System.Windows.Forms.TextBox();
            this.cmbColonia = new System.Windows.Forms.ComboBox();
            this.label18 = new System.Windows.Forms.Label();
            this.cmbMunicipio = new System.Windows.Forms.ComboBox();
            this.label17 = new System.Windows.Forms.Label();
            this.cmbEstado = new System.Windows.Forms.ComboBox();
            this.label15 = new System.Windows.Forms.Label();
            this.tbCodigoPostal = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.tbNoInt = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.tbNoExt = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.tbCalle = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.tbRazonSocial = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.tbRFC = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.cmbFormasdePago = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.tbDescripcion = new System.Windows.Forms.TextBox();
            this.errorCliente = new System.Windows.Forms.ErrorProvider(this.components);
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.lblAyuda = new System.Windows.Forms.Label();
            this.cmbRegimenFiscal = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.chkSinFactura = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.errorCliente)).BeginInit();
            this.SuspendLayout();
            // 
            // btnCerrar
            // 
            this.btnCerrar.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btnCerrar.FlatAppearance.BorderColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrar.Location = new System.Drawing.Point(446, 530);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(75, 25);
            this.btnCerrar.TabIndex = 20;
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
            this.btnLimpiar.Location = new System.Drawing.Point(362, 530);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(75, 25);
            this.btnLimpiar.TabIndex = 19;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click_1);
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnGuardar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnGuardar.Location = new System.Drawing.Point(277, 530);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(75, 25);
            this.btnGuardar.TabIndex = 18;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(24, 107);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 16);
            this.label1.TabIndex = 24;
            this.label1.Text = "Nombre";
            // 
            // tbNombre
            // 
            this.tbNombre.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbNombre.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbNombre.Location = new System.Drawing.Point(26, 124);
            this.tbNombre.MaxLength = 100;
            this.tbNombre.Name = "tbNombre";
            this.tbNombre.Size = new System.Drawing.Size(495, 23);
            this.tbNombre.TabIndex = 4;
            this.tbNombre.TextChanged += new System.EventHandler(this.validaCampo);
            this.tbNombre.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_KeyPress);
            this.tbNombre.Leave += new System.EventHandler(this.verificarCampoLeave);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label3.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label3.Location = new System.Drawing.Point(495, 58);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 16);
            this.label3.TabIndex = 23;
            this.label3.Text = "Activo";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label21.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label21.Location = new System.Drawing.Point(300, 157);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(67, 16);
            this.label21.TabIndex = 26;
            this.label21.Text = "Uso CFDI";
            // 
            // cmbCFDI
            // 
            this.cmbCFDI.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCFDI.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCFDI.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCFDI.ForeColor = System.Drawing.SystemColors.WindowText;
            this.cmbCFDI.FormattingEnabled = true;
            this.cmbCFDI.Location = new System.Drawing.Point(303, 174);
            this.cmbCFDI.Name = "cmbCFDI";
            this.cmbCFDI.Size = new System.Drawing.Size(218, 24);
            this.cmbCFDI.TabIndex = 6;
            this.cmbCFDI.SelectedIndexChanged += new System.EventHandler(this.validaCampo);
            this.cmbCFDI.Leave += new System.EventHandler(this.verificarCampoLeave);
            // 
            // chkActivo
            // 
            this.chkActivo.AutoSize = true;
            this.chkActivo.Checked = true;
            this.chkActivo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActivo.Enabled = false;
            this.chkActivo.Location = new System.Drawing.Point(506, 79);
            this.chkActivo.Name = "chkActivo";
            this.chkActivo.Size = new System.Drawing.Size(18, 17);
            this.chkActivo.TabIndex = 3;
            this.chkActivo.UseVisualStyleBackColor = true;
            // 
            // tbCorreoElectronico
            // 
            this.tbCorreoElectronico.CharacterCasing = System.Windows.Forms.CharacterCasing.Lower;
            this.tbCorreoElectronico.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbCorreoElectronico.Location = new System.Drawing.Point(26, 367);
            this.tbCorreoElectronico.MaxLength = 200;
            this.tbCorreoElectronico.Name = "tbCorreoElectronico";
            this.tbCorreoElectronico.Size = new System.Drawing.Size(495, 23);
            this.tbCorreoElectronico.TabIndex = 16;
            this.tbCorreoElectronico.TextChanged += new System.EventHandler(this.validaCampo);
            this.tbCorreoElectronico.Leave += new System.EventHandler(this.verificarCampoLeave);
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label20.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label20.Location = new System.Drawing.Point(23, 350);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(125, 16);
            this.label20.TabIndex = 36;
            this.label20.Text = "Correo Electrónico";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label19.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label19.Location = new System.Drawing.Point(361, 301);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(61, 16);
            this.label19.TabIndex = 35;
            this.label19.Text = "Teléfono";
            // 
            // tbTelefono
            // 
            this.tbTelefono.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbTelefono.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbTelefono.Location = new System.Drawing.Point(365, 323);
            this.tbTelefono.MaxLength = 20;
            this.tbTelefono.Name = "tbTelefono";
            this.tbTelefono.Size = new System.Drawing.Size(156, 23);
            this.tbTelefono.TabIndex = 15;
            this.tbTelefono.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbTelefonoKeyPress);
            // 
            // cmbColonia
            // 
            this.cmbColonia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbColonia.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbColonia.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbColonia.ForeColor = System.Drawing.SystemColors.WindowText;
            this.cmbColonia.FormattingEnabled = true;
            this.cmbColonia.Location = new System.Drawing.Point(26, 322);
            this.cmbColonia.Name = "cmbColonia";
            this.cmbColonia.Size = new System.Drawing.Size(312, 24);
            this.cmbColonia.TabIndex = 14;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label18.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label18.Location = new System.Drawing.Point(22, 301);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(55, 16);
            this.label18.TabIndex = 34;
            this.label18.Text = "Colonia";
            // 
            // cmbMunicipio
            // 
            this.cmbMunicipio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMunicipio.Enabled = false;
            this.cmbMunicipio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbMunicipio.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbMunicipio.ForeColor = System.Drawing.SystemColors.WindowText;
            this.cmbMunicipio.FormattingEnabled = true;
            this.cmbMunicipio.Location = new System.Drawing.Point(365, 271);
            this.cmbMunicipio.Name = "cmbMunicipio";
            this.cmbMunicipio.Size = new System.Drawing.Size(156, 24);
            this.cmbMunicipio.TabIndex = 13;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label17.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label17.Location = new System.Drawing.Point(361, 249);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(66, 16);
            this.label17.TabIndex = 33;
            this.label17.Text = "Municipio";
            // 
            // cmbEstado
            // 
            this.cmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstado.Enabled = false;
            this.cmbEstado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbEstado.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEstado.FormattingEnabled = true;
            this.cmbEstado.Location = new System.Drawing.Point(183, 271);
            this.cmbEstado.Name = "cmbEstado";
            this.cmbEstado.Size = new System.Drawing.Size(155, 24);
            this.cmbEstado.TabIndex = 11;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label15.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label15.Location = new System.Drawing.Point(181, 253);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(51, 16);
            this.label15.TabIndex = 31;
            this.label15.Text = "Estado";
            // 
            // tbCodigoPostal
            // 
            this.tbCodigoPostal.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbCodigoPostal.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbCodigoPostal.Location = new System.Drawing.Point(26, 271);
            this.tbCodigoPostal.MaxLength = 10;
            this.tbCodigoPostal.Name = "tbCodigoPostal";
            this.tbCodigoPostal.Size = new System.Drawing.Size(126, 23);
            this.tbCodigoPostal.TabIndex = 10;
            this.tbCodigoPostal.TextChanged += new System.EventHandler(this.validaCampo);
            this.tbCodigoPostal.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbCodigoPostal_Press);
            this.tbCodigoPostal.Leave += new System.EventHandler(this.tbCodigoPostal_Leave);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label14.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label14.Location = new System.Drawing.Point(23, 253);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(95, 16);
            this.label14.TabIndex = 30;
            this.label14.Text = "Código Postal";
            // 
            // tbNoInt
            // 
            this.tbNoInt.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbNoInt.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbNoInt.Location = new System.Drawing.Point(461, 222);
            this.tbNoInt.MaxLength = 6;
            this.tbNoInt.Name = "tbNoInt";
            this.tbNoInt.Size = new System.Drawing.Size(60, 23);
            this.tbNoInt.TabIndex = 9;
            this.tbNoInt.TextChanged += new System.EventHandler(this.validaCampo);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label13.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label13.Location = new System.Drawing.Point(460, 205);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(47, 16);
            this.label13.TabIndex = 29;
            this.label13.Text = "No. Int";
            // 
            // tbNoExt
            // 
            this.tbNoExt.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbNoExt.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbNoExt.Location = new System.Drawing.Point(369, 222);
            this.tbNoExt.MaxLength = 6;
            this.tbNoExt.Name = "tbNoExt";
            this.tbNoExt.Size = new System.Drawing.Size(60, 23);
            this.tbNoExt.TabIndex = 8;
            this.tbNoExt.TextChanged += new System.EventHandler(this.validaCampo);
            this.tbNoExt.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_KeyPress);
            this.tbNoExt.Leave += new System.EventHandler(this.verificarCampoLeave);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label12.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label12.Location = new System.Drawing.Point(367, 205);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(51, 16);
            this.label12.TabIndex = 28;
            this.label12.Text = "No. Ext";
            // 
            // tbCalle
            // 
            this.tbCalle.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbCalle.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbCalle.Location = new System.Drawing.Point(26, 222);
            this.tbCalle.MaxLength = 50;
            this.tbCalle.Name = "tbCalle";
            this.tbCalle.Size = new System.Drawing.Size(312, 23);
            this.tbCalle.TabIndex = 7;
            this.tbCalle.TextChanged += new System.EventHandler(this.validaCampo);
            this.tbCalle.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_KeyPress);
            this.tbCalle.Leave += new System.EventHandler(this.verificarCampoLeave);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label11.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label11.Location = new System.Drawing.Point(23, 205);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(39, 16);
            this.label11.TabIndex = 27;
            this.label11.Text = "Calle";
            // 
            // tbRazonSocial
            // 
            this.tbRazonSocial.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbRazonSocial.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbRazonSocial.Location = new System.Drawing.Point(212, 76);
            this.tbRazonSocial.MaxLength = 100;
            this.tbRazonSocial.Name = "tbRazonSocial";
            this.tbRazonSocial.Size = new System.Drawing.Size(256, 23);
            this.tbRazonSocial.TabIndex = 2;
            this.tbRazonSocial.TextChanged += new System.EventHandler(this.validaCampo);
            this.tbRazonSocial.KeyDown += new System.Windows.Forms.KeyEventHandler(this.abrirBusquedaAvanzada);
            this.tbRazonSocial.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbRazonSocial_Press);
            this.tbRazonSocial.Leave += new System.EventHandler(this.verificarCampoLeave);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label10.Location = new System.Drawing.Point(209, 59);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(89, 16);
            this.label10.TabIndex = 22;
            this.label10.Text = "Razón Social";
            // 
            // tbRFC
            // 
            this.tbRFC.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbRFC.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbRFC.Location = new System.Drawing.Point(26, 76);
            this.tbRFC.MaxLength = 13;
            this.tbRFC.Name = "tbRFC";
            this.tbRFC.Size = new System.Drawing.Size(148, 23);
            this.tbRFC.TabIndex = 1;
            this.tbRFC.TextChanged += new System.EventHandler(this.validaCampo);
            this.tbRFC.KeyDown += new System.Windows.Forms.KeyEventHandler(this.abrirBusquedaAvanzada);
            this.tbRFC.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbRFC_Press);
            this.tbRFC.Leave += new System.EventHandler(this.verificarCampoLeave);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label9.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label9.Location = new System.Drawing.Point(23, 59);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(36, 16);
            this.label9.TabIndex = 21;
            this.label9.Text = "RFC";
            // 
            // cmbFormasdePago
            // 
            this.cmbFormasdePago.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFormasdePago.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbFormasdePago.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbFormasdePago.ForeColor = System.Drawing.SystemColors.WindowText;
            this.cmbFormasdePago.FormattingEnabled = true;
            this.cmbFormasdePago.Location = new System.Drawing.Point(26, 174);
            this.cmbFormasdePago.Name = "cmbFormasdePago";
            this.cmbFormasdePago.Size = new System.Drawing.Size(218, 24);
            this.cmbFormasdePago.TabIndex = 5;
            this.cmbFormasdePago.SelectedIndexChanged += new System.EventHandler(this.validaCampo);
            this.cmbFormasdePago.Leave += new System.EventHandler(this.verificarCampoLeave);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label2.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label2.Location = new System.Drawing.Point(23, 156);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(105, 16);
            this.label2.TabIndex = 25;
            this.label2.Text = "Forma de Pago";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label4.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label4.Location = new System.Drawing.Point(24, 448);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(81, 16);
            this.label4.TabIndex = 37;
            this.label4.Text = "Descripción";
            // 
            // tbDescripcion
            // 
            this.tbDescripcion.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbDescripcion.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbDescripcion.Location = new System.Drawing.Point(26, 465);
            this.tbDescripcion.MaxLength = 255;
            this.tbDescripcion.Multiline = true;
            this.tbDescripcion.Name = "tbDescripcion";
            this.tbDescripcion.Size = new System.Drawing.Size(495, 50);
            this.tbDescripcion.TabIndex = 17;
            this.tbDescripcion.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_KeyPress);
            // 
            // errorCliente
            // 
            this.errorCliente.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorCliente.ContainerControl = this;
            // 
            // lblAyuda
            // 
            this.lblAyuda.AutoSize = true;
            this.lblAyuda.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblAyuda.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lblAyuda.Location = new System.Drawing.Point(161, 59);
            this.lblAyuda.Name = "lblAyuda";
            this.lblAyuda.Size = new System.Drawing.Size(15, 16);
            this.lblAyuda.TabIndex = 39;
            this.lblAyuda.Text = "?";
            this.toolTip.SetToolTip(this.lblAyuda, "Validar RFC");
            this.lblAyuda.Click += new System.EventHandler(this.lblAyuda_Click);
            // 
            // cmbRegimenFiscal
            // 
            this.cmbRegimenFiscal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRegimenFiscal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbRegimenFiscal.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbRegimenFiscal.ForeColor = System.Drawing.SystemColors.WindowText;
            this.cmbRegimenFiscal.FormattingEnabled = true;
            this.cmbRegimenFiscal.Location = new System.Drawing.Point(26, 417);
            this.cmbRegimenFiscal.Name = "cmbRegimenFiscal";
            this.cmbRegimenFiscal.Size = new System.Drawing.Size(492, 24);
            this.cmbRegimenFiscal.TabIndex = 40;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label5.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label5.Location = new System.Drawing.Point(22, 400);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(104, 16);
            this.label5.TabIndex = 41;
            this.label5.Text = "Regimen Fiscal";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label6.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label6.Location = new System.Drawing.Point(26, 25);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(271, 20);
            this.label6.TabIndex = 42;
            this.label6.Text = "Cliente Sin datos de Facturación.";
            // 
            // chkSinFactura
            // 
            this.chkSinFactura.AutoSize = true;
            this.chkSinFactura.Location = new System.Drawing.Point(249, 25);
            this.chkSinFactura.Name = "chkSinFactura";
            this.chkSinFactura.Size = new System.Drawing.Size(18, 17);
            this.chkSinFactura.TabIndex = 43;
            this.chkSinFactura.UseVisualStyleBackColor = true;
            this.chkSinFactura.CheckedChanged += new System.EventHandler(this.chkSinFactura_CheckedChanged);
            // 
            // WFCliente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(548, 576);
            this.ControlBox = false;
            this.Controls.Add(this.chkSinFactura);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.cmbRegimenFiscal);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblAyuda);
            this.Controls.Add(this.tbDescripcion);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.cmbFormasdePago);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.tbNombre);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tbCorreoElectronico);
            this.Controls.Add(this.label21);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.cmbCFDI);
            this.Controls.Add(this.tbRFC);
            this.Controls.Add(this.chkActivo);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.tbRazonSocial);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.tbCalle);
            this.Controls.Add(this.tbTelefono);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.cmbColonia);
            this.Controls.Add(this.tbNoExt);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.cmbMunicipio);
            this.Controls.Add(this.tbNoInt);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.tbCodigoPostal);
            this.Controls.Add(this.cmbEstado);
            this.Controls.Add(this.label15);
            this.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.Name = "WFCliente";
            this.Text = "Cliente";
            this.Load += new System.EventHandler(this.WFCliente_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.accionAtajos);
            ((System.ComponentModel.ISupportInitialize)(this.errorCliente)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }



        #endregion

        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbNombre;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.ComboBox cmbCFDI;
        private System.Windows.Forms.CheckBox chkActivo;
        private System.Windows.Forms.TextBox tbCorreoElectronico;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox tbTelefono;
        private System.Windows.Forms.ComboBox cmbColonia;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.ComboBox cmbMunicipio;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox tbCodigoPostal;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox tbNoInt;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox tbNoExt;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox tbCalle;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox tbRazonSocial;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox tbRFC;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cmbFormasdePago;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tbDescripcion;
        private System.Windows.Forms.ErrorProvider errorCliente;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.Label lblAyuda;
        private System.Windows.Forms.ComboBox cmbRegimenFiscal;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.CheckBox chkSinFactura;
        private System.Windows.Forms.Label label6;
    }
}