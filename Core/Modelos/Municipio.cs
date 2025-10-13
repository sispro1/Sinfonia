using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class Municipio
    {
        public Municipio(int _idMunicipio, int _idEstado, String _nombre, String _claveSAT)
        {
            this.idMunicipio = _idMunicipio;
            this.idEstado = _idEstado;
            this.nombre = _nombre;
            this.claveSAT = _claveSAT;
        }

        public int idMunicipio { get; private set; }
        public int idEstado { get; private set; }
        public String nombre { get; private set; }
        public String claveSAT { get; private set; }
    }
}
