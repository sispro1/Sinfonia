using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class Estado
    {
        public Estado(int _idEstado, String _abreviacion, String _nombre, String _claveSAT)
        {
            this.idEstado = _idEstado;
            this.abreviacion = _abreviacion;
            this.nombre = _nombre;
            this.claveSAT = _claveSAT;
        }

        public int idEstado { get; private set; }
        public String abreviacion { get; private set; }
        public String nombre { get; private set; }
        public String claveSAT { get; private set; }
    }
}
