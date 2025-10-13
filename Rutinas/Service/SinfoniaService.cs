using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Rutinas.Service.Timers;

namespace Rutinas.Service
{
    class SinfoniaService
    {

        public void onStart() {
            Console.WriteLine("on Start");
            var testTimer = new TestTimer();
            testTimer.startTimer();
        }

        public void onPause()
        {
            Console.WriteLine("on Start");
        }

        public void onStop() {
            Console.WriteLine("on Stop");
        }

        public void onShutDown()
        {
            Console.WriteLine("on Start");
        }
    }
}
