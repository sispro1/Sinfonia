using System.Windows.Forms;
namespace WindowsForms.Articulo
{
    partial class WFArticuloOferta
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tbPorcentajeUtilidad = new System.Windows.Forms.TextBox();
            this.tbCantidadMin = new System.Windows.Forms.TextBox();
            this.tbPrecioVenta = new System.Windows.Forms.TextBox();
            this.tbMargenUtilidad = new System.Windows.Forms.TextBox();
            this.tbPrioridad = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.labelUtilidad = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnQuitar = new System.Windows.Forms.Button();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.dgvOfertas = new System.Windows.Forms.DataGridView();
            this.proveedorErrores = new System.Windows.Forms.ErrorProvider(this.components);
            this.tbFechaInicio = new System.Windows.Forms.DateTimePicker();
            this.tbFechaFin = new System.Windows.Forms.DateTimePicker();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.tbHoraInicio = new System.Windows.Forms.DateTimePicker();
            this.tbHoraFin = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.tbCantidadMax = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.cmbTipoOferta = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.btnAgregarBanda = new System.Windows.Forms.Button();
            this.btnAgregarVol = new System.Windows.Forms.Button();
            this.chkCantidadUnidadCompra = new System.Windows.Forms.CheckBox();
            this.lblRelacion = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOfertas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.proveedorErrores)).BeginInit();
            this.SuspendLayout();
            // 
            // tbPorcentajeUtilidad
            // 
            this.tbPorcentajeUtilidad.Location = new System.Drawing.Point(885, 59);
            this.tbPorcentajeUtilidad.Margin = new System.Windows.Forms.Padding(4);
            this.tbPorcentajeUtilidad.Name = "tbPorcentajeUtilidad";
            this.tbPorcentajeUtilidad.Size = new System.Drawing.Size(93, 22);
            this.tbPorcentajeUtilidad.TabIndex = 26;
            this.tbPorcentajeUtilidad.TextChanged += new System.EventHandler(this.validarCampo);
            this.tbPorcentajeUtilidad.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbPorcentajeUtilidad_KeyPress1);
            this.tbPorcentajeUtilidad.Leave += new System.EventHandler(this.validarCampo);
            // 
            // tbCantidadMin
            // 
            this.tbCantidadMin.Location = new System.Drawing.Point(499, 59);
            this.tbCantidadMin.Margin = new System.Windows.Forms.Padding(4);
            this.tbCantidadMin.Name = "tbCantidadMin";
            this.tbCantidadMin.Size = new System.Drawing.Size(155, 22);
            this.tbCantidadMin.TabIndex = 24;
            this.tbCantidadMin.TextChanged += new System.EventHandler(this.validarCampo);
            this.tbCantidadMin.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbCantidadCambioPrecio_KeyPress);
            this.tbCantidadMin.Leave += new System.EventHandler(this.validarCampo);
            // 
            // tbPrecioVenta
            // 
            this.tbPrecioVenta.Location = new System.Drawing.Point(149, 59);
            this.tbPrecioVenta.Margin = new System.Windows.Forms.Padding(4);
            this.tbPrecioVenta.Name = "tbPrecioVenta";
            this.tbPrecioVenta.Size = new System.Drawing.Size(129, 22);
            this.tbPrecioVenta.TabIndex = 23;
            this.tbPrecioVenta.TextChanged += new System.EventHandler(this.validarCampo);
            this.tbPrecioVenta.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbPrecioVenta_KeyPress);
            this.tbPrecioVenta.Leave += new System.EventHandler(this.validarCampo);
            // 
            // tbMargenUtilidad
            // 
            this.tbMargenUtilidad.Enabled = false;
            this.tbMargenUtilidad.Location = new System.Drawing.Point(316, 59);
            this.tbMargenUtilidad.Margin = new System.Windows.Forms.Padding(4);
            this.tbMargenUtilidad.Name = "tbMargenUtilidad";
            this.tbMargenUtilidad.Size = new System.Drawing.Size(123, 22);
            this.tbMargenUtilidad.TabIndex = 22;
            this.tbMargenUtilidad.TextChanged += new System.EventHandler(this.validarCampo);
            this.tbMargenUtilidad.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbMargenUtilidad_KeyPress);
            this.tbMargenUtilidad.Leave += new System.EventHandler(this.validarCampo);
            // 
            // tbPrioridad
            // 
            this.tbPrioridad.Location = new System.Drawing.Point(29, 59);
            this.tbPrioridad.Margin = new System.Windows.Forms.Padding(4);
            this.tbPrioridad.Name = "tbPrioridad";
            this.tbPrioridad.Size = new System.Drawing.Size(57, 22);
            this.tbPrioridad.TabIndex = 21;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label7.Location = new System.Drawing.Point(312, 100);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(70, 17);
            this.label7.TabIndex = 20;
            this.label7.Text = "Fecha Fin";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label6.Location = new System.Drawing.Point(25, 100);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(87, 17);
            this.label6.TabIndex = 19;
            this.label6.Text = "Fecha Inicio ";
            // 
            // labelUtilidad
            // 
            this.labelUtilidad.AutoSize = true;
            this.labelUtilidad.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.labelUtilidad.Location = new System.Drawing.Point(889, 39);
            this.labelUtilidad.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelUtilidad.Name = "labelUtilidad";
            this.labelUtilidad.Size = new System.Drawing.Size(55, 17);
            this.labelUtilidad.TabIndex = 18;
            this.labelUtilidad.Text = "Utilidad";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label4.Location = new System.Drawing.Point(503, 39);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(112, 17);
            this.label4.TabIndex = 17;
            this.label4.Text = "Cantidad Mínima";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label3.Location = new System.Drawing.Point(145, 39);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 17);
            this.label3.TabIndex = 16;
            this.label3.Text = "Precio Venta";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label2.Location = new System.Drawing.Point(316, 39);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(123, 17);
            this.label2.TabIndex = 15;
            this.label2.Text = "% Margen Utilidad";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(25, 39);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 17);
            this.label1.TabIndex = 14;
            this.label1.Text = "Prioridad";
            // 
            // btnQuitar
            // 
            this.btnQuitar.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnQuitar.BackgroundImage = global::WindowsForms.Properties.Resources.iconoEliminar;
            this.btnQuitar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnQuitar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnQuitar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuitar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnQuitar.Location = new System.Drawing.Point(904, 113);
            this.btnQuitar.Margin = new System.Windows.Forms.Padding(4);
            this.btnQuitar.Name = "btnQuitar";
            this.btnQuitar.Size = new System.Drawing.Size(35, 31);
            this.btnQuitar.TabIndex = 32;
            this.btnQuitar.UseVisualStyleBackColor = false;
            this.btnQuitar.Click += new System.EventHandler(this.btnQuitar_Click);
            // 
            // btnAgregar
            // 
            this.btnAgregar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnAgregar.BackgroundImage = global::WindowsForms.Properties.Resources.iconoAgregar;
            this.btnAgregar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAgregar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnAgregar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnAgregar.Location = new System.Drawing.Point(863, 113);
            this.btnAgregar.Margin = new System.Windows.Forms.Padding(4);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(35, 31);
            this.btnAgregar.TabIndex = 31;
            this.btnAgregar.UseVisualStyleBackColor = false;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // dgvOfertas
            // 
            this.dgvOfertas.AllowUserToAddRows = false;
            this.dgvOfertas.AllowUserToDeleteRows = false;
            this.dgvOfertas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvOfertas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvOfertas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.HotTrack;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvOfertas.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvOfertas.EnableHeadersVisualStyles = false;
            this.dgvOfertas.Location = new System.Drawing.Point(29, 160);
            this.dgvOfertas.Margin = new System.Windows.Forms.Padding(4);
            this.dgvOfertas.Name = "dgvOfertas";
            this.dgvOfertas.ReadOnly = true;
            this.dgvOfertas.Size = new System.Drawing.Size(951, 305);
            this.dgvOfertas.TabIndex = 35;
            this.dgvOfertas.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOfertas_CellDoubleClick);
            this.dgvOfertas.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.dgvOfertas_RowPostPaint);
            // 
            // proveedorErrores
            // 
            this.proveedorErrores.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.proveedorErrores.ContainerControl = this;
            // 
            // tbFechaInicio
            // 
            this.tbFechaInicio.CustomFormat = "dd/MM/yyyy";
            this.tbFechaInicio.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.tbFechaInicio.Location = new System.Drawing.Point(29, 119);
            this.tbFechaInicio.Margin = new System.Windows.Forms.Padding(4);
            this.tbFechaInicio.Name = "tbFechaInicio";
            this.tbFechaInicio.Size = new System.Drawing.Size(131, 22);
            this.tbFechaInicio.TabIndex = 27;
            this.tbFechaInicio.LostFocus += new System.EventHandler(this.tbFechaInicio_ValueChanged);
            // 
            // tbFechaFin
            // 
            this.tbFechaFin.CustomFormat = "dd/MM/yyyy";
            this.tbFechaFin.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.tbFechaFin.Location = new System.Drawing.Point(316, 119);
            this.tbFechaFin.Margin = new System.Windows.Forms.Padding(4);
            this.tbFechaFin.Name = "tbFechaFin";
            this.tbFechaFin.Size = new System.Drawing.Size(135, 22);
            this.tbFechaFin.TabIndex = 29;
            this.tbFechaFin.LostFocus += new System.EventHandler(this.tbFechaFin_ValueChanged);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnLimpiar.BackgroundImage = global::WindowsForms.Properties.Resources.iconoLimpiar;
            this.btnLimpiar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLimpiar.FlatAppearance.BorderColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnLimpiar.Location = new System.Drawing.Point(945, 113);
            this.btnLimpiar.Margin = new System.Windows.Forms.Padding(4);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(35, 31);
            this.btnLimpiar.TabIndex = 33;
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // tbHoraInicio
            // 
            this.tbHoraInicio.CustomFormat = "HH:mm";
            this.tbHoraInicio.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.tbHoraInicio.Location = new System.Drawing.Point(169, 119);
            this.tbHoraInicio.Margin = new System.Windows.Forms.Padding(4);
            this.tbHoraInicio.Name = "tbHoraInicio";
            this.tbHoraInicio.ShowUpDown = true;
            this.tbHoraInicio.Size = new System.Drawing.Size(93, 22);
            this.tbHoraInicio.TabIndex = 28;
            this.tbHoraInicio.LostFocus += new System.EventHandler(this.tbHoraInicio_ValueChanged);
            // 
            // tbHoraFin
            // 
            this.tbHoraFin.CustomFormat = "HH:mm";
            this.tbHoraFin.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.tbHoraFin.Location = new System.Drawing.Point(464, 119);
            this.tbHoraFin.Margin = new System.Windows.Forms.Padding(4);
            this.tbHoraFin.Name = "tbHoraFin";
            this.tbHoraFin.ShowUpDown = true;
            this.tbHoraFin.Size = new System.Drawing.Size(92, 22);
            this.tbHoraFin.TabIndex = 30;
            this.tbHoraFin.LostFocus += new System.EventHandler(this.tbHoraFin_ValueChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label5.Location = new System.Drawing.Point(165, 100);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(75, 17);
            this.label5.TabIndex = 37;
            this.label5.Text = "Hora Inicio";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label8.Location = new System.Drawing.Point(460, 100);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(62, 17);
            this.label8.TabIndex = 38;
            this.label8.Text = "Hora Fin";
            // 
            // tbCantidadMax
            // 
            this.tbCantidadMax.Location = new System.Drawing.Point(691, 59);
            this.tbCantidadMax.Margin = new System.Windows.Forms.Padding(4);
            this.tbCantidadMax.Name = "tbCantidadMax";
            this.tbCantidadMax.Size = new System.Drawing.Size(155, 22);
            this.tbCantidadMax.TabIndex = 25;
            this.tbCantidadMax.TextChanged += new System.EventHandler(this.validarCampo);
            this.tbCantidadMax.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbCantidadMax_KeyPress);
            this.tbCantidadMax.Leave += new System.EventHandler(this.validarCampo);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label9.Location = new System.Drawing.Point(695, 39);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(115, 17);
            this.label9.TabIndex = 40;
            this.label9.Text = "Cantidad Máxima";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label10.Location = new System.Drawing.Point(878, 479);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(100, 16);
            this.label10.TabIndex = 42;
            this.label10.Text = "Oferta Inválida";
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(85)))), ((int)(((byte)(61)))));
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox1.Enabled = false;
            this.textBox1.Location = new System.Drawing.Point(837, 479);
            this.textBox1.Margin = new System.Windows.Forms.Padding(4);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(35, 15);
            this.textBox1.TabIndex = 41;
            // 
            // cmbTipoOferta
            // 
            this.cmbTipoOferta.FormattingEnabled = true;
            this.cmbTipoOferta.Location = new System.Drawing.Point(628, 118);
            this.cmbTipoOferta.Margin = new System.Windows.Forms.Padding(4);
            this.cmbTipoOferta.Name = "cmbTipoOferta";
            this.cmbTipoOferta.Size = new System.Drawing.Size(155, 24);
            this.cmbTipoOferta.TabIndex = 31;
            this.cmbTipoOferta.SelectedIndexChanged += new System.EventHandler(this.cmbTipoOferta_SelectedIndexChanged);
            this.cmbTipoOferta.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cb_KeyPress);
            this.cmbTipoOferta.Leave += new System.EventHandler(this.controlLeave);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label11.Location = new System.Drawing.Point(624, 100);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(80, 17);
            this.label11.TabIndex = 44;
            this.label11.Text = "Oferta Tipo";
            // 
            // btnAgregarBanda
            // 
            this.btnAgregarBanda.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregarBanda.Location = new System.Drawing.Point(625, 517);
            this.btnAgregarBanda.Margin = new System.Windows.Forms.Padding(4);
            this.btnAgregarBanda.Name = "btnAgregarBanda";
            this.btnAgregarBanda.Size = new System.Drawing.Size(173, 28);
            this.btnAgregarBanda.TabIndex = 45;
            this.btnAgregarBanda.Text = "Agregar Banda";
            this.btnAgregarBanda.UseVisualStyleBackColor = true;
            this.btnAgregarBanda.Click += new System.EventHandler(this.btnAgregarBanda_Click);
            // 
            // btnAgregarVol
            // 
            this.btnAgregarVol.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregarVol.Location = new System.Drawing.Point(807, 517);
            this.btnAgregarVol.Margin = new System.Windows.Forms.Padding(4);
            this.btnAgregarVol.Name = "btnAgregarVol";
            this.btnAgregarVol.Size = new System.Drawing.Size(173, 28);
            this.btnAgregarVol.TabIndex = 46;
            this.btnAgregarVol.Text = "Agregar Volante";
            this.btnAgregarVol.UseVisualStyleBackColor = true;
            this.btnAgregarVol.Click += new System.EventHandler(this.btnAgregarVol_Click);
            // 
            // chkCantidadUnidadCompra
            // 
            this.chkCantidadUnidadCompra.AutoSize = true;
            this.chkCantidadUnidadCompra.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkCantidadUnidadCompra.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.chkCantidadUnidadCompra.Location = new System.Drawing.Point(368, 522);
            this.chkCantidadUnidadCompra.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.chkCantidadUnidadCompra.Name = "chkCantidadUnidadCompra";
            this.chkCantidadUnidadCompra.Size = new System.Drawing.Size(232, 20);
            this.chkCantidadUnidadCompra.TabIndex = 47;
            this.chkCantidadUnidadCompra.Text = "Cantidades a unidad de compra";
            this.chkCantidadUnidadCompra.UseVisualStyleBackColor = true;
            this.chkCantidadUnidadCompra.CheckedChanged += new System.EventHandler(this.chkCantidadesUnidadCompraChanged);
            // 
            // lblRelacion
            // 
            this.lblRelacion.AutoSize = true;
            this.lblRelacion.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRelacion.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblRelacion.Location = new System.Drawing.Point(25, 479);
            this.lblRelacion.Name = "lblRelacion";
            this.lblRelacion.Size = new System.Drawing.Size(54, 16);
            this.lblRelacion.TabIndex = 48;
            this.lblRelacion.Text = "label12";
            // 
            // WFArticuloOferta
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1268, 559);
            this.Controls.Add(this.lblRelacion);
            this.Controls.Add(this.chkCantidadUnidadCompra);
            this.Controls.Add(this.btnAgregarVol);
            this.Controls.Add(this.btnAgregarBanda);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.cmbTipoOferta);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.tbCantidadMax);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.tbHoraFin);
            this.Controls.Add(this.tbHoraInicio);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.tbFechaFin);
            this.Controls.Add(this.tbFechaInicio);
            this.Controls.Add(this.dgvOfertas);
            this.Controls.Add(this.btnQuitar);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.tbPorcentajeUtilidad);
            this.Controls.Add(this.tbCantidadMin);
            this.Controls.Add(this.tbPrecioVenta);
            this.Controls.Add(this.tbMargenUtilidad);
            this.Controls.Add(this.tbPrioridad);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.labelUtilidad);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "WFArticuloOferta";
            this.Text = "WFArticuloOferta";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.WFArticuloOferta_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOfertas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.proveedorErrores)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void tbUtilidad_KeyPres1s(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            throw new System.NotImplementedException();
        }


        #endregion

        private System.Windows.Forms.TextBox tbPorcentajeUtilidad;
        private System.Windows.Forms.TextBox tbCantidadMin;
        private System.Windows.Forms.TextBox tbPrecioVenta;
        private System.Windows.Forms.TextBox tbMargenUtilidad;
        private System.Windows.Forms.TextBox tbPrioridad;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label labelUtilidad;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnQuitar;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.DataGridView dgvOfertas;
        private System.Windows.Forms.ErrorProvider proveedorErrores;
        private System.Windows.Forms.DateTimePicker tbFechaInicio;
        private DateTimePicker tbFechaFin;
        private Button btnLimpiar;
        private DateTimePicker tbHoraInicio;
        private DateTimePicker tbHoraFin;
        private Label label8;
        private Label label5;
        private Label label9;
        private TextBox tbCantidadMax;
        private Label label10;
        private TextBox textBox1;
        private Label label11;
        private ComboBox cmbTipoOferta;
        private Button btnAgregarVol;
        private Button btnAgregarBanda;
        private CheckBox chkCantidadUnidadCompra;
        private Label lblRelacion;
    }
}