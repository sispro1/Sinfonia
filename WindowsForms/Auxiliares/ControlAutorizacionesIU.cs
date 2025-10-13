using Core.Auxiliares;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Negocio.Autorizaciones;
using Repositorio.Autorizaciones;
using Core.Modelos;
using WindowsForms.Autorizaciones;
using Repositorio.Repositorio;
using System.Windows.Forms;
using Repositorio.Auxiliares;
using Repositorio.Configuraciones;

namespace WindowsForms.Auxiliares
{
    public class ControlAutorizacionesIU
    {
        private EsquemaModulos modulo;
        private EsquemaPermisos permiso;
        private string titulo;
        private int idUsuario = 0;
        DAOAutorizacion daoAutorizacion;
        RNControlAutorizaciones controlAutorizaciones;
        Result<Autorizacion> resAutorizacion;
        WFSolicitarAutorizacion solicitarAutorizacion;

        public delegate void delegadoAutorizacion(bool tienePermiso);
        public event delegadoAutorizacion autorizacionBuscada;

        bool origenAutorizacionDada = false;

        public ControlAutorizacionesIU(EsquemaModulos _modulo, EsquemaPermisos _permiso, string _titulo) {
            modulo = _modulo;
            permiso = _permiso;
            titulo = _titulo;

            daoAutorizacion = new DAOAutorizacion();
            controlAutorizaciones = new RNControlAutorizaciones();
        }

        public void verificaAutorizacion() {
            resAutorizacion = controlAutorizaciones.verificaAutorizacion(modulo, permiso, Sesion.usuario.idPerfil, daoAutorizacion, Sesion.usuario.idUsuario);

            if (resAutorizacion.isSuccess())
            {
                if (resAutorizacion.getResult().autorizado)
                {
                    idUsuario = resAutorizacion.getResult().idUsuario;
                    enviarAutorizacion(resAutorizacion);
                }
                else
                {
                    idUsuario = -1;
                    solicitarAutorizacion = new WFSolicitarAutorizacion(new DAOUsuario(), daoAutorizacion, modulo, permiso, new DAOUsuarioHuella(), new DAOVariableConfiguracion());
                    solicitarAutorizacion.autorizacionDada += new WFSolicitarAutorizacion.delegadoDarAutorizacion(buscarAutorizacion);
                    solicitarAutorizacion.Text = titulo;
                    solicitarAutorizacion.ShowDialog();
                }
            }
            else {
                MessageBox.Show(Errores.SIN_AUTORIZACION, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                autorizacionBuscada(false);
            }
        }

        public void verificaAutorizacionReporteS()
        {
            resAutorizacion = controlAutorizaciones.verificaAutorizacion(modulo, permiso, Sesion.usuario.idPerfil, daoAutorizacion, Sesion.usuario.idUsuario);

            if (resAutorizacion.isSuccess())
            {
                if (resAutorizacion.getResult().autorizado)
                {
                    idUsuario = resAutorizacion.getResult().idUsuario;
                    enviarAutorizacion(resAutorizacion);
                }
                else
                {
                    MessageBox.Show(Errores.SIN_AUTORIZACION_SUCURSAL, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    autorizacionBuscada(false);
                }
            }
            else
            {
                MessageBox.Show(Errores.SIN_AUTORIZACION, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                autorizacionBuscada(false);
            }
        }
        public void verificaAutorizacionReporteC()
        {
            resAutorizacion = controlAutorizaciones.verificaAutorizacion(modulo, permiso, Sesion.usuario.idPerfil, daoAutorizacion, Sesion.usuario.idUsuario);

            if (resAutorizacion.isSuccess())
            {
                if (resAutorizacion.getResult().autorizado)
                {
                    idUsuario = resAutorizacion.getResult().idUsuario;
                    enviarAutorizacion(resAutorizacion);
                }
                else
                {
                    MessageBox.Show(Errores.SIN_AUTORIZACION_CORPORATIVO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    autorizacionBuscada(false);
                }
            }
            else
            {
                MessageBox.Show(Errores.SIN_AUTORIZACION, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                autorizacionBuscada(false);
            }
        }
        private void enviarAutorizacion(Result<Autorizacion> resAutorizacion) {
            Autorizacion a;
            if (resAutorizacion.isSuccess())
            {
                a = resAutorizacion.getResult();
                if (a.mostrarMensaje)
                    MessageBox.Show(a.mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                autorizacionBuscada(a.autorizado);
            }
            else {
                MessageBox.Show(Errores.SIN_AUTORIZACION, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                autorizacionBuscada(false);
            }
        }

        private void buscarAutorizacion(Result<Autorizacion> autorizacion) {
            int idPerfil;
            if (autorizacion.isSuccess())
            {
                if (autorizacion.getResult() != null)
                {
                    idPerfil = autorizacion.getResult().idPerfil;
                    if (idPerfil > 0)
                    {
                        resAutorizacion = controlAutorizaciones.verificaAutorizacion(modulo, permiso, idPerfil, daoAutorizacion, autorizacion.getResult().idUsuario);

                        if (resAutorizacion.getResult().autorizado)
                        {
                            idUsuario = resAutorizacion.getResult().idUsuario;
                            Result<int> resAuto = daoAutorizacion.guardarAutorizacion(resAutorizacion.getResult().idUsuario, (int)permiso, (int)modulo, idPerfil, Sesion.usuario.idCaja, autorizacion.getResult().conHuella);
                        }
                        else
                        {
                            idUsuario = -1;
                        }
                        enviarAutorizacion(resAutorizacion);

                    }
                    else if (idPerfil == 0)
                    {
                        MessageBox.Show(Errores.USUARIO_NO_REGISTRADO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        enviarAutorizacion(new Result<Autorizacion>(new Autorizacion(false, false, Errores.SIN_PERMISO, 0, 0, autorizacion.getResult().conHuella), null));
                    }
                }
                else {
                    enviarAutorizacion(autorizacion);
                }
            }
            else {
                MessageBox.Show(Errores.SIN_AUTORIZACION, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                autorizacionBuscada(false);
            }

            
        }
        public int obtenerIdUsuarioAutorizo() {
            return idUsuario;
        }


        
    }
}
