using Core.Auxiliares;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsForms.Auxiliares
{
    public class FormsMonitoreablesIndependientes
    {
        public static bool monitorearDesdeInicio(string nombreModulo) {
            return !(nombreModulo == "WFArticuloOferta"
                    || nombreModulo == "WFArticuloProveedor"
                    || nombreModulo == "WFArticuloExistencia"
                    || nombreModulo == "WFCodigoEquivalente"
                    || nombreModulo == "WFArticuloAdicionales"
                    || nombreModulo == "WFMovimientoAlmacen"
                    || nombreModulo == "WFAjusteCaja"
                    || nombreModulo == "WFPuntoDeVenta");
        }
    }
}
