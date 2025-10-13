using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class OrdenCompra
    {
        public int id_orden_compra { get; private set; }
        public int id_sucursal { get; private set; }
        public String folio { get; private set; }
        public String observaciones { get; private set; }
        public Decimal subtotal { get; private set; }
        public Decimal total_neto { get; private set; }
        public Decimal? descuento { get; private set; }
        public DateTime fecha_registro { get; private set; }
        public int id_proveedor { get; private set; }
        public DateTime? fecha_cancelado { get; private set; }
        public DateTime fecha_fin_vigencia { get; private set; }
        public String estado { get; private set; }
        public List<OrdenCompraDetalle> articulos { get; private set; }
        public String errores { get; private set; }
        public int id_estado { get; private set; }

        public OrdenCompra( int id_orden_compra, int id_sucursal, String folio, String observaciones, Decimal subtotal, Decimal total_neto,  Decimal? descuento, DateTime fecha_registro,
            int id_proveedor, DateTime? fecha_cancelado, DateTime fecha_fin_vigencia, int id_estado)
        {
            this.id_orden_compra = id_orden_compra;
            this.id_sucursal = id_sucursal;
            this.folio = folio;
            this.observaciones = observaciones;
            this.subtotal = subtotal;
            this.total_neto = total_neto;
            this.descuento = descuento;
            this.fecha_registro = fecha_registro;
            this.id_proveedor = id_proveedor;
            this.fecha_cancelado = fecha_cancelado;
            this.fecha_fin_vigencia = fecha_fin_vigencia;
            this.id_estado = id_estado;
        }
        public OrdenCompra(int id_orden_compra, int id_sucursal, String folio, String observaciones, Decimal subtotal, Decimal total_neto, Decimal? descuento, DateTime fecha_registro,
            int id_proveedor, DateTime? fecha_cancelado, DateTime fecha_fin_vigencia, int id_estado, List<OrdenCompraDetalle> articulos)
        {
            this.id_orden_compra = id_orden_compra;
            this.id_sucursal = id_sucursal;
            this.folio = folio;
            this.observaciones = observaciones;
            this.subtotal = subtotal;
            this.total_neto = total_neto;
            this.descuento = descuento;
            this.fecha_registro = fecha_registro;
            this.id_proveedor = id_proveedor;
            this.fecha_cancelado = fecha_cancelado;
            this.fecha_fin_vigencia = fecha_fin_vigencia;
            this.id_estado = id_estado;
            this.articulos = articulos;
        }

        public OrdenCompra(int id_sucursal, String folio, String observaciones, Decimal subtotal, Decimal total_neto, Decimal? descuento,
            int id_proveedor, DateTime fecha_fin_vigencia, int id_estado, List <OrdenCompraDetalle> articulos):this(0, id_sucursal, folio, observaciones, subtotal, total_neto,  descuento, DateTime.Now,
            id_proveedor, null, fecha_fin_vigencia, id_estado, articulos)
        {
        }

        public OrdenCompra(String errores){
            this.errores = errores;
        }

        public bool isSuccess(){
            return string.IsNullOrWhiteSpace(errores);
        }
    }
}
