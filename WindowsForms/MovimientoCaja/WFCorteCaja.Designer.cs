namespace WindowsForms.MovimientoCaja
{
    partial class WFCorteCaja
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.lblRealizandoCorte = new System.Windows.Forms.Label();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnReimprimir = new System.Windows.Forms.Button();
            this.btnCorteCeros = new System.Windows.Forms.Button();
            this.btnChequeo = new System.Windows.Forms.Button();
            this.btnCorteTotal = new System.Windows.Forms.Button();
            this.lblTotalEfectivo = new System.Windows.Forms.Label();
            this.cmbCajas = new System.Windows.Forms.ComboBox();
            this.dgvResumenCorte = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.lblCajero = new System.Windows.Forms.Label();
            this.lblNoCaja = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResumenCorte)).BeginInit();
            this.SuspendLayout();
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiar.Location = new System.Drawing.Point(10, 571);
            this.btnLimpiar.Margin = new System.Windows.Forms.Padding(2);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(150, 30);
            this.btnLimpiar.TabIndex = 6;
            this.btnLimpiar.Text = "&Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // lblRealizandoCorte
            // 
            this.lblRealizandoCorte.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRealizandoCorte.Location = new System.Drawing.Point(185, 231);
            this.lblRealizandoCorte.Name = "lblRealizandoCorte";
            this.lblRealizandoCorte.Size = new System.Drawing.Size(130, 20);
            this.lblRealizandoCorte.TabIndex = 13;
            this.lblRealizandoCorte.Text = "Realizando Corte";
            this.lblRealizandoCorte.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblRealizandoCorte.Visible = false;
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(175, 203);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(150, 25);
            this.progressBar1.TabIndex = 12;
            this.progressBar1.Visible = false;
            // 
            // btnCancelar
            // 
            this.btnCancelar.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.Location = new System.Drawing.Point(322, 571);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(150, 30);
            this.btnCancelar.TabIndex = 8;
            this.btnCancelar.Text = "&Salir";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnReimprimir
            // 
            this.btnReimprimir.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReimprimir.Location = new System.Drawing.Point(166, 571);
            this.btnReimprimir.Name = "btnReimprimir";
            this.btnReimprimir.Size = new System.Drawing.Size(150, 30);
            this.btnReimprimir.TabIndex = 7;
            this.btnReimprimir.Text = "Re&imprimir";
            this.btnReimprimir.UseVisualStyleBackColor = true;
            this.btnReimprimir.Click += new System.EventHandler(this.btnReimprimir_Click);
            // 
            // btnCorteCeros
            // 
            this.btnCorteCeros.Enabled = false;
            this.btnCorteCeros.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCorteCeros.Location = new System.Drawing.Point(322, 536);
            this.btnCorteCeros.Name = "btnCorteCeros";
            this.btnCorteCeros.Size = new System.Drawing.Size(150, 30);
            this.btnCorteCeros.TabIndex = 5;
            this.btnCorteCeros.Text = "Corte en C&eros";
            this.btnCorteCeros.UseVisualStyleBackColor = true;
            this.btnCorteCeros.Click += new System.EventHandler(this.btnCorteCeros_Click);
            // 
            // btnChequeo
            // 
            this.btnChequeo.Enabled = false;
            this.btnChequeo.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChequeo.Location = new System.Drawing.Point(166, 537);
            this.btnChequeo.Name = "btnChequeo";
            this.btnChequeo.Size = new System.Drawing.Size(150, 30);
            this.btnChequeo.TabIndex = 3;
            this.btnChequeo.Text = "&Realizar Chequeo";
            this.btnChequeo.UseVisualStyleBackColor = true;
            this.btnChequeo.Click += new System.EventHandler(this.btnChequeo_Click);
            // 
            // btnCorteTotal
            // 
            this.btnCorteTotal.Enabled = false;
            this.btnCorteTotal.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCorteTotal.Location = new System.Drawing.Point(10, 536);
            this.btnCorteTotal.Name = "btnCorteTotal";
            this.btnCorteTotal.Size = new System.Drawing.Size(150, 30);
            this.btnCorteTotal.TabIndex = 4;
            this.btnCorteTotal.Text = "Realizar &Corte Total";
            this.btnCorteTotal.UseVisualStyleBackColor = true;
            this.btnCorteTotal.Click += new System.EventHandler(this.btnCorteTotal_Click);
            // 
            // lblTotalEfectivo
            // 
            this.lblTotalEfectivo.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalEfectivo.Location = new System.Drawing.Point(11, 501);
            this.lblTotalEfectivo.Name = "lblTotalEfectivo";
            this.lblTotalEfectivo.Size = new System.Drawing.Size(461, 25);
            this.lblTotalEfectivo.TabIndex = 14;
            this.lblTotalEfectivo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cmbCajas
            // 
            this.cmbCajas.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCajas.FormattingEnabled = true;
            this.cmbCajas.Location = new System.Drawing.Point(178, 36);
            this.cmbCajas.Name = "cmbCajas";
            this.cmbCajas.Size = new System.Drawing.Size(196, 26);
            this.cmbCajas.TabIndex = 1;
            // 
            // dgvResumenCorte
            // 
            this.dgvResumenCorte.AllowUserToAddRows = false;
            this.dgvResumenCorte.AllowUserToDeleteRows = false;
            this.dgvResumenCorte.AllowUserToResizeColumns = false;
            this.dgvResumenCorte.AllowUserToResizeRows = false;
            this.dgvResumenCorte.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvResumenCorte.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvResumenCorte.ColumnHeadersHeight = 35;
            this.dgvResumenCorte.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvResumenCorte.DefaultCellStyle = dataGridViewCellStyle5;
            this.dgvResumenCorte.EnableHeadersVisualStyles = false;
            this.dgvResumenCorte.Location = new System.Drawing.Point(12, 78);
            this.dgvResumenCorte.Name = "dgvResumenCorte";
            this.dgvResumenCorte.ReadOnly = true;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvResumenCorte.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dgvResumenCorte.RowTemplate.Height = 30;
            this.dgvResumenCorte.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvResumenCorte.Size = new System.Drawing.Size(460, 410);
            this.dgvResumenCorte.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(110, 18);
            this.label1.TabIndex = 11;
            this.label1.Text = "Corte de Caja:";
            // 
            // lblCajero
            // 
            this.lblCajero.AutoSize = true;
            this.lblCajero.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCajero.Location = new System.Drawing.Point(175, 9);
            this.lblCajero.Name = "lblCajero";
            this.lblCajero.Size = new System.Drawing.Size(55, 18);
            this.lblCajero.TabIndex = 10;
            this.lblCajero.Text = "Cajero";
            // 
            // lblNoCaja
            // 
            this.lblNoCaja.AutoSize = true;
            this.lblNoCaja.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNoCaja.Location = new System.Drawing.Point(12, 9);
            this.lblNoCaja.Name = "lblNoCaja";
            this.lblNoCaja.Size = new System.Drawing.Size(69, 18);
            this.lblNoCaja.TabIndex = 9;
            this.lblNoCaja.Text = "No. Caja";
            // 
            // WFCorteCaja
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 611);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.lblRealizandoCorte);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnReimprimir);
            this.Controls.Add(this.btnCorteCeros);
            this.Controls.Add(this.btnChequeo);
            this.Controls.Add(this.btnCorteTotal);
            this.Controls.Add(this.lblTotalEfectivo);
            this.Controls.Add(this.cmbCajas);
            this.Controls.Add(this.dgvResumenCorte);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblCajero);
            this.Controls.Add(this.lblNoCaja);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "WFCorteCaja";
            this.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Corte de Caja";
            this.Load += new System.EventHandler(this.WFCorteCaja_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.WFCorteCaja_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.dgvResumenCorte)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNoCaja;
        private System.Windows.Forms.Label lblCajero;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvResumenCorte;
        private System.Windows.Forms.ComboBox cmbCajas;
        private System.Windows.Forms.Label lblTotalEfectivo;
        private System.Windows.Forms.Button btnCorteTotal;
        private System.Windows.Forms.Button btnChequeo;
        private System.Windows.Forms.Button btnCorteCeros;
        private System.Windows.Forms.Button btnReimprimir;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label lblRealizandoCorte;
        private System.Windows.Forms.Button btnLimpiar;
    }
}