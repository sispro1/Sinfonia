using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class Auditoria
	{
		public Auditoria(int _idAuditoria, String _nombre, DateTime _fechaInicio, int _totalArticulos, String _claveSincronizacion)
		{
			this.idAuditoria = _idAuditoria;
			this.nombre = _nombre;
			this.claveSincronizacion = _claveSincronizacion;
			this.fechaInicio = _fechaInicio;
			this.totalArticulos = _totalArticulos;
		}

		//public Auditoria(int _idAuditoria, String _nombre, String _almacenes, DateTime _fechaInicio, int _cantidad)
		//{
		//    this.idAuditoria = _idAuditoria;
		//    this.nombre = _nombre;
		//    this.almacenes = _almacenes;
		//    this.fechaInicio = _fechaInicio;
		//    this.cantidad = _cantidad;
		//}
		public Auditoria(int _idAuditoria, String _nombre)
        {
            this.idAuditoria = _idAuditoria;
            this.nombre = _nombre;
        }
        public Auditoria(List<int> _almacenes, String _nombre, int _idAuditoriaTipo, int _idAutorizoInicio)
        {
            this.almacenes = _almacenes;
            this.nombre = _nombre;
            this.idAuditoriaTipo = _idAuditoriaTipo;
            this.idAutorizoInicio = _idAutorizoInicio;
        }

        public int idAuditoria  { get; private set; }
        public List<int> almacenes { get; private set; }
        public String nombre { get; private set; }
        public int idAuditoriaTipo { get; private set; }
        public int idAutorizoInicio { get; private set; }
        public DateTime fechaInicio { get; private set; }
        public String PInicio { get; private set; }
        public int cantidad { get; private set; }
        public int totalArticulos { get; private set; }
        public String claveSincronizacion { get; private set; }


    }
}
