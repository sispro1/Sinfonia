using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class NivelSeguridad
    {
        public int idNivelSeguridad { get; private set; }
        public int idSucursal { get; private set; }
        public string nombre { get; private set; }
        public int intervaloToma { get; private set; }
        public DateTime fechaAlta { get; private set; }
        public DateTime fechaModificacion { get; private set; }

        public NivelSeguridad(int _idNivelSeguridad, int _idSucursal, string _nombre, int _intervaloToma, DateTime _fechaAlta, DateTime _fechaModificacion)
        {
            this.idNivelSeguridad = _idNivelSeguridad;
            this.idSucursal = _idSucursal;
            this.nombre = _nombre;
            this.intervaloToma = _intervaloToma;
            this.fechaAlta = _fechaAlta;
            this.fechaModificacion = _fechaModificacion;
        }
        public NivelSeguridad(int _idNivelSeguridad, int _intervaloToma) {
            this.idNivelSeguridad = _idNivelSeguridad;
            this.intervaloToma = _intervaloToma;
        }
    }
}
