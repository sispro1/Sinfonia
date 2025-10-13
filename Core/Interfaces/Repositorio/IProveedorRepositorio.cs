using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Repositorio
{
    public interface IProveedorRepositorio
    {
        Result<Proveedor> consultarPorClave(string clave);
        Result<Proveedor> consultarPorNombre(string nombre);
        Result<Proveedor> consultarPorId(int id);
        Result<List<Proveedor>> consultarCatalogoCompleto();
        Result<int> guardar(Proveedor proveedor);
        Result<int> actualizar(Proveedor proveedor);
    }
}
