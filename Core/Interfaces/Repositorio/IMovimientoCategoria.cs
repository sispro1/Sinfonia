using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Repositorio
{
    public interface IMovimientoCategoria
    {
        Result<List<MovAlmCat>> consultarPorClave(int idMovTipo);
       
    }
}
