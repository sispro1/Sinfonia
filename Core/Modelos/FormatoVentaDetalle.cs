using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class FormatoVentaDetalle
    {
        public String clave { get; set; }
        public int idArticulo { get; set; }
        public String descripcion { get; set; }
        public Decimal precio { get; set; }
        public Decimal piezas { get; set; }
        public Decimal precioSugerido { get; set; }
        public String unidad { get; set; }
        public String almacen { get; set; }
        public int id_almacen { get; set; }
        public bool esUnidadCompra { get; set; }
        public decimal relacionVenta { get; set; }
        public decimal tasaIVA { get; set; }
        public decimal tasaIEPS { get; set; }
        public int id_unidad_compra { get; set; }
        public int id_unidad_medida { get; set; }
        public int idCombo { get; set; }
        public String claveCombo { get; set; }
        public String descCombo { get; set; }
        public decimal precioCombo { get; set; }

        public int cantidadCombos { get; set; }

        public String Linea { get; set; }

        public decimal precio_original { get; set; }

        public decimal ahorro { get; set; }
        public bool cuota { get; set; }
        public decimal contiene { get; set; }
    }
}
