using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class TotalesPV
    {
        public TotalesPV(decimal _totalIVA, decimal _totalIEPS, decimal _total, decimal _pagado, decimal _cambio, int _totalUnidadArticulos, int _totalCantidadArticulos)
        {
            this.totalIVA = _totalIVA;
            this.totalIEPS = _totalIEPS;
            this.total = _total;
            this.pagado = _pagado;
            this.cambio = _cambio;
            this.totalUnidadArticulos = _totalUnidadArticulos;
            this.totalCantidadArticulos = _totalCantidadArticulos;
        }
        public TotalesPV() { }
        public decimal totalIVA { get; set; }
        public decimal totalIEPS { get; set; }
        public decimal total { get; set; }
        public decimal pagado { get; set; }
        public decimal cambio { get; set; }
        public decimal totalUnidadArticulos { get; set; }
        public int totalCantidadArticulos { get; set; }
        public decimal subtotal { get; set; }
        public decimal descuento { get; set; }
        public decimal totalIU { get; set; }
    }
}
