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
    public partial class WFReporteFormasDePago : Form
    {
        int idSucursal = 0;
        public WFReporteFormasDePago()
        {
            InitializeComponent();
        }
        public WFReporteFormasDePago(int _idSucursal)
        {
            InitializeComponent();
            this.idSucursal = _idSucursal;
        }
        private void WFReporteFormasDePago_Load(object sender, EventArgs e)
        {
            var bmp   = new Bitmap(Reportes.Properties.Resources.sinfonia);
            this.Icon = Icon.FromHandle(bmp.GetHicon());

            Dictionary<int, String> combo = new Dictionary<int, string>();
            combo.Add(2, " TODAS ");
            combo.Add(1, "  ACTIVA ");
            combo.Add(0, "  INACTIVA  ");
            cmbActivo.DataSource = new BindingSource(combo, null);
            cmbActivo.DisplayMember = "Value";
            cmbActivo.ValueMember = "Key";
                
            this.spComboMovCajaTipoTableAdapter.Connection.ConnectionString = CadenaConexionBD.obtenerCadenaConexion();
            this.spSucursalesTableAdapter.Connection.ConnectionString = CadenaConexionBD.obtenerCadenaConexion();
            this.spComboMovCajaConceptoTableAdapter.Connection.ConnectionString = CadenaConexionBD.obtenerCadenaConexion();
            this.spConsultaReporteFormasPagoTableAdapter.Connection.ConnectionString = CadenaConexionBD.obtenerCadenaConexion();
            this.spComboFormaPagoTableAdapter.Connection.ConnectionString = CadenaConexionBD.obtenerCadenaConexion();
            
            // TODO: This line of code loads data into the 'auxiliares.spComboMovCajaTipo' table. You can move, or remove it, as needed.
            this.spComboMovCajaTipoTableAdapter.Fill(this.auxiliares.spComboMovCajaTipo);
            // TODO: This line of code loads data into the 'auxiliares.spComboMovCajaConcepto' table. You can move, or remove it, as needed.
            this.spComboMovCajaConceptoTableAdapter.Fill(this.auxiliares.spComboMovCajaConcepto, Convert.ToInt32(cmbTipo.SelectedValue));
            // TODO: This line of code loads data into the 'auxiliares.spSucursales' table. You can move, or remove it, as needed.
            this.spSucursalesTableAdapter.Fill(this.auxiliares.spSucursales);
            if (idSucursal != 0)
            {
                cmbSucursal.SelectedValue = idSucursal;
                cmbSucursal.Enabled = false;
            }
            this.spComboFormaPagoTableAdapter.Fill(this.auxiliares.spComboFormaPago);
            // TODO: This line of code loads data into the 'ReporteFormadePagos.spConsultaReporteFormasPago' table. You can move, or remove it, as needed.
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (camposValidos())
            {
                DateTime fechaIni = DateTime.ParseExact(tbFechaIni.Text, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                DateTime fechaFin = DateTime.ParseExact(tbFechaFin.Text, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                fechaIni = fechaIni.Date.AddDays(0).AddTicks(1);
                fechaFin = fechaFin.Date.AddDays(1).AddTicks(-1);
                
                ReportParameter[] rp = new ReportParameter[7];
                rp[0] = new ReportParameter("param1", String.Format("{0:d/M/yyyy}", tbFechaIni.Text));
                rp[1] = new ReportParameter("param2", String.Format("{0:d/M/yyyy}", tbFechaFin.Text));
                rp[2] = new ReportParameter("forma", cmbFormaPago.GetItemText(cmbFormaPago.SelectedItem).ToString());
                rp[3] = new ReportParameter("concepto", cmbConcepto.GetItemText(cmbConcepto.SelectedItem).ToString());
                rp[4] = new ReportParameter("tipo", cmbTipo.GetItemText(cmbTipo.SelectedItem).ToString());
                rp[5] = new ReportParameter("sucursal", cmbSucursal.GetItemText(cmbSucursal.SelectedItem).ToString());
                rp[6] = new ReportParameter("activo", cmbActivo.GetItemText(cmbActivo.SelectedItem).ToString());
                this.spConsultaReporteFormasPagoTableAdapter.Fill(this.ReporteFormadePagos.spConsultaReporteFormasPago, Convert.ToInt32(cmbSucursal.SelectedValue), Convert.ToInt32(cmbFormaPago.SelectedValue), Convert.ToInt32(cmbTipo.SelectedValue), Convert.ToInt32(cmbConcepto.SelectedValue), fechaIni, fechaFin,Convert.ToInt32(cmbActivo.SelectedValue));
                this.reportViewer1.LocalReport.SetParameters(rp);
                this.reportViewer1.RefreshReport();
            }
        }

        private void cambioTipo(object sender, System.EventArgs e)
        {
            if (Convert.ToInt32(cmbTipo.SelectedValue)== 0)
            {
                cmbConcepto.Enabled = false;
                cmbConcepto.SelectedValue = 0;
            }
            else {
                cmbConcepto.Enabled = true;
                this.spComboMovCajaConceptoTableAdapter.Fill(this.auxiliares.spComboMovCajaConcepto,Convert.ToInt32(cmbTipo.SelectedValue));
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
            cmbFormaPago.SelectedValue = 0;
            cmbTipo.SelectedValue = 0;
            if (Convert.ToInt32(cmbTipo.SelectedValue) == 0)
            {
                cmbConcepto.Enabled = false;
                cmbConcepto.SelectedValue = 0;
            }
            else
            {
                cmbConcepto.Enabled = true;
            }
            tbFechaIni.Text = DateTime.Now.ToString();
            tbFechaFin.Text = DateTime.Now.ToString();
        }
        private void cb_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            e.Handled = true;
        }
    }
}
