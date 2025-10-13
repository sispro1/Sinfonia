using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Articulo
{
    public interface ICodigo
    {
        Result<bool> buscaCodigoEnArticulo(string codigoBarras);
        Result<bool> buscaCodigoEnEquivalente(string codigoBarras);
        Result<bool> buscaCodigoEnArticuloYEquivalente(string codigoBarras);
    }
}
