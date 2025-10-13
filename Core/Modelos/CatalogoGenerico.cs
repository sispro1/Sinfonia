using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class CatalogoGenerico
    {
        public CatalogoGenerico(int _ID, string _clave, string _descripcion) {
            this.ID = _ID;
            this.clave = _clave;
            this.descripcion = _descripcion;
        }

        public int ID { get; private set; }
        public string clave { get; private set; }
        public string descripcion { get; private set; }
    }
}
