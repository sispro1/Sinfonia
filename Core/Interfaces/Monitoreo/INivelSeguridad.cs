using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Monitoreo
{
    public interface INivelSeguridad
    {
        Result<List<NivelSeguridad>> obtenerLista(int idSucursal);
        Result<bool> actualizar(NivelSeguridad nivelSeg);
    }
}
