using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class PermisoVerMovAlmacen
    {
        public PermisoVerMovAlmacen(int _idModulo, int _idMovimiento, bool _tienePermiso) {
            this.idModulo = _idModulo;
            this.idMovimiento = _idMovimiento;
            this.tienePermiso = _tienePermiso;
        }
        public int idModulo { get; private set; }
        public int idMovimiento { get; private set; }
        public bool tienePermiso { get; private set; }
    }
}
