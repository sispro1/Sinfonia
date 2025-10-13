using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Modelos;

namespace Core.Interfaces.Repositorio
{
    public interface IFormaDePagoRepositorio
    {
        Result<FormaDePago> consultarPorDescripcion(string descripcion);
        Result<FormaDePago> consultarPorId(int id);
        Result<List<FormaDePago>> consultarCatalogoCompleto();
        Result<int> guardar(FormaDePago formaPago);
        Result<int> actualizar(FormaDePago formaPago);
    }
}

