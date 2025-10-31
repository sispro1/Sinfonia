namespace WindowsForms.PagoServicios
{
    partial class WfServiciosDisponibles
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WfServiciosDisponibles));
            this.btnRecargas = new System.Windows.Forms.Button();
            this.btnServicios = new System.Windows.Forms.Button();
            this.btnTelepeajes = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnRecargas
            // 
            this.btnRecargas.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnRecargas.BackgroundImage")));
            this.btnRecargas.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnRecargas.Location = new System.Drawing.Point(36, 72);
            this.btnRecargas.Name = "btnRecargas";
            this.btnRecargas.Size = new System.Drawing.Size(224, 206);
            this.btnRecargas.TabIndex = 0;
            this.btnRecargas.UseVisualStyleBackColor = true;
            this.btnRecargas.Click += new System.EventHandler(this.btnRecargas_Click);
            this.btnRecargas.Enter += new System.EventHandler(this.btnRecargas_Enter);
            this.btnRecargas.MouseEnter += new System.EventHandler(this.btnRecargas_MouseEnter);
            // 
            // btnServicios
            // 
            this.btnServicios.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnServicios.BackgroundImage")));
            this.btnServicios.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnServicios.Location = new System.Drawing.Point(284, 72);
            this.btnServicios.Name = "btnServicios";
            this.btnServicios.Size = new System.Drawing.Size(224, 206);
            this.btnServicios.TabIndex = 1;
            this.btnServicios.UseVisualStyleBackColor = true;
            this.btnServicios.Click += new System.EventHandler(this.btnServicios_Click);
            this.btnServicios.Enter += new System.EventHandler(this.btnRecargas_Enter);
            // 
            // btnTelepeajes
            // 
            this.btnTelepeajes.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnTelepeajes.BackgroundImage")));
            this.btnTelepeajes.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnTelepeajes.Enabled = false;
            this.btnTelepeajes.Location = new System.Drawing.Point(526, 72);
            this.btnTelepeajes.Name = "btnTelepeajes";
            this.btnTelepeajes.Size = new System.Drawing.Size(224, 206);
            this.btnTelepeajes.TabIndex = 2;
            this.btnTelepeajes.UseVisualStyleBackColor = true;
            this.btnTelepeajes.Click += new System.EventHandler(this.btnTelepeajes_Click);
            this.btnTelepeajes.Enter += new System.EventHandler(this.btnRecargas_Enter);
            // 
            // WfServiciosDisponibles
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnTelepeajes);
            this.Controls.Add(this.btnServicios);
            this.Controls.Add(this.btnRecargas);
            this.Name = "WfServiciosDisponibles";
            this.Text = "WfServiciosDisponibles";
            this.Load += new System.EventHandler(this.WfServiciosDisponibles_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.WfServiciosDisponibles_KeyDown);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnRecargas;
        private System.Windows.Forms.Button btnServicios;
        private System.Windows.Forms.Button btnTelepeajes;
    }
}