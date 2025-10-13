using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class MovimientoCajaConcepto
    {
        public int id_movimiento_caja_concepto { get; private set; }
        public int id_movimiento_caja_tipo { get; private set; }
        public String nombre { get; private set; }
        public bool aplicar_a_banco { get; private set; }
        public bool activo { get; private set; }
        public DateTime fecha_registro { get; private set; }

        public MovimientoCajaConcepto(int id_movimiento_caja_concepto, int id_movimiento_caja_tipo, String nombre, bool aplicar_a_banco, bool activo, DateTime fecha_registro)
        {
            this.id_movimiento_caja_concepto = id_movimiento_caja_concepto;
            this.id_movimiento_caja_tipo = id_movimiento_caja_tipo;
            this.nombre = nombre;
            this.aplicar_a_banco = aplicar_a_banco; 
            this.activo = activo;
            this.fecha_registro = fecha_registro; 
        }
    }
}
