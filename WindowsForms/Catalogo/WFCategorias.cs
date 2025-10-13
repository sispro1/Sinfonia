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
    public partial class WFCategorias : WindowsFormMonitoreable
    {
        public bool editar;
        public ICategoriaRepositorio iCategoria;
        public int idCategoria=0;

        public WFCategorias(ICategoriaRepositorio iCategoria)
        {
            this.iCategoria = iCategoria;
            InitializeComponent();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            DialogResult dRes = MessageBox.Show("¿Seguro que desea limpiar?", "Limpiar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes)
            {
                desactivarEdicion();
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

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (validarCampos())
            {
                ControlAutorizacionesIU control = null;
                if (editar)
                {
                    control = new ControlAutorizacionesIU(EsquemaModulos.categoria, EsquemaPermisos.edicion, "Autorización para editar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                }
                else
                {
                    control = new ControlAutorizacionesIU(EsquemaModulos.categoria, EsquemaPermisos.alta, "Autorización para guardar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                }
                control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(guardar);
                control.verificaAutorizacion();
            }
        }

        private bool validarCampos()
        {
            string alerta = "";
            if (string.IsNullOrWhiteSpace(fldClave.Text))
            {
                alerta = Errores.NO_VACIO_CAMPO.Replace(":campo", "Clave Categoría") + "\n";
                errorCat.SetError(fldClave, Errores.NO_VACIO);
            }
            else
            {
                if (!Validador.esAlfanumerico(fldClave.Text))
                {
                    alerta += Errores.NO_ALFANUMERICO_CAMPO.Replace(":campo", "Clave Categoría") + "\n";
                    errorCat.SetError(fldClave, Errores.NO_ALFANUMERICO);
                }
            }

            /*if (string.IsNullOrWhiteSpace(fldDescripcion.Text))
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Descripción") + "\n";
                errorCat.SetError(fldDescripcion, Errores.NO_VACIO);
            }
            else
            {
                if (!Validador.esAlfanumericoConEspacio(fldDescripcion.Text))
                {
                    alerta += Errores.NO_ALFANUMERICO_CON_ESPACIO_CAMPO.Replace(":campo", "Descripción") + "\n";
                    errorCat.SetError(fldDescripcion, Errores.NO_ALFANUMERICO_CON_ESPACIO);
                }
            }*/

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

        private void fldClave_Press(object sender, KeyPressEventArgs e)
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

        private void fldDescripcion_Press(object sender, KeyPressEventArgs e)
        {
            /*if (e.KeyChar == '\r') // Si presionan enter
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
            }*/
        }

        private void fldClave_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.B)
            {
                WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                    new DAOBusquedaAvanzadaCatalogos(), //Implementación de la busqueda
                    EsquemaBusquedaAvanzada.Categorias, //El catalogo en cuestion, basta con buscar su catalogo dentro de EsquemaCatalogos
                    fldClave.Text); //La captura inicial que haga el usuario
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(mostrarID); //mostrarID es el nombre de la función que va a recibir el ID del elemento que seleccione el usuario
                busquedaAvanzada.ShowDialog();
            }
        }

        public void mostrarID(string ID)//ID es el id del elemento que el usuario seleccione, en esta funcion realizarían la busqueda por ID de sus interfaces
        {
            Result<Categoria> res = iCategoria.consultarPorId(Convert.ToInt16(ID));
            if (res.isSuccess())
            {
                Categoria cat = res.getResult();
                activarEdicion(cat);
            }else
            {
                if (res.getError()._message != Errores.SIN_RESULTADOS)
                {
                    MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public void activarEdicion(Categoria cat)
        {
            editar = true;
            fldClave.Enabled = false;
            idCategoria = cat.id;
            fldClave.Text = cat.clave;
            fldDescripcion.Text = cat.descripcion;
            chkActivo.Checked = cat.activo;
            chkActivo.Enabled = true;
            btnGuardar.Text = "Actualizar";
            errorCat.SetError(fldClave, "");
            errorCat.SetError(fldDescripcion, "");
        }

        public void desactivarEdicion()
        {
            editar = false;
            fldClave.Text = "";
            fldDescripcion.Text = "";
            chkActivo.Checked = true;
            chkActivo.Enabled = false;
            fldDescripcion.Enabled = true;
            fldClave.Enabled = true;
            btnGuardar.Text = "Guardar";
            fldClave.Focus();
            errorCat.SetError(fldClave, "");
            errorCat.SetError(fldDescripcion, "");
        }

        private void fldDescripcion_keyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.B)
            {
                WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                    new DAOBusquedaAvanzadaCatalogos(), //Implementación de la busqueda
                    EsquemaBusquedaAvanzada.Categorias, //El catalogo en cuestion, basta con buscar su catalogo dentro de EsquemaCatalogos
                    fldDescripcion.Text); //La captura inicial que haga el usuario
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(mostrarID); //mostrarID es el nombre de la función que va a recibir el ID del elemento que seleccione el usuario
                busquedaAvanzada.ShowDialog();
            }
        }

        private void WFCategorias_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Q)
            {
                cerrar();
            }
            else if (e.Control && e.KeyCode == Keys.N)
            {
                btnLimpiar_Click(sender, e);
            }
            else if(e.Control && e.KeyCode == Keys.G)
            {
                btnGuardar_Click(sender, e);
            }
            else if (e.KeyCode == Keys.Escape)
            {
                cerrar();
            }
        }

        private void guardar(bool tienePermiso)
        {
            if (tienePermiso)
            {
                String clave = fldClave.Text.Trim().ToUpper();
                String descripcion = fldDescripcion.Text.Trim().ToUpper();
                bool activo = chkActivo.Checked;
                if (editar)
                {
                    Categoria cat = new Categoria(0, clave, descripcion, DateTime.Now, activo);
                    Result<int> res = iCategoria.actualizar(cat, idCategoria);
                    if (res.isSuccess())
                    {
                        MessageBox.Show("Actualizado con éxito.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        desactivarEdicion();
                    }
                    else
                    {
                        MessageBox.Show(Errores.SIN_ACTUALIZAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    Categoria cat = new Categoria(0, clave, descripcion, DateTime.Now, activo);

                    Result<int> res = iCategoria.guardar(cat);
                    if (res.isSuccess())
                    {
                        MessageBox.Show("Guardado con éxito.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        desactivarEdicion();
                    }
                    else
                    {
                        MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void busquedaPorClave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(fldClave.Text))
            {
                errorCat.SetError(fldClave,Errores.NO_VACIO);
            }
            else
            {
                errorCat.SetError(fldClave, "");
                Result<Categoria> respuesta = iCategoria.consultarPorClave(fldClave.Text.Trim().ToUpper());
                if (respuesta.isSuccess())
                {
                    Categoria cat = (Categoria)respuesta.getResult();
                    activarEdicion(cat);
                }
                else
                {
                    if (respuesta.getError()._message != Errores.SIN_RESULTADOS)
                    {
                        MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        chkActivo.Checked = true;
                        chkActivo.Enabled = false;
                        editar = false;
                    }
                }
            }
        }

        private void busquedaPorDescripcion(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(fldDescripcion.Text))
            {
                errorCat.SetError(fldDescripcion, Errores.NO_VACIO);
            }
            else
            {
                errorCat.SetError(fldDescripcion, "");
                Result<Categoria> respuesta = iCategoria.consultarPorDescripcion(fldDescripcion.Text.Trim().ToUpper());
                if (respuesta.isSuccess())
                {
                    Categoria cat = (Categoria)respuesta.getResult();
                    activarEdicion(cat);
                }
                else
                {
                    if (respuesta.getError()._message != Errores.SIN_RESULTADOS)
                    {
                        MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void fld_TextChanged(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                errorCat.SetError(tb, Errores.NO_VACIO);
            }
            else
            {
                errorCat.SetError(tb, "");
            }
        }
    }
}
