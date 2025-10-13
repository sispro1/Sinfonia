using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class Marca
    {
        public Marca(int _id, string _descripcion) {
            this.ID = _id;
            this.Descripcion = _descripcion;
        }
        public Marca(int _id, string _clave, string _descripcion, bool _activo, DateTime _fechaAlta)
        {
            this.ID = _id;
            this.Clave = _clave;
            this.Descripcion = _descripcion;
            this.Activo = _activo;
            this.FechaAlta = _fechaAlta;
        }
        public Marca(string _clave, string _descripcion, bool _activo, DateTime _fechaAlta)
        {
            this.Clave = _clave;
            this.Descripcion = _descripcion;
            this.Activo = _activo;
            this.FechaAlta = _fechaAlta;
        }
        public Marca(string _clave, string _descripcion, bool _activo)
        {
            this.Clave = _clave;
            this.Descripcion = _descripcion;
            this.Activo = _activo;
        }

        public Marca(string _clave, string _descripcion)
        {
            this.Clave = _clave;
            this.Descripcion = _descripcion;
        }
        public Marca(int _ID)
        {
            this.ID = _ID;
        }
        public int ID { get; private set; }
        public string Clave { get; private set; }
        public string Descripcion { get; private set; }
        public bool Activo { get; private set; }
        public DateTime FechaAlta { get; private set; }
    }
}
