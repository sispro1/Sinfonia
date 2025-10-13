using System;
namespace WindowsForms.Preselector
{
    partial class WFPreselector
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnLibre = new System.Windows.Forms.Button();
            this.btnArchivo = new System.Windows.Forms.Button();
            this.btnConsulta = new System.Windows.Forms.Button();
            this.lbBuscador1 = new System.Windows.Forms.Label();
            this.tbBuscador1 = new System.Windows.Forms.TextBox();
            this.tbBuscador2 = new System.Windows.Forms.TextBox();
            this.lbBuscador2 = new System.Windows.Forms.Label();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.lbOrigen = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.pnlOrigen = new System.Windows.Forms.Panel();
            this.pnlArticulos = new System.Windows.Forms.Panel();
            this.dgvArticulos = new System.Windows.Forms.DataGridView();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnContinuar = new System.Windows.Forms.Button();
            this.tbConsulta = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lupita2 = new System.Windows.Forms.PictureBox();
            this.lupita1 = new System.Windows.Forms.PictureBox();
            this.btnPreOrden = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvArticulos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lupita2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lupita1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnLibre
            // 
            this.btnLibre.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnLibre.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnLibre.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLibre.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLibre.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnLibre.Location = new System.Drawing.Point(18, 19);
            this.btnLibre.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.btnLibre.Name = "btnLibre";
            this.btnLibre.Size = new System.Drawing.Size(138, 29);
            this.btnLibre.TabIndex = 14;
            this.btnLibre.Text = "Libre";
            this.btnLibre.UseVisualStyleBackColor = false;
            this.btnLibre.Click += new System.EventHandler(this.libre);
            // 
            // btnArchivo
            // 
            this.btnArchivo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnArchivo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnArchivo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnArchivo.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnArchivo.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnArchivo.Location = new System.Drawing.Point(172, 19);
            this.btnArchivo.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.btnArchivo.Name = "btnArchivo";
            this.btnArchivo.Size = new System.Drawing.Size(138, 29);
            this.btnArchivo.TabIndex = 15;
            this.btnArchivo.Text = "Partitura";
            this.btnArchivo.UseVisualStyleBackColor = false;
            this.btnArchivo.Click += new System.EventHandler(this.archivo);
            // 
            // btnConsulta
            // 
            this.btnConsulta.BackgroundImage = global::WindowsForms.Properties.Resources.iconoCR;
            this.btnConsulta.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnConsulta.Enabled = false;
            this.btnConsulta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConsulta.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConsulta.Location = new System.Drawing.Point(770, 19);
            this.btnConsulta.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.btnConsulta.Name = "btnConsulta";
            this.btnConsulta.Size = new System.Drawing.Size(32, 29);
            this.btnConsulta.TabIndex = 18;
            this.btnConsulta.UseVisualStyleBackColor = true;
            this.btnConsulta.Click += new System.EventHandler(this.consulta);
            // 
            // lbBuscador1
            // 
            this.lbBuscador1.AutoSize = true;
            this.lbBuscador1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lbBuscador1.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbBuscador1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lbBuscador1.Location = new System.Drawing.Point(14, 79);
            this.lbBuscador1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbBuscador1.Name = "lbBuscador1";
            this.lbBuscador1.Size = new System.Drawing.Size(45, 16);
            this.lbBuscador1.TabIndex = 0;
            this.lbBuscador1.Text = "label1";
            // 
            // tbBuscador1
            // 
            this.tbBuscador1.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbBuscador1.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbBuscador1.Location = new System.Drawing.Point(18, 96);
            this.tbBuscador1.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.tbBuscador1.MaxLength = 6;
            this.tbBuscador1.Name = "tbBuscador1";
            this.tbBuscador1.Size = new System.Drawing.Size(213, 23);
            this.tbBuscador1.TabIndex = 1;
            this.tbBuscador1.TextChanged += new System.EventHandler(this.busquedaPorTextBox);
            this.tbBuscador1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.buscadorKeyDown);
            this.tbBuscador1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.validarEntradaTexto);
            this.tbBuscador1.Leave += new System.EventHandler(this.busquedaPorTextBox);
            // 
            // tbBuscador2
            // 
            this.tbBuscador2.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbBuscador2.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbBuscador2.Location = new System.Drawing.Point(304, 96);
            this.tbBuscador2.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.tbBuscador2.MaxLength = 100;
            this.tbBuscador2.Name = "tbBuscador2";
            this.tbBuscador2.Size = new System.Drawing.Size(348, 23);
            this.tbBuscador2.TabIndex = 3;
            this.tbBuscador2.KeyDown += new System.Windows.Forms.KeyEventHandler(this.buscadorKeyDown);
            this.tbBuscador2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.validarEntradaTexto);
            // 
            // lbBuscador2
            // 
            this.lbBuscador2.AutoSize = true;
            this.lbBuscador2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lbBuscador2.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbBuscador2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lbBuscador2.Location = new System.Drawing.Point(302, 79);
            this.lbBuscador2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbBuscador2.Name = "lbBuscador2";
            this.lbBuscador2.Size = new System.Drawing.Size(45, 16);
            this.lbBuscador2.TabIndex = 2;
            this.lbBuscador2.Text = "label2";
            // 
            // btnBuscar
            // 
            this.btnBuscar.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btnBuscar.Enabled = false;
            this.btnBuscar.FlatAppearance.BorderColor = System.Drawing.SystemColors.ScrollBar;
            this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscar.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuscar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnBuscar.Location = new System.Drawing.Point(683, 92);
            this.btnBuscar.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(118, 29);
            this.btnBuscar.TabIndex = 4;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = false;
            this.btnBuscar.Click += new System.EventHandler(this.buscarOrigenes);
            // 
            // lbOrigen
            // 
            this.lbOrigen.AutoSize = true;
            this.lbOrigen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lbOrigen.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbOrigen.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lbOrigen.Location = new System.Drawing.Point(14, 137);
            this.lbOrigen.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbOrigen.Name = "lbOrigen";
            this.lbOrigen.Size = new System.Drawing.Size(45, 16);
            this.lbOrigen.TabIndex = 5;
            this.lbOrigen.Text = "label3";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label4.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label4.Location = new System.Drawing.Point(256, 137);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 16);
            this.label4.TabIndex = 8;
            this.label4.Text = "Articulos:";
            // 
            // pnlOrigen
            // 
            this.pnlOrigen.AutoScroll = true;
            this.pnlOrigen.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.pnlOrigen.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlOrigen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.pnlOrigen.Location = new System.Drawing.Point(18, 155);
            this.pnlOrigen.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.pnlOrigen.Name = "pnlOrigen";
            this.pnlOrigen.Size = new System.Drawing.Size(213, 185);
            this.pnlOrigen.TabIndex = 6;
            // 
            // pnlArticulos
            // 
            this.pnlArticulos.AutoScroll = true;
            this.pnlArticulos.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.pnlArticulos.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlArticulos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.pnlArticulos.Location = new System.Drawing.Point(258, 155);
            this.pnlArticulos.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.pnlArticulos.Name = "pnlArticulos";
            this.pnlArticulos.Size = new System.Drawing.Size(543, 185);
            this.pnlArticulos.TabIndex = 9;
            // 
            // dgvArticulos
            // 
            this.dgvArticulos.AllowUserToAddRows = false;
            this.dgvArticulos.AllowUserToDeleteRows = false;
            this.dgvArticulos.AllowUserToResizeColumns = false;
            this.dgvArticulos.AllowUserToResizeRows = false;
            this.dgvArticulos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.HotTrack;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvArticulos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvArticulos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.HotTrack;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvArticulos.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvArticulos.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dgvArticulos.EnableHeadersVisualStyles = false;
            this.dgvArticulos.Location = new System.Drawing.Point(18, 368);
            this.dgvArticulos.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.dgvArticulos.Name = "dgvArticulos";
            this.dgvArticulos.RowHeadersWidth = 51;
            this.dgvArticulos.Size = new System.Drawing.Size(784, 187);
            this.dgvArticulos.TabIndex = 10;
            // 
            // btnCerrar
            // 
            this.btnCerrar.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btnCerrar.FlatAppearance.BorderColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrar.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCerrar.Location = new System.Drawing.Point(683, 575);
            this.btnCerrar.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(118, 29);
            this.btnCerrar.TabIndex = 13;
            this.btnCerrar.Text = "Salir";
            this.btnCerrar.UseVisualStyleBackColor = false;
            this.btnCerrar.Click += new System.EventHandler(this.cerrar);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnLimpiar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnLimpiar.Location = new System.Drawing.Point(551, 575);
            this.btnLimpiar.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(118, 29);
            this.btnLimpiar.TabIndex = 12;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.limpiar);
            // 
            // btnContinuar
            // 
            this.btnContinuar.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btnContinuar.Enabled = false;
            this.btnContinuar.FlatAppearance.BorderColor = System.Drawing.SystemColors.ScrollBar;
            this.btnContinuar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnContinuar.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnContinuar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnContinuar.Location = new System.Drawing.Point(423, 575);
            this.btnContinuar.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.btnContinuar.Name = "btnContinuar";
            this.btnContinuar.Size = new System.Drawing.Size(118, 29);
            this.btnContinuar.TabIndex = 11;
            this.btnContinuar.Text = "Continuar";
            this.btnContinuar.UseVisualStyleBackColor = false;
            this.btnContinuar.Click += new System.EventHandler(this.continuar);
            // 
            // tbConsulta
            // 
            this.tbConsulta.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbConsulta.Location = new System.Drawing.Point(580, 21);
            this.tbConsulta.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.tbConsulta.MaxLength = 13;
            this.tbConsulta.Name = "tbConsulta";
            this.tbConsulta.Size = new System.Drawing.Size(178, 22);
            this.tbConsulta.TabIndex = 17;
            this.tbConsulta.TextChanged += new System.EventHandler(this.tbConsulta_TextChanged);
            this.tbConsulta.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.validarEntradaTexto);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(522, 25);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(42, 16);
            this.label1.TabIndex = 16;
            this.label1.Text = "Folio:";
            // 
            // lupita2
            // 
            this.lupita2.Image = global::WindowsForms.Properties.Resources.iconoCR;
            this.lupita2.Location = new System.Drawing.Point(628, 75);
            this.lupita2.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.lupita2.Name = "lupita2";
            this.lupita2.Size = new System.Drawing.Size(20, 19);
            this.lupita2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.lupita2.TabIndex = 20;
            this.lupita2.TabStop = false;
            // 
            // lupita1
            // 
            this.lupita1.Image = global::WindowsForms.Properties.Resources.iconoCR;
            this.lupita1.Location = new System.Drawing.Point(180, 75);
            this.lupita1.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.lupita1.Name = "lupita1";
            this.lupita1.Size = new System.Drawing.Size(20, 19);
            this.lupita1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.lupita1.TabIndex = 21;
            this.lupita1.TabStop = false;
            // 
            // btnPreOrden
            // 
            this.btnPreOrden.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnPreOrden.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnPreOrden.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPreOrden.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPreOrden.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnPreOrden.Location = new System.Drawing.Point(323, 19);
            this.btnPreOrden.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.btnPreOrden.Name = "btnPreOrden";
            this.btnPreOrden.Size = new System.Drawing.Size(138, 29);
            this.btnPreOrden.TabIndex = 22;
            this.btnPreOrden.Text = "Pre-Orden";
            this.btnPreOrden.UseVisualStyleBackColor = false;
            this.btnPreOrden.Click += new System.EventHandler(this.button1_Click);
            // 
            // WFPreselector
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(829, 619);
            this.ControlBox = false;
            this.Controls.Add(this.btnPreOrden);
            this.Controls.Add(this.lupita1);
            this.Controls.Add(this.lupita2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbConsulta);
            this.Controls.Add(this.btnContinuar);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.dgvArticulos);
            this.Controls.Add(this.pnlArticulos);
            this.Controls.Add(this.pnlOrigen);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lbOrigen);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.tbBuscador2);
            this.Controls.Add(this.lbBuscador2);
            this.Controls.Add(this.tbBuscador1);
            this.Controls.Add(this.lbBuscador1);
            this.Controls.Add(this.btnConsulta);
            this.Controls.Add(this.btnArchivo);
            this.Controls.Add(this.btnLibre);
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "WFPreselector";
            this.Text = "WFPreselector";
            this.Load += new System.EventHandler(this.WFPreselector_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.atajosForm);
            ((System.ComponentModel.ISupportInitialize)(this.dgvArticulos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lupita2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lupita1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnLibre;
        private System.Windows.Forms.Button btnArchivo;
        private System.Windows.Forms.Button btnConsulta;
        private System.Windows.Forms.Label lbBuscador1;
        private System.Windows.Forms.TextBox tbBuscador1;
        private System.Windows.Forms.TextBox tbBuscador2;
        private System.Windows.Forms.Label lbBuscador2;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Label lbOrigen;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel pnlOrigen;
        private System.Windows.Forms.Panel pnlArticulos;
        private System.Windows.Forms.DataGridView dgvArticulos;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnContinuar;
        private System.Windows.Forms.TextBox tbConsulta;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox lupita2;
        private System.Windows.Forms.PictureBox lupita1;
        private System.Windows.Forms.Button btnPreOrden;
    }
}