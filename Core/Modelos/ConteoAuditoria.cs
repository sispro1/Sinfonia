using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class ConteoAuditoria
    {
        public ConteoAuditoria(string _clave, decimal _conteoAuditoria, int _almacen) {
            clave = _clave;
            conteoAuditoria = _conteoAuditoria;
	        almacen = _almacen;
        }
        public string clave { get; set; }
        public decimal conteoAuditoria { get; set; }
		public int almacen { get; set; }
    }
}
