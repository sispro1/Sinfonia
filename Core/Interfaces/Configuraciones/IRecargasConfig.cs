using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Configuraciones
{
    public interface IRecargasConfig
    {
        Result<RecargasConfig> consultaPorSucursal(int idSucursal);
    }
}
