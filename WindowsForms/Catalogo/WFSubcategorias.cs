using Core;
using Core.Auxiliares;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Repositorio.Catalogo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using WindowsForms.Auxiliares;

namespace WindowsForms.Catalogo
{
    public partial class WFSubcategorias : WindowsFormMonitoreable
    {
        public ISubcategoriaABC iSubcategoria;
        public ICategoriaRepositorio iCategoriaRepositorio;
        public bool editar;
        public bool errorCarga;

        public  WFSubcategorias(ISubcategoriaABC iSubcategoria, ICategoriaRepositorio iCategoriaRepositorio)
        {
            this.iCategoriaRepositorio = iCategoriaRepositorio;
            this.iSubcategoria = iSubcategoria;
            InitializeComponent();
            cargarCategorias();
        }

        private void cargarCategorias()
        {
            Result<List<Categoria>> result = iCategoriaRepositorio.consultarCatalogoCompleto();
            if (result.isSuccess())
            {
                List<Categoria> lstCategorias = result.getResult();
                lstCategorias.Insert(0, new Categoria(0, "-- Seleccione --"));
                cmbCategoria.DataSource = lstCategorias;
                cmbCategoria.ValueMember = "id";
                cmbCategoria.DisplayMember = "descripcion";
                cmbCategoria.SelectedValue = 0;
                this.cmbCategoria.SelectedIndexChanged += cmbCategoria_SelectedIndexChanged;
                errorCarga = false;
            }
            else
            {
                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Categoría"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                errorCarga = true;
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
            tbClaveCategoria.Text = "";
            tbClaveCategoria.Enabled = true;
            tbDescripcionCategoria.Text = "";
            tbDescripcionCategoria.Enabled = true;
            cmbCategoria.SelectedValue = 0;
            chkActivo.Checked = true;
            chkActivo.Enabled = false;
            editar = false;
            btnGuardar.Text = "Guardar";
            tbClaveCategoria.Focus();
            errorSub.SetError(tbClaveCategoria, "");
            errorSub.SetError(tbDescripcionCategoria, "");
            errorSub.SetError(cmbCategoria, "");
        }

        private void btnCancelar_Click(object sender, EventArgs e)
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

        private void tbClaveCategoria_Press(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r') // Si presionan enter
            {
                busquedaPorClave(sender, e);
            }
            if (char.IsSymbol(e.KeyChar) || char.IsPunctuation(e.KeyChar) || e.KeyChar == 32)
            {
                e.Handled = true;
            }
            if (e.KeyChar == 38)
            {
                e.Handled = false;
            }
        }

        private void tbDescripcionCategoria_Press(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r') // Si presionan enter
            {
                busquedaPorDescripcion(sender, e);
            }
            if (char.IsSymbol(e.KeyChar) || char.IsPunctuation(e.KeyChar))
            {
                e.Handled = true;
            }
            if (e.KeyChar == 38)
            {
                e.Handled = false;
            }
        }

        private void cmbCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbCategoria.SelectedValue) == 0)
            {
                errorSub.SetError(cmbCategoria, Errores.ELEGIR_OPCION);
            }
            else
            {
                errorSub.SetError(cmbCategoria, "");
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (validarCampos())
            {
                ControlAutorizacionesIU control = null;
                if (editar)
                {
                    control = new ControlAutorizacionesIU(EsquemaModulos.subcategoria, EsquemaPermisos.edicion, "Autorización para editar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                }
                else
                {
                    control = new ControlAutorizacionesIU(EsquemaModulos.subcategoria, EsquemaPermisos.alta, "Autorización para guardar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                }
                control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(guardar);
                control.verificaAutorizacion();
            }
        }

        private bool validarCampos()
        {
            string alerta = "";
            if (string.IsNullOrWhiteSpace(tbClaveCategoria.Text))
            {
                alerta = Errores.NO_VACIO_CAMPO.Replace(":campo", "Clave Subcategoría") + "\n";
                errorSub.SetError(tbClaveCategoria, Errores.NO_VACIO);
            }
            else
            {
                if (!Validador.esAlfanumerico(tbClaveCategoria.Text))
                {
                    alerta += Errores.NO_ALFANUMERICO_CAMPO.Replace(":campo", "Clave Subcategoría") + "\n";
                    errorSub.SetError(tbClaveCategoria, Errores.NO_ALFANUMERICO);
                }
            }
            if (string.IsNullOrWhiteSpace(tbDescripcionCategoria.Text))
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Descripción") + "\n";
                errorSub.SetError(tbDescripcionCategoria, Errores.NO_VACIO);
            }
            else
            {
                if (!Validador.esAlfanumericoConEspacio(tbDescripcionCategoria.Text))
                {
                    alerta += Errores.NO_ALFANUMERICO_CON_ESPACIO_CAMPO.Replace(":campo", "Descripción") + "\n";
                    errorSub.SetError(tbDescripcionCategoria, Errores.NO_ALFANUMERICO_CON_ESPACIO);
                }
            }
            if (Convert.ToInt32(cmbCategoria.SelectedValue) == 0)
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Categoría") + "\n";
                errorSub.SetError(cmbCategoria, Errores.ELEGIR_OPCION);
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

        private void tbClaveCategoria_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.B)
            {
                string descripcion = tbClaveCategoria.Text.TrimStart().TrimEnd().ToUpper();
                WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                    new DAOBusquedaAvanzadaCatalogos(), //Implementación de la busqueda
                    EsquemaBusquedaAvanzada.Subcategorias, //El catalogo en cuestion, basta con buscar su catalogo dentro de EsquemaCatalogos
                    descripcion); //La captura inicial que haga el usuario
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID); //mostrarID es el nombre de la función que va a recibir el ID del elemento que seleccione el usuario
                busquedaAvanzada.ShowDialog();//Mostar la ventana
            }
        }

        private void tbDescripcionCategoria_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.B)
            {
                string descripcion = tbDescripcionCategoria.Text.TrimStart().TrimEnd().ToUpper();
                WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                    new DAOBusquedaAvanzadaCatalogos(), //Implementación de la busqueda
                    EsquemaBusquedaAvanzada.Subcategorias, //El catalogo en cuestion, basta con buscar su catalogo dentro de EsquemaCatalogos
                    descripcion); //La captura inicial que haga el usuario
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID); //mostrarID es el nombre de la función que va a recibir el ID del elemento que seleccione el usuario
                busquedaAvanzada.ShowDialog();//Mostar la ventana
            }
        }

        private void consultarPorID(string ID)
        {
            Result<Subcategoria> result = iSubcategoria.buscarPorId(Convert.ToInt32(ID));
            if (result.isSuccess())
            {
                Subcategoria subcategoria = result.getResult();
                pintarSubcategoria(subcategoria);
            }
            else
            {
                Error error = result.getError();
                if (error._message != Errores.SIN_RESULTADOS)
                {
                    MessageBox.Show(Errores.SIN_CONSULTA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void busquedaPorClave(Object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbClaveCategoria.Text))
            {
                errorSub.SetError(tbClaveCategoria, Errores.NO_VACIO);
            }
            else
            {
                errorSub.SetError(tbClaveCategoria, "");
                Result<Subcategoria> result = iSubcategoria.consultarPorClave(tbClaveCategoria.Text.TrimStart().TrimEnd().ToUpper());
                if (result.isSuccess())
                {
                    Subcategoria subCategoria = result.getResult();
                    pintarSubcategoria(subCategoria);
                }
                else
                {
                    Error error = result.getError();
                    if (error._message != Errores.SIN_RESULTADOS)
                    {
                        MessageBox.Show(Errores.SIN_CONSULTA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void busquedaPorDescripcion(Object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbDescripcionCategoria.Text))
            {
                errorSub.SetError(tbDescripcionCategoria, Errores.NO_VACIO);
            }
            else
            {
                errorSub.SetError(tbDescripcionCategoria, "");
                Result<Subcategoria> result = iSubcategoria.consultarPorDescripcion(tbDescripcionCategoria.Text.TrimStart().TrimEnd().ToUpper());
                if (result.isSuccess())
                {
                    Subcategoria subcategoria = result.getResult();
                    pintarSubcategoria(subcategoria);
                }
                else
                {
                    Error error = result.getError();
                    if (error._message != Errores.SIN_RESULTADOS)
                    {
                        MessageBox.Show(Errores.SIN_CONSULTA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void pintarSubcategoria(Subcategoria subcategoria)
        {
            tbClaveCategoria.Text = subcategoria.Clave;
            tbClaveCategoria.Enabled = false;
            tbDescripcionCategoria.Text = subcategoria.Descripcion;
            chkActivo.Checked = subcategoria.Activo;
            chkActivo.Enabled = true;
            cmbCategoria.SelectedValue = subcategoria.IdCategoria;
            editar = true;
            btnGuardar.Text = "Actualizar";

            errorSub.SetError(tbClaveCategoria, "");
            errorSub.SetError(tbDescripcionCategoria, "");
        }

        private void guardar(bool tienePermiso)
        {
            if (tienePermiso)
            {
                String _claveSubmarca = tbClaveCategoria.Text.TrimStart().TrimEnd().ToUpper();
                String _descripcionSubmarca = tbDescripcionCategoria.Text.TrimStart().TrimEnd().ToUpper();
                bool _activo = chkActivo.Checked;
                int _idCategoria = (int)cmbCategoria.SelectedValue;
                if (editar)
                {
                    Subcategoria subcategoria = new Subcategoria(_idCategoria, _claveSubmarca, _descripcionSubmarca, _activo);
                    Result<int> result = iSubcategoria.actualizar(subcategoria);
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
                    Subcategoria subcategoria = new Subcategoria(_idCategoria, _claveSubmarca, _descripcionSubmarca,_activo);
                    Result<int> result = iSubcategoria.guardar(subcategoria);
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

        private void WFSubcategorias_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.G)
            {
                btnGuardar_Click(sender, e);               
            }
            else if(e.Control && e.KeyCode == Keys.N)
            {
                btnLimpiar_Click(sender,e);
            }
            else if (e.Control && e.KeyCode == Keys.Q)
            {
                cerrar();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                cerrar();
            }
        }

        private void tb_TextChanged(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                errorSub.SetError(tb, Errores.NO_VACIO);
            }
            else
            {
                errorSub.SetError(tb, "");
            }
        }
    }
}
