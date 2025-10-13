using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Reports
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dataSet1.agrupador_articulo' table. You can move, or remove it, as needed.
            this.agrupador_articuloTableAdapter.Fill(this.dataSet1.agrupador_articulo);
            // TODO: This line of code loads data into the 'dataSet1.articulo1' table. You can move, or remove it, as needed.
            this.articulo1TableAdapter.Fill(this.dataSet1.articulo1);
            // TODO: This line of code loads data into the 'dataSet1.articulo' table. You can move, or remove it, as needed.

            this.reportViewer2.RefreshReport();
            this.reportViewer3.RefreshReport();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.articuloTableAdapter.Fill(this.dataSet1.articulo, Convert.ToInt32(comboBox1.SelectedValue));
            this.reportViewer1.RefreshReport();
            //this.reportViewer2.RefreshReport();

        }
    }
}
