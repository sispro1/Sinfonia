using System;
using System.Collections.Generic;

namespace Reportes
{
    class DatosMovAuditores
    {
        public string fecha { get; set; }
        public string hora { get; set; }
        public string auditor { get; set; }
        public string movimiento { get; set; }
        public string folio { get; set; }
        public string observaciones { get; set; }
        public string almacen { get; set; }
        public string familia { get; set; }
        public string linea { get; set; }
        public string articulo { get; set; }
        public string descr { get; set; }
        public decimal cantidad { get; set; }
        public string unidad { get; set; }
        public decimal costo { get; set; }
        public decimal total { get; set; }
    }
}