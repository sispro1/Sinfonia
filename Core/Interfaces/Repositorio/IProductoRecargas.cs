using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Repositorio
{
    public interface IProductoRecargas
    {
        Result<bool> insertar(ProductoRecargas pr);
        Result<bool> eliminarCatalogo();
        Result<List<ProductoRecargas>> consultaCatalogoCompleto();
        Result<DateTime?> consultaFecha();
    }
}
