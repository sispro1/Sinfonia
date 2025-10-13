using System;
using System.Collections.Generic;

namespace Reportes
{
    class DatosCompras
    {
        public string row { get; set; }
        public string fecha { get; set; }
        public string hora { get; set; }
        public string folio { get; set; }
        public string factura { get; set; }
        public string referencia { get; set; }
        public string claveProv { get; set; }
        public string nomProv { get; set; }
        public decimal ImpNeto { get; set; }
        public string HoraBit { get; set; }
        public decimal ImpFact { get; set; }
        public string Obs { get; set; }
    }
}