using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class Familia
    {
        public Familia(int _idFamilia, string _clave, string _descripcion, DateTime _fechaAlta, bool _activo)
        {
            this.ID = _idFamilia;
            this.Clave = _clave;
            this.Descripcion = _descripcion;
            this.FechaAlta = _fechaAlta;
            this.Activo = _activo;
        }

        public Familia(string _clave, string _descripcion)
        {
            this.Clave = _clave;
            this.Descripcion = _descripcion;
        }
        public Familia(string _clave, string _descripcion, bool _activo)
        {
            this.Clave = _clave;
            this.Descripcion = _descripcion;
            this.Activo = _activo;
        }
        public Familia(int _idFamilia)
        {
            this.ID = _idFamilia;
        }

        public Familia(int _idFamilia, string _descripcion)
        {
            this.ID = _idFamilia;
            this.Descripcion = _descripcion;
        }

        public int ID { get; private set; }
        public string Clave { get; private set; }
        public string Descripcion { get; private set; }
        public DateTime FechaAlta { get; private set; }
        public bool Activo { get; private set; }

    }
}
