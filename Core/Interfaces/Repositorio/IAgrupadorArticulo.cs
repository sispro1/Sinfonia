using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Repositorio
{
    public interface IAgrupadorArticulo
    {
        Result<AgrupadorArticulo> consultarPorClave(string clave);
        Result<AgrupadorArticulo> consultarPorDescripcion(string descripcion);
        Result<AgrupadorArticulo> consultarPorId(int id);
        Result<List<AgrupadorArticulo>> consultarCatalogoCompleto();
        Result<int> guardar(AgrupadorArticulo submarca);
        Result<List<AgrupadorArticulo>> consultarCatalogoPorFamilia(int idFamilia);
        Result<int> actualizar(AgrupadorArticulo submarca, int agrupador);
    }
}
