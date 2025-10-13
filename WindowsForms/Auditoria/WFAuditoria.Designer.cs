using System.Drawing;

namespace WindowsForms.Auditoria
{
    partial class WFAuditoria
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
        /* private void InitializeComponent()
         {
             System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
             this.label1 = new System.Windows.Forms.Label();
             this.txtNombre = new System.Windows.Forms.TextBox();
             this.btnLimpiar = new System.Windows.Forms.Button();
             this.label5 = new System.Windows.Forms.Label();
             this.dgvArticulos = new System.Windows.Forms.DataGridView();
             this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
             this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
             this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
             this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
             this.label6 = new System.Windows.Forms.Label();
             this.lbCantidad = new System.Windows.Forms.Label();
             this.btnIniciar = new System.Windows.Forms.Button();
             this.label7 = new System.Windows.Forms.Label();
             this.pnlAlmacenes = new System.Windows.Forms.Panel();
             this.chkMerma = new System.Windows.Forms.CheckBox();
             this.chkMayoreo = new System.Windows.Forms.CheckBox();
             this.chkSuper = new System.Windows.Forms.CheckBox();
             this.lbFamilias = new System.Windows.Forms.ListBox();
             this.btnAgregarFamilia = new System.Windows.Forms.Button();
             this.label8 = new System.Windows.Forms.Label();
             this.checkBox1 = new System.Windows.Forms.CheckBox();
             this.lblTotalFamilias = new System.Windows.Forms.Label();
             this.gridArticulos = new System.Windows.Forms.Panel();
             this.groupBox1 = new System.Windows.Forms.GroupBox();
             this.label9 = new System.Windows.Forms.Label();
             this.groupBox2 = new System.Windows.Forms.GroupBox();
             this.cmbClave = new System.Windows.Forms.ComboBox();
             this.chkSuperMascota = new System.Windows.Forms.CheckBox();
             this.chkMayoreoMascota = new System.Windows.Forms.CheckBox();
             ((System.ComponentModel.ISupportInitialize)(this.dgvArticulos)).BeginInit();
             this.pnlAlmacenes.SuspendLayout();
             this.gridArticulos.SuspendLayout();
             this.groupBox1.SuspendLayout();
             this.groupBox2.SuspendLayout();
             this.SuspendLayout();
             // 
             // label1
             // 
             this.label1.AutoSize = true;
             this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
             this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
             this.label1.Location = new System.Drawing.Point(6, 18);
             this.label1.Name = "label1";
             this.label1.Size = new System.Drawing.Size(57, 16);
             this.label1.TabIndex = 0;
             this.label1.Text = "Nombre";
             // 
             // txtNombre
             // 
             this.txtNombre.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
             this.txtNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
             this.txtNombre.Location = new System.Drawing.Point(9, 34);
             this.txtNombre.Name = "txtNombre";
             this.txtNombre.ReadOnly = true;
             this.txtNombre.Size = new System.Drawing.Size(270, 24);
             this.txtNombre.TabIndex = 1;
             // 
             // btnLimpiar
             // 
             this.btnLimpiar.BackColor = System.Drawing.SystemColors.HotTrack;
             this.btnLimpiar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
             this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
             this.btnLimpiar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
             this.btnLimpiar.ForeColor = System.Drawing.SystemColors.HighlightText;
             this.btnLimpiar.Location = new System.Drawing.Point(361, 210);
             this.btnLimpiar.Name = "btnLimpiar";
             this.btnLimpiar.Size = new System.Drawing.Size(100, 31);
             this.btnLimpiar.TabIndex = 9;
             this.btnLimpiar.Text = "Limpiar";
             this.btnLimpiar.UseVisualStyleBackColor = false;
             this.btnLimpiar.Visible = false;
             this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
             // 
             // label5
             // 
             this.label5.AutoSize = true;
             this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
             this.label5.ForeColor = System.Drawing.SystemColors.HotTrack;
             this.label5.Location = new System.Drawing.Point(13, 9);
             this.label5.Name = "label5";
             this.label5.Size = new System.Drawing.Size(59, 16);
             this.label5.TabIndex = 10;
             this.label5.Text = "Artículos";
             // 
             // dgvArticulos
             // 
             this.dgvArticulos.AllowUserToAddRows = false;
             this.dgvArticulos.AllowUserToDeleteRows = false;
             this.dgvArticulos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
             dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
             dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
             dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
             dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.HighlightText;
             dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
             dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
             dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
             this.dgvArticulos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
             this.dgvArticulos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
             this.dgvArticulos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
             this.Column1,
             this.Column2,
             this.Column3,
             this.Column4});
             this.dgvArticulos.EnableHeadersVisualStyles = false;
             this.dgvArticulos.Location = new System.Drawing.Point(15, 30);
             this.dgvArticulos.Name = "dgvArticulos";
             this.dgvArticulos.ReadOnly = true;
             this.dgvArticulos.RowHeadersVisible = false;
             this.dgvArticulos.Size = new System.Drawing.Size(748, 259);
             this.dgvArticulos.TabIndex = 11;
             // 
             // Column1
             // 
             this.Column1.HeaderText = "Falilia";
             this.Column1.Name = "Column1";
             this.Column1.ReadOnly = true;
             // 
             // Column2
             // 
             this.Column2.HeaderText = "Clave";
             this.Column2.Name = "Column2";
             this.Column2.ReadOnly = true;
             // 
             // Column3
             // 
             this.Column3.HeaderText = "Descripción";
             this.Column3.Name = "Column3";
             this.Column3.ReadOnly = true;
             // 
             // Column4
             // 
             this.Column4.HeaderText = "ID";
             this.Column4.Name = "Column4";
             this.Column4.ReadOnly = true;
             this.Column4.Visible = false;
             // 
             // label6
             // 
             this.label6.AutoSize = true;
             this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
             this.label6.ForeColor = System.Drawing.SystemColors.HotTrack;
             this.label6.Location = new System.Drawing.Point(12, 59);
             this.label6.Name = "label6";
             this.label6.Size = new System.Drawing.Size(118, 16);
             this.label6.TabIndex = 12;
             this.label6.Text = "Productos en total:";
             // 
             // lbCantidad
             // 
             this.lbCantidad.AutoSize = true;
             this.lbCantidad.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
             this.lbCantidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
             this.lbCantidad.Location = new System.Drawing.Point(151, 60);
             this.lbCantidad.Name = "lbCantidad";
             this.lbCantidad.Size = new System.Drawing.Size(16, 16);
             this.lbCantidad.TabIndex = 13;
             this.lbCantidad.Text = "--";
             // 
             // btnIniciar
             // 
             this.btnIniciar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
             this.btnIniciar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
             this.btnIniciar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
             this.btnIniciar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
             this.btnIniciar.ForeColor = System.Drawing.SystemColors.HighlightText;
             this.btnIniciar.Location = new System.Drawing.Point(361, 253);
             this.btnIniciar.Name = "btnIniciar";
             this.btnIniciar.Size = new System.Drawing.Size(100, 30);
             this.btnIniciar.TabIndex = 14;
             this.btnIniciar.Text = "Generar";
             this.btnIniciar.UseVisualStyleBackColor = false;
             this.btnIniciar.Click += new System.EventHandler(this.btnIniciar_Click);
             // 
             // label7
             // 
             this.label7.AutoSize = true;
             this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
             this.label7.ForeColor = System.Drawing.SystemColors.HotTrack;
             this.label7.Location = new System.Drawing.Point(7, 130);
             this.label7.Name = "label7";
             this.label7.Size = new System.Drawing.Size(59, 16);
             this.label7.TabIndex = 30;
             this.label7.Text = "Familias";
             // 
             // pnlAlmacenes
             // 
             this.pnlAlmacenes.Controls.Add(this.chkMerma);
             this.pnlAlmacenes.Controls.Add(this.chkMayoreo);
             this.pnlAlmacenes.Controls.Add(this.chkSuper);
             this.pnlAlmacenes.Location = new System.Drawing.Point(10, 80);
             this.pnlAlmacenes.Name = "pnlAlmacenes";
             this.pnlAlmacenes.Size = new System.Drawing.Size(411, 47);
             this.pnlAlmacenes.TabIndex = 3;
             // 
             // chkMerma
             // 
             this.chkMerma.AutoSize = true;
             this.chkMerma.Location = new System.Drawing.Point(215, 2);
             this.chkMerma.Name = "chkMerma";
             this.chkMerma.Size = new System.Drawing.Size(69, 20);
             this.chkMerma.TabIndex = 3;
             this.chkMerma.Text = "Merma";
             this.chkMerma.UseVisualStyleBackColor = true;
             // 
             // chkMayoreo
             // 
             this.chkMayoreo.AutoSize = true;
             this.chkMayoreo.Location = new System.Drawing.Point(112, 2);
             this.chkMayoreo.Name = "chkMayoreo";
             this.chkMayoreo.Size = new System.Drawing.Size(81, 20);
             this.chkMayoreo.TabIndex = 2;
             this.chkMayoreo.Text = "Mayoreo";
             this.chkMayoreo.UseVisualStyleBackColor = true;
             // 
             // chkSuper
             // 
             this.chkSuper.AutoSize = true;
             this.chkSuper.Location = new System.Drawing.Point(3, 1);
             this.chkSuper.Name = "chkSuper";
             this.chkSuper.Size = new System.Drawing.Size(63, 20);
             this.chkSuper.TabIndex = 1;
             this.chkSuper.Text = "Super";
             this.chkSuper.UseVisualStyleBackColor = true;
             // 
             // lbFamilias
             // 
             this.lbFamilias.FormattingEnabled = true;
             this.lbFamilias.Location = new System.Drawing.Point(467, 20);
             this.lbFamilias.Name = "lbFamilias";
             this.lbFamilias.Size = new System.Drawing.Size(321, 264);
             this.lbFamilias.TabIndex = 32;
             this.lbFamilias.SelectedIndexChanged += new System.EventHandler(this.lbFamilias_SelectedIndexChanged);
             // 
             // btnAgregarFamilia
             // 
             this.btnAgregarFamilia.BackColor = System.Drawing.SystemColors.HotTrack;
             this.btnAgregarFamilia.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
             this.btnAgregarFamilia.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
             this.btnAgregarFamilia.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
             this.btnAgregarFamilia.ForeColor = System.Drawing.SystemColors.HighlightText;
             this.btnAgregarFamilia.Location = new System.Drawing.Point(351, 149);
             this.btnAgregarFamilia.Name = "btnAgregarFamilia";
             this.btnAgregarFamilia.Size = new System.Drawing.Size(75, 26);
             this.btnAgregarFamilia.TabIndex = 11;
             this.btnAgregarFamilia.Text = "Agregar";
             this.btnAgregarFamilia.UseVisualStyleBackColor = false;
             this.btnAgregarFamilia.Click += new System.EventHandler(this.btnAgregarFamilia_Click);
             // 
             // label8
             // 
             this.label8.AutoSize = true;
             this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
             this.label8.ForeColor = System.Drawing.SystemColors.HotTrack;
             this.label8.Location = new System.Drawing.Point(6, 61);
             this.label8.Name = "label8";
             this.label8.Size = new System.Drawing.Size(76, 16);
             this.label8.TabIndex = 34;
             this.label8.Text = "Almacenes";
             // 
             // checkBox1
             // 
             this.checkBox1.Location = new System.Drawing.Point(0, 0);
             this.checkBox1.Name = "checkBox1";
             this.checkBox1.Size = new System.Drawing.Size(104, 24);
             this.checkBox1.TabIndex = 0;
             // 
             // lblTotalFamilias
             // 
             this.lblTotalFamilias.AutoSize = true;
             this.lblTotalFamilias.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
             this.lblTotalFamilias.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
             this.lblTotalFamilias.Location = new System.Drawing.Point(151, 21);
             this.lblTotalFamilias.Name = "lblTotalFamilias";
             this.lblTotalFamilias.Size = new System.Drawing.Size(16, 16);
             this.lblTotalFamilias.TabIndex = 36;
             this.lblTotalFamilias.Text = "--";
             // 
             // gridArticulos
             // 
             this.gridArticulos.Controls.Add(this.dgvArticulos);
             this.gridArticulos.Controls.Add(this.label5);
             this.gridArticulos.Location = new System.Drawing.Point(2, 289);
             this.gridArticulos.Name = "gridArticulos";
             this.gridArticulos.Size = new System.Drawing.Size(786, 295);
             this.gridArticulos.TabIndex = 42;
             // 
             // groupBox1
             // 
             this.groupBox1.Controls.Add(this.label9);
             this.groupBox1.Controls.Add(this.label6);
             this.groupBox1.Controls.Add(this.lbCantidad);
             this.groupBox1.Controls.Add(this.lblTotalFamilias);
             this.groupBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
             this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
             this.groupBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
             this.groupBox1.Location = new System.Drawing.Point(17, 196);
             this.groupBox1.Name = "groupBox1";
             this.groupBox1.Size = new System.Drawing.Size(314, 87);
             this.groupBox1.TabIndex = 43;
             this.groupBox1.TabStop = false;
             this.groupBox1.Text = "Resumen";
             // 
             // label9
             // 
             this.label9.AutoSize = true;
             this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
             this.label9.ForeColor = System.Drawing.SystemColors.HotTrack;
             this.label9.Location = new System.Drawing.Point(26, 21);
             this.label9.Name = "label9";
             this.label9.Size = new System.Drawing.Size(108, 16);
             this.label9.TabIndex = 35;
             this.label9.Text = "Familias en total:";
             // 
             // groupBox2
             // 
             this.groupBox2.Controls.Add(this.chkMayoreoMascota);
             this.groupBox2.Controls.Add(this.chkSuperMascota);
             this.groupBox2.Controls.Add(this.cmbClave);
             this.groupBox2.Controls.Add(this.label1);
             this.groupBox2.Controls.Add(this.txtNombre);
             this.groupBox2.Controls.Add(this.label7);
             this.groupBox2.Controls.Add(this.pnlAlmacenes);
             this.groupBox2.Controls.Add(this.label8);
             this.groupBox2.Controls.Add(this.btnAgregarFamilia);
             this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
             this.groupBox2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
             this.groupBox2.Location = new System.Drawing.Point(17, 13);
             this.groupBox2.Name = "groupBox2";
             this.groupBox2.Size = new System.Drawing.Size(436, 177);
             this.groupBox2.TabIndex = 44;
             this.groupBox2.TabStop = false;
             this.groupBox2.Text = "Datos auditoría";
             // 
             // cmbClave
             // 
             this.cmbClave.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
             this.cmbClave.FormattingEnabled = true;
             this.cmbClave.Location = new System.Drawing.Point(9, 149);
             this.cmbClave.Name = "cmbClave";
             this.cmbClave.Size = new System.Drawing.Size(336, 24);
             this.cmbClave.TabIndex = 35;
             // 
             // chkSuperMascota
             // 
             this.chkSuperMascota.AutoSize = true;
             this.chkSuperMascota.Location = new System.Drawing.Point(13, 106);
             this.chkSuperMascota.Name = "chkSuperMascota";
             this.chkSuperMascota.Size = new System.Drawing.Size(122, 20);
             this.chkSuperMascota.TabIndex = 36;
             this.chkSuperMascota.Text = "Super_Mascota";
             this.chkSuperMascota.UseVisualStyleBackColor = true;
             // 
             // chkMayoreoMascota
             // 
             this.chkMayoreoMascota.AutoSize = true;
             this.chkMayoreoMascota.Location = new System.Drawing.Point(178, 106);
             this.chkMayoreoMascota.Name = "chkMayoreoMascota";
             this.chkMayoreoMascota.Size = new System.Drawing.Size(147, 20);
             this.chkMayoreoMascota.TabIndex = 37;
             this.chkMayoreoMascota.Text = "Mayoreo_Mascotas";
             this.chkMayoreoMascota.UseVisualStyleBackColor = true;
             // 
             // WFAuditoria
             // 
             this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
             this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
             this.AutoSize = true;
             this.ClientSize = new System.Drawing.Size(792, 587);
             this.Controls.Add(this.groupBox2);
             this.Controls.Add(this.groupBox1);
             this.Controls.Add(this.btnIniciar);
             this.Controls.Add(this.gridArticulos);
             this.Controls.Add(this.btnLimpiar);
             this.Controls.Add(this.lbFamilias);
             this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
             this.KeyPreview = true;
             this.MaximizeBox = false;
             this.MinimizeBox = false;
             this.Name = "WFAuditoria";
             this.Text = "Auditoría";
             this.Load += new System.EventHandler(this.WFAuditoria_Load);
             ((System.ComponentModel.ISupportInitialize)(this.dgvArticulos)).EndInit();
             this.pnlAlmacenes.ResumeLayout(false);
             this.pnlAlmacenes.PerformLayout();
             this.gridArticulos.ResumeLayout(false);
             this.gridArticulos.PerformLayout();
             this.groupBox1.ResumeLayout(false);
             this.groupBox1.PerformLayout();
             this.groupBox2.ResumeLayout(false);
             this.groupBox2.PerformLayout();
             this.ResumeLayout(false);

         }
        */

        #endregion

        /*private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView dgvArticulos;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lbCantidad;
        private System.Windows.Forms.Button btnIniciar;
		private System.Windows.Forms.Label label7;
		private System.Windows.Forms.Panel pnlAlmacenes;
		private System.Windows.Forms.ListBox lbFamilias;
		private System.Windows.Forms.Button btnAgregarFamilia;
		private System.Windows.Forms.Label label8;
		private System.Windows.Forms.CheckBox checkBox1;
		private System.Windows.Forms.Label lblTotalFamilias;
		private System.Windows.Forms.Panel gridArticulos;
		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.Label label9;
		private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.CheckBox chkSuper;
        private System.Windows.Forms.CheckBox chkMayoreo;
        private System.Windows.Forms.CheckBox chkMerma;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.ComboBox cmbClave;
        private System.Windows.Forms.CheckBox chkMayoreoMascota;
        private System.Windows.Forms.CheckBox chkSuperMascota;
        */

    }
}