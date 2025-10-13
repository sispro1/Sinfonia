using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Repositorio
{
    public interface IMovimientoCajaConcepto
    {
        Result<List<MovimientoCajaConcepto>> consultaPorTipo(int tipo);
    }
}
