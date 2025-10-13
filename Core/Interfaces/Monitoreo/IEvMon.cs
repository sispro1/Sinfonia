using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Monitoreo
{
    public interface IEvMon
    {
        Result<int> iniciarEvMon(EvMon evMon);
        Result<bool> finalizarEvMon(int idEvMon);
        Result<List<EvMon>> obtenerListaConFiltros(int idModulo, int idCaja, DateTime fechaInicio, DateTime fechaFin);

        Result<bool> eliminarMonitoreosPorMaxDias(int idSucursal, string origen);
    }
}
