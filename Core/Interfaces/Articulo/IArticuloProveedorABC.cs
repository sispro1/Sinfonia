using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Articulo
{
    public interface IArticuloProveedorABC
    {
        Result<int> consultaPrioridadMaxima(int idArticulo);
        Result<int> guardar(ArticuloProveedor proveedor);
        Result<int> actualizar(ArticuloProveedor proveedor);
        Result<bool> eliminar(ArticuloProveedor proveedor);
        Result<List<ArticuloProveedor>> consultaPorArticulo(int idArticulo);
        Result<ArticuloProveedor> consultaPorId(int idArticuloProveedor);
        Result<ArticuloProveedor> consultaPorProveedorYArticulo(int idArticulo, int idProveedor);
        Result<DataTable> consultaPorArticuloDataTable(int idArticulo);
        Result<int> actualizarPrioridad(ArticuloProveedor proveedor);
        Result<bool> actualizarCostosPorCompra(List<ArticuloProveedorCosto> listaArticulos, SqlConnection sqlConn, SqlTransaction sqlTrans);
    }
}
