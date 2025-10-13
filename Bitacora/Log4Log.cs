using Bitacora.Reflection;
using Core.Interfaces.Logger;
using log4net;
using log4net.Appender;
using log4net.Core;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;

namespace Bitacora
{
    public class Log4Log:ILoggerSinfonia
    {

        static Log4Log() {

            // Cargando archivo -logSinfonia.log-
            // Este archivo deberá estar sobre el proyecto en el cual se haga referencia
            log4net.Config.XmlConfigurator.Configure(configFile: 
                new System.IO.FileInfo("logSinfonia.config"));
                                  

            //Obtenemos el id de la caja para poder guardarlo
            try
            {
                var id_caja = ConfigurationManager.AppSettings["Caja"];
                log4net.LogicalThreadContext.Properties["id_caja"] = "1";
            }
            catch (Exception){
                _Logger.Debug("No existe la propiedad para obtener la caja");
                log4net.LogicalThreadContext.Properties["id_caja"] = "error";
            }
        }

        
       private static readonly ILog _Logger =
            LogManager.GetLogger(typeof(Log4Log));
        
        private static readonly Log4Log _INSTANCE = 
            new Log4Log();

        public void LogMessage(string error)
        {
            var method = MethodHelper.GetMyMethodName();
            _Logger.Debug(error);
        }

        public void LogMessageWithArgs(string error, params object[] objectsToBeLogged)
        {
            _Logger.Debug(error);
        }

        public void LogException(string error, Exception ex, params object[] objectsToBeLogged)
        {
            _Logger.Debug(error, ex);
        }

        public static ILoggerSinfonia GetInstance() {
            return _INSTANCE;
        }

    }
}
