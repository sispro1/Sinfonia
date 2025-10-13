using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeneradorFormatos.MovimientosAlmacen
{
    public class FormatoCompra
    {
        /// <summary>
        /// Modelo del detalle del movimiento de almacen 
        /// </summary>
        public FormatoMovimientoAlmacenDetalle detalle { get; set; }
        /// <summary>
        /// Calculo del IEPS del articulo
        /// </summary>
        public Decimal iepsArt { get; set; }
        /// <summary>
        /// Calculo del IVA del articulo
        /// </summary>
        public Decimal ivaArt { get; set; }
        /// <summary>
        /// Calculo del costo Neto (costo unitario  + IVA + IEPS)
        /// </summary>
        public Decimal CostoNeto { get; set; }
        /// <summary>
        /// Calculo del precio por mayoreo (costo neto * utilidad mayoreo)
        /// </summary>
        public Decimal precioMayoreo { get; set; }
        /// <summary>
        /// Calculo del precio de super (Costo neto * utilidad Super)
        /// </summary>
        public Decimal precioSuper { get; set; }
        public String valido { get; set; }

        public FormatoCompra(FormatoMovimientoAlmacenDetalle detalle)
        {
            this.detalle = detalle;
            this.CostoNeto = detalle.subTotal + detalle.iva + detalle.ieps;
            this.valido = detalle.precioMayoreo < detalle.precio ? "X" : "";
        }

    }
}
