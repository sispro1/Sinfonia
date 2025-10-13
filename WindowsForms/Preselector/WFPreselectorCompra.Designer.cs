using System;
namespace WindowsForms.Preselector
{
    partial class WFPreselectorCompra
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
            this.btnLibre = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.btnContinuar = new System.Windows.Forms.Button();
            this.dgvPremovimiento = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPremovimiento)).BeginInit();
            this.SuspendLayout();
            // 
            // btnLibre
            // 
            this.btnLibre.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnLibre.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnLibre.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLibre.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLibre.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnLibre.Location = new System.Drawing.Point(54, 28);
            this.btnLibre.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.btnLibre.Name = "btnLibre";
            this.btnLibre.Size = new System.Drawing.Size(138, 29);
            this.btnLibre.TabIndex = 14;
            this.btnLibre.Text = "Libre";
            this.btnLibre.UseVisualStyleBackColor = false;
            this.btnLibre.Visible = false;
            this.btnLibre.Click += new System.EventHandler(this.libre);
            // 
            // btnCerrar
            // 
            this.btnCerrar.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btnCerrar.FlatAppearance.BorderColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrar.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCerrar.Location = new System.Drawing.Point(601, 504);
            this.btnCerrar.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(118, 29);
            this.btnCerrar.TabIndex = 13;
            this.btnCerrar.Text = "Salir";
            this.btnCerrar.UseVisualStyleBackColor = false;
            this.btnCerrar.Click += new System.EventHandler(this.cerrar);
            // 
            // btnContinuar
            // 
            this.btnContinuar.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btnContinuar.FlatAppearance.BorderColor = System.Drawing.SystemColors.ScrollBar;
            this.btnContinuar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnContinuar.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnContinuar.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnContinuar.Location = new System.Drawing.Point(437, 504);
            this.btnContinuar.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.btnContinuar.Name = "btnContinuar";
            this.btnContinuar.Size = new System.Drawing.Size(118, 29);
            this.btnContinuar.TabIndex = 11;
            this.btnContinuar.Text = "Continuar";
            this.btnContinuar.UseVisualStyleBackColor = false;
            this.btnContinuar.Click += new System.EventHandler(this.continuar);
            // 
            // dgvPremovimiento
            // 
            this.dgvPremovimiento.AllowUserToAddRows = false;
            this.dgvPremovimiento.AllowUserToDeleteRows = false;
            this.dgvPremovimiento.AllowUserToOrderColumns = true;
            this.dgvPremovimiento.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPremovimiento.Location = new System.Drawing.Point(43, 118);
            this.dgvPremovimiento.MultiSelect = false;
            this.dgvPremovimiento.Name = "dgvPremovimiento";
            this.dgvPremovimiento.ReadOnly = true;
            this.dgvPremovimiento.RowHeadersWidth = 51;
            this.dgvPremovimiento.RowTemplate.Height = 24;
            this.dgvPremovimiento.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPremovimiento.Size = new System.Drawing.Size(655, 293);
            this.dgvPremovimiento.TabIndex = 19;
            this.dgvPremovimiento.SelectionChanged += new System.EventHandler(this.dgvPremovimiento_SelectionChanged);
            // 
            // WFPreselectorCompra
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(730, 550);
            this.ControlBox = false;
            this.Controls.Add(this.dgvPremovimiento);
            this.Controls.Add(this.btnContinuar);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.btnLibre);
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "WFPreselectorCompra";
            this.Text = "Compras";
            this.Load += new System.EventHandler(this.WFPreselectorCompra_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.atajosForm);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPremovimiento)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnLibre;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Button btnContinuar;
        private System.Windows.Forms.DataGridView dgvPremovimiento;
    }
}