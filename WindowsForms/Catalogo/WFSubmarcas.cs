using Core;
using Core.Interfaces.Repositorio;
using Core.Interfaces;
using Core.Modelos;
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
using WindowsForms.Auxiliares;

namespace WindowsForms.Catalogo
{
    public partial class WFSubmarcas : WindowsFormMonitoreable
    {
        public ISubmarca iSubmarca;
        public IMarca iMarca;
        public bool editar;
        public bool errorCarga;
        private int idSubMarca;
        public WFSubmarcas(ISubmarca iSubmarca, IMarca iMarca)
        {
            this.iMarca = iMarca;
            this.iSubmarca = iSubmarca;
            InitializeComponent();
            cargarMarcas();
        }

        private void cargarMarcas()
        {
            Result<List<Marca>> result = iMarca.consultarCatalogoCompleto();
            if (result.isSuccess())
            {
                List<Marca> lstMarcas = result.getResult();
                lstMarcas.Insert(0, new Marca(0, "-- Seleccione --"));
                cmbMarca.DataSource = lstMarcas;
                cmbMarca.ValueMember = "ID";
                cmbMarca.DisplayMember = "Descripcion";
                this.cmbMarca.SelectedIndexChanged += cmbMarca_SelectedIndexChanged;
                errorCarga = false;
            }
            else
            {
                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Marca"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                errorCarga = true;
            }
        }

        private void FormCatalogoSubmarcas_Load(object sender, EventArgs e)
        {
            chkActivo.Enabled = false;
        }

        void cmbMarca_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMarca.SelectedIndex == 0)
            {
                errorProvider1.SetError(cmbMarca, Errores.ELEGIR_OPCION);
            }
            else
            {
                errorProvider1.SetError(cmbMarca, "");
            }
        }

        private void tbClaveSubmarca_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                Result<Submarca> result = iSubmarca.consultarPorClave(tbClaveSubmarca.Text.TrimStart().TrimEnd().ToUpper());
                if (result.isSuccess())
                {
                    Submarca submarca = result.getResult();
                    idSubMarca = submarca.IdSubmarca;
                    tbClaveSubmarca.Enabled = false;
                    tbClaveSubmarca.Text = submarca.Clave;
                    tbDescripcionSubmarca.Text = submarca.Descripcion;
                    chkActivo.Checked = submarca.Activo;
                    cmbMarca.SelectedValue = submarca.IdMarca;
                    chkActivo.Enabled = true;
                    editar = true;
                    btnGuardar.Text = "Actualizar";
                }
                else
                {
                    Error error = result.getError();
                    if (error._message != Errores.SIN_RESULTADOS)
                    {
                        MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            if (char.IsPunctuation(e.KeyChar) || char.IsSymbol(e.KeyChar) || e.KeyChar == 32)
            {
                e.Handled = true;
            }
            if (e.KeyChar == 38)
            {
                e.Handled = false;
            }
        }

        private void tbClaveSubmarca_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.B)
            {
                string clave = tbClaveSubmarca.Text.TrimStart().TrimEnd().ToUpper();
                WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                    new DAOBusquedaAvanzadaCatalogos(),
                    EsquemaBusquedaAvanzada.Submarcas,
                    clave);
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID); //mostrarID es el nombre de la función que va a recibir el ID del elemento que seleccione el usuario
                busquedaAvanzada.ShowDialog();
            }
        }

        private void tbDescripcionSubmarca_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                Result<Submarca> result = iSubmarca.consultarPorDescripcion(tbDescripcionSubmarca.Text.TrimStart().TrimEnd().ToUpper());
                if (result.isSuccess())
                {
                    Submarca submarca = result.getResult();
                    idSubMarca = submarca.IdSubmarca;
                    tbClaveSubmarca.Enabled = false;
                    tbClaveSubmarca.Text = submarca.Clave;
                    tbDescripcionSubmarca.Text = submarca.Descripcion;
                    chkActivo.Checked = submarca.Activo;
                    cmbMarca.SelectedValue = submarca.IdMarca;
                    chkActivo.Enabled = true;
                    editar = true;
                    btnGuardar.Text = "Actualizar";
                }
                else
                {
                    Error error = result.getError();
                    if (error._message != Errores.SIN_RESULTADOS)
                    {
                        MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            if (char.IsPunctuation(e.KeyChar) || char.IsSymbol(e.KeyChar))
            {
                e.Handled = true;
            }
            if (e.KeyChar == 38)
            {
                e.Handled = false;
            }
        }

        private void tbDescripcionSubmarca_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.B)
            {
                string descripcion = tbDescripcionSubmarca.Text.TrimStart().TrimEnd().ToUpper();
                WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                    new DAOBusquedaAvanzadaCatalogos(),
                    EsquemaBusquedaAvanzada.Submarcas,
                    descripcion);
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID); //mostrarID es el nombre de la función que va a recibir el ID del elemento que seleccione el usuario
                busquedaAvanzada.ShowDialog();
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            guardar();
        }

        private void guardar()
        {
            if (validarCampos())
            {
                if (editar)
                {
                    ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.submarca, EsquemaPermisos.edicion, "Autorización para editar.");
                    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizarAccionGuardar);
                    control.verificaAutorizacion();
                }
                else
                {
                    ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.submarca, EsquemaPermisos.alta, "Autorizacion para guardar.");
                    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizarAccionGuardar);
                    control.verificaAutorizacion();
                }
            }
        }

        private bool validarCampos()
        {
            string alerta = "";
            if (string.IsNullOrWhiteSpace(tbClaveSubmarca.Text))
            {
                alerta = Errores.NO_VACIO_CAMPO.Replace(":campo", "Clave Submarca") + "\n";
                errorProvider1.SetError(tbClaveSubmarca, Errores.NO_VACIO);
            }
            else
            {
                if (!Validador.esAlfanumerico(tbClaveSubmarca.Text))
                {
                    alerta += Errores.NO_ALFANUMERICO_CAMPO.Replace(":campo", "Clave Submarca") + "\n";
                    errorProvider1.SetError(tbClaveSubmarca, Errores.NO_ALFANUMERICO);
                }
            }
            if (String.IsNullOrWhiteSpace(tbDescripcionSubmarca.Text))
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Descripción") + "\n";
                errorProvider1.SetError(tbDescripcionSubmarca, Errores.NO_VACIO);
            }
            else
            {
                if (!Validador.esAlfanumericoConEspacio(tbDescripcionSubmarca.Text))
                {
                    alerta += Errores.NO_ALFANUMERICO_CON_ESPACIO_CAMPO.Replace(":campo", "Descripción") + "\n";
                    errorProvider1.SetError(tbDescripcionSubmarca, Errores.NO_ALFANUMERICO_CON_ESPACIO);
                }
            }
            if (cmbMarca.SelectedIndex == 0)
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Marca") + "\n";
                errorProvider1.SetError(cmbMarca, Errores.NO_VACIO);
            }
            if (string.IsNullOrWhiteSpace(alerta))
            {
                return true;
            }
            else
            {
                MessageBox.Show(alerta, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void realizarAccionGuardar(bool autorizado)
        {
            if (autorizado)
            {
                String _claveSubmarca = tbClaveSubmarca.Text.TrimStart().TrimEnd().ToUpper();
                String _descripcionSubmarca = tbDescripcionSubmarca.Text.TrimStart().TrimEnd().ToUpper();
                bool _activo = chkActivo.Checked;
                int _idMarca = (int)cmbMarca.SelectedValue;
                if (editar)
                {
                    Submarca submarca = new Submarca(_idMarca, _claveSubmarca, _descripcionSubmarca, _activo);
                    Result<int> result = iSubmarca.actualizar(submarca, idSubMarca);
                    if (result.isSuccess())
                    {
                        MessageBox.Show("Actualización exitosa.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        limpiar();
                    }
                    else
                    {
                        MessageBox.Show(Errores.SIN_ACTUALIZAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    Submarca submarca = new Submarca(_idMarca, _claveSubmarca, _descripcionSubmarca);
                    Result<int> result = iSubmarca.guardar(submarca);
                    if (result.isSuccess())
                    {
                        MessageBox.Show("Guardado exitoso.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        limpiar();
                    }
                    else
                    {
                        MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            DialogResult dRes = MessageBox.Show("¿Seguro que desea limpiar?", "Limpiar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes)
            {
                limpiar();
            }
        }

        private void limpiar()
        {
            tbClaveSubmarca.Text = "";
            tbClaveSubmarca.Enabled = true;
            tbDescripcionSubmarca.Text = "";
            tbDescripcionSubmarca.Enabled = true;
            chkActivo.Checked = true;
            chkActivo.Enabled = false;
            cmbMarca.SelectedIndex = 0;
            editar = false;
            idSubMarca = 0;
            btnGuardar.Text = "Guardar";
            tbClaveSubmarca.Focus();
            errorProvider1.SetError(tbClaveSubmarca, "");
            errorProvider1.SetError(tbDescripcionSubmarca, "");
            errorProvider1.SetError(cmbMarca, "");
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

        private void consultarPorID(string id)
        {
            Result<Submarca> result = iSubmarca.consultarPorId(Convert.ToInt32(id));
            if (result.isSuccess())
            {
                Submarca submarca = result.getResult();
                idSubMarca = submarca.IdSubmarca;
                tbClaveSubmarca.Enabled = false;
                tbClaveSubmarca.Text = submarca.Clave;
                tbDescripcionSubmarca.Text = submarca.Descripcion;
                chkActivo.Checked = submarca.Activo;
                chkActivo.Enabled = true;
                cmbMarca.SelectedValue = submarca.IdMarca;
                editar = true;
                btnGuardar.Text = "Actualizar";
            }
            else
            {
                Error error = result.getError();
                if (error._message != Errores.SIN_RESULTADOS)
                {
                    MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        void WFSubmarca_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Q) 
            {
                cerrar();
            }
            if (e.Control && e.KeyCode == Keys.N)
            {
                btnLimpiar_Click(sender,e);
            } 
            if (e.Control && e.KeyCode == Keys.G) 
            {
                guardar();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                cerrar();
            }
        }

        private void cmbMarca_Leave(object sender, System.EventArgs e)
        {
            if ((int)cmbMarca.SelectedIndex == 0)
            {
                errorProvider1.SetError(cmbMarca, Errores.NO_VACIO);
            }
            else
            {
                errorProvider1.SetError(cmbMarca, "");
            }
        }

        private void tbDescripcionSubmarca_Leave(object sender, System.EventArgs e)
        {
            consultarPorDescripcion();
        }

        private void consultarPorDescripcion()
        {
            if (!string.IsNullOrWhiteSpace(tbDescripcionSubmarca.Text))
            {
                errorProvider1.SetError(tbClaveSubmarca, "");
                Result<Submarca> result = iSubmarca.consultarPorDescripcion(tbDescripcionSubmarca.Text.TrimStart().TrimEnd().ToUpper());
                if (result.isSuccess())
                {
                    Submarca submarca = result.getResult();
                    tbClaveSubmarca.Enabled = false;
                    idSubMarca = submarca.IdSubmarca;
                    tbClaveSubmarca.Text = submarca.Clave;
                    tbDescripcionSubmarca.Text = submarca.Descripcion;
                    chkActivo.Checked = submarca.Activo;
                    chkActivo.Enabled = true;
                    cmbMarca.SelectedValue = submarca.IdMarca;
                    editar = true;
                    btnGuardar.Text = "Actualizar";
                    errorProvider1.SetError(tbClaveSubmarca, "");
                    errorProvider1.SetError(tbDescripcionSubmarca, "");
                    errorProvider1.SetError(cmbMarca, "");
                }
            }
            else
            {
                errorProvider1.SetError(tbDescripcionSubmarca, Errores.NO_VACIO);
            }
        }

        private void tbClaveSubmarca_Leave(object sender, System.EventArgs e)
        {
            consultarPorClave();
        }

        private void consultarPorClave()
        {
            if (!string.IsNullOrWhiteSpace(tbClaveSubmarca.Text))
            {
                errorProvider1.SetError(tbClaveSubmarca, "");
                Result<Submarca> result = iSubmarca.consultarPorClave(tbClaveSubmarca.Text.TrimStart().TrimEnd().ToUpper());
                if (result.isSuccess())
                {
                    Submarca submarca = result.getResult();
                    idSubMarca = submarca.IdSubmarca;
                    tbClaveSubmarca.Enabled = false;
                    tbClaveSubmarca.Text = submarca.Clave;
                    tbDescripcionSubmarca.Text = submarca.Descripcion;
                    chkActivo.Checked = submarca.Activo;
                    chkActivo.Enabled = true;
                    cmbMarca.SelectedValue = submarca.IdMarca;
                    editar = true;
                    btnGuardar.Text = "Actualizar";
                }
            }
            else
            {
                errorProvider1.SetError(tbClaveSubmarca, Errores.NO_VACIO);
            }
        }

        private void tb_TextChanged(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                errorProvider1.SetError(tb, Errores.NO_VACIO);
            }
            else
            {
                errorProvider1.SetError(tb, "");
            }
        }
    }
}
