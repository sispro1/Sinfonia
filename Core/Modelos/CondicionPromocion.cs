using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class CondicionPromocion
    {
        public int idCondicionPromocion { get; private set; }
        public string descripcion { get; private set; }
        public CondicionPromocion(int _idCondicionPromocion, string _descripcion)
        {
            this.idCondicionPromocion = _idCondicionPromocion;
            this.descripcion = _descripcion;
        }
    }
}
