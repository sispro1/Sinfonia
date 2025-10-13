using Core.Auxiliares;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using WindowsForms.Auxiliares;

namespace WindowsForms.Modelos
{
    public class OrigenMovimiento
    {
        public OrigenMovimiento(EsquemaMovimientosAlmacen _movimiento, EsquemaSelectorOrigen _selectorOrigen, List<int> _listaArticulos, List<int> _listaOrigenes)
        {
            this.movimiento = _movimiento;
            this.selectorOrigen = _selectorOrigen;
            if (_listaArticulos != null)
                this.listaArticulos.AddRange(_listaArticulos);
            if (_listaOrigenes != null)
                this.listaOrigenes.AddRange(_listaOrigenes);

        }

        public List<int> listaArticulos = new List<int>();
        public List<int> listaOrigenes = new List<int>();
        public EsquemaMovimientosAlmacen movimiento;
        public EsquemaSelectorOrigen selectorOrigen;
    }
}
