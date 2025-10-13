using System;
using System.Collections.Generic;

namespace Reportes
{
    class DatosConcurso
    {
        public decimal TotalVendido { get; set; }
        public string idUsuario { get; set; }
        public decimal ganancia { get; set; }
        public string nombre { get; set; }
        public string clave { get; set; }
        public int NoRecargas { get; set; }

        public string Mes { get; set; }

    }
}