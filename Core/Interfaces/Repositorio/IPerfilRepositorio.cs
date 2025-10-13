using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Modelos;

namespace Core.Interfaces.Repositorio
{
    public interface IPerfilRepositorio
    {
        Result<List<PerfilModuloPermiso>> consultarPermisosPerfil(int idPerfil);
        Result<int> consultarIDPerfil(string nombre);
        Result<List<Perfil>> consultarCatalogoCompleto();
        Result<Perfil> consultarPerfilPorID(int id);
        Result<int> guardarPerfil(string nombre);        
    }
}
