using Core.Interfaces.Articulo;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Core.Interfaces.MovimientoAlmacen
{
    public interface IGuardarMovimientoAlmacen
    {
        Result<Tuple<int, string>> guardar(Core.Modelos.MovimientoAlmacen ma, List<ListaIDs> lstIDsArtsPre, List<ListaIDs> lstIDsOri, IMovimientoAlmacenEncabezado iMAE, IArticuloExistenciaABC iAE, IMovimientoAlmacenDetalle iMAD, IArticuloInfoGeneralABC iA, IOrdenCompraDetalle iOCD, IOrdenCompraABC iOC, IPretransferenciaABC iP, IFolioFiscal iFF, ICajaRepositorio iCaja, List<int> lstOrigenes, int idFolioFiscal, IArticuloProveedorABC iArticuloProveedor);

        Result<Tuple<int, string>> guardarPremovimiento(Core.Modelos.MovimientoAlmacen ma, List<ListaIDs> lstIDsArtsPre, List<ListaIDs> lstIDsOri, IMovimientoAlmacenEncabezado iMAE, IArticuloExistenciaABC iAE, IMovimientoAlmacenDetalle iMAD, IArticuloInfoGeneralABC iA, IOrdenCompraDetalle iOCD, IOrdenCompraABC iOC, IPretransferenciaABC iP, IFolioFiscal iFF, ICajaRepositorio iCaja, List<int> lstOrigenes, int idFolioFiscal, IArticuloProveedorABC iArticuloProveedor);
        Result<Tuple<int, string, List<Tuple<int, int>>>> guardarVenta(Core.Modelos.MovimientoAlmacen ma, IMovimientoAlmacenEncabezado iMAE, IMovimientoAlmacenDetalle iMAD, SqlConnection sqlConn, SqlTransaction sqlTrans);
        Result<Tuple<int, string>> guardarAuditoria(Core.Modelos.MovimientoAlmacen ma, IMovimientoAlmacenEncabezado iMAE, IMovimientoAlmacenDetalle iMAD);
    }
}
