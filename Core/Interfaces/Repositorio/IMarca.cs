using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Repositorio
{
    public interface IMarca
    {
        Result<Marca> consultarPorClave(string clave);
        Result<Marca> consultarPorDescripcion(string descripcion);
        Result<Marca> buscarPorId(int id);
        Result<List<Marca>> consultarCatalogoCompleto();
        Result<int> guardar(Marca marca);
        Result<int> actualizar(Marca marca, int idMarca);
    }
}
