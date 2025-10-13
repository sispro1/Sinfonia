using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
	public class ListArticulosPorAuditar
	{
		public ListArticulosPorAuditar(int _id, int _almacen)
		{
			this.id = _id;
			this.almacen = _almacen;
		}
		public int id { get; private set; }
		public int almacen { get; private set; }
	}
}
