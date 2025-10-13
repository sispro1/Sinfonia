using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.PuntoDeVenta
{
    public interface ITicketBancomer
    {
        Result<int> guardarTicketBancomer(int idMovimientoAlmacen, int idMovimientoCaja, int idValeDevolucionTransaccion, int idTransaccionBanco, FormatoTicketBancomer ticket);
        Result<FormatoTicketBancomer> consultarPorIdMovimientoCaja(int idMovimientoCaja);
        Result<List<FormatoTicketBancomer>> consultarPorIdMovimientoAlmacen(int idMovimientoAlmacen);
        Result<FormatoTicketBancomer> consultarPorIdTransaccion(int idTransaccion);
    }
}
