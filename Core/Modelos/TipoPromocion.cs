using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class TipoPromocion
    {
        public int idTipoPromocion { get; private set; }
        public string descripcion { get; private set; }
        public TipoPromocion(int _idTipoPromocion, string _descripcion)
        {
            this.idTipoPromocion = _idTipoPromocion;
            this.descripcion = _descripcion;
        }
    }
}
