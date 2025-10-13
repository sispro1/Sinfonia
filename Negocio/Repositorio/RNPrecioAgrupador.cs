using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Modelos;

namespace Negocio.Repositorio
{
    public class RNPrecioAgrupador
    {
        public static bool precioAgrupadorValido(List<PrecioAgrupador> lista, PrecioAgrupador pa){
            int i;
            for (i = 0; i < lista.Count; i++) {
                if (lista[i].nivelPrecio == pa.nivelPrecio) {
                    if (lista.Count > 1)
                        if (i == 0)
                            if (pa.cantidad < lista[i + 1].cantidad)
                                return true;
                            else
                                return false;
                        else if (i == (lista.Count - 1))
                            if (pa.cantidad > lista[i - 1].cantidad)
                                return true;
                            else
                                return false;
                        else
                            if (pa.cantidad > lista[i - 1].cantidad && pa.cantidad < lista[i + 1].cantidad)
                                return true;
                            else
                                return false;
                    else
                        return true;
                }
            }
            if (lista.Count > 0)
                if (pa.cantidad > lista[i - 1].cantidad)
                    return true;
                else
                    return false;
            else
                return true;
        }
    }
}
