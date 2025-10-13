using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Logger
{
    public interface ILoggerSinfonia
    {
        void LogMessage(string error);

        void LogMessageWithArgs(string error, params object[] objectsToBeLogged);

        void LogException(string error, Exception ex, params object[] objectsToBeLogged);

    }
}
