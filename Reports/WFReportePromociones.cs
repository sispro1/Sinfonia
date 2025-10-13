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
    public partial class WFReportePromociones : Form
    {
        int idSucursal = 0;
        public WFReportePromociones()
        {
            InitializeComponent();
        }
        public WFReportePromociones(int _idSucursal)
        {
            InitializeComponent();
            this.idSucursal = _idSucursal;
        }
        private void ReportePromociones_Load(object sender, EventArgs e)
        {
            var bmp                                                                 = new Bitmap(Reportes.Properties.Resources.sinfonia);
            this.Icon                                                               = Icon.FromHandle(bmp.GetHicon());
            this.spComboAplicaPromocionTableAdapter.Connection.ConnectionString     = CadenaConexionBD.obtenerCadenaConexion();
            this.spSucursalesTableAdapter.Connection.ConnectionString               = CadenaConexionBD.obtenerCadenaConexion();
            this.spComboTipoPromocionTableAdapter.Connection.ConnectionString       = CadenaConexionBD.obtenerCadenaConexion();
            this.spConsultaReportePromocionTableAdapter.Connection.ConnectionString = CadenaConexionBD.obtenerCadenaConexion();

            this.spComboAplicaPromocionTableAdapter.Fill(this.auxiliares.spComboAplicaPromocion);

            // TODO: This line of code loads data into the 'auxiliares.spComboTipoPromocion' table. You can move, or remove it, as needed.
            this.spComboTipoPromocionTableAdapter.Fill(this.auxiliares.spComboTipoPromocion);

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
                DateTime fechaIni = DateTime.ParseExact(tbFechaIni.Text, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                DateTime fechaFin = DateTime.ParseExact(tbFechaFin.Text, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                fechaIni = fechaIni.Date.AddDays(0).AddTicks(1);
                fechaFin = fechaFin.Date.AddDays(1).AddTicks(-1);
                ReportParameter[] rp = new ReportParameter[5];
                rp[0] = new ReportParameter("param_1", String.Format("{0:d/M/yyyy}", tbFechaIni.Text));
                rp[1] = new ReportParameter("param_2", String.Format("{0:d/M/yyyy}", tbFechaFin.Text));
                rp[2] = new ReportParameter("aplica", cmbAplica.GetItemText(cmbAplica.SelectedItem).ToString());
                rp[3] = new ReportParameter("tipo", cmbTipo.GetItemText(cmbTipo.SelectedItem).ToString());
                rp[4] = new ReportParameter("sucursal", cmbSucursal.GetItemText(cmbSucursal.SelectedItem).ToString());
                this.spConsultaReportePromocionTableAdapter.Fill(this.ReportePromocion.spConsultaReportePromocion, Convert.ToInt32(cmbSucursal.SelectedValue), Convert.ToInt32(cmbAplica.SelectedValue), Convert.ToInt32(cmbTipo.SelectedValue), fechaIni, fechaFin);
                this.reportViewer1.LocalReport.SetParameters(rp);
                this.reportViewer1.RefreshReport();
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
            cmbAplica.SelectedValue = 0;
            cmbTipo.SelectedValue = 0;
            tbFechaIni.Text = DateTime.Now.ToString();
            tbFechaFin.Text = DateTime.Now.ToString();
        }
        private void cb_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            e.Handled = true;
        }
    }
}
