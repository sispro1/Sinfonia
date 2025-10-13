namespace WindowsForms.Articulo
{
    partial class WFArticuloExistencia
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
            this.chkPreciosCompra = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label25 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.tbTotalSalida = new System.Windows.Forms.TextBox();
            this.label24 = new System.Windows.Forms.Label();
            this.tbValorExistencia = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.tbUbicacion = new System.Windows.Forms.TextBox();
            this.tbStockMaximo = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.tbExisteciaActual = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.tbExistenciaApartado = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.tbTotalEntrada = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.tbStockMinimo = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.tbExistenciaVen = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.tbExistenciaIni = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.grpAlmacenes = new System.Windows.Forms.GroupBox();
            this.label18 = new System.Windows.Forms.Label();
            this.tbUltimaCompra = new System.Windows.Forms.TextBox();
            this.tbUltimaCompraHora = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.tbUltimaVenta = new System.Windows.Forms.TextBox();
            this.tbUltimaVentaHora = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.tbCostoPromedio = new System.Windows.Forms.TextBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.proveedorErrores = new System.Windows.Forms.ErrorProvider(this.components);
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.proveedorErrores)).BeginInit();
            this.SuspendLayout();
            // 
            // chkPreciosCompra
            // 
            this.chkPreciosCompra.AutoSize = true;
            this.chkPreciosCompra.Location = new System.Drawing.Point(20, 20);
            this.chkPreciosCompra.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chkPreciosCompra.Name = "chkPreciosCompra";
            this.chkPreciosCompra.Size = new System.Drawing.Size(18, 17);
            this.chkPreciosCompra.TabIndex = 0;
            this.chkPreciosCompra.UseVisualStyleBackColor = true;
            this.chkPreciosCompra.CheckedChanged += new System.EventHandler(this.chkPreciosCompra_CheckedChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(48, 21);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(236, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Precios y Costos a Unidad de Compra";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label25);
            this.groupBox1.Controls.Add(this.label17);
            this.groupBox1.Controls.Add(this.tbTotalSalida);
            this.groupBox1.Controls.Add(this.label24);
            this.groupBox1.Controls.Add(this.tbValorExistencia);
            this.groupBox1.Controls.Add(this.label16);
            this.groupBox1.Controls.Add(this.label15);
            this.groupBox1.Controls.Add(this.label22);
            this.groupBox1.Controls.Add(this.tbUbicacion);
            this.groupBox1.Controls.Add(this.tbStockMaximo);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.tbExisteciaActual);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.tbExistenciaApartado);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.tbTotalEntrada);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.tbStockMinimo);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.tbExistenciaVen);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.tbExistenciaIni);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.grpAlmacenes);
            this.groupBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.groupBox1.Location = new System.Drawing.Point(20, 57);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Size = new System.Drawing.Size(664, 338);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Existencias";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label25.Location = new System.Drawing.Point(396, 122);
            this.label25.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(28, 16);
            this.label25.TabIndex = 25;
            this.label25.Text = "pzs";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label17.Location = new System.Drawing.Point(620, 229);
            this.label17.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(28, 16);
            this.label17.TabIndex = 24;
            this.label17.Text = "pzs";
            // 
            // tbTotalSalida
            // 
            this.tbTotalSalida.Location = new System.Drawing.Point(435, 226);
            this.tbTotalSalida.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tbTotalSalida.Name = "tbTotalSalida";
            this.tbTotalSalida.Size = new System.Drawing.Size(159, 22);
            this.tbTotalSalida.TabIndex = 23;
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label24.Location = new System.Drawing.Point(435, 262);
            this.label24.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(103, 16);
            this.label24.TabIndex = 15;
            this.label24.Text = "Valor Existencia";
            // 
            // tbValorExistencia
            // 
            this.tbValorExistencia.Location = new System.Drawing.Point(435, 281);
            this.tbValorExistencia.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tbValorExistencia.Name = "tbValorExistencia";
            this.tbValorExistencia.Size = new System.Drawing.Size(159, 22);
            this.tbValorExistencia.TabIndex = 16;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label16.Location = new System.Drawing.Point(435, 208);
            this.label16.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(87, 16);
            this.label16.TabIndex = 22;
            this.label16.Text = "Total Salidas";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label15.Location = new System.Drawing.Point(620, 176);
            this.label15.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(28, 16);
            this.label15.TabIndex = 21;
            this.label15.Text = "pzs";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label22.Location = new System.Drawing.Point(207, 262);
            this.label22.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(68, 16);
            this.label22.TabIndex = 11;
            this.label22.Text = "Ubicación";
            // 
            // tbUbicacion
            // 
            this.tbUbicacion.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbUbicacion.Location = new System.Drawing.Point(211, 281);
            this.tbUbicacion.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tbUbicacion.MaxLength = 10;
            this.tbUbicacion.Name = "tbUbicacion";
            this.tbUbicacion.Size = new System.Drawing.Size(157, 22);
            this.tbUbicacion.TabIndex = 12;
            this.tbUbicacion.TextChanged += new System.EventHandler(this.validarCampo);
            this.tbUbicacion.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbUbicacion_KeyPress);
            this.tbUbicacion.Leave += new System.EventHandler(this.validarCampo);
            // 
            // tbStockMaximo
            // 
            this.tbStockMaximo.Location = new System.Drawing.Point(435, 172);
            this.tbStockMaximo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tbStockMaximo.Name = "tbStockMaximo";
            this.tbStockMaximo.Size = new System.Drawing.Size(159, 22);
            this.tbStockMaximo.TabIndex = 20;
            this.tbStockMaximo.TextChanged += new System.EventHandler(this.validarCampo);
            this.tbStockMaximo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbStockMaximo_KeyPress);
            this.tbStockMaximo.Leave += new System.EventHandler(this.validarCampo);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label14.Location = new System.Drawing.Point(435, 154);
            this.label14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(91, 16);
            this.label14.TabIndex = 19;
            this.label14.Text = "Stock Máximo";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label13.Location = new System.Drawing.Point(620, 121);
            this.label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(28, 16);
            this.label13.TabIndex = 18;
            this.label13.Text = "pzs";
            // 
            // tbExisteciaActual
            // 
            this.tbExisteciaActual.Location = new System.Drawing.Point(435, 118);
            this.tbExisteciaActual.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tbExisteciaActual.Name = "tbExisteciaActual";
            this.tbExisteciaActual.Size = new System.Drawing.Size(159, 22);
            this.tbExisteciaActual.TabIndex = 17;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label12.Location = new System.Drawing.Point(431, 100);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(108, 16);
            this.label12.TabIndex = 16;
            this.label12.Text = "Existencia Actual";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label11.Location = new System.Drawing.Point(620, 68);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(28, 16);
            this.label11.TabIndex = 15;
            this.label11.Text = "pzs";
            // 
            // tbExistenciaApartado
            // 
            this.tbExistenciaApartado.Location = new System.Drawing.Point(435, 64);
            this.tbExistenciaApartado.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tbExistenciaApartado.Name = "tbExistenciaApartado";
            this.tbExistenciaApartado.Size = new System.Drawing.Size(159, 22);
            this.tbExistenciaApartado.TabIndex = 14;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label10.Location = new System.Drawing.Point(431, 46);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(145, 16);
            this.label10.TabIndex = 13;
            this.label10.Text = "Existencia en Apartado";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label9.Location = new System.Drawing.Point(396, 231);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(28, 16);
            this.label9.TabIndex = 12;
            this.label9.Text = "pzs";
            // 
            // tbTotalEntrada
            // 
            this.tbTotalEntrada.Location = new System.Drawing.Point(211, 226);
            this.tbTotalEntrada.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tbTotalEntrada.Name = "tbTotalEntrada";
            this.tbTotalEntrada.Size = new System.Drawing.Size(157, 22);
            this.tbTotalEntrada.TabIndex = 11;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label8.Location = new System.Drawing.Point(207, 208);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(95, 16);
            this.label8.TabIndex = 10;
            this.label8.Text = "Total Entradas";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label7.Location = new System.Drawing.Point(396, 176);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(28, 16);
            this.label7.TabIndex = 9;
            this.label7.Text = "pzs";
            // 
            // tbStockMinimo
            // 
            this.tbStockMinimo.Location = new System.Drawing.Point(211, 172);
            this.tbStockMinimo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tbStockMinimo.Name = "tbStockMinimo";
            this.tbStockMinimo.Size = new System.Drawing.Size(157, 22);
            this.tbStockMinimo.TabIndex = 8;
            this.tbStockMinimo.TextChanged += new System.EventHandler(this.validarCampo);
            this.tbStockMinimo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbStockMinimo_KeyPress);
            this.tbStockMinimo.Leave += new System.EventHandler(this.validarCampo);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label6.Location = new System.Drawing.Point(207, 153);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(87, 16);
            this.label6.TabIndex = 7;
            this.label6.Text = "Stock Mínimo";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(431, 128);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(0, 16);
            this.label5.TabIndex = 6;
            // 
            // tbExistenciaVen
            // 
            this.tbExistenciaVen.Location = new System.Drawing.Point(211, 118);
            this.tbExistenciaVen.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tbExistenciaVen.Name = "tbExistenciaVen";
            this.tbExistenciaVen.Size = new System.Drawing.Size(157, 22);
            this.tbExistenciaVen.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label4.Location = new System.Drawing.Point(207, 98);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(124, 16);
            this.label4.TabIndex = 4;
            this.label4.Text = "Existencia en Venta";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label3.Location = new System.Drawing.Point(396, 68);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(28, 16);
            this.label3.TabIndex = 3;
            this.label3.Text = "pzs";
            // 
            // tbExistenciaIni
            // 
            this.tbExistenciaIni.Location = new System.Drawing.Point(211, 64);
            this.tbExistenciaIni.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tbExistenciaIni.Name = "tbExistenciaIni";
            this.tbExistenciaIni.Size = new System.Drawing.Size(157, 22);
            this.tbExistenciaIni.TabIndex = 2;
            this.tbExistenciaIni.TextChanged += new System.EventHandler(this.validarCampo);
            this.tbExistenciaIni.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbExistenciaIni_KeyPress);
            this.tbExistenciaIni.Leave += new System.EventHandler(this.validarCampo);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label2.Location = new System.Drawing.Point(207, 44);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(98, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Existecia Inicial";
            // 
            // grpAlmacenes
            // 
            this.grpAlmacenes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.grpAlmacenes.Location = new System.Drawing.Point(20, 48);
            this.grpAlmacenes.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpAlmacenes.Name = "grpAlmacenes";
            this.grpAlmacenes.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpAlmacenes.Size = new System.Drawing.Size(179, 257);
            this.grpAlmacenes.TabIndex = 0;
            this.grpAlmacenes.TabStop = false;
            this.grpAlmacenes.Text = "Almacenes";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label18.Location = new System.Drawing.Point(711, 97);
            this.label18.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(137, 16);
            this.label18.TabIndex = 3;
            this.label18.Text = "Fecha Última Compra";
            // 
            // tbUltimaCompra
            // 
            this.tbUltimaCompra.Location = new System.Drawing.Point(715, 117);
            this.tbUltimaCompra.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tbUltimaCompra.Name = "tbUltimaCompra";
            this.tbUltimaCompra.Size = new System.Drawing.Size(152, 22);
            this.tbUltimaCompra.TabIndex = 4;
            // 
            // tbUltimaCompraHora
            // 
            this.tbUltimaCompraHora.Location = new System.Drawing.Point(876, 116);
            this.tbUltimaCompraHora.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tbUltimaCompraHora.Name = "tbUltimaCompraHora";
            this.tbUltimaCompraHora.Size = new System.Drawing.Size(73, 22);
            this.tbUltimaCompraHora.TabIndex = 5;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label19.Location = new System.Drawing.Point(959, 119);
            this.label19.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(25, 16);
            this.label19.TabIndex = 6;
            this.label19.Text = "hrs";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label20.Location = new System.Drawing.Point(711, 156);
            this.label20.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(124, 16);
            this.label20.TabIndex = 7;
            this.label20.Text = "Fecha Última Venta";
            // 
            // tbUltimaVenta
            // 
            this.tbUltimaVenta.Location = new System.Drawing.Point(715, 181);
            this.tbUltimaVenta.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tbUltimaVenta.Name = "tbUltimaVenta";
            this.tbUltimaVenta.Size = new System.Drawing.Size(152, 22);
            this.tbUltimaVenta.TabIndex = 8;
            // 
            // tbUltimaVentaHora
            // 
            this.tbUltimaVentaHora.Location = new System.Drawing.Point(876, 181);
            this.tbUltimaVentaHora.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tbUltimaVentaHora.Name = "tbUltimaVentaHora";
            this.tbUltimaVentaHora.Size = new System.Drawing.Size(73, 22);
            this.tbUltimaVentaHora.TabIndex = 9;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label21.Location = new System.Drawing.Point(959, 186);
            this.label21.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(25, 16);
            this.label21.TabIndex = 10;
            this.label21.Text = "hrs";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label23.Location = new System.Drawing.Point(711, 210);
            this.label23.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(104, 16);
            this.label23.TabIndex = 13;
            this.label23.Text = "Costo Promedio";
            // 
            // tbCostoPromedio
            // 
            this.tbCostoPromedio.Location = new System.Drawing.Point(715, 234);
            this.tbCostoPromedio.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tbCostoPromedio.Name = "tbCostoPromedio";
            this.tbCostoPromedio.Size = new System.Drawing.Size(235, 22);
            this.tbCostoPromedio.TabIndex = 14;
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnGuardar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnGuardar.Location = new System.Drawing.Point(885, 332);
            this.btnGuardar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(100, 28);
            this.btnGuardar.TabIndex = 17;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.button1_Click);
            // 
            // proveedorErrores
            // 
            this.proveedorErrores.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.proveedorErrores.ContainerControl = this;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(839, 406);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(164, 36);
            this.button1.TabIndex = 18;
            this.button1.Text = "Corregir Existencia";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // WFArticuloExistencia
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1097, 464);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.tbCostoPromedio);
            this.Controls.Add(this.label23);
            this.Controls.Add(this.label21);
            this.Controls.Add(this.tbUltimaVentaHora);
            this.Controls.Add(this.tbUltimaVenta);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.tbUltimaCompraHora);
            this.Controls.Add(this.tbUltimaCompra);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.chkPreciosCompra);
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "WFArticuloExistencia";
            this.Text = "WFArticuloExistencia";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.WFArticuloExistencia_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.proveedorErrores)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox chkPreciosCompra;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox tbTotalSalida;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox tbStockMaximo;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox tbExisteciaActual;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox tbExistenciaApartado;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox tbTotalEntrada;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox tbStockMinimo;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox tbExistenciaVen;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbExistenciaIni;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox grpAlmacenes;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox tbUltimaCompra;
        private System.Windows.Forms.TextBox tbUltimaCompraHora;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TextBox tbUltimaVenta;
        private System.Windows.Forms.TextBox tbUltimaVentaHora;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.TextBox tbUbicacion;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.TextBox tbCostoPromedio;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.TextBox tbValorExistencia;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.ErrorProvider proveedorErrores;
        private System.Windows.Forms.Button button1;
    }
}