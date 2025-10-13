using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Repositorio
{
    public interface ILineaNegocioABC
    {
        Result<LineaNegocio> consultarPorClave(string clave);
        Result<LineaNegocio> consultarPorDescripcion(string descripcion);
        Result<LineaNegocio> buscarPorId(int id);
        Result<List<LineaNegocio>> consultarCatalogoCompleto();
        Result<int> guardar(LineaNegocio ln);
        Result<int> actualizar(LineaNegocio ln, int idLN);
    }
}
