namespace WindowsForms.PuntoDeVenta
{
    partial class WFVerificadorPrecios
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
            this.tbClaveCB = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.gbNivelesPrecios = new System.Windows.Forms.GroupBox();
            this.lbUnidadCompra = new System.Windows.Forms.Label();
            this.lbPrecioCompra = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lbPrecio = new System.Windows.Forms.Label();
            this.lbUnidad = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblTiempoRestante = new System.Windows.Forms.Label();
            this.lblNivelesPrecio = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lbDesc = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lbSugerido = new System.Windows.Forms.Label();
            this.labelClave = new System.Windows.Forms.Label();
            this.lbRelacionVenta = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.gbNivelesPrecios.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // tbClaveCB
            // 
            this.tbClaveCB.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbClaveCB.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbClaveCB.Location = new System.Drawing.Point(211, 178);
            this.tbClaveCB.MaxLength = 36;
            this.tbClaveCB.Name = "tbClaveCB";
            this.tbClaveCB.Size = new System.Drawing.Size(185, 30);
            this.tbClaveCB.TabIndex = 0;
            this.tbClaveCB.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tbClaveCBKeyDown);
            this.tbClaveCB.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbClaveCBKeyPress);
            // 
            // label1
            // 
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(22, 145);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(594, 23);
            this.label1.TabIndex = 1;
            this.label1.Text = "Clave ó Código de barras";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // gbNivelesPrecios
            // 
            this.gbNivelesPrecios.Controls.Add(this.lbUnidadCompra);
            this.gbNivelesPrecios.Controls.Add(this.lbPrecioCompra);
            this.gbNivelesPrecios.Controls.Add(this.label8);
            this.gbNivelesPrecios.Controls.Add(this.label7);
            this.gbNivelesPrecios.Controls.Add(this.lbPrecio);
            this.gbNivelesPrecios.Controls.Add(this.lbUnidad);
            this.gbNivelesPrecios.Controls.Add(this.label6);
            this.gbNivelesPrecios.Controls.Add(this.label5);
            this.gbNivelesPrecios.Controls.Add(this.label4);
            this.gbNivelesPrecios.Controls.Add(this.lblTiempoRestante);
            this.gbNivelesPrecios.Controls.Add(this.lblNivelesPrecio);
            this.gbNivelesPrecios.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.gbNivelesPrecios.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbNivelesPrecios.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.gbNivelesPrecios.Location = new System.Drawing.Point(19, 276);
            this.gbNivelesPrecios.Name = "gbNivelesPrecios";
            this.gbNivelesPrecios.Size = new System.Drawing.Size(598, 200);
            this.gbNivelesPrecios.TabIndex = 2;
            this.gbNivelesPrecios.TabStop = false;
            this.gbNivelesPrecios.Text = "Niveles de precios";
            // 
            // lbUnidadCompra
            // 
            this.lbUnidadCompra.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lbUnidadCompra.Font = new System.Drawing.Font("Arial", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbUnidadCompra.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.lbUnidadCompra.Location = new System.Drawing.Point(494, 60);
            this.lbUnidadCompra.Name = "lbUnidadCompra";
            this.lbUnidadCompra.Size = new System.Drawing.Size(60, 137);
            this.lbUnidadCompra.TabIndex = 10;
            this.lbUnidadCompra.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbPrecioCompra
            // 
            this.lbPrecioCompra.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lbPrecioCompra.Font = new System.Drawing.Font("Arial", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPrecioCompra.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.lbPrecioCompra.Location = new System.Drawing.Point(370, 60);
            this.lbPrecioCompra.Name = "lbPrecioCompra";
            this.lbPrecioCompra.Size = new System.Drawing.Size(105, 137);
            this.lbPrecioCompra.TabIndex = 9;
            this.lbPrecioCompra.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(379, 35);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(85, 20);
            this.label8.TabIndex = 8;
            this.label8.Text = "Precio";
            this.label8.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(482, 35);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(85, 20);
            this.label7.TabIndex = 7;
            this.label7.Text = "Unidad";
            this.label7.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbPrecio
            // 
            this.lbPrecio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lbPrecio.Font = new System.Drawing.Font("Arial", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPrecio.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lbPrecio.Location = new System.Drawing.Point(140, 60);
            this.lbPrecio.Name = "lbPrecio";
            this.lbPrecio.Size = new System.Drawing.Size(105, 137);
            this.lbPrecio.TabIndex = 6;
            this.lbPrecio.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbUnidad
            // 
            this.lbUnidad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lbUnidad.Font = new System.Drawing.Font("Arial", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbUnidad.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lbUnidad.Location = new System.Drawing.Point(261, 60);
            this.lbUnidad.Name = "lbUnidad";
            this.lbUnidad.Size = new System.Drawing.Size(60, 137);
            this.lbUnidad.TabIndex = 5;
            this.lbUnidad.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(146, 35);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(85, 20);
            this.label6.TabIndex = 4;
            this.label6.Text = "Precio";
            this.label6.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Arial", 12F);
            this.label5.Location = new System.Drawing.Point(229, 35);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(125, 20);
            this.label5.TabIndex = 3;
            this.label5.Text = "Unidad";
            this.label5.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(31, 35);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(101, 20);
            this.label4.TabIndex = 2;
            this.label4.Text = "Cantidad";
            this.label4.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblTiempoRestante
            // 
            this.lblTiempoRestante.AutoSize = true;
            this.lblTiempoRestante.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTiempoRestante.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lblTiempoRestante.Location = new System.Drawing.Point(298, 141);
            this.lblTiempoRestante.Name = "lblTiempoRestante";
            this.lblTiempoRestante.Size = new System.Drawing.Size(0, 23);
            this.lblTiempoRestante.TabIndex = 1;
            // 
            // lblNivelesPrecio
            // 
            this.lblNivelesPrecio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblNivelesPrecio.Font = new System.Drawing.Font("Arial", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNivelesPrecio.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblNivelesPrecio.Location = new System.Drawing.Point(16, 60);
            this.lblNivelesPrecio.Name = "lblNivelesPrecio";
            this.lblNivelesPrecio.Size = new System.Drawing.Size(133, 137);
            this.lblNivelesPrecio.TabIndex = 0;
            this.lblNivelesPrecio.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label2.Location = new System.Drawing.Point(175, 51);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(276, 28);
            this.label2.TabIndex = 5;
            this.label2.Text = "VERIFICAR PRECIOS";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label3.Location = new System.Drawing.Point(22, 125);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(595, 20);
            this.label3.TabIndex = 6;
            this.label3.Text = "Escanea o Ingresa";
            this.label3.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbDesc
            // 
            this.lbDesc.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lbDesc.Location = new System.Drawing.Point(22, 204);
            this.lbDesc.Name = "lbDesc";
            this.lbDesc.Size = new System.Drawing.Size(594, 26);
            this.lbDesc.TabIndex = 2;
            this.lbDesc.Text = "--";
            this.lbDesc.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lbDesc.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lbSugerido);
            this.groupBox1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.groupBox1.Location = new System.Drawing.Point(19, 484);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(598, 74);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Precio Sugerido de Venta";
            // 
            // lbSugerido
            // 
            this.lbSugerido.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSugerido.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lbSugerido.Location = new System.Drawing.Point(3, 28);
            this.lbSugerido.Name = "lbSugerido";
            this.lbSugerido.Size = new System.Drawing.Size(589, 29);
            this.lbSugerido.TabIndex = 0;
            this.lbSugerido.Text = "--";
            this.lbSugerido.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // labelClave
            // 
            this.labelClave.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelClave.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.labelClave.Location = new System.Drawing.Point(22, 178);
            this.labelClave.Name = "labelClave";
            this.labelClave.Size = new System.Drawing.Size(595, 26);
            this.labelClave.TabIndex = 8;
            this.labelClave.Text = "--";
            this.labelClave.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.labelClave.Visible = false;
            // 
            // lbRelacionVenta
            // 
            this.lbRelacionVenta.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRelacionVenta.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lbRelacionVenta.Location = new System.Drawing.Point(22, 231);
            this.lbRelacionVenta.Name = "lbRelacionVenta";
            this.lbRelacionVenta.Size = new System.Drawing.Size(594, 26);
            this.lbRelacionVenta.TabIndex = 10;
            this.lbRelacionVenta.Text = "--";
            this.lbRelacionVenta.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lbRelacionVenta.Visible = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackgroundImage = global::WindowsForms.Properties.Resources.LogoSinfonia_95X95;
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox2.Location = new System.Drawing.Point(457, 28);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(75, 75);
            this.pictureBox2.TabIndex = 9;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::WindowsForms.Properties.Resources.acvLogoGrande;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(81, 28);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(88, 75);
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // btnBuscar
            // 
            this.btnBuscar.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btnBuscar.BackgroundImage = global::WindowsForms.Properties.Resources.iconoCR;
            this.btnBuscar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnBuscar.FlatAppearance.BorderColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscar.Location = new System.Drawing.Point(407, 178);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(25, 26);
            this.btnBuscar.TabIndex = 3;
            this.btnBuscar.UseVisualStyleBackColor = false;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscarClick);
            // 
            // WFVerificadorPrecios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(628, 571);
            this.ControlBox = false;
            this.Controls.Add(this.lbRelacionVenta);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.labelClave);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lbDesc);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.gbNivelesPrecios);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbClaveCB);
            this.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.Name = "WFVerificadorPrecios";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Verificador de precios";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.accionAtajos);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.WFVerificadorPrecios_KeyPress);
            this.gbNivelesPrecios.ResumeLayout(false);
            this.gbNivelesPrecios.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tbClaveCB;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gbNivelesPrecios;
        private System.Windows.Forms.Label lblNivelesPrecio;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Label lblTiempoRestante;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lbDesc;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lbPrecio;
        private System.Windows.Forms.Label lbUnidad;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lbSugerido;
        private System.Windows.Forms.Label labelClave;
        private System.Windows.Forms.Label lbUnidadCompra;
        private System.Windows.Forms.Label lbPrecioCompra;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label lbRelacionVenta;
    }
}