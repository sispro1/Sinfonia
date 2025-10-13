using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class Colonia
    {
        public Colonia(int _idColonia, int _idCP, String _nombre, String _claveSAT ) {
            this.idColonia = _idColonia;
            this.idCP = _idCP;
            this.nombre = _nombre;
            this.claveSAT = _claveSAT;
        }

        public Colonia(int _idColonia, String _nombre)
        {
            this.idColonia = _idColonia;
            this.nombre = _nombre;
        }

        public int idColonia { get; private set; }
        public int idCP { get; private set; }
        public String nombre { get; private set; }
        public String claveSAT { get; private set; }
    }
}
