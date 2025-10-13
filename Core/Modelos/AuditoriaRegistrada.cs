using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Core.Modelos
{
	public class AuditoriaRegistrada
	{
		public int Id { get; set; }

		public List<Articulo> Articulos { get; set; }

		public class Articulo
		{
			public int Id { get; set; }
			public int Almacen { get; set; }
			public decimal Existencia { get; set; }
		}
	}
}
