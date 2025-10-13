using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class ArticuloPrecioCantidad
    {
        public ArticuloPrecioCantidad(decimal _precio, decimal _cantidad) {
            this.precio = _precio;
            this.cantidad = _cantidad;
        }
        public decimal precio { get; private set; }
        public decimal cantidad { get; private set; }
    }
}
