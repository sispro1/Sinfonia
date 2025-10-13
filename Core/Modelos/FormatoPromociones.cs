using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class FormatoPromociones
    {

        public string NumeroCliente { get; set; }
        
        public List<PromocionTiempo> Promociones { get; set; }





    }



    public class PromocionTiempo
    {
        // Promoción
        public string PromocionCodigo { get; set; } // XZ46639, XZ46776

        // Clave
        public string Clave { get; set; } // VL694, CL008

        // Descripción
        public string Descripcion { get; set; } // VINA REAL BLI, C.CLOROX 93

        // Cantidad
        public int Cantidad { get; set; }

        // Necesaria
        public int CantidadNecesaria { get; set; }

        // Resta
        public int Resta { get; set; }

        // Descripción (segunda columna)
        public string unidad { get; set; } // 1 PZ, 5 PZ

        // Vigencia
        public DateTime Vigencia { get; set; } // 28/02/2025

        // Regalo
        public string Regalo { get; set; } // VL694, CLOO9

        // Descripción del regalo
        public string DescripcionRegalo { get; set; } // VINA REAL BLI, C.CLOROX 50

        // Cantidad (segunda columna)
        public int CantidadPromo { get; set; }

        // Unidad del regalo
        public string UnidadRegalo { get; set; } // 1PZ, 1 PZ

        // Cantidad del regalo
        public int CantidadRegalo { get; set; } // 1, 1

        // Precio
        public decimal Precio { get; set; } // 51
    }
}
