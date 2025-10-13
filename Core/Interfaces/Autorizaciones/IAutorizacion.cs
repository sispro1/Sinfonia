using Core.Auxiliares;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Autorizaciones
{
    public interface IAutorizacion
    {
        Result<Autorizacion> tienePermiso(EsquemaModulos modulo, EsquemaPermisos permiso, int idPerfil);
        Result<int> guardarAutorizacion(int idUsuario, int idPermiso, int idModulo, int idPerfil, int idCaja, bool conHuella);
        Result<List<PermisoVerMovAlmacen>> permisosVerMovimientosAlmacen(int idPerfil);
        int permisosVerRotativo();
    }
}
