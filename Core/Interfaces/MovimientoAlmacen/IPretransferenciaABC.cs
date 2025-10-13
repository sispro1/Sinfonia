using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Core.Interfaces.MovimientoAlmacen
{
    public interface IPretransferenciaABC
    {
        Result<int> guardar(Pretransferencia pretransferencia);
        Result<int> actualizar(Pretransferencia pretransferencia);
        Result<Pretransferencia> consultaPorFolio(String folio);
        Result<MovimientoAlmacenEncabezado> consultarPorListaId(List<int> lstIds);
        Result<bool> actualizarEstado(List<ListaIDs> lstIDs, int idMovimientoAlmacen, SqlConnection sqlConn, SqlTransaction sqlTrans);

    }
}
