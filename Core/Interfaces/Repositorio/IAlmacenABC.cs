using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Repositorio
{
    public interface IAlmacenABC
    {
        Result<Almacen> consultarPorClave(string clave);
        Result<Almacen> consultarPorDescripcion(string descripcion);
        Result<Almacen> consultarPorId(int id);
        Result<List<Almacen>> consultarCatalogoCompleto();
        Result<int> guardar(Almacen almacen);
        Result<int> actualizar(Almacen almacen, int idAlmacen);
        Result<List<Almacen>> consultarPorSucursal(int id);
        Result<List<Almacen>> consultarPorSucursalTipoCaja(int idSucursal, int idTipoCaja);
        Result<Almacen> consultarPorCaja(int idCaja);
        Result<Almacen> consultarAlmacenSuperSucursal(int idSucursal);
    }
}
