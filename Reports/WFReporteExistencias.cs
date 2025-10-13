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
    public partial class WFReporteExistencias : Form
    {
        int idSucursal = 0;
        public WFReporteExistencias()
        {
            InitializeComponent();
        }
        public WFReporteExistencias(int _idSucursal)
        {
            InitializeComponent();
            this.idSucursal = _idSucursal;
        }

        private void WFReporteExistencias_Load(object sender, EventArgs e)
        {
            var bmp                                                                   = new Bitmap(Reportes.Properties.Resources.sinfonia);
            this.Icon                                                                 = Icon.FromHandle(bmp.GetHicon());
            this.spComboArticuloTableAdapter.Connection.ConnectionString              = CadenaConexionBD.obtenerCadenaConexion();
            this.spSucursalesTableAdapter.Connection.ConnectionString                 = CadenaConexionBD.obtenerCadenaConexion();
            this.spComboProveedorTableAdapter.Connection.ConnectionString             = CadenaConexionBD.obtenerCadenaConexion();
            this.spConsultaReporteExistenciasTableAdapter.Connection.ConnectionString = CadenaConexionBD.obtenerCadenaConexion();

            // TODO: esta línea de código carga datos en la tabla 'auxiliares.spComboArticulo' Puede moverla o quitarla según sea necesario.
            this.spComboArticuloTableAdapter.Fill(this.auxiliares.spComboArticulo);
            // TODO: esta línea de código carga datos en la tabla 'auxiliares.spSucursales' Puede moverla o quitarla según sea necesario.
            this.spSucursalesTableAdapter.Fill(this.auxiliares.spSucursales);
            // TODO: esta línea de código carga datos en la tabla 'auxiliares.spComboProveedor' Puede moverla o quitarla según sea necesario.
            this.spComboProveedorTableAdapter.Fill(this.auxiliares.spComboProveedor);
            // TODO: esta línea de código carga datos en la tabla 'ReporteExistencia.spConsultaReporteExistencias' Puede moverla o quitarla según sea necesario.

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            ReportParameter[] rp = new ReportParameter[4];
            rp[0] = new ReportParameter("rp1", cmbSucursal.GetItemText(cmbSucursal.SelectedItem).ToString());
            rp[1] = new ReportParameter("rp2", cmbArticuloI.Text);
            rp[2] = new ReportParameter("rp3", cmbArticuloF.Text);
            rp[3] = new ReportParameter("rp4", cmbProvedor.GetItemText(cmbProvedor.SelectedItem).ToString());
            this.reportViewer1.LocalReport.SetParameters(rp);

            this.spConsultaReporteExistenciasTableAdapter.Fill(this.ReporteExistencia.spConsultaReporteExistencias, Convert.ToInt32(cmbSucursal.SelectedValue),cmbArticuloI.Text, cmbArticuloF.Text, Convert.ToInt32(cmbProvedor.SelectedValue), Convert.ToInt32(checkBox1.Checked));
            this.reportViewer1.RefreshReport();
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
            cmbProvedor.SelectedValue = 1;
            cmbArticuloI.SelectedValue = 1;
            cmbArticuloF.SelectedValue = 1;

        }
        private void cb_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            e.Handled = true;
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

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                cmbArticuloI.Enabled = false;
                cmbArticuloF.Enabled = false;
            }
            else {
                cmbArticuloI.Enabled = true;
                cmbArticuloF.Enabled = true;
            }
        }
    }
}
