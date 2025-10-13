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
    public partial class WFMarcas : WindowsFormMonitoreable
    {
        public IMarca iMarca;
        private bool editar;
        private int idMarca=0;

        public WFMarcas(IMarca iMarca)
        {
            this.iMarca = iMarca;
            InitializeComponent();
        }

        private void tbClaveMarca_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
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

        private void tbClaveMarca_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.B) // Si se presiona Alt+Enter(13 o '\r')
            {
                string clave = tbClaveMarca.Text.TrimStart().TrimEnd().ToUpper();
                WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                    new DAOBusquedaAvanzadaCatalogos(), //Implementación de la busqueda
                    EsquemaBusquedaAvanzada.Marcas, //El catalogo en cuestion, basta con buscar su catalogo dentro de EsquemaCatalogos
                    clave); //La captura inicial que haga el usuario
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarID); //mostrarID es el nombre de la función que va a recibir el ID del elemento que seleccione el usuario
                busquedaAvanzada.ShowDialog();//Mostar la ventana
            }
        }

        private void tbDescripcionMarca_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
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
            Result<Marca> result = iMarca.consultarPorDescripcion(tbDescripcionMarca.Text.TrimStart().TrimEnd().ToUpper());
            if (result.isSuccess())
            {
                Marca marca = result.getResult();
                idMarca = marca.ID; 
                tbClaveMarca.Enabled = false;
                tbClaveMarca.Text = marca.Clave;
                tbDescripcionMarca.Text = marca.Descripcion;
                chkActivo.Checked = marca.Activo;
                chkActivo.Enabled = true;
                editar = true;
                btnGuardar.Text = "Actualizar";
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

        private void tbDescripcionMarca_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.B) // Si se presiona Alt+Enter(13 o '\r')
            {
                string descripcion = tbDescripcionMarca.Text.TrimStart().TrimEnd().ToUpper();
                WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                    new DAOBusquedaAvanzadaCatalogos(), //Implementación de la busqueda
                    EsquemaBusquedaAvanzada.Marcas, //El catalogo en cuestion, basta con buscar su catalogo dentro de EsquemaCatalogos
                    descripcion); //La captura inicial que haga el usuario
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarID); //mostrarID es el nombre de la función que va a recibir el ID del elemento que seleccione el usuario
                busquedaAvanzada.ShowDialog();//Mostar la ventana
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
                    ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.marca, EsquemaPermisos.edicion, "Autorización Edición");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizarAccionGuardar);
                    control.verificaAutorizacion();
                }
                else
                {
                    ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.marca, EsquemaPermisos.alta, "Autorización Alta");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizarAccionGuardar);
                    control.verificaAutorizacion();
                }
            }
        }

        private bool validarCampos()
        {
            string alerta = "";
            if (string.IsNullOrWhiteSpace(tbClaveMarca.Text))
            {
                alerta = Errores.NO_VACIO_CAMPO.Replace(":campo", "Clave Marca") + "\n";
                proveedorErrores.SetError(tbClaveMarca, Errores.NO_VACIO);
            }
            else
            {
                if (!Validador.esAlfanumerico(tbClaveMarca.Text))
                {
                    alerta += Errores.NO_ALFANUMERICO_CAMPO.Replace(":campo", "Clave Marca") + "\n";
                    proveedorErrores.SetError(tbClaveMarca, Errores.NO_ALFANUMERICO);
                }
            }
            if (string.IsNullOrWhiteSpace(tbDescripcionMarca.Text))
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Descripción") + "\n";
                proveedorErrores.SetError(tbDescripcionMarca, Errores.NO_VACIO);
            }
            else
            {
                if (!Validador.esAlfanumericoConEspacio(tbDescripcionMarca.Text))
                {
                    alerta += Errores.NO_ALFANUMERICO_CON_ESPACIO_CAMPO.Replace(":campo", "Descripción") + "\n";
                    proveedorErrores.SetError(tbDescripcionMarca, Errores.NO_ALFANUMERICO_CON_ESPACIO);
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
                bool camposValidos = true;
                string mensaje = "";
                string _claveMarca = tbClaveMarca.Text.TrimStart().TrimEnd().ToUpper();
                string _descripcionMarca = tbDescripcionMarca.Text.TrimStart().TrimEnd().ToUpper();
                bool _activo = chkActivo.Checked;
                // Falta revisar la autorización
                if (String.IsNullOrWhiteSpace(_claveMarca))
                {
                    mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo","Clave") + "\n";
                    proveedorErrores.SetError(tbClaveMarca, Errores.NO_VACIO);
                    camposValidos = false;
                }
                if (String.IsNullOrWhiteSpace(_descripcionMarca))
                {
                    mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Descripcion") + "\n";
                    proveedorErrores.SetError(tbDescripcionMarca, Errores.NO_VACIO);
                    camposValidos = false;
                }
                if (camposValidos)
                {
                    if (editar) // Si no es nuevo, se actualiza la bd
                    {
                        Marca marca = new Marca(_claveMarca, _descripcionMarca, _activo);
                        Result<int> result = iMarca.actualizar(marca, idMarca);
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
                    else // Si es nuevo, se guarda como activo por default
                    {
                        Marca marca = new Marca(_claveMarca, _descripcionMarca);
                        Result<int> result = iMarca.guardar(marca);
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
                else {
                    MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void limpiar() {
            tbClaveMarca.Text = "";
            tbClaveMarca.Enabled = true;
            tbDescripcionMarca.Text = "";
            tbDescripcionMarca.Enabled = true;
            chkActivo.Checked = true;
            btnGuardar.Text = "Guardar";
            chkActivo.Enabled = false;
            editar = false;
            idMarca = 0;
            tbClaveMarca.Focus();
            proveedorErrores.SetError(tbClaveMarca, "");
            proveedorErrores.SetError(tbDescripcionMarca, "");
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            cerrar();
        }

        private void consultarID(string id)
        {
            Result<Marca> result = iMarca.buscarPorId(Convert.ToInt32(id));
            if (result.isSuccess())
            {
                Marca marca = result.getResult();
                idMarca = marca.ID;
                tbClaveMarca.Enabled = false;
                tbClaveMarca.Text = marca.Clave;
                tbDescripcionMarca.Text = marca.Descripcion;
                chkActivo.Checked = marca.Activo;
                chkActivo.Enabled = true;
                editar = true;
                btnGuardar.Text = "Actualizar";
            }
            else
            {
                Error error = result.getError();
                if (error._message != "No se encontraron registros.")
                {
                    MessageBox.Show(Errores.SIN_CONSULTA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        void WFMarcas_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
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

        private void WFMarcas_Load(object sender, EventArgs e)
        {
            chkActivo.Enabled = false;
        }

        private void validaCampo(object sender, EventArgs e) {
            if (sender.GetType() == typeof(TextBox)) {
                TextBox tb = (TextBox)sender;
                if (String.IsNullOrWhiteSpace(tb.Text))
                {
                    proveedorErrores.SetError(tb,Errores.NO_VACIO);
                }
                else
                {
                    proveedorErrores.SetError(tb,"");
                }
            }
        }

        private void tbClaveMarcaLeave(object sender, System.EventArgs e)
        {
            consultarPorClave();
        }

        private void consultarPorClave()
        {
            if (!string.IsNullOrWhiteSpace(tbClaveMarca.Text))
            {
                proveedorErrores.SetError(tbClaveMarca, "");
                Result<Marca> result = iMarca.consultarPorClave(tbClaveMarca.Text.TrimStart().TrimEnd().ToUpper());
                if (result.isSuccess())
                {
                    Marca marca = result.getResult();
                    idMarca = marca.ID;
                    tbClaveMarca.Enabled = false;
                    tbClaveMarca.Text = marca.Clave;
                    tbDescripcionMarca.Text = marca.Descripcion;
                    chkActivo.Checked = marca.Activo;
                    chkActivo.Enabled = true;
                    editar = true;
                    btnGuardar.Text = "Actualizar";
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
            else
            {
                proveedorErrores.SetError(tbClaveMarca, Errores.NO_VACIO);
            }
        }

        private void tbDescripcionMarcaLeave(object sender, System.EventArgs e)
        {
            consultarPorDescripcion();
            //if (tbDescripcionMarca.Text.Length != 0) {
            //     proveedorErrores.SetError(tbDescripcionMarca, "");
            //    Result<Marca> result = iMarca.consultarPorDescripcion(tbDescripcionMarca.Text.TrimStart().TrimEnd().ToUpper());
            //    if (result.isSuccess())
            //    {
            //        Marca marca = result.getResult();
            //        tbClaveMarca.Text = marca.Clave;
            //        tbClaveMarca.Enabled = false;
            //        tbDescripcionMarca.Text = marca.Descripcion;
            //        tbDescripcionMarca.Enabled = false;
            //        chkActivo.Checked = marca.Activo;
            //        editar = true;
            //        btnGuardar.Text = "Actualizar";
            //    }    
            //}
            //else{
            //    proveedorErrores.SetError(tbDescripcionMarca, Errores.NO_VACIO);
            //}
        }

        private void cerrar()
        {
            DialogResult dRes = MessageBox.Show("¿Seguro que desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
