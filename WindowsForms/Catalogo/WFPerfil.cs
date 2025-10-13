using Core.Interfaces.Repositorio;
using Core.Modelos;
using Negocio.Repositorio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Repositorio.Catalogo;
using Core.Auxiliares;
using WindowsForms.Permisos;
using Core.Interfaces.Permisos;
using WindowsForms.Auxiliares;

namespace WindowsForms.Catalogo
{
    public partial class WFPerfil : WindowsFormMonitoreable
    {
        ICatalogosEstaticos iCatalogosEstaticos;
        IPerfilRepositorio iPerfil;
        IPermisos iPermisos;
        DataTable datos = new DataTable();
        public WFPerfil(ICatalogosEstaticos _iCatalogosEstaticos, IPerfilRepositorio _iPerfil, IPermisos _iPermisos)
        {
            InitializeComponent();
            iCatalogosEstaticos = _iCatalogosEstaticos;
            iPerfil = _iPerfil;
            iPermisos = _iPermisos;
            llenarComboPerfiles();
        }
        private void permisoEditar() {
            ControlAutorizacionesIU autorizacionVarConf = new ControlAutorizacionesIU(EsquemaModulos.permiso, EsquemaPermisos.edicion, "Abrir Variables de Configuración");
            autorizacionVarConf.autorizacionBuscada += autorizacionBuscada;
            autorizacionVarConf.verificaAutorizacion();
        }
        void autorizacionBuscada(bool tienePermiso)
        {
            if (tienePermiso)
            {
                actualizarPermiso();
            }
            else {

            }
        }

        private void llenarComboPerfiles() {
            Result<List<Perfil>> result = iPerfil.consultarCatalogoCompleto();
            if (result.isSuccess()) {
                List<Perfil> perfiles = result.getResult();
                perfiles.Insert(0, new Perfil(0, "-- Seleccione --"));
                cmbPerfiles.DataSource = perfiles;
                cmbPerfiles.ValueMember = "idPerfil";
                cmbPerfiles.DisplayMember = "nombre";
                cmbPerfiles.SelectedIndexChanged += new EventHandler(cmbPerfilesSelectedIndexChanged);
            }
            else
            {
                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo","Perfiles"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void cmbPerfilesSelectedIndexChanged(object sender, EventArgs e) {
            if (Int32.Parse(cmbPerfiles.SelectedValue.ToString()) != 0)
                llenarPermisos(Int32.Parse(cmbPerfiles.SelectedValue.ToString()));
            else
                datos.Clear();
                
        }
        
        private void llenarPermisos(int idPerfil) {
            
            Result<List<PerfilModuloPermiso>> resultPermisos = iPerfil.consultarPermisosPerfil(idPerfil);
            if (resultPermisos.isSuccess())
            {
                datos = RNPerfil.convertirListaPermisosADataTable(resultPermisos.getResult());
                this.dgPermisos.DataSource = datos;
                for (int i = 0; i < dgPermisos.Columns.Count; i++) {
                    if (i == 0)
                    {
                        this.dgPermisos.Columns[i].FillWeight = 3;
                    }
                    else {
                        this.dgPermisos.Columns[i].FillWeight = 1;
                    }
                }
                cambiarColorModuloSinPermiso();
            }else
            {
                MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void cambiarColorModuloSinPermiso() {
            for (int i = 0; i < dgPermisos.RowCount; i++) {
                for (int j = 0; j < dgPermisos.ColumnCount; j++) {
                    if (dgPermisos.Rows[i].Cells[j].Value.Equals("")) {
                        dgPermisos.Rows[i].Cells[j].Style.BackColor = System.Drawing.Color.LightGray;
                    }
                }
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

        private void btnCancelarClick(object sender, EventArgs e)
        {
            cerrar();
        }

        /******************ATAJOS**************/
        void accionAtajos(object sender, System.Windows.Forms.KeyEventArgs e)
         {
            if (e.Control && e.KeyCode == Keys.Q) 
            {
                cerrar();
            }
            if (e.KeyCode == Keys.Escape)
            {
                cerrar();
            }
            if (e.Control && e.KeyCode == Keys.N)
            {
                cmbPerfiles.SelectedIndex = 0;
            } 
         }

        private void dgPermisosPaint(object sender, PaintEventArgs e)
        {
            cambiarColorModuloSinPermiso();
        }

        private void btnAgregarPermiso_Click(object sender, EventArgs e)
        {
            int idPerfil = (int)cmbPerfiles.SelectedValue;
            WFPermisos permisos = new WFPermisos(iCatalogosEstaticos, iPerfil, iPermisos, idPerfil);
            permisos.StartPosition = FormStartPosition.CenterScreen;
            permisos.ShowDialog();
        }
        /// <summary>
        /// Eveento clic Agregar Perfil
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnAgregarPerfil_Click(object sender, EventArgs e)
        {
            WFAgregarPerfil agregarPerfil = new WFAgregarPerfil(iPerfil);
            agregarPerfil.perfilGuardado += agregarPerfil_perfilGuardado;
            agregarPerfil.StartPosition = FormStartPosition.CenterScreen;
            agregarPerfil.ShowDialog();
        }
        /// <summary>
        /// Cuando se guarda un perfil se recargan los perfiles y se selecciona el perfil guardado.
        /// </summary>
        /// <param name="idPerfil"></param>
        void agregarPerfil_perfilGuardado(int _idPerfil)
        {
            llenarComboPerfiles();
            cmbPerfiles.SelectedValue = _idPerfil;
        }
        /// <summary>
        /// Cambiar el permiso con doble clic.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dgPermisos_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            permisoEditar();
        }

        private void actualizarPermiso()
        {
            if (dgPermisos.CurrentCell != null)
            {
                string permiso = dgPermisos.CurrentCell.Value.ToString();
                if (!permiso.Equals(string.Empty))
                {
                    int idPerfil = (int)cmbPerfiles.SelectedValue;
                    int indiceColumna = dgPermisos.CurrentCell.ColumnIndex;
                    string descripcionPermiso = dgPermisos.Columns[indiceColumna].HeaderText;
                    int indiceFila = dgPermisos.CurrentCell.RowIndex;
                    string descripcionModulo = dgPermisos.Rows[indiceFila].Cells[0].Value.ToString();
                    if (permiso.Equals("SÍ"))
                    {
                        Result<bool> res = iPermisos.eliminarPermiso(descripcionModulo, descripcionPermiso, idPerfil);
                        if (!res.isSuccess())
                            MessageBox.Show(Errores.SIN_ACTUALIZAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else if (permiso.Equals("NO"))
                    {
                        Result<int> res = iPermisos.guardarPermisoDesdePerfil(descripcionModulo, descripcionPermiso, idPerfil);
                        if (!res.isSuccess())
                            MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    llenarPermisos(idPerfil);
                    dgPermisos.CurrentCell = dgPermisos[indiceColumna, indiceFila];
                }
            }
        }
        private void dgPermisos_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                permisoEditar();
                e.Handled = true;
            }
        }
    }
}
