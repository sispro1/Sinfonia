using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.EnlaceBanco
{
    public interface IValeDevolucionTransaccion
    {
        Result<ValeDevolucionTransaccion> guardar(ValeDevolucionTransaccion vale, List<ListaIDs> lstIDsTransacciones, bool canceladaPorUsuario);
        Result<int> aplicarVale(String folio, decimal cantidad);
        Result<ValeDevolucionTransaccion> consultaPorFolio(string folio);
        Result<bool> actualizarAplicar(string folio, bool aplicado);
    }
}
