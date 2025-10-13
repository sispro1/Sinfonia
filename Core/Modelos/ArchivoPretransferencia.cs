using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class ArchivoPretransferencia
    {
        public ArchivoPretransferencia(int vigencia )
        {
            Articulos = new List<ArchivoArticulo>();
            FechaFinVigencia = DateTime.Now.AddDays(vigencia);
        }

        public ArchivoPretransferencia()
        {

        }

        public String ClaveSucursal { get; set; }
        public String Folio { get; set; }
        public String Observaciones { get; set; }
        public Decimal Subtotal { get; set; }
        public Decimal? Descuento { get; set; }
        public Decimal TotalNeto { get; set; }
        public DateTime Fecha { get; set; }
        public String ClaveSucursalOrigen { get; set; }
        public String ClaveSucursalDestino { get; set; }
        public DateTime FechaFinVigencia { get; set; }
        public String Estado  { get; set; }

        public List<ArchivoArticulo> Articulos { get; set; }
    }
}
