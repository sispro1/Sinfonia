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
    public partial class WFReporteRecarga : Form
    {
        int idSucursal=0;

        public WFReporteRecarga()
        {
            InitializeComponent();
        }
        public WFReporteRecarga(int _idSucursal)
        {
            InitializeComponent();
            this.idSucursal = _idSucursal;
        }

        private void WFReporteRecarga_Load(object sender, EventArgs e)
        {
            var bmp                                                                = new Bitmap(Reportes.Properties.Resources.sinfonia);
            this.Icon                                                              = Icon.FromHandle(bmp.GetHicon());
            this.spComboEstatusRecargaTableAdapter.Connection.ConnectionString     = CadenaConexionBD.obtenerCadenaConexion();
            this.spSucursalesTableAdapter.Connection.ConnectionString              = CadenaConexionBD.obtenerCadenaConexion();
            this.spComboCajaTableAdapter.Connection.ConnectionString               = CadenaConexionBD.obtenerCadenaConexion();
            this.spConsultaReporteRecargasTableAdapter.Connection.ConnectionString = CadenaConexionBD.obtenerCadenaConexion();

            // TODO: This line of code loads data into the 'auxiliares.spComboEstatusRecarga' table. You can move, or remove it, as needed.
            this.spComboEstatusRecargaTableAdapter.Fill(this.auxiliares.spComboEstatusRecarga);
            
            // TODO: This line of code loads data into the 'auxiliares.spSucursales' table. You can move, or remove it, as needed.
            this.spSucursalesTableAdapter.Fill(this.auxiliares.spSucursales);
            this.spComboCajaTableAdapter.Fill(this.auxiliares.spComboCaja, 0);

            if (idSucursal != 0)
            {
                cmbSucursal.SelectedValue = idSucursal;
                cmbSucursal.Enabled       = false;
                this.spComboCajaTableAdapter.Fill(this.auxiliares.spComboCaja, (int)cmbSucursal.SelectedValue);
            }
        }

        private void cambioTipo(object sender, System.EventArgs e)
        {
            if (Convert.ToInt32(cmbSucursal.SelectedValue) == 0)
            {
                this.spComboCajaTableAdapter.Fill(this.auxiliares.spComboCaja, Convert.ToInt32(cmbSucursal.SelectedValue));
                cmb_Caja.SelectedValue = 0;
            }
            else
            {
                this.spComboCajaTableAdapter.Fill(this.auxiliares.spComboCaja, Convert.ToInt32(cmbSucursal.SelectedValue));
                cmb_Caja.Enabled = true;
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
                rp[0] = new ReportParameter("p1", String.Format("{0:d/M/yyyy}", tbFechaIni.Text));
                rp[1] = new ReportParameter("p2", String.Format("{0:d/M/yyyy}", tbFechaFin.Text));
                rp[2] = new ReportParameter("p3", cmb_Caja.GetItemText(cmb_Caja.SelectedItem).ToString());
                rp[3] = new ReportParameter("p4", cmbSucursal.GetItemText(cmbSucursal.SelectedItem).ToString());
                this.reportViewer1.LocalReport.SetParameters(rp);
                var idCaja = -1;
                var idSucursal = -1;
                var idEstatus = -1;
                if (Convert.ToInt32(cmb_Caja.SelectedValue) != 0)
                    idCaja = Convert.ToInt32(cmb_Caja.SelectedValue);
                if (Convert.ToInt32(cmbSucursal.SelectedValue) != 0)
                    idSucursal = Convert.ToInt32(cmbSucursal.SelectedValue);
                if (Convert.ToInt32(cmbEstatus.SelectedValue) != 0)
                    idEstatus = Convert.ToInt32(cmbEstatus.SelectedValue) - 1;
                this.spConsultaReporteRecargasTableAdapter.Fill(this.ReporteRecargas.spConsultaReporteRecargas, idCaja, fechaIni, fechaFin, idSucursal, idEstatus);this.reportViewer1.RefreshReport();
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
            if (Convert.ToInt32(cmbSucursal.SelectedValue) == 0)
            {
                this.spComboCajaTableAdapter.Fill(this.auxiliares.spComboCaja, Convert.ToInt32(cmbSucursal.SelectedValue));
                cmb_Caja.SelectedValue = 0;
            }
            else
            {
                this.spComboCajaTableAdapter.Fill(this.auxiliares.spComboCaja, Convert.ToInt32(cmbSucursal.SelectedValue));
                cmb_Caja.Enabled = true;
            }
            cmbEstatus.SelectedValue = 0;
            tbFechaIni.Text = DateTime.Now.ToString();
            tbFechaFin.Text = DateTime.Now.ToString();
        }
        private void cb_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            e.Handled = true;
        }
    }
}
