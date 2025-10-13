using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace Bitacora.Reflection
{
    class MethodHelper
    {


        [MethodImpl(MethodImplOptions.NoInlining)]
       
        /// <summary>
        /// Método auxiliar para el logger que traéra el método mas cercano al stack trace
        ///  ejemplo
        ///  main():
        ///     doSomething();
        ///         somethingNew();<---- este
        /// 
        /// OJO: se debe tener cuidado y solo utilizar el modo DEBUG ya que Reflection usa mucho recursos
        /// </summary>
        /// <returns></returns>
        public static string GetMyMethodName()
        {
            var st = new StackTrace(new StackFrame(2));
            return st.GetFrame(0).GetMethod().Name;
        } 
    }
}
