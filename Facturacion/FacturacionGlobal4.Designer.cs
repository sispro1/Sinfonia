namespace Facturacion
{
    partial class FacturacionGlobal4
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblFFG = new System.Windows.Forms.Label();
            this.lblTA = new System.Windows.Forms.Label();
            this.lblTU = new System.Windows.Forms.Label();
            this.lblDE = new System.Windows.Forms.Label();
            this.lblST = new System.Windows.Forms.Label();
            this.lblIVA = new System.Windows.Forms.Label();
            this.lblIEPS = new System.Windows.Forms.Label();
            this.lblTL = new System.Windows.Forms.Label();
            this.txtTA = new System.Windows.Forms.TextBox();
            this.txtTU = new System.Windows.Forms.TextBox();
            this.txtDE = new System.Windows.Forms.TextBox();
            this.txtST = new System.Windows.Forms.TextBox();
            this.txtIVA = new System.Windows.Forms.TextBox();
            this.txtIEPS = new System.Windows.Forms.TextBox();
            this.txtTL = new System.Windows.Forms.TextBox();
            this.dgwArt = new System.Windows.Forms.DataGridView();
            this.cmdConsolidarVentas = new System.Windows.Forms.Button();
            this.cmdLimpiarVentas = new System.Windows.Forms.Button();
            this.dtpFec = new System.Windows.Forms.DateTimePicker();
            this.cmdGenerarFacturaGlobal = new System.Windows.Forms.Button();
            this.lblTM = new System.Windows.Forms.Label();
            this.txtTM = new System.Windows.Forms.TextBox();
            this.Ticket = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cons = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Clave = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ClaveSAT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Nombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cant = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Unid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UnidSAT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Costo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Sub = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Des = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TIVA = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CIVA = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TIEPS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CIEPS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Total = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FPSAT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.id_mov_alm = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Contiene = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cuota = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgwArt)).BeginInit();
            this.SuspendLayout();
            // 
            // lblFFG
            // 
            this.lblFFG.AutoSize = true;
            this.lblFFG.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFFG.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblFFG.Location = new System.Drawing.Point(13, 11);
            this.lblFFG.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFFG.Name = "lblFFG";
            this.lblFFG.Size = new System.Drawing.Size(266, 23);
            this.lblFFG.TabIndex = 0;
            this.lblFFG.Text = "Fecha De Facturación Global";
            // 
            // lblTA
            // 
            this.lblTA.AutoSize = true;
            this.lblTA.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTA.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblTA.Location = new System.Drawing.Point(219, 578);
            this.lblTA.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTA.Name = "lblTA";
            this.lblTA.Size = new System.Drawing.Size(134, 23);
            this.lblTA.TabIndex = 1;
            this.lblTA.Text = "Total Artículos";
            // 
            // lblTU
            // 
            this.lblTU.AutoSize = true;
            this.lblTU.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTU.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblTU.Location = new System.Drawing.Point(397, 578);
            this.lblTU.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTU.Name = "lblTU";
            this.lblTU.Size = new System.Drawing.Size(139, 23);
            this.lblTU.TabIndex = 2;
            this.lblTU.Text = "Total Unidades";
            // 
            // lblDE
            // 
            this.lblDE.AutoSize = true;
            this.lblDE.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDE.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblDE.Location = new System.Drawing.Point(600, 578);
            this.lblDE.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDE.Name = "lblDE";
            this.lblDE.Size = new System.Drawing.Size(103, 23);
            this.lblDE.TabIndex = 3;
            this.lblDE.Text = "Descuento";
            // 
            // lblST
            // 
            this.lblST.AutoSize = true;
            this.lblST.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblST.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblST.Location = new System.Drawing.Point(797, 578);
            this.lblST.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblST.Name = "lblST";
            this.lblST.Size = new System.Drawing.Size(82, 23);
            this.lblST.TabIndex = 4;
            this.lblST.Text = "Subtotal";
            // 
            // lblIVA
            // 
            this.lblIVA.AutoSize = true;
            this.lblIVA.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIVA.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblIVA.Location = new System.Drawing.Point(1004, 578);
            this.lblIVA.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblIVA.Name = "lblIVA";
            this.lblIVA.Size = new System.Drawing.Size(41, 23);
            this.lblIVA.TabIndex = 5;
            this.lblIVA.Text = "IVA";
            // 
            // lblIEPS
            // 
            this.lblIEPS.AutoSize = true;
            this.lblIEPS.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIEPS.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblIEPS.Location = new System.Drawing.Point(1181, 578);
            this.lblIEPS.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblIEPS.Name = "lblIEPS";
            this.lblIEPS.Size = new System.Drawing.Size(55, 23);
            this.lblIEPS.TabIndex = 6;
            this.lblIEPS.Text = "IEPS";
            // 
            // lblTL
            // 
            this.lblTL.AutoSize = true;
            this.lblTL.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTL.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblTL.Location = new System.Drawing.Point(1372, 578);
            this.lblTL.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTL.Name = "lblTL";
            this.lblTL.Size = new System.Drawing.Size(52, 23);
            this.lblTL.TabIndex = 7;
            this.lblTL.Text = "Total";
            // 
            // txtTA
            // 
            this.txtTA.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTA.Location = new System.Drawing.Point(208, 604);
            this.txtTA.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTA.Name = "txtTA";
            this.txtTA.ReadOnly = true;
            this.txtTA.Size = new System.Drawing.Size(159, 30);
            this.txtTA.TabIndex = 8;
            // 
            // txtTU
            // 
            this.txtTU.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTU.Location = new System.Drawing.Point(392, 604);
            this.txtTU.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTU.Name = "txtTU";
            this.txtTU.ReadOnly = true;
            this.txtTU.Size = new System.Drawing.Size(159, 30);
            this.txtTU.TabIndex = 9;
            // 
            // txtDE
            // 
            this.txtDE.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDE.Location = new System.Drawing.Point(576, 604);
            this.txtDE.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtDE.Name = "txtDE";
            this.txtDE.ReadOnly = true;
            this.txtDE.Size = new System.Drawing.Size(159, 30);
            this.txtDE.TabIndex = 10;
            // 
            // txtST
            // 
            this.txtST.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtST.Location = new System.Drawing.Point(763, 604);
            this.txtST.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtST.Name = "txtST";
            this.txtST.ReadOnly = true;
            this.txtST.Size = new System.Drawing.Size(159, 30);
            this.txtST.TabIndex = 11;
            // 
            // txtIVA
            // 
            this.txtIVA.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIVA.Location = new System.Drawing.Point(951, 604);
            this.txtIVA.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtIVA.Name = "txtIVA";
            this.txtIVA.ReadOnly = true;
            this.txtIVA.Size = new System.Drawing.Size(159, 30);
            this.txtIVA.TabIndex = 12;
            // 
            // txtIEPS
            // 
            this.txtIEPS.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIEPS.Location = new System.Drawing.Point(1136, 604);
            this.txtIEPS.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtIEPS.Name = "txtIEPS";
            this.txtIEPS.ReadOnly = true;
            this.txtIEPS.Size = new System.Drawing.Size(159, 30);
            this.txtIEPS.TabIndex = 13;
            // 
            // txtTL
            // 
            this.txtTL.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTL.Location = new System.Drawing.Point(1324, 604);
            this.txtTL.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTL.Name = "txtTL";
            this.txtTL.ReadOnly = true;
            this.txtTL.Size = new System.Drawing.Size(159, 30);
            this.txtTL.TabIndex = 14;
            // 
            // dgwArt
            // 
            this.dgwArt.AllowUserToAddRows = false;
            this.dgwArt.AllowUserToDeleteRows = false;
            this.dgwArt.AllowUserToResizeColumns = false;
            this.dgwArt.AllowUserToResizeRows = false;
            this.dgwArt.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgwArt.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgwArt.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgwArt.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Ticket,
            this.Cons,
            this.Clave,
            this.ClaveSAT,
            this.Nombre,
            this.Cant,
            this.Unid,
            this.UnidSAT,
            this.Costo,
            this.Sub,
            this.Des,
            this.TIVA,
            this.CIVA,
            this.TIEPS,
            this.CIEPS,
            this.Total,
            this.FP,
            this.FPSAT,
            this.id_mov_alm,
            this.Contiene,
            this.Cuota});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgwArt.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgwArt.EnableHeadersVisualStyles = false;
            this.dgwArt.Location = new System.Drawing.Point(17, 85);
            this.dgwArt.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgwArt.Name = "dgwArt";
            this.dgwArt.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgwArt.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgwArt.RowHeadersWidth = 51;
            this.dgwArt.RowTemplate.Height = 30;
            this.dgwArt.Size = new System.Drawing.Size(1479, 480);
            this.dgwArt.TabIndex = 16;
            // 
            // cmdConsolidarVentas
            // 
            this.cmdConsolidarVentas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.cmdConsolidarVentas.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.cmdConsolidarVentas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdConsolidarVentas.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdConsolidarVentas.ForeColor = System.Drawing.Color.White;
            this.cmdConsolidarVentas.Location = new System.Drawing.Point(477, 34);
            this.cmdConsolidarVentas.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmdConsolidarVentas.Name = "cmdConsolidarVentas";
            this.cmdConsolidarVentas.Size = new System.Drawing.Size(200, 34);
            this.cmdConsolidarVentas.TabIndex = 17;
            this.cmdConsolidarVentas.Text = "Consolidar Ventas";
            this.cmdConsolidarVentas.UseVisualStyleBackColor = false;
            this.cmdConsolidarVentas.Click += new System.EventHandler(this.cmdConsolidarVentas_Click);
            // 
            // cmdLimpiarVentas
            // 
            this.cmdLimpiarVentas.BackColor = System.Drawing.SystemColors.HotTrack;
            this.cmdLimpiarVentas.FlatAppearance.BorderColor = System.Drawing.SystemColors.HotTrack;
            this.cmdLimpiarVentas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdLimpiarVentas.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdLimpiarVentas.ForeColor = System.Drawing.Color.White;
            this.cmdLimpiarVentas.Location = new System.Drawing.Point(699, 34);
            this.cmdLimpiarVentas.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmdLimpiarVentas.Name = "cmdLimpiarVentas";
            this.cmdLimpiarVentas.Size = new System.Drawing.Size(200, 34);
            this.cmdLimpiarVentas.TabIndex = 18;
            this.cmdLimpiarVentas.Text = "Limpiar Ventas";
            this.cmdLimpiarVentas.UseVisualStyleBackColor = false;
            this.cmdLimpiarVentas.Click += new System.EventHandler(this.cmdLimpiarVentas_Click);
            // 
            // dtpFec
            // 
            this.dtpFec.CalendarFont = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFec.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFec.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFec.Location = new System.Drawing.Point(17, 37);
            this.dtpFec.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpFec.Name = "dtpFec";
            this.dtpFec.Size = new System.Drawing.Size(436, 30);
            this.dtpFec.TabIndex = 19;
            this.dtpFec.Value = new System.DateTime(2019, 11, 12, 16, 6, 43, 0);
            // 
            // cmdGenerarFacturaGlobal
            // 
            this.cmdGenerarFacturaGlobal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.cmdGenerarFacturaGlobal.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.cmdGenerarFacturaGlobal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdGenerarFacturaGlobal.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdGenerarFacturaGlobal.ForeColor = System.Drawing.Color.White;
            this.cmdGenerarFacturaGlobal.Location = new System.Drawing.Point(1151, 647);
            this.cmdGenerarFacturaGlobal.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmdGenerarFacturaGlobal.Name = "cmdGenerarFacturaGlobal";
            this.cmdGenerarFacturaGlobal.Size = new System.Drawing.Size(333, 43);
            this.cmdGenerarFacturaGlobal.TabIndex = 20;
            this.cmdGenerarFacturaGlobal.Text = "Generar Factura Global";
            this.cmdGenerarFacturaGlobal.UseVisualStyleBackColor = false;
            this.cmdGenerarFacturaGlobal.Click += new System.EventHandler(this.cmdGenerarFacturaGlobal_Click);
            // 
            // lblTM
            // 
            this.lblTM.AutoSize = true;
            this.lblTM.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTM.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblTM.Location = new System.Drawing.Point(16, 578);
            this.lblTM.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTM.Name = "lblTM";
            this.lblTM.Size = new System.Drawing.Size(167, 23);
            this.lblTM.TabIndex = 21;
            this.lblTM.Text = "Total Movimientos";
            // 
            // txtTM
            // 
            this.txtTM.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTM.Location = new System.Drawing.Point(23, 604);
            this.txtTM.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTM.Name = "txtTM";
            this.txtTM.ReadOnly = true;
            this.txtTM.Size = new System.Drawing.Size(159, 30);
            this.txtTM.TabIndex = 22;
            // 
            // Ticket
            // 
            this.Ticket.HeaderText = "Ticket";
            this.Ticket.MinimumWidth = 6;
            this.Ticket.Name = "Ticket";
            this.Ticket.ReadOnly = true;
            this.Ticket.Width = 91;
            // 
            // Cons
            // 
            this.Cons.HeaderText = "#";
            this.Cons.MinimumWidth = 6;
            this.Cons.Name = "Cons";
            this.Cons.ReadOnly = true;
            this.Cons.Width = 50;
            // 
            // Clave
            // 
            this.Clave.HeaderText = "Clave";
            this.Clave.MinimumWidth = 6;
            this.Clave.Name = "Clave";
            this.Clave.ReadOnly = true;
            this.Clave.Width = 88;
            // 
            // ClaveSAT
            // 
            this.ClaveSAT.HeaderText = "Clave SAT";
            this.ClaveSAT.MinimumWidth = 6;
            this.ClaveSAT.Name = "ClaveSAT";
            this.ClaveSAT.ReadOnly = true;
            this.ClaveSAT.Width = 131;
            // 
            // Nombre
            // 
            this.Nombre.HeaderText = "Nombre";
            this.Nombre.MinimumWidth = 6;
            this.Nombre.Name = "Nombre";
            this.Nombre.ReadOnly = true;
            this.Nombre.Width = 108;
            // 
            // Cant
            // 
            this.Cant.HeaderText = "Cant";
            this.Cant.MinimumWidth = 6;
            this.Cant.Name = "Cant";
            this.Cant.ReadOnly = true;
            this.Cant.Width = 80;
            // 
            // Unid
            // 
            this.Unid.HeaderText = "Unid";
            this.Unid.MinimumWidth = 6;
            this.Unid.Name = "Unid";
            this.Unid.ReadOnly = true;
            this.Unid.Width = 77;
            // 
            // UnidSAT
            // 
            this.UnidSAT.HeaderText = "Unid SAT";
            this.UnidSAT.MinimumWidth = 6;
            this.UnidSAT.Name = "UnidSAT";
            this.UnidSAT.ReadOnly = true;
            this.UnidSAT.Width = 120;
            // 
            // Costo
            // 
            this.Costo.HeaderText = "Costo Unitario";
            this.Costo.MinimumWidth = 6;
            this.Costo.Name = "Costo";
            this.Costo.ReadOnly = true;
            this.Costo.Width = 163;
            // 
            // Sub
            // 
            this.Sub.HeaderText = "Subtotal";
            this.Sub.MinimumWidth = 6;
            this.Sub.Name = "Sub";
            this.Sub.ReadOnly = true;
            this.Sub.Width = 111;
            // 
            // Des
            // 
            this.Des.HeaderText = "Descuento";
            this.Des.MinimumWidth = 6;
            this.Des.Name = "Des";
            this.Des.ReadOnly = true;
            this.Des.Width = 132;
            // 
            // TIVA
            // 
            this.TIVA.HeaderText = "Tasa IVA";
            this.TIVA.MinimumWidth = 6;
            this.TIVA.Name = "TIVA";
            this.TIVA.ReadOnly = true;
            this.TIVA.Width = 118;
            // 
            // CIVA
            // 
            this.CIVA.HeaderText = "IVA";
            this.CIVA.MinimumWidth = 6;
            this.CIVA.Name = "CIVA";
            this.CIVA.ReadOnly = true;
            this.CIVA.Width = 70;
            // 
            // TIEPS
            // 
            this.TIEPS.HeaderText = "Tasa IEPS";
            this.TIEPS.MinimumWidth = 6;
            this.TIEPS.Name = "TIEPS";
            this.TIEPS.ReadOnly = true;
            this.TIEPS.Width = 132;
            // 
            // CIEPS
            // 
            this.CIEPS.HeaderText = "IEPS";
            this.CIEPS.MinimumWidth = 6;
            this.CIEPS.Name = "CIEPS";
            this.CIEPS.ReadOnly = true;
            this.CIEPS.Width = 84;
            // 
            // Total
            // 
            this.Total.HeaderText = "Total";
            this.Total.MinimumWidth = 6;
            this.Total.Name = "Total";
            this.Total.ReadOnly = true;
            this.Total.Width = 81;
            // 
            // FP
            // 
            this.FP.HeaderText = "Forma Pago";
            this.FP.MinimumWidth = 6;
            this.FP.Name = "FP";
            this.FP.ReadOnly = true;
            this.FP.Width = 148;
            // 
            // FPSAT
            // 
            this.FPSAT.HeaderText = "FPSAT";
            this.FPSAT.MinimumWidth = 6;
            this.FPSAT.Name = "FPSAT";
            this.FPSAT.ReadOnly = true;
            this.FPSAT.Width = 101;
            // 
            // id_mov_alm
            // 
            this.id_mov_alm.HeaderText = "idma";
            this.id_mov_alm.MinimumWidth = 6;
            this.id_mov_alm.Name = "id_mov_alm";
            this.id_mov_alm.ReadOnly = true;
            this.id_mov_alm.Width = 81;
            // 
            // Contiene
            // 
            this.Contiene.HeaderText = "contiene";
            this.Contiene.MinimumWidth = 6;
            this.Contiene.Name = "Contiene";
            this.Contiene.ReadOnly = true;
            this.Contiene.Width = 112;
            // 
            // Cuota
            // 
            this.Cuota.HeaderText = "cuota";
            this.Cuota.MinimumWidth = 6;
            this.Cuota.Name = "Cuota";
            this.Cuota.ReadOnly = true;
            this.Cuota.Width = 87;
            // 
            // FacturacionGlobal4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1512, 703);
            this.Controls.Add(this.txtTM);
            this.Controls.Add(this.lblTM);
            this.Controls.Add(this.cmdGenerarFacturaGlobal);
            this.Controls.Add(this.dtpFec);
            this.Controls.Add(this.cmdLimpiarVentas);
            this.Controls.Add(this.cmdConsolidarVentas);
            this.Controls.Add(this.dgwArt);
            this.Controls.Add(this.txtTL);
            this.Controls.Add(this.txtIEPS);
            this.Controls.Add(this.txtIVA);
            this.Controls.Add(this.txtST);
            this.Controls.Add(this.txtDE);
            this.Controls.Add(this.txtTU);
            this.Controls.Add(this.txtTA);
            this.Controls.Add(this.lblTL);
            this.Controls.Add(this.lblIEPS);
            this.Controls.Add(this.lblIVA);
            this.Controls.Add(this.lblST);
            this.Controls.Add(this.lblDE);
            this.Controls.Add(this.lblTU);
            this.Controls.Add(this.lblTA);
            this.Controls.Add(this.lblFFG);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FacturacionGlobal4";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Facturación Global 4.0";
            this.Load += new System.EventHandler(this.FacturacionGlobal4_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgwArt)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblFFG;
        private System.Windows.Forms.Label lblTA;
        private System.Windows.Forms.Label lblTU;
        private System.Windows.Forms.Label lblDE;
        private System.Windows.Forms.Label lblST;
        private System.Windows.Forms.Label lblIVA;
        private System.Windows.Forms.Label lblIEPS;
        private System.Windows.Forms.Label lblTL;
        private System.Windows.Forms.TextBox txtTA;
        private System.Windows.Forms.TextBox txtTU;
        private System.Windows.Forms.TextBox txtDE;
        private System.Windows.Forms.TextBox txtST;
        private System.Windows.Forms.TextBox txtIVA;
        private System.Windows.Forms.TextBox txtIEPS;
        private System.Windows.Forms.TextBox txtTL;
        private System.Windows.Forms.DataGridView dgwArt;
        private System.Windows.Forms.Button cmdConsolidarVentas;
        private System.Windows.Forms.Button cmdLimpiarVentas;
        private System.Windows.Forms.DateTimePicker dtpFec;
        private System.Windows.Forms.Button cmdGenerarFacturaGlobal;
        private System.Windows.Forms.Label lblTM;
        private System.Windows.Forms.TextBox txtTM;
        private System.Windows.Forms.DataGridViewTextBoxColumn Ticket;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cons;
        private System.Windows.Forms.DataGridViewTextBoxColumn Clave;
        private System.Windows.Forms.DataGridViewTextBoxColumn ClaveSAT;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cant;
        private System.Windows.Forms.DataGridViewTextBoxColumn Unid;
        private System.Windows.Forms.DataGridViewTextBoxColumn UnidSAT;
        private System.Windows.Forms.DataGridViewTextBoxColumn Costo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Sub;
        private System.Windows.Forms.DataGridViewTextBoxColumn Des;
        private System.Windows.Forms.DataGridViewTextBoxColumn TIVA;
        private System.Windows.Forms.DataGridViewTextBoxColumn CIVA;
        private System.Windows.Forms.DataGridViewTextBoxColumn TIEPS;
        private System.Windows.Forms.DataGridViewTextBoxColumn CIEPS;
        private System.Windows.Forms.DataGridViewTextBoxColumn Total;
        private System.Windows.Forms.DataGridViewTextBoxColumn FP;
        private System.Windows.Forms.DataGridViewTextBoxColumn FPSAT;
        private System.Windows.Forms.DataGridViewTextBoxColumn id_mov_alm;
        private System.Windows.Forms.DataGridViewTextBoxColumn Contiene;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cuota;
    }
}