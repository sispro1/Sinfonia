using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Core.Interfaces.MovimientoAlmacen
{
    public interface IOrdenCompraDetalle
    {
        Result<List<ListaIDs>> cotejar(List<ListaIDs>lstOrden, List<ListaIDs>lstGrid,List<ListaIDsCantidad> lstGridCantidad);
        Result<DataTable> consultarListaArticulos(string query);
        Result<bool> actualizarIngresado(List<ListaIDs> lstIDs, int idMovimientoAlmacen, SqlConnection sqlConn, SqlTransaction sqlTrans);
        Result<int> guardar(OrdenCompraDetalle ordenCompraDetalle);
        Result<int> actualizar(OrdenCompraDetalle ordenCompraDetalle);
        Result<OrdenCompraDetalle> consultaPorId(int idOrdenCompraDetalle);
        Result<List<OrdenCompraDetalle>> consultaPorOrdenCompra(OrdenCompraDetalle ordenCompraDetalle);
        Result<DataTable> consultaPorOrdenCompra(int idOrdenCompra);
        Result<DataTable> consultaPorOrdenCompraDataTable(OrdenCompraDetalle ordenCompraDetalle);
    }
}
