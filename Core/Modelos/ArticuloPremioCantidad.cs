using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class ArticuloPremioCantidad
    {
        public ArticuloPremioCantidad(decimal _premio, decimal _cantidad) {
            this.premio = _premio;
            this.cantidad = _cantidad;
        }

        public ArticuloPremioCantidad()
        {

        }
        public int noOrden { get; set; }
        public decimal premio { get;  set; }
        public decimal cantidad { get;  set; }
    }
}
