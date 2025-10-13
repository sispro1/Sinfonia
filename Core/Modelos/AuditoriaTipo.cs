using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class AuditoriaTipo
    {
        public AuditoriaTipo(int _idAuditoriaTipo, String _descripcion)
        {
            idAuditoriaTipo = _idAuditoriaTipo;
            descripcion = _descripcion;
        }
        public int idAuditoriaTipo { get; private set; }
        public String descripcion { get; private set; }
    }
}
