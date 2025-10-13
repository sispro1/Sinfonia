using Core.Auxiliares;
using Core.Interfaces.Monitoreo;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsForms.Monitoreo
{
    public partial class WFConsultaMonitoreos : Form
    {
        private IModuloNivelSeguridad iMNs;
        private ICajaRepositorio iCaja;
        private IEvMon iEvMon;
        private IEvMoniDetalle iEvMonDetalle;

        public WFConsultaMonitoreos(IModuloNivelSeguridad _iMNs, ICajaRepositorio _iCaja, IEvMon _iEvMon, IEvMoniDetalle _iEvMonDetalle)
        {
            InitializeComponent();

            this.iMNs = _iMNs;
            this.iCaja = _iCaja;
            this.iEvMon = _iEvMon;
            this.iEvMonDetalle = _iEvMonDetalle;
        }

        private void WFConsultaMonitoreos_Load(object sender, EventArgs e)
        {
            string mensajeError = string.Empty;

            Result<List<ModuloNivelSeguridad>> resMNs = this.iMNs.obtenerListaModuloNivelSeguridad(Sesion.usuario.idSucursal);
            if (resMNs.isSuccess())
            {
                List<ModuloNivelSeguridad> lMNs = resMNs.getResult();
                ModuloNivelSeguridad mns = new ModuloNivelSeguridad();
                mns.descripcion = "-- SELECCIONE --";
                mns.idModulo = 0;
                lMNs.Insert(0, mns);
                this.cmbModulos.DataSource = lMNs;
                this.cmbModulos.DisplayMember = "descripcion";
                this.cmbModulos.ValueMember = "idModulo";
            }
            else
            {
                mensajeError = Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Módulos") + "\n";
            }

            Result<List<Caja>> resC = this.iCaja.consultarCatalogoCompleto();
            if (resC.isSuccess())
            {
                List<Caja> lCajas = resC.getResult();
                lCajas.Insert(0, new Caja(0, "-- SELECCIONE --"));
                this.cmbCaja.DataSource = lCajas;
                this.cmbCaja.DisplayMember = "nombre";
                this.cmbCaja.ValueMember = "idCaja";
            }
            else
            {
                mensajeError += Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Cajas") + "\n";
            }

            if (!string.IsNullOrEmpty(mensajeError))
            {
                MessageBox.Show(mensajeError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }

            this.dtpInicio.Format = DateTimePickerFormat.Custom;
            this.dtpInicio.CustomFormat = "dd/MM/yyyy HH:mm:ss";
            this.dtpInicio.MaxDate = DateTime.Now;

            this.dtpFin.Format = DateTimePickerFormat.Custom;
            this.dtpFin.CustomFormat = "dd/MM/yyyy HH:mm:ss";
            this.dtpFin.MaxDate = DateTime.Now;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            this.dgvMons.Rows.Clear();

            int idMod = (int)this.cmbModulos.SelectedValue;
            int idCaja = (int)this.cmbCaja.SelectedValue;
            DateTime fInicio = this.dtpInicio.Value;
            DateTime fFin = this.dtpFin.Value;

            Result<List<EvMon>> res = this.iEvMon.obtenerListaConFiltros(idMod, idCaja, fInicio, fFin);
            if (res.isSuccess())
            {
                this.dgvMons.ColumnCount = 8;
                this.dgvMons.Columns[0].Name = "idEvMon";
                this.dgvMons.Columns[1].Name = "fInicio";
                this.dgvMons.Columns[2].Name = "fFin";
                this.dgvMons.Columns[3].Name = "Modulo";
                this.dgvMons.Columns[4].Name = "NivelSeguridad";
                this.dgvMons.Columns[5].Name = "Intervalo";
                this.dgvMons.Columns[6].Name = "Usuario";
                this.dgvMons.Columns[7].Name = "NumEvidencias";

                this.dgvMons.Columns[0].HeaderText = "idEvMon";
                this.dgvMons.Columns[1].HeaderText = "Inicio";
                this.dgvMons.Columns[2].HeaderText = "Fin";
                this.dgvMons.Columns[3].HeaderText = "Módulo";
                this.dgvMons.Columns[4].HeaderText = "Nivel de Seguridad";
                this.dgvMons.Columns[5].HeaderText = "Intervalo";
                this.dgvMons.Columns[6].HeaderText = "Usuario";
                this.dgvMons.Columns[7].HeaderText = "# Evidencias";

                this.dgvMons.Columns[0].Visible = false;

                foreach (EvMon em in res.getResult())
                {
                    this.dgvMons.Rows.Add(em.idEvMon, em.fechaInicio.ToString("dd/MM/yyyy HH:mm:ss"), em.fechaFin.ToString("dd/MM/yyyy HH:mm:ss"), em.moduloNombre, em.nivelSegNombre, em.intervalo, em.usuarioNombre, em.numMons);
                }
            }
            else
            {
                MessageBox.Show(Errores.SIN_RESULTADOS, "Información", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
        }

        private void limpiar()
        {
            DialogResult dRes = MessageBox.Show("¿Seguro que desea limpiar?", "Limpiar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes)
            {
                this.cmbModulos.SelectedValue = 0;
                this.cmbCaja.SelectedValue = 0;
                this.dgvMons.Rows.Clear();

                this.dtpInicio.ValueChanged -= dtpInicio_ValueChanged;
                DateTime f = DateTime.Now;
                this.dtpInicio.MaxDate = f;
                this.dtpInicio.Value = f;
                this.dtpFin.MaxDate = f;
                this.dtpFin.Value = f;
                this.dtpInicio.ValueChanged += dtpInicio_ValueChanged;
            }
        }

        private void dtpInicio_ValueChanged(object sender, EventArgs e)
        {
            this.dtpFin.MinDate = this.dtpInicio.Value;

            if (this.dtpFin.Value < this.dtpInicio.Value)
                this.dtpFin.Value = this.dtpInicio.Value;
        }

        private void dgvMons_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            abrirEvMons();
        }

        private void dgvMons_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                abrirEvMons();
        }

        private void abrirEvMons()
        {
            if (this.dgvMons.CurrentRow != null)
            {
                int idEvMon = (int)this.dgvMons.Rows[this.dgvMons.CurrentRow.Index].Cells["idEvMon"].Value;
                int evidencias = (int)this.dgvMons.Rows[this.dgvMons.CurrentRow.Index].Cells["NumEvidencias"].Value;
                string titulo = this.dgvMons.Rows[this.dgvMons.CurrentRow.Index].Cells["Modulo"].Value.ToString() + " - " + this.dgvMons.Rows[this.dgvMons.CurrentRow.Index].Cells["NivelSeguridad"].Value.ToString();
                if (evidencias > 0) {
                    WFEvidenciasMonitoreo wf = new WFEvidenciasMonitoreo(iEvMonDetalle, idEvMon, titulo);
                    wf.ShowDialog();
                }
            }
            else
            {
                MessageBox.Show(Errores.REGISTRO_NO_SELECCIONADO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void WFConsultaMonitoreos_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.Control && e.KeyCode == Keys.Q) || e.KeyCode == Keys.Escape)
                cerrar();
            else if (e.KeyCode == Keys.N)
                limpiar();
        }

        private void cerrar()
        {
            DialogResult dRes = MessageBox.Show("¿Seguro que desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes)
                this.Close();
        }

        private void btnLimpiar_Click_1(object sender, EventArgs e)
        {
            limpiar();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            cerrar();
        }
    }
}
