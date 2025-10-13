using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Timers;

namespace Rutinas.Service.Timers
{
    class TestTimer
    {
        private Timer _timer;
        public TestTimer() {

            var tenSeconds = 10000;
            _timer = new Timer(tenSeconds)
            {
                AutoReset = true
            };

            

        }

        internal void startTimer(){
            _timer.Elapsed += execute;
            _timer.Start();
        }
        void execute(object sender, ElapsedEventArgs e)
        {
            using (var streamWriter = new StreamWriter(@"C:\Borrar\test_timer.txt",true,Encoding.UTF8))
            {
                streamWriter.WriteLine("Execute in {0}", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"));    
            }
        }

    }
}
