using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.MovimientoAlmacen
{
    public interface IMovimientoAlmacenTipo
    {
        Result<MovimientoAlmacenTipo> consultaPorId(int idMovimientoAlmacenTipo);
    }
}
