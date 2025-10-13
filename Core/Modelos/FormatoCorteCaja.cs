using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class FormatoCorteCaja
    {
        public string sucursal { get; private set; }
        public string noCaja { get; private set; }
        public string cajero { get; private set; }
        public string autorizo { get; private set; }
        public List<ResumenCorte> lstResumenes { get; private set; }
        public bool esReimpresion { get; private set; }
        public FormatoCorteCaja(string _sucursal, string _noCaja, string _cajero, string _autorizo, List<ResumenCorte> _lstResumenes, bool _esReimpresion)
        {
            this.sucursal = _sucursal;
            this.noCaja = _noCaja;
            this.cajero = _cajero;
            this.autorizo = _autorizo;
            this.lstResumenes = _lstResumenes;
            this.esReimpresion = _esReimpresion;
        }
    }
}
