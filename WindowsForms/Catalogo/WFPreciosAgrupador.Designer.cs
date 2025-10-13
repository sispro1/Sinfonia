namespace WindowsForms.Catalogo
{
    partial class WFPreciosAgrupador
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.tbClaveAgrupadorArticulo = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tbNombreAgrupadorArticulo = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tbNivelPrecio = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tbCantidad = new System.Windows.Forms.TextBox();
            this.dgvPreciosAgrupador = new System.Windows.Forms.DataGridView();
            this.errorPrecio = new System.Windows.Forms.ErrorProvider(this.components);
            this.btnCancelar = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.btnQuitar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnAgregar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPreciosAgrupador)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorPrecio)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(14, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 14);
            this.label1.TabIndex = 0;
            this.label1.Text = "Clave Agrupador";
            // 
            // tbClaveAgrupadorArticulo
            // 
            this.tbClaveAgrupadorArticulo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbClaveAgrupadorArticulo.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbClaveAgrupadorArticulo.Location = new System.Drawing.Point(16, 46);
            this.tbClaveAgrupadorArticulo.MaxLength = 10;
            this.tbClaveAgrupadorArticulo.Name = "tbClaveAgrupadorArticulo";
            this.tbClaveAgrupadorArticulo.Size = new System.Drawing.Size(124, 20);
            this.tbClaveAgrupadorArticulo.TabIndex = 1;
            this.tbClaveAgrupadorArticulo.TextChanged += new System.EventHandler(this.tb_TextChanged);
            this.tbClaveAgrupadorArticulo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tbClaveAgrupadorArticulo_KeyDown);
            this.tbClaveAgrupadorArticulo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbClaveAgrupadorArticulo_KeyPress);
            this.tbClaveAgrupadorArticulo.Leave += new System.EventHandler(this.tbClaveAgrupadorArticulo_Leave);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label2.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label2.Location = new System.Drawing.Point(162, 30);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(98, 14);
            this.label2.TabIndex = 2;
            this.label2.Text = "Nombre Agrupador";
            // 
            // tbNombreAgrupadorArticulo
            // 
            this.tbNombreAgrupadorArticulo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbNombreAgrupadorArticulo.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbNombreAgrupadorArticulo.Location = new System.Drawing.Point(165, 46);
            this.tbNombreAgrupadorArticulo.MaxLength = 50;
            this.tbNombreAgrupadorArticulo.Name = "tbNombreAgrupadorArticulo";
            this.tbNombreAgrupadorArticulo.Size = new System.Drawing.Size(201, 20);
            this.tbNombreAgrupadorArticulo.TabIndex = 3;
            this.tbNombreAgrupadorArticulo.TextChanged += new System.EventHandler(this.tb_TextChanged);
            this.tbNombreAgrupadorArticulo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tbNombreAgrupadorArticulo_KeyDown);
            this.tbNombreAgrupadorArticulo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbNombreAgrupadorArticulo_KeyPress);
            this.tbNombreAgrupadorArticulo.Leave += new System.EventHandler(this.tbNombreAgrupadorArticulo_Leave);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label3.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label3.Location = new System.Drawing.Point(388, 30);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(80, 14);
            this.label3.TabIndex = 4;
            this.label3.Text = "Nivel del Precio";
            // 
            // tbNivelPrecio
            // 
            this.tbNivelPrecio.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbNivelPrecio.Location = new System.Drawing.Point(391, 46);
            this.tbNivelPrecio.MaxLength = 5;
            this.tbNivelPrecio.Name = "tbNivelPrecio";
            this.tbNivelPrecio.Size = new System.Drawing.Size(85, 20);
            this.tbNivelPrecio.TabIndex = 5;
            this.tbNivelPrecio.TextChanged += new System.EventHandler(this.tb_TextChanged);
            this.tbNivelPrecio.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbNivelPrecio_KeyPress);
            this.tbNivelPrecio.Leave += new System.EventHandler(this.tbNivelPrecio_Leave);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label4.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label4.Location = new System.Drawing.Point(498, 30);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(49, 14);
            this.label4.TabIndex = 6;
            this.label4.Text = "Cantidad";
            // 
            // tbCantidad
            // 
            this.tbCantidad.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbCantidad.Location = new System.Drawing.Point(501, 46);
            this.tbCantidad.MaxLength = 5;
            this.tbCantidad.Name = "tbCantidad";
            this.tbCantidad.Size = new System.Drawing.Size(89, 20);
            this.tbCantidad.TabIndex = 7;
            this.tbCantidad.TextChanged += new System.EventHandler(this.tb_TextChanged);
            this.tbCantidad.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbCantidad_KeyPress);
            this.tbCantidad.Leave += new System.EventHandler(this.tbCantidad_Leave);
            // 
            // dgvPreciosAgrupador
            // 
            this.dgvPreciosAgrupador.AllowUserToAddRows = false;
            this.dgvPreciosAgrupador.AllowUserToDeleteRows = false;
            this.dgvPreciosAgrupador.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvPreciosAgrupador.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvPreciosAgrupador.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.HotTrack;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvPreciosAgrupador.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgvPreciosAgrupador.EnableHeadersVisualStyles = false;
            this.dgvPreciosAgrupador.Location = new System.Drawing.Point(16, 75);
            this.dgvPreciosAgrupador.Name = "dgvPreciosAgrupador";
            this.dgvPreciosAgrupador.ReadOnly = true;
            this.dgvPreciosAgrupador.Size = new System.Drawing.Size(691, 285);
            this.dgvPreciosAgrupador.TabIndex = 10;
            this.dgvPreciosAgrupador.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPreciosAgrupador_CellDoubleClick);
            this.dgvPreciosAgrupador.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvPreciosAgrupador_CellEnter);
            // 
            // errorPrecio
            // 
            this.errorPrecio.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorPrecio.ContainerControl = this;
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btnCancelar.FlatAppearance.BorderColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Location = new System.Drawing.Point(324, 370);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(75, 23);
            this.btnCancelar.TabIndex = 12;
            this.btnCancelar.Text = "Salir";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelarClick);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::WindowsForms.Properties.Resources.iconoCR;
            this.pictureBox1.Location = new System.Drawing.Point(351, 30);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(15, 15);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 13;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::WindowsForms.Properties.Resources.iconoCR;
            this.pictureBox2.Location = new System.Drawing.Point(125, 30);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(15, 15);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 14;
            this.pictureBox2.TabStop = false;
            // 
            // btnQuitar
            // 
            this.btnQuitar.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnQuitar.BackgroundImage = global::WindowsForms.Properties.Resources.iconoEliminar;
            this.btnQuitar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnQuitar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnQuitar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuitar.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuitar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnQuitar.Location = new System.Drawing.Point(651, 41);
            this.btnQuitar.Name = "btnQuitar";
            this.btnQuitar.Size = new System.Drawing.Size(25, 25);
            this.btnQuitar.TabIndex = 9;
            this.btnQuitar.Text = "✗";
            this.btnQuitar.UseVisualStyleBackColor = false;
            this.btnQuitar.Click += new System.EventHandler(this.btnQuitar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnLimpiar.BackgroundImage = global::WindowsForms.Properties.Resources.iconoLimpiar;
            this.btnLimpiar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLimpiar.FlatAppearance.BorderColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.Location = new System.Drawing.Point(682, 41);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(25, 25);
            this.btnLimpiar.TabIndex = 11;
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiarClick);
            // 
            // btnAgregar
            // 
            this.btnAgregar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnAgregar.BackgroundImage = global::WindowsForms.Properties.Resources.iconoAgregar;
            this.btnAgregar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAgregar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregar.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnAgregar.Location = new System.Drawing.Point(620, 41);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(25, 25);
            this.btnAgregar.TabIndex = 8;
            this.btnAgregar.UseVisualStyleBackColor = false;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // WFPreciosAgrupador
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(728, 403);
            this.ControlBox = false;
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.dgvPreciosAgrupador);
            this.Controls.Add(this.btnQuitar);
            this.Controls.Add(this.tbCantidad);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.tbNivelPrecio);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tbNombreAgrupadorArticulo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tbClaveAgrupadorArticulo);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "WFPreciosAgrupador";
            this.Text = "Precios por Agrupador";
            this.Load += new System.EventHandler(this.WFPreciosAgrupador_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.accionAtajos);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPreciosAgrupador)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorPrecio)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbClaveAgrupadorArticulo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbNombreAgrupadorArticulo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbNivelPrecio;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tbCantidad;
        private System.Windows.Forms.DataGridView dgvPreciosAgrupador;
        private System.Windows.Forms.ErrorProvider errorPrecio;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnQuitar;
        private System.Windows.Forms.Button btnAgregar;
    }
}