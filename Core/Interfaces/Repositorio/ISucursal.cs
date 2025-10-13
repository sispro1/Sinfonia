using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Repositorio
{
    public interface ISucursal
    {
        Result<Sucursal> consultarPorClave(string clave);
        Result<Sucursal> consultarPorDescripcion(string descripcion);
        Result<Sucursal> consultarPorId(int id);
        Result<List<Sucursal>> consultarCatalogoCompleto();
        Result<int> guardar(Sucursal sucursal);
        Result<int> actualizar(Sucursal sucursal);
    }
}
