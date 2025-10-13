using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class ConcursoDetalle
    {
        public int IdConcurso { get; set; }


        public String Nombre { get; set; }

        public String Descripcion { get; set; }

        public DateTime FechaInicio { get; set; }

        public DateTime FechaFin { get; set; }

        public Boolean TieneVigencia { get; set; }

        public Boolean Activo { get; set; }

        public String Mes { get; set; }


        public ConcursoDetalle()
        {
        }
    }

}
