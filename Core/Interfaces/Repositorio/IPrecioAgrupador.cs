using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Modelos;
using System.Data;

namespace Core.Interfaces.Repositorio
{
    public interface IPrecioAgrupador
    {
        Result<PrecioAgrupador> consultarPorId(int id);
        Result<PrecioAgrupador> consultarPorNivel(int idAgrupadorArticulo, int nivel);
        Result<DataTable> consultarCatalogoCompleto();
        Result<int> guardar(PrecioAgrupador precioAgrupador);
        Result<int> actualizar(PrecioAgrupador precioAgrupador);
        Result<int> eliminar(int id);
        Result<List<PrecioAgrupador>> consultarCatalogoPorAgrupador(int idAgrupadorArticulo);
    }
}
