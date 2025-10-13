using Core.Interfaces.Permisos;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsForms.Permisos
{
    public partial class WFPermisos : Form
    {
        ICatalogosEstaticos iCatalogosEstaticos;
        IPerfilRepositorio iPerfil;
        IPermisos iPermisos;
        public WFPermisos(ICatalogosEstaticos _iCatalogosEstaticos, IPerfilRepositorio _iPerfil, IPermisos _iPermisos, int idPerfil)
        {
            InitializeComponent();
            iCatalogosEstaticos = _iCatalogosEstaticos;
            iPerfil = _iPerfil;
            iPermisos = _iPermisos;
            cargarComboModulo();
            cargarComboPermiso();
            cargarComboPerfil();
            cmbPerfil.SelectedValue = idPerfil;
        }
        private void cargarComboModulo()
        {
            Result<List<Modulo>> res = iCatalogosEstaticos.consultarCatalogoModulo();
            List<Modulo> lm = new List<Modulo>(); 
            if (res.isSuccess()) {
                lm = res.getResult();
                cmbModulo.DataSource = lm;
                cmbModulo.ValueMember = "ID";
                cmbModulo.DisplayMember = "descripcion";
                cmbModulo.SelectedIndex = 0;
            }
        }
        private void cargarComboPermiso()
        {
            Result<List<Permiso>> res = iCatalogosEstaticos.consultarCatalogoPermiso();
            List<Permiso> lp = new List<Permiso>();
            if (res.isSuccess())
            {
                lp = res.getResult();
                cmbPermiso.DataSource = lp;
                cmbPermiso.ValueMember = "ID";
                cmbPermiso.DisplayMember = "descripcion";
                cmbPermiso.SelectedIndex = 0;
            }
        }
        private void cargarComboPerfil()
        {
            Result<List<Perfil>> res = iPerfil.consultarCatalogoCompleto();
            List<Perfil> lperfil = new List<Perfil>();
            if (res.isSuccess())
            {
                lperfil = res.getResult();
                lperfil.Insert(0, new Perfil(0, "-- Seleccione --"));
                cmbPerfil.DataSource = lperfil;
                cmbPerfil.ValueMember = "idPerfil";
                cmbPerfil.DisplayMember = "nombre";
                cmbPerfil.SelectedIndex = 0;
            }
        }
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            Result<int> res = iPermisos.guardarPermiso(Convert.ToInt32(cmbModulo.SelectedValue), Convert.ToInt32(cmbPermiso.SelectedValue), Convert.ToInt32(cmbPerfil.SelectedValue));
            if (res.isSuccess())
            {
                if (res.getResult() == -1)
                {
                    MessageBox.Show("Registro Existente.", "Permiso", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
                else {
                    MessageBox.Show("Guardado exitoso.", "Permiso", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
            }
        }
        /// <summary>
        /// Evento para escuchar los atajos del teclado.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void WFPermisos_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
        }
    }
}
