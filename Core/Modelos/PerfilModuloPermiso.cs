using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class PerfilModuloPermiso
    {
        public PerfilModuloPermiso(int _idModulo, string _nombreModulo, int _idPermiso, string _nombrePermiso, int _tipo) {
            idModulo = _idModulo;
            nombreModulo = _nombreModulo;
            idPermiso = _idPermiso;
            nombrePermiso = _nombrePermiso;
            tipo = _tipo;
        }

        public int idPerfilModuloPermiso { get; private set; }
        public int idModulo { get; private set; }
        public string nombreModulo { get; private set; }
        public int idPermiso { get; private set; }
        public string nombrePermiso { get; private set; }
        public int tipo { get; private set; }
    }
}
