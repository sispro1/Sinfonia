using Core.Auxiliares;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Core.Interfaces.MovimientoAlmacen
{
    public interface IOrdenCompraABC
    {
        Result<int> guardar(OrdenCompra ordenCompra);
        Result<int> actualizar(OrdenCompra ordenCompra);
        Result<List<OrdenCompra>> consultaPorProveedor(int idProveedor);
        Result<OrdenCompra> consultaPorFolio(string folio);
        Result<OrdenCompra> consultaPorId(int idOrdenCompra);
        Result<MovimientoAlmacenEncabezado> consultarPorListaId(List<int> lstIds);
        Result<bool> actualizarEstado(List<ListaIDs> lstIds, SqlConnection sqlConn, SqlTransaction sqlTrans);
        List<Premovimiento> consultaPremovimientosPendientes();


        PreOrdenes consultaPreOrdenPendientes(EsquemaMovimientosAlmacen mov);

        //List<PreOrden> consultaPreOrdenPendientes();

    }
}
