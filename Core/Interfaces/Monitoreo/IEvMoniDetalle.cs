using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Monitoreo
{
    public interface IEvMoniDetalle
    {
        Result<bool> guardar(int idEvMoni, byte[] imagen);

        Result<List<EvMonDetalle>> obtenerEvidencias(int idEvMoni);
    }
}
