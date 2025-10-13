using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class infoPagoServicios
    {
        public int id_servicio_venta { get; set; }
        public int id_producto { get; set; }
        public int id_movimiento_almacen { get; set; }
        public int id_estado { get; set; }
        public string referencia { get; set; }
        public int no_autorizacion { get; set; }
        public string descripcion { get; set; }
        public int codigo_respuesta { get; set; }

        public int transaccion_servicio { get; set; }

        public decimal monto { get; set; }
        public decimal costo { get; set; }

        public decimal total { get; set; }
        public string sku { get; set; }
        public int rcode { get;  set; }
        public string producto { get;  set; }
    }
}
