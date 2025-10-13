using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Premio
{
    public interface IPremio
    {
        Result<List<ArticuloPremioCantidad>> consultaPremioCantidad(int idConcurso);
        Result<decimal> consultaTotalVendidoLineaNegocio(int id_lineaNegocio, int id_Usuario);
        Result<ConcursoDetalle> consultaDetalleConcurso(int id_concurso);
        Result<List<TipVenta>> consultaTipVenta();
        //Result<int> guardar(ArticuloPrecio precio);
        //Result<int> actualizar(ArticuloPrecio precio);
        //Result<bool> eliminar(int idArticuloPrecio);
        //Result<int> validarPrecio(ArticuloPrecio precio);
    }
}
