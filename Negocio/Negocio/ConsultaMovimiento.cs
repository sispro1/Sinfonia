using Core.Auxiliares;
using Core.Interfaces.MovimientoAlmacen;
using Core.Modelos;
using Repositorio.MovimientosAlmacen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Negocio.Negocio
{
    public class ConsultaMovimiento
    {
        static IMovimientoAlmacenEncabezado iMovimiento = new DAOMovimientosAlmacenEncabezado();
        public static MovimientoAlmacenEncabezado consultaPorFolioYTipo(String folio, EsquemaMovimientosAlmacen tipo){
            Result<MovimientoAlmacenEncabezado> res = iMovimiento.consultarInformacionPorFolioYTipo(folio,(int)tipo);
            if (res.isSuccess())
            {
                return res.getResult();
            }
            else
            {
                return null;
            }
        }
    }
}
