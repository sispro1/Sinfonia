using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class ConfiguracionSeguridad
    {
        public int idConfiguracionSeguridad { get; set; }
        public int idSucursal { get; set; }
        public bool monitoreoActivo { get; set; }
        public bool forzarModulos { get; set; }
        public string formatoMonitoreo { get; set; }
        public int maxDiasAlmacenados { get; set; }
        public DateTime ultimaModificacion { get; set; }
        public int modificadoPor { get; set; }
    }
}
