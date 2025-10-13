using Core.Auxiliares;
using Core.Interfaces.Promocion;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Repositorio.Articulo;
using Repositorio.Configuraciones;
using Repositorio.Promocion;
using Repositorio.Repositorio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsForms.Promocion
{
    public partial class WFMenuPromocion : Form
    {
        IPromocion iPromocion;
        ICatalogosEstaticos iCatalogosEstaticos;
        List<TipoPromocion> tipoProm;
        public String errorCarga = "";
        public WFMenuPromocion(IPromocion _iPromocion, ICatalogosEstaticos _iCatalogosEstaticos)
        {
            
            InitializeComponent();
            this.iCatalogosEstaticos = _iCatalogosEstaticos;
            this.iPromocion = _iPromocion;
            cargarDatos();
        }
        private void cargarDatos() {
            cargarDgvPromocion();
            llenarTipo();
            llenarEstatus();
            tbClavePromo.Focus();
        }

        private void cargarDgvPromocion()
        {
            Result<DataTable> result = iPromocion.consultarPromociones();
            if (result.isSuccess())
            {
                dgvPromocion.DataSource = result.getResult();
                dgvPromocion.Columns["id_promocion"].Visible = false;
            }

        }
        private void llenarTipo()
        {
            Result<List<TipoPromocion>> res = iCatalogosEstaticos.consultarCatalogoTipoPromocion();
            if (res.isSuccess())
            {
                Dictionary<int, String> combo = new Dictionary<int, String>();
                combo.Add(0, "-- SELECCIONE --");
                tipoProm = res.getResult();
                foreach (var tipoP in tipoProm)
                {
                    combo.Add(tipoP.idTipoPromocion, tipoP.descripcion);
                }

                cbTipoPromocion.DataSource = new BindingSource(combo, null);
                cbTipoPromocion.DisplayMember = "Value";
                cbTipoPromocion.ValueMember = "Key";
            }
            else
            {
                errorCarga += Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Tipo Promocion.") + "\n";
            }
        }
        private void llenarEstatus()
        {
            Result<List<TipoPromocion>> res = iCatalogosEstaticos.consultarCatalogoTipoPromocion();
            if (res.isSuccess())
            {
                Dictionary<int, String> combo = new Dictionary<int, String>();
                combo.Add(2, "-- SELECCIONE --");
                combo.Add(1, "Activo");
                combo.Add(0, "Inactivo");
                tipoProm = res.getResult();
                cbEstatus.DataSource = new BindingSource(combo, null);
                cbEstatus.DisplayMember = "Value";
                cbEstatus.ValueMember = "Key";
            }
            else
            {
                errorCarga += Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Tipo Promocion.") + "\n";
            }
        }

        private void btnAgregarPromo_Click(object sender, EventArgs e)
        {
            Promoción promocion = new Promoción(new DAOCatalogosEstaticos(), new DAOArticulo(), new DAOAgrupadorArticulo(), new DAOFamilia(), new DAOProveedor(), new DAOUnidadDeMedida(), new DAOPromocion(), new DAOArticuloExistencia(), new DAOProveedor(), new DAOLineaNegocio(), new DAOVariableConfiguracion());
            promocion.StartPosition = FormStartPosition.CenterScreen;
            promocion.ShowDialog();
            cargarDgvPromocion();
        }

        private void dgvPromocion_CellDoubleClick(object sender, System.Windows.Forms.DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                dgvPromocion.Rows[e.RowIndex].Selected = true;
                Promoción promocion                    = new Promoción(new DAOCatalogosEstaticos(), new DAOArticulo(), new DAOAgrupadorArticulo(), new DAOFamilia(), new DAOProveedor(), new DAOUnidadDeMedida(), new DAOPromocion(), Convert.ToInt32(dgvPromocion.Rows[e.RowIndex].Cells[0].Value.ToString()), new DAOArticuloExistencia(), new DAOProveedor(), new DAOLineaNegocio(), new DAOVariableConfiguracion());
                promocion.StartPosition                = FormStartPosition.CenterScreen;
                promocion.ShowDialog();
                
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            limpiar();
        }
        private void limpiar() {
            tbClavePromo.Text = "";
            tbDescPromo.Text = "";
            tbClavePromo.Enabled = true;
            tbDescPromo.Enabled = true;
            btnBuscar.Enabled = true;
            cbTipoPromocion.SelectedIndex = 0;
            cbEstatus.SelectedIndex = 0;
            buscar();
        }
        private void cb_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (validarDatos()) {
                buscar();
            }
        }
        private bool validarDatos() {
            bool valido = true;
            string mensaje = "";
            if (!string.IsNullOrWhiteSpace(tbClavePromo.Text))
            {
                if (!Validador.esAlfanumerico(tbClavePromo.Text))
                {
                    mensaje += Errores.NO_ALFANUMERICO_CAMPO.Replace(":campo", "Clave Promoción") + "\n";
                    errorProvider1.SetError(tbClavePromo, Errores.NO_ALFANUMERICO);
                    valido = false;
                }
            }
            if (!string.IsNullOrWhiteSpace(tbDescPromo.Text))
            {
                if (!Validador.esAlfanumerico(tbDescPromo.Text))
                {
                    mensaje += Errores.NO_ALFANUMERICO_CAMPO.Replace(":campo", "Nombre Promoción") + "\n";
                    errorProvider1.SetError(tbDescPromo, Errores.NO_ALFANUMERICO);
                    valido = false;
                }
            }
            if (string.IsNullOrWhiteSpace(tbClavePromo.Text) && string.IsNullOrWhiteSpace(tbDescPromo.Text) && cbEstatus.SelectedIndex == 0 && cbTipoPromocion.SelectedIndex == 0)
            {
                mensaje += Errores.NO_FILTROS + "\n";
                valido = false;
            }
            if (!valido)
                MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return valido;
        }
        private void buscar() {
            Result<DataTable> result = iPromocion.filtrarPromocion(tbClavePromo.Text, tbDescPromo.Text, Convert.ToInt32(cbTipoPromocion.SelectedValue), Convert.ToInt32(cbEstatus.SelectedValue));
            if(result.isSuccess()){
                dgvPromocion.DataSource = result.getResult();
                dgvPromocion.Columns["id_promocion"].Visible = false;
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            cerrar();
        }
        private void cerrar()
        {
            DialogResult dRes = MessageBox.Show("¿Seguro que desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes)
            {
                this.Close();
            }
        }
        void WFMenuPromociones_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Q) //CERRAR
            {
                cerrar();
            }
            if (e.KeyCode == Keys.Escape) //CERRAR
            {
                cerrar();
            }
            if (e.Control && e.KeyCode == Keys.L) //Limpiar
            {
                limpiar();
            }
            if (e.Control && e.KeyCode == Keys.F) //Buscar
            {
                if (validarDatos())
                {
                    buscar();
                }
            }
            if (e.Control && e.KeyCode == Keys.N) //nueva
            {
                Promoción promocion = new Promoción(new DAOCatalogosEstaticos(), new DAOArticulo(), new DAOAgrupadorArticulo(), new DAOFamilia(), new DAOProveedor(), new DAOUnidadDeMedida(), new DAOPromocion(), new DAOArticuloExistencia(), new DAOProveedor(), new DAOLineaNegocio(), new DAOVariableConfiguracion());
                promocion.StartPosition = FormStartPosition.CenterScreen;
                promocion.ShowDialog();
                cargarDgvPromocion();
            }
        }
        private void tbConfNombre_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (char.IsSymbol(e.KeyChar) || char.IsPunctuation(e.KeyChar))
            {
                e.Handled = true;
            }
            if (e.KeyChar == 47 || e.KeyChar == 45 || e.KeyChar == 95)
            {
                e.Handled = false;
            }
            if (char.IsControl(e.KeyChar))
            {
                e.Handled = false;
            }
        }

        private void dgv_keyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) {
                DataGridViewRow r = dgvPromocion.CurrentRow;
                if (r != null){
                    Promoción promocion = new Promoción(new DAOCatalogosEstaticos(), new DAOArticulo(), new DAOAgrupadorArticulo(), new DAOFamilia(), new DAOProveedor(), new DAOUnidadDeMedida(), new DAOPromocion(), Convert.ToInt32(r.Cells[0].Value.ToString()), new DAOArticuloExistencia(), new DAOProveedor(), new DAOLineaNegocio(), new DAOVariableConfiguracion());
                    promocion.StartPosition = FormStartPosition.CenterScreen;
                    promocion.ShowDialog();
                }
                else {
                    MessageBox.Show("adios", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
