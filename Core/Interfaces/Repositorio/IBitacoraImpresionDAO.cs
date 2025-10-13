using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Repositorio
{
    public interface IBitacoraImpresionDAO
    {
        Result<BitacoraImpresion> consultaPorReferencia(String referencia);
        //Result<int> guardar(BitacoraImpresion bitacora);
        Result<int> actualizar(BitacoraImpresion bitacora);
    }
}
