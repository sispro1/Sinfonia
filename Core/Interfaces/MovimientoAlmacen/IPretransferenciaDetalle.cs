using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Core.Interfaces.MovimientoAlmacen
{
    public interface IPretransferenciaDetalle
    {
        Result<DataTable> consultarListaArticulos(string query);
    }
}
