using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    //public class FormatoPromociones
    //{

    //    public string NumeroCliente { get; set; }

    //    public List<PromocionTiempo> Promociones { get; set; }





    //}



    //public class PromocionTiempo
    //{
    //    // Promoción
    //    public string PromocionCodigo { get; set; } // XZ46639, XZ46776

    //    // Clave
    //    public string Clave { get; set; } // VL694, CL008

    //    // Descripción
    //    public string Descripcion { get; set; } // VINA REAL BLI, C.CLOROX 93

    //    // Cantidad
    //    public int Cantidad { get; set; }

    //    // Necesaria
    //    public int CantidadNecesaria { get; set; }

    //    // Resta
    //    public int Resta { get; set; }

    //    // Descripción (segunda columna)
    //    public string unidad { get; set; } // 1 PZ, 5 PZ

    //    // Vigencia
    //    public DateTime Vigencia { get; set; } // 28/02/2025

    //    // Regalo
    //    public string Regalo { get; set; } // VL694, CLOO9

    //    // Descripción del regalo
    //    public string DescripcionRegalo { get; set; } // VINA REAL BLI, C.CLOROX 50

    //    // Cantidad (segunda columna)
    //    public int CantidadPromo { get; set; }

    //    // Unidad del regalo
    //    public string UnidadRegalo { get; set; } // 1PZ, 1 PZ

    //    // Cantidad del regalo
    //    public int CantidadRegalo { get; set; } // 1, 1

    //    // Precio
    //    public decimal Precio { get; set; } // 51
    //}



    public class FormatoPromociones
    {

        public string NumeroCliente { get; set; }

        public List<PromocionTiempo> Promociones { get; set; }

        public List<PromocionTiempo> PromocionesDefault { get; set; }


        public List<PreciosEspeciales> Precios { get; set; }

        public List<PreciosEspeciales> Bandas { get; set; }

        public List<PreciosEspeciales> BandasDefault { get; set; }


        public List<PreciosEspeciales> BandasDaPeso { get; set; }

        public bool Monedero { get; set; }

        public decimal saldo { get; set; }

        public Aniversarios Aniversario { get; set; }
    }


    public class Boleto
    {
        public string texto { get; set; }
    }


    public class Aniversarios
    {
        public DateTime fecha { get; set; }
        public string S1 { get; set; }
        public string S2 { get; set; }
        public string S3 { get; set; }

    }


    public class PromocionTiempo
    {
        // Promoción
        public string PromocionCodigo { get; set; } // XZ46639, XZ46776


        public int PromocionId { get; set; } // XZ46639, XZ46776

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


    public class PreciosEspeciales
    {


        // Clave
        public string Clave { get; set; } // VL694, CL008

        // Descripción
        public string Descripcion { get; set; } // VINA REAL BLI, C.CLOROX 93

        // Cantidad
        public int Minimo { get; set; }

        public int Maximo { get; set; }


        // Descripción (segunda columna)
        public string unidad { get; set; } // 1 PZ, 5 PZ

        // Vigencia
        public DateTime inicio { get; set; } // 28/02/2025

        public DateTime fin { get; set; } // 28/02/2025



        // Precio
        public decimal Precio { get; set; } // 51

        public decimal PrecioOriginal { get; set; }

        public decimal Ahorro { get; set; }// 51

        public decimal AhorroTotal { get; set; }
    }
}
