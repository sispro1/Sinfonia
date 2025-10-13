using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.CierreBase
{
    public interface ICierreBase
    {
        Result<string> prevalidarCierre();
        Result<string> eliminarOfertas(int config);

        Result<string> eliminarPromociones(int todas);

        Result<string> eliminarBitacoras(int confImpresion, int confAutorizacion);

        Result<string> eliminarOrdenesCompra(int config);

        Result<string> eliminarPretransferencias(int config);
        
        Result<string> eliminarCotizaciones(int config, DateTime fecha);

        Result<string> eliminarPremovimientos();
        
        Result<string> eliminarMovimientos();

        Result<string> eliminarArticulosInactivos(int config);
    }
}
