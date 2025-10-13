using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class UltimoArticuloAgregado
    {
        public ArticuloPuntoVenta articulo { get; set; }
        public bool esEdicion { get; set; }
        public decimal cantidadOriginal { get; set; }
    }
}
