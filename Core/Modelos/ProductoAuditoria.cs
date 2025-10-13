using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
	public class ProductoAuditoria
	{
		public ProductoAuditoria(int _idAlmacen, int _idProducto, String _clave, String _descripcion, String _familia, String _linea, String _subfamilia, bool _vendesn)
		{
			this.idAlmacen = _idAlmacen;
			this.idProducto = _idProducto;
			this.clave = _clave;
			this.descripcion = _descripcion;
			this.familia = _familia;
			this.linea = _linea;//Estaba comentada
			this.subfamilia = _subfamilia;
			this.vendesn = _vendesn;
		}
		public int no { get; private set; }
		public int idAlmacen { get; set; }
		public int idProducto { get; private set; }
		public String clave { get; private set; }
		public String descripcion { get; private set; }
		public String familia { get; private set; }
		public String linea { get; private set; }
		public String subfamilia { get; private set; }
		public bool vendesn { get; private set; }


	}
}
