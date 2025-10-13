using Core.Auxiliares;
using Core.Interfaces.Configuraciones;
using Core.Interfaces.EnlaceBanco;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Repositorio.Catalogo;
using Repositorio.EnlaceBanco;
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
    public partial class WFDatosSantander : Form
    {
        public bool editar;
        public ISucursal iSucursal;
        public ICatalogosEstaticos iCatalogosEstaticos;
        public bool errorCargar;
        IVariablesConfiguracion iVariables;
        List<TerminalConfiguracion> lstTerminal;
        ITransaccionBanco iTB;

        public WFDatosSantander()
        {

            iTB = new DAOTransaccionBanco();
            InitializeComponent();

        }

        private void cargarAmbientes()
        {
            //Result<List<TerminalConfiguracion>> result = iCatalogosEstaticos.consultarCatalogoZona();
            //if (result.isSuccess())
            //{
            //    List<Zona> lstZonas = result.getResult();
            //    if (lstZonas.Count > 0)
            //    {
            //        lstZonas.Insert(0, new Zona(0, "-- Seleccione --"));
            //        cmbAmbiente.DataSource = lstZonas;
            //        cmbAmbiente.ValueMember = "ambiente";
            //        cmbAmbiente.DisplayMember = "ambiente";
            //        cmbAmbiente.SelectedValue = 0;
            //        cmbAmbiente.SelectedIndexChanged += cmbZona_SelectedIndexChanged;
            //    }
            //    errorCargar = false;
            //}
            //else
            //{
            //    MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Zonas"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    errorCargar = true;
            //}



            //iVC = new DAOVariableConfiguracion();
            //Result<VariableConfiguracion> ambiente = iVC.obtenerVariableSN("AMBIENTE_TERMINAL");

            //Result<VariableConfiguracion> conexionTerminal = iVC.obtenerVariable(Sesion.usuario.idSucursal, Sesion.usuario.idCaja, "CONEXION_TERMINAL");

            //if (ambiente.isSuccess())
            //{

            Result<List<TerminalConfiguracion>> result = iTB.consultaTerminalConfiguracionLista();

            if (result.isSuccess())
            {
                lstTerminal = result.getResult();
                if (lstTerminal.Count > 0)
                {
                    //lstTerminal.Insert(0, new TerminalConfiguracion(0, "-- Seleccione --"));
                    cmbAmbiente.DataSource = lstTerminal;
                    cmbAmbiente.ValueMember = "idTerminalConfig";
                    cmbAmbiente.DisplayMember = "ambiente";
                    cmbAmbiente.SelectedValue = 0;
                    cmbAmbiente.SelectedIndexChanged += cmbZona_SelectedIndexChanged;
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





        void WFDatosSantander_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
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
                btnLimpiar_Click(sender, e);
            }
            else if (e.KeyCode == Keys.Escape)
            {
                cerrar();
            }
        }

        //private void guardar()
        //{
        //    if (validaCampos())
        //    {
        //        if (editar)
        //        {
        //            ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.sucursal, EsquemaPermisos.edicion, "Autorización para editar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
        //            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizarAccionGuardar);
        //            control.verificaAutorizacion();
        //        }
        //        else
        //        {
        //            ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.sucursal, EsquemaPermisos.alta, "Autorización para guardar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
        //            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizarAccionGuardar);
        //            control.verificaAutorizacion();
        //        }
        //    }
        //}



        //private void realizarAccionGuardar(bool tienePermiso)
        //{
        //    if (tienePermiso)
        //    {
        //        String _claveSucursal = tbClaveSucursal.Text.TrimStart().TrimEnd().ToUpper();
        //        String _descripcionSucursal = tbDescripcionSucursal.Text.TrimStart().TrimEnd().ToUpper();
        //        bool _activo = chkActivo.Checked;
        //        String _nombreBD = txtUsuario.Text.TrimStart().TrimEnd().ToUpper();
        //        String _usuarioBD = txtUrlPublicKey.Text.TrimStart().TrimEnd().ToUpper();
        //        String _contraBD = tbContraBD.Text.TrimStart().TrimEnd().ToUpper();
        //        String _dirIP = tbDirIp.Text.TrimStart().TrimEnd().ToUpper();
        //        String _afiliacionBancomer = txtUrlCodi.Text.TrimStart().TrimEnd();
        //        int _idZona = (int)cmbAmbiente.SelectedValue;
        //        if (!editar)
        //        {
        //            Sucursal sucursal = new Sucursal(_claveSucursal, _descripcionSucursal, _idZona, _dirIP, _nombreBD, _usuarioBD, _contraBD, _afiliacionBancomer);
        //            Result<int> result = iSucursal.guardar(sucursal);
        //            if (result.isSuccess())
        //            {
        //                crearConfiguracion(result.getResult());
        //                MessageBox.Show("Guardado exitoso.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
        //                limpiar();
        //            }
        //            else
        //            {
        //                MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            }
        //        }
        //        else
        //        {
        //            Sucursal sucursal = new Sucursal(_claveSucursal, _descripcionSucursal, _idZona, _dirIP, _nombreBD, _usuarioBD, _contraBD, _activo, _afiliacionBancomer);
        //            Result<int> result = iSucursal.actualizar(sucursal);
        //            if (result.isSuccess())
        //            {
        //                MessageBox.Show("Actualizado con éxito.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
        //                limpiar();
        //            }
        //            else
        //            {
        //                MessageBox.Show(Errores.SIN_ACTUALIZAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            }
        //        }
        //    }
        //}

        private void limpiar()
        {

            txtUsuario.Text = "";
            txtUrlPublicKey.Text = "";
            cmbAmbiente.SelectedValue = 0;
            //editar = false;
            txtUrlCodi.Text = "";
            btnGuardar.Text = "Guardar";

            //Quitar los astericos(*) al escribir

            txtUsuario.PasswordChar = '\0';
            txtUrlPublicKey.PasswordChar = '\0';

            txtUsuario.Enabled = true;
            txtUrlPublicKey.Enabled = true;
            cmbAmbiente.Enabled = true;
            txtUrlCodi.Enabled = true;


        }

        private void cerrar()
        {
            DialogResult dRes = MessageBox.Show("¿Seguro que desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes)
            {
                this.Close();


            }
        }

        private void obtenerDatosTerminal(ref TerminalConfiguracion terminal)
        {
            terminal.idTerminalConfig = Convert.ToInt32(cmbAmbiente.SelectedValue);
            terminal.ambiente = cmbAmbiente.SelectedText;
            terminal.usuario = txtUsuario.Text;
            terminal.contrasena = txtPassword.Text;
            terminal.Url = txtURL.Text;
            terminal.URL_CODI = txtUrlCodi.Text;
            terminal.URL_Ligas = txtUrlLigas.Text;
            terminal.URL_PublicKey = txtUrlPublicKey.Text;
            terminal.URL_PayBack = txtUrlPayback.Text;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            cerrar();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            guardar();
        }

        private void guardar()
        {
            if (txtPassword.Text == String.Empty)
            {
                MessageBox.Show("El campo Contraseña no puede estar vacío", "Error de validación");
                return;
            }

            DialogResult dRes = MessageBox.Show("¿Seguro que desea actualizar los datos?", "Aceptar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes)
            {

                TerminalConfiguracion terminal = new TerminalConfiguracion();
                obtenerDatosTerminal(ref terminal);

                Result<int> result = iTB.actualizarDatosTerminal(terminal);

                if (result.isSuccess())
                {
                    MessageBox.Show("La información se actualizó correctamente");
                    limpiar();
                    cargarAmbientes();
                    cmbAmbiente.SelectedIndex = 0;
                }
                else
                {
                    MessageBox.Show("No se pudo actualizar la información, contacte al área de programación", "Error");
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

        void cmbZona_SelectedIndexChanged(object sender, EventArgs e)
        {

            int idAmbiente = Convert.ToInt32(cmbAmbiente.SelectedValue);
            TerminalConfiguracion Terminal = (from term in lstTerminal
                                              where term.idTerminalConfig == idAmbiente
                                              select term).FirstOrDefault();

            if (Terminal != null)
            {
                txtUsuario.Text = Terminal.usuario;
                txtPassword.Text = Terminal.contrasena;
                txtURL.Text = Terminal.Url;
                txtUrlCodi.Text = Terminal.URL_CODI;
                txtUrlLigas.Text = Terminal.URL_Ligas;
                txtUrlPublicKey.Text = Terminal.URL_PublicKey;
                txtUrlPayback.Text = Terminal.URL_PayBack;

            }

        }

        private void WFDatosSantander_Load(object sender, EventArgs e)
        {
            cargarAmbientes();
        }
    }
}