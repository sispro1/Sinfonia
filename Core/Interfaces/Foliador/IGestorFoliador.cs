using Core.Auxiliares;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces
{
    public interface IGestorFoliador
    {
        Result<Int64> GetNextFolio(EsquemaMovimientosAlmacen esquemaEnum);
    }
}
