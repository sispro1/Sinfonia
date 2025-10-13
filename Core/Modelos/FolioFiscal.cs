using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class FolioFiscal
    {
        public int id { get; private set; }
        public DateTime fechaRegistro { get; private set; }
        public string rfc { get; private set; }
        public string  folioFiscal { get; private set; }
        public int importe { get; private set; }
        public bool registrada { get; private set; }

        public FolioFiscal(int _id, DateTime _fechaRegistro, string _rfc, string _folioFiscal, bool _registrada) {
            this.id = _id;
            this.fechaRegistro = _fechaRegistro;
            this.rfc = _rfc;
            this.folioFiscal = _folioFiscal;
            this.registrada = _registrada;
        }
    }
}
