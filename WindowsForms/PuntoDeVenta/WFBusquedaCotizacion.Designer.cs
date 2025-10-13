namespace WindowsForms.PuntoDeVenta
{
    partial class WFBusquedaCotizacion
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.tbCliente = new System.Windows.Forms.TextBox();
            this.errorCliente = new System.Windows.Forms.ErrorProvider(this.components);
            this.dgCotizacion = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.errorCliente)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgCotizacion)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(13, 10);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(174, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nombre o RFC del cliente:";
            // 
            // tbCliente
            // 
            this.tbCliente.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbCliente.Location = new System.Drawing.Point(16, 35);
            this.tbCliente.Margin = new System.Windows.Forms.Padding(2);
            this.tbCliente.MaxLength = 100;
            this.tbCliente.Name = "tbCliente";
            this.tbCliente.Size = new System.Drawing.Size(412, 22);
            this.tbCliente.TabIndex = 1;
            this.tbCliente.TextChanged += new System.EventHandler(this.tbCliente_TextChanged);
            this.tbCliente.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tbCliente_KeyDown);
            this.tbCliente.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbCliente_KeyPress);
            // 
            // errorCliente
            // 
            this.errorCliente.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorCliente.ContainerControl = this;
            // 
            // dgCotizacion
            // 
            this.dgCotizacion.AllowUserToAddRows = false;
            this.dgCotizacion.AllowUserToDeleteRows = false;
            this.dgCotizacion.AllowUserToResizeColumns = false;
            this.dgCotizacion.AllowUserToResizeRows = false;
            this.dgCotizacion.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.HotTrack;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgCotizacion.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgCotizacion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgCotizacion.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgCotizacion.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dgCotizacion.EnableHeadersVisualStyles = false;
            this.dgCotizacion.Location = new System.Drawing.Point(16, 71);
            this.dgCotizacion.Margin = new System.Windows.Forms.Padding(2);
            this.dgCotizacion.Name = "dgCotizacion";
            this.dgCotizacion.RowHeadersVisible = false;
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.HotTrack;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            this.dgCotizacion.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgCotizacion.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgCotizacion.ShowCellErrors = false;
            this.dgCotizacion.ShowCellToolTips = false;
            this.dgCotizacion.ShowEditingIcon = false;
            this.dgCotizacion.ShowRowErrors = false;
            this.dgCotizacion.Size = new System.Drawing.Size(438, 353);
            this.dgCotizacion.TabIndex = 2;
            this.dgCotizacion.DoubleClick += new System.EventHandler(this.dgCotizacion_DoubleClick);
            this.dgCotizacion.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgCotizacion_KeyDown);
            // 
            // WFBusquedaCotizacion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(469, 460);
            this.Controls.Add(this.dgCotizacion);
            this.Controls.Add(this.tbCliente);
            this.Controls.Add(this.label1);
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "WFBusquedaCotizacion";
            this.Text = "Busqueda Cotización";
            this.Load += new System.EventHandler(this.WFBusquedaCotizacion_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.WFBusquedaCotizacion_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.errorCliente)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgCotizacion)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbCliente;
        private System.Windows.Forms.ErrorProvider errorCliente;
        private System.Windows.Forms.DataGridView dgCotizacion;
    }
}