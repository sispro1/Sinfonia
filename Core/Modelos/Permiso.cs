using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class Permiso
    {
        public Permiso(int _ID, string _nombre, DateTime _fechaAlta)
        {
            if (string.IsNullOrWhiteSpace(_nombre))
                throw new ArgumentException("El parámetro nombre es obligatorio y no puede ser una cadena vacía", _nombre);

            ID = _ID;
            nombre = _nombre;
            fechaAlta = _fechaAlta;
        }

        public Permiso(int _ID, string _nombre)
        {
            if (string.IsNullOrWhiteSpace(_nombre))
                throw new ArgumentException("El parámetro nombre es obligatorio y no puede ser una cadena vacía", _nombre);

            ID = _ID;
            nombre = _nombre;
        }
        public Permiso(int _ID, string _nombre, string _descripcion)
        {
            if (string.IsNullOrWhiteSpace(_nombre))
                throw new ArgumentException("El parámetro nombre es obligatorio y no puede ser una cadena vacía", _nombre);

            ID = _ID;
            nombre = _nombre;
            descripcion = _descripcion;
        }
        public int ID { get; private set; }
        public string nombre { get; private set; }
        public string descripcion { get; private set; }
        public DateTime fechaAlta { get; private set; }
    }
}
