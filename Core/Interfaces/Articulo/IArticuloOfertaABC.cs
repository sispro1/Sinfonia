using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Articulo
{
    public interface IArticuloOfertaABC
    {
        Result<int> guardar(ArticuloOferta articuloOferta, int idArticulo);
        Result<int> actualizar(ArticuloOferta articuloOferta, int idArticulo);
        Result<bool> eliminar(int idArticuloOferta);
        Result<DataTable> consultarPorIdArticulo(int id);
        Result<int> consultaOrdenMaxima(int idArticulo, int tipo);
        Result<List<ArticuloOferta>> consultarListaPorIdArticulo(int id);

        Result<List<ArticuloOferta>> consultarListaPorIdArticuloCliente(int idArt,int idCliente);
        Result<int> actualizarPrioridad(ArticuloOferta oferta);
        Result<List<TipoOferta>> consultarListaTipoOferta();
        Result<int> guardarOfertaVolanteBanda(ArticuloOferta artOferta, int idArticulo);
        Result<int> eliminarOfertaVolanteBanda(ArticuloOferta artOferta, int idArticulo);
        
    }
}
