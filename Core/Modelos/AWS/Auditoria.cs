using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos.AWS
{
	public class Auditoria
	{
		public long Sucursal { get; set; }
		public string ClaveSincronizacion { get; set; }
		public string Fecha { get; set; }
		public List<Core.Modelos.AWS.Articulo> Articulos { get; set; }
	}
}
