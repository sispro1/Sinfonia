using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos.AWS
{
	public class AlmacenAws
	{
		public long Id { get; set; }
		public List<Articulo> Articulos { get; set; }
	}
}
