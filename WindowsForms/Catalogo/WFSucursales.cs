using Core.Auxiliares;
using Core.Interfaces.Configuraciones;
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
using System.Text.RegularExpressions;
using System.Windows.Forms;
using WindowsForms.Auxiliares;

namespace WindowsForms.Catalogo
{
    public partial class WFSucursales : WindowsFormMonitoreable
    {
        public bool editar;
        public ISucursal iSucursal;
        public ICatalogosEstaticos iCatalogosEstaticos;
        public bool errorCargar;
        IVariablesConfiguracion iVariables;

        public WFSucursales(ISucursal iSucursal, ICatalogosEstaticos iCatalogosEstaticos, IVariablesConfiguracion iVariables)
        {
            this.iSucursal = iSucursal;
            this.iCatalogosEstaticos = iCatalogosEstaticos;
            this.iVariables = iVariables;
            InitializeComponent();
            cargarZonas();
        }

        private void cargarZonas()
        {
            Result<List<Zona>> result = iCatalogosEstaticos.consultarCatalogoZona();
            if (result.isSuccess())
            {
                List<Zona> lstZonas = result.getResult();
                if (lstZonas.Count > 0)
                {
                    lstZonas.Insert(0, new Zona(0, "-- Seleccione --"));
                    cmbZona.DataSource = lstZonas;
                    cmbZona.ValueMember = "IdZona";
                    cmbZona.DisplayMember = "Nombre";
                    cmbZona.SelectedValue = 0;
                    cmbZona.SelectedIndexChanged += cmbZona_SelectedIndexChanged;
                }
                errorCargar = false;
            }
            else
            {
                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Zonas"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                errorCargar = true;
            }
        }

        private void noEspacio(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 32)
            {
                e.Handled = true;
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

        private void controlLeave(object sender, EventArgs e)
        {
            if (sender.GetType() == typeof(TextBox))
            {
                TextBox tb = (TextBox)sender;
                    if (tb.Name.Equals("tbAfiliacionBancomer"))
                {
                    if (string.IsNullOrWhiteSpace(tb.Text))
                    {
                        errorProvider1.SetError(tb, "");
                    }
                    else {
                        if (Validador.esNumerico(tb.Text))
                        {
                            errorProvider1.SetError(tb, "");
                        }
                        else
                        {
                            errorProvider1.SetError(tb, Errores.NO_NUMERICO);
                        }
                    }
                }
                else {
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
            if (sender.GetType() == typeof(ComboBox))
            {
                ComboBox cmb = (ComboBox)sender;
                if (Convert.ToInt32(cmb.SelectedValue) == 0)
                {
                    errorProvider1.SetError(cmb, Errores.ELEGIR_OPCION);
                }
                else
                {
                    errorProvider1.SetError(cmb, "");
                }
            }
            verificarCampos();
        }

        void WFSucursales_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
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
            if (validaCampos())
            {
                if (editar)
                {
                    ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.sucursal, EsquemaPermisos.edicion, "Autorización para editar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizarAccionGuardar);
                    control.verificaAutorizacion();
                }
                else
                {
                    ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.sucursal, EsquemaPermisos.alta, "Autorización para guardar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizarAccionGuardar);
                    control.verificaAutorizacion();
                }
            }
        }

        private bool validaCampos()
        {
            String alerta = "";
            if (string.IsNullOrWhiteSpace(tbClaveSucursal.Text))
            {
                alerta = Errores.NO_VACIO_CAMPO.Replace(":campo", "Clave Sucursal") + "\n";
                errorProvider1.SetError(tbClaveSucursal, Errores.NO_VACIO);
            }
            else
            {
                if (!Validador.esAlfanumerico(tbClaveSucursal.Text))
                {
                    alerta += Errores.NO_ALFANUMERICO_CAMPO.Replace(":campo", "Clave Sucursal") + "\n";
                    errorProvider1.SetError(tbClaveSucursal, Errores.NO_ALFANUMERICO);
                }
            }
            if (string.IsNullOrWhiteSpace(tbDescripcionSucursal.Text))
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Descripción") + "\n";
                errorProvider1.SetError(tbDescripcionSucursal, Errores.NO_VACIO);
            }
            else
            {
                if (!Validador.esAlfanumericoConEspacio(tbDescripcionSucursal.Text))
                {
                    alerta += Errores.NO_ALFANUMERICO_CON_ESPACIO_CAMPO.Replace(":campo", "Descripción") + "\n";
                    errorProvider1.SetError(tbDescripcionSucursal, Errores.NO_ALFANUMERICO_CON_ESPACIO);
                }
            }
            if (Convert.ToInt32(cmbZona.SelectedValue) == 0)
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Zona") + "\n";
                errorProvider1.SetError(cmbZona, Errores.ELEGIR_OPCION);
            }
            if (string.IsNullOrWhiteSpace(tbDirIp.Text))
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Dirección IP") + "\n";
                errorProvider1.SetError(tbDirIp, Errores.NO_VACIO);
            }
            else
            {
                Regex Val = new Regex(@"^((25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)$");
                if (Val.IsMatch(tbDirIp.Text))
                {
                    errorProvider1.SetError(tbDirIp, "");
                }
                else
                {
                    alerta += "La Dirección IP está mal formada\n";
                    errorProvider1.SetError(tbDirIp, Errores.IP_NO_VALIDA);
                }
            }
            if (string.IsNullOrWhiteSpace(tbNombreBD.Text))
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Nombre BD") + "\n";
                errorProvider1.SetError(tbNombreBD, Errores.NO_VACIO);
            }
            if (string.IsNullOrWhiteSpace(tbUsuBD.Text))
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Usuario BD") + "\n";
                errorProvider1.SetError(tbUsuBD, Errores.NO_VACIO);
            }
            if (string.IsNullOrWhiteSpace(tbContraBD.Text))
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Contraseña") + "\n";
                errorProvider1.SetError(tbContraBD, Errores.NO_VACIO);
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
                String _claveSucursal = tbClaveSucursal.Text.TrimStart().TrimEnd().ToUpper();
                String _descripcionSucursal = tbDescripcionSucursal.Text.TrimStart().TrimEnd().ToUpper();
                bool _activo = chkActivo.Checked;
                String _nombreBD = tbNombreBD.Text.TrimStart().TrimEnd().ToUpper();
                String _usuarioBD = tbUsuBD.Text.TrimStart().TrimEnd().ToUpper();
                String _contraBD = tbContraBD.Text.TrimStart().TrimEnd().ToUpper();
                String _dirIP = tbDirIp.Text.TrimStart().TrimEnd().ToUpper();
                String _afiliacionBancomer = tbAfiliacionBancomer.Text.TrimStart().TrimEnd();
                int _idZona = (int)cmbZona.SelectedValue;
                if (!editar)
                {
                    Sucursal sucursal = new Sucursal(_claveSucursal, _descripcionSucursal, _idZona, _dirIP, _nombreBD, _usuarioBD, _contraBD, _afiliacionBancomer);
                    Result<int> result = iSucursal.guardar(sucursal);
                    if (result.isSuccess())
                    {
                        crearConfiguracion(result.getResult());
                        MessageBox.Show("Guardado exitoso.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        limpiar();
                    }
                    else
                    {
                        MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    Sucursal sucursal = new Sucursal(_claveSucursal, _descripcionSucursal, _idZona, _dirIP, _nombreBD, _usuarioBD, _contraBD, _activo, _afiliacionBancomer);
                    Result<int> result = iSucursal.actualizar(sucursal);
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
            }
        }

        private void limpiar()
        {            
            tbClaveSucursal.Text = "";
            tbDescripcionSucursal.Text = "";
            tbDirIp.Text = "";
            tbNombreBD.Text = "";
            tbUsuBD.Text = "";
            tbContraBD.Text = "";
            cmbZona.SelectedValue = 0;
            editar = false;
            tbAfiliacionBancomer.Text = "";
            btnGuardar.Text = "Guardar";

            //Quitar los astericos(*) al escribir
            tbDirIp.PasswordChar = '\0';
            tbNombreBD.PasswordChar = '\0';
            tbUsuBD.PasswordChar = '\0';
            tbContraBD.PasswordChar = '\0';

            chkActivo.Checked = true;
            chkActivo.Enabled = false;
            tbClaveSucursal.Enabled = true;
            tbDescripcionSucursal.Enabled = true;
            tbDirIp.Enabled = true;
            tbNombreBD.Enabled = true;
            tbUsuBD.Enabled = true;
            tbContraBD.Enabled = true;
            cmbZona.Enabled = true;
            tbAfiliacionBancomer.Enabled = true;

            tbClaveSucursal.Focus();

            limpiarErrores();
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

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            guardar();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            DialogResult dRes = MessageBox.Show("¿Seguro que desea limpiar?", "Limpiar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes)
            {
                limpiar();
            }
        }

        private void tbClaveSucursal_Press(object sender, System.Windows.Forms.KeyPressEventArgs e)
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
            string clave = tbClaveSucursal.Text.TrimStart().TrimEnd().ToUpper();
            if (!string.IsNullOrWhiteSpace(clave))
            {
                errorProvider1.SetError(tbClaveSucursal, "");
                Result<Sucursal> result = iSucursal.consultarPorClave(clave);
                if (result.isSuccess())
                {
                    Sucursal sucursal = result.getResult();
                    tbClaveSucursal.Text = sucursal.ClaveSucursal;
                    tbClaveSucursal.Enabled = false;
                    tbDescripcionSucursal.Text = sucursal.Nombre;
                    tbDirIp.Text = sucursal.DireccionIp;
                    tbDirIp.PasswordChar = '*';
                    tbNombreBD.Text = sucursal.NombreBD;
                    tbNombreBD.PasswordChar = '*';
                    tbUsuBD.Text = sucursal.UsuarioBD;
                    tbUsuBD.PasswordChar = '*';
                    tbContraBD.Text = sucursal.Password;
                    tbContraBD.PasswordChar = '*';
                    cmbZona.SelectedValue = sucursal.IdZona;
                    chkActivo.Checked = sucursal.Activo;
                    tbAfiliacionBancomer.Text = sucursal.AfiliacionBancomer;
                    editar = true;
                    btnGuardar.Text = "Actualizar";
                    limpiarErrores();
                    chkActivo.Enabled = true;
                }
                else
                {
                    Error error = result.getError();
                    if (error._message != Errores.SIN_RESULTADOS)
                    {
                        MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                verificarCampos();
            }
            else
            {
                errorProvider1.SetError(tbClaveSucursal, Errores.NO_VACIO);
            }
        }

        private void verificarCampos()
        {
            string claveSuc = tbClaveSucursal.Text;
            string nombreSuc = tbDescripcionSucursal.Text;
            int valueZona = (int)cmbZona.SelectedValue;
            string dirIP = tbDirIp.Text;
            string nombreBD = tbNombreBD.Text;
            string usuarioBD = tbUsuBD.Text;
            string contraBD = tbContraBD.Text;
            if (!string.IsNullOrWhiteSpace(claveSuc) && !string.IsNullOrWhiteSpace(nombreSuc) && valueZona != 0
                && !string.IsNullOrWhiteSpace(dirIP) && !string.IsNullOrWhiteSpace(nombreBD) && !string.IsNullOrWhiteSpace(usuarioBD)
                && !string.IsNullOrWhiteSpace(contraBD))
            {
                Regex Val = new Regex(@"^((25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)$");
                if (Val.IsMatch(tbDirIp.Text))
                {
                    errorProvider1.SetError(tbDirIp, "");
                }
                else
                {
                    errorProvider1.SetError(tbDirIp, Errores.IP_NO_VALIDA);
                }
            }
        }

        private void limpiarErrores()
        {
            errorProvider1.SetError(tbClaveSucursal, "");
            errorProvider1.SetError(tbDescripcionSucursal, "");
            errorProvider1.SetError(cmbZona, "");
            errorProvider1.SetError(tbDirIp, "");
            errorProvider1.SetError(tbNombreBD, "");
            errorProvider1.SetError(tbUsuBD, "");
            errorProvider1.SetError(tbContraBD, "");
            errorProvider1.SetError(tbAfiliacionBancomer, "");
        }

        private void tbDescripcionSucursal_Press(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r') // Si presionan enter
            {
                consultarPorNombreSucursal();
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

        private void consultarPorNombreSucursal()
        {
            string nomSuc = tbDescripcionSucursal.Text.TrimStart().TrimEnd().ToUpper();
            if (!string.IsNullOrWhiteSpace(nomSuc))
            {
                errorProvider1.SetError(tbDescripcionSucursal, "");
                Result<Sucursal> result = iSucursal.consultarPorDescripcion(nomSuc);
                if (result.isSuccess())
                {
                    Sucursal sucursal = result.getResult();
                    tbClaveSucursal.Text = sucursal.ClaveSucursal;
                    tbClaveSucursal.Enabled = false;
                    tbDescripcionSucursal.Text = sucursal.Nombre;
                    tbDirIp.Text = sucursal.DireccionIp;
                    tbDirIp.PasswordChar = '*';
                    tbNombreBD.Text = sucursal.NombreBD;
                    tbNombreBD.PasswordChar = '*';
                    tbUsuBD.Text = sucursal.UsuarioBD;
                    tbUsuBD.PasswordChar = '*';
                    tbContraBD.Text = sucursal.Password;
                    tbContraBD.PasswordChar = '*';
                    cmbZona.SelectedValue = sucursal.IdZona;
                    chkActivo.Checked = sucursal.Activo;
                    tbAfiliacionBancomer.Text = sucursal.AfiliacionBancomer;
                    editar = true;
                    btnGuardar.Text = "Actualizar";
                    chkActivo.Enabled = true;
                    limpiarErrores();
                }
                else
                {
                    Error error = result.getError();
                    if (error._message != Errores.SIN_RESULTADOS)
                    {
                        MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                verificarCampos();
            }
            else
            {
                errorProvider1.SetError(tbDescripcionSucursal, Errores.NO_VACIO);
            }
        }

        private void tbDescripcionSucursal_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.B)
            {
                string descripcion = tbDescripcionSucursal.Text.TrimStart().TrimEnd().ToUpper();
                WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                    new DAOBusquedaAvanzadaCatalogos(), //Implementación de la busqueda
                    EsquemaBusquedaAvanzada.Sucursales, //El catalogo en cuestion, basta con buscar su catalogo dentro de EsquemaCatalogos
                    descripcion); //La captura inicial que haga el usuario
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID); //mostrarID es el nombre de la función que va a recibir el ID del elemento que seleccione el usuario
                busquedaAvanzada.ShowDialog();//Mostar la ventana
            }
        }

        private void tbClaveSucursal_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.B)
            {
                string descripcion = tbClaveSucursal.Text.TrimStart().TrimEnd().ToUpper();
                WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                    new DAOBusquedaAvanzadaCatalogos(), //Implementación de la busqueda
                    EsquemaBusquedaAvanzada.Sucursales, //El catalogo en cuestion, basta con buscar su catalogo dentro de EsquemaCatalogos
                    descripcion); //La captura inicial que haga el usuario
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID); //mostrarID es el nombre de la función que va a recibir el ID del elemento que seleccione el usuario
                busquedaAvanzada.ShowDialog();//Mostar la ventana
            }
        }

        private void consultarPorID(string ID)
        {
            Result<Sucursal> result = iSucursal.consultarPorId(Convert.ToInt32(ID));
            if (result.isSuccess())
            {
                Sucursal sucursal = result.getResult();
                tbClaveSucursal.Text = sucursal.ClaveSucursal;
                tbClaveSucursal.Enabled = false;
                tbDescripcionSucursal.Text = sucursal.Nombre;
                tbDirIp.Text = sucursal.DireccionIp;
                tbDirIp.PasswordChar = '*';
                tbNombreBD.Text = sucursal.NombreBD;
                tbNombreBD.PasswordChar = '*';
                tbUsuBD.Text = sucursal.UsuarioBD;
                tbUsuBD.PasswordChar = '*';
                tbContraBD.Text = sucursal.Password;
                tbContraBD.PasswordChar = '*';
                cmbZona.SelectedValue = sucursal.IdZona;
                chkActivo.Checked = sucursal.Activo;
                editar = true;
                btnGuardar.Text = "Actualizar";
                chkActivo.Enabled = true;
                limpiarErrores();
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

        void cmbZona_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbZona.SelectedValue) == 0)
            {
                errorProvider1.SetError(cmbZona, Errores.ELEGIR_OPCION);
            }
            else
            {
                errorProvider1.SetError(cmbZona, "");
            }
        }

        void tbDescripcionSucursal_Leave(object sender, System.EventArgs e)
        {
            consultarPorNombreSucursal();
        }

        void tbClaveSucursal_Leave(object sender, System.EventArgs e)
        {
            consultarPorClave();
        }

        void tbDirIp_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (Char.IsDigit(e.KeyChar) || e.KeyChar == 46 || Char.IsControl(e.KeyChar))
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        void tbDirIp_Leave(object sender, System.EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(tbDirIp.Text))
            {
                errorProvider1.SetError(tbDirIp, "");
                Regex Val = new Regex(@"^((25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)$");
                if (Val.IsMatch(tbDirIp.Text))
                {
                    errorProvider1.SetError(tbDirIp, "");
                }
                else
                {
                    errorProvider1.SetError(tbDirIp, Errores.IP_NO_VALIDA);
                }
            }
            else
            {
                errorProvider1.SetError(tbDirIp, Errores.NO_VACIO);
            }
        }
        /// <summary>
        /// Crear las variables de configuracion correspondientes a la sucursal
        /// </summary>
        /// <param name="idSucursal"></param>
        private void crearConfiguracion(int idSucursal)
        {
            Result<int> res = iVariables.crearVariablesConfiguracionGlobales(idSucursal);
            if (!res.isSuccess())
            {
                MessageBox.Show(Errores.VARIABLES_CONFIGURACION, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tbAfiliacionBancomer_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            int position = tb.SelectionStart;
            String texto = tb.Text;
            texto = texto.Insert(position, "" + e.KeyChar);
            bool valido = false;
            switch (tb.Name)
            {
                case "tbAfiliacionBancomer":
                    valido = (Validador.esEnteroPositivo(texto) || Char.IsControl(e.KeyChar));
                    break;

            }

            if (valido){
                e.Handled = false;
            }
            else {
                e.Handled = true;
            }
        }
    }
}