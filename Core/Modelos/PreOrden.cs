using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{

    public class PreOrdenes

    {

        public List<PreOrden> PreOrdenC = new List<PreOrden>();

        public List<PreOrdenT> PreOrdenT = new List<PreOrdenT>();

    }

    public class PreOrden
    {
        public int idPreOrden { get; set; }

        public String folio { get; set; }
        public String Proveedor { get; set; }
        public DateTime fecha { get; set; }
        //public List<OrdenCompraDetalle> articulos { get; private set; }
        //public String errores { get; private set; }
        //public int id_estado { get; private set; }

        public PreOrden()
        {

        }
        //public PreOrden(int id_orden_compra, int id_sucursal, String folio, String observaciones, Decimal subtotal, Decimal total_neto, Decimal? descuento, DateTime fecha_registro,
        //    int id_proveedor, DateTime? fecha_cancelado, DateTime fecha_fin_vigencia, int id_estado, List<OrdenCompraDetalle> articulos)
        //{
        //    this.id_orden_compra = id_orden_compra;
        //    this.id_sucursal = id_sucursal;
        //    this.folio = folio;
        //    this.observaciones = observaciones;
        //    this.subtotal = subtotal;
        //    this.total_neto = total_neto;
        //    this.descuento = descuento;
        //    this.fecha_registro = fecha_registro;
        //    this.id_proveedor = id_proveedor;
        //    this.fecha_cancelado = fecha_cancelado;
        //    this.fecha_fin_vigencia = fecha_fin_vigencia;
        //    this.id_estado = id_estado;
        //    this.articulos = articulos;
        //}

        //public PreOrden(int id_sucursal, String folio, String observaciones, Decimal subtotal, Decimal total_neto, Decimal? descuento,
        //    int id_proveedor, DateTime fecha_fin_vigencia, int id_estado, List <OrdenCompraDetalle> articulos):this(0, id_sucursal, folio, observaciones, subtotal, total_neto,  descuento, DateTime.Now,
        //    id_proveedor, null, fecha_fin_vigencia, id_estado, articulos)
        //{
        //}

        //public PreOrden(String errores){
        //    this.errores = errores;
        //}

        //public bool isSuccess(){
        //    return string.IsNullOrWhiteSpace(errores);
        //}
    }

    public class PreOrdenT
    {
        public int idPreOrden { get; set; }

        public String folio { get; set; }
        public String Sucursal_Origen { get; set; }
        public DateTime fecha { get; set; }
    }
}
