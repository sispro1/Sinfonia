using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Core.Interfaces.MovimientoAlmacen
{
    public interface IMovimientoAlmacenDetalle
    {
        Result<int> guardar(MovimientoAlmacenDetalle mad);
        Result<int> actualizar(MovimientoAlmacenDetalle mad);
        Result<DataTable> consultaPorIdMovimientoAlmacen(int idMovimientoAlmace);
        Result<bool> guardar(List<MovimientoAlmacenDetalle> lstDetalles, int idMovimientoAlmacen, SqlConnection sqlConn, SqlTransaction sqlTrans);

        Result<bool> guardarPremovimiento(List<MovimientoAlmacenDetalle> lstDetalles, int idMovimientoAlmacen, SqlConnection sqlConn, SqlTransaction sqlTrans);
        Result<List<int>> consultarListaIDsMADetallePorMA(int IDMovimientoAlmacen);
        Result<List<int>> consultarListaIDsMADetallePorMAPre(int IDMovimientoAlmacen);
        Result<bool> actualizarFechaDevoluciones(List<ArticuloPorMovimiento> articulos, SqlConnection sqlConn, SqlTransaction sqlTrans);
        Result<List<Tuple<int, int>>> guardarVentaPV(List<MovimientoAlmacenDetalleCombo> lstDetalles, int idMovimientoAlmacen, SqlConnection sqlConn, SqlTransaction sqlTrans);
        Result<List<FormatoVentaDetalle>> consultaArticulosTicket(String folio);

        Result<List<FormatoVentaDetalle>> consultaArticulosTicketCombo(String folio);
        Result<bool> guardarAuditoriaDetalle(int idMovimientoAlmacen, List<ListaIDsCantidad> lstIdArticulosCant, SqlConnection sqlConn, SqlTransaction sqlTrans);
        Result<bool> guardarPorClave(int idMovimientoAlmacen, int idAlmacen, decimal cantSalida, string clave, string unSuper, SqlConnection sqlConn, SqlTransaction sqlTrans);
    }
}
