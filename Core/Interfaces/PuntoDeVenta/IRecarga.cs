using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.PuntoDeVenta
{
    public interface IRecarga
    {
        Result<int> guardar(Recarga recarga);
        Result<int> actualizar(Recarga recarga);
    }
}
