using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class ArticuloSucursalMayoreo
    {
        public int idArticuloSucursalMayoreo { get; private set; }
        public int idArticulo { get; private set; }
        public int idSucursal { get; private set; }

        public ArticuloSucursalMayoreo(int idArticuloSucursalMayoreo, int idArticulo, int idSucursal)
        {
            this.idArticuloSucursalMayoreo = idArticuloSucursalMayoreo;
            this.idArticulo = idArticulo;
            this.idSucursal = idSucursal;
        }
    }
}
