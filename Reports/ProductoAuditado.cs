using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reports
{
	public class ProductoAuditado
	{
		public string clave { get; set; }
		public string descripcion { get; set; }
		public decimal eITotal { get; set; }
		public decimal eACont { get; set; }
		public decimal eAPConteo { get; set; }
		public decimal eVConteo { get; set; }
		public decimal eConteoT { get; set; }
		public decimal eAuditoria { get; set; }
		public decimal dif { get; set; }
		public int id_articulo { get; set; }
		public int id_auditoria_detalle { get; set; }
		public int id_almacen { get; set; }
		public string almacen { get; set; }
		public string unidad { get; set; }
		public decimal relacion_venta { get; set; }
		public decimal costo_promedio { get; set; }
		public decimal clave_familia { get; set; }

	}
}

