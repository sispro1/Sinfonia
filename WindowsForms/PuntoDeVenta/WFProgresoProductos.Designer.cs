namespace WindowsForms.PuntoDeVenta
{
    partial class WFProgresoProductos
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
            this.pbProductos = new System.Windows.Forms.ProgressBar();
            this.lbProgreso = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // pbProductos
            // 
            this.pbProductos.Location = new System.Drawing.Point(13, 37);
            this.pbProductos.Name = "pbProductos";
            this.pbProductos.Size = new System.Drawing.Size(442, 23);
            this.pbProductos.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.pbProductos.TabIndex = 0;
            // 
            // lbProgreso
            // 
            this.lbProgreso.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lbProgreso.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbProgreso.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lbProgreso.Location = new System.Drawing.Point(461, 37);
            this.lbProgreso.Name = "lbProgreso";
            this.lbProgreso.Size = new System.Drawing.Size(54, 23);
            this.lbProgreso.TabIndex = 1;
            this.lbProgreso.Text = "100 %";
            this.lbProgreso.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // WFProgresoProductos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(522, 94);
            this.ControlBox = false;
            this.Controls.Add(this.lbProgreso);
            this.Controls.Add(this.pbProductos);
            this.Name = "WFProgresoProductos";
            this.Text = "Cargando productos de Recarga ...";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ProgressBar pbProductos;
        private System.Windows.Forms.Label lbProgreso;
    }
}