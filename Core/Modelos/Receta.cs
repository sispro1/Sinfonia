using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class Receta
    {
        public Receta(string _folio, string _cedulaProfesional, string _observaciones) {
            this.folio = _folio;
            this.cedulaProfesional = _cedulaProfesional;
            this.observaciones = _observaciones;
        }
        public string folio { get; private set; }
        public string cedulaProfesional { get; private set; }
        public string observaciones { get; private set; }
    }
}
