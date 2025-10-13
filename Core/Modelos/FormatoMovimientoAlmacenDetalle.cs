using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class FormatoMovimientoAlmacenDetalle
    {
        public String claveArticulo { get; set; }
        public String descripcionArticulo { get; set; }
        public Decimal cantidad { get; set; }
        public String descripcionUnidad { get; set; }
        public Decimal precio { get; set; }
        public Decimal importe { get; set; }
        public Decimal descuento { get; set; }
        public Decimal ieps { get; set; }
        public Decimal iva { get; set; }
        public Decimal utilidadMayoreo { get; set; }
        public Decimal utilidadSuper { get; set; }
        public Decimal relacionVenta { get; set; }
        public Decimal tasaIVA { get; set; }
        public Decimal tasaIeps { get; set; }
        public Decimal precioMayoreo { get; set; }
        public Decimal precioSuper { get; set; }
        public Decimal subTotal { get; set; }

    }
}
