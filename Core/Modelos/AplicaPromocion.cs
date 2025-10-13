using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class AplicaPromocion
    {
        public int idAplicaPromocion { get; private set; }
        public string descripcion { get; private set; }
        public AplicaPromocion(int _idAplicaPromocion, string _descripcion)
        {
            this.idAplicaPromocion = _idAplicaPromocion;
            this.descripcion = _descripcion;
        }
    }
}
