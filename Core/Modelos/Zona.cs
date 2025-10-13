using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class Zona
    {
        public Zona(int _idZona, string _nombre, DateTime _fechaAlta, bool _activo)
        {
            this.IdZona = _idZona;
            this.Nombre = _nombre;
            this.FechaAlta = _fechaAlta;
            this.Activo = _activo;
        }

        public Zona(int _idZona, string _nombre)
        {
            this.IdZona = _idZona;
            this.Nombre = _nombre;
        }

        public int IdZona { get; private set; }
        public string Nombre { get; private set; }
        public DateTime FechaAlta { get; private set; }
        public bool Activo { get; private set; }
    }
}
