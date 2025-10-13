using System;

namespace Core.Modelos
{
    public class FormatoRetiro
    {
        public int noCaja { get; set; }
        public String folio { get; set; }
        public String fecha { get; set; }
        public String hora { get; set; }
        public String monto { get; set; }
        public decimal importe { get; set; }
    }
}