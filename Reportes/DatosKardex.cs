using System;
using System.Collections.Generic;

namespace Reportes
{
    class DatosKardex
    {
        public string fecha { get; set; }
        public string hora { get; set; }
        public string tipo { get; set; }
        public string articulo { get; set; }
        public string almacen { get; set; }
        public string folio { get; set; }
        public string referencia { get; set; }
        public string observaciones { get; set; }
        public decimal cantidad { get; set; }
        public string unidad { get; set; }
        public string existencia { get; set; }
        public string usuario { get; set; }

        public decimal PrecioUnitario { get; set; }
        public decimal valor { get; set; }
    }
}