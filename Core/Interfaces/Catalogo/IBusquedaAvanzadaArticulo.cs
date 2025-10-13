using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Catalogo
{
    public interface IBusquedaAvanzadaArticulo
    {
        Result<DataTable> consultaPorClaveNombreCodigo(String comodin);
        Result<DataTable> consultaPorClaveNombreCodigo(String comodin, int idProveedor);
        Result<DataTable> consultaExistenciasPorSucursal(int idArticulo, int idSucursal);
        Result<DataTable> consultaPreciosPorArticulo(int idArticulo, decimal iva, decimal ieps);
    }
}
