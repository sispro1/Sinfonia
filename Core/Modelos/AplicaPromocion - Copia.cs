using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class ArticulosPromoTiempo
    {
        public decimal precioUnitario { get; set; }
        public decimal precioMayoreo { get; set; }

        public int esMayoreoRegalo { get; set; }

        public bool esMayoreo { get; set; }

        public decimal relacionVenta { get; set; }

        public DateTime vigenciaInicio { get; set; }

        public int idPromocion { get;  set; }
        public string claveArticulo { get;  set; }

        public string Articulo { get; set; }
        public string umCompre { get; set; }

        public int cantidadEntregar { get; set; }

        public decimal cantidadPromo { get; set; }

        public decimal cantidadComprada { get; set; }

        public decimal cantidadRestante { get; set; }


        public DateTime vigencia { get; set; }

        public string claveRegalada { get; set; }
        public string Regalo { get; set; }
        public string umRegalo { get; set; }
        public decimal cantRegalo { get; set; }

    }
}
