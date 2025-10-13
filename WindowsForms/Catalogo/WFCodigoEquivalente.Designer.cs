namespace WindowsForms.Catalogo
{
    partial class WFCodigoEquivalente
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tbNo = new System.Windows.Forms.TextBox();
            this.tbCodigoEquivalente = new System.Windows.Forms.TextBox();
            this.dgvCodigoEquivalentes = new System.Windows.Forms.DataGridView();
            this.labelNo = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnQuitar = new System.Windows.Forms.Button();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.proveedorErrores = new System.Windows.Forms.ErrorProvider(this.components);
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.tbCantidadVenta = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCodigoEquivalentes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.proveedorErrores)).BeginInit();
            this.SuspendLayout();
            // 
            // tbNo
            // 
            this.tbNo.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbNo.Location = new System.Drawing.Point(12, 28);
            this.tbNo.Name = "tbNo";
            this.tbNo.Size = new System.Drawing.Size(75, 23);
            this.tbNo.TabIndex = 0;
            // 
            // tbCodigoEquivalente
            // 
            this.tbCodigoEquivalente.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbCodigoEquivalente.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbCodigoEquivalente.Location = new System.Drawing.Point(115, 28);
            this.tbCodigoEquivalente.MaxLength = 36;
            this.tbCodigoEquivalente.Name = "tbCodigoEquivalente";
            this.tbCodigoEquivalente.Size = new System.Drawing.Size(350, 23);
            this.tbCodigoEquivalente.TabIndex = 1;
            this.tbCodigoEquivalente.TextChanged += new System.EventHandler(this.validaCampo);
            this.tbCodigoEquivalente.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tbCodigoEquivalenteKeyDown);
            this.tbCodigoEquivalente.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbCodigoEquivalente_KeyPress);
            this.tbCodigoEquivalente.Leave += new System.EventHandler(this.tbCodigoEquivalenteLeave);
            // 
            // dgvCodigoEquivalentes
            // 
            this.dgvCodigoEquivalentes.AllowUserToAddRows = false;
            this.dgvCodigoEquivalentes.AllowUserToDeleteRows = false;
            this.dgvCodigoEquivalentes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCodigoEquivalentes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvCodigoEquivalentes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.HotTrack;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvCodigoEquivalentes.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgvCodigoEquivalentes.EnableHeadersVisualStyles = false;
            this.dgvCodigoEquivalentes.Location = new System.Drawing.Point(12, 54);
            this.dgvCodigoEquivalentes.Name = "dgvCodigoEquivalentes";
            this.dgvCodigoEquivalentes.ReadOnly = true;
            this.dgvCodigoEquivalentes.Size = new System.Drawing.Size(730, 215);
            this.dgvCodigoEquivalentes.TabIndex = 5;
            this.dgvCodigoEquivalentes.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCodigoEquivalentes_CellDoubleClick);
            this.dgvCodigoEquivalentes.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvCodigoEquivalentes_CellEnter);
            // 
            // labelNo
            // 
            this.labelNo.AutoSize = true;
            this.labelNo.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNo.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.labelNo.Location = new System.Drawing.Point(10, 12);
            this.labelNo.Name = "labelNo";
            this.labelNo.Size = new System.Drawing.Size(25, 16);
            this.labelNo.TabIndex = 6;
            this.labelNo.Text = "No";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label2.Location = new System.Drawing.Point(112, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(131, 16);
            this.label2.TabIndex = 7;
            this.label2.Text = "Código Equivalente";
            // 
            // btnQuitar
            // 
            this.btnQuitar.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnQuitar.BackgroundImage = global::WindowsForms.Properties.Resources.iconoEliminar;
            this.btnQuitar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnQuitar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnQuitar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuitar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnQuitar.Location = new System.Drawing.Point(684, 23);
            this.btnQuitar.Name = "btnQuitar";
            this.btnQuitar.Size = new System.Drawing.Size(26, 25);
            this.btnQuitar.TabIndex = 4;
            this.btnQuitar.Text = "✗";
            this.btnQuitar.UseVisualStyleBackColor = false;
            this.btnQuitar.Click += new System.EventHandler(this.btnQuitar_Click_1);
            // 
            // btnAgregar
            // 
            this.btnAgregar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnAgregar.BackgroundImage = global::WindowsForms.Properties.Resources.iconoAgregar;
            this.btnAgregar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAgregar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnAgregar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnAgregar.Location = new System.Drawing.Point(651, 23);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(26, 25);
            this.btnAgregar.TabIndex = 3;
            this.btnAgregar.UseVisualStyleBackColor = false;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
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
            this.btnLimpiar.FlatAppearance.BorderColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnLimpiar.Location = new System.Drawing.Point(716, 23);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(26, 25);
            this.btnLimpiar.TabIndex = 8;
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiarClick);
            // 
            // tbCantidadVenta
            // 
            this.tbCantidadVenta.Location = new System.Drawing.Point(496, 28);
            this.tbCantidadVenta.MaxLength = 5;
            this.tbCantidadVenta.Name = "tbCantidadVenta";
            this.tbCantidadVenta.Size = new System.Drawing.Size(100, 23);
            this.tbCantidadVenta.TabIndex = 2;
            this.tbCantidadVenta.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbCantidadVenta_KeyPress);
            this.tbCantidadVenta.Leave += new System.EventHandler(this.tbCantidadVenta_Leave);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(493, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(116, 16);
            this.label1.TabIndex = 10;
            this.label1.Text = "Cantidad A Venta";
            // 
            // WFCodigoEquivalente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(754, 286);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbCantidadVenta);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnQuitar);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.labelNo);
            this.Controls.Add(this.dgvCodigoEquivalentes);
            this.Controls.Add(this.tbCodigoEquivalente);
            this.Controls.Add(this.tbNo);
            this.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.KeyPreview = true;
            this.Name = "WFCodigoEquivalente";
            this.Text = "Código Equivalente";
            this.Load += new System.EventHandler(this.WFCodigoEquivalente_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.accionAtajos);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCodigoEquivalentes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.proveedorErrores)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }       

        #endregion

        private System.Windows.Forms.TextBox tbNo;
        private System.Windows.Forms.TextBox tbCodigoEquivalente;
        private System.Windows.Forms.DataGridView dgvCodigoEquivalentes;
        private System.Windows.Forms.Label labelNo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnQuitar;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.ErrorProvider proveedorErrores;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbCantidadVenta;
    }
}