using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Monitoreo
{
    public interface IModuloNivelSeguridad
    {
        Result<ModuloNivelSeguridad> obtenerModuloNivelSeguridad(int idModulo);
        Result<List<ModuloNivelSeguridad>> obtenerListaModuloNivelSeguridad(int idSucursal);
        Result<bool> actualizarModuloNivelSeguridad(int idModulo, int idNivelSeguridad, int idSucursal);
    }
}
