using System.Windows.Forms;

namespace Facturacion.CartaPorte
{
    partial class FormDetalles
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridViewResumen;
        private System.Windows.Forms.ComboBox comboBoxConductores;
        private System.Windows.Forms.ComboBox comboBoxCamiones;
        private System.Windows.Forms.Button AceptarRutas;
        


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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormDetalles));
            this.dataGridViewResumen = new System.Windows.Forms.DataGridView();
            this.comboBoxConductores = new System.Windows.Forms.ComboBox();
            this.comboBoxCamiones = new System.Windows.Forms.ComboBox();
            this.AceptarRutas = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.gbPaso1 = new System.Windows.Forms.GroupBox();
            this.gbPaso2 = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewResumen)).BeginInit();
            this.gbPaso1.SuspendLayout();
            this.gbPaso2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridViewResumen
            // 
            this.dataGridViewResumen.AllowDrop = true;
            this.dataGridViewResumen.AllowUserToAddRows = false;
            this.dataGridViewResumen.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewResumen.Location = new System.Drawing.Point(81, 88);
            this.dataGridViewResumen.Name = "dataGridViewResumen";
            this.dataGridViewResumen.RowHeadersVisible = false;
            this.dataGridViewResumen.RowHeadersWidth = 51;
            this.dataGridViewResumen.Size = new System.Drawing.Size(671, 209);
            this.dataGridViewResumen.TabIndex = 1;
            this.dataGridViewResumen.DragDrop += new System.Windows.Forms.DragEventHandler(this.dataGridViewResumen_DragDrop);
            this.dataGridViewResumen.DragOver += new System.Windows.Forms.DragEventHandler(this.dataGridViewResumen_DragOver);
            this.dataGridViewResumen.MouseDown += new System.Windows.Forms.MouseEventHandler(this.dataGridViewResumen_MouseDown);
            this.dataGridViewResumen.MouseMove += new System.Windows.Forms.MouseEventHandler(this.dataGridViewResumen_MouseMove);
            // 
            // comboBoxConductores
            // 
            this.comboBoxConductores.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.comboBoxConductores.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.comboBoxConductores.Location = new System.Drawing.Point(76, 96);
            this.comboBoxConductores.Name = "comboBoxConductores";
            this.comboBoxConductores.Size = new System.Drawing.Size(279, 24);
            this.comboBoxConductores.TabIndex = 2;
            // 
            // comboBoxCamiones
            // 
            this.comboBoxCamiones.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.comboBoxCamiones.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.comboBoxCamiones.Location = new System.Drawing.Point(444, 96);
            this.comboBoxCamiones.Name = "comboBoxCamiones";
            this.comboBoxCamiones.Size = new System.Drawing.Size(256, 24);
            this.comboBoxCamiones.TabIndex = 3;
            // 
            // AceptarRutas
            // 
            this.AceptarRutas.Location = new System.Drawing.Point(534, 318);
            this.AceptarRutas.Name = "AceptarRutas";
            this.AceptarRutas.Size = new System.Drawing.Size(100, 30);
            this.AceptarRutas.TabIndex = 0;
            this.AceptarRutas.Text = "Asignar Ruta";
            this.AceptarRutas.UseVisualStyleBackColor = true;
            this.AceptarRutas.Click += new System.EventHandler(this.AceptarRutas_Click);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(64, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(713, 67);
            this.label1.TabIndex = 4;
            this.label1.Text = resources.GetString("label1.Text");
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(314, 37);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(149, 51);
            this.button1.TabIndex = 5;
            this.button1.Text = "Generar Carta Porte";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(243, 320);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(200, 22);
            this.dateTimePicker1.TabIndex = 6;
            // 
            // gbPaso1
            // 
            this.gbPaso1.Controls.Add(this.label2);
            this.gbPaso1.Controls.Add(this.label1);
            this.gbPaso1.Controls.Add(this.dataGridViewResumen);
            this.gbPaso1.Controls.Add(this.dateTimePicker1);
            this.gbPaso1.Controls.Add(this.AceptarRutas);
            this.gbPaso1.Location = new System.Drawing.Point(50, 8);
            this.gbPaso1.Name = "gbPaso1";
            this.gbPaso1.Size = new System.Drawing.Size(815, 366);
            this.gbPaso1.TabIndex = 7;
            this.gbPaso1.TabStop = false;
            this.gbPaso1.Text = "Paso No.1";
            // 
            // gbPaso2
            // 
            this.gbPaso2.Controls.Add(this.label5);
            this.gbPaso2.Controls.Add(this.label4);
            this.gbPaso2.Controls.Add(this.label3);
            this.gbPaso2.Controls.Add(this.comboBoxConductores);
            this.gbPaso2.Controls.Add(this.comboBoxCamiones);
            this.gbPaso2.Enabled = false;
            this.gbPaso2.Location = new System.Drawing.Point(50, 389);
            this.gbPaso2.Name = "gbPaso2";
            this.gbPaso2.Size = new System.Drawing.Size(815, 162);
            this.gbPaso2.TabIndex = 8;
            this.gbPaso2.TabStop = false;
            this.gbPaso2.Text = "Paso No.2";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(101, 322);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(98, 16);
            this.label2.TabIndex = 7;
            this.label2.Text = "Hora de Salida";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(137, 77);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(153, 16);
            this.label3.TabIndex = 4;
            this.label3.Text = "Selecciona al Conductor";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(503, 74);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(136, 16);
            this.label4.TabIndex = 5;
            this.label4.Text = "Selecciona el camión";
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(77, 19);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(661, 37);
            this.label5.TabIndex = 6;
            this.label5.Text = "Selecciona al conductor que realizará la ruta y al camión que será utilizado";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Location = new System.Drawing.Point(50, 568);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(815, 115);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Paso 3";
            // 
            // FormDetalles
            // 
            this.ClientSize = new System.Drawing.Size(939, 706);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.gbPaso2);
            this.Controls.Add(this.gbPaso1);
            this.Name = "FormDetalles";
            this.Text = "FormDetalles";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewResumen)).EndInit();
            this.gbPaso1.ResumeLayout(false);
            this.gbPaso1.PerformLayout();
            this.gbPaso2.ResumeLayout(false);
            this.gbPaso2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Label label1;
        private Button button1;
        private DateTimePicker dateTimePicker1;
        private GroupBox gbPaso1;
        private GroupBox gbPaso2;
        private Label label2;
        private Label label5;
        private Label label4;
        private Label label3;
        private GroupBox groupBox1;
    }
}

