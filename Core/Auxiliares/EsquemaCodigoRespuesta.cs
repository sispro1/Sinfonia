using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Recargas.Modelos
{
    public enum EsquemaCodigoRespuesta
    {
        exito = 0,
        pendiente,
        en_proceso,
        fracaso,
        error_general,
        cuenta_invalida,
        request_id_invalido,
        transaccion_invalida,
        request_id_no_encontrado,
        problema_interno,
        llamar_proveedor,
        no_optimo,
        error_recarga
    }
}
