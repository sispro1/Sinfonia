using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class FormatoVenta
    {
        public string nombreClienteCRM  { get; set; }

        public List<FormatoVentaDetalle> mayoreo { get; set; }
        public List<FormatoVentaDetalle> super { get; set; }
        public List<FormatoVentaDetalle> promociones { get; set; }

        public List<FormatoVentaDetalle> combos { get; set; }

        public List<ArticulosPromoTiempo> almacenados { get; set; }
        public List<ArticulosPromoTiempo> promoDefault { get; set; }

        public List<int> participantes { get; set; }
        public String sucursal { get; set; }
        public String direccionSucursal { get; set; }
        public String cpSucursal { get; set; }
        public String telefonoSucursal { get; set; }
        public String folioVenta { get; set; }
        public String cajero { get; set; }
        public Decimal iva { get; set; }
        public Decimal ieps { get; set; }
        public Decimal total { get; set; }
        public Decimal cambio { get; set; }
        public Decimal unidades { get; set; }

        public Decimal ahorroGana { get; set; }
        public List<KeyValuePair<String,decimal>> formasPago { get; set; }
        public int articulos { get; set; }

        public int idClienteCRM { get; set; }   
        public DateTime fecha { get; set; }
        public bool esReimpresion { get; set; }

        public bool precioGanaGana { get; set; }

        public bool concursoActivo { get; set; }
        public bool concursoActivoNestle { get; set; }
        public int intentos { get; set; }

        public bool registroTicket { get; set; }
        public string region { get; set; }

        public Decimal totalConcurso { get; set; }

        public decimal monedero { get; set; }
    }
}
