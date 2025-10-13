using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Modelos;

namespace Core.Interfaces.Repositorio
{
    public interface IUsuario
    {
        Result<Usuario> consultarPorNombre(string nombre);
        Result<Usuario> consultarPorClave(string clave);
        Result<Usuario> consultarPorId(int id);
        Result<List<Usuario>> consultarCatalogoCompleto();
        Result<int> guardar(Usuario usuario, string huella, int idUsuarioAutorizo, IUsuarioHuella iUHuella);
        Result<int> actualizar(Usuario usuario, string huella, int idUsuarioAutorizo, IUsuarioHuella iUHuella);
        Result<int> inicioSesion(string clave, string contrasena);
        Result<int> inicioSesionForm(string clave, string contrasena, int idCaja);
        Result<Tuple<int, int>> checarInicioSesionForm(string clave, string contrasena, int idCaja);
        Result<List<Usuario>> consultarPorPerfil(int perfil);
        Result<List<Usuario>> consultaAuditores(int sucursal);
        Result<int> cerrarSesion(int idCaja);

        Result<bool> validarCambioContrasena(int idCaja);
        Result<Tuple<string, string, string>> datosSesion(int idUsuario , int idCaja);
        bool actualizarCambioContrasena(int idUsuario);
    }
}
