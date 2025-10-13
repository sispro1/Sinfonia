using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos.AWS
{
	public class ArticuloAdd
	{
		public string CodigoAcv { get; set; }
		public string CodigoPz { get; set; }
		public string CodigoCj { get; set; }
		public string DescripcionSuper { get; set; }
		public string DescripcionMayoreo { get; set; }
		public string UnidadCompra { get; set; }
		public string UnidadVenta { get; set; }
		public decimal RelacionVenta { get; set; }
		public string Linea { get; set; }
		public string Familia { get; set; }
		public int Estatus { get; set; }
	}
}
