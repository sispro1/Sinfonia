using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class ArticuloAdicionales
    {
        public int idArticuloAdicionales { get; private set; }
        public bool vendeSinExistencia { get; private set; }
        public int cmSuperAncho { get; private set; }
        public int cmSuperAlto { get; private set; }
        public int cmSuperLargo { get; private set; }
        public int cmSuperPeso { get; private set; }
        public int cmMayoreoAncho { get; private set; }
        public int cmMayoreoAlto { get; private set; }
        public int cmMayoreoLargo { get; private set; }
        public int cmMayoreoPeso { get; private set; }
        public bool pideReceta { get; private set; }
        public bool sobrePedido { get; private set; }
        public bool descontinuado { get; private set; }
        public Decimal precioSugerido { get; private set; }
        public Decimal utilidadMinima { get; private set; }
        public bool esRecarga { get; private set; }
        public bool esServicio { get; private set; }

        public ArticuloAdicionales(int id,bool vendeSinExistencia, int cmSuperAncho, int cmSuperAlto, int cmSuperLargo, int cmSuperPeso, int cmMayoreoAncho,
            int cmMayoreoAlto, int cmMayoreoLargo, int cmMayoreoPeso, bool pideReceta, bool sobrePedido, bool descontinuado, Decimal precioSugerido, Decimal utilidadMinima, bool esRecarga, bool esServicio)
        {
            this.idArticuloAdicionales = id;
            this.vendeSinExistencia = vendeSinExistencia;
            this.cmSuperAncho = cmSuperAncho;
            this.cmSuperAlto = cmSuperAlto;
            this.cmSuperLargo = cmSuperLargo;
            this.cmSuperPeso = cmSuperPeso;
            this.cmMayoreoAncho = cmMayoreoAncho;
            this.cmMayoreoAlto = cmMayoreoAlto;
            this.cmMayoreoLargo = cmMayoreoLargo;
            this.cmMayoreoPeso = cmMayoreoPeso;
            this.pideReceta = pideReceta;
            this.sobrePedido = sobrePedido;
            this.descontinuado = descontinuado;
            this.precioSugerido = precioSugerido;
            this.utilidadMinima = utilidadMinima;
            this.esRecarga = esRecarga;
            this.esServicio = esServicio;   
        }

    }
}
