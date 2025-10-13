using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Repositorio
{
    public interface IImpuestoRespositorio
    {
        Result<Impuesto> consultarPorDescripcion(string descripcion);
        Result<Impuesto> consultarPorId(int id);
        Result<List<Impuesto>> consultarCatalogoCompleto();
        Result<int> guardar(Impuesto impuesto);
        Result<int> actualizar(Impuesto impuesto);
        Result<bool> existeDescripcion(string descripcion);
    }
}
