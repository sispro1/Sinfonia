using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Modelos;

namespace Negocio.Sesiones
{
    public class RNSesion
    {
        public static void iniciarSesion(Usuario usuario, Sucursal sucursal, Perfil perfil) {
            Sesion.usuario.idUsuario = usuario.idUsuario;
            Sesion.usuario.nombreUsuario = usuario.nombre;
            Sesion.usuario.idPerfil = usuario.idPerfil;
            Sesion.usuario.perfil = perfil.nombre;
            Sesion.usuario.idSucursal = usuario.idSucursal;
            Sesion.usuario.sucursal = sucursal.Nombre;
            Sesion.usuario.cveSucursal = sucursal.ClaveSucursal;
        }

        public static void cerrarSesion()
        {
            Sesion.usuario.idUsuario = 0;
            Sesion.usuario.nombreUsuario = "";
            Sesion.usuario.idPerfil = 0;
            Sesion.usuario.idSucursal = 0;
            Sesion.usuario.idCaja = 0;
            Sesion.usuario.perfil = "";
            Sesion.usuario.sucursal = "";
            Sesion.usuario.cveSucursal = "";
            Sesion.usuario.caja = "";
            Sesion.usuario.noCaja = 0;
        }
    }
}