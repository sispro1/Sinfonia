using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace Core.Modelos
{
    public class ArticulosGanaGana
    {

        public int idArticulo { get; set; }
        public decimal cantidadMayoreo { get; set; }

    }

    public class CodigoBarraCliente
    {
        public int idCodigo { get; set; }
        public string Cupon { get; set; }

        public string Tipo { get; set; }

        public string Clave { get; set; }


        public DateTime Vigencia { get; set; }
        public int idCliente { get; set; }
        public bool usado { get; set; }

        public bool vigente { get; set; }
    }

}
