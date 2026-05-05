using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Repositorio.Catalogo;
using Core.Auxiliares;
using WindowsForms.Auxiliares;
using WindowsForms.UsuarioVistas;

namespace WindowsForms.Catalogo
{
    public partial class WFUsuario : WindowsFormMonitoreable
    {
        public IUsuario iUsuario;
        public IPerfilRepositorio iPerfil;
        public ISucursal iSucursal;
        public ICajaRepositorio iCaja;
        public IUsuarioHuella iUsuarioHuella;
        private bool editar;
        private string huella;
        ControlAutorizacionesIU control = null;
        private int idUsuario = 0;

        public WFUsuario(IUsuario iUsuario, IPerfilRepositorio iPerfil, ISucursal iSucursal, ICajaRepositorio iCaja, IUsuarioHuella iUsuarioHuella)
        {
            this.iUsuario = iUsuario;
            this.iPerfil = iPerfil;
            this.iSucursal = iSucursal;
            this.iCaja = iCaja;
            this.iUsuarioHuella = iUsuarioHuella;
            InitializeComponent();
        }

        private void WFUsuario_Load(object sender, EventArgs e)
        {
            llenarCombos();
        }

        private void soloAlfanumerico(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (char.IsSymbol(e.KeyChar) || char.IsPunctuation(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void atajos(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Q) //CERRAR
            {
                cerrar();
            }
            if (e.Control && e.KeyCode == Keys.G) //GUARDAR
            {
                btnGuardar_Click(sender, e);
            }
            if (e.Control && e.KeyCode == Keys.N) //LIMPIAR
            {
                btnLimpiar_Click(sender, e);
            }
            else if (e.KeyCode == Keys.Escape)
            {
                cerrar();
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

        private void validarVacio(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbContrasena.Text))
            {
                errorProvider.SetError(tbContrasena, Errores.NO_VACIO);
            }
            else
            {
                errorProvider.SetError(tbContrasena, "");
            }
        }

        private void validarSeleccion(object sender, EventArgs e)
        {
            ComboBox cb = (ComboBox)sender;
            if (Convert.ToInt32(cb.SelectedValue) == 0)
            {
                errorProvider.SetError(cb, Errores.ELEGIR_OPCION);
            }
            else
            {
                errorProvider.SetError(cb, "");
            }
        }

        private void llenarCombos()
        {
            string mensajeError = "";
            Result<List<Perfil>> resP = iPerfil.consultarCatalogoCompleto();
            if (resP.isSuccess())
            {
                List<Perfil> lstPerfiles = resP.getResult();
                List<Perfil> lstPerfilesAux = new List<Perfil>();
                foreach(Perfil p in lstPerfiles){
                    if(p.idPerfil!=1)
                        lstPerfilesAux.Add(p);
                }
                lstPerfilesAux.Insert(0, new Perfil(0, "-- Seleccione --"));
                cmbPerfil.DataSource = lstPerfilesAux;
                cmbPerfil.ValueMember = "idPerfil";
                cmbPerfil.DisplayMember = "nombre";
                this.cmbPerfil.SelectedIndexChanged += cmb_SelectedIndexChanged;
            }
            else
            {
                Error error = resP.getError();
                if (error._message != Errores.SIN_RESULTADOS)
                {
                    //MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo","Perfiles"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    mensajeError = Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Perfiles") + "\n";
                }
            }

            Result<List<Sucursal>> resS = iSucursal.consultarCatalogoCompleto();
            if (resS.isSuccess())
            {
                List<Sucursal> lstSucursales = resS.getResult();
                lstSucursales.Insert(0, new Sucursal(0, "-- Seleccione --"));
                cmbSucursal.DataSource = lstSucursales;
                cmbSucursal.ValueMember = "IdSucursal";
                cmbSucursal.DisplayMember = "Nombre";
                cmbSucursal.SelectedValue = Sesion.usuario.idSucursal;
                //this.cmbSucursal.SelectedIndexChanged += cmb_SelectedIndexChanged;
            }
            else
            {
                Error error = resS.getError();
                if (error._message != Errores.SIN_RESULTADOS)
                {
                    //MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Sucursales"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    mensajeError += Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Sucursales") + "\n";
                }
            }

            Result<List<Caja>> resC = iCaja.consultarCatalogoCompleto();
            if (resC.isSuccess())
            {
                List<Caja> lstCajas = resC.getResult();
                lstCajas.Insert(0, new Caja(0, "-- Seleccione --"));
                cmbCaja.DataSource = lstCajas;
                cmbCaja.ValueMember = "idCaja";
                cmbCaja.DisplayMember = "nombre";
                this.cmbCaja.SelectedIndexChanged += cmb_SelectedIndexChanged;
            }
            else
            {
                Error error = resC.getError();
                if (error._message != Errores.SIN_RESULTADOS)
                {
                    //MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Cajas"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    mensajeError += Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Cajas") + "\n";
                }
            }
            if (!mensajeError.Equals(""))
            {
                MessageBox.Show(mensajeError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void consultarPorClave(object sender, EventArgs e)
        {
            string clave = tbClave.Text.TrimStart().TrimEnd().ToUpper();
            if (!string.IsNullOrWhiteSpace(clave))
            {
                Result<Usuario> result = iUsuario.consultarPorClave(clave);
                if (result.isSuccess())
                {
                    Usuario usuario = result.getResult();
                    pintarUsuario(usuario);
                }
                else
                {
                    Error error = result.getError();
                    if (error._message != Errores.SIN_RESULTADOS)
                    {
                        MessageBox.Show(Errores.SIN_CONSULTA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                errorProvider.SetError(tbClave, "");
            }
            else
            {
                errorProvider.SetError(tbClave, Errores.NO_VACIO);
            }
        }

        private void consultarPorNombre(object sender, EventArgs e)
        {
            string nombre = tbNombre.Text.TrimStart().TrimEnd().ToUpper();
            if (!string.IsNullOrWhiteSpace(nombre))
            {
                Result<Usuario> result = iUsuario.consultarPorNombre(nombre);
                if (result.isSuccess())
                {
                    Usuario usuario = result.getResult();
                    pintarUsuario(usuario);
                }
                else
                {
                    Error error = result.getError();
                    if (error._message != Errores.SIN_RESULTADOS)
                    {
                        MessageBox.Show(Errores.SIN_CONSULTA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                errorProvider.SetError(tbNombre, "");
            }
            else
            {
                errorProvider.SetError(tbNombre, Errores.NO_VACIO);
            }
        }

        void tbNombre_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                string nombre = tbNombre.Text.TrimStart().TrimEnd().ToUpper();
                Result<Usuario> result = iUsuario.consultarPorNombre(nombre);
                if (result.isSuccess())
                {
                    Usuario usuario = result.getResult();
                    pintarUsuario(usuario);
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
            if (char.IsSymbol(e.KeyChar) || char.IsPunctuation(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        void tbNombre_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.B)
            {
                string nombre = tbNombre.Text.TrimStart().TrimEnd().ToUpper();
                WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                    new DAOBusquedaAvanzadaCatalogos(), //Implementación de la busqueda
                    EsquemaBusquedaAvanzada.Usuarios, //El catalogo en cuestion, basta con buscar su catalogo dentro de EsquemaCatalogos
                    nombre); //La captura inicial que haga el usuario
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID); //mostrarID es el nombre de la función que va a recibir el ID del elemento que seleccione el usuario
                busquedaAvanzada.ShowDialog();//Mostar la ventana
            }
        }

        void tbClave_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                string clave = tbClave.Text.TrimStart().TrimEnd().ToUpper();
                Result<Usuario> result = iUsuario.consultarPorClave(clave);
                if (result.isSuccess())
                {
                    Usuario usuario = result.getResult();
                    pintarUsuario(usuario);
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
            if (char.IsSymbol(e.KeyChar) || char.IsPunctuation(e.KeyChar) || e.KeyChar == 32)
            {
                e.Handled = true;
            }
        }

        private void limpiarErrores()
        {
            errorProvider.SetError(tbNombre, "");
            errorProvider.SetError(tbClave, "");
            errorProvider.SetError(tbContrasena, "");
            errorProvider.SetError(tbConfirmarContrasena, "");
            errorProvider.SetError(cmbPerfil, "");
            errorProvider.SetError(cmbSucursal, "");
            errorProvider.SetError(cmbCaja, "");
        }

        void tbClave_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.B)
            {
                string clave = tbClave.Text.TrimStart().TrimEnd().ToUpper();
                WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                    new DAOBusquedaAvanzadaCatalogos(), //Implementación de la busqueda
                    EsquemaBusquedaAvanzada.Usuarios, //El catalogo en cuestion, basta con buscar su catalogo dentro de EsquemaCatalogos
                    clave); //La captura inicial que haga el usuario
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID); //mostrarID es el nombre de la función que va a recibir el ID del elemento que seleccione el usuario
                busquedaAvanzada.ShowDialog();//Mostar la ventana
            }
        }

        private void consultarPorID(string ID)
        {
            Result<Usuario> result = iUsuario.consultarPorId(Convert.ToInt32(ID));
            if (result.isSuccess())
            {
                Usuario usuario = result.getResult();
                pintarUsuario(usuario);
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

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string alerta = "";

            if (string.IsNullOrWhiteSpace(tbNomCajero.Text))//Nombre de la persona
            {
                alerta = Errores.NO_VACIO_CAMPO.Replace(":campo", "Nombre del cajero") + "\n";
                errorProvider.SetError(tbNomCajero, Errores.NO_VACIO);
            }
            if (string.IsNullOrWhiteSpace(tbNombre.Text))//Nombre operativo
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Nombre") + "\n";
                errorProvider.SetError(tbNombre, Errores.NO_VACIO);
            }
            if (string.IsNullOrWhiteSpace(tbClave.Text))
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Clave") + "\n";
                errorProvider.SetError(tbClave, Errores.NO_VACIO);
            }
            if (string.IsNullOrWhiteSpace(tbContrasena.Text))
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Contraseña") + "\n";
                errorProvider.SetError(tbContrasena, Errores.NO_VACIO);
            }
            else if (!tbContrasena.Text.Equals(tbConfirmarContrasena.Text))
            {
                alerta += Errores.NO_VALIDA_CONTRASENA + "\n";
                errorProvider.SetError(tbConfirmarContrasena, Errores.NO_VALIDA_CONTRASENA);
            }

            //Es complicado meter esto porque cuando se intenta desactivar un usuario con una contraseña que no cumplía entonce da error, por lo que tendría actualizar la contra con una que cumpla y volver a dar de baja.
            //Tal vez funcione sí cuando esté actualizando los datos del usuario y detecte que se va a desactivar y sea vendedor o cualquiera de las dos no lo tome en cuenta. 
            //Además tendría que poner el filtro en las otras don ventanas donde es posible modificar la contraseña
            //if (tbContrasena.TextLength < 8)
            //{
            //    alerta += Errores.CONTRA_NO_VALIDA + "\n";
            //    errorProvider.SetError(tbContrasena, Errores.CONTRA_NO_VALIDA);
            //}    
            if (Convert.ToInt32(cmbPerfil.SelectedValue) == 0)
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Perfil") + "\n";
                errorProvider.SetError(cmbPerfil, Errores.ELEGIR_OPCION);
            }
            if (Convert.ToInt32(cmbSucursal.SelectedValue) == 0)
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Sucursal") + "\n";
                errorProvider.SetError(cmbSucursal, Errores.ELEGIR_OPCION);
            }
            if (Convert.ToInt32(cmbCaja.SelectedValue) == 0)
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Caja") + "\n";
                errorProvider.SetError(cmbCaja, Errores.ELEGIR_OPCION);
            }
            if (string.IsNullOrWhiteSpace(alerta))
            {
                if (editar)
                {
                    control = new ControlAutorizacionesIU(EsquemaModulos.usuario, EsquemaPermisos.edicion, "Autorización para editar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                }
                else
                {
                    control = new ControlAutorizacionesIU(EsquemaModulos.usuario, EsquemaPermisos.alta, "Autorización para guardar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                }
                control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(guardar);
                control.verificaAutorizacion();
            }
            else
            {
                MessageBox.Show(alerta, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guardar(bool tienePermiso)
        {
            if (tienePermiso)
            {
                string nombreCajero = tbNomCajero.Text.TrimStart().TrimEnd().ToUpper();
                string nombre = tbNombre.Text.TrimStart().TrimEnd().ToUpper();
                string clave = tbClave.Text.TrimStart().TrimEnd().ToUpper();
                bool activo = chkActivo.Checked;
                string contrasena = tbContrasena.Text.TrimStart().TrimEnd().ToUpper();
                int perfil = (int)cmbPerfil.SelectedValue;
                int sucursal = (int)cmbSucursal.SelectedValue;
                int caja = (int)cmbCaja.SelectedValue;
                if (editar)
                {
                    Usuario usuario = new Usuario(nombreCajero,nombre, clave, contrasena, perfil, sucursal, caja, activo);
                    Result<int> result = iUsuario.actualizar(usuario, huella, control.obtenerIdUsuarioAutorizo(), iUsuarioHuella);
                    if (result.isSuccess())
                    {
                        MessageBox.Show("Actualización exitosa.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        limpiar();
                    }
                    else
                    {
                        Error error = result.getError();
                        if (error._message != Errores.SIN_RESULTADOS)
                        {
                            MessageBox.Show(Errores.SIN_ACTUALIZAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    Usuario usuario = new Usuario(nombreCajero,nombre, clave, contrasena, perfil, sucursal, caja, true);
                    Result<int> result = iUsuario.guardar(usuario, huella, control.obtenerIdUsuarioAutorizo(), iUsuarioHuella);
                    if (result.isSuccess())
                    {
                        MessageBox.Show("Guardado exitoso.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        limpiar();
                    }
                    else
                    {
                        Error error = result.getError();
                        if (error._message != Errores.SIN_RESULTADOS)
                        {
                            MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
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
            tbNomCajero.Text = "";         
            tbNombre.Text = "";
            tbNombre.Enabled = true;
            tbNombre.Focus();
            errorProvider.SetError(tbNombre, "");
            tbClave.Text = "";
            errorProvider.SetError(tbClave, "");
            tbClave.Enabled = true;
            tbContrasena.Text = "";
            tbContrasena.Enabled = true;
            //tbContrasena.PasswordChar = '\0';
            errorProvider.SetError(tbContrasena, "");
            tbConfirmarContrasena.Text = "";
            tbConfirmarContrasena.Enabled = true;
            errorProvider.SetError(tbConfirmarContrasena, "");
            cmbPerfil.SelectedValue = 0;
            errorProvider.SetError(cmbPerfil, "");
            cmbCaja.SelectedValue = 0;
            errorProvider.SetError(cmbCaja, "");
            chkActivo.Checked = true;
            chkActivo.Enabled = false;
            editar = false;
            btnGuardar.Text = "Guardar";
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            cerrar();
        }

        private void pintarUsuario(Usuario usuario){

            tbNomCajero.Text = usuario.nombreCajero;
            tbNombre.Text = usuario.nombre;
            tbNombre.Enabled = false;
            tbClave.Text = usuario.clave;
            tbClave.Enabled = false;
            tbContrasena.Text = usuario.contrasena;
            tbContrasena.PasswordChar = '*';
            tbContrasena.Enabled = false;
            tbConfirmarContrasena.Text = usuario.contrasena;
            tbConfirmarContrasena.Enabled = false;
            cmbPerfil.SelectedValue = usuario.idPerfil;
            cmbSucursal.SelectedValue = usuario.idSucursal;
            cmbCaja.SelectedValue = usuario.idCajaActual;
            chkActivo.Checked = usuario.activo;
            chkActivo.Enabled = true;
            editar = true;
            btnGuardar.Text = "Actualizar";
            limpiarErrores();

            this.idUsuario = usuario.idUsuario;
        }

        private void tb_TextChanged(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                errorProvider.SetError(tb, Errores.NO_VACIO);
            }
            else
            {
                errorProvider.SetError(tb, "");
            }
        }

        private void cmb_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cmb = (ComboBox)sender;
            if (Convert.ToInt32(cmb.SelectedValue) == 0)
            {
                errorProvider.SetError(cmb, Errores.ELEGIR_OPCION);
            }
            else
            {
                errorProvider.SetError(cmb, "");
            }
        }

        private void pbHuella_Click(object sender, EventArgs e)
        {
            WFDetectarHuella detectarHuella = new WFDetectarHuella();
            detectarHuella.huellaInscrita += guardarHuella_huellaInscrita;
            detectarHuella.StartPosition = FormStartPosition.CenterScreen;
            detectarHuella.ShowDialog();
        }

        void guardarHuella_huellaInscrita(string fmd)
        {
            huella = fmd;

            if (editar)
            {
                UsuarioHuella uh = new UsuarioHuella(this.idUsuario, Sesion.usuario.idSucursal, huella, Sesion.usuario.idUsuario, true);
                Result<bool> res = this.iUsuarioHuella.actualizarHuella(uh);
                if (!res.isSuccess())
                    MessageBox.Show(Errores.SIN_ACTUALIZAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
