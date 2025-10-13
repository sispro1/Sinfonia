namespace WindowsForms.Catalogo
{
    partial class WFArticulosProveedor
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
            this.dgvPreciosAgrupador = new System.Windows.Forms.DataGridView();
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
            ((System.ComponentModel.ISupportInitialize)(this.dgvPreciosAgrupador)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvPreciosAgrupador
            // 
            this.dgvPreciosAgrupador.AllowUserToAddRows = false;
            this.dgvPreciosAgrupador.AllowUserToDeleteRows = false;
            this.dgvPreciosAgrupador.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPreciosAgrupador.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPreciosAgrupador.Location = new System.Drawing.Point(88, 68);
            this.dgvPreciosAgrupador.Name = "dgvPreciosAgrupador";
            this.dgvPreciosAgrupador.ReadOnly = true;
            this.dgvPreciosAgrupador.Size = new System.Drawing.Size(636, 265);
            this.dgvPreciosAgrupador.TabIndex = 21;
            // 
            // btnQuitar
            // 
            this.btnQuitar.Enabled = false;
            this.btnQuitar.Location = new System.Drawing.Point(698, 39);
            this.btnQuitar.Name = "btnQuitar";
            this.btnQuitar.Size = new System.Drawing.Size(26, 23);
            this.btnQuitar.TabIndex = 20;
            this.btnQuitar.Text = "✗";
            this.btnQuitar.UseVisualStyleBackColor = true;
            // 
            // btnAgregar
            // 
            this.btnAgregar.Enabled = false;
            this.btnAgregar.Location = new System.Drawing.Point(666, 39);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(26, 23);
            this.btnAgregar.TabIndex = 19;
            this.btnAgregar.Text = "✓";
            this.btnAgregar.UseVisualStyleBackColor = true;
            // 
            // tbCosto
            // 
            this.tbCosto.Location = new System.Drawing.Point(543, 41);
            this.tbCosto.Name = "tbCosto";
            this.tbCosto.Size = new System.Drawing.Size(117, 20);
            this.tbCosto.TabIndex = 18;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(540, 24);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(34, 13);
            this.label4.TabIndex = 17;
            this.label4.Text = "Costo";
            // 
            // tbNombreProveedor
            // 
            this.tbNombreProveedor.Location = new System.Drawing.Point(301, 41);
            this.tbNombreProveedor.Name = "tbNombreProveedor";
            this.tbNombreProveedor.Size = new System.Drawing.Size(223, 20);
            this.tbNombreProveedor.TabIndex = 16;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(298, 24);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(96, 13);
            this.label3.TabIndex = 15;
            this.label3.Text = "Nombre Proveedor";
            // 
            // tbClaveArticuloProveedor
            // 
            this.tbClaveArticuloProveedor.Location = new System.Drawing.Point(172, 41);
            this.tbClaveArticuloProveedor.Name = "tbClaveArticuloProveedor";
            this.tbClaveArticuloProveedor.Size = new System.Drawing.Size(111, 20);
            this.tbClaveArticuloProveedor.TabIndex = 14;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(169, 24);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(86, 13);
            this.label2.TabIndex = 13;
            this.label2.Text = "Clave Proveedor";
            // 
            // tbPrioridad
            // 
            this.tbPrioridad.Location = new System.Drawing.Point(88, 41);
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
            this.label5.Location = new System.Drawing.Point(96, 24);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(48, 13);
            this.label5.TabIndex = 22;
            this.label5.Text = "Prioridad";
            // 
            // WFArticulosProveedor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(850, 387);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.dgvPreciosAgrupador);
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
            this.Name = "WFArticulosProveedor";
            this.Text = "WFArticulosProveedor";
            ((System.ComponentModel.ISupportInitialize)(this.dgvPreciosAgrupador)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvPreciosAgrupador;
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
    }
}