using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class ArchivoArticulo
    {
        public String ClaveArticulo  { get; set; }
        public uint Consecutivo  { get; set; }
        public decimal Cantidad  { get; set; }
        public Decimal CostoUnitario  { get; set; }
        public String DescripcionUnidadMedida  { get; set; }
        public Decimal? Descuento  { get; set; }
        public Decimal Importe  { get; set; }
        public Decimal? Iva  { get; set; }
        public Decimal? Ieps  { get; set; }

    }
}
