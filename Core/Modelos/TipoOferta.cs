using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class TipoOferta
    {
        public int idTipoOferta { get; private set; }
        public string descripcion { get; private set; }
        public TipoOferta(int _idTipoOferta, string _descripcion)
        {
            this.idTipoOferta = _idTipoOferta;
            this.descripcion = _descripcion;
        }
    }
}
