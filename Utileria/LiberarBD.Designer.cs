namespace Utileria
{
    partial class LiberarBD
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.gbBD = new System.Windows.Forms.GroupBox();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.txtDat = new System.Windows.Forms.TextBox();
            this.txtAS = new System.Windows.Forms.TextBox();
            this.txtNom = new System.Windows.Forms.TextBox();
            this.cmdLiberarBD = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.gbMon = new System.Windows.Forms.GroupBox();
            this.dgwMonitoreo = new System.Windows.Forms.DataGridView();
            this.tbl = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.reg = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mbu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mbsu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mbt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmdLiberarMon = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.gbBD.SuspendLayout();
            this.gbMon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgwMonitoreo)).BeginInit();
            this.SuspendLayout();
            // 
            // gbBD
            // 
            this.gbBD.BackColor = System.Drawing.SystemColors.Control;
            this.gbBD.Controls.Add(this.txtLog);
            this.gbBD.Controls.Add(this.txtDat);
            this.gbBD.Controls.Add(this.txtAS);
            this.gbBD.Controls.Add(this.txtNom);
            this.gbBD.Controls.Add(this.cmdLiberarBD);
            this.gbBD.Controls.Add(this.label4);
            this.gbBD.Controls.Add(this.label3);
            this.gbBD.Controls.Add(this.label2);
            this.gbBD.Controls.Add(this.label1);
            this.gbBD.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbBD.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.gbBD.Location = new System.Drawing.Point(12, 12);
            this.gbBD.Name = "gbBD";
            this.gbBD.Size = new System.Drawing.Size(329, 259);
            this.gbBD.TabIndex = 0;
            this.gbBD.TabStop = false;
            this.gbBD.Text = "Base De Datos";
            // 
            // txtLog
            // 
            this.txtLog.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLog.Location = new System.Drawing.Point(107, 163);
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.Size = new System.Drawing.Size(200, 26);
            this.txtLog.TabIndex = 8;
            // 
            // txtDat
            // 
            this.txtDat.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDat.Location = new System.Drawing.Point(107, 121);
            this.txtDat.Name = "txtDat";
            this.txtDat.ReadOnly = true;
            this.txtDat.Size = new System.Drawing.Size(200, 26);
            this.txtDat.TabIndex = 7;
            // 
            // txtAS
            // 
            this.txtAS.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAS.Location = new System.Drawing.Point(107, 77);
            this.txtAS.Name = "txtAS";
            this.txtAS.ReadOnly = true;
            this.txtAS.Size = new System.Drawing.Size(200, 26);
            this.txtAS.TabIndex = 6;
            // 
            // txtNom
            // 
            this.txtNom.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNom.Location = new System.Drawing.Point(107, 37);
            this.txtNom.Name = "txtNom";
            this.txtNom.ReadOnly = true;
            this.txtNom.Size = new System.Drawing.Size(200, 26);
            this.txtNom.TabIndex = 5;
            // 
            // cmdLiberarBD
            // 
            this.cmdLiberarBD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.cmdLiberarBD.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.cmdLiberarBD.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdLiberarBD.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdLiberarBD.ForeColor = System.Drawing.SystemColors.Window;
            this.cmdLiberarBD.Location = new System.Drawing.Point(157, 204);
            this.cmdLiberarBD.Name = "cmdLiberarBD";
            this.cmdLiberarBD.Size = new System.Drawing.Size(150, 40);
            this.cmdLiberarBD.TabIndex = 4;
            this.cmdLiberarBD.Text = "Liberar BD";
            this.cmdLiberarBD.UseVisualStyleBackColor = false;
            this.cmdLiberarBD.Click += new System.EventHandler(this.cmdLiberarBD_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(16, 166);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(35, 18);
            this.label4.TabIndex = 3;
            this.label4.Text = "Log";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(16, 124);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(50, 18);
            this.label3.TabIndex = 2;
            this.label3.Text = "Datos";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(16, 80);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(88, 18);
            this.label2.TabIndex = 1;
            this.label2.Text = "Auto Shrink";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(16, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nombre";
            // 
            // gbMon
            // 
            this.gbMon.Controls.Add(this.dgwMonitoreo);
            this.gbMon.Controls.Add(this.cmdLiberarMon);
            this.gbMon.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbMon.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.gbMon.Location = new System.Drawing.Point(12, 282);
            this.gbMon.Name = "gbMon";
            this.gbMon.Size = new System.Drawing.Size(774, 248);
            this.gbMon.TabIndex = 1;
            this.gbMon.TabStop = false;
            this.gbMon.Text = "Monitoreo";
            // 
            // dgwMonitoreo
            // 
            this.dgwMonitoreo.AllowUserToAddRows = false;
            this.dgwMonitoreo.AllowUserToDeleteRows = false;
            this.dgwMonitoreo.AllowUserToResizeColumns = false;
            this.dgwMonitoreo.AllowUserToResizeRows = false;
            this.dgwMonitoreo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.dgwMonitoreo.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            this.dgwMonitoreo.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgwMonitoreo.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgwMonitoreo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgwMonitoreo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.tbl,
            this.reg,
            this.mbu,
            this.mbsu,
            this.mbt});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.HotTrack;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.HotTrack;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgwMonitoreo.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgwMonitoreo.EnableHeadersVisualStyles = false;
            this.dgwMonitoreo.Location = new System.Drawing.Point(15, 28);
            this.dgwMonitoreo.Name = "dgwMonitoreo";
            this.dgwMonitoreo.ReadOnly = true;
            this.dgwMonitoreo.ScrollBars = System.Windows.Forms.ScrollBars.Horizontal;
            this.dgwMonitoreo.Size = new System.Drawing.Size(741, 150);
            this.dgwMonitoreo.TabIndex = 1;
            // 
            // tbl
            // 
            this.tbl.HeaderText = "Tabla";
            this.tbl.Name = "tbl";
            this.tbl.ReadOnly = true;
            this.tbl.Width = 79;
            // 
            // reg
            // 
            this.reg.HeaderText = "Registros";
            this.reg.Name = "reg";
            this.reg.ReadOnly = true;
            this.reg.Width = 116;
            // 
            // mbu
            // 
            this.mbu.HeaderText = "MB Usados";
            this.mbu.Name = "mbu";
            this.mbu.ReadOnly = true;
            this.mbu.Width = 132;
            // 
            // mbsu
            // 
            this.mbsu.HeaderText = "MB Sin Uso";
            this.mbsu.Name = "mbsu";
            this.mbsu.ReadOnly = true;
            this.mbsu.Width = 133;
            // 
            // mbt
            // 
            this.mbt.HeaderText = "Total MB";
            this.mbt.Name = "mbt";
            this.mbt.ReadOnly = true;
            this.mbt.Width = 107;
            // 
            // cmdLiberarMon
            // 
            this.cmdLiberarMon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.cmdLiberarMon.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.cmdLiberarMon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdLiberarMon.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdLiberarMon.ForeColor = System.Drawing.SystemColors.Window;
            this.cmdLiberarMon.Location = new System.Drawing.Point(606, 195);
            this.cmdLiberarMon.Name = "cmdLiberarMon";
            this.cmdLiberarMon.Size = new System.Drawing.Size(150, 40);
            this.cmdLiberarMon.TabIndex = 0;
            this.cmdLiberarMon.Text = "Liberar Monitoreo";
            this.cmdLiberarMon.UseVisualStyleBackColor = false;
            this.cmdLiberarMon.Click += new System.EventHandler(this.cmdLiberarMon_Click);
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Red;
            this.label5.Location = new System.Drawing.Point(365, 70);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(421, 216);
            this.label5.TabIndex = 2;
            this.label5.Text = "AL UTILIZAR ESTAS HERRAMIENTAS REALIZA UN RESPALDO PREVIAMENTE Y SIN NINGÚN USUAR" +
    "IO UTILIZANDO EL SISTEMA O LA BASE DE DATOS Y CON TIEMPO SUFICIENTE PARA VERIFIC" +
    "AR LA CORRECTA LIBERACIÓN";
            this.label5.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Arial", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Red;
            this.label6.Location = new System.Drawing.Point(364, 23);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(422, 34);
            this.label6.TabIndex = 3;
            this.label6.Text = "ADVERTENCIA";
            this.label6.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // LiberarBD
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 543);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.gbMon);
            this.Controls.Add(this.gbBD);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LiberarBD";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Liberar Base De Datos";
            this.Load += new System.EventHandler(this.LiberarBD_Load);
            this.gbBD.ResumeLayout(false);
            this.gbBD.PerformLayout();
            this.gbMon.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgwMonitoreo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbBD;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.TextBox txtDat;
        private System.Windows.Forms.TextBox txtAS;
        private System.Windows.Forms.TextBox txtNom;
        private System.Windows.Forms.Button cmdLiberarBD;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gbMon;
        private System.Windows.Forms.Button cmdLiberarMon;
        private System.Windows.Forms.DataGridView dgwMonitoreo;
        private System.Windows.Forms.DataGridViewTextBoxColumn tbl;
        private System.Windows.Forms.DataGridViewTextBoxColumn reg;
        private System.Windows.Forms.DataGridViewTextBoxColumn mbu;
        private System.Windows.Forms.DataGridViewTextBoxColumn mbsu;
        private System.Windows.Forms.DataGridViewTextBoxColumn mbt;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
    }
}