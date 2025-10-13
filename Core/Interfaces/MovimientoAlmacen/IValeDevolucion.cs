using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.MovimientoAlmacen
{
    public interface IValeDevolucion
    {
        Result<int> guardar(ValeDevolucion vale);
        Result<int> aplicarVale(String folio, decimal cantidad);
        Result<ValeDevolucion> consultaPorFolio(string folio);
        Result<bool> actualizarAplicar(string folio, bool aplicado);
        Result<ValeDevolucion> consultaPorFolioEfectivo(string text);
    }
}
