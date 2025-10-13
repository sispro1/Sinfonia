using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class ModuloNivelSeguridad
    {
        public int idNivelSeguridad { get; set; }
        public int idModulo { get; set; }
        public int segundosPorFoto { get; set; }
        public string descripcion { get; set; }
    }
}
