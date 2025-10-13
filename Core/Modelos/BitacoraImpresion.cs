using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class BitacoraImpresion
    {

        public int idBitacoraImpresion { get; private set; }
        public int idUsuario { get; private set; }
        public int idModulo { get; private set; }
        public String referencia { get; private set; }
        public int contador { get; private set; }
        public DateTime fecha { get; private set; }

        public BitacoraImpresion(int idBitacoraImpresion, int idUsuario, int idModulo, String referencia, int contador, DateTime fecha)
        {
            this.idBitacoraImpresion = idBitacoraImpresion;
            this.idUsuario = idUsuario;
            this.idModulo = idModulo;
            this.referencia = referencia;
            this.contador = contador;
            this.fecha = fecha;
        }

        public BitacoraImpresion(int idUsuario, int idModulo, String referencia)
        {
            this.idUsuario = idUsuario;
            this.idModulo = idModulo;
            this.referencia = referencia;
        }

        public void incrementarContador()
        {
            this.contador += 1;
        }
    }
}
