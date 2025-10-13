using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class PretransferenciaDetalle
    {
        public int id_pretransferencia_detalle { get; private set; }
        public int id_pretransferencia { get; private set; }
        public int id_articulo { get; private set; }
        public int consecutivo { get; private set; }
        public Decimal cantidad { get; private set; }
        public Decimal costo_unitario { get; private set; }
        public int id_unidad_medida { get; private set; }
        public Decimal? descuento { get; private set; }
        public Decimal importe { get; private set; }
        public string clave { get; private set; }


        public PretransferenciaDetalle(int id_pretransferencia_detalle, int id_pretransferencia, int id_articulo, int consecutivo, Decimal cantidad, Decimal costo_unitario, int id_unidad_medida,
            Decimal? descuento, Decimal importe)
        {
            this.id_pretransferencia_detalle = id_pretransferencia_detalle;
            this.id_pretransferencia = id_pretransferencia_detalle;
            this.id_articulo = id_articulo;
            this.consecutivo = consecutivo;
            this.cantidad = cantidad;
            this.costo_unitario = costo_unitario;
            this.id_unidad_medida = id_unidad_medida;
            this.descuento = descuento;
            this.importe = importe;
        }
        public PretransferenciaDetalle(int id_pretransferencia_detalle, int id_pretransferencia, string clave, int consecutivo, Decimal cantidad, Decimal costo_unitario, int id_unidad_medida,
          Decimal? descuento, Decimal importe)
        {
            this.id_pretransferencia_detalle = id_pretransferencia_detalle;
            this.id_pretransferencia = id_pretransferencia_detalle;
            this.clave = clave;
            this.consecutivo = consecutivo;
            this.cantidad = cantidad;
            this.costo_unitario = costo_unitario;
            this.id_unidad_medida = id_unidad_medida;
            this.descuento = descuento;
            this.importe = importe;
        }

        public void setIdPretransferencia(int id)
        {
            this.id_pretransferencia = id;
        }

        public void setIdPretransferenciaDetalle(int id)
        {
            this.id_pretransferencia_detalle = id;
        }
    }
}
