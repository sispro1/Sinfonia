using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Permisos
{
    public interface IPermisos
    {
        Result<int> guardarPermiso(int modulo, int permiso, int perfil);
        Result<int> guardarPermisoDesdePerfil(string modulo, string permiso, int perfil);
        Result<bool> eliminarPermiso(string descripcionModulo, string descripcionPermiso, int idPerfil);
    }
}
