using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Monitoreo
{
    public interface IConfiguracionSeguridad
    {
        Result<ConfiguracionSeguridad> obtenerConfiguracionSeguridad(int idSucursal);
        Result<int> upsertConfiguracionSeguridad(ConfiguracionSeguridad config);
    }
}
