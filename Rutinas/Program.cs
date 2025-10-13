using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Rutinas.Service;

namespace Rutinas
{
    public class Program
    {
        static int Main(string[] args)
        {
            

            Console.WriteLine("--------------------------");

            Console.WriteLine("Starting service ...");

            SinfoniaServiceHostConfiguration.Configure();

            Console.WriteLine("Stoping  service ...");

            Console.WriteLine("--------------------------");

            return 0;
        }
    }
}
