using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core
{
    public interface IRealizaBusquedaCatalogo
    {
        int buscaElementoPorLista(int catalogo, int campo, string textoCaptura);
    }
}
