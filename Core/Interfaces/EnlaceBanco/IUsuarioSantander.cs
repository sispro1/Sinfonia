using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.EnlaceBanco
{
    public interface IUsuarioSantander
    {
        Result<UsuarioSantander> consultarUsuarioSantander(int idSucursal);
    }
}
