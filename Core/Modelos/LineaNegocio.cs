using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class LineaNegocio
    {
        public int IdLineaNegocio { get; private set; }

        public String Clave { get; private set; }

        public String Descripcion { get; private set; }

        public DateTime FechaAlta { get; private set; }

        public Boolean Activo { get; private set; }

        public LineaNegocio(int _idLineaNegocio,String _clave,String _descripcion, DateTime _fechaAlta,Boolean _activo)
        {
            if (string.IsNullOrWhiteSpace(_clave)) 
                throw new ArgumentException("El parámetro (Clave) es obligatorio y no puede ser una cadena vacía", Clave);
            if (string.IsNullOrWhiteSpace(_descripcion)) 
                throw new ArgumentException("El parámetro (Descripcion) es obligatorio y no puede ser una cadena vacía", Descripcion);
            if (_fechaAlta == null)
                throw new ArgumentNullException("FechaAlta");

            this.IdLineaNegocio = _idLineaNegocio;
            this.Clave = _clave;
            this.Descripcion = _descripcion;
            this.FechaAlta = _fechaAlta;
            this.Activo = _activo;
        }

        public LineaNegocio(String _clave, String _descripcion, Boolean _activo)
        {
            if (string.IsNullOrWhiteSpace(_clave))
                throw new ArgumentException("El parámetro (Clave) es obligatorio y no puede ser una cadena vacía", Clave);
            if (string.IsNullOrWhiteSpace(_descripcion))
                throw new ArgumentException("El parámetro (Descripcion) es obligatorio y no puede ser una cadena vacía", Descripcion);
            
            this.Clave = _clave;
            this.Descripcion = _descripcion;
            this.Activo = _activo;
        }
        public LineaNegocio(String _clave, String _descripcion)
        {
            if (string.IsNullOrWhiteSpace(_clave))
                throw new ArgumentException("El parámetro (Clave) es obligatorio y no puede ser una cadena vacía", Clave);
            if (string.IsNullOrWhiteSpace(_descripcion))
                throw new ArgumentException("El parámetro (Descripcion) es obligatorio y no puede ser una cadena vacía", Descripcion);

            this.Clave = _clave;
            this.Descripcion = _descripcion;
        }
    }
}
