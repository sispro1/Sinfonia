using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Topshelf;

namespace Rutinas.Service
{
    static class SinfoniaServiceHostConfiguration
    {

        internal static void Configure() {

            HostFactory.Run(configure =>
            {
                configure.Service<SinfoniaService>(service =>
                {
                    service.ConstructUsing(() => new SinfoniaService());
                    service.WhenStarted(sinfoniaService => sinfoniaService.onStart());
                    service.WhenStopped(sinfoniaService => sinfoniaService.onStop());
                    service.WhenShutdown(sinfoniaService => sinfoniaService.onShutDown());
                    
                });

                configure.RunAsLocalSystem();

                configure.SetDescription("Sinfonia Service");
                configure.SetDisplayName("SinfoniaService");
                configure.SetServiceName("SinfoniaService");
                

            }); 

        }

    }
}
