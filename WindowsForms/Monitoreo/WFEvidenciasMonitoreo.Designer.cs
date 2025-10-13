namespace WindowsForms.Monitoreo
{
    partial class WFEvidenciasMonitoreo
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
            this.listView = new System.Windows.Forms.ListView();
            this.listaEvidencias25 = new System.Windows.Forms.ImageList(this.components);
            this.listaEvidencias50 = new System.Windows.Forms.ImageList(this.components);
            this.listaEvidencias100 = new System.Windows.Forms.ImageList(this.components);
            this.cmbZoom = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblTotalFotos = new System.Windows.Forms.Label();
            this.listaEvidencias75 = new System.Windows.Forms.ImageList(this.components);
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // listView
            // 
            this.listView.LargeImageList = this.listaEvidencias25;
            this.listView.Location = new System.Drawing.Point(-1, 75);
            this.listView.Name = "listView";
            this.listView.Size = new System.Drawing.Size(1378, 797);
            this.listView.SmallImageList = this.listaEvidencias25;
            this.listView.TabIndex = 0;
            this.listView.UseCompatibleStateImageBehavior = false;
            this.listView.DoubleClick += new System.EventHandler(this.listView_DoubleClick);
            // 
            // listaEvidencias25
            // 
            this.listaEvidencias25.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.listaEvidencias25.ImageSize = new System.Drawing.Size(80, 80);
            this.listaEvidencias25.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // listaEvidencias50
            // 
            this.listaEvidencias50.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.listaEvidencias50.ImageSize = new System.Drawing.Size(160, 160);
            this.listaEvidencias50.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // listaEvidencias100
            // 
            this.listaEvidencias100.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.listaEvidencias100.ImageSize = new System.Drawing.Size(256, 256);
            this.listaEvidencias100.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // cmbZoom
            // 
            this.cmbZoom.FormattingEnabled = true;
            this.cmbZoom.Location = new System.Drawing.Point(1210, 26);
            this.cmbZoom.Name = "cmbZoom";
            this.cmbZoom.Size = new System.Drawing.Size(160, 24);
            this.cmbZoom.TabIndex = 4;
            this.cmbZoom.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.Highlight;
            this.label1.Location = new System.Drawing.Point(1154, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(52, 17);
            this.label1.TabIndex = 5;
            this.label1.Text = "Zoom: ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.Highlight;
            this.label2.Location = new System.Drawing.Point(23, 19);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(46, 16);
            this.label2.TabIndex = 6;
            this.label2.Text = "Total: ";
            // 
            // lblTotalFotos
            // 
            this.lblTotalFotos.AutoSize = true;
            this.lblTotalFotos.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalFotos.ForeColor = System.Drawing.SystemColors.Highlight;
            this.lblTotalFotos.Location = new System.Drawing.Point(63, 19);
            this.lblTotalFotos.Name = "lblTotalFotos";
            this.lblTotalFotos.Size = new System.Drawing.Size(51, 16);
            this.lblTotalFotos.TabIndex = 7;
            this.lblTotalFotos.Text = "0 fotos";
            // 
            // listaEvidencias75
            // 
            this.listaEvidencias75.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.listaEvidencias75.ImageSize = new System.Drawing.Size(208, 208);
            this.listaEvidencias75.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.Highlight;
            this.label3.Location = new System.Drawing.Point(26, 44);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(321, 16);
            this.label3.TabIndex = 8;
            this.label3.Text = "Al dar doble click en una foto puedes descargarla";
            // 
            // WFEvidenciasMonitoreo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(1382, 873);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblTotalFotos);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbZoom);
            this.Controls.Add(this.listView);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "WFEvidenciasMonitoreo";
            this.Text = "Consulta de Evidencia";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView listView;
        private System.Windows.Forms.ImageList listaEvidencias25;
        private System.Windows.Forms.ImageList listaEvidencias50;
        private System.Windows.Forms.ImageList listaEvidencias100;
        private System.Windows.Forms.ComboBox cmbZoom;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblTotalFotos;
        private System.Windows.Forms.ImageList listaEvidencias75;
        private System.Windows.Forms.Label label3;
    }
}