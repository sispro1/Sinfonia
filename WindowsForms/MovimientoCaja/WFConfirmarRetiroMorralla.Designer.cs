namespace WindowsForms.MovimientoCaja
{
    partial class WFConfirmarRetiroMorralla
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
            this.cbCajas = new System.Windows.Forms.ComboBox();
            this.tbCaja = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.errorConfirmacion = new System.Windows.Forms.ErrorProvider(this.components);
            this.lblEscanear = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.errorConfirmacion)).BeginInit();
            this.SuspendLayout();
            // 
            // cbCajas
            // 
            this.cbCajas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCajas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbCajas.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbCajas.FormattingEnabled = true;
            this.cbCajas.Location = new System.Drawing.Point(99, 21);
            this.cbCajas.Margin = new System.Windows.Forms.Padding(1, 1, 1, 1);
            this.cbCajas.Name = "cbCajas";
            this.cbCajas.Size = new System.Drawing.Size(106, 22);
            this.cbCajas.TabIndex = 0;
            this.cbCajas.SelectedIndexChanged += new System.EventHandler(this.cbCajas_SelectedIndexChanged);
            // 
            // tbCaja
            // 
            this.tbCaja.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbCaja.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbCaja.Location = new System.Drawing.Point(18, 80);
            this.tbCaja.Margin = new System.Windows.Forms.Padding(1, 1, 1, 1);
            this.tbCaja.MaxLength = 50;
            this.tbCaja.Name = "tbCaja";
            this.tbCaja.PasswordChar = '*';
            this.tbCaja.Size = new System.Drawing.Size(186, 20);
            this.tbCaja.TabIndex = 1;
            this.tbCaja.TextChanged += new System.EventHandler(this.textBox_TextChanged);
            this.tbCaja.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.validarAlfanumerico_KeyPress);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(16, 21);
            this.label1.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 14);
            this.label1.TabIndex = 3;
            this.label1.Text = "Caja destino:";
            // 
            // btnAceptar
            // 
            this.btnAceptar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnAceptar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnAceptar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAceptar.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAceptar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnAceptar.Location = new System.Drawing.Point(124, 114);
            this.btnAceptar.Margin = new System.Windows.Forms.Padding(1, 1, 1, 1);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(78, 26);
            this.btnAceptar.TabIndex = 6;
            this.btnAceptar.Text = "Aceptar";
            this.btnAceptar.UseVisualStyleBackColor = false;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label5.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label5.Location = new System.Drawing.Point(16, 52);
            this.label5.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(116, 14);
            this.label5.TabIndex = 8;
            this.label5.Text = "Contraseña del cajero:";
            // 
            // errorConfirmacion
            // 
            this.errorConfirmacion.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorConfirmacion.ContainerControl = this;
            // 
            // lblEscanear
            // 
            this.lblEscanear.AutoSize = true;
            this.lblEscanear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblEscanear.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEscanear.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblEscanear.Location = new System.Drawing.Point(62, 83);
            this.lblEscanear.Name = "lblEscanear";
            this.lblEscanear.Size = new System.Drawing.Size(85, 14);
            this.lblEscanear.TabIndex = 9;
            this.lblEscanear.Text = "Escanear Huella";
            this.lblEscanear.Visible = false;
            // 
            // WFConfirmarRetiroMorralla
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(217, 159);
            this.ControlBox = false;
            this.Controls.Add(this.lblEscanear);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbCaja);
            this.Controls.Add(this.cbCajas);
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(1, 1, 1, 1);
            this.Name = "WFConfirmarRetiroMorralla";
            this.Text = "Autorizar retiro";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.WFConfirmarRetiroMorralla_FormClosing);
            this.Load += new System.EventHandler(this.WFConfirmarRetiroMorralla_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.WFConfirmarRetiroMorralla_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.errorConfirmacion)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbCajas;
        private System.Windows.Forms.TextBox tbCaja;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ErrorProvider errorConfirmacion;
        private System.Windows.Forms.Label lblEscanear;
    }
}