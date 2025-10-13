namespace WindowsForms.Catalogo
{
    partial class WFDatosBanamex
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
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtIp = new System.Windows.Forms.TextBox();
            this.txtPuerto = new System.Windows.Forms.TextBox();
            this.txtTimeout = new System.Windows.Forms.TextBox();
            this.txtLlave = new System.Windows.Forms.TextBox();
            this.txtNegocioPesos = new System.Windows.Forms.TextBox();
            this.txtterminalPesos = new System.Windows.Forms.TextBox();
            this.txtNegocioDolares = new System.Windows.Forms.TextBox();
            this.txtTerminalDolares = new System.Windows.Forms.TextBox();
            this.txtSocketIp = new System.Windows.Forms.TextBox();
            this.txtSocertPort = new System.Windows.Forms.TextBox();
            this.txtHTTPAddress = new System.Windows.Forms.TextBox();
            this.txtHttpPort = new System.Windows.Forms.TextBox();
            this.txtCom = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtCopias = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.txtIPPinpad = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.txtPinpad = new System.Windows.Forms.TextBox();
            this.txtNumCaja = new System.Windows.Forms.TextBox();
            this.txtAmbiente = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.txtTrama = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnGuardar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnGuardar.Location = new System.Drawing.Point(287, 344);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(173, 34);
            this.btnGuardar.TabIndex = 10;
            this.btnGuardar.Text = "Cambiar Configuracion";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btnCancelar.FlatAppearance.BorderColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Location = new System.Drawing.Point(556, 344);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(110, 34);
            this.btnCancelar.TabIndex = 12;
            this.btnCancelar.Text = "Salir";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider1.ContainerControl = this;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(136, 57);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(23, 16);
            this.label1.TabIndex = 13;
            this.label1.Text = "IP:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(89, 83);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 16);
            this.label2.TabIndex = 14;
            this.label2.Text = "TIMEOUT:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(21, 112);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(138, 16);
            this.label3.TabIndex = 15;
            this.label3.Text = "Negocio pesos(484):";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(10, 144);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(149, 16);
            this.label4.TabIndex = 16;
            this.label4.Text = "Negocio Dolares(840):";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(89, 170);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(70, 16);
            this.label5.TabIndex = 17;
            this.label5.Text = "Socket IP:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(43, 202);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(116, 16);
            this.label6.TabIndex = 18;
            this.label6.Text = "HTTP ADDRESS:";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(70, 228);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(89, 16);
            this.label7.TabIndex = 19;
            this.label7.Text = "Puerto COM:";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(588, 57);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(53, 16);
            this.label14.TabIndex = 20;
            this.label14.Text = "Puerto:";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(596, 83);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(45, 16);
            this.label13.TabIndex = 21;
            this.label13.Text = "Llave:";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(500, 112);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(141, 16);
            this.label12.TabIndex = 22;
            this.label12.Text = "Terminal Pesos(484):";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(490, 144);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(151, 16);
            this.label11.TabIndex = 23;
            this.label11.Text = "Terminal Dolares(840):";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(546, 170);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(95, 16);
            this.label10.TabIndex = 24;
            this.label10.Text = "Socket PORT:";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(553, 202);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(88, 16);
            this.label9.TabIndex = 25;
            this.label9.Text = "HTTP PORT:";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtIp
            // 
            this.txtIp.Location = new System.Drawing.Point(165, 54);
            this.txtIp.Name = "txtIp";
            this.txtIp.Size = new System.Drawing.Size(235, 23);
            this.txtIp.TabIndex = 26;
            // 
            // txtPuerto
            // 
            this.txtPuerto.Location = new System.Drawing.Point(656, 54);
            this.txtPuerto.Name = "txtPuerto";
            this.txtPuerto.Size = new System.Drawing.Size(235, 23);
            this.txtPuerto.TabIndex = 27;
            // 
            // txtTimeout
            // 
            this.txtTimeout.Location = new System.Drawing.Point(165, 83);
            this.txtTimeout.Name = "txtTimeout";
            this.txtTimeout.Size = new System.Drawing.Size(235, 23);
            this.txtTimeout.TabIndex = 28;
            // 
            // txtLlave
            // 
            this.txtLlave.Location = new System.Drawing.Point(656, 83);
            this.txtLlave.Name = "txtLlave";
            this.txtLlave.Size = new System.Drawing.Size(235, 23);
            this.txtLlave.TabIndex = 29;
            // 
            // txtNegocioPesos
            // 
            this.txtNegocioPesos.Location = new System.Drawing.Point(165, 112);
            this.txtNegocioPesos.Name = "txtNegocioPesos";
            this.txtNegocioPesos.Size = new System.Drawing.Size(235, 23);
            this.txtNegocioPesos.TabIndex = 30;
            // 
            // txtterminalPesos
            // 
            this.txtterminalPesos.Location = new System.Drawing.Point(656, 112);
            this.txtterminalPesos.Name = "txtterminalPesos";
            this.txtterminalPesos.Size = new System.Drawing.Size(235, 23);
            this.txtterminalPesos.TabIndex = 31;
            // 
            // txtNegocioDolares
            // 
            this.txtNegocioDolares.Location = new System.Drawing.Point(165, 144);
            this.txtNegocioDolares.Name = "txtNegocioDolares";
            this.txtNegocioDolares.Size = new System.Drawing.Size(235, 23);
            this.txtNegocioDolares.TabIndex = 32;
            // 
            // txtTerminalDolares
            // 
            this.txtTerminalDolares.Location = new System.Drawing.Point(656, 141);
            this.txtTerminalDolares.Name = "txtTerminalDolares";
            this.txtTerminalDolares.Size = new System.Drawing.Size(235, 23);
            this.txtTerminalDolares.TabIndex = 33;
            // 
            // txtSocketIp
            // 
            this.txtSocketIp.Location = new System.Drawing.Point(165, 170);
            this.txtSocketIp.Name = "txtSocketIp";
            this.txtSocketIp.Size = new System.Drawing.Size(235, 23);
            this.txtSocketIp.TabIndex = 34;
            // 
            // txtSocertPort
            // 
            this.txtSocertPort.Location = new System.Drawing.Point(656, 170);
            this.txtSocertPort.Name = "txtSocertPort";
            this.txtSocertPort.Size = new System.Drawing.Size(235, 23);
            this.txtSocertPort.TabIndex = 35;
            // 
            // txtHTTPAddress
            // 
            this.txtHTTPAddress.Location = new System.Drawing.Point(165, 202);
            this.txtHTTPAddress.Name = "txtHTTPAddress";
            this.txtHTTPAddress.Size = new System.Drawing.Size(235, 23);
            this.txtHTTPAddress.TabIndex = 36;
            // 
            // txtHttpPort
            // 
            this.txtHttpPort.Location = new System.Drawing.Point(656, 199);
            this.txtHttpPort.Name = "txtHttpPort";
            this.txtHttpPort.Size = new System.Drawing.Size(235, 23);
            this.txtHttpPort.TabIndex = 37;
            // 
            // txtCom
            // 
            this.txtCom.Location = new System.Drawing.Point(165, 228);
            this.txtCom.Name = "txtCom";
            this.txtCom.Size = new System.Drawing.Size(235, 23);
            this.txtCom.TabIndex = 38;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(586, 235);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(55, 16);
            this.label8.TabIndex = 39;
            this.label8.Text = "Copias:";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtCopias
            // 
            this.txtCopias.Location = new System.Drawing.Point(656, 228);
            this.txtCopias.Name = "txtCopias";
            this.txtCopias.Size = new System.Drawing.Size(235, 23);
            this.txtCopias.TabIndex = 40;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(136, 269);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(23, 16);
            this.label15.TabIndex = 41;
            this.label15.Text = "IP:";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(66, 26);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(93, 16);
            this.label16.TabIndex = 42;
            this.label16.Text = "Numero Caja:";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtIPPinpad
            // 
            this.txtIPPinpad.Location = new System.Drawing.Point(165, 266);
            this.txtIPPinpad.Name = "txtIPPinpad";
            this.txtIPPinpad.Size = new System.Drawing.Size(235, 23);
            this.txtIPPinpad.TabIndex = 43;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(571, 26);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(70, 16);
            this.label17.TabIndex = 44;
            this.label17.Text = "Ambiente:";
            this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(582, 273);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(59, 16);
            this.label18.TabIndex = 45;
            this.label18.Text = "PINPAD:";
            // 
            // txtPinpad
            // 
            this.txtPinpad.Location = new System.Drawing.Point(656, 273);
            this.txtPinpad.Name = "txtPinpad";
            this.txtPinpad.Size = new System.Drawing.Size(235, 23);
            this.txtPinpad.TabIndex = 46;
            // 
            // txtNumCaja
            // 
            this.txtNumCaja.Enabled = false;
            this.txtNumCaja.Location = new System.Drawing.Point(165, 23);
            this.txtNumCaja.Name = "txtNumCaja";
            this.txtNumCaja.Size = new System.Drawing.Size(235, 23);
            this.txtNumCaja.TabIndex = 47;
            // 
            // txtAmbiente
            // 
            this.txtAmbiente.Enabled = false;
            this.txtAmbiente.Location = new System.Drawing.Point(656, 19);
            this.txtAmbiente.Name = "txtAmbiente";
            this.txtAmbiente.Size = new System.Drawing.Size(235, 23);
            this.txtAmbiente.TabIndex = 48;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(106, 402);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(51, 16);
            this.label19.TabIndex = 49;
            this.label19.Text = "Trama:";
            // 
            // txtTrama
            // 
            this.txtTrama.Location = new System.Drawing.Point(109, 446);
            this.txtTrama.Multiline = true;
            this.txtTrama.Name = "txtTrama";
            this.txtTrama.Size = new System.Drawing.Size(369, 207);
            this.txtTrama.TabIndex = 50;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(518, 446);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(373, 207);
            this.textBox1.TabIndex = 52;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(571, 402);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(79, 16);
            this.label20.TabIndex = 51;
            this.label20.Text = "Respuesta:";
            // 
            // WFDatosBanamex
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(978, 713);
            this.ControlBox = false;
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.txtTrama);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.txtAmbiente);
            this.Controls.Add(this.txtNumCaja);
            this.Controls.Add(this.txtPinpad);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.txtIPPinpad);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.txtCopias);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtCom);
            this.Controls.Add(this.txtHttpPort);
            this.Controls.Add(this.txtHTTPAddress);
            this.Controls.Add(this.txtSocertPort);
            this.Controls.Add(this.txtSocketIp);
            this.Controls.Add(this.txtTerminalDolares);
            this.Controls.Add(this.txtNegocioDolares);
            this.Controls.Add(this.txtterminalPesos);
            this.Controls.Add(this.txtNegocioPesos);
            this.Controls.Add(this.txtLlave);
            this.Controls.Add(this.txtTimeout);
            this.Controls.Add(this.txtPuerto);
            this.Controls.Add(this.txtIp);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnGuardar);
            this.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "WFDatosBanamex";
            this.Text = "Terminal Banamex";
            this.Load += new System.EventHandler(this.WFDatosBanamex_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }



        #endregion
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtTrama;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox txtAmbiente;
        private System.Windows.Forms.TextBox txtNumCaja;
        private System.Windows.Forms.TextBox txtPinpad;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox txtIPPinpad;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtCopias;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtCom;
        private System.Windows.Forms.TextBox txtHttpPort;
        private System.Windows.Forms.TextBox txtHTTPAddress;
        private System.Windows.Forms.TextBox txtSocertPort;
        private System.Windows.Forms.TextBox txtSocketIp;
        private System.Windows.Forms.TextBox txtTerminalDolares;
        private System.Windows.Forms.TextBox txtNegocioDolares;
        private System.Windows.Forms.TextBox txtterminalPesos;
        private System.Windows.Forms.TextBox txtNegocioPesos;
        private System.Windows.Forms.TextBox txtLlave;
        private System.Windows.Forms.TextBox txtTimeout;
        private System.Windows.Forms.TextBox txtPuerto;
        private System.Windows.Forms.TextBox txtIp;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label20;
    }
}