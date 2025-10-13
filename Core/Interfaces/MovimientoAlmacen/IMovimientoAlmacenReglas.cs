using Core.Auxiliares;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.MovimientoAlmacen
{
    public interface IMovimientoAlmacenReglas
    {
        Result<MovimientoAlmacenReglas> obtenerReglas(int idMovimiento);
    }
}
