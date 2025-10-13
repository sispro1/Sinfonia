using System;
using Core.Interfaces.Repositorio;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Core;
using Core.Modelos;
using Repositorio.Catalogo;
using Core.Auxiliares;
using WindowsForms.Auxiliares;

namespace WindowsForms.Catalogo
{
    public partial class WFLineaDeNegocio : WindowsFormMonitoreable
    {
        public bool editar;
        public ILineaNegocioABC iLineaNegocio;
        private int idLN = 0;

        public WFLineaDeNegocio(ILineaNegocioABC iLineaNegocio)
        {
            this.iLineaNegocio = iLineaNegocio;
            InitializeComponent();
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
            idLN = 0;
            tbClaveNegocio.Text = "";
            tbClaveNegocio.Enabled = true;
            tbDescripcionLinea.Text = "";
            tbDescripcionLinea.Enabled = true;
            chkActivo.Enabled = false;
            chkActivo.Checked = true;
            btnGuardar.Text = "Guardar";
            editar = false;
            tbClaveNegocio.Focus();
            errorProvider1.SetError(tbClaveNegocio, "");
            errorProvider1.SetError(tbDescripcionLinea, "");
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
                    ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.lineaNegocio, EsquemaPermisos.edicion, "Autorización para editar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizarAccionGuardar);
                    control.verificaAutorizacion();
                }
                else
                {
                    ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.lineaNegocio, EsquemaPermisos.alta, "Autorización para guardar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizarAccionGuardar);
                    control.verificaAutorizacion();
                }
            }
        }

        private bool validarCampos()
        {
            string alerta = "";
            if (string.IsNullOrWhiteSpace(tbClaveNegocio.Text))
            {
                alerta = Errores.NO_VACIO_CAMPO.Replace(":campo", "Clave Negocio") + "\n";
                errorProvider1.SetError(tbClaveNegocio, Errores.NO_VACIO);
            }
            else
            {
                if (!Validador.esAlfanumerico(tbClaveNegocio.Text))
                {
                    alerta += Errores.NO_ALFANUMERICO_CAMPO.Replace(":campo", "Clave Negocio") + "\n";
                    errorProvider1.SetError(tbClaveNegocio, Errores.NO_ALFANUMERICO);
                }
            }
            if (string.IsNullOrWhiteSpace(tbDescripcionLinea.Text))
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Descripción") + "\n";
                errorProvider1.SetError(tbDescripcionLinea, Errores.NO_VACIO);
            }
            else
            {
                if (!Validador.esAlfanumericoConEspacio(tbDescripcionLinea.Text))
                {
                    alerta += Errores.NO_ALFANUMERICO_CON_ESPACIO_CAMPO.Replace(":campo", "Descripción") + "\n";
                    errorProvider1.SetError(tbDescripcionLinea, Errores.NO_ALFANUMERICO_CON_ESPACIO);
                }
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
                    string _claveLineaNegocio = tbClaveNegocio.Text.TrimStart().TrimEnd().ToUpper();
                    string _descripcionLineaNegocio = tbDescripcionLinea.Text.TrimStart().TrimEnd().ToUpper();
                    bool _activo = chkActivo.Checked;
                    if (editar) // Si no es nuevo, se actualiza la bd
                    {
                        LineaNegocio ln = new LineaNegocio(_claveLineaNegocio, _descripcionLineaNegocio, _activo);
                        Result<int> result = iLineaNegocio.actualizar(ln, idLN);
                        if (result.isSuccess())
                        {
                            MessageBox.Show("Actualizado con éxito.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                            limpiar();
                        }
                        else
                        {
                            MessageBox.Show(Errores.SIN_ACTUALIZAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        LineaNegocio ln = new LineaNegocio(_claveLineaNegocio, _descripcionLineaNegocio, true);
                        Result<int> result = iLineaNegocio.guardar(ln);
                        if (result.isSuccess())
                        {
                            MessageBox.Show("Guardado con éxito.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                            limpiar();
                        }
                        else
                        {
                            MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
        }

        private void pintarLineaNegocio(LineaNegocio ln)
        {
            idLN = ln.IdLineaNegocio;
            tbClaveNegocio.Text = ln.Clave;
            tbClaveNegocio.Enabled = false;
            tbDescripcionLinea.Text = ln.Descripcion;
            chkActivo.Checked = ln.Activo;
            chkActivo.Enabled = true;
            editar = true;
            btnGuardar.Text = "Actualizar";
        }

        private void tbClave_Press(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r') // Si presionan enter
            {
                consultarPorClave();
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

        private void consultarPorClave()
        {
            if (string.IsNullOrWhiteSpace(tbClaveNegocio.Text))
            {
                errorProvider1.SetError(tbClaveNegocio, Errores.NO_VACIO);
            }
            else
            {
                Result<LineaNegocio> result = iLineaNegocio.consultarPorClave(tbClaveNegocio.Text.TrimStart().TrimEnd().ToUpper());
                if (result.isSuccess())
                {
                    LineaNegocio ln = result.getResult();
                    pintarLineaNegocio(ln);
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
        }

        private void tbDescripcionLinea_Press(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r') // Si presionan enter
            {
                consultarPorDescripcion();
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

        private void consultarPorDescripcion()
        {
            if (string.IsNullOrWhiteSpace(tbDescripcionLinea.Text))
            {
                errorProvider1.SetError(tbDescripcionLinea, Errores.NO_VACIO);
            }
            else
            {
                Result<LineaNegocio> result = iLineaNegocio.consultarPorDescripcion(tbDescripcionLinea.Text.TrimStart().TrimEnd().ToUpper());
                if (result.isSuccess())
                {
                    LineaNegocio ln = result.getResult();
                    pintarLineaNegocio(ln);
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
        }

        private void tbClaveNegocio_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.B)
            {
                string descripcion = tbClaveNegocio.Text.TrimStart().TrimEnd().ToUpper();
                WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                    new DAOBusquedaAvanzadaCatalogos(), //Implementación de la busqueda
                    EsquemaBusquedaAvanzada.LineaDeNegocio, //El catalogo en cuestion, basta con buscar su catalogo dentro de EsquemaCatalogos
                    descripcion); //La captura inicial que haga el usuario
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID); //mostrarID es el nombre de la función que va a recibir el ID del elemento que seleccione el usuario
                busquedaAvanzada.ShowDialog();//Mostar la ventana
            }
        }

        private void tbDescripcionLinea_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.B)
            {
                string descripcion = tbDescripcionLinea.Text.TrimStart().TrimEnd().ToUpper();
                WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                    new DAOBusquedaAvanzadaCatalogos(), //Implementación de la busqueda
                    EsquemaBusquedaAvanzada.LineaDeNegocio, //El catalogo en cuestion, basta con buscar su catalogo dentro de EsquemaCatalogos
                    descripcion); //La captura inicial que haga el usuario
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID); //mostrarID es el nombre de la función que va a recibir el ID del elemento que seleccione el usuario
                busquedaAvanzada.ShowDialog();//Mostar la ventana
            }
        }

        private void consultarPorID(string ID)
        {
            Result<LineaNegocio> result = iLineaNegocio.buscarPorId(Convert.ToInt32(ID));
            if (result.isSuccess())
            {
                LineaNegocio ln = result.getResult();
                pintarLineaNegocio(ln);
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

        void WFLineaDeNegocio_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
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
            if (e.KeyCode == Keys.Escape)
            {
                cerrar();
            }
        }

        private void tbDescripcionLinea_Leave(object sender, System.EventArgs e)
        {
            consultarPorDescripcion();
        }

        private void tbClaveNegocio_Leave(object sender, System.EventArgs e)
        {
            consultarPorClave();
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
