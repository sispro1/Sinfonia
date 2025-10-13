using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class OrdenCompraDetalle
    {
        public int id_orden_compra_detalle { get; private set; }
        public int id_orden_compra { get; private set; }
        public int id_articulo { get; private set; }
        public int consecutivo { get; private set; }
        public Decimal cantidad { get; private set; }
        public Decimal costo_unitario { get; private set; }
        public int id_unidad_medida { get; private set; }
        public Decimal? descuento { get; private set; }
        public Decimal importe { get; private set; }
        public bool ingresado { get; private set; }
        public int id_compra { get; private set; }

        public OrdenCompraDetalle(int id_orden_compra_detalle,
         int id_orden_compra,
         int id_articulo,
         int consecutivo,
         Decimal cantidad,
         Decimal costo_unitario,
         int id_unidad_medida,
         Decimal? descuento,
         Decimal importe,
         bool ingresado,
         int id_compra)
        {
            this.id_orden_compra_detalle = id_orden_compra_detalle;
            this.id_orden_compra = id_orden_compra;
            this.id_articulo = id_articulo;
            this.consecutivo = consecutivo;
            this.cantidad = cantidad;
            this.costo_unitario = costo_unitario;
            this.id_unidad_medida = id_unidad_medida;
            this.descuento = descuento;
            this.importe = importe;
            this.ingresado = ingresado;
            this.id_compra = id_compra;
        }

        public void setIdOrdenCompra(int id)
        {
            this.id_orden_compra = id;
        }

        public void setIdOrdenCompraDetalle(int id)
        {
            this.id_orden_compra_detalle = id;
        }
    }
}