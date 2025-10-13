using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class CFDI
    {
        public CFDI(int _idCFDI, bool _activo, String _descripcion, String _claveSAT)
        {
            this.idCFDI = _idCFDI;
            this.activo = _activo;
            this.descripcion = _descripcion;
            this.claveSAT = _claveSAT;
        }

        public CFDI(int _idCFDI, String _descripcion)
        {
            this.idCFDI = _idCFDI;
            this.descripcion = _descripcion;
        }

        public int idCFDI { get; private set; }
        public bool activo { get; private set; }
        public String descripcion { get; private set; }
        public String claveSAT { get; private set; }
    }
}
