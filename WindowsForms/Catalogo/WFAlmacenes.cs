using Core.Interfaces.Repositorio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Core.Modelos;
using Repositorio.Catalogo;
using Core.Auxiliares;
using WindowsForms.Auxiliares;

namespace WindowsForms.Catalogo
{
    public partial class WFAlmacenes : WindowsFormMonitoreable
    {
        public bool editar;
        public IAlmacenABC iAlmacen;
        public ISucursal iSucursal;
        public bool errorCargar;
        private int idAlmacen;

        public WFAlmacenes(IAlmacenABC iAlmacen, ISucursal iSucursal)
        {
            this.iSucursal = iSucursal;
            this.iAlmacen = iAlmacen;
            InitializeComponent();
            cargarSucursales();
        }

        private void cargarSucursales()
        {
            Result<Sucursal> result = iSucursal.consultarPorId(Sesion.usuario.idSucursal);
            Sucursal sucursal;
            if (result.isSuccess())
            {
                sucursal = result.getResult();
                tbSucursal.Text = sucursal.Nombre;
                errorCargar = false;
            }
            else
            {
                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Sucursal"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                errorCargar = true;
            }
        }

        private void tb_TextChanged(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (!string.IsNullOrWhiteSpace(tb.Text))
            {
                errorProvider1.SetError(tb, "");
            }
            else
            {
                errorProvider1.SetError(tb, Errores.NO_VACIO);
            }
        }

        void WFAlmacenes_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Q) //CERRAR
            {
                cerrar();
            }
            if (e.Control && e.KeyCode == Keys.G) //GUARDAR
            {
                guardar();
            }
            if (e.Control && e.KeyCode == Keys.N) //LIMPIAR
            {
                btnLimpiar_Click(sender,e);
            }
            else if (e.KeyCode == Keys.Escape)
            {
                cerrar();
            }
        }

        private void guardar()
        {
            if (camposValidos())
            {
                if (editar)
                {
                    ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.almacen, EsquemaPermisos.edicion, "Autorización para editar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizarAccionGuardar);
                    control.verificaAutorizacion();
                }
                else
                {
                    ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.almacen, EsquemaPermisos.alta, "Autorización para guardar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizarAccionGuardar);
                    control.verificaAutorizacion();
                }
            }
        }

        private bool camposValidos()
        {
            String alerta = "";
            if (string.IsNullOrWhiteSpace(tbClaveAlmacen.Text))
            {
                alerta = Errores.NO_VACIO_CAMPO.Replace(":campo", "Clave Almacén") + "\n";
                errorProvider1.SetError(tbClaveAlmacen, Errores.NO_VACIO);
            }
            else
            {
                if (!Validador.esAlfanumerico(tbClaveAlmacen.Text))
                {
                    alerta += Errores.NO_ALFANUMERICO_CAMPO.Replace(":campo", "Clave Almacén") + "\n";
                    errorProvider1.SetError(tbClaveAlmacen, Errores.NO_ALFANUMERICO);
                }
            }
            if (string.IsNullOrWhiteSpace(tbDescripcionAlmacen.Text))
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Descripción") + "\n";
                errorProvider1.SetError(tbDescripcionAlmacen, Errores.NO_VACIO);
            }
            else
            {
                if (!Validador.esAlfanumericoConEspacio(tbDescripcionAlmacen.Text))
                {
                    alerta += Errores.NO_ALFANUMERICO_CON_ESPACIO_CAMPO.Replace(":campo", "Descripción") + "\n";
                    errorProvider1.SetError(tbDescripcionAlmacen, Errores.NO_ALFANUMERICO_CON_ESPACIO);
                }
            }
            if (cmbEsMayoreo.SelectedIndex == 0)
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Unidad por Default") + "\n";
                errorProvider1.SetError(cmbEsMayoreo, Errores.ELEGIR_OPCION);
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

        private void realizarAccionGuardar(bool tienePermiso)
        {
            if (tienePermiso)
            {
                String _claveAlmacen = tbClaveAlmacen.Text.TrimStart().TrimEnd().ToUpper();
                String _descripcionAlmacen = tbDescripcionAlmacen.Text.TrimStart().TrimEnd().ToUpper();
                bool _activo = chkActivo.Checked;
                bool _esMayoreo;
                if(cmbEsMayoreo.SelectedIndex == 2)
                    _esMayoreo = true;
                else
                    _esMayoreo = false;
                int _idSucursal = Sesion.usuario.idSucursal;
                if (editar)
                {
                    Almacen almacen = new Almacen(_idSucursal, _claveAlmacen, _descripcionAlmacen, _esMayoreo, _activo);
                    Result<int> result = iAlmacen.actualizar(almacen, idAlmacen);
                    if (result.isSuccess())
                    {
                        if (result.getResult() == 0)
                        {
                            MessageBox.Show(Errores.ALMACEN_SUPER_EXISTENTE, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else if (result.getResult() == -1)
                        {
                            MessageBox.Show(Errores.CLAVE_NOMBRE_EXISTENTE, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            limpiar();
                            MessageBox.Show("Actualizado exitoso.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        }
                    }
                    else
                    {
                        MessageBox.Show(Errores.SIN_ACTUALIZAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    Almacen almacen = new Almacen(_idSucursal, _claveAlmacen, _descripcionAlmacen, _esMayoreo, _activo);
                    Result<int> result = iAlmacen.guardar(almacen);
                    if (result.isSuccess())
                    {
                        if (result.getResult() == 0)
                        {
                            MessageBox.Show(Errores.ALMACEN_SUPER_EXISTENTE, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else if (result.getResult() == -1)
                        {
                            MessageBox.Show(Errores.CLAVE_NOMBRE_EXISTENTE, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            limpiar();
                            MessageBox.Show("Guardado exitoso.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        }
                    }
                    else
                    {
                        MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void limpiar()
        {
            tbClaveAlmacen.Enabled = true;
            tbClaveAlmacen.Text = "";
            tbDescripcionAlmacen.Enabled = true;
            tbDescripcionAlmacen.Text = "";
            chkActivo.Checked = true;
            chkActivo.Enabled = false;
            cmbEsMayoreo.SelectedIndex = 0;
            editar = false;
            btnGuardar.Text = "Guardar";
            tbClaveAlmacen.Focus();

            errorProvider1.SetError(tbClaveAlmacen, "");
            errorProvider1.SetError(tbDescripcionAlmacen, "");
            errorProvider1.SetError(cmbEsMayoreo, "");
        }

        private void cerrar()
        {
            DialogResult dRes = MessageBox.Show("¿Seguro que desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            cerrar();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            DialogResult dRes = MessageBox.Show("¿Seguro que desea limpiar?", "Limpiar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes)
            {
                limpiar();
            }
        }

        private void tbClaveAlmacen_Press(object sender, System.Windows.Forms.KeyPressEventArgs e)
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
            string clave = tbClaveAlmacen.Text.TrimStart().TrimEnd().ToUpper();
            if (!string.IsNullOrWhiteSpace(clave))
            {
                errorProvider1.SetError(tbClaveAlmacen, "");
                Result<Almacen> result = iAlmacen.consultarPorClave(clave);
                if (result.isSuccess())
                {
                    Almacen almacen = result.getResult();
                    llenarDatosAlmacen(almacen);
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
            else
            {
                errorProvider1.SetError(tbClaveAlmacen, Errores.NO_VACIO);
            }
        }

        private void llenarDatosAlmacen(Almacen almacen)
        {
            idAlmacen = almacen.IdAlmacen;
            tbClaveAlmacen.Enabled = false;
            tbClaveAlmacen.Text = almacen.Clave;
            tbDescripcionAlmacen.Text = almacen.Nombre;
            chkActivo.Checked = almacen.Activo;
            if (almacen.EsMayoreo)
                cmbEsMayoreo.SelectedIndex = 2;
            else
                cmbEsMayoreo.SelectedIndex = 1;
            editar = true;
            chkActivo.Enabled = true;
            errorProvider1.SetError(tbDescripcionAlmacen, "");
            btnGuardar.Text = "Actualizar";
        }

        private void tbDescripcionAlmacen_Press(object sender, System.Windows.Forms.KeyPressEventArgs e)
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
            string descripcion = tbDescripcionAlmacen.Text.TrimStart().TrimEnd().ToUpper();
            if (!string.IsNullOrWhiteSpace(descripcion))
            {
                errorProvider1.SetError(tbDescripcionAlmacen, "");
                Result<Almacen> result = iAlmacen.consultarPorDescripcion(descripcion);
                if (result.isSuccess())
                {
                    Almacen almacen = result.getResult();
                    llenarDatosAlmacen(almacen);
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
            else
            {
                errorProvider1.SetError(tbDescripcionAlmacen, Errores.NO_VACIO);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            guardar();
        }

        private void Almacenes_Load(object sender, EventArgs e)
        {
            cmbEsMayoreo.Items.Add("-- Seleccione --");
            cmbEsMayoreo.Items.Add("Unidad Venta");
            cmbEsMayoreo.Items.Add("Unidad Compra");
            
            
            cmbEsMayoreo.SelectedIndex = 0;
            cmbEsMayoreo.SelectedIndexChanged += cmbEsMayoreo_SelectedIndexChanged;
        }

        void cmbEsMayoreo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbEsMayoreo.SelectedIndex == 0)
            {
                errorProvider1.SetError(cmbEsMayoreo, Errores.ELEGIR_OPCION);
            }
            else
            {
                errorProvider1.SetError(cmbEsMayoreo, "");
            }
        }

        void tbClaveAlmacen_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.B)
            {
                string descripcion = tbClaveAlmacen.Text.TrimStart().TrimEnd().ToUpper();
                WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                    new DAOBusquedaAvanzadaCatalogos(), //Implementación de la busqueda
                    EsquemaBusquedaAvanzada.Almacenes, //El catalogo en cuestion, basta con buscar su catalogo dentro de EsquemaCatalogos
                    descripcion); //La captura inicial que haga el usuario
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID); //mostrarID es el nombre de la función que va a recibir el ID del elemento que seleccione el usuario
                busquedaAvanzada.ShowDialog();//Mostar la ventana
            }
        }

        void tbDescripcionAlmacen_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.B)
            {
               string descripcion = tbDescripcionAlmacen.Text.TrimStart().TrimEnd().ToUpper();
                WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                    new DAOBusquedaAvanzadaCatalogos(), //Implementación de la busqueda
                    EsquemaBusquedaAvanzada.Almacenes, //El catalogo en cuestion, basta con buscar su catalogo dentro de EsquemaCatalogos
                    descripcion); //La captura inicial que haga el usuario
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID); //mostrarID es el nombre de la función que va a recibir el ID del elemento que seleccione el usuario
                busquedaAvanzada.ShowDialog();//Mostar la ventana
            }
        }

        private void consultarPorID(string ID)
        {
            Result<Almacen> result = iAlmacen.consultarPorId(Convert.ToInt32(ID));
            if (result.isSuccess())
            {
                errorProvider1.SetError(tbClaveAlmacen, "");
                errorProvider1.SetError(tbDescripcionAlmacen, "");
                errorProvider1.SetError(cmbEsMayoreo, "");
                Almacen almacen = result.getResult();
                llenarDatosAlmacen(almacen);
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

        void tbDescripcionAlmacen_Leave(object sender, System.EventArgs e)
        {
            consultarPorDescripcion();
        }

        void tbClaveAlmacen_Leave(object sender, System.EventArgs e)
        {
            consultarPorClave();
        }

        void cmbEsMayoreo_Leave(object sender, System.EventArgs e)
        {
            if (cmbEsMayoreo.SelectedIndex == 0)
            {
                errorProvider1.SetError(cmbEsMayoreo, Errores.NO_VACIO);
            }
            else
            {
                errorProvider1.SetError(cmbEsMayoreo, "");
            }
        }
    }
}
