using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class ServicioPago
    {
        public int idArticuloPagoServicio { get; set; }

        public string claveproducto { get; set; }
        public string producto { get; set; }

        public decimal Importe { get; set; }
        public decimal Costo { get; set; }
        public string Referencia { get; set; }

        public decimal Total { get; set; }

    }
}
