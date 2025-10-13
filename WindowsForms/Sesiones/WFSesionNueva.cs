using Core.Auxiliares;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Negocio.Sesiones;
using Repositorio.Autorizaciones;
using Repositorio.Repositorio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsForms.Auxiliares;
using WindowsForms.Catalogo;
using WindowsForms.PuntoDeVenta;

namespace WindowsForms.Sesiones
{
    public partial class WFSesionNueva : Form
    {
        String usuario; 
        String contra;
        int idCaja;
        IUsuario iUsuario;
        ICajaRepositorio iCaja;
        ISucursal iSucursal;
        IPerfilRepositorio iPerfil;
        public WFSesionNueva(String _usuario, String _contra, int _idCaja, IUsuario _iUsuario, ICajaRepositorio _iCaja, ISucursal _iSucursal,IPerfilRepositorio _iPerfil)
        {
            InitializeComponent();
            this.usuario = _usuario;
            this.contra = _contra;
            this.idCaja = _idCaja;
            this.iUsuario = _iUsuario;
            this.iCaja = _iCaja;
            this.iSucursal = _iSucursal;
            this.iPerfil = _iPerfil;
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.cerrar_sesion, EsquemaPermisos.alta, "Autorizacion para Cerrar Sesión");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(iniciarSesion);
            control.verificaAutorizacion();
        }
        public void buscarUsuarioInicioSesion(int id)
        {
            Result<Usuario> resultUsuario;
            Result<Sucursal> resultSucursal;
            Result<Perfil> resultPerfil;
            Usuario usuario;
            Sucursal sucursal;
            Perfil perfil;

            resultUsuario = iUsuario.consultarPorId(id);
            if (resultUsuario.isSuccess())
            {
                usuario = resultUsuario.getResult();
                resultSucursal = iSucursal.consultarPorId(usuario.idSucursal);
                if (resultSucursal.isSuccess()) {
                    sucursal = resultSucursal.getResult();
                    resultPerfil = iPerfil.consultarPerfilPorID(usuario.idPerfil);
                    if (resultPerfil.isSuccess()) {
                        perfil = resultPerfil.getResult();
                        RNSesion.iniciarSesion(usuario, sucursal, perfil);
                        int idUsuario = Sesion.usuario.idUsuario;
                        this.Visible = false;
                        Caja c = ControladorPuntoVenta.validacionesCaja(iCaja, Sesion.usuario.idCaja);
                        WFMenu menu = new WFMenu(c, new DAOAutorizacion(), new DAOUsuario());
                        menu.ShowDialog();
                        this.Close();
                        //MessageBox.Show(Sesion.usuario.nombreUsuario + " " + Sesion.usuario.idPerfil);
                    }
                }
            }
            else
            {
                MessageBox.Show("Error al consultar usuario.", "Error", MessageBoxButtons.OK);
            }
        }
        private void iniciarSesion(bool tienePermiso)
        {
            if (tienePermiso)
            {
                Result<int> resultInicioSesion;
                resultInicioSesion = iUsuario.inicioSesionForm(usuario, contra, idCaja);
                int idUsuario;
                if (resultInicioSesion.isSuccess())
                {
                    idUsuario = resultInicioSesion.getResult();
                    if (idUsuario > 0 || idUsuario == -1)
                    {
                        buscarUsuarioInicioSesion(idUsuario);
                    }
                    else
                    {
                        MessageBox.Show("Usuario o Contraseña invalidos", "Error", MessageBoxButtons.OK);
                    }
                }
                else
                {
                    MessageBox.Show("Error al Iniciar sesión.", "Error", MessageBoxButtons.OK);
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }
}
