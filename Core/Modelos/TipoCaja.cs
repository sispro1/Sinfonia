using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class TipoCaja
    {
        public TipoCaja(int _idTipoCaja, string _nombre, DateTime _fechaAlta)
        {
            this.idTipoCaja = _idTipoCaja;
            this.nombre = _nombre;
            this.fechaAlta = _fechaAlta;
        
        }

        public int idTipoCaja { get; private set; }
        public string nombre { get; private set; }
        public DateTime fechaAlta { get; private set; }
    }
}
