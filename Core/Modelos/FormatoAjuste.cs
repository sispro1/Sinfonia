using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Auxiliares;

namespace Core.Modelos
{
    public class FormatoAjuste
    {
        public int idMovimientoCaja { get; set; }
        public EsquemaModulos modulo { get; set; }
        public int tipoMov { get; set; }
        public int concepto { get; set; }
        public String sucursal { get; set; }
        public String cajero { get; set; }
        public DateTime fecha { get; set; }
        public int caja { get; set; }
        public String autorizo { get; set; }
        public String folio { get; set; }
        public String descripcion { get; set; }
        public String proveedor { get; set; }
        public decimal total { get; set; }
        public String observaciones { get; set; }
        public List<FormatoDesgloce> desgloce { get; set; }


    }
}
