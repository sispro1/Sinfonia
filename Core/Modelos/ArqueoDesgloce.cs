using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class ArqueoDesgloce
    {
        public ArqueoDesgloce(int _idDenominacion, decimal _cantidad) {
            this.idDenominacion = _idDenominacion;
            this.cantidad = _cantidad;
        }
        public int idArqueo { get; private set; }
        public int idDenominacion { get; private set; }
        public decimal cantidad { get; private set; }
    }
}
