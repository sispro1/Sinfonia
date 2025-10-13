using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Auxiliares
{
    public enum EsquemaCapturaResultado
    {
        SUCCESS,
        ERROR,
        ERROR_RECOVERABLE,
        RETRY,
        ERROR_NOT_RECOVERABLE
    }
}
