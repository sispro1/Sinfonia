using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Repositorio
{
    public interface IFamilia
    {
        Result<Familia> consultarPorClave(string clave);
        Result<Familia> consultarPorDescripcion(string descripcion);
        Result<Familia> consultarPorId(int id);
        Result<int> guardar(Familia familia);
        Result<int> actualizar(Familia familia, int idFamilia);
        Result<List<Familia>> consultarCatalogoCompleto();
    }
}
