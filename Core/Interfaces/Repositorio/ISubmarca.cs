using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Repositorio
{
    public interface ISubmarca
    {
        Result<Submarca> consultarPorClave(string clave);
        Result<Submarca> consultarPorDescripcion(string descripcion);
        Result<Submarca> consultarPorId(int id);
        Result<List<Submarca>> consultarCatalogoCompleto();
        Result<int> guardar(Submarca submarca);
        Result<int> actualizar(Submarca submarca, int idSubMarca);
        Result<List<Submarca>> consultaPorMarca(int idMarca);
    }
}
