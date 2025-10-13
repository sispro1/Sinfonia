using System;
using System.Collections.Generic;

namespace Reportes
{
    class DatosDevCliente
    {
        public string fecha { get; set; }
        public string hora { get; set; }
        public string folio { get; set; }
        public string referencia { get; set; }
        public string clave { get; set; }
        public string descripcion { get; set; }
        public decimal cantidad { get; set; }
        public string unidad { get; set; }
        public decimal subtotal { get; set; }
        public decimal iva { get; set; }
        public decimal ieps { get; set; }
        public decimal Importe { get; set; }
        public string estado { get; set; } 
    }
}