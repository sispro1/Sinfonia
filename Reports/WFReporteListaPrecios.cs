using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using Core.Auxiliares;

namespace Reports
{
    public partial class WFReporteListaPrecios : Form
    {
        int idSucursal = 0;
        public WFReporteListaPrecios()
        {
            InitializeComponent();
        }
        public WFReporteListaPrecios(int _idSucursal)
        {
            InitializeComponent();
            this.idSucursal = _idSucursal;
        }
        private void WFReporteListaPrecios_Load(object sender, EventArgs e)
        {
            var bmp   = new Bitmap(Reportes.Properties.Resources.sinfonia);
            this.Icon = Icon.FromHandle(bmp.GetHicon());

            // TODO: This line of code loads data into the 'auxiliares.spComboFamilias1' table. You can move, or remove it, as needed.
            this.spComboFamilias1TableAdapter.Connection.ConnectionString              = CadenaConexionBD.obtenerCadenaConexion();
            this.spComboLineaTableAdapter.Connection.ConnectionString                  = CadenaConexionBD.obtenerCadenaConexion();
            this.spSucursalesTableAdapter.Connection.ConnectionString                  = CadenaConexionBD.obtenerCadenaConexion();
            this.spComboProveedorTableAdapter.Connection.ConnectionString              = CadenaConexionBD.obtenerCadenaConexion();
            this.spConsultaReporteListaPreciosTableAdapter.Connection.ConnectionString = CadenaConexionBD.obtenerCadenaConexion();
            this.spComboFamilias1TableAdapter.Fill(this.auxiliares.spComboFamilias1);

            // TODO: This line of code loads data into the 'auxiliares.spSucursales' table. You can move, or remove it, as needed.
            this.spSucursalesTableAdapter.Fill(this.auxiliares.spSucursales);
            if (idSucursal != 0)
            {
                cmbSucursal.SelectedValue = idSucursal;
                cmbSucursal.Enabled       = false;
            }

            this.spComboLineaTableAdapter.Fill(this.auxiliares.spComboLinea);

            // TODO: This line of code loads data into the 'auxiliares.spComboProveedor' table. You can move, or remove it, as needed.
            this.spComboProveedorTableAdapter.Fill(this.auxiliares.spComboProveedor);
            // TODO: This line of code loads data into the 'auxiliares.spComboFamilias' table. You can move, or remove it, as needed.
            // TODO: This line of code loads data into the 'ReporteListaPrecios.spConsultaReporteListaPrecios' table. You can move, or remove it, as needed.
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DateTime fechaIni = DateTime.ParseExact(tbFechaIni.Text, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
            DateTime fechaFin = DateTime.ParseExact(tbFechaFin.Text, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
            fechaIni = fechaIni.Date.AddDays(0).AddTicks(1);
            fechaFin = fechaFin.Date.AddDays(1).AddTicks(-1);
            this.ReporteListaPrecios.EnforceConstraints = false;
            ReportParameter[] rp = new ReportParameter[4];
            rp[0] = new ReportParameter("linea", cmbLinea.GetItemText(cmbLinea.SelectedItem).ToString());
            rp[1] = new ReportParameter("prov", cmbProv.GetItemText(cmbProv.SelectedItem).ToString());
            rp[2] = new ReportParameter("familia", cmbFamilia.GetItemText(cmbFamilia.SelectedItem).ToString());
            rp[3] = new ReportParameter("sucursal", cmbSucursal.GetItemText(cmbSucursal.SelectedItem).ToString());
            this.spConsultaReporteListaPreciosTableAdapter.Fill(this.ReporteListaPrecios.spConsultaReporteListaPrecios, Convert.ToInt32(cmbLinea.SelectedValue), Convert.ToInt32(cmbFamilia.SelectedValue), Convert.ToInt32(cmbProv.SelectedValue), Convert.ToInt32(cmbSucursal.SelectedValue),fechaIni, fechaFin);
            this.reportViewer1.LocalReport.SetParameters(rp);
            this.reportViewer1.RefreshReport();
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
            cmbFamilia.SelectedValue = 0;
            cmbLinea.SelectedValue = 0;
            cmbProv.SelectedValue = 0;
        }
        private void cb_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            e.Handled = true;
        }
    }
}
