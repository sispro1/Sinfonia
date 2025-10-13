using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Repositorio
{
    public interface ICategoriaRepositorio
    {
        Result<Categoria> consultarPorClave(string clave);
        Result<Categoria> consultarPorDescripcion(string descripcion);
        Result<Categoria> consultarPorId(int id);
        Result<List<Categoria>> consultarCatalogoCompleto();
        Result<int> guardar(Categoria categoria);
        Result<int> actualizar(Categoria categoria, int idCategoria);
    }
}
