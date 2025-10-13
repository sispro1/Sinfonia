using Core.Interfaces.MovimientoCaja;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Core.Interfaces.PuntoDeVenta
{
    public interface ITiraBanco
    {
        Result<int> guardar(TiraBanco tiraBanco, IGuardarMovimientoCaja iMovimientoCaja, SqlConnection _sqlConn, SqlTransaction _sqlTrans);

        Result<TiraBanco> consultaPorFolioPanamericano(String folio);
    }
}
