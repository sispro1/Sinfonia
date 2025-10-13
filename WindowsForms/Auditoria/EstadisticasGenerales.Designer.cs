namespace WindowsForms.Auditoria
{
    partial class EstadisticasGenerales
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgrEstadisticaGeneral = new System.Windows.Forms.DataGridView();
            this.suc = new System.Windows.Forms.Label();
            this.idSucc = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.diaAudi = new System.Windows.Forms.Label();
            this.btnGuardarEstadisticas = new System.Windows.Forms.Button();
            this.nombreAuditoria = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Linea = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Familia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Inicio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.checaFin = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Fin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tiempo_conteo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TerminoRevalidacion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TiempoRevalidacion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Auditores = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgrEstadisticaGeneral)).BeginInit();
            this.SuspendLayout();
            // 
            // dgrEstadisticaGeneral
            // 
            this.dgrEstadisticaGeneral.AllowUserToAddRows = false;
            this.dgrEstadisticaGeneral.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.DodgerBlue;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.DodgerBlue;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgrEstadisticaGeneral.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgrEstadisticaGeneral.ColumnHeadersHeight = 29;
            this.dgrEstadisticaGeneral.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgrEstadisticaGeneral.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.nombreAuditoria,
            this.Linea,
            this.Familia,
            this.Inicio,
            this.checaFin,
            this.Fin,
            this.tiempo_conteo,
            this.TerminoRevalidacion,
            this.TiempoRevalidacion,
            this.Auditores});
            this.dgrEstadisticaGeneral.Cursor = System.Windows.Forms.Cursors.Hand;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgrEstadisticaGeneral.DefaultCellStyle = dataGridViewCellStyle8;
            this.dgrEstadisticaGeneral.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgrEstadisticaGeneral.EnableHeadersVisualStyles = false;
            this.dgrEstadisticaGeneral.Location = new System.Drawing.Point(13, 57);
            this.dgrEstadisticaGeneral.Margin = new System.Windows.Forms.Padding(4);
            this.dgrEstadisticaGeneral.Name = "dgrEstadisticaGeneral";
            this.dgrEstadisticaGeneral.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgrEstadisticaGeneral.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.dgrEstadisticaGeneral.RowHeadersVisible = false;
            this.dgrEstadisticaGeneral.RowHeadersWidth = 51;
            this.dgrEstadisticaGeneral.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgrEstadisticaGeneral.Size = new System.Drawing.Size(1764, 290);
            this.dgrEstadisticaGeneral.TabIndex = 10;
            this.dgrEstadisticaGeneral.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgrEstadisticaGeneral_CellClick);
            this.dgrEstadisticaGeneral.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgrEstadisticaGeneral_CellContentClick);
            // 
            // suc
            // 
            this.suc.AutoSize = true;
            this.suc.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.suc.Location = new System.Drawing.Point(178, 7);
            this.suc.Name = "suc";
            this.suc.Size = new System.Drawing.Size(114, 29);
            this.suc.TabIndex = 11;
            this.suc.Text = "Sucursal";
            // 
            // idSucc
            // 
            this.idSucc.AutoSize = true;
            this.idSucc.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.idSucc.Location = new System.Drawing.Point(298, 7);
            this.idSucc.Name = "idSucc";
            this.idSucc.Size = new System.Drawing.Size(85, 29);
            this.idSucc.TabIndex = 12;
            this.idSucc.Text = "label1";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(795, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(207, 29);
            this.label2.TabIndex = 13;
            this.label2.Text = "Dia de Auditoria:";
            // 
            // diaAudi
            // 
            this.diaAudi.AutoSize = true;
            this.diaAudi.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.diaAudi.Location = new System.Drawing.Point(1002, 9);
            this.diaAudi.Name = "diaAudi";
            this.diaAudi.Size = new System.Drawing.Size(85, 29);
            this.diaAudi.TabIndex = 14;
            this.diaAudi.Text = "label2";
            // 
            // btnGuardarEstadisticas
            // 
            this.btnGuardarEstadisticas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnGuardarEstadisticas.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardarEstadisticas.Location = new System.Drawing.Point(1570, 354);
            this.btnGuardarEstadisticas.Name = "btnGuardarEstadisticas";
            this.btnGuardarEstadisticas.Size = new System.Drawing.Size(166, 56);
            this.btnGuardarEstadisticas.TabIndex = 15;
            this.btnGuardarEstadisticas.Text = "Guardar";
            this.btnGuardarEstadisticas.UseVisualStyleBackColor = false;
            this.btnGuardarEstadisticas.Click += new System.EventHandler(this.btnGuardarEstadisticas_Click);
            // 
            // nombreAuditoria
            // 
            this.nombreAuditoria.HeaderText = "Auditoria";
            this.nombreAuditoria.MinimumWidth = 6;
            this.nombreAuditoria.Name = "nombreAuditoria";
            this.nombreAuditoria.ReadOnly = true;
            this.nombreAuditoria.Width = 170;
            // 
            // Linea
            // 
            this.Linea.FillWeight = 28.6294F;
            this.Linea.HeaderText = "Linea";
            this.Linea.MinimumWidth = 6;
            this.Linea.Name = "Linea";
            this.Linea.ReadOnly = true;
            this.Linea.Width = 130;
            // 
            // Familia
            // 
            this.Familia.HeaderText = "Familia";
            this.Familia.MinimumWidth = 6;
            this.Familia.Name = "Familia";
            this.Familia.ReadOnly = true;
            this.Familia.Width = 310;
            // 
            // Inicio
            // 
            dataGridViewCellStyle2.Format = "G";
            dataGridViewCellStyle2.NullValue = null;
            this.Inicio.DefaultCellStyle = dataGridViewCellStyle2;
            this.Inicio.HeaderText = "Inicio";
            this.Inicio.MinimumWidth = 6;
            this.Inicio.Name = "Inicio";
            this.Inicio.ReadOnly = true;
            this.Inicio.Width = 125;
            // 
            // checaFin
            // 
            this.checaFin.HeaderText = "";
            this.checaFin.MinimumWidth = 6;
            this.checaFin.Name = "checaFin";
            this.checaFin.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.checaFin.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.checaFin.Width = 30;
            // 
            // Fin
            // 
            dataGridViewCellStyle3.Format = "G";
            dataGridViewCellStyle3.NullValue = null;
            this.Fin.DefaultCellStyle = dataGridViewCellStyle3;
            this.Fin.FillWeight = 456.8529F;
            this.Fin.HeaderText = "Fin";
            this.Fin.MinimumWidth = 6;
            this.Fin.Name = "Fin";
            this.Fin.ReadOnly = true;
            this.Fin.Width = 125;
            // 
            // tiempo_conteo
            // 
            dataGridViewCellStyle4.NullValue = null;
            this.tiempo_conteo.DefaultCellStyle = dataGridViewCellStyle4;
            this.tiempo_conteo.HeaderText = "Tiempo Conteo";
            this.tiempo_conteo.MinimumWidth = 6;
            this.tiempo_conteo.Name = "tiempo_conteo";
            this.tiempo_conteo.ReadOnly = true;
            // 
            // TerminoRevalidacion
            // 
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.Format = "G";
            dataGridViewCellStyle5.NullValue = null;
            this.TerminoRevalidacion.DefaultCellStyle = dataGridViewCellStyle5;
            this.TerminoRevalidacion.FillWeight = 28.6294F;
            this.TerminoRevalidacion.HeaderText = "Termino Revalidacion";
            this.TerminoRevalidacion.MinimumWidth = 6;
            this.TerminoRevalidacion.Name = "TerminoRevalidacion";
            this.TerminoRevalidacion.ReadOnly = true;
            this.TerminoRevalidacion.Width = 145;
            // 
            // TiempoRevalidacion
            // 
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.Format = "T";
            dataGridViewCellStyle6.NullValue = null;
            this.TiempoRevalidacion.DefaultCellStyle = dataGridViewCellStyle6;
            this.TiempoRevalidacion.HeaderText = "Tiempo Revalidacion";
            this.TiempoRevalidacion.MinimumWidth = 6;
            this.TiempoRevalidacion.Name = "TiempoRevalidacion";
            this.TiempoRevalidacion.ReadOnly = true;
            this.TiempoRevalidacion.Width = 120;
            // 
            // Auditores
            // 
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Auditores.DefaultCellStyle = dataGridViewCellStyle7;
            this.Auditores.HeaderText = "Auditores";
            this.Auditores.MinimumWidth = 6;
            this.Auditores.Name = "Auditores";
            this.Auditores.Width = 60;
            // 
            // EstadisticasGenerales
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1793, 438);
            this.Controls.Add(this.btnGuardarEstadisticas);
            this.Controls.Add(this.diaAudi);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.idSucc);
            this.Controls.Add(this.suc);
            this.Controls.Add(this.dgrEstadisticaGeneral);
            this.Name = "EstadisticasGenerales";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EstadisticasGenerales";
            ((System.ComponentModel.ISupportInitialize)(this.dgrEstadisticaGeneral)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgrEstadisticaGeneral;
        private System.Windows.Forms.Label suc;
        private System.Windows.Forms.Label idSucc;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label diaAudi;
        private System.Windows.Forms.Button btnGuardarEstadisticas;
        private System.Windows.Forms.DataGridViewTextBoxColumn nombreAuditoria;
        private System.Windows.Forms.DataGridViewTextBoxColumn Linea;
        private System.Windows.Forms.DataGridViewTextBoxColumn Familia;
        private System.Windows.Forms.DataGridViewTextBoxColumn Inicio;
        private System.Windows.Forms.DataGridViewCheckBoxColumn checaFin;
        private System.Windows.Forms.DataGridViewTextBoxColumn Fin;
        private System.Windows.Forms.DataGridViewTextBoxColumn tiempo_conteo;
        private System.Windows.Forms.DataGridViewTextBoxColumn TerminoRevalidacion;
        private System.Windows.Forms.DataGridViewTextBoxColumn TiempoRevalidacion;
        private System.Windows.Forms.DataGridViewTextBoxColumn Auditores;
    }
}