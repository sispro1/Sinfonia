using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Auxiliares
{
    public enum EsquemaMovimientosAlmacen
    {
        Compra = 1,
        TransferenciaSucursalEntrada,
        TransferenciaSucursalSalida,
        TransferenciaAlmacenEntrada,
        TransferenciaAlmacenSalida,
        AuditoriaEntrada,
        DevolucionCliente,
        AjusteInventarioEntrada,
        AjusteInventarioSalida,
        DevolucionProveedor,
        AuditoriaSalida,
        Venta,
        Merma,
        TransferenciaAutomaticaEnSuper,
        TransferenciaAlmacenes = 16,
        AjusteInventario,
        ConsumoInterno = 18,
        ReversaConsumoMerma,
        Caducado
    }
}
