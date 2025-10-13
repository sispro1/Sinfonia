using Bitacora;
using Core.Interfaces.Logger;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Repositorio.ServiceLocator
{
    /// <summary>
    /// Esta clase servirá un service locator para poder pedir una sola vez el Logger
    /// Nota: Será mejor cambiar por un framework de inyección de dependencia
    /// </summary>
    public static class ServiceLocator
    {

        private static ILoggerSinfonia _Logger;

        public static ILoggerSinfonia GetLoggerInstance()
        {
            if (_Logger == null) _Logger = Log4Log.GetInstance();
            return _Logger;
        }
    }
}
