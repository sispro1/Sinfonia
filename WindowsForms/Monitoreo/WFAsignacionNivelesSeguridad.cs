using Core.Auxiliares;
using Core.Interfaces.Monitoreo;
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
    public partial class WFAsignacionNivelesSeguridad : Form
    {
        private IModuloNivelSeguridad iMNs;
        private INivelSeguridad iNS;
        private int idNivelSeguridad = 0;

        public WFAsignacionNivelesSeguridad(IModuloNivelSeguridad _iMNs, INivelSeguridad _iNS)
        {
            InitializeComponent();

            this.iMNs = _iMNs;
            this.iNS = _iNS;
        }

        private void WFAsignacionNivelesSeguridad_Load(object sender, EventArgs e)
        {
            string mensajeError = string.Empty;

            Result<List<ModuloNivelSeguridad>> resM = iMNs.obtenerListaModuloNivelSeguridad(Sesion.usuario.idSucursal);
            List<ModuloNivelSeguridad> lModNivSeg = new List<ModuloNivelSeguridad>();
            if (resM.isSuccess())
                lModNivSeg = resM.getResult();
            else
                mensajeError = Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Módulos Nivel Seguridad") + "\n";

            Result<List<NivelSeguridad>> res = iNS.obtenerLista(Sesion.usuario.idSucursal);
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
            cmb.HeaderText = "Nivel Seguridad";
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
                var res = iMNs.actualizarModuloNivelSeguridad(idModulo, idNivelSeguridad, Sesion.usuario.idSucursal);
                if (!res.isSuccess())
                {
                    MessageBox.Show(Errores.SIN_ACTUALIZAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dgvModNivSeg.Rows[e.RowIndex].Cells["cmbNS"].Value = this.idNivelSeguridad;
                }
            }
        }

        private void cerrar()
        {
            DialogResult dRes = MessageBox.Show("¿Seguro que desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes) 
                this.Close();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            cerrar();
        }

        private void WFAsignacionNivelesSeguridad_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.Control && e.KeyCode == Keys.Q) || e.KeyCode == Keys.Escape)
                cerrar();
        }
    }
}
