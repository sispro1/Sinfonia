using Core.Modelos;
using System;
using System.Windows.Forms;
using FunGenerales;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using Reportes;
//using PV_CV.Modelos;

namespace WindowsForms.Auditoria
{
    public partial class WFAuditoria : Form
    {
        string Almacenes = "";
        string Familias = "";
        string LineaNegocios = "";
        SqlDataReader TB;
        string claveQuien = "";
        string claveAgregar = "";
        string lineaConFamilias = "";

        String LetraLinea = "";


        List<string> lineaNegocio = new List<string>();

        List<string> familias = new List<string>();

        List<string> lineasFamilias = new List<string>();

        List<Consulta> lstConsultas = new List<Consulta>();

        #region Parametros

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView dgvArticulos;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lbCantidad;
        private System.Windows.Forms.Button btnIniciar;
        private System.Windows.Forms.Panel pnlAlmacenes;
        private System.Windows.Forms.ListBox lbFamilias;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.Label lblTotalFamilias;
        private System.Windows.Forms.Panel gridArticulos;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.CheckBox chkSuper;
        private System.Windows.Forms.CheckBox chkMayoreo;
        private System.Windows.Forms.CheckBox chkMerma;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.CheckBox chkMayoreoMascota;
        private Label label2;
        private ComboBox cmbQuienAudita;
        private Label label4;
        private Label lblTotalLineas;
        private ComboBox cmbLineFiltro;
        private Label label10;
        private Label labelFamilias;
        private ComboBox cmbFamiliaLineas;
        private Button btnAgregarLInea;
        private Button btnLimpiarCombos;
        private Button button1;
        private CheckBox checSuper12;
        private CheckBox checkMayoreo12;
        private CheckBox checkMayoreo15;
        private CheckBox checksuper10;
        private CheckBox checkMayoreo10;
        private System.Windows.Forms.CheckBox chkSuperMascota;

        #endregion
        public WFAuditoria()
        {

            InitializeComponent();

        }

        private void WFAuditoria_Load(object sender, EventArgs e)
        {


            if (Sesion.usuario.sucursal.Equals("CUAUTLA"))
            {
                //MessageBox.Show("es cuautla");

                pnlAlmacenes.Visible = true;
                chkSuperMascota.Visible = false;
                chkMayoreoMascota.Visible = false;

                chkSuper.Visible = false;
                chkMayoreo.Visible = false;
                chkMerma.Visible = false;

                chkSuperMascota.Visible = false;
                chkMayoreoMascota.Visible = false;
                ///////////// ocualtos///////////////


                checSuper12.Visible = true;
                checkMayoreo12.Visible = true;

                checkMayoreo15.Visible = true;

                checksuper10.Visible = true;
                checkMayoreo10.Visible = true;


            }
            else
            {
                pnlAlmacenes.Visible = true;
                chkSuperMascota.Visible = true;
                chkMayoreoMascota.Visible = true;

                chkSuper.Visible = true;
                chkMayoreo.Visible = true;
                chkMerma.Visible = true;

                chkSuperMascota.Visible = true;
                chkMayoreoMascota.Visible = true;


                checSuper12.Visible = false;
                checkMayoreo12.Visible = false;

                checkMayoreo15.Visible = false;

                checksuper10.Visible = false;
                checkMayoreo10.Visible = false;
            }

            ///////////// ocualtos///////////////





            cmbQuienAudita.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbQuienAudita.Items.Add("Gerente");
            cmbQuienAudita.Items.Add("Auditores");
            cmbQuienAudita.Items.Add("Jefe Auditoria");

            Variables.CadCon = Core.Auxiliares.CadenaConexionBD.obtenerCadenaConexion();
            lblTotalFamilias.Text = "--";
            lblTotalLineas.Text = "--";


            BD.FCombo(cmbLineFiltro, "select clave+'   '+descripcion from linea_negocio ORDER BY clave");
            BD.FCombo(cmbFamiliaLineas, "SELECT clave+'   '+descripcion from familia ORDER BY clave");





        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            lbFamilias.Items.RemoveAt(lbFamilias.SelectedIndex);
            lblTotalFamilias.Text = lbFamilias.Items.Count.ToString();
            Pon_Articulos();
        }


        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.dgvArticulos = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label6 = new System.Windows.Forms.Label();
            this.lbCantidad = new System.Windows.Forms.Label();
            this.btnIniciar = new System.Windows.Forms.Button();
            this.pnlAlmacenes = new System.Windows.Forms.Panel();
            this.checSuper12 = new System.Windows.Forms.CheckBox();
            this.chkMerma = new System.Windows.Forms.CheckBox();
            this.checkMayoreo12 = new System.Windows.Forms.CheckBox();
            this.chkMayoreo = new System.Windows.Forms.CheckBox();
            this.chkSuper = new System.Windows.Forms.CheckBox();
            this.lbFamilias = new System.Windows.Forms.ListBox();
            this.label8 = new System.Windows.Forms.Label();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.lblTotalFamilias = new System.Windows.Forms.Label();
            this.gridArticulos = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.lblTotalLineas = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.checksuper10 = new System.Windows.Forms.CheckBox();
            this.checkMayoreo15 = new System.Windows.Forms.CheckBox();
            this.btnLimpiarCombos = new System.Windows.Forms.Button();
            this.btnAgregarLInea = new System.Windows.Forms.Button();
            this.labelFamilias = new System.Windows.Forms.Label();
            this.cmbFamiliaLineas = new System.Windows.Forms.ComboBox();
            this.cmbLineFiltro = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbQuienAudita = new System.Windows.Forms.ComboBox();
            this.chkMayoreoMascota = new System.Windows.Forms.CheckBox();
            this.chkSuperMascota = new System.Windows.Forms.CheckBox();
            this.button1 = new System.Windows.Forms.Button();
            this.checkMayoreo10 = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvArticulos)).BeginInit();
            this.pnlAlmacenes.SuspendLayout();
            this.gridArticulos.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(8, 22);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nombre";
            // 
            // txtNombre
            // 
            this.txtNombre.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNombre.Location = new System.Drawing.Point(12, 42);
            this.txtNombre.Margin = new System.Windows.Forms.Padding(4);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.ReadOnly = true;
            this.txtNombre.Size = new System.Drawing.Size(359, 29);
            this.txtNombre.TabIndex = 1;
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnLimpiar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnLimpiar.Location = new System.Drawing.Point(504, 355);
            this.btnLimpiar.Margin = new System.Windows.Forms.Padding(4);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(133, 38);
            this.btnLimpiar.TabIndex = 9;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Visible = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label5.Location = new System.Drawing.Point(17, 11);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(75, 20);
            this.label5.TabIndex = 10;
            this.label5.Text = "Artículos";
            // 
            // dgvArticulos
            // 
            this.dgvArticulos.AllowUserToAddRows = false;
            this.dgvArticulos.AllowUserToDeleteRows = false;
            this.dgvArticulos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvArticulos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvArticulos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvArticulos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4});
            this.dgvArticulos.EnableHeadersVisualStyles = false;
            this.dgvArticulos.Location = new System.Drawing.Point(20, 33);
            this.dgvArticulos.Margin = new System.Windows.Forms.Padding(4);
            this.dgvArticulos.Name = "dgvArticulos";
            this.dgvArticulos.ReadOnly = true;
            this.dgvArticulos.RowHeadersVisible = false;
            this.dgvArticulos.RowHeadersWidth = 51;
            this.dgvArticulos.Size = new System.Drawing.Size(1016, 191);
            this.dgvArticulos.TabIndex = 11;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Falilia";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Clave";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Descripción";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "ID";
            this.Column4.MinimumWidth = 6;
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            this.Column4.Visible = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label6.Location = new System.Drawing.Point(16, 73);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(150, 20);
            this.label6.TabIndex = 12;
            this.label6.Text = "Productos en total:";
            // 
            // lbCantidad
            // 
            this.lbCantidad.AutoSize = true;
            this.lbCantidad.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCantidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lbCantidad.Location = new System.Drawing.Point(201, 74);
            this.lbCantidad.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbCantidad.Name = "lbCantidad";
            this.lbCantidad.Size = new System.Drawing.Size(21, 20);
            this.lbCantidad.TabIndex = 13;
            this.lbCantidad.Text = "--";
            // 
            // btnIniciar
            // 
            this.btnIniciar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnIniciar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnIniciar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIniciar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIniciar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnIniciar.Location = new System.Drawing.Point(504, 408);
            this.btnIniciar.Margin = new System.Windows.Forms.Padding(4);
            this.btnIniciar.Name = "btnIniciar";
            this.btnIniciar.Size = new System.Drawing.Size(133, 37);
            this.btnIniciar.TabIndex = 14;
            this.btnIniciar.Text = "Generar";
            this.btnIniciar.UseVisualStyleBackColor = false;
            this.btnIniciar.Click += new System.EventHandler(this.btnIniciar_Click);
            // 
            // pnlAlmacenes
            // 
            this.pnlAlmacenes.Controls.Add(this.checSuper12);
            this.pnlAlmacenes.Controls.Add(this.chkMerma);
            this.pnlAlmacenes.Controls.Add(this.checkMayoreo12);
            this.pnlAlmacenes.Controls.Add(this.chkMayoreo);
            this.pnlAlmacenes.Controls.Add(this.chkSuper);
            this.pnlAlmacenes.Location = new System.Drawing.Point(16, 98);
            this.pnlAlmacenes.Margin = new System.Windows.Forms.Padding(4);
            this.pnlAlmacenes.Name = "pnlAlmacenes";
            this.pnlAlmacenes.Size = new System.Drawing.Size(575, 58);
            this.pnlAlmacenes.TabIndex = 3;
            // 
            // checSuper12
            // 
            this.checSuper12.AutoSize = true;
            this.checSuper12.Location = new System.Drawing.Point(8, 2);
            this.checSuper12.Margin = new System.Windows.Forms.Padding(4);
            this.checSuper12.Name = "checSuper12";
            this.checSuper12.Size = new System.Drawing.Size(134, 24);
            this.checSuper12.TabIndex = 49;
            this.checSuper12.Text = "Super Bod-12";
            this.checSuper12.UseVisualStyleBackColor = true;
            // 
            // chkMerma
            // 
            this.chkMerma.AutoSize = true;
            this.chkMerma.Location = new System.Drawing.Point(339, 2);
            this.chkMerma.Margin = new System.Windows.Forms.Padding(4);
            this.chkMerma.Name = "chkMerma";
            this.chkMerma.Size = new System.Drawing.Size(83, 24);
            this.chkMerma.TabIndex = 3;
            this.chkMerma.Text = "Merma";
            this.chkMerma.UseVisualStyleBackColor = true;
            // 
            // checkMayoreo12
            // 
            this.checkMayoreo12.AutoSize = true;
            this.checkMayoreo12.Location = new System.Drawing.Point(192, 0);
            this.checkMayoreo12.Margin = new System.Windows.Forms.Padding(4);
            this.checkMayoreo12.Name = "checkMayoreo12";
            this.checkMayoreo12.Size = new System.Drawing.Size(154, 24);
            this.checkMayoreo12.TabIndex = 49;
            this.checkMayoreo12.Text = "Mayoreo Bod-12";
            this.checkMayoreo12.UseVisualStyleBackColor = true;
            // 
            // chkMayoreo
            // 
            this.chkMayoreo.AutoSize = true;
            this.chkMayoreo.Location = new System.Drawing.Point(184, 2);
            this.chkMayoreo.Margin = new System.Windows.Forms.Padding(4);
            this.chkMayoreo.Name = "chkMayoreo";
            this.chkMayoreo.Size = new System.Drawing.Size(95, 24);
            this.chkMayoreo.TabIndex = 2;
            this.chkMayoreo.Text = "Mayoreo";
            this.chkMayoreo.UseVisualStyleBackColor = true;
            // 
            // chkSuper
            // 
            this.chkSuper.AutoSize = true;
            this.chkSuper.Location = new System.Drawing.Point(56, 1);
            this.chkSuper.Margin = new System.Windows.Forms.Padding(4);
            this.chkSuper.Name = "chkSuper";
            this.chkSuper.Size = new System.Drawing.Size(75, 24);
            this.chkSuper.TabIndex = 1;
            this.chkSuper.Text = "Super";
            this.chkSuper.UseVisualStyleBackColor = true;
            // 
            // lbFamilias
            // 
            this.lbFamilias.FormattingEnabled = true;
            this.lbFamilias.ItemHeight = 16;
            this.lbFamilias.Location = new System.Drawing.Point(678, 25);
            this.lbFamilias.Margin = new System.Windows.Forms.Padding(4);
            this.lbFamilias.Name = "lbFamilias";
            this.lbFamilias.Size = new System.Drawing.Size(372, 324);
            this.lbFamilias.TabIndex = 32;
            this.lbFamilias.SelectedIndexChanged += new System.EventHandler(this.lbFamilias_SelectedIndexChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label8.Location = new System.Drawing.Point(8, 75);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(92, 20);
            this.label8.TabIndex = 34;
            this.label8.Text = "Almacenes";
            // 
            // checkBox1
            // 
            this.checkBox1.Location = new System.Drawing.Point(0, 0);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(104, 24);
            this.checkBox1.TabIndex = 0;
            // 
            // lblTotalFamilias
            // 
            this.lblTotalFamilias.AutoSize = true;
            this.lblTotalFamilias.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalFamilias.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lblTotalFamilias.Location = new System.Drawing.Point(201, 26);
            this.lblTotalFamilias.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalFamilias.Name = "lblTotalFamilias";
            this.lblTotalFamilias.Size = new System.Drawing.Size(21, 20);
            this.lblTotalFamilias.TabIndex = 36;
            this.lblTotalFamilias.Text = "--";
            // 
            // gridArticulos
            // 
            this.gridArticulos.Controls.Add(this.dgvArticulos);
            this.gridArticulos.Controls.Add(this.label5);
            this.gridArticulos.Location = new System.Drawing.Point(3, 471);
            this.gridArticulos.Margin = new System.Windows.Forms.Padding(4);
            this.gridArticulos.Name = "gridArticulos";
            this.gridArticulos.Size = new System.Drawing.Size(1040, 245);
            this.gridArticulos.TabIndex = 42;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.lblTotalLineas);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.lbCantidad);
            this.groupBox1.Controls.Add(this.lblTotalFamilias);
            this.groupBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.groupBox1.Location = new System.Drawing.Point(23, 338);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(473, 107);
            this.groupBox1.TabIndex = 43;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Resumen";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label4.Location = new System.Drawing.Point(253, 48);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(111, 20);
            this.label4.TabIndex = 37;
            this.label4.Text = "Lineas Total :";
            // 
            // lblTotalLineas
            // 
            this.lblTotalLineas.AutoSize = true;
            this.lblTotalLineas.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalLineas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lblTotalLineas.Location = new System.Drawing.Point(401, 48);
            this.lblTotalLineas.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalLineas.Name = "lblTotalLineas";
            this.lblTotalLineas.Size = new System.Drawing.Size(21, 20);
            this.lblTotalLineas.TabIndex = 38;
            this.lblTotalLineas.Text = "--";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label9.Location = new System.Drawing.Point(35, 26);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(137, 20);
            this.label9.TabIndex = 35;
            this.label9.Text = "Familias en total:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.checkMayoreo10);
            this.groupBox2.Controls.Add(this.checksuper10);
            this.groupBox2.Controls.Add(this.checkMayoreo15);
            this.groupBox2.Controls.Add(this.btnLimpiarCombos);
            this.groupBox2.Controls.Add(this.btnAgregarLInea);
            this.groupBox2.Controls.Add(this.labelFamilias);
            this.groupBox2.Controls.Add(this.cmbFamiliaLineas);
            this.groupBox2.Controls.Add(this.cmbLineFiltro);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.cmbQuienAudita);
            this.groupBox2.Controls.Add(this.chkMayoreoMascota);
            this.groupBox2.Controls.Add(this.chkSuperMascota);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.txtNombre);
            this.groupBox2.Controls.Add(this.pnlAlmacenes);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.groupBox2.Location = new System.Drawing.Point(23, 16);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox2.Size = new System.Drawing.Size(647, 312);
            this.groupBox2.TabIndex = 44;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Datos auditoría";
            // 
            // checksuper10
            // 
            this.checksuper10.AutoSize = true;
            this.checksuper10.Location = new System.Drawing.Point(86, 129);
            this.checksuper10.Margin = new System.Windows.Forms.Padding(4);
            this.checksuper10.Name = "checksuper10";
            this.checksuper10.Size = new System.Drawing.Size(134, 24);
            this.checksuper10.TabIndex = 51;
            this.checksuper10.Text = "Super Bod-10";
            this.checksuper10.UseVisualStyleBackColor = true;
            // 
            // checkMayoreo15
            // 
            this.checkMayoreo15.AutoSize = true;
            this.checkMayoreo15.Location = new System.Drawing.Point(426, 99);
            this.checkMayoreo15.Margin = new System.Windows.Forms.Padding(4);
            this.checkMayoreo15.Name = "checkMayoreo15";
            this.checkMayoreo15.Size = new System.Drawing.Size(154, 24);
            this.checkMayoreo15.TabIndex = 50;
            this.checkMayoreo15.Text = "Mayoreo Bod-15";
            this.checkMayoreo15.UseVisualStyleBackColor = true;
            // 
            // btnLimpiarCombos
            // 
            this.btnLimpiarCombos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnLimpiarCombos.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnLimpiarCombos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiarCombos.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiarCombos.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnLimpiarCombos.Location = new System.Drawing.Point(425, 260);
            this.btnLimpiarCombos.Margin = new System.Windows.Forms.Padding(4);
            this.btnLimpiarCombos.Name = "btnLimpiarCombos";
            this.btnLimpiarCombos.Size = new System.Drawing.Size(100, 32);
            this.btnLimpiarCombos.TabIndex = 48;
            this.btnLimpiarCombos.Text = "Limpiar";
            this.btnLimpiarCombos.UseVisualStyleBackColor = false;
            this.btnLimpiarCombos.Click += new System.EventHandler(this.btnLimpiarCombos_Click);
            // 
            // btnAgregarLInea
            // 
            this.btnAgregarLInea.BackColor = System.Drawing.Color.ForestGreen;
            this.btnAgregarLInea.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnAgregarLInea.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregarLInea.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgregarLInea.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnAgregarLInea.Location = new System.Drawing.Point(535, 260);
            this.btnAgregarLInea.Margin = new System.Windows.Forms.Padding(4);
            this.btnAgregarLInea.Name = "btnAgregarLInea";
            this.btnAgregarLInea.Size = new System.Drawing.Size(100, 32);
            this.btnAgregarLInea.TabIndex = 47;
            this.btnAgregarLInea.Text = "Agregar";
            this.btnAgregarLInea.UseVisualStyleBackColor = false;
            this.btnAgregarLInea.Click += new System.EventHandler(this.btnAgregarLInea_Click);
            // 
            // labelFamilias
            // 
            this.labelFamilias.AutoSize = true;
            this.labelFamilias.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelFamilias.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.labelFamilias.Location = new System.Drawing.Point(24, 239);
            this.labelFamilias.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelFamilias.Name = "labelFamilias";
            this.labelFamilias.Size = new System.Drawing.Size(72, 20);
            this.labelFamilias.TabIndex = 46;
            this.labelFamilias.Text = "Familias";
            // 
            // cmbFamiliaLineas
            // 
            this.cmbFamiliaLineas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFamiliaLineas.FormattingEnabled = true;
            this.cmbFamiliaLineas.Location = new System.Drawing.Point(10, 263);
            this.cmbFamiliaLineas.Margin = new System.Windows.Forms.Padding(4);
            this.cmbFamiliaLineas.Name = "cmbFamiliaLineas";
            this.cmbFamiliaLineas.Size = new System.Drawing.Size(407, 28);
            this.cmbFamiliaLineas.TabIndex = 45;
            // 
            // cmbLineFiltro
            // 
            this.cmbLineFiltro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLineFiltro.FormattingEnabled = true;
            this.cmbLineFiltro.Location = new System.Drawing.Point(17, 196);
            this.cmbLineFiltro.Margin = new System.Windows.Forms.Padding(4);
            this.cmbLineFiltro.Name = "cmbLineFiltro";
            this.cmbLineFiltro.Size = new System.Drawing.Size(215, 28);
            this.cmbLineFiltro.TabIndex = 44;
            this.cmbLineFiltro.SelectedIndexChanged += new System.EventHandler(this.cmbLineFiltro_SelectedIndexChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label10.Location = new System.Drawing.Point(32, 174);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(50, 20);
            this.label10.TabIndex = 43;
            this.label10.Text = "Linea";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label2.Location = new System.Drawing.Point(451, 20);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(105, 20);
            this.label2.TabIndex = 39;
            this.label2.Text = "Quien Audita";
            // 
            // cmbQuienAudita
            // 
            this.cmbQuienAudita.FormattingEnabled = true;
            this.cmbQuienAudita.Location = new System.Drawing.Point(423, 47);
            this.cmbQuienAudita.Name = "cmbQuienAudita";
            this.cmbQuienAudita.Size = new System.Drawing.Size(168, 28);
            this.cmbQuienAudita.TabIndex = 38;
            this.cmbQuienAudita.SelectedIndexChanged += new System.EventHandler(this.cmbQuienAudita_SelectedIndexChanged);
            // 
            // chkMayoreoMascota
            // 
            this.chkMayoreoMascota.AutoSize = true;
            this.chkMayoreoMascota.Location = new System.Drawing.Point(301, 130);
            this.chkMayoreoMascota.Margin = new System.Windows.Forms.Padding(4);
            this.chkMayoreoMascota.Name = "chkMayoreoMascota";
            this.chkMayoreoMascota.Size = new System.Drawing.Size(177, 24);
            this.chkMayoreoMascota.TabIndex = 37;
            this.chkMayoreoMascota.Text = "Mayoreo_Mascotas";
            this.chkMayoreoMascota.UseVisualStyleBackColor = true;
            // 
            // chkSuperMascota
            // 
            this.chkSuperMascota.AutoSize = true;
            this.chkSuperMascota.Location = new System.Drawing.Point(88, 130);
            this.chkSuperMascota.Margin = new System.Windows.Forms.Padding(4);
            this.chkSuperMascota.Name = "chkSuperMascota";
            this.chkSuperMascota.Size = new System.Drawing.Size(148, 24);
            this.chkSuperMascota.TabIndex = 36;
            this.chkSuperMascota.Text = "Super_Mascota";
            this.chkSuperMascota.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Maroon;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button1.Location = new System.Drawing.Point(795, 360);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(112, 67);
            this.button1.TabIndex = 45;
            this.button1.Text = "AGREGAR";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // checkMayoreo10
            // 
            this.checkMayoreo10.AutoSize = true;
            this.checkMayoreo10.Location = new System.Drawing.Point(292, 128);
            this.checkMayoreo10.Margin = new System.Windows.Forms.Padding(4);
            this.checkMayoreo10.Name = "checkMayoreo10";
            this.checkMayoreo10.Size = new System.Drawing.Size(154, 24);
            this.checkMayoreo10.TabIndex = 52;
            this.checkMayoreo10.Text = "Mayoreo Bod-10";
            this.checkMayoreo10.UseVisualStyleBackColor = true;
            // 
            // WFAuditoria
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1086, 752);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnIniciar);
            this.Controls.Add(this.gridArticulos);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.lbFamilias);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "WFAuditoria";
            this.Text = "Auditoría";
            this.Load += new System.EventHandler(this.WFAuditoria_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvArticulos)).EndInit();
            this.pnlAlmacenes.ResumeLayout(false);
            this.pnlAlmacenes.PerformLayout();
            this.gridArticulos.ResumeLayout(false);
            this.gridArticulos.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }


        private void btnIniciar_Click(object sender, EventArgs e)
        {
            if (dgvArticulos.Rows.Count == 0 | (!chkSuper.Checked & !chkMayoreo.Checked & !chkMerma.Checked & !chkSuperMascota.Checked & !chkMayoreoMascota.Checked &
                !checSuper12.Checked & !checkMayoreo12.Checked & !checkMayoreo15.Checked & !checksuper10.Checked & !checkMayoreo10.Checked))
            {
                MessageBox.Show("Debe seleccionar algun almenos un almacen , alguna familia , Linea de Negocio");
            }
            else
            {
                if (MessageBox.Show("Presione SI para guardar la auditoría", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {

                    if (Sesion.usuario.sucursal.Equals("CUAUTLA"))
                    {


                        if (checSuper12.Checked) Almacenes = "1";
                        if (checkMayoreo12.Checked) Almacenes += Almacenes.Equals("") ? "2" : ",2";
                        if (checkMayoreo15.Checked) Almacenes += Almacenes.Equals("") ? "4" : ",4";

                        if (checksuper10.Checked) Almacenes += Almacenes.Equals("") ? "5" : ",5";
                        if (checkMayoreo10.Checked) Almacenes += Almacenes.Equals("") ? "6" : ",6";



                    }
                    else
                    {

                        if (chkSuper.Checked) Almacenes = "1";
                        if (chkMayoreo.Checked) Almacenes += Almacenes.Equals("") ? "2" : ",2";
                        if (chkMerma.Checked) Almacenes += Almacenes.Equals("") ? "3" : ",3";

                        if (chkSuperMascota.Checked) Almacenes += Almacenes.Equals("") ? "4" : ",4";
                        if (chkMayoreoMascota.Checked) Almacenes += Almacenes.Equals("") ? "5" : ",5";
                    }


                    string Familias = "";

                    foreach (Consulta item in lstConsultas)
                    {
                        string linea = item.Linea == "" ? "0" : item.Linea;
                        string familia = item.Familia == "" ? "00" : item.Familia;

                        Familias += linea + "-" + familia + ",";


                    }

                    BD.Ejecuta("INSERT INTO auditoria (id_almacen,nombre,id_auditoria_tipo,id_inicio,fecha_inicio,id_auditoria_estatus,clave_sincronizacion,familias,almacenes,consecutivo) VALUES ('1','" + txtNombre.Text + "','1','1',GETDATE(),'1','" + txtNombre.Text + "','" + Familias.Trim(',') + "','" + Almacenes + "','0')");
                    chkSuper.Checked = false;
                    chkMayoreo.Checked = false;
                    chkMerma.Checked = false;

                    chkSuperMascota.Checked = false;
                    chkMayoreoMascota.Checked = false;

                    lbFamilias.Items.Clear();
                    dgvArticulos.Rows.Clear();
                    MessageBox.Show("Auditoria generada");
                    this.Close();
                }
            }
        }


        private void btnLimpiarCombos_Click(object sender, EventArgs e)
        {

            cmbLineFiltro.Text = "";
            cmbFamiliaLineas.Text = "";

            BD.FCombo(cmbLineFiltro, "select clave+'   '+descripcion from linea_negocio ORDER BY clave");
            BD.FCombo(cmbFamiliaLineas, "SELECT clave+'   '+descripcion from familia ORDER BY clave");

        }

        //private void btnAgregarFamilia_Click(object sender, EventArgs e)
        //{
        //    if (cmbClave.Text.Equals(""))
        //    {
        //        MessageBox.Show("Debe seleccionar alguna familia");
        //    }
        //    else
        //    {
        //        if (cmbClave.Text.Substring(0, 2).Equals("ZZ"))
        //        {
        //            lbFamilias.Items.Clear();
        //            TB = BD.Tabla("SELECT clave+'   '+descripcion FROM familia WHERE clave NOT IN ('ZZ','ZK') ORDER BY clave");
        //            while (TB.Read()) lbFamilias.Items.Add(TB.GetString(0));
        //            if (Sesion.usuario.idSucursal.ToString().Equals("20")) lbFamilias.Items.Add("ZK");
        //            TB.Close();
        //        }
        //        else
        //        {
        //            lbFamilias.Items.Add(cmbClave.Text);
        //        }
        //        lblTotalFamilias.Text = lbFamilias.Items.Count.ToString();
        //        Funciones.DG(dgvArticulos);
        //        cmbClave.Text = "";
        //        Pon_Articulos();
        //    }
        //}



        //private void btnLineaNegocios_Click(object sender, EventArgs e)
        //{

        //    if (cmbLineaNegocios.Text.Equals(""))
        //    {
        //        MessageBox.Show("Debe seleccionar alguna Linea de Negocios");
        //    }
        //    else
        //    {
        //        lbFamilias.Items.Add(cmbLineaNegocios.Text);
        //        lblTotalLineas.Text = lbFamilias.Items.Count.ToString();
        //        Funciones.DG(dgvArticulos);
        //        cmbLineaNegocios.Text = "";
        //        pon_LineaNegocios();
        //    }
        //}


        private void cmbLineFiltro_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Convert.ToString(cmbLineFiltro.SelectedItem) != "")
            {
                String linea = cmbLineFiltro.SelectedItem.ToString();


                linea.IndexOf(linea);

                String LetraLinea = linea.Substring(0, 1);


                //labelFamilias.Visible = true;
                //cmbFamiliaLineas.Visible = true;


                BD.FCombo(cmbFamiliaLineas, "select fam.clave+ '-   ' +fam.descripcion " +
                                            "from articulo art " +
                                            "inner join familia fam on art.id_familia = fam.id_familia " +
                                            "inner join linea_negocio line on line.id_linea_negocio = art.id_linea_negocio " +
                                            "WHERE line.clave IN( '" + LetraLinea + "') group by fam.descripcion, line.clave, fam.clave ");

            }
            else
            {
                //labelFamilias.Visible = false;
                //cmbFamiliaLineas.Visible = false;
            }

        }


        private void btnAgregarLInea_Click(object sender, EventArgs e)
        {

            if (cmbFamiliaLineas.Text.Equals("") && cmbLineFiltro.Text.Equals(""))
            {

                MessageBox.Show("Debe seleccionar alguna  Linea / Familia");
            }
            else
            {
                Consulta con = new Consulta();
                String Linea = "";
                String Familia = "";

                if (!cmbLineFiltro.Text.Equals(""))
                {
                    Linea = cmbLineFiltro.Text.Substring(0, 1);

                }
                if (!cmbFamiliaLineas.Text.Equals(""))
                {
                    Familia = cmbFamiliaLineas.Text.Substring(0, 2);



                }
                con.Familia = Familia;
                con.Linea = Linea;

                lstConsultas.Add(con);


                lbFamilias.Items.Add(Linea + "-" + Familia);

            }




            /*
            //string linea = item.Linea;
            //string Familia = item.Familia;
            string query = "";

            if (Linea != "" && Familia == "")
            {
                query = "SELECT line.clave+'   '+line.descripcion,a.clave,a.desc_super FROM articulo a INNER JOIN linea_negocio line ON a.id_linea_negocio = line.id_linea_negocio WHERE a.activo = '1' AND line.clave IN('" + Linea + "') ORDER BY line.clave,a.clave";
            }
            if (Linea == "" && Familia != "")
            {
                query = "SELECT f.clave+'   '+f.descripcion,a.clave,a.desc_super FROM articulo a INNER JOIN familia f ON a.id_familia=f.id_familia WHERE a.activo='1' AND f.clave IN ('" + Familia + "') ORDER BY f.clave,a.clave";
            }
            if (Linea != "" && Familia != "")
            {
                query = "SELECT line.clave+'   '+line.descripcion,a.clave,a.desc_super FROM articulo a INNER JOIN linea_negocio line ON a.id_linea_negocio = line.id_linea_negocio inner join familia f on a.id_familia=f.id_familia WHERE a.activo = '1' AND line.clave IN('" + Linea + "') and f.clave in('" + Familia + "') ORDER BY line.clave,a.clave";
            }

            TB = BD.Tabla(query);

            while (TB.Read()) dgvArticulos.Rows.Add(TB.GetString(0), TB.GetString(1), TB.GetString(2));
            TB.Close();
            lbCantidad.Text = dgvArticulos.Rows.Count.ToString();
            Funciones.DG(dgvArticulos);


            */




            //if (cmbFamiliaLineas.Text.Equals("") && cmbLineFiltro.Text.Equals(""))
            //{
            //    MessageBox.Show("Debe seleccionar alguna  Linea / Familia");
            //}
            //else if (!cmbLineFiltro.Text.Equals("") && cmbFamiliaLineas.Text.Equals(""))
            //{

            //    lbFamilias.Items.Add(cmbLineFiltro.Text);
            //    lblTotalLineas.Text = lbFamilias.Items.Count.ToString();
            //    Funciones.DG(dgvArticulos);


            //    //agregarTodo();

            //    pon_LineaNegocios();

            //    cmbLineFiltro.Text = "";
            //    cmbFamiliaLineas.Text = "";
            //    //pon_LineaConfiltroFamilia();


            //}
            //else if (cmbLineFiltro.Text.Equals("") && !cmbFamiliaLineas.Text.Equals(""))
            //{

            //    if (cmbFamiliaLineas.Text.Substring(0, 2).Equals("ZZ"))
            //    {
            //        lbFamilias.Items.Clear();
            //        TB = BD.Tabla("SELECT clave+'   '+descripcion FROM familia WHERE clave NOT IN ('ZZ','ZK') ORDER BY clave");
            //        while (TB.Read()) lbFamilias.Items.Add(TB.GetString(0));
            //        if (Sesion.usuario.idSucursal.ToString().Equals("20")) lbFamilias.Items.Add("ZK");
            //        TB.Close();
            //    }
            //    else
            //    {
            //        lbFamilias.Items.Add(cmbFamiliaLineas.Text);
            //    }
            //    lblTotalFamilias.Text = lbFamilias.Items.Count.ToString();
            //    Funciones.DG(dgvArticulos);
            //    cmbFamiliaLineas.Text = "";
            //    cmbLineFiltro.Text = "";
            //    Pon_Articulos();

            //}
            //else if (!cmbLineFiltro.Text.Equals("") && !cmbFamiliaLineas.Text.Equals(""))
            //{


            //    lbFamilias.Items.Add(cmbLineFiltro.Text);
            //    lblTotalLineas.Text = lbFamilias.Items.Count.ToString();
            //    Funciones.DG(dgvArticulos);
            //    cmbLineFiltro.Text = "";
            //    //

            //    pon_LineasFamilias();

            //    cmbFamiliaLineas.Text = "";

            //}


        }



        public void pon_LineasFamilias()
        {


            //dgvArticulos.Rows.Clear();

            //List<string> querys = new List<string>();
            //foreach (Consulta item in lstConsultas)
            //{
            //    string linea = item.Linea;
            //    string Familia = item.Familia;
            //    string query = "";

            //    if(linea!="" && Familia == "")
            //    {
            //        query = "SELECT line.clave+'   '+line.descripcion,a.clave,a.desc_super FROM articulo a INNER JOIN linea_negocio line ON a.id_linea_negocio = line.id_linea_negocio WHERE a.activo = '1' AND line.clave IN(" + Familias + ") ORDER BY line.clave,a.clave";
            //    }
            //    if (linea == "" && Familia != "")
            //    {
            //        query = "SELECT f.clave+'   '+f.descripcion,a.clave,a.desc_super FROM articulo a INNER JOIN familia f ON a.id_familia=f.id_familia WHERE a.activo='1' AND f.clave IN (" + Familias + ") ORDER BY f.clave,a.clave";
            //    }
            //    if (linea != "" && Familia != "")
            //    {
            //        query= "SELECT line.clave+'   '+line.descripcion,a.clave,a.desc_super FROM articulo a INNER JOIN linea_negocio line ON a.id_linea_negocio = line.id_linea_negocio inner join familia f on a.id_familia=f.id_familia WHERE a.activo = '1' AND line.clave IN(" + Familias + ") and f.clave in('" + LetraLinea + "') ORDER BY line.clave,a.clave";
            //    }

            //    TB = BD.Tabla(item);

            //    while (TB.Read()) dgvArticulos.Rows.Add(TB.GetString(0), TB.GetString(1), TB.GetString(2));
            //    TB.Close();
            //    lbCantidad.Text = dgvArticulos.Rows.Count.ToString();
            //    Funciones.DG(dgvArticulos);

            //}

            ////foreach (string item in querys)
            ////{
            //    TB = BD.Tabla(item);

            //    while (TB.Read()) dgvArticulos.Rows.Add(TB.GetString(0), TB.GetString(1), TB.GetString(2));
            //    TB.Close();
            //    lbCantidad.Text = dgvArticulos.Rows.Count.ToString();
            //    Funciones.DG(dgvArticulos);
            ////}




            //Familias = "";
            //lblTotalLineas.Text = "";
            //lineaConFamilias = "";


            //for (Int16 Re = 0; Re < lbFamilias.Items.Count; Re++)
            //{

            //    if (!Familias.Equals("")) Familias += ",";
            //    Familias += "'" + lbFamilias.Items[Re].ToString().Substring(0, 2) + "'";

            //    String paraWhere=cmbFamiliaLineas.SelectedItem.ToString();

            //    paraWhere.IndexOf('-');

            //    LetraLinea = paraWhere.Substring(0, 2);


            //}
            //dgvArticulos.Rows.Clear();
            //if (!Familias.Equals(""))
            //{
            //    TB = BD.Tabla("SELECT line.clave+'   '+line.descripcion,a.clave,a.desc_super FROM articulo a INNER JOIN linea_negocio line ON a.id_linea_negocio = line.id_linea_negocio inner join familia f on a.id_familia=f.id_familia WHERE a.activo = '1' AND line.clave IN(" + Familias + ") and f.clave in('"+ LetraLinea + "') ORDER BY line.clave,a.clave");

            //    while (TB.Read()) dgvArticulos.Rows.Add(TB.GetString(0), TB.GetString(1), TB.GetString(2));
            //    TB.Close();
            //    lbCantidad.Text = dgvArticulos.Rows.Count.ToString();
            //    Funciones.DG(dgvArticulos);
            //}
            //btnLimpiar.Visible = false;

        }

        //public void pon_LineaConfiltroFamilia()
        //{
        //    Familias = "";
        //    lbCantidad.Text = "";

        //    for (Int16 Re = 0; Re < lbFamilias.Items.Count; Re++)
        //    {
        //        if (!Familias.Equals("")) Familias += ",";
        //        Familias += "'" + lbFamilias.Items[Re].ToString().Substring(0, 2) + "'";
        //    }



        //}

        private void Pon_Articulos()
        {
            Familias = "";
            lbCantidad.Text = "";
            for (Int16 Re = 0; Re < lbFamilias.Items.Count; Re++)
            {
                if (!Familias.Equals("")) Familias += ",";
                Familias += "'" + lbFamilias.Items[Re].ToString().Substring(0, 2) + "'";
            }
            dgvArticulos.Rows.Clear();
            if (!Familias.Equals(""))
            {
                TB = BD.Tabla("SELECT f.clave+'   '+f.descripcion,a.clave,a.desc_super FROM articulo a INNER JOIN familia f ON a.id_familia=f.id_familia WHERE a.activo='1' AND f.clave IN (" + Familias + ") ORDER BY f.clave,a.clave");
                while (TB.Read()) dgvArticulos.Rows.Add(TB.GetString(0), TB.GetString(1), TB.GetString(2));
                TB.Close();
                lbCantidad.Text = dgvArticulos.Rows.Count.ToString();
                Funciones.DG(dgvArticulos);
            }
            btnLimpiar.Visible = false;
        }



        private void pon_LineaNegocios()
        {

            Familias = "";
            lblTotalLineas.Text = "";

            for (Int16 Re = 0; Re < lbFamilias.Items.Count; Re++)
            {
                if (!Familias.Equals("")) Familias += ",";
                Familias += "'" + lbFamilias.Items[Re].ToString().Substring(0, 2) + "'";
            }
            dgvArticulos.Rows.Clear();
            if (!Familias.Equals(""))
            {
                TB = BD.Tabla("SELECT line.clave+'   '+line.descripcion,a.clave,a.desc_super FROM articulo a INNER JOIN linea_negocio line ON a.id_linea_negocio = line.id_linea_negocio WHERE a.activo = '1' AND line.clave IN(" + Familias + ") ORDER BY line.clave,a.clave");
                while (TB.Read()) dgvArticulos.Rows.Add(TB.GetString(0), TB.GetString(1), TB.GetString(2));
                TB.Close();
                lbCantidad.Text = dgvArticulos.Rows.Count.ToString();
                Funciones.DG(dgvArticulos);
            }
            btnLimpiar.Visible = false;


        }


        private void lbFamilias_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnLimpiar.Visible = true;
        }

        private void cmbQuienAudita_SelectedIndexChanged(object sender, EventArgs e)
        {
            string nombreCont = "";
            int contador = 0;

            claveQuien = cmbQuienAudita.Text;

            if (claveQuien.Equals("Gerente"))
            {
                claveAgregar = "G";
            }

            if (claveQuien.Equals("Auditores"))
            {
                claveAgregar = "A";
            }

            if (claveQuien.Equals("Jefe Auditoria"))
            {
                claveAgregar = "J";
            }


            TB = BD.Tabla("SELECT isnull( max (id_auditoria),0)+1 FROM auditoria where cast( fecha_inicio as date) = '" + DateTime.Now.ToString("dd/MM/yyyy") + "' ", true);


            contador = Convert.ToInt32(TB.GetValue(0));


            txtNombre.Text = claveAgregar + contador + "_" + "SUC" + Sesion.usuario.idSucursal.ToString("00") + "_" + DateTime.Now.ToString("dd-MMM-yyyy").ToUpper().Replace(".", "");


        }

        private void button1_Click(object sender, EventArgs e)
        {

            List<int> ids = new List<int>();


            //string linea = item.Linea;
            //string Familia = item.Familia;
            //string query = "";

            //if (Linea != "" && Familia == "")
            //{
            //    query = "SELECT line.clave+'   '+line.descripcion,a.clave,a.desc_super FROM articulo a INNER JOIN linea_negocio line ON a.id_linea_negocio = line.id_linea_negocio WHERE a.activo = '1' AND line.clave IN('" + Linea + "') ORDER BY line.clave,a.clave";
            //}
            //if (Linea == "" && Familia != "")
            //{
            //    query = "SELECT f.clave+'   '+f.descripcion,a.clave,a.desc_super FROM articulo a INNER JOIN familia f ON a.id_familia=f.id_familia WHERE a.activo='1' AND f.clave IN ('" + Familia + "') ORDER BY f.clave,a.clave";
            //}
            //if (Linea != "" && Familia != "")
            //{
            //    query = "SELECT line.clave+'   '+line.descripcion,a.clave,a.desc_super FROM articulo a INNER JOIN linea_negocio line ON a.id_linea_negocio = line.id_linea_negocio inner join familia f on a.id_familia=f.id_familia WHERE a.activo = '1' AND line.clave IN('" + Linea + "') and f.clave in('" + Familia + "') ORDER BY line.clave,a.clave";
            //}

            //TB = BD.Tabla(query);

            //while (TB.Read()) dgvArticulos.Rows.Add(TB.GetString(0), TB.GetString(1), TB.GetString(2));
            //TB.Close();
            //lbCantidad.Text = dgvArticulos.Rows.Count.ToString();
            //Funciones.DG(dgvArticulos);



            List<string> querys = new List<string>();
            List<int> idsAux = new List<int>();
            foreach (Consulta item in lstConsultas)
            {
                string linea = item.Linea;
                string Familia = item.Familia;
                string query = "";

                if (linea != "" && Familia == "")
                {
                    query = "SELECT a.id_articulo FROM articulo a INNER JOIN linea_negocio line ON a.id_linea_negocio = line.id_linea_negocio WHERE a.activo = '1' AND line.clave IN('" + linea + "') ORDER BY line.clave,a.clave";
                }
                if (linea == "" && Familia != "")
                {
                    if (Familia.Equals("ZZ"))
                    {
                        query = "SELECT a.id_articulo FROM articulo a INNER JOIN familia f ON a.id_familia=f.id_familia WHERE a.activo='1' AND f.clave NOT IN ('" + Familia + "') ORDER BY f.clave,a.clave";

                    }
                    else
                    {
                        query = "SELECT a.id_articulo FROM articulo a INNER JOIN familia f ON a.id_familia=f.id_familia WHERE a.activo='1' AND f.clave IN ('" + Familia + "') ORDER BY f.clave,a.clave";
                    }

                }
                if (linea != "" && Familia != "")
                {
                    query = "SELECT a.id_articulo FROM articulo a INNER JOIN linea_negocio line ON a.id_linea_negocio = line.id_linea_negocio inner join familia f on a.id_familia=f.id_familia WHERE a.activo = '1' AND line.clave IN('" + linea + "') and f.clave in('" + Familia + "') ORDER BY line.clave,a.clave";
                }


                TB = BD.Tabla(query);

                while (TB.Read())
                {
                    //if (!ids.Contains(Convert.ToInt32(TB.GetString(0))))
                    //{
                    ids.Add(TB.GetInt32(0));
                    //}
                    //dgvArticulos.Rows.Add(TB.GetString(0), TB.GetString(1), TB.GetString(2));
                }
                TB.Close();
                //lbCantidad.Text = dgvArticulos.Rows.Count.ToString();
                //Funciones.DG(dgvArticulos);




                idsAux = (from a in ids
                          select a).Distinct().ToList();

            }
            //No hay articulos con esa familia y Linea que esten activos

            if(idsAux.Count > 0)

            {
                string LISTID = "";

                foreach (int item in idsAux)
                {
                    LISTID += item + ",";
                }

                LISTID = LISTID.Trim(',');

                //foreach (string item in querys)
                //{
                TB = BD.Tabla("SELECT line.clave + '   ' + line.descripcion, a.clave, a.desc_super FROM articulo a INNER JOIN linea_negocio line ON a.id_linea_negocio = line.id_linea_negocio inner join familia f on a.id_familia = f.id_familia WHERE a.activo = '1' AND a.id_articulo IN(" + LISTID + ")  ORDER BY line.clave, a.clave");

                while (TB.Read()) dgvArticulos.Rows.Add(TB.GetString(0), TB.GetString(1), TB.GetString(2));
                TB.Close();
                lbCantidad.Text = dgvArticulos.Rows.Count.ToString();
                Funciones.DG(dgvArticulos);
                //}
            }
            else
            {
                MessageBox.Show("NO HAY ARTICULOS CON ESA LÍNEA Y FAMILIA QUE ESTEN ACTIVOS");
            }




        }
    }


    public class Consulta
    {
        public Consulta()
        {

        }

        public string Familia { get; set; }
        public string Linea { get; set; }
    }
}
