using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class MovimientoAlmacenDetalleArticulo
    {
        public MovimientoAlmacenDetalleArticulo(decimal _relacionCompra, decimal _relacionVenta, string _existenciaActual, decimal _precioVenta, decimal _precioCompra, string _unidadVenta, string _unidadCompra) {
            relacionCompra = _relacionCompra;
            relacionVenta = _relacionVenta;
            existenciaActual = _existenciaActual;
            precioVenta = _precioVenta;
            precioCompra = _precioCompra;
            unidadVenta = _unidadVenta;
            unidadCompra = _unidadCompra;
        }
        public decimal relacionCompra { get; private set; }
        public decimal relacionVenta { get; private set; }
        public string existenciaActual { get; private set; }
        public decimal precioVenta { get; private set; }
        public decimal precioCompra { get; private set; }
        public string unidadVenta { get; private set; }
        public string unidadCompra{get; private set;}
        
    }
}
