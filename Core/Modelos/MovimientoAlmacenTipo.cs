using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class MovimientoAlmacenTipo
    {

        public int idMovimientoAlmacenTipo { get; private set; }
        public String nombre { get; private set; }
        public String clave { get; private set; }
        public bool esEntrada { get; private set; }
        public DateTime fechaAlta { get; private set; }
        public bool activo { get; private set; }
        public bool autorizacion { get; private set; }

        public MovimientoAlmacenTipo(int idMovimientoAlmacenTipo, 
        String nombre, 
        String clave, 
        bool esEntrada, 
        DateTime fechaAlta, 
        bool activo, 
        bool autorizacion)
        {
            this.idMovimientoAlmacenTipo = idMovimientoAlmacenTipo;
            this.nombre = nombre;
            this.clave = clave;
            this.esEntrada = esEntrada;
            this.fechaAlta = fechaAlta;
            this.activo = activo;
            this.autorizacion = autorizacion;
        }

    }
}
