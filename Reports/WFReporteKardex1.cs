using Core.Auxiliares;
using Microsoft.Reporting.WinForms;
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
    public partial class WFReporteKardex1 : Form
    {
        int idSucursal = 0;
        public WFReporteKardex1()
        {
            InitializeComponent();
        }
        public WFReporteKardex1(int _idSucursal)
        {
            InitializeComponent();
            this.idSucursal = _idSucursal;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            var bmp                                                              = new Bitmap(Reportes.Properties.Resources.sinfonia);
            this.Icon                                                            = Icon.FromHandle(bmp.GetHicon());
            this.spComboArticuloTableAdapter.Connection.ConnectionString         = CadenaConexionBD.obtenerCadenaConexion();
            this.spSucursalesTableAdapter.Connection.ConnectionString            = CadenaConexionBD.obtenerCadenaConexion();
            this.spConsultaReporteKardexTableAdapter.Connection.ConnectionString = CadenaConexionBD.obtenerCadenaConexion();
            
            // TODO: This line of code loads data into the 'auxiliares.spComboArticulo' table. You can move, or remove it, as needed.
            this.spComboArticuloTableAdapter.Fill(this.auxiliares.spComboArticulo);
            // TODO: This line of code loads data into the 'auxiliares.spSucursales' table. You can move, or remove it, as needed.
            this.spSucursalesTableAdapter.Fill(this.auxiliares.spSucursales);
            if (idSucursal != 0)
            {
                comboBox1.SelectedValue = idSucursal;
                comboBox1.Enabled = false;
            }
            //this.reportViewer1.RefreshReport();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (camposValidos())
                {
                    DateTime fechaIni = DateTime.ParseExact(tbFechaIni.Text, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    DateTime fechaFin = DateTime.ParseExact(tbFechaFin.Text, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    fechaIni = fechaIni.Date.AddDays(0).AddTicks(1);
                    fechaFin = fechaFin.Date.AddDays(1).AddTicks(-1);

                    ReportParameter[] rp = new ReportParameter[5];
                    rp[0] = new ReportParameter("rp1", comboBox1.GetItemText(comboBox1.SelectedItem).ToString());
                    rp[1] = new ReportParameter("rp2", String.Format("{0:d/M/yyyy}", tbFechaIni.Text));
                    rp[2] = new ReportParameter("rp3", String.Format("{0:d/M/yyyy}", tbFechaFin.Text));
                    rp[3] = new ReportParameter("rp4", comboBox2.Text);
                    rp[4] = new ReportParameter("rp5", comboBox3.Text);
                    this.reportViewer1.LocalReport.SetParameters(rp);
                    this.spConsultaReporteKardexTableAdapter.Fill(this.ReporteKardex.spConsultaReporteKardex, Convert.ToInt32(comboBox1.SelectedValue), comboBox2.Text, comboBox3.Text, fechaIni, fechaFin);
                    this.reportViewer1.RefreshReport();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Excedió el tiempo de espera, utilicé un período mas corto", "Error De Comunicación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool camposValidos()
        {
            bool valido = true;
            string mensaje = "";
            if (!String.IsNullOrEmpty(tbFechaIni.Text.Trim()) && !String.IsNullOrEmpty(tbFechaFin.Text.Trim()))
            {
                String sIni = tbFechaIni.Text;
                String sFin = tbFechaFin.Text;
                DateTime fechaIni = DateTime.ParseExact(tbFechaIni.Text, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                DateTime fechaFin = DateTime.ParseExact(tbFechaFin.Text, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                fechaIni = fechaIni.Date.AddDays(0).AddTicks(1);
                fechaFin = fechaFin.Date.AddDays(1).AddTicks(-1);
                
                Int32 dif = DateTime.Compare(fechaIni, fechaFin);
                if (dif > 0)
                {
                    mensaje = mensaje + "la fecha fin debe ser mayor a la fecha inicial" + "\n";
                    valido = false;
                }
            }
            if (!valido)
                MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            return valido;
        }
        void WF_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Q) //CERRAR
            {
                cerrar();
            }
            if (e.KeyCode == Keys.Escape) //CERRAR
            {
                cerrar();
            }
        }
        private void cerrar()
        {
            DialogResult dRes = MessageBox.Show("¿Seguro que desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            if (idSucursal != 0)
            {
                comboBox1.SelectedValue = idSucursal;
                comboBox1.Enabled = false;
            }
            else
            {
                comboBox1.SelectedValue = 0;
            }
            comboBox2.SelectedValue = 1;
            comboBox3.SelectedValue = 1;
            tbFechaIni.Text = DateTime.Now.ToString();
            tbFechaFin.Text = DateTime.Now.ToString();
        }
        private void cb_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void tbFechaIni_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
