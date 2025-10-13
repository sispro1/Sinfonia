using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Articulo
{
    public interface IArticuloPrecioABC
    {
        Result<List<ArticuloPrecio>> consultaPrecioPorArticulo(int idArticulo);

        Result<List<ArticuloPrecio>> consultaPrecioPorArticuloNoCliente(int idArticulo);
        //Result<List<ArticuloPrecio>> consultaPrecioPorArticuloNoClienteNuevo(int idArticulo);
        Result<int> guardar(ArticuloPrecio precio);
        Result<int> actualizar(ArticuloPrecio precio);
        Result<bool> eliminar(int idArticuloPrecio);
        Result<int> validarPrecio(ArticuloPrecio precio);
    }
}
