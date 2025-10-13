using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class Modulo
    {
        public Modulo(int _ID, string _nombre, string _descripcion, DateTime _fechaAlta)
        {
            if (string.IsNullOrWhiteSpace(_nombre))
                throw new ArgumentException("El parámetro nombre es obligatorio y no puede ser una cadena vacía", _nombre);
            if (string.IsNullOrWhiteSpace(_descripcion))
                throw new ArgumentException("El parámetro descripción es obligatorio y no puede ser una cadena vacía", _descripcion);

            ID = _ID;
            nombre = _nombre;
            descripcion = _descripcion;
            fechaAlta = _fechaAlta;
        }

        public Modulo(int _ID, string _nombre, string _descripcion)
        {
            if (string.IsNullOrWhiteSpace(_nombre))
                throw new ArgumentException("El parámetro nombre es obligatorio y no puede ser una cadena vacía", _nombre);
            if (string.IsNullOrWhiteSpace(_descripcion))
                throw new ArgumentException("El parámetro descripción es obligatorio y no puede ser una cadena vacía", _descripcion);

            ID = _ID;
            nombre = _nombre;
            descripcion = _descripcion;
        }

        public Modulo(string _nombre, string _descripcion)
        {
            if (string.IsNullOrWhiteSpace(_nombre))
                throw new ArgumentException("El parámetro nombre es obligatorio y no puede ser una cadena vacía", _nombre);
            if (string.IsNullOrWhiteSpace(_descripcion))
                throw new ArgumentException("El parámetro descripción es obligatorio y no puede ser una cadena vacía", _descripcion);

            nombre = _nombre;
            descripcion = _descripcion;
        }
        public int ID { get; private set; }
        public string nombre { get; private set; }
        public string descripcion { get; private set; }
        public DateTime fechaAlta { get; private set; }
    }
}
