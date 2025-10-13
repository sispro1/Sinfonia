namespace WindowsForms.Monitoreo
{
    partial class WFAsignacionNivelesSeguridad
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
            this.dgvModNivSeg = new System.Windows.Forms.DataGridView();
            this.btnSalir = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvModNivSeg)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvModNivSeg
            // 
            this.dgvModNivSeg.AllowUserToAddRows = false;
            this.dgvModNivSeg.AllowUserToDeleteRows = false;
            this.dgvModNivSeg.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvModNivSeg.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvModNivSeg.Location = new System.Drawing.Point(56, 18);
            this.dgvModNivSeg.Name = "dgvModNivSeg";
            this.dgvModNivSeg.Size = new System.Drawing.Size(422, 580);
            this.dgvModNivSeg.TabIndex = 1;
            this.dgvModNivSeg.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgvModNivSeg_CellBeginEdit);
            this.dgvModNivSeg.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvModNivSeg_CellEndEdit);
            // 
            // btnSalir
            // 
            this.btnSalir.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btnSalir.FlatAppearance.BorderColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalir.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalir.Location = new System.Drawing.Point(387, 610);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(91, 32);
            this.btnSalir.TabIndex = 2;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // WFAsignacionNivelesSeguridad
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(538, 653);
            this.ControlBox = false;
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.dgvModNivSeg);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.Name = "WFAsignacionNivelesSeguridad";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Asignacion de Niveles de Seguridad";
            this.Load += new System.EventHandler(this.WFAsignacionNivelesSeguridad_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.WFAsignacionNivelesSeguridad_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.dgvModNivSeg)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvModNivSeg;
        private System.Windows.Forms.Button btnSalir;
    }
}