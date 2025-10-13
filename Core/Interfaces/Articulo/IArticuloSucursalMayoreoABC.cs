using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Articulo
{
    public interface IArticuloSucursalMayoreoABC
    {
        Result<bool> eliminar(ArticuloSucursalMayoreo a);
        Result<int> guardar(ArticuloSucursalMayoreo a);
        Result<DataTable> consultaPorArticulo(int idArticulo);

    }
}
