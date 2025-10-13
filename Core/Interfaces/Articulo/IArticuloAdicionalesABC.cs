using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Articulo
{
    public interface IArticuloAdicionalesABC
    {
        Result<ArticuloAdicionales> consultaDefault();

        Result<int> guardar(ArticuloAdicionales a, int idArticulo);

        Result<int> actualizar(ArticuloAdicionales a);

        Result<ArticuloAdicionales> consultaPorId(int idArticuloAdicionales);

        Result<ArticuloAdicionales> consultaPorIdArticulo(int idArticulo);
    }
}
