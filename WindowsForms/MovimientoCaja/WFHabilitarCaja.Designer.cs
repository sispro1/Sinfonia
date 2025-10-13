namespace WindowsForms.MovimientoCaja
{
    partial class WFHabilitarCaja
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
            this.label1 = new System.Windows.Forms.Label();
            this.lbCaja = new System.Windows.Forms.Label();
            this.DGVDenominacion = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.lbTotal = new System.Windows.Forms.Label();
            this.tbObservaciones = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btnHabilitar = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.lbNoCaja = new System.Windows.Forms.Label();
            this.chkMorralla = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.DGVDenominacion)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(112, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nombre Caja:";
            // 
            // lbCaja
            // 
            this.lbCaja.AutoSize = true;
            this.lbCaja.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lbCaja.Location = new System.Drawing.Point(189, 21);
            this.lbCaja.Name = "lbCaja";
            this.lbCaja.Size = new System.Drawing.Size(13, 13);
            this.lbCaja.TabIndex = 1;
            this.lbCaja.Text = "--";
            // 
            // DGVDenominacion
            // 
            this.DGVDenominacion.AllowUserToAddRows = false;
            this.DGVDenominacion.AllowUserToDeleteRows = false;
            this.DGVDenominacion.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGVDenominacion.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.DGVDenominacion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.HotTrack;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.Desktop;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DGVDenominacion.DefaultCellStyle = dataGridViewCellStyle2;
            this.DGVDenominacion.EnableHeadersVisualStyles = false;
            this.DGVDenominacion.Location = new System.Drawing.Point(29, 70);
            this.DGVDenominacion.Name = "DGVDenominacion";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGVDenominacion.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.DGVDenominacion.Size = new System.Drawing.Size(371, 192);
            this.DGVDenominacion.TabIndex = 2;
            this.DGVDenominacion.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVDenominacion_Cell_Click);
            this.DGVDenominacion.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVDenominacion_End_Edit);
            this.DGVDenominacion.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.DGVDenominacion_Error);
            this.DGVDenominacion.SelectionChanged += new System.EventHandler(this.DGVDenominacion_Cursor_Changed);
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.label3.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label3.Location = new System.Drawing.Point(29, 354);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(371, 24);
            this.label3.TabIndex = 3;
            this.label3.Text = "Total: ";
            this.label3.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbTotal
            // 
            this.lbTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.lbTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lbTotal.Location = new System.Drawing.Point(29, 378);
            this.lbTotal.Name = "lbTotal";
            this.lbTotal.Size = new System.Drawing.Size(371, 24);
            this.lbTotal.TabIndex = 4;
            this.lbTotal.Text = "$0.00";
            this.lbTotal.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // tbObservaciones
            // 
            this.tbObservaciones.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbObservaciones.Location = new System.Drawing.Point(29, 289);
            this.tbObservaciones.Multiline = true;
            this.tbObservaciones.Name = "tbObservaciones";
            this.tbObservaciones.Size = new System.Drawing.Size(371, 56);
            this.tbObservaciones.TabIndex = 5;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label5.Location = new System.Drawing.Point(29, 270);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(78, 13);
            this.label5.TabIndex = 6;
            this.label5.Text = "Observaciones";
            // 
            // btnHabilitar
            // 
            this.btnHabilitar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnHabilitar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnHabilitar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHabilitar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnHabilitar.Location = new System.Drawing.Point(226, 417);
            this.btnHabilitar.Name = "btnHabilitar";
            this.btnHabilitar.Size = new System.Drawing.Size(75, 23);
            this.btnHabilitar.TabIndex = 7;
            this.btnHabilitar.Text = "Habilitar";
            this.btnHabilitar.UseVisualStyleBackColor = false;
            this.btnHabilitar.Click += new System.EventHandler(this.btnHabilitar_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.SystemColors.ControlLight;
            this.button2.FlatAppearance.BorderColor = System.Drawing.SystemColors.ControlDarkDark;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Location = new System.Drawing.Point(127, 417);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 8;
            this.button2.Text = "Salir";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label2.Location = new System.Drawing.Point(26, 21);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 13);
            this.label2.TabIndex = 9;
            this.label2.Text = "No. Caja: ";
            // 
            // lbNoCaja
            // 
            this.lbNoCaja.AutoSize = true;
            this.lbNoCaja.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lbNoCaja.Location = new System.Drawing.Point(80, 21);
            this.lbNoCaja.Name = "lbNoCaja";
            this.lbNoCaja.Size = new System.Drawing.Size(13, 13);
            this.lbNoCaja.TabIndex = 10;
            this.lbNoCaja.Text = "--";
            // 
            // chkMorralla
            // 
            this.chkMorralla.AutoSize = true;
            this.chkMorralla.BackColor = System.Drawing.SystemColors.Control;
            this.chkMorralla.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.chkMorralla.Location = new System.Drawing.Point(182, 47);
            this.chkMorralla.Name = "chkMorralla";
            this.chkMorralla.Size = new System.Drawing.Size(63, 17);
            this.chkMorralla.TabIndex = 11;
            this.chkMorralla.Text = "Morralla";
            this.chkMorralla.UseVisualStyleBackColor = false;
            this.chkMorralla.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // WFHabilitarCaja
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, 458);
            this.ControlBox = false;
            this.Controls.Add(this.chkMorralla);
            this.Controls.Add(this.lbNoCaja);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.btnHabilitar);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.tbObservaciones);
            this.Controls.Add(this.lbTotal);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.DGVDenominacion);
            this.Controls.Add(this.lbCaja);
            this.Controls.Add(this.label1);
            this.KeyPreview = true;
            this.Name = "WFHabilitarCaja";
            this.Text = "Habilitar Caja";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.accionAtajos);
            ((System.ComponentModel.ISupportInitialize)(this.DGVDenominacion)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void DGVDenominacion_Cursor_Changed(object sender, System.EventArgs e)
        {
            if (DGVDenominacion.CurrentCell != null)
                DGVDenominacion.CurrentCell = DGVDenominacion.Rows[DGVDenominacion.CurrentRow.Index].Cells[2];
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbCaja;
        private System.Windows.Forms.DataGridView DGVDenominacion;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lbTotal;
        private System.Windows.Forms.TextBox tbObservaciones;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnHabilitar;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbNoCaja;
        private System.Windows.Forms.CheckBox chkMorralla;
    }
}