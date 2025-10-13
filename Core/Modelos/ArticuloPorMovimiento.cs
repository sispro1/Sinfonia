using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class ArticuloPorMovimiento
    {
        public ArticuloPorMovimiento(int _idMovimiento, int _idArticulo) {
            idMovimiento = _idMovimiento;
            idArticulo = _idArticulo;
        }
        public int idMovimiento { get; private set; }
        public int idArticulo { get; private set; }
    }
}
