using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class EvMonDetalle
    {
        public int idEvMonDetalle { get; set; }
        public int idEvMon { get; set; }
        public byte[] evidencia { get; set; }
        public DateTime fechaRegistro { get; set; }
    }
}
