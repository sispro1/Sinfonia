using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class Regimenfiscal
    {
        public Regimenfiscal(int _idRegimen, bool _activo, String _descripcion, String _claveSAT)
        {
            this.idRegimen = _idRegimen;
            this.activo = _activo;
            this.descripcion = _descripcion;
            this.claveSAT = _claveSAT;
        }

        public Regimenfiscal(int _idRegimen, String _descripcion)
        {
            this.idRegimen = _idRegimen;
            this.descripcion = _descripcion;
        }

        public int idRegimen { get; private set; }
        public bool activo { get; private set; }
        public String descripcion { get; private set; }
        public String claveSAT { get; private set; }
    }
}
