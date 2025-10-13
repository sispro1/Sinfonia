using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Modelos;

namespace Core.Interfaces.Repositorio
{
    public interface ICliente
    {
        Result<Cliente> consultarPorNombre(string nombre);
        Result<Cliente> consultarPorId(int id);
        Result<List<Cliente>> consultarCatalogoCompleto();
        Result<int> guardar(Cliente cliente);
        Result<int> actualizar(Cliente cliente);
        Result<Cliente> consultarPorIdFacturacion(int id);
    }
}
