using System.Drawing;
using System.Windows.Forms;
namespace WindowsForms.PuntoDeVenta
{
    partial class WFPuntoDeVenta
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WFPuntoDeVenta));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.cmbAlmacen = new System.Windows.Forms.ComboBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.gpPago = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.lblPorPagarMonto = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.lblPagado = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.lblAPagar = new System.Windows.Forms.Label();
            this.lblPorPagarTexto = new System.Windows.Forms.Label();
            this.gpFormaPago = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel6 = new System.Windows.Forms.TableLayoutPanel();
            this.DGVFormaDePago = new System.Windows.Forms.DataGridView();
            this.label19 = new System.Windows.Forms.Label();
            this.tbReferencia = new System.Windows.Forms.TextBox();
            this.cmbTipoDePago = new System.Windows.Forms.ComboBox();
            this.label20 = new System.Windows.Forms.Label();
            this.tbImporte = new System.Windows.Forms.TextBox();
            this.lblReferencia = new System.Windows.Forms.Label();
            this.gpPrecioSugerido = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.lbPrecioSugerido = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.lbPrecioVenta = new System.Windows.Forms.Label();
            this.gpNombreProducto = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.DGVNombreDeProducto = new System.Windows.Forms.DataGridView();
            this.lbRelacion = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblTotales2 = new System.Windows.Forms.Label();
            this.lblTotalArticulos = new System.Windows.Forms.Label();
            this.lblTotales1 = new System.Windows.Forms.Label();
            this.tbRFCCliente = new System.Windows.Forms.TextBox();
            this.lbRFC = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tbRZCliente = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.label25 = new System.Windows.Forms.Label();
            this.labelAtajos = new System.Windows.Forms.Label();
            this.gpVenta = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.DGVVenta = new System.Windows.Forms.DataGridView();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.cmbUnidad = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.tbCodigoArticulo = new System.Windows.Forms.TextBox();
            this.tbCant = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.tbNombreArticulo = new System.Windows.Forms.TextBox();
            this.cmbVendedor = new System.Windows.Forms.ComboBox();
            this.tableLayoutPanel7 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.labelRef = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pbGaleriaPromocion = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblOportunidades = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.gpPago.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.gpFormaPago.SuspendLayout();
            this.tableLayoutPanel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVFormaDePago)).BeginInit();
            this.gpPrecioSugerido.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            this.gpNombreProducto.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVNombreDeProducto)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.tableLayoutPanel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.gpVenta.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGVVenta)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.tableLayoutPanel7.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbGaleriaPromocion)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbAlmacen
            // 
            this.cmbAlmacen.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbAlmacen.FormattingEnabled = true;
            this.cmbAlmacen.Location = new System.Drawing.Point(811, 54);
            this.cmbAlmacen.Margin = new System.Windows.Forms.Padding(4);
            this.cmbAlmacen.Name = "cmbAlmacen";
            this.cmbAlmacen.Size = new System.Drawing.Size(215, 33);
            this.cmbAlmacen.TabIndex = 6;
            // 
            // btnGuardar
            // 
            this.btnGuardar.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.tableLayoutPanel7.SetColumnSpan(this.btnGuardar, 6);
            this.btnGuardar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnGuardar.Location = new System.Drawing.Point(3, 902);
            this.btnGuardar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(725, 94);
            this.btnGuardar.TabIndex = 41;
            this.btnGuardar.Text = "GUARDAR COTIZACIÓN";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Visible = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // gpPago
            // 
            this.gpPago.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel7.SetColumnSpan(this.gpPago, 6);
            this.gpPago.Controls.Add(this.tableLayoutPanel1);
            this.gpPago.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpPago.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.gpPago.Location = new System.Drawing.Point(26, 859);
            this.gpPago.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.gpPago.Name = "gpPago";
            this.gpPago.Padding = new System.Windows.Forms.Padding(4);
            this.gpPago.Size = new System.Drawing.Size(778, 3);
            this.gpPago.TabIndex = 38;
            this.gpPago.TabStop = false;
            this.gpPago.Text = "Pago";
            this.gpPago.Visible = false;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.ColumnCount = 4;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 3.809524F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 46.14004F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42.54937F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 7.297297F));
            this.tableLayoutPanel1.Controls.Add(this.lblPorPagarMonto, 2, 3);
            this.tableLayoutPanel1.Controls.Add(this.label22, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.lblPagado, 2, 2);
            this.tableLayoutPanel1.Controls.Add(this.label23, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.lblAPagar, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.lblPorPagarTexto, 1, 3);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(8, 22);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(4);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 5;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 28F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 24F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(741, 7);
            this.tableLayoutPanel1.TabIndex = 70;
            // 
            // lblPorPagarMonto
            // 
            this.lblPorPagarMonto.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPorPagarMonto.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPorPagarMonto.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblPorPagarMonto.Location = new System.Drawing.Point(373, 2);
            this.lblPorPagarMonto.Name = "lblPorPagarMonto";
            this.lblPorPagarMonto.Size = new System.Drawing.Size(309, 1);
            this.lblPorPagarMonto.TabIndex = 7;
            this.lblPorPagarMonto.Text = "00";
            // 
            // label22
            // 
            this.label22.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label22.Location = new System.Drawing.Point(31, 0);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(336, 1);
            this.label22.TabIndex = 0;
            this.label22.Text = "A PAGAR";
            // 
            // lblPagado
            // 
            this.lblPagado.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPagado.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPagado.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblPagado.Location = new System.Drawing.Point(373, 1);
            this.lblPagado.Name = "lblPagado";
            this.lblPagado.Size = new System.Drawing.Size(309, 1);
            this.lblPagado.TabIndex = 6;
            this.lblPagado.Text = "00";
            // 
            // label23
            // 
            this.label23.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label23.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label23.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label23.Location = new System.Drawing.Point(31, 1);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(336, 1);
            this.label23.TabIndex = 2;
            this.label23.Text = "PAGADO";
            // 
            // lblAPagar
            // 
            this.lblAPagar.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAPagar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAPagar.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblAPagar.Location = new System.Drawing.Point(373, 0);
            this.lblAPagar.Name = "lblAPagar";
            this.lblAPagar.Size = new System.Drawing.Size(309, 1);
            this.lblAPagar.TabIndex = 5;
            this.lblAPagar.Text = "00";
            // 
            // lblPorPagarTexto
            // 
            this.lblPorPagarTexto.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPorPagarTexto.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPorPagarTexto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lblPorPagarTexto.Location = new System.Drawing.Point(31, 2);
            this.lblPorPagarTexto.Name = "lblPorPagarTexto";
            this.lblPorPagarTexto.Size = new System.Drawing.Size(336, 1);
            this.lblPorPagarTexto.TabIndex = 4;
            this.lblPorPagarTexto.Text = "POR PAGAR";
            // 
            // gpFormaPago
            // 
            this.gpFormaPago.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel7.SetColumnSpan(this.gpFormaPago, 7);
            this.gpFormaPago.Controls.Add(this.tableLayoutPanel6);
            this.gpFormaPago.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpFormaPago.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.gpFormaPago.Location = new System.Drawing.Point(810, 859);
            this.gpFormaPago.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.gpFormaPago.Name = "gpFormaPago";
            this.gpFormaPago.Padding = new System.Windows.Forms.Padding(4);
            this.gpFormaPago.Size = new System.Drawing.Size(790, 3);
            this.gpFormaPago.TabIndex = 36;
            this.gpFormaPago.TabStop = false;
            this.gpFormaPago.Text = "Forma de Pago";
            this.gpFormaPago.Visible = false;
            // 
            // tableLayoutPanel6
            // 
            this.tableLayoutPanel6.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel6.ColumnCount = 5;
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 2.114242F));
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 54.07609F));
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 5.434783F));
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38.04348F));
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 0.1020122F));
            this.tableLayoutPanel6.Controls.Add(this.DGVFormaDePago, 1, 4);
            this.tableLayoutPanel6.Controls.Add(this.label19, 1, 0);
            this.tableLayoutPanel6.Controls.Add(this.tbReferencia, 1, 3);
            this.tableLayoutPanel6.Controls.Add(this.cmbTipoDePago, 1, 1);
            this.tableLayoutPanel6.Controls.Add(this.label20, 3, 0);
            this.tableLayoutPanel6.Controls.Add(this.tbImporte, 3, 1);
            this.tableLayoutPanel6.Controls.Add(this.lblReferencia, 1, 2);
            this.tableLayoutPanel6.Location = new System.Drawing.Point(8, 23);
            this.tableLayoutPanel6.Margin = new System.Windows.Forms.Padding(4);
            this.tableLayoutPanel6.Name = "tableLayoutPanel6";
            this.tableLayoutPanel6.RowCount = 6;
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.288169F));
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.35407F));
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.698565F));
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 13.8756F));
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 52.15311F));
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 3.827751F));
            this.tableLayoutPanel6.Size = new System.Drawing.Size(762, 121);
            this.tableLayoutPanel6.TabIndex = 69;
            // 
            // DGVFormaDePago
            // 
            this.DGVFormaDePago.AllowUserToAddRows = false;
            this.DGVFormaDePago.AllowUserToDeleteRows = false;
            this.DGVFormaDePago.AllowUserToResizeColumns = false;
            this.DGVFormaDePago.AllowUserToResizeRows = false;
            this.DGVFormaDePago.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DGVFormaDePago.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGVFormaDePago.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.DGVFormaDePago.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tableLayoutPanel6.SetColumnSpan(this.DGVFormaDePago, 3);
            this.DGVFormaDePago.EnableHeadersVisualStyles = false;
            this.DGVFormaDePago.Location = new System.Drawing.Point(19, 53);
            this.DGVFormaDePago.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.DGVFormaDePago.Name = "DGVFormaDePago";
            this.DGVFormaDePago.ReadOnly = true;
            this.DGVFormaDePago.RowHeadersWidth = 51;
            this.DGVFormaDePago.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGVFormaDePago.Size = new System.Drawing.Size(738, 59);
            this.DGVFormaDePago.TabIndex = 8;
            // 
            // label19
            // 
            this.label19.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label19.AutoSize = true;
            this.label19.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label19.Location = new System.Drawing.Point(19, 0);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(407, 10);
            this.label19.TabIndex = 0;
            this.label19.Text = "Tipo de pago";
            // 
            // tbReferencia
            // 
            this.tbReferencia.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel6.SetColumnSpan(this.tbReferencia, 3);
            this.tbReferencia.Location = new System.Drawing.Point(19, 37);
            this.tbReferencia.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbReferencia.MaxLength = 13;
            this.tbReferencia.Name = "tbReferencia";
            this.tbReferencia.Size = new System.Drawing.Size(738, 30);
            this.tbReferencia.TabIndex = 5;
            // 
            // cmbTipoDePago
            // 
            this.cmbTipoDePago.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbTipoDePago.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoDePago.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cmbTipoDePago.FormattingEnabled = true;
            this.cmbTipoDePago.Location = new System.Drawing.Point(19, 12);
            this.cmbTipoDePago.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbTipoDePago.Name = "cmbTipoDePago";
            this.cmbTipoDePago.Size = new System.Drawing.Size(407, 26);
            this.cmbTipoDePago.TabIndex = 1;
            // 
            // label20
            // 
            this.label20.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label20.AutoSize = true;
            this.label20.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label20.Location = new System.Drawing.Point(473, 0);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(284, 10);
            this.label20.TabIndex = 2;
            this.label20.Text = "Importe";
            // 
            // tbImporte
            // 
            this.tbImporte.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tbImporte.Location = new System.Drawing.Point(473, 12);
            this.tbImporte.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbImporte.Name = "tbImporte";
            this.tbImporte.Size = new System.Drawing.Size(284, 30);
            this.tbImporte.TabIndex = 3;
            // 
            // lblReferencia
            // 
            this.lblReferencia.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblReferencia.AutoSize = true;
            this.lblReferencia.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblReferencia.Location = new System.Drawing.Point(19, 27);
            this.lblReferencia.Name = "lblReferencia";
            this.lblReferencia.Size = new System.Drawing.Size(407, 8);
            this.lblReferencia.TabIndex = 4;
            this.lblReferencia.Text = "Referencia";
            // 
            // gpPrecioSugerido
            // 
            this.gpPrecioSugerido.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel7.SetColumnSpan(this.gpPrecioSugerido, 6);
            this.gpPrecioSugerido.Controls.Add(this.tableLayoutPanel4);
            this.gpPrecioSugerido.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpPrecioSugerido.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.gpPrecioSugerido.Location = new System.Drawing.Point(1289, 737);
            this.gpPrecioSugerido.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.gpPrecioSugerido.Name = "gpPrecioSugerido";
            this.gpPrecioSugerido.Padding = new System.Windows.Forms.Padding(4);
            this.tableLayoutPanel7.SetRowSpan(this.gpPrecioSugerido, 2);
            this.gpPrecioSugerido.Size = new System.Drawing.Size(527, 118);
            this.gpPrecioSugerido.TabIndex = 34;
            this.gpPrecioSugerido.TabStop = false;
            this.gpPrecioSugerido.Text = "Precio Sugerido";
            this.gpPrecioSugerido.Visible = false;
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel4.ColumnCount = 7;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 1.089133F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.24292F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 23.80952F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 2.083333F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18.78307F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 27.51195F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 1.099619F));
            this.tableLayoutPanel4.Controls.Add(this.lbPrecioSugerido, 4, 2);
            this.tableLayoutPanel4.Controls.Add(this.label17, 4, 1);
            this.tableLayoutPanel4.Controls.Add(this.label15, 1, 1);
            this.tableLayoutPanel4.Controls.Add(this.lbPrecioVenta, 1, 2);
            this.tableLayoutPanel4.Location = new System.Drawing.Point(12, 23);
            this.tableLayoutPanel4.Margin = new System.Windows.Forms.Padding(4);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 4;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 13.11475F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 86.88525F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 41F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 7F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(489, 87);
            this.tableLayoutPanel4.TabIndex = 29;
            // 
            // lbPrecioSugerido
            // 
            this.tableLayoutPanel4.SetColumnSpan(this.lbPrecioSugerido, 2);
            this.lbPrecioSugerido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbPrecioSugerido.Font = new System.Drawing.Font("Microsoft Sans Serif", 28F);
            this.lbPrecioSugerido.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lbPrecioSugerido.Location = new System.Drawing.Point(258, 38);
            this.lbPrecioSugerido.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbPrecioSugerido.Name = "lbPrecioSugerido";
            this.lbPrecioSugerido.Size = new System.Drawing.Size(219, 41);
            this.lbPrecioSugerido.TabIndex = 3;
            this.lbPrecioSugerido.Text = "--";
            this.lbPrecioSugerido.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label17
            // 
            this.tableLayoutPanel4.SetColumnSpan(this.label17, 2);
            this.label17.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.ForeColor = System.Drawing.SystemColors.GrayText;
            this.label17.Location = new System.Drawing.Point(257, 5);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(221, 33);
            this.label17.TabIndex = 2;
            this.label17.Text = "Precio Sugerido";
            this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label15
            // 
            this.tableLayoutPanel4.SetColumnSpan(this.label15, 2);
            this.label15.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.SystemColors.GrayText;
            this.label15.Location = new System.Drawing.Point(8, 5);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(233, 33);
            this.label15.TabIndex = 0;
            this.label15.Text = "Precio Venta";
            this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbPrecioVenta
            // 
            this.tableLayoutPanel4.SetColumnSpan(this.lbPrecioVenta, 2);
            this.lbPrecioVenta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbPrecioVenta.Font = new System.Drawing.Font("Microsoft Sans Serif", 28F);
            this.lbPrecioVenta.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lbPrecioVenta.Location = new System.Drawing.Point(8, 38);
            this.lbPrecioVenta.Name = "lbPrecioVenta";
            this.lbPrecioVenta.Size = new System.Drawing.Size(233, 41);
            this.lbPrecioVenta.TabIndex = 1;
            this.lbPrecioVenta.Text = "--";
            this.lbPrecioVenta.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // gpNombreProducto
            // 
            this.gpNombreProducto.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel7.SetColumnSpan(this.gpNombreProducto, 6);
            this.gpNombreProducto.Controls.Add(this.tableLayoutPanel3);
            this.gpNombreProducto.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpNombreProducto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.gpNombreProducto.Location = new System.Drawing.Point(1290, 456);
            this.gpNombreProducto.Margin = new System.Windows.Forms.Padding(4);
            this.gpNombreProducto.Name = "gpNombreProducto";
            this.gpNombreProducto.Padding = new System.Windows.Forms.Padding(4);
            this.tableLayoutPanel7.SetRowSpan(this.gpNombreProducto, 4);
            this.gpNombreProducto.Size = new System.Drawing.Size(525, 275);
            this.gpNombreProducto.TabIndex = 31;
            this.gpNombreProducto.TabStop = false;
            this.gpNombreProducto.Text = "Nombre del Producto";
            this.gpNombreProducto.Visible = false;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel3.ColumnCount = 4;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 2.067183F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 47.54522F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 48.8189F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 2.099738F));
            this.tableLayoutPanel3.Controls.Add(this.DGVNombreDeProducto, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.lbRelacion, 1, 2);
            this.tableLayoutPanel3.Location = new System.Drawing.Point(8, 31);
            this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(4);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 3;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 39F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(509, 241);
            this.tableLayoutPanel3.TabIndex = 70;
            // 
            // DGVNombreDeProducto
            // 
            this.DGVNombreDeProducto.AllowUserToAddRows = false;
            this.DGVNombreDeProducto.AllowUserToDeleteRows = false;
            this.DGVNombreDeProducto.AllowUserToResizeColumns = false;
            this.DGVNombreDeProducto.AllowUserToResizeRows = false;
            this.DGVNombreDeProducto.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DGVNombreDeProducto.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGVNombreDeProducto.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.DGVNombreDeProducto.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tableLayoutPanel3.SetColumnSpan(this.DGVNombreDeProducto, 2);
            this.DGVNombreDeProducto.Enabled = false;
            this.DGVNombreDeProducto.EnableHeadersVisualStyles = false;
            this.DGVNombreDeProducto.Location = new System.Drawing.Point(14, 4);
            this.DGVNombreDeProducto.Margin = new System.Windows.Forms.Padding(4);
            this.DGVNombreDeProducto.Name = "DGVNombreDeProducto";
            this.DGVNombreDeProducto.RowHeadersWidth = 51;
            this.tableLayoutPanel3.SetRowSpan(this.DGVNombreDeProducto, 2);
            this.DGVNombreDeProducto.Size = new System.Drawing.Size(479, 194);
            this.DGVNombreDeProducto.TabIndex = 0;
            // 
            // lbRelacion
            // 
            this.lbRelacion.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbRelacion.AutoSize = true;
            this.tableLayoutPanel3.SetColumnSpan(this.lbRelacion, 2);
            this.lbRelacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRelacion.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lbRelacion.Location = new System.Drawing.Point(13, 202);
            this.lbRelacion.Name = "lbRelacion";
            this.lbRelacion.Size = new System.Drawing.Size(481, 39);
            this.lbRelacion.TabIndex = 1;
            this.lbRelacion.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel7.SetColumnSpan(this.groupBox2, 9);
            this.groupBox2.Controls.Add(this.tableLayoutPanel5);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.groupBox2.Location = new System.Drawing.Point(26, 737);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4);
            this.tableLayoutPanel7.SetRowSpan(this.groupBox2, 2);
            this.groupBox2.Size = new System.Drawing.Size(1252, 118);
            this.groupBox2.TabIndex = 30;
            this.groupBox2.TabStop = false;
            // 
            // tableLayoutPanel5
            // 
            this.tableLayoutPanel5.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel5.ColumnCount = 6;
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 0F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 0F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 0F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 0F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 0F));
            this.tableLayoutPanel5.Controls.Add(this.lblTotal, 5, 1);
            this.tableLayoutPanel5.Controls.Add(this.lblTotales2, 4, 1);
            this.tableLayoutPanel5.Controls.Add(this.lblTotalArticulos, 2, 1);
            this.tableLayoutPanel5.Controls.Add(this.lblTotales1, 1, 1);
            this.tableLayoutPanel5.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tableLayoutPanel5.Location = new System.Drawing.Point(8, 23);
            this.tableLayoutPanel5.Margin = new System.Windows.Forms.Padding(4);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            this.tableLayoutPanel5.RowCount = 3;
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 21.73913F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 69.56522F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.695652F));
            this.tableLayoutPanel5.Size = new System.Drawing.Size(1233, 87);
            this.tableLayoutPanel5.TabIndex = 48;
            // 
            // lblTotal
            // 
            this.lblTotal.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblTotal.Location = new System.Drawing.Point(1236, 18);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(1, 60);
            this.lblTotal.TabIndex = 11;
            this.lblTotal.Text = "00.00";
            // 
            // lblTotales2
            // 
            this.lblTotales2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotales2.AutoEllipsis = true;
            this.lblTotales2.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotales2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblTotales2.Location = new System.Drawing.Point(1236, 18);
            this.lblTotales2.Name = "lblTotales2";
            this.lblTotales2.Size = new System.Drawing.Size(1, 60);
            this.lblTotales2.TabIndex = 9;
            this.lblTotales2.Text = "Total: ";
            this.lblTotales2.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblTotalArticulos
            // 
            this.lblTotalArticulos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalArticulos.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalArticulos.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblTotalArticulos.Location = new System.Drawing.Point(1236, 18);
            this.lblTotalArticulos.Name = "lblTotalArticulos";
            this.lblTotalArticulos.Size = new System.Drawing.Size(1, 60);
            this.lblTotalArticulos.TabIndex = 10;
            this.lblTotalArticulos.Text = "00";
            // 
            // lblTotales1
            // 
            this.lblTotales1.AutoEllipsis = true;
            this.lblTotales1.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotales1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblTotales1.Location = new System.Drawing.Point(3, 18);
            this.lblTotales1.Name = "lblTotales1";
            this.lblTotales1.Size = new System.Drawing.Size(1226, 59);
            this.lblTotales1.TabIndex = 0;
            this.lblTotales1.Text = "Artículos: 00        Total: 00.00";
            this.lblTotales1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbRFCCliente
            // 
            this.tbRFCCliente.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tbRFCCliente.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tableLayoutPanel7.SetColumnSpan(this.tbRFCCliente, 2);
            this.tbRFCCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbRFCCliente.Location = new System.Drawing.Point(27, 54);
            this.tbRFCCliente.Margin = new System.Windows.Forms.Padding(4);
            this.tbRFCCliente.MaxLength = 13;
            this.tbRFCCliente.Name = "tbRFCCliente";
            this.tbRFCCliente.Size = new System.Drawing.Size(248, 30);
            this.tbRFCCliente.TabIndex = 4;
            // 
            // lbRFC
            // 
            this.lbRFC.AutoSize = true;
            this.lbRFC.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRFC.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lbRFC.Location = new System.Drawing.Point(27, 22);
            this.lbRFC.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbRFC.Name = "lbRFC";
            this.lbRFC.Size = new System.Drawing.Size(118, 25);
            this.lbRFC.TabIndex = 27;
            this.lbRFC.Text = "RFC Cliente";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label2.Location = new System.Drawing.Point(328, 22);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(193, 25);
            this.label2.TabIndex = 32;
            this.label2.Text = "Razón Social Cliente";
            // 
            // tbRZCliente
            // 
            this.tbRZCliente.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tbRZCliente.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tableLayoutPanel7.SetColumnSpan(this.tbRZCliente, 2);
            this.tbRZCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbRZCliente.Location = new System.Drawing.Point(328, 54);
            this.tbRZCliente.Margin = new System.Windows.Forms.Padding(4);
            this.tbRZCliente.Name = "tbRZCliente";
            this.tbRZCliente.Size = new System.Drawing.Size(429, 30);
            this.tbRZCliente.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label3.Location = new System.Drawing.Point(811, 22);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 25);
            this.label3.TabIndex = 35;
            this.label3.Text = "Almacen";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label4.Location = new System.Drawing.Point(1087, 22);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(98, 25);
            this.label4.TabIndex = 40;
            this.label4.Text = "Vendedor";
            // 
            // errorProvider1
            // 
            this.errorProvider1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider1.ContainerControl = this;
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label25.Location = new System.Drawing.Point(143, 769);
            this.label25.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(0, 16);
            this.label25.TabIndex = 39;
            // 
            // labelAtajos
            // 
            this.labelAtajos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelAtajos.AutoSize = true;
            this.tableLayoutPanel7.SetColumnSpan(this.labelAtajos, 18);
            this.labelAtajos.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.labelAtajos.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.labelAtajos.Location = new System.Drawing.Point(3, 864);
            this.labelAtajos.Name = "labelAtajos";
            this.labelAtajos.Size = new System.Drawing.Size(1813, 36);
            this.labelAtajos.TabIndex = 46;
            this.labelAtajos.Text = resources.GetString("labelAtajos.Text");
            this.labelAtajos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelAtajos.Visible = false;
            // 
            // gpVenta
            // 
            this.gpVenta.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gpVenta.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tableLayoutPanel7.SetColumnSpan(this.gpVenta, 9);
            this.gpVenta.Controls.Add(this.tableLayoutPanel2);
            this.gpVenta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.gpVenta.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpVenta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.gpVenta.Location = new System.Drawing.Point(27, 94);
            this.gpVenta.Margin = new System.Windows.Forms.Padding(4);
            this.gpVenta.Name = "gpVenta";
            this.gpVenta.Padding = new System.Windows.Forms.Padding(4);
            this.tableLayoutPanel7.SetRowSpan(this.gpVenta, 10);
            this.gpVenta.Size = new System.Drawing.Size(1250, 637);
            this.gpVenta.TabIndex = 1;
            this.gpVenta.TabStop = false;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel2.ColumnCount = 11;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 0.8816828F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18.61472F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 2.489177F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 2.056277F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 49.45887F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 2.705628F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 2.056277F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 7.94393F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 0.9929913F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 11.75848F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 0.8810992F));
            this.tableLayoutPanel2.Controls.Add(this.pictureBox5, 2, 0);
            this.tableLayoutPanel2.Controls.Add(this.DGVVenta, 1, 3);
            this.tableLayoutPanel2.Controls.Add(this.pictureBox3, 5, 0);
            this.tableLayoutPanel2.Controls.Add(this.cmbUnidad, 9, 1);
            this.tableLayoutPanel2.Controls.Add(this.label5, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.label8, 9, 0);
            this.tableLayoutPanel2.Controls.Add(this.tbCodigoArticulo, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.tbCant, 7, 1);
            this.tableLayoutPanel2.Controls.Add(this.label6, 4, 0);
            this.tableLayoutPanel2.Controls.Add(this.label7, 7, 0);
            this.tableLayoutPanel2.Controls.Add(this.tbNombreArticulo, 4, 1);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(12, 23);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(4);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 5;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5.611372F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.440636F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 2.665091F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 83.50617F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 1.776727F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(1236, 605);
            this.tableLayoutPanel2.TabIndex = 70;
            // 
            // pictureBox5
            // 
            this.pictureBox5.Image = global::WindowsForms.Properties.Resources.iconoCR;
            this.pictureBox5.Location = new System.Drawing.Point(244, 4);
            this.pictureBox5.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(20, 18);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox5.TabIndex = 71;
            this.pictureBox5.TabStop = false;
            // 
            // DGVVenta
            // 
            this.DGVVenta.AllowUserToAddRows = false;
            this.DGVVenta.AllowUserToDeleteRows = false;
            this.DGVVenta.AllowUserToResizeColumns = false;
            this.DGVVenta.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 19F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.DGVVenta.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.DGVVenta.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DGVVenta.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGVVenta.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.DGVVenta.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tableLayoutPanel2.SetColumnSpan(this.DGVVenta, 9);
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.ControlLightLight;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DGVVenta.DefaultCellStyle = dataGridViewCellStyle6;
            this.DGVVenta.EnableHeadersVisualStyles = false;
            this.DGVVenta.Location = new System.Drawing.Point(13, 89);
            this.DGVVenta.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.DGVVenta.Name = "DGVVenta";
            this.DGVVenta.ReadOnly = true;
            this.DGVVenta.RowHeadersWidth = 51;
            this.DGVVenta.RowTemplate.Height = 26;
            this.DGVVenta.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGVVenta.Size = new System.Drawing.Size(1204, 501);
            this.DGVVenta.TabIndex = 18;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = global::WindowsForms.Properties.Resources.iconoCR;
            this.pictureBox3.Location = new System.Drawing.Point(911, 4);
            this.pictureBox3.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(20, 18);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox3.TabIndex = 27;
            this.pictureBox3.TabStop = false;
            // 
            // cmbUnidad
            // 
            this.cmbUnidad.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbUnidad.Enabled = false;
            this.cmbUnidad.FormattingEnabled = true;
            this.cmbUnidad.Location = new System.Drawing.Point(1078, 35);
            this.cmbUnidad.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbUnidad.Name = "cmbUnidad";
            this.cmbUnidad.Size = new System.Drawing.Size(139, 33);
            this.cmbUnidad.TabIndex = 15;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Dock = System.Windows.Forms.DockStyle.Left;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label5.Location = new System.Drawing.Point(14, 0);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(145, 33);
            this.label5.TabIndex = 8;
            this.label5.Text = "Código Artículo";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Dock = System.Windows.Forms.DockStyle.Left;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label8.Location = new System.Drawing.Point(1079, 0);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(74, 33);
            this.label8.TabIndex = 14;
            this.label8.Text = "Unidad";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tbCodigoArticulo
            // 
            this.tbCodigoArticulo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tbCodigoArticulo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tableLayoutPanel2.SetColumnSpan(this.tbCodigoArticulo, 2);
            this.tbCodigoArticulo.Location = new System.Drawing.Point(13, 35);
            this.tbCodigoArticulo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbCodigoArticulo.Name = "tbCodigoArticulo";
            this.tbCodigoArticulo.Size = new System.Drawing.Size(254, 30);
            this.tbCodigoArticulo.TabIndex = 2;
            // 
            // tbCant
            // 
            this.tbCant.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tbCant.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbCant.Location = new System.Drawing.Point(968, 35);
            this.tbCant.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbCant.Name = "tbCant";
            this.tbCant.Size = new System.Drawing.Size(92, 30);
            this.tbCant.TabIndex = 3;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Dock = System.Windows.Forms.DockStyle.Left;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label6.Location = new System.Drawing.Point(299, 0);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(151, 33);
            this.label6.TabIndex = 10;
            this.label6.Text = "Nombre Artículo";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Dock = System.Windows.Forms.DockStyle.Left;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label7.Location = new System.Drawing.Point(969, 0);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(54, 33);
            this.label7.TabIndex = 12;
            this.label7.Text = "Cant";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tbNombreArticulo
            // 
            this.tbNombreArticulo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tbNombreArticulo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tableLayoutPanel2.SetColumnSpan(this.tbNombreArticulo, 2);
            this.tbNombreArticulo.Enabled = false;
            this.tbNombreArticulo.Location = new System.Drawing.Point(298, 35);
            this.tbNombreArticulo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbNombreArticulo.Name = "tbNombreArticulo";
            this.tbNombreArticulo.Size = new System.Drawing.Size(639, 30);
            this.tbNombreArticulo.TabIndex = 11;
            // 
            // cmbVendedor
            // 
            this.cmbVendedor.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbVendedor.FormattingEnabled = true;
            this.cmbVendedor.Location = new System.Drawing.Point(1087, 54);
            this.cmbVendedor.Margin = new System.Windows.Forms.Padding(4);
            this.cmbVendedor.Name = "cmbVendedor";
            this.cmbVendedor.Size = new System.Drawing.Size(172, 33);
            this.cmbVendedor.TabIndex = 7;
            this.cmbVendedor.LostFocus += new System.EventHandler(this.cmbVendedor_lostFocus);
            // 
            // tableLayoutPanel7
            // 
            this.tableLayoutPanel7.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel7.ColumnCount = 19;
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 0.7654456F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 0.4920722F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.38753F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 1.685876F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 2.492166F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22.28289F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 1.685876F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 2.565464F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.46083F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 2.638763F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 10.84825F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 0.3029005F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 9.455569F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 3.957323F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 3.957323F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 3.957323F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 3.957323F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 3.957323F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 0.1005126F));
            this.tableLayoutPanel7.Controls.Add(this.groupBox1, 0, 18);
            this.tableLayoutPanel7.Controls.Add(this.groupBox2, 2, 14);
            this.tableLayoutPanel7.Controls.Add(this.lbRFC, 2, 2);
            this.tableLayoutPanel7.Controls.Add(this.tbRFCCliente, 2, 3);
            this.tableLayoutPanel7.Controls.Add(this.cmbVendedor, 10, 3);
            this.tableLayoutPanel7.Controls.Add(this.pictureBox2, 3, 2);
            this.tableLayoutPanel7.Controls.Add(this.label2, 5, 2);
            this.tableLayoutPanel7.Controls.Add(this.tbRZCliente, 5, 3);
            this.tableLayoutPanel7.Controls.Add(this.pictureBox1, 6, 2);
            this.tableLayoutPanel7.Controls.Add(this.label3, 8, 2);
            this.tableLayoutPanel7.Controls.Add(this.gpVenta, 2, 4);
            this.tableLayoutPanel7.Controls.Add(this.cmbAlmacen, 8, 3);
            this.tableLayoutPanel7.Controls.Add(this.label4, 10, 2);
            this.tableLayoutPanel7.Controls.Add(this.gpPago, 2, 16);
            this.tableLayoutPanel7.Controls.Add(this.gpPrecioSugerido, 12, 14);
            this.tableLayoutPanel7.Controls.Add(this.btnGuardar, 17, 17);
            this.tableLayoutPanel7.Controls.Add(this.gpNombreProducto, 12, 10);
            this.tableLayoutPanel7.Controls.Add(this.labelAtajos, 0, 17);
            this.tableLayoutPanel7.Controls.Add(this.pbGaleriaPromocion, 12, 6);
            this.tableLayoutPanel7.Controls.Add(this.label1, 12, 1);
            this.tableLayoutPanel7.Controls.Add(this.gpFormaPago, 8, 16);
            this.tableLayoutPanel7.Controls.Add(this.lblOportunidades, 12, 4);
            this.tableLayoutPanel7.ForeColor = System.Drawing.Color.Gray;
            this.tableLayoutPanel7.Location = new System.Drawing.Point(1, 2);
            this.tableLayoutPanel7.Margin = new System.Windows.Forms.Padding(4);
            this.tableLayoutPanel7.Name = "tableLayoutPanel7";
            this.tableLayoutPanel7.RowCount = 19;
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 1.280203F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 1.027018F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 2.824299F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 4.108073F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 17.26057F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5.27566F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.930607F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 2.850062F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 1.982652F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 1.451906F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.04714F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 2.719855F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 2.268603F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.622505F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.07804F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5.263158F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 0.7259528F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 3.629764F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.892922F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel7.Size = new System.Drawing.Size(1829, 998);
            this.tableLayoutPanel7.TabIndex = 51;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dataGridView1);
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Controls.Add(this.labelRef);
            this.groupBox1.Controls.Add(this.textBox2);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.comboBox1);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.groupBox1.Location = new System.Drawing.Point(734, 902);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(4, 54);
            this.groupBox1.TabIndex = 64;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Forma de Pago";
            this.groupBox1.Visible = false;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeColumns = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.Enabled = false;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.Location = new System.Drawing.Point(13, 111);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridView1.Name = "dataGridView1";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.Size = new System.Drawing.Size(377, 114);
            this.dataGridView1.TabIndex = 8;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(17, 97);
            this.textBox1.Margin = new System.Windows.Forms.Padding(4);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(501, 22);
            this.textBox1.TabIndex = 5;
            // 
            // labelRef
            // 
            this.labelRef.AutoSize = true;
            this.labelRef.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.labelRef.Location = new System.Drawing.Point(13, 76);
            this.labelRef.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelRef.Name = "labelRef";
            this.labelRef.Size = new System.Drawing.Size(73, 16);
            this.labelRef.TabIndex = 4;
            this.labelRef.Text = "Referencia";
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(341, 47);
            this.textBox2.Margin = new System.Windows.Forms.Padding(4);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(177, 22);
            this.textBox2.TabIndex = 3;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label11.Location = new System.Drawing.Point(337, 25);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(52, 16);
            this.label11.TabIndex = 2;
            this.label11.Text = "Importe";
            // 
            // comboBox1
            // 
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(17, 47);
            this.comboBox1.Margin = new System.Windows.Forms.Padding(4);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(287, 24);
            this.comboBox1.TabIndex = 1;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label12.Location = new System.Drawing.Point(13, 25);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(89, 16);
            this.label12.TabIndex = 0;
            this.label12.Text = "Tipo de pago";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::WindowsForms.Properties.Resources.iconoCR;
            this.pictureBox2.Location = new System.Drawing.Point(253, 26);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(20, 18);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 43;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(735, 26);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(21, 20);
            this.pictureBox1.TabIndex = 65;
            this.pictureBox1.TabStop = false;
            // 
            // pbGaleriaPromocion
            // 
            this.pbGaleriaPromocion.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel7.SetColumnSpan(this.pbGaleriaPromocion, 6);
            this.pbGaleriaPromocion.Image = global::WindowsForms.Properties.Resources.Logo_ACV_R_horizontal_;
            this.pbGaleriaPromocion.Location = new System.Drawing.Point(1290, 317);
            this.pbGaleriaPromocion.Margin = new System.Windows.Forms.Padding(4);
            this.pbGaleriaPromocion.Name = "pbGaleriaPromocion";
            this.tableLayoutPanel7.SetRowSpan(this.pbGaleriaPromocion, 2);
            this.pbGaleriaPromocion.Size = new System.Drawing.Size(525, 98);
            this.pbGaleriaPromocion.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pbGaleriaPromocion.TabIndex = 45;
            this.pbGaleriaPromocion.TabStop = false;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.tableLayoutPanel7.SetColumnSpan(this.label1, 6);
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(1289, 12);
            this.label1.Name = "label1";
            this.tableLayoutPanel7.SetRowSpan(this.label1, 3);
            this.label1.Size = new System.Drawing.Size(527, 78);
            this.label1.TabIndex = 66;
            this.label1.Text = "P.V. Súper";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblOportunidades
            // 
            this.lblOportunidades.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblOportunidades.AutoSize = true;
            this.tableLayoutPanel7.SetColumnSpan(this.lblOportunidades, 6);
            this.lblOportunidades.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOportunidades.ForeColor = System.Drawing.Color.Black;
            this.lblOportunidades.Location = new System.Drawing.Point(1290, 90);
            this.lblOportunidades.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblOportunidades.Name = "lblOportunidades";
            this.tableLayoutPanel7.SetRowSpan(this.lblOportunidades, 2);
            this.lblOportunidades.Size = new System.Drawing.Size(525, 223);
            this.lblOportunidades.TabIndex = 67;
            this.lblOportunidades.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblOportunidades.Visible = false;
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // WFPuntoDeVenta
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1827, 922);
            this.ControlBox = false;
            this.Controls.Add(this.tableLayoutPanel7);
            this.Controls.Add(this.label25);
            this.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(1362, 721);
            this.Name = "WFPuntoDeVenta";
            this.Text = "Punto De Venta";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.form_Close);
            this.Load += new System.EventHandler(this.WFPuntoDeVenta_Load);
            this.LocationChanged += new System.EventHandler(this.locacionCambiada);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.accionAtajos);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.WFPuntoDeVenta_KeyPress);
            this.gpPago.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.gpFormaPago.ResumeLayout(false);
            this.tableLayoutPanel6.ResumeLayout(false);
            this.tableLayoutPanel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVFormaDePago)).EndInit();
            this.gpPrecioSugerido.ResumeLayout(false);
            this.tableLayoutPanel4.ResumeLayout(false);
            this.gpNombreProducto.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVNombreDeProducto)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.tableLayoutPanel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.gpVenta.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGVVenta)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.tableLayoutPanel7.ResumeLayout(false);
            this.tableLayoutPanel7.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbGaleriaPromocion)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void cmbVendedor_lostFocus(object sender, System.EventArgs e)
        {
            tbCodigoArticulo.Select();
        }
        private void locacionCambiada(object sender, System.EventArgs e)
        {
            this.Location = new Point(0, 0);

            return;
        }
        #endregion

        private System.Windows.Forms.ComboBox cmbAlmacen;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.GroupBox gpPago;
        private System.Windows.Forms.Label lblPorPagarTexto;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.GroupBox gpFormaPago;
        private System.Windows.Forms.DataGridView DGVFormaDePago;
        private System.Windows.Forms.TextBox tbReferencia;
        private System.Windows.Forms.Label lblReferencia;
        private System.Windows.Forms.TextBox tbImporte;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.ComboBox cmbTipoDePago;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.GroupBox gpPrecioSugerido;
        private System.Windows.Forms.Label lbPrecioSugerido;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label lbPrecioVenta;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.GroupBox gpNombreProducto;
        private System.Windows.Forms.DataGridView DGVNombreDeProducto;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lblTotales1;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.DataGridView DGVVenta;
        private System.Windows.Forms.ComboBox cmbUnidad;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox tbCant;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox tbNombreArticulo;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox tbCodigoArticulo;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox tbRFCCliente;
        private System.Windows.Forms.Label lbRFC;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbRZCliente;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.PictureBox pbGaleriaPromocion;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label labelAtajos;
        private System.Windows.Forms.GroupBox gpVenta;
        private System.Windows.Forms.ComboBox cmbVendedor;
        private System.Windows.Forms.Label lblTotalArticulos;
        private System.Windows.Forms.Label lblPorPagarMonto;
        private System.Windows.Forms.Label lblPagado;
        private System.Windows.Forms.Label lblAPagar;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel6;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel7;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label labelRef;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label lbRelacion;
        private System.Windows.Forms.Label label1;
        private Label lblTotal;
        private Label lblTotales2;
        private Timer timer1;
        private Label lblOportunidades;
    }
}