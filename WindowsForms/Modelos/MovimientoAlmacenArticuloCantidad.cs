using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace WindowsForms.Modelos
{
    class MovimientoAlmacenArticuloCantidad
    {
        public MovimientoAlmacenArticuloCantidad(int _idArticulo, decimal _cantidadInicial) {
            this.idArticulo = _idArticulo;
            this.cantidadInicial = _cantidadInicial;
        }
        public int idArticulo { get; private set; }
        public decimal cantidadInicial { get; private set; }
    }
}
