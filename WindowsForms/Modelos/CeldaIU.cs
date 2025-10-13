using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace WindowsForms.Modelos
{
    public class CeldaIU
    {
        public CeldaIU(int _x, int _y, int _numColumnas, int _numFilas) {
            x = _x;
            y = _y;
            numColumnas = _numColumnas;
            numFilas = _numFilas;
        }
        public int x { get; private set; }
        public int y { get; private set; }
        public int numColumnas { get; private set; }
        public int numFilas { get; private set; }
    }
}
