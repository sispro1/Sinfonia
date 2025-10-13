using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Core.Interfaces.MovimientoAlmacen
{
    public interface IPretransferenciaDetalleABC
    {
        Result<int> guardar(PretransferenciaDetalle pretransferenciaDetalle);
        Result<int> actualizar(PretransferenciaDetalle pretransferenciaDetalle);
        Result<PretransferenciaDetalle> consultaPorId(int id);
        Result<List<PretransferenciaDetalle>> consultaPorPretransferencia(int idPretransferencia);
        Result<DataTable> consultaPorPretransferenciaDataTable(int idPretransferencia);

    }
}
