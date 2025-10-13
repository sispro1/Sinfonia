using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Repositorio
{
    public interface  ISubcategoriaABC
    {
        Result<Subcategoria> consultarPorClave(string clave);
        Result<Subcategoria> consultarPorDescripcion(string descripcion);
        Result<Subcategoria> buscarPorId(int id);
        Result<List<Subcategoria>> consultarCatalogoCompleto();
        Result<int> guardar(Subcategoria sub);
        Result<int> actualizar(Subcategoria sub);
    }
}
