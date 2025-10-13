using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Repositorio
{
    public interface IUnidadesDeMedida
    {
        Result<UnidadDeMedida> consultarPorDescripcion(string descripcion);
        Result<UnidadDeMedida> consultarPorClaveSAT(string claveSAT);
        Result<UnidadDeMedida> consultarPorId(int id);
        Result<List<UnidadDeMedida>> consultarCatalogoCompleto();
        Result<int> guardar(UnidadDeMedida uMedida);
        Result<int> actualizar(UnidadDeMedida uMedida);
    }
}
