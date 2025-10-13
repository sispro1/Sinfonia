using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Repositorio
{
    public interface IBancoABC
    {
        Result<Banco> consultarPorDescripcion(string descripcion);
        Result<Banco> buscarPorId(int id);
        Result<List<Banco>> consultarCatalogoCompleto();
        Result<int> guardar(Banco banco);
        Result<int> actualizar(Banco banco);
    }
}
