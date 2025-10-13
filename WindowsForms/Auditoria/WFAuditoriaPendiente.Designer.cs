using System.Drawing;

namespace WindowsForms.Auditoria
{
    partial class WFAuditoriaPendiente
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
			this.dgvAuditorias = new System.Windows.Forms.DataGridView();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.lblProgressBar = new System.Windows.Forms.Label();
			this.ptbQr = new System.Windows.Forms.PictureBox();
			this.txtClaveSincronizacion = new System.Windows.Forms.TextBox();
			this.btnDescargar = new System.Windows.Forms.Button();
			this.label4 = new System.Windows.Forms.Label();
			this.btnSeleccionar = new System.Windows.Forms.Button();
			this.txtArchivo = new System.Windows.Forms.TextBox();
			this.label2 = new System.Windows.Forms.Label();
			this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
			this.label1 = new System.Windows.Forms.Label();
			this.progressBar = new WindowsForms.Auditoria.ProgressBarCustom();
			((System.ComponentModel.ISupportInitialize)(this.dgvAuditorias)).BeginInit();
			this.groupBox1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.ptbQr)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
			this.SuspendLayout();
			// 
			// dgvAuditorias
			// 
			this.dgvAuditorias.AllowUserToAddRows = false;
			this.dgvAuditorias.AllowUserToDeleteRows = false;
			this.dgvAuditorias.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
			dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgvAuditorias.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
			this.dgvAuditorias.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvAuditorias.EnableHeadersVisualStyles = false;
			this.dgvAuditorias.Location = new System.Drawing.Point(22, 38);
			this.dgvAuditorias.Name = "dgvAuditorias";
			this.dgvAuditorias.ReadOnly = true;
			this.dgvAuditorias.Size = new System.Drawing.Size(770, 217);
			this.dgvAuditorias.TabIndex = 1;
			this.dgvAuditorias.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAuditorias_CellDoubleClick);
			// 
			// groupBox1
			// 
			this.groupBox1.Controls.Add(this.lblProgressBar);
			this.groupBox1.Controls.Add(this.ptbQr);
			this.groupBox1.Controls.Add(this.txtClaveSincronizacion);
			this.groupBox1.Controls.Add(this.progressBar);
			this.groupBox1.Controls.Add(this.btnDescargar);
			this.groupBox1.Controls.Add(this.label4);
			this.groupBox1.Controls.Add(this.btnSeleccionar);
			this.groupBox1.Controls.Add(this.txtArchivo);
			this.groupBox1.Controls.Add(this.label2);
			this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.groupBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
			this.groupBox1.Location = new System.Drawing.Point(22, 261);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(770, 173);
			this.groupBox1.TabIndex = 2;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Agregar conteo";
			// 
			// lblProgressBar
			// 
			this.lblProgressBar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblProgressBar.ForeColor = System.Drawing.SystemColors.HotTrack;
			this.lblProgressBar.Location = new System.Drawing.Point(96, 145);
			this.lblProgressBar.Name = "lblProgressBar";
			this.lblProgressBar.Size = new System.Drawing.Size(414, 18);
			this.lblProgressBar.TabIndex = 12;
			this.lblProgressBar.Text = "Progreso";
			this.lblProgressBar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// ptbQr
			// 
			this.ptbQr.BackColor = System.Drawing.Color.White;
			this.ptbQr.Image = global::WindowsForms.Properties.Resources.qrcode_512;
			this.ptbQr.InitialImage = global::WindowsForms.Properties.Resources.qrcode_512;
			this.ptbQr.Location = new System.Drawing.Point(535, 28);
			this.ptbQr.Name = "ptbQr";
			this.ptbQr.Size = new System.Drawing.Size(66, 63);
			this.ptbQr.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.ptbQr.TabIndex = 10;
			this.ptbQr.TabStop = false;
			// 
			// txtClaveSincronizacion
			// 
			this.txtClaveSincronizacion.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
			this.txtClaveSincronizacion.Enabled = false;
			this.txtClaveSincronizacion.ForeColor = System.Drawing.SystemColors.ControlText;
			this.txtClaveSincronizacion.Location = new System.Drawing.Point(95, 69);
			this.txtClaveSincronizacion.Name = "txtClaveSincronizacion";
			this.txtClaveSincronizacion.Size = new System.Drawing.Size(266, 22);
			this.txtClaveSincronizacion.TabIndex = 7;
			this.txtClaveSincronizacion.KeyDown += new System.Windows.Forms.KeyEventHandler(this.fldClave_KeyDown);
			// 
			// btnDescargar
			// 
			this.btnDescargar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
			this.btnDescargar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
			this.btnDescargar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnDescargar.ForeColor = System.Drawing.SystemColors.HighlightText;
			this.btnDescargar.Location = new System.Drawing.Point(379, 66);
			this.btnDescargar.Name = "btnDescargar";
			this.btnDescargar.Size = new System.Drawing.Size(131, 26);
			this.btnDescargar.TabIndex = 8;
			this.btnDescargar.Text = "Descargar";
			this.btnDescargar.UseVisualStyleBackColor = false;
			this.btnDescargar.Click += new System.EventHandler(this.btnDescargar_Click);
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.ForeColor = System.Drawing.SystemColors.HotTrack;
			this.label4.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label4.Location = new System.Drawing.Point(49, 72);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(46, 16);
			this.label4.TabIndex = 9;
			this.label4.Text = "Clave:";
			// 
			// btnSeleccionar
			// 
			this.btnSeleccionar.BackColor = System.Drawing.SystemColors.HotTrack;
			this.btnSeleccionar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
			this.btnSeleccionar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnSeleccionar.ForeColor = System.Drawing.SystemColors.HighlightText;
			this.btnSeleccionar.Location = new System.Drawing.Point(379, 29);
			this.btnSeleccionar.Name = "btnSeleccionar";
			this.btnSeleccionar.Size = new System.Drawing.Size(131, 26);
			this.btnSeleccionar.TabIndex = 2;
			this.btnSeleccionar.Text = "Seleccionar archivo";
			this.btnSeleccionar.UseVisualStyleBackColor = false;
			this.btnSeleccionar.Click += new System.EventHandler(this.btnSeleccionar_Click);
			// 
			// txtArchivo
			// 
			this.txtArchivo.Enabled = false;
			this.txtArchivo.ForeColor = System.Drawing.SystemColors.ControlText;
			this.txtArchivo.Location = new System.Drawing.Point(95, 32);
			this.txtArchivo.Name = "txtArchivo";
			this.txtArchivo.Size = new System.Drawing.Size(266, 22);
			this.txtArchivo.TabIndex = 1;
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.ForeColor = System.Drawing.SystemColors.HotTrack;
			this.label2.Location = new System.Drawing.Point(41, 35);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(59, 16);
			this.label2.TabIndex = 0;
			this.label2.Text = "Archivo: ";
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			// 
			// errorProvider1
			// 
			this.errorProvider1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.errorProvider1.ContainerControl = this;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
			this.label1.Location = new System.Drawing.Point(19, 13);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(215, 16);
			this.label1.TabIndex = 0;
			this.label1.Text = "Auditorías pendientes por autorizar";
			// 
			// progressBar
			// 
			this.progressBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(117)))), ((int)(((byte)(1)))));
			this.progressBar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(159)))), ((int)(((byte)(22)))));
			this.progressBar.Location = new System.Drawing.Point(95, 107);
			this.progressBar.Name = "progressBar";
			this.progressBar.Size = new System.Drawing.Size(415, 35);
			this.progressBar.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
			this.progressBar.TabIndex = 11;
			// 
			// WFAuditoriaPendiente
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.AutoSize = true;
			this.ClientSize = new System.Drawing.Size(818, 452);
			this.ControlBox = false;
			this.Controls.Add(this.groupBox1);
			this.Controls.Add(this.dgvAuditorias);
			this.Controls.Add(this.label1);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.KeyPreview = true;
			this.Name = "WFAuditoriaPendiente";
			this.Text = "Descargar o agregar conteo";
			this.Load += new System.EventHandler(this.WFAuditoriaPendiente_Load);
			this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.accionAtajos);
			((System.ComponentModel.ISupportInitialize)(this.dgvAuditorias)).EndInit();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.ptbQr)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

        }

       

        #endregion
        private System.Windows.Forms.DataGridView dgvAuditorias;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnSeleccionar;
        private System.Windows.Forms.TextBox txtArchivo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ErrorProvider errorProvider1;
		private System.Windows.Forms.TextBox txtClaveSincronizacion;
		private System.Windows.Forms.Button btnDescargar;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.PictureBox ptbQr;
		private System.Windows.Forms.Label lblProgressBar;
		private ProgressBarCustom progressBar;
		private System.Windows.Forms.Label label1;
	}
}