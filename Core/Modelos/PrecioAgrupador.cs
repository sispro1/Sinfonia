using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class PrecioAgrupador
    {
        public PrecioAgrupador(int _idPrecioAgrupador, int _idAgrupadorArticulo, string _clave, string _nombre, int _nivelPrecio, int _cantidad, DateTime _fechaAlta, bool _activo)
        {
            this.idPrecioAgrupador = _idPrecioAgrupador;
            this.idAgrupadorArticulo = _idAgrupadorArticulo;
            this.clave = _clave;
            this.nombre = _nombre;
            this.nivelPrecio = _nivelPrecio;
            this.cantidad = _cantidad;
            this.fechaAlta = _fechaAlta;
            this.activo = _activo;
        }

        public PrecioAgrupador(int _idPrecioAgrupador, int _idAgrupadorArticulo, int _nivelPrecio, int _cantidad, DateTime _fechaAlta, bool _activo)
        {
            this.idPrecioAgrupador = _idPrecioAgrupador;
            this.idAgrupadorArticulo = _idAgrupadorArticulo;
            this.nivelPrecio = _nivelPrecio;
            this.cantidad = _cantidad;
            this.fechaAlta = _fechaAlta;
            this.activo = _activo;
        }

        public PrecioAgrupador(int _idAgrupadorArticulo, int _nivelPrecio, int _cantidad, bool _activo)
        {
            this.idAgrupadorArticulo = _idAgrupadorArticulo;
            this.nivelPrecio = _nivelPrecio;
            this.cantidad = _cantidad;
            this.activo = _activo;
        }

        public int idPrecioAgrupador { get; private set; }
        public int idAgrupadorArticulo { get; private set; }
        public string clave { get; private set; }
        public string nombre { get; private set; }
        public int nivelPrecio { get; private set; }
        public int cantidad { get; private set; }
        public DateTime fechaAlta { get; private set; }
        public bool activo { get; private set; }
    }
}
