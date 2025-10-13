namespace WindowsForms.MovimientosAlmacen
{
    partial class WFCambioClave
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
            this.txtClaveConvertir = new System.Windows.Forms.TextBox();
            this.txtDescripción = new System.Windows.Forms.TextBox();
            this.txtRelacion = new System.Windows.Forms.TextBox();
            this.cbAlmacen = new System.Windows.Forms.ComboBox();
            this.lblExistencia = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtCantidadConvert = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.dgArticulos = new System.Windows.Forms.DataGridView();
            this.CLAVE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DESC = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CANTMAY = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UNCOMP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CANTSUP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UNVENT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.tbCantidad = new System.Windows.Forms.TextBox();
            this.tbNombreArticulo = new System.Windows.Forms.TextBox();
            this.tbClaveArticulo = new System.Windows.Forms.TextBox();
            this.btnLimpiarDetalle = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label20 = new System.Windows.Forms.Label();
            this.tbTotalAConvertir = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.tbTotalConvertida = new System.Windows.Forms.TextBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.txtObservaciones = new System.Windows.Forms.TextBox();
            this.txtUnidadMedida = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgArticulos)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtClaveConvertir
            // 
            this.txtClaveConvertir.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtClaveConvertir.Location = new System.Drawing.Point(9, 60);
            this.txtClaveConvertir.Name = "txtClaveConvertir";
            this.txtClaveConvertir.Size = new System.Drawing.Size(104, 22);
            this.txtClaveConvertir.TabIndex = 1;
            this.txtClaveConvertir.Leave += new System.EventHandler(this.txtClaveConvertir_TextChanged);
            // 
            // txtDescripción
            // 
            this.txtDescripción.Enabled = false;
            this.txtDescripción.Location = new System.Drawing.Point(142, 60);
            this.txtDescripción.Name = "txtDescripción";
            this.txtDescripción.ReadOnly = true;
            this.txtDescripción.Size = new System.Drawing.Size(285, 22);
            this.txtDescripción.TabIndex = 1;
            // 
            // txtRelacion
            // 
            this.txtRelacion.Enabled = false;
            this.txtRelacion.Location = new System.Drawing.Point(455, 60);
            this.txtRelacion.Name = "txtRelacion";
            this.txtRelacion.ReadOnly = true;
            this.txtRelacion.Size = new System.Drawing.Size(100, 22);
            this.txtRelacion.TabIndex = 2;
            // 
            // cbAlmacen
            // 
            this.cbAlmacen.FormattingEnabled = true;
            this.cbAlmacen.Location = new System.Drawing.Point(6, 123);
            this.cbAlmacen.Name = "cbAlmacen";
            this.cbAlmacen.Size = new System.Drawing.Size(151, 24);
            this.cbAlmacen.TabIndex = 2;
            // 
            // lblExistencia
            // 
            this.lblExistencia.AutoSize = true;
            this.lblExistencia.Location = new System.Drawing.Point(278, 126);
            this.lblExistencia.Name = "lblExistencia";
            this.lblExistencia.Size = new System.Drawing.Size(14, 16);
            this.lblExistencia.TabIndex = 4;
            this.lblExistencia.Text = "0";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label2.Location = new System.Drawing.Point(6, 32);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 16);
            this.label2.TabIndex = 5;
            this.label2.Text = "Clave";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label3.Location = new System.Drawing.Point(253, 32);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(79, 16);
            this.label3.TabIndex = 6;
            this.label3.Text = "Descripción";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label4.Location = new System.Drawing.Point(441, 32);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(132, 16);
            this.label4.TabIndex = 7;
            this.label4.Text = "Relacion Conversión";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label5.Location = new System.Drawing.Point(12, 95);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(60, 16);
            this.label5.TabIndex = 8;
            this.label5.Text = "Almacen";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label6.Location = new System.Drawing.Point(253, 95);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(68, 16);
            this.label6.TabIndex = 9;
            this.label6.Text = "Existencia";
            // 
            // txtCantidadConvert
            // 
            this.txtCantidadConvert.Location = new System.Drawing.Point(455, 126);
            this.txtCantidadConvert.Name = "txtCantidadConvert";
            this.txtCantidadConvert.Size = new System.Drawing.Size(100, 22);
            this.txtCantidadConvert.TabIndex = 3;
            this.txtCantidadConvert.Leave += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label7.Location = new System.Drawing.Point(447, 95);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(126, 16);
            this.label7.TabIndex = 11;
            this.label7.Text = "Cantidad a convertir";
            // 
            // dgArticulos
            // 
            this.dgArticulos.AllowUserToAddRows = false;
            this.dgArticulos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgArticulos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.CLAVE,
            this.DESC,
            this.CANTMAY,
            this.UNCOMP,
            this.CANTSUP,
            this.UNVENT});
            this.dgArticulos.Location = new System.Drawing.Point(15, 76);
            this.dgArticulos.MultiSelect = false;
            this.dgArticulos.Name = "dgArticulos";
            this.dgArticulos.RowHeadersWidth = 51;
            this.dgArticulos.RowTemplate.Height = 24;
            this.dgArticulos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgArticulos.Size = new System.Drawing.Size(564, 219);
            this.dgArticulos.TabIndex = 12;
            this.dgArticulos.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgArticulos_CellContentDoubleClick);
            // 
            // CLAVE
            // 
            this.CLAVE.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.CLAVE.HeaderText = "Clave";
            this.CLAVE.MinimumWidth = 6;
            this.CLAVE.Name = "CLAVE";
            this.CLAVE.ReadOnly = true;
            this.CLAVE.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.CLAVE.Width = 71;
            // 
            // DESC
            // 
            this.DESC.HeaderText = "Articulo";
            this.DESC.MinimumWidth = 6;
            this.DESC.Name = "DESC";
            this.DESC.ReadOnly = true;
            this.DESC.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.DESC.Width = 80;
            // 
            // CANTMAY
            // 
            this.CANTMAY.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.CANTMAY.HeaderText = "Mayoreo";
            this.CANTMAY.MinimumWidth = 6;
            this.CANTMAY.Name = "CANTMAY";
            this.CANTMAY.ReadOnly = true;
            this.CANTMAY.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.CANTMAY.Width = 90;
            // 
            // UNCOMP
            // 
            this.UNCOMP.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.UNCOMP.HeaderText = "UN";
            this.UNCOMP.MinimumWidth = 6;
            this.UNCOMP.Name = "UNCOMP";
            this.UNCOMP.ReadOnly = true;
            this.UNCOMP.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.UNCOMP.Width = 56;
            // 
            // CANTSUP
            // 
            this.CANTSUP.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.CANTSUP.HeaderText = "Super";
            this.CANTSUP.MinimumWidth = 6;
            this.CANTSUP.Name = "CANTSUP";
            this.CANTSUP.ReadOnly = true;
            this.CANTSUP.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.CANTSUP.Width = 72;
            // 
            // UNVENT
            // 
            this.UNVENT.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.UNVENT.HeaderText = "UN";
            this.UNVENT.MinimumWidth = 6;
            this.UNVENT.Name = "UNVENT";
            this.UNVENT.ReadOnly = true;
            this.UNVENT.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.UNVENT.Width = 56;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(507, 24);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 16);
            this.label1.TabIndex = 22;
            this.label1.Text = "UNIDAD";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label8.Location = new System.Drawing.Point(402, 24);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(44, 16);
            this.label8.TabIndex = 21;
            this.label8.Text = "CANT";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label9.Location = new System.Drawing.Point(109, 24);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(136, 16);
            this.label9.TabIndex = 20;
            this.label9.Text = "NOMBRE ARTÍCULO";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label10.Location = new System.Drawing.Point(11, 24);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(50, 16);
            this.label10.TabIndex = 19;
            this.label10.Text = "CLAVE";
            // 
            // tbCantidad
            // 
            this.tbCantidad.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbCantidad.Location = new System.Drawing.Point(404, 44);
            this.tbCantidad.Margin = new System.Windows.Forms.Padding(4);
            this.tbCantidad.MaxLength = 10;
            this.tbCantidad.Name = "tbCantidad";
            this.tbCantidad.Size = new System.Drawing.Size(77, 22);
            this.tbCantidad.TabIndex = 6;
            // 
            // tbNombreArticulo
            // 
            this.tbNombreArticulo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbNombreArticulo.Location = new System.Drawing.Point(110, 44);
            this.tbNombreArticulo.Margin = new System.Windows.Forms.Padding(4);
            this.tbNombreArticulo.MaxLength = 100;
            this.tbNombreArticulo.Name = "tbNombreArticulo";
            this.tbNombreArticulo.ReadOnly = true;
            this.tbNombreArticulo.Size = new System.Drawing.Size(283, 22);
            this.tbNombreArticulo.TabIndex = 16;
            // 
            // tbClaveArticulo
            // 
            this.tbClaveArticulo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbClaveArticulo.Location = new System.Drawing.Point(14, 44);
            this.tbClaveArticulo.Margin = new System.Windows.Forms.Padding(4);
            this.tbClaveArticulo.MaxLength = 10;
            this.tbClaveArticulo.Name = "tbClaveArticulo";
            this.tbClaveArticulo.Size = new System.Drawing.Size(84, 22);
            this.tbClaveArticulo.TabIndex = 5;
            this.tbClaveArticulo.Leave += new System.EventHandler(this.tbClaveArticulo_TextChanged);
            // 
            // btnLimpiarDetalle
            // 
            this.btnLimpiarDetalle.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnLimpiarDetalle.BackgroundImage = global::WindowsForms.Properties.Resources.iconoLimpiar;
            this.btnLimpiarDetalle.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLimpiarDetalle.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnLimpiarDetalle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiarDetalle.Location = new System.Drawing.Point(672, 38);
            this.btnLimpiarDetalle.Margin = new System.Windows.Forms.Padding(4);
            this.btnLimpiarDetalle.Name = "btnLimpiarDetalle";
            this.btnLimpiarDetalle.Size = new System.Drawing.Size(35, 31);
            this.btnLimpiarDetalle.TabIndex = 25;
            this.btnLimpiarDetalle.UseVisualStyleBackColor = false;
            this.btnLimpiarDetalle.Click += new System.EventHandler(this.btnLimpiarDetalle_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnEliminar.BackgroundImage = global::WindowsForms.Properties.Resources.iconoEliminar;
            this.btnEliminar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnEliminar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.Location = new System.Drawing.Point(626, 38);
            this.btnEliminar.Margin = new System.Windows.Forms.Padding(4);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(35, 31);
            this.btnEliminar.TabIndex = 24;
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnAgregar
            // 
            this.btnAgregar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnAgregar.BackgroundImage = global::WindowsForms.Properties.Resources.iconoAgregar;
            this.btnAgregar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAgregar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnAgregar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregar.Location = new System.Drawing.Point(583, 38);
            this.btnAgregar.Margin = new System.Windows.Forms.Padding(4);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(35, 31);
            this.btnAgregar.TabIndex = 7;
            this.btnAgregar.UseVisualStyleBackColor = false;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label20);
            this.groupBox2.Controls.Add(this.tbTotalAConvertir);
            this.groupBox2.Controls.Add(this.label14);
            this.groupBox2.Controls.Add(this.tbTotalConvertida);
            this.groupBox2.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.groupBox2.Location = new System.Drawing.Point(587, 76);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox2.Size = new System.Drawing.Size(180, 219);
            this.groupBox2.TabIndex = 26;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Totales";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label20.Location = new System.Drawing.Point(32, 88);
            this.label20.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(99, 16);
            this.label20.TabIndex = 12;
            this.label20.Text = "A CONVERTIR";
            // 
            // tbTotalAConvertir
            // 
            this.tbTotalAConvertir.Enabled = false;
            this.tbTotalAConvertir.Location = new System.Drawing.Point(14, 108);
            this.tbTotalAConvertir.Margin = new System.Windows.Forms.Padding(4);
            this.tbTotalAConvertir.Name = "tbTotalAConvertir";
            this.tbTotalAConvertir.ReadOnly = true;
            this.tbTotalAConvertir.Size = new System.Drawing.Size(147, 23);
            this.tbTotalAConvertir.TabIndex = 1;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label14.Location = new System.Drawing.Point(17, 26);
            this.label14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(144, 16);
            this.label14.TabIndex = 6;
            this.label14.Text = "TOTAL CONVERTIDA";
            // 
            // tbTotalConvertida
            // 
            this.tbTotalConvertida.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbTotalConvertida.Enabled = false;
            this.tbTotalConvertida.Location = new System.Drawing.Point(12, 46);
            this.tbTotalConvertida.Margin = new System.Windows.Forms.Padding(4);
            this.tbTotalConvertida.Name = "tbTotalConvertida";
            this.tbTotalConvertida.ReadOnly = true;
            this.tbTotalConvertida.Size = new System.Drawing.Size(147, 23);
            this.tbTotalConvertida.TabIndex = 0;
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnGuardar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnGuardar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardar.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnGuardar.Location = new System.Drawing.Point(334, 697);
            this.btnGuardar.Margin = new System.Windows.Forms.Padding(4);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(138, 31);
            this.btnGuardar.TabIndex = 27;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.txtObservaciones);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtClaveConvertir);
            this.groupBox1.Controls.Add(this.txtDescripción);
            this.groupBox1.Controls.Add(this.txtRelacion);
            this.groupBox1.Controls.Add(this.cbAlmacen);
            this.groupBox1.Controls.Add(this.lblExistencia);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.txtCantidadConvert);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.groupBox1.Location = new System.Drawing.Point(13, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(787, 304);
            this.groupBox1.TabIndex = 28;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Clave Origen";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.button1.BackgroundImage = global::WindowsForms.Properties.Resources.iconoLimpiar;
            this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Location = new System.Drawing.Point(672, 240);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(35, 31);
            this.button1.TabIndex = 26;
            this.button1.UseVisualStyleBackColor = false;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label11.Location = new System.Drawing.Point(6, 163);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(99, 16);
            this.label11.TabIndex = 13;
            this.label11.Text = "Observaciones";
            // 
            // txtObservaciones
            // 
            this.txtObservaciones.CausesValidation = false;
            this.txtObservaciones.Location = new System.Drawing.Point(9, 182);
            this.txtObservaciones.MaxLength = 500;
            this.txtObservaciones.Multiline = true;
            this.txtObservaciones.Name = "txtObservaciones";
            this.txtObservaciones.Size = new System.Drawing.Size(564, 89);
            this.txtObservaciones.TabIndex = 4;
            // 
            // txtUnidadMedida
            // 
            this.txtUnidadMedida.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtUnidadMedida.Location = new System.Drawing.Point(489, 47);
            this.txtUnidadMedida.Margin = new System.Windows.Forms.Padding(4);
            this.txtUnidadMedida.MaxLength = 10;
            this.txtUnidadMedida.Name = "txtUnidadMedida";
            this.txtUnidadMedida.ReadOnly = true;
            this.txtUnidadMedida.Size = new System.Drawing.Size(84, 22);
            this.txtUnidadMedida.TabIndex = 29;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.groupBox2);
            this.groupBox3.Controls.Add(this.txtUnidadMedida);
            this.groupBox3.Controls.Add(this.dgArticulos);
            this.groupBox3.Controls.Add(this.tbClaveArticulo);
            this.groupBox3.Controls.Add(this.tbNombreArticulo);
            this.groupBox3.Controls.Add(this.tbCantidad);
            this.groupBox3.Controls.Add(this.btnLimpiarDetalle);
            this.groupBox3.Controls.Add(this.label10);
            this.groupBox3.Controls.Add(this.btnEliminar);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Controls.Add(this.btnAgregar);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.label1);
            this.groupBox3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.groupBox3.Location = new System.Drawing.Point(13, 348);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(787, 320);
            this.groupBox3.TabIndex = 30;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Claves Destino";
            // 
            // WFCambioClave
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(814, 759);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnGuardar);
            this.Name = "WFCambioClave";
            this.Text = "WFCambioClave";
            this.Load += new System.EventHandler(this.WFCambioClave_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgArticulos)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox txtClaveConvertir;
        private System.Windows.Forms.TextBox txtDescripción;
        private System.Windows.Forms.TextBox txtRelacion;
        private System.Windows.Forms.ComboBox cbAlmacen;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtCantidadConvert;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DataGridView dgArticulos;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblExistencia;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox tbCantidad;
        private System.Windows.Forms.TextBox tbNombreArticulo;
        private System.Windows.Forms.TextBox tbClaveArticulo;
        private System.Windows.Forms.Button btnLimpiarDetalle;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TextBox tbTotalAConvertir;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox tbTotalConvertida;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtUnidadMedida;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtObservaciones;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.DataGridViewTextBoxColumn CLAVE;
        private System.Windows.Forms.DataGridViewTextBoxColumn DESC;
        private System.Windows.Forms.DataGridViewTextBoxColumn CANTMAY;
        private System.Windows.Forms.DataGridViewTextBoxColumn UNCOMP;
        private System.Windows.Forms.DataGridViewTextBoxColumn CANTSUP;
        private System.Windows.Forms.DataGridViewTextBoxColumn UNVENT;
    }
}