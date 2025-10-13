using Core.Interfaces.Monitoreo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsForms.Auxiliares;
using Core.Modelos;
using Repositorio.Auxiliares;
using Core.Auxiliares;
using System.Text.RegularExpressions;

namespace WindowsForms.Monitoreo
{
    public partial class WFConfiguracionMonitoreo: Form
    {
        IConfiguracionSeguridad iConfiguracionSeguridad;
        INivelSeguridad iNivelSeguridad;
        IModuloNivelSeguridad iModuloNivelSeguridad;
        int idConfiguracionSeguridad = 0;
        string valorAnterior = "";
        private int idNivelSeguridad = 0;
        public WFConfiguracionMonitoreo(IConfiguracionSeguridad _iConfiguracionSeguridad, INivelSeguridad _iNivelSeguridad, IModuloNivelSeguridad _iModuloNivelSeguridad)
        {
            InitializeComponent();
            iConfiguracionSeguridad = _iConfiguracionSeguridad;
            iNivelSeguridad = _iNivelSeguridad;
            iModuloNivelSeguridad = _iModuloNivelSeguridad;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            cargarDatosIniciales();
            configurarNivelSeguridad();
        }

        private void configurarNivelSeguridad() {
            string mensajeError = string.Empty;

            Result<List<ModuloNivelSeguridad>> resM = iModuloNivelSeguridad.obtenerListaModuloNivelSeguridad(Sesion.usuario.idSucursal);
            List<ModuloNivelSeguridad> lModNivSeg = new List<ModuloNivelSeguridad>();
            if (resM.isSuccess())
                lModNivSeg = resM.getResult();
            else
                mensajeError = Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Módulos Nivel Seguridad") + "\n";

            Result<List<NivelSeguridad>> res = iNivelSeguridad.obtenerLista(Sesion.usuario.idSucursal);
            List<NivelSeguridad> lNivelSeg = new List<NivelSeguridad>();
            if (res.isSuccess())
                lNivelSeg = res.getResult();
            else
                mensajeError += Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Niveles Seguridad") + "\n";

            if (!string.IsNullOrEmpty(mensajeError))
            {
                MessageBox.Show(mensajeError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }

            dgvModNivSeg.ColumnCount = 2;
            dgvModNivSeg.Columns[0].Name = "idModulo";
            dgvModNivSeg.Columns[1].Name = "Módulo";

            dgvModNivSeg.Columns[0].Visible = false;
            dgvModNivSeg.Columns[1].ReadOnly = true;

            DataGridViewComboBoxColumn cmb = new DataGridViewComboBoxColumn();
            cmb.HeaderText = "Nivel";
            cmb.Name = "cmbNS";
            cmb.DataSource = lNivelSeg;
            cmb.DisplayMember = "nombre";
            cmb.ValueMember = "idNivelSeguridad";

            dgvModNivSeg.Columns.Add(cmb);

            foreach (var mns in lModNivSeg)
            {
                dgvModNivSeg.Rows.Add(mns.idModulo, mns.descripcion, mns.idNivelSeguridad);
            }
        }

        private void cargarDatosIniciales(){
            Result<ConfiguracionSeguridad> result = iConfiguracionSeguridad.obtenerConfiguracionSeguridad(Sesion.usuario.idSucursal);
            if (result.isSuccess())
            {
                ConfiguracionSeguridad config = result.getResult();
                idConfiguracionSeguridad = config.idConfiguracionSeguridad;
                cbActivo.Checked = config.monitoreoActivo;
                cbForzarMonitoreo.Checked = config.forzarModulos;
                tbDiasAlmacenamiento.Text = config.maxDiasAlmacenados.ToString();
            }
            Result<List<NivelSeguridad>> res = iNivelSeguridad.obtenerLista(Sesion.usuario.idSucursal);
            if (res.isSuccess())
            {
                agregarNivelesAGrid(res.getResult());
            }
            else {
                MessageBox.Show("No se ha podido cargar los niveles de seguridad.", "Actualización", MessageBoxButtons.OK, MessageBoxIcon.Error);
                salir();
            }
        }

        private void agregarNivelesAGrid(List<NivelSeguridad> lista) {
            dgvNiveles.ColumnCount = 3;
            dgvNiveles.Columns[0].Name = "idNivelSeguridad";
            dgvNiveles.Columns[1].Name = "Nivel";
            dgvNiveles.Columns[2].Name = "Tiempo(seg)";

            dgvNiveles.Columns[0].Visible = false;
            dgvNiveles.Columns[1].ReadOnly = true;

            foreach (NivelSeguridad ns in lista) {
                dgvNiveles.Rows.Add(ns.idNivelSeguridad, ns.nombre, ns.intervaloToma.ToString());
            }
        }

        private void actualizar() {
            if (actualizarConfiguracion() && actualizarNiveles())
            {
                MessageBox.Show("Se actualizó correctamente.", "Actualización", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            else {
                MessageBox.Show("No se ha podido actualziar", "Actualización", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool actualizarConfiguracion() {
            ConfiguracionSeguridad config = new ConfiguracionSeguridad();
            config.idConfiguracionSeguridad = idConfiguracionSeguridad;
            config.idSucursal = Sesion.usuario.idSucursal;
            config.monitoreoActivo = cbActivo.Checked;
            config.forzarModulos = cbForzarMonitoreo.Checked;
            config.formatoMonitoreo = "Foto";
            config.maxDiasAlmacenados = Int32.Parse(tbDiasAlmacenamiento.Text);
            config.modificadoPor = Sesion.usuario.idUsuario;

            Result<int> result = iConfiguracionSeguridad.upsertConfiguracionSeguridad(config);
            if (result.isSuccess())
            {
                idConfiguracionSeguridad = result.getResult();
                return true;
            }
            else {
                return false;
            }
        }

        private bool actualizarNiveles()
        {
            return true;
        }

        private void salir() {
            this.Close();
        }

        private void guardarConfiguracion() {
            if (camposValidos())
            {
                actualizar();
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            guardarConfiguracion();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            salir();
        }

        private bool camposValidos() {
            int dias = 0;
            if (Int32.TryParse(tbDiasAlmacenamiento.Text, out dias))
            {
                return true;
            }
            else {
                MessageBox.Show(Errores.CANTIDAD_INVALIDA_EXPLICITO.Replace(":campo", "Días almacenamiento"), "Actualización", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void eventoAtajos(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Q || e.KeyCode == Keys.Escape)
            {
                salir();
            }
            if (e.Control && e.KeyCode == Keys.G) {
                guardarConfiguracion();
            }
        }

        private void dgvNiveles_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            int idNivelSeguridad = ((int)dgvNiveles.Rows[e.RowIndex].Cells["idNivelSeguridad"].Value);
            int intervalo;
            if (Int32.TryParse((string)dgvNiveles.Rows[e.RowIndex].Cells["Tiempo(seg)"].Value, out intervalo))
            {
                NivelSeguridad ns = new NivelSeguridad(idNivelSeguridad, intervalo);
                iNivelSeguridad.actualizar(ns);
            }
            else {
                dgvNiveles.Rows[e.RowIndex].Cells["Tiempo(seg)"].Value = valorAnterior;
            }
        }

        private void dgvNiveles_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            valorAnterior = (string)dgvNiveles.Rows[e.RowIndex].Cells["Tiempo(seg)"].Value;
        }

        private void keyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            int position = tb.SelectionStart;
            String texto = tb.Text;
            texto = texto.Insert(position, "" + e.KeyChar);
            if (e.KeyChar == 8)
            {
                e.Handled = false;
            }
            else
            {
                Regex Val = new Regex(@"^[0-9]{0,8}$");
                if (Val.IsMatch(texto))
                {
                    e.Handled = false;
                }
                else
                {
                    e.Handled = true;
                }
            }

            return;
        }

        private void validarCampoNumerico(object sender, EventArgs e)
        {
            if (sender.GetType() == typeof(TextBox))
            {
                TextBox tb = (TextBox)sender;
                if (string.IsNullOrWhiteSpace(tb.Text))
                    proveedorErrores.SetError(tb, Errores.NO_VACIO);
                else
                {
                    int valor = 0;
                    if (Int32.TryParse(tb.Text, out valor))
                    {
                        if(valor <= 0)
                            proveedorErrores.SetError(tb, Errores.CANTIDAD_INVALIDA);
                        else
                            proveedorErrores.SetError(tb, "");
                    }
                    else
                    {
                        proveedorErrores.SetError(tb, Errores.CANTIDAD_INVALIDA);
                    }
                }
            }
        }

        private void dgvModNivSeg_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            this.idNivelSeguridad = (int)(dgvModNivSeg.Rows[e.RowIndex].Cells["cmbNS"].Value);
        }

        private void dgvModNivSeg_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            int idNivelSeguridad = (int)(dgvModNivSeg.Rows[e.RowIndex].Cells["cmbNS"].Value);
            if (this.idNivelSeguridad != idNivelSeguridad)
            {
                int idModulo = (int)(dgvModNivSeg.Rows[e.RowIndex].Cells["idModulo"].Value);
                var res = iModuloNivelSeguridad.actualizarModuloNivelSeguridad(idModulo, idNivelSeguridad, Sesion.usuario.idSucursal);
                if (!res.isSuccess())
                {
                    MessageBox.Show(Errores.SIN_ACTUALIZAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dgvModNivSeg.Rows[e.RowIndex].Cells["cmbNS"].Value = this.idNivelSeguridad;
                }
            }
        }

        private void WFAsignacionNivelesSeguridad_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.Control && e.KeyCode == Keys.Q) || e.KeyCode == Keys.Escape)
                salir();
        }
    }
}
