using Core.Auxiliares;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections;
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
    public partial class WFReporteRetiro : Form
    {
        int idSucursal = 0;
        List<int> lMov = new List<int> { 1, 1, 1, 1, 1 };
        public WFReporteRetiro()
        {
            InitializeComponent();
        }
        public WFReporteRetiro(int _idSucursal)
        {
            InitializeComponent();
            this.idSucursal = _idSucursal;
        }

        private void WFReporteRetiro_Load(object sender, EventArgs e)
        {
            var bmp                                                               = new Bitmap(Reportes.Properties.Resources.sinfonia);
            this.Icon                                                             = Icon.FromHandle(bmp.GetHicon());
            this.spConsultaReporteRetirosTableAdapter.Connection.ConnectionString = CadenaConexionBD.obtenerCadenaConexion();
            this.spSucursalesTableAdapter.Connection.ConnectionString             = CadenaConexionBD.obtenerCadenaConexion();
           
            // TODO: This line of code loads data into the 'auxiliares.spSucursales' table. You can move, or remove it, as needed.
            this.spSucursalesTableAdapter.Fill(this.auxiliares.spSucursales);
            if (idSucursal != 0)
            {
                cmbSucursal.SelectedValue = idSucursal;
                cmbSucursal.Enabled = false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (camposValidos())
            {
                ReportParameter[] rp = new ReportParameter[3];
                rp[2] = new ReportParameter("rp2", String.Format("{0:d/M/yyyy}", tbFechaIni.Text));
                rp[1] = new ReportParameter("rp3", String.Format("{0:d/M/yyyy}", tbFechaFin.Text));
                rp[0] = new ReportParameter("rp1", cmbSucursal.GetItemText(cmbSucursal.SelectedItem).ToString());
                this.reportViewer1.LocalReport.SetParameters(rp);
                DateTime fechaIni = DateTime.ParseExact(tbFechaIni.Text, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                DateTime fechaFin = DateTime.ParseExact(tbFechaFin.Text, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                fechaIni = fechaIni.Date.AddDays(0).AddTicks(1);
                fechaFin = fechaFin.Date.AddDays(1).AddTicks(-1);
                // TODO: This line of code loads data into the 'pv_sinfoniaDataSet.spConsultaReporteRetiros' table. You can move, or remove it, as needed.
                this.spConsultaReporteRetirosTableAdapter.Fill(this.pv_sinfoniaDataSet.spConsultaReporteRetiros, Convert.ToInt32(cmbSucursal.SelectedValue), fechaIni, fechaFin, lMov[0], lMov[1], lMov[2], lMov[3], lMov[4], Convert.ToInt32(checkBox1.Checked));
                this.reportViewer1.RefreshReport();
            }
        }

        private void CheckedChanged(object sender, System.EventArgs e)
        {
            CheckBox c = (CheckBox)sender;
            String[] ids = c.Name.Split('_');
            int id = Convert.ToInt32(ids[1]);
            if (c.Checked)
            {
                lMov[id-1] = 1;
            }
            else {
                lMov[id-1] = 0;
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
                fechaIni= fechaIni.Date.AddDays(0).AddTicks(1);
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
                cmbSucursal.SelectedValue = idSucursal;
                cmbSucursal.Enabled = false;
            }
            else
            {
                cmbSucursal.SelectedValue = 0;
            }
            check_1.Checked = true;
            check_2.Checked = true;
            check_3.Checked = true;
            check_4.Checked = true;
            check_5.Checked = true;
            lMov = new List<int> { 1, 1, 1, 1, 1 };
            tbFechaIni.Text = DateTime.Now.ToString();
            tbFechaFin.Text = DateTime.Now.ToString();
        }
        private void cb_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            e.Handled = true;
        }
    }
}
