using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class Respuesta
    {
        public Respuesta(string _mensaje, Object _resultado, bool _exito)
        {
            this.mensaje = _mensaje;
            this.resultado = _resultado;
            this.exito = _exito;
        }

        public string mensaje { get; private set; }
        public Object resultado { get; private set; }
        public bool exito { get; private set; }
    }
}