using Core.Auxiliares;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Core.Interfaces.MovimientoAlmacen
{
    public interface IMovimientoAlmacenEncabezado
    {
        Result<MovimientoAlmacenEncabezado> ActulizarCostosCompra(int idMovimiento);
        Result<MovimientoAlmacenEncabezado> consultarInformacionPorIdMovimientoPre(int idMovimiento);
        Result<MovimientoAlmacenEncabezado> consultarInformacionPorFolio(string folio);
        Result<Tuple<int, string>> guardar(MovimientoAlmacenEncabezado movimiento, int tipoMovimiento, string idReferencia, SqlConnection sqlConn, SqlTransaction sqlTrans);
        Result<Tuple<int, string>> guardarPremovimiento(MovimientoAlmacenEncabezado movimiento, int tipoMovimiento, string idReferencia, SqlConnection sqlConn, SqlTransaction sqlTrans);
        Result<int> actualizar(MovimientoAlmacenEncabezado movimiento);
        Result<int> actualizarFechaDevolucion(int idMovimiento);
        Result<int> actualizarFechaCancelado(int idMovimiento);
        Result<MovimientoAlmacenEncabezado> consultarInformacionPorFolioYTipo(string folio, int idTipo);
        Result<MovimientoAlmacenEncabezado> consultarInformacionPorFolioYTipoPre(string folio, int idTipo);
        Result<MovimientoAlmacenEncabezado> consultarInformacionPremovimientoPorid(int idPremovimiento);
        Result<List<MovimientoAlmacenEncabezado>> consultarInformacionPorFacturacionYTipo(int idFacturacion, int idTipo);
        Result<bool> actualizaDevuelto(List<int> listaOrigenes, SqlConnection sqlConn, SqlTransaction sqlTrans);

        void actualizaeEstatusPremovimiento(int idPremovimiento);
        Result<String> ultimoFolio(int idMovimientoAlmacenTipo);

        Result<bool> guardarIdCompraEnOrdenCompra(int idCompra, List<int> ordenes, SqlConnection sqlConn, SqlTransaction sqlTrans);
        void ActulizarCTONuevo(int idOrdenCompra);

        void ActulizarCTONuevoTransfer(int idPretransfer);
    }
}
