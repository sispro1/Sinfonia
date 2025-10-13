using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Articulo
{
    public interface IArticuloCodigoEquivalente
    {
        Result<ArticuloCodigoEquivalente> consultarPorIdArticuloEquivalente(int id);
        Result<DataTable> consultarPorIdArticulo(int id);
        Result<ArticuloCodigoEquivalente> consultarPorCodigoEquivalente(string codigoBarras);
        Result<int> guardar(ArticuloCodigoEquivalente artCodEq);
        Result<int> eliminar(int idArticuloEquivalente);
        Result<int> actualizar(ArticuloCodigoEquivalente artCodEq);
        Result<bool> buscaCodigoEnArticulo(string codigoBarras);
    }
}
