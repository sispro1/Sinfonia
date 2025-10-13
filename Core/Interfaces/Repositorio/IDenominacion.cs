using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Modelos;

namespace Core.Interfaces.Repositorio
{
    public interface IDenominacion
    {
        Result<Denominacion> consultarPorDescripcion(string descripcion);
        Result<Denominacion> consultarPorId(int id);
        Result<List<Denominacion>> consultarCatalogoCompleto();
        Result<int> guardar(Denominacion denominacion);
        Result<int> actualizar(Denominacion denominacion);
    }
}
