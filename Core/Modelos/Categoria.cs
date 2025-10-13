using System;

namespace Core.Modelos
{
    public class Categoria
    {
        public Categoria(int _id, string _clave, string _descripcion, DateTime _fechaAlta, bool _activo)
        {
            this.id = _id;
            this.clave = _clave;
            this.descripcion = _descripcion;
            this.fechaAlta = _fechaAlta;
            this.activo = _activo;
        }

        public Categoria(int _id, string _descripcion)
        {
            this.id = _id;
            this.descripcion = _descripcion;
        }

        public int id { get; private set; }
        public string clave { get; private set; }
        public string descripcion { get; private set; }
        public DateTime fechaAlta { get; private set; }
        public bool activo { get; private set; }
    }
}
