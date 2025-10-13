using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class Submarca
    {
        public Submarca(int _idSubmarca, string _descripcion) {
            this.IdSubmarca = _idSubmarca;
            this.Descripcion = _descripcion;
        }
        public Submarca(int _idSubmarca, int _idMarca, string _clave, string _descripcion, DateTime _fechAlta, bool _activo)
        {
            this.IdSubmarca = _idSubmarca;
            this.IdMarca = _idMarca;
            this.Clave = _clave;
            this.Descripcion = _descripcion;
            this.FechaAlta = _fechAlta;
            this.Activo = _activo;
        }

        public Submarca(int _idMarca, string _clave, string _descripcion, bool _activo)
        {
            this.IdMarca = _idMarca;
            this.Clave = _clave;
            this.Descripcion = _descripcion;
            this.Activo = _activo;
        }

        public Submarca(int _idMarca, string _clave, string _descripcion)
        {
            this.IdMarca = _idMarca;
            this.Clave = _clave;
            this.Descripcion = _descripcion;
        }

        public Submarca(string _clave, string _descripcion, bool _activo)
        {
            this.Clave = _clave;
            this.Descripcion = _descripcion;
            this.Activo = _activo;
        }

        public Submarca(string _clave, string _descripcion)
        {
            this.Clave = _clave;
            this.Descripcion = _descripcion;
        }

        public Submarca(int _idSubmarca)
        {
            this.IdSubmarca = _idSubmarca;
        }
        public int IdSubmarca { get; private set; }
        public int IdMarca { get; private set; }
        public string Clave { get; private set; }
        public string Descripcion { get; private set; }
        public DateTime FechaAlta { get; private set; }
        public bool Activo { get; private set; }
    }
}
