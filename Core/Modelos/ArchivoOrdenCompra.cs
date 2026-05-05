using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class ArchivoOrdenCompra
    {
        public ArchivoOrdenCompra( )
        {
            this.Articulos = new List<ArchivoArticulo>();
        }

        public String ClaveSucursal { get; set; }
        public String Folio  { get; set; }
        public String Observaciones { get; set; }
        public Decimal Subtotal  { get; set; }
        public Decimal? Descuento  { get; set; }
        public Decimal TotalNeto  { get; set; }
        public DateTime Fecha  { get; set; }
        public String ClaveProveedor  { get; set; }
        public DateTime FechaFinVigencia  { get; set; }
        public String Estado { get; set; }
        public List<ArchivoArticulo> Articulos { get; set; }


        
    }

    public class ArchivoOrdenTransfer
    {
        public ArchivoOrdenTransfer()
        {
            this.Articulos = new List<ArchivoArticulo>();
        }

        public String ClaveSucursal { get; set; }
        public String Folio { get; set; }
        public String Observaciones { get; set; }
        public Decimal Subtotal { get; set; }
        public Decimal? Descuento { get; set; }
        public Decimal TotalNeto { get; set; }
        public DateTime Fecha { get; set; }
        public String CVS_Origen { get; set; }
        public String CVS_Destino { get; set; }
        public DateTime FechaFinVigencia { get; set; }
        public String Estado { get; set; }
        public List<ArchivoArticulo> Articulos { get; set; }

    }
}
