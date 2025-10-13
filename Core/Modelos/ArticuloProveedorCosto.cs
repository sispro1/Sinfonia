using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class ArticuloProveedorCosto
    {
        public ArticuloProveedorCosto(int _id_articulo, int _id_proveedor, decimal _costo) {
            id_articulo = _id_articulo;
            id_proveedor = _id_proveedor;
            costo = _costo;
        }
        public int id_articulo { get; private set; }
        public int id_proveedor { get; private set; }
        public decimal costo { get; private set; }
    }
}
