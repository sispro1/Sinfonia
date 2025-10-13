using Core.Auxiliares;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Reports
{
    public partial class WFReporteGerencial : Form
    {
        string fecha="";
        string hora;
        int idSucursal = 0;
        List<int> lMov = new List<int> { 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 };
        public WFReporteGerencial()
        {
            InitializeComponent();
        }

        public WFReporteGerencial(string _fecha, string _hora)
        {
            InitializeComponent();
            this.fecha= _fecha;
            this.hora = _hora;
            string fechaInicio = fecha+" "+hora;
            DateTime fechaIni;
            fechaIni = DateTime.ParseExact(fechaInicio, "dd-MM-yyyy HH:mm:ss", System.Globalization.CultureInfo.CurrentCulture);
            tbFechaIni.Value = fechaIni;
        }
        public WFReporteGerencial(int _idSucursal)
        {
            InitializeComponent();
            this.idSucursal = _idSucursal;
        }
        private void WFReporteGerencial_Load(object sender, EventArgs e)
        {
            var bmp                                                                 = new Bitmap(Reportes.Properties.Resources.sinfonia);
            this.Icon                                                               = Icon.FromHandle(bmp.GetHicon());
            this.spComboMCTipoTableAdapter.Connection.ConnectionString              = CadenaConexionBD.obtenerCadenaConexion();
            this.spSucursalesTableAdapter.Connection.ConnectionString               = CadenaConexionBD.obtenerCadenaConexion();
            this.spComboCajaTableAdapter.Connection.ConnectionString                = CadenaConexionBD.obtenerCadenaConexion();
            this.spConsultaReporteGerencialTableAdapter.Connection.ConnectionString = CadenaConexionBD.obtenerCadenaConexion();
            
            this.spComboMCTipoTableAdapter.Fill(this.auxiliares.spComboMCTipo);
            // TODO: This line of code loads data into the 'auxiliares.spSucursales' table. You can move, or remove it, as needed.
            this.spSucursalesTableAdapter.Fill(this.auxiliares.spSucursales);
            if (idSucursal != 0)
            {
                cmbSucursal.SelectedValue = idSucursal;
                cmbSucursal.Enabled = false;
                this.spComboCajaTableAdapter.Fill(this.auxiliares.spComboCaja, (int)cmbSucursal.SelectedValue);
            }
            this.spComboCajaTableAdapter.Fill(this.auxiliares.spComboCaja, (int)cmbSucursal.SelectedValue);
            if (!fecha.Equals("")) {
                cargarReporte();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            cargarReporte();
        }
        private void cargarReporte() {
            if (camposValidos())
            {
                DateTime fechaIni = DateTime.ParseExact(tbFechaIni.Text, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                DateTime fechaFin = DateTime.ParseExact(tbFechaFin.Text, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                fechaIni = fechaIni.Date.AddDays(0).AddTicks(1);
                fechaFin = fechaFin.Date.AddDays(1).AddTicks(-1);
                
                ReportParameter[] rp = new ReportParameter[4];
                rp[0] = new ReportParameter("param1", String.Format("{0:d/M/yyyy}", tbFechaIni.Text));
                rp[1] = new ReportParameter("param2", String.Format("{0:d/M/yyyy}", tbFechaFin.Text));
                rp[2] = new ReportParameter("caja", cmbCaja.GetItemText(cmbCaja.SelectedItem).ToString());
                rp[3] = new ReportParameter("sucursal", cmbSucursal.GetItemText(cmbSucursal.SelectedItem).ToString());
                this.spConsultaReporteGerencialTableAdapter.Fill(this.ReporteGerencial.spConsultaReporteGerencial, Convert.ToInt32(cmbCaja.SelectedValue), fechaIni, fechaFin, Convert.ToInt32(cmbSucursal.SelectedValue), lMov[0], lMov[1], lMov[2], lMov[3], lMov[4], lMov[5], lMov[6], lMov[7], lMov[8], lMov[9], lMov[10], lMov[11], lMov[12], lMov[13], lMov[14]);
                this.reportViewer1.LocalReport.SetParameters(rp);
                this.reportViewer1.RefreshReport();
            }
        }
        private void cambioTipo(object sender, System.EventArgs e)
        {
            if (Convert.ToInt32(cmbSucursal.SelectedValue) == 0)
            {
                this.spComboCajaTableAdapter.Fill(this.auxiliares.spComboCaja, Convert.ToInt32(cmbSucursal.SelectedValue));
                cmbCaja.SelectedValue = 0;
            }
            else
            {
                this.spComboCajaTableAdapter.Fill(this.auxiliares.spComboCaja, Convert.ToInt32(cmbSucursal.SelectedValue));
                cmbCaja.Enabled = true;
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
                cmbSucursal.SelectedValue = idSucursal;
                cmbSucursal.Enabled = false;
            }
            else
            {
                cmbSucursal.SelectedValue = 0;
            }
            this.spComboCajaTableAdapter.Fill(this.auxiliares.spComboCaja, (int)cmbSucursal.SelectedValue);
            tbFechaIni.Text = DateTime.Now.ToString();
            tbFechaFin.Text = DateTime.Now.ToString();
        }
        private void cb_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            e.Handled = true;
        }
        private void CheckedChanged(object sender, System.EventArgs e)
        {
            CheckBox c = (CheckBox)sender;
            String[] ids = c.Name.Split('_');
            int id = Convert.ToInt32(ids[1]);
            if (c.Checked)
            {
                lMov[id - 1] = 1;
            }
            else
            {
                lMov[id - 1] = 0;
            }
        }

    }
}
