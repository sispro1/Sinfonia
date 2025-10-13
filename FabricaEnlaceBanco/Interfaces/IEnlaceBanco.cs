using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Modelos;
using Core.Interfaces.EnlaceBanco;

namespace FabricaEnlaceBanco.Interfaces
{
    public interface IEnlaceBanco
    {
        Result<bool> realizaEnlanceBanco();
        Result<ResultBancos> realizaTransaccion(Core.Modelos.FormaDePago formaPago, decimal monto, decimal comision);
        List<ListaIDs> obtenerIDsTransacciones();
        void limpiarIDsTransacciones();
    }
}
