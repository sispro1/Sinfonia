namespace WindowsForms.MovimientoCaja
{
    partial class WFVouchersSantander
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnReimprimir = new System.Windows.Forms.Button();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.dgvAjustes = new System.Windows.Forms.DataGridView();
            this.folioVenta = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.idTrans = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.monto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tarjeta = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nOperacion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nAutorizacion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cashback = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.costoservicio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cancelada = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.button2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAjustes)).BeginInit();
            this.SuspendLayout();
            // 
            // btnReimprimir
            // 
            this.btnReimprimir.BackColor = System.Drawing.SystemColors.Highlight;
            this.btnReimprimir.FlatAppearance.BorderColor = System.Drawing.SystemColors.ScrollBar;
            this.btnReimprimir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReimprimir.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReimprimir.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnReimprimir.Location = new System.Drawing.Point(69, 476);
            this.btnReimprimir.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnReimprimir.Name = "btnReimprimir";
            this.btnReimprimir.Size = new System.Drawing.Size(131, 38);
            this.btnReimprimir.TabIndex = 3;
            this.btnReimprimir.Text = "Reimprimir";
            this.btnReimprimir.UseVisualStyleBackColor = false;
            this.btnReimprimir.Click += new System.EventHandler(this.btnReimprimir_Click);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePicker1.Location = new System.Drawing.Point(48, 42);
            this.dateTimePicker1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(124, 22);
            this.dateTimePicker1.TabIndex = 5;
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePicker2.Location = new System.Drawing.Point(256, 42);
            this.dateTimePicker2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(124, 22);
            this.dateTimePicker2.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(67, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 16);
            this.label1.TabIndex = 7;
            this.label1.Text = "Fecha Inicio";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(281, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 16);
            this.label2.TabIndex = 8;
            this.label2.Text = "Fecha Final";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.Highlight;
            this.button1.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.button1.Location = new System.Drawing.Point(507, 34);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(89, 39);
            this.button1.TabIndex = 9;
            this.button1.Text = "Consultar";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // dgvAjustes
            // 
            this.dgvAjustes.AllowUserToAddRows = false;
            this.dgvAjustes.AllowUserToDeleteRows = false;
            this.dgvAjustes.AllowUserToResizeRows = false;
            this.dgvAjustes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAjustes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.folioVenta,
            this.idTrans,
            this.fecha,
            this.monto,
            this.tarjeta,
            this.nOperacion,
            this.nAutorizacion,
            this.cashback,
            this.costoservicio,
            this.cancelada});
            this.dgvAjustes.Location = new System.Drawing.Point(29, 95);
            this.dgvAjustes.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvAjustes.MultiSelect = false;
            this.dgvAjustes.Name = "dgvAjustes";
            this.dgvAjustes.ReadOnly = true;
            this.dgvAjustes.RowHeadersVisible = false;
            this.dgvAjustes.RowHeadersWidth = 51;
            this.dgvAjustes.RowTemplate.Height = 24;
            this.dgvAjustes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAjustes.Size = new System.Drawing.Size(755, 357);
            this.dgvAjustes.TabIndex = 10;
            this.dgvAjustes.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvAjustes_KeyDown);
            // 
            // folioVenta
            // 
            this.folioVenta.HeaderText = "Venta";
            this.folioVenta.MinimumWidth = 6;
            this.folioVenta.Name = "folioVenta";
            this.folioVenta.ReadOnly = true;
            this.folioVenta.Width = 80;
            // 
            // idTrans
            // 
            this.idTrans.HeaderText = "Transaccion";
            this.idTrans.MinimumWidth = 6;
            this.idTrans.Name = "idTrans";
            this.idTrans.ReadOnly = true;
            this.idTrans.Visible = false;
            this.idTrans.Width = 125;
            // 
            // fecha
            // 
            this.fecha.HeaderText = "Fecha";
            this.fecha.MinimumWidth = 6;
            this.fecha.Name = "fecha";
            this.fecha.ReadOnly = true;
            this.fecha.Width = 70;
            // 
            // monto
            // 
            dataGridViewCellStyle1.Format = "N2";
            dataGridViewCellStyle1.NullValue = null;
            this.monto.DefaultCellStyle = dataGridViewCellStyle1;
            this.monto.HeaderText = "Monto";
            this.monto.MinimumWidth = 6;
            this.monto.Name = "monto";
            this.monto.ReadOnly = true;
            this.monto.Width = 70;
            // 
            // tarjeta
            // 
            this.tarjeta.HeaderText = "Tarjeta";
            this.tarjeta.MinimumWidth = 6;
            this.tarjeta.Name = "tarjeta";
            this.tarjeta.ReadOnly = true;
            this.tarjeta.Width = 125;
            // 
            // nOperacion
            // 
            this.nOperacion.HeaderText = "NOperacion";
            this.nOperacion.MinimumWidth = 6;
            this.nOperacion.Name = "nOperacion";
            this.nOperacion.ReadOnly = true;
            this.nOperacion.Width = 125;
            // 
            // nAutorizacion
            // 
            this.nAutorizacion.HeaderText = "NAutorizacion";
            this.nAutorizacion.MinimumWidth = 6;
            this.nAutorizacion.Name = "nAutorizacion";
            this.nAutorizacion.ReadOnly = true;
            this.nAutorizacion.Width = 70;
            // 
            // cashback
            // 
            dataGridViewCellStyle2.Format = "N2";
            dataGridViewCellStyle2.NullValue = null;
            this.cashback.DefaultCellStyle = dataGridViewCellStyle2;
            this.cashback.HeaderText = "Cashback";
            this.cashback.MinimumWidth = 6;
            this.cashback.Name = "cashback";
            this.cashback.ReadOnly = true;
            this.cashback.Width = 70;
            // 
            // costoservicio
            // 
            dataGridViewCellStyle3.Format = "N2";
            dataGridViewCellStyle3.NullValue = null;
            this.costoservicio.DefaultCellStyle = dataGridViewCellStyle3;
            this.costoservicio.HeaderText = "CtoServicio";
            this.costoservicio.MinimumWidth = 6;
            this.costoservicio.Name = "costoservicio";
            this.costoservicio.ReadOnly = true;
            this.costoservicio.Width = 70;
            // 
            // cancelada
            // 
            this.cancelada.HeaderText = "Cancelada";
            this.cancelada.MinimumWidth = 6;
            this.cancelada.Name = "cancelada";
            this.cancelada.ReadOnly = true;
            this.cancelada.Visible = false;
            this.cancelada.Width = 125;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.button2.Location = new System.Drawing.Point(435, 476);
            this.button2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(188, 38);
            this.button2.TabIndex = 11;
            this.button2.Text = "Cancelar Transacción";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Visible = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // WFVouchersSantander
            // 
            this.AccessibleRole = System.Windows.Forms.AccessibleRole.Alert;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(821, 526);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.dgvAjustes);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dateTimePicker2);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.btnReimprimir);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "WFVouchersSantander";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reimpresion de Retiros";
            this.Load += new System.EventHandler(this.WFVouchersSantander_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAjustes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnReimprimir;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView dgvAjustes;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.DataGridViewTextBoxColumn folioVenta;
        private System.Windows.Forms.DataGridViewTextBoxColumn idTrans;
        private System.Windows.Forms.DataGridViewTextBoxColumn fecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn monto;
        private System.Windows.Forms.DataGridViewTextBoxColumn tarjeta;
        private System.Windows.Forms.DataGridViewTextBoxColumn nOperacion;
        private System.Windows.Forms.DataGridViewTextBoxColumn nAutorizacion;
        private System.Windows.Forms.DataGridViewTextBoxColumn cashback;
        private System.Windows.Forms.DataGridViewTextBoxColumn costoservicio;
        private System.Windows.Forms.DataGridViewTextBoxColumn cancelada;
    }
}