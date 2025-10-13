using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Auxiliares
{
    public enum EsquemaMovimientoCajaConcepto
    {
        HabilitarConBillete = 1,
        HabilitarConMorralla,
        Cierre,
        IncrementoConBillete,
        IncrementoConMorralla,
        IncrementoPorCierre,
        Venta,
        RetiroDeBillete,
        RetiroDeMorralla,
        RetiroPorCambio,
        ManiobraBilletes =50,
        ManiobraMorralla=51
    }
}