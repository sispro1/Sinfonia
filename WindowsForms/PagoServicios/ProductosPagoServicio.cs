using System;
using System.Collections.Generic;

namespace WindowsForms.PagoServicios
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class ProductoResponse
    {
        public string Servicio { get; set; }
        public string ClaveProducto { get; set; }
        public string Producto { get; set; }
        public double Importe { get; set; }
        public double MaxImporte { get; set; }
        public double Costo { get; set; }
        public string TipoReferencia { get; set; }
        public string Regex { get; set; }
        public int LongitudMaxima { get; set; }
        public object Descripcion { get; set; }
        public object Detalle { get; set; }
        public object RedesSociales { get; set; }
        public string Adicional { get; set; }
    }

    public class ListaProducto
    {
        public List<ProductoResponse> productos { get; set; }
        public int codigo_respuesta { get; set; }
        public string descripcion_respuesta { get; set; }
    }


}