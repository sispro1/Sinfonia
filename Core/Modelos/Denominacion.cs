using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class Denominacion
    {
        public Denominacion(int _idDenominacion, string _descripcion, int _monto, DateTime _fechaAlta, bool _activo)
        {
            this.idDenominacion = _idDenominacion;
            this.descripcion = _descripcion;
            this.monto = _monto;
            this.fechaAlta = _fechaAlta;
            this.activo = _activo;
        }

        public Denominacion(string _descripcion, int _monto, bool _activo)
        {
            this.descripcion = _descripcion;
            this.monto = _monto;
            this.activo = _activo;
        }

        public Denominacion(string _descripcion, int _monto)
        {
            this.descripcion = _descripcion;
            this.monto = _monto;
        }

        public int idDenominacion { get; private set; }
        public string descripcion { get; private set; }
        public int monto { get; private set; }
        public DateTime fechaAlta { get; private set; }
        public bool activo { get; private set; }
    }
}
