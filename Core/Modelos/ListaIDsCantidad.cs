using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class ListaIDsCantidad
    {
		public ListaIDsCantidad(int _id, decimal _cantidad)
		{
			this.id = _id;
			this.cantidad = _cantidad;
		}

        public int id { get; private set; }
        public decimal cantidad { get; private set; }
	}
}