namespace WindowsForms.Catalogo
{
    partial class WFArticuloProveedor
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvArticuloProveedor = new System.Windows.Forms.DataGridView();
            this.btnQuitar = new System.Windows.Forms.Button();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.tbCosto = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tbNombreProveedor = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tbClaveArticuloProveedor = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tbPrioridad = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.proveedorErrores = new System.Windows.Forms.ErrorProvider(this.components);
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvArticuloProveedor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.proveedorErrores)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvArticuloProveedor
            // 
            this.dgvArticuloProveedor.AllowUserToAddRows = false;
            this.dgvArticuloProveedor.AllowUserToDeleteRows = false;
            this.dgvArticuloProveedor.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvArticuloProveedor.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvArticuloProveedor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.HotTrack;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvArticuloProveedor.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvArticuloProveedor.EnableHeadersVisualStyles = false;
            this.dgvArticuloProveedor.Location = new System.Drawing.Point(9, 57);
            this.dgvArticuloProveedor.Name = "dgvArticuloProveedor";
            this.dgvArticuloProveedor.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.HotTrack;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvArticuloProveedor.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvArticuloProveedor.Size = new System.Drawing.Size(740, 265);
            this.dgvArticuloProveedor.TabIndex = 21;
            this.dgvArticuloProveedor.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvArticuloProveedor_CellDoubleClick);
            this.dgvArticuloProveedor.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvArticuloProveedor_CellEnter);
            // 
            // btnQuitar
            // 
            this.btnQuitar.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnQuitar.BackgroundImage = global::WindowsForms.Properties.Resources.iconoEliminar;
            this.btnQuitar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnQuitar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnQuitar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuitar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnQuitar.Location = new System.Drawing.Point(697, 27);
            this.btnQuitar.Name = "btnQuitar";
            this.btnQuitar.Size = new System.Drawing.Size(23, 23);
            this.btnQuitar.TabIndex = 20;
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
            this.btnAgregar.Location = new System.Drawing.Point(668, 27);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(23, 23);
            this.btnAgregar.TabIndex = 19;
            this.btnAgregar.UseVisualStyleBackColor = false;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // tbCosto
            // 
            this.tbCosto.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbCosto.Location = new System.Drawing.Point(518, 30);
            this.tbCosto.MaxLength = 8;
            this.tbCosto.Name = "tbCosto";
            this.tbCosto.Size = new System.Drawing.Size(117, 20);
            this.tbCosto.TabIndex = 18;
            this.tbCosto.TextChanged += new System.EventHandler(this.validarCampo);
            this.tbCosto.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbCostoKeyPress);
            this.tbCosto.Leave += new System.EventHandler(this.validarCampo);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label4.Location = new System.Drawing.Point(517, 15);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(34, 13);
            this.label4.TabIndex = 17;
            this.label4.Text = "Costo";
            // 
            // tbNombreProveedor
            // 
            this.tbNombreProveedor.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbNombreProveedor.Location = new System.Drawing.Point(244, 30);
            this.tbNombreProveedor.MaxLength = 100;
            this.tbNombreProveedor.Name = "tbNombreProveedor";
            this.tbNombreProveedor.Size = new System.Drawing.Size(251, 20);
            this.tbNombreProveedor.TabIndex = 16;
            this.tbNombreProveedor.TextChanged += new System.EventHandler(this.validarCampo);
            this.tbNombreProveedor.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tbNombreArticuloProveedor_keyPress);
            this.tbNombreProveedor.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbNombreProveedor_Press);
            this.tbNombreProveedor.Leave += new System.EventHandler(this.tbNombreLeave);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label3.Location = new System.Drawing.Point(240, 15);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(96, 13);
            this.label3.TabIndex = 15;
            this.label3.Text = "Nombre Proveedor";
            // 
            // tbClaveArticuloProveedor
            // 
            this.tbClaveArticuloProveedor.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbClaveArticuloProveedor.Location = new System.Drawing.Point(98, 30);
            this.tbClaveArticuloProveedor.MaxLength = 6;
            this.tbClaveArticuloProveedor.Name = "tbClaveArticuloProveedor";
            this.tbClaveArticuloProveedor.Size = new System.Drawing.Size(123, 20);
            this.tbClaveArticuloProveedor.TabIndex = 10;
            this.tbClaveArticuloProveedor.TextChanged += new System.EventHandler(this.validarCampo);
            this.tbClaveArticuloProveedor.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tbClaveArticuloProveedor_keyPress);
            this.tbClaveArticuloProveedor.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbClaveArticuloProveedor_Press);
            this.tbClaveArticuloProveedor.Leave += new System.EventHandler(this.tbClaveLeave);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label2.Location = new System.Drawing.Point(96, 15);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(86, 13);
            this.label2.TabIndex = 13;
            this.label2.Text = "Clave Proveedor";
            // 
            // tbPrioridad
            // 
            this.tbPrioridad.Location = new System.Drawing.Point(9, 30);
            this.tbPrioridad.Name = "tbPrioridad";
            this.tbPrioridad.Size = new System.Drawing.Size(66, 20);
            this.tbPrioridad.TabIndex = 12;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(-177, -23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(86, 13);
            this.label1.TabIndex = 11;
            this.label1.Text = "Clave Agrupador";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label5.Location = new System.Drawing.Point(7, 15);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(48, 13);
            this.label5.TabIndex = 22;
            this.label5.Text = "Prioridad";
            // 
            // proveedorErrores
            // 
            this.proveedorErrores.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.proveedorErrores.ContainerControl = this;
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnLimpiar.BackgroundImage = global::WindowsForms.Properties.Resources.iconoLimpiar;
            this.btnLimpiar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLimpiar.FlatAppearance.BorderColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.Location = new System.Drawing.Point(726, 27);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(23, 23);
            this.btnLimpiar.TabIndex = 23;
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiarClick);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::WindowsForms.Properties.Resources.iconoCR;
            this.pictureBox1.Location = new System.Drawing.Point(480, 15);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(15, 15);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 24;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::WindowsForms.Properties.Resources.iconoCR;
            this.pictureBox2.Location = new System.Drawing.Point(206, 15);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(15, 15);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 25;
            this.pictureBox2.TabStop = false;
            // 
            // WFArticuloProveedor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(766, 387);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.dgvArticuloProveedor);
            this.Controls.Add(this.btnQuitar);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.tbCosto);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.tbNombreProveedor);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tbClaveArticuloProveedor);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tbPrioridad);
            this.Controls.Add(this.label1);
            this.KeyPreview = true;
            this.Name = "WFArticuloProveedor";
            this.Text = "WFArticulosProveedor";
            this.Load += new System.EventHandler(this.WFArticuloProveedor_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.accionAtajos);
            ((System.ComponentModel.ISupportInitialize)(this.dgvArticuloProveedor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.proveedorErrores)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        
        #endregion

        private System.Windows.Forms.DataGridView dgvArticuloProveedor;
        private System.Windows.Forms.Button btnQuitar;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.TextBox tbCosto;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tbNombreProveedor;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbClaveArticuloProveedor;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbPrioridad;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ErrorProvider proveedorErrores;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}