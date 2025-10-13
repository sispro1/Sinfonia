using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class MovimientoAlmacenTotales
    {
        public MovimientoAlmacenTotales(decimal _totalArticulos, decimal _totalCantidad, decimal _subtotal, decimal _iva, decimal _ieps, decimal _descuento, decimal _total)
        {
            totalArticulos = _totalArticulos;
            totalCantidad = _totalCantidad;
            subtotal = _subtotal;
            iva = _iva;
            ieps = _ieps;
            descuento = _descuento;
            total = _total;
        }
        public decimal totalArticulos { get; private set; }
        public decimal totalCantidad { get; private set; }
        public decimal subtotal { get; private set; }
        public decimal iva { get; private set; }
        public decimal ieps { get; private set; }
        public decimal descuento { get; private set; }
        public decimal total { get; private set; }
    }
}
