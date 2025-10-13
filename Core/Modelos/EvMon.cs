using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class EvMon
    {
        public int idEvMon { get; set; }
        public int idSucursal { get; set; }
        public int idCaja { get; set; }
        public int idModulo { get; set; }
        public int idNivelSeguridad { get; set; }
        public int intervalo { get; set; }
        public int idUsuarioLogueado { get; set; }
        public DateTime fechaInicio { get; set; }
        public DateTime fechaFin { get; set; }
        public string moduloNombre { get; set; }
        public string nivelSegNombre { get; set; }
        public string usuarioNombre { get; set; }
        public int numMons { get; set; }
    }
}
