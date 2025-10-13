using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    /// <summary>
    /// Modelo que contiene el idArticulo, idArticuloAgrupador y la cantidad que se tiene en el grid de punto de venta
    /// </summary>
    public class ArticuloAgrupadorCantidad
    {
        public ArticuloAgrupadorCantidad(int _idArticulo, int _idAgrupadorArticulo, decimal _cantidad) {
            idArticulo = _idArticulo;
            idAgrupadorArticulo = _idAgrupadorArticulo;
            cantidad = _cantidad;
        }
        public int idArticulo { get; private set; }
        public int idAgrupadorArticulo { get; private set; }
        public decimal cantidad { get; private set; }
    }
}
