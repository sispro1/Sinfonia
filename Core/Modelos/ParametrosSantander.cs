using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class ParametrosSantander
    {

        public int idtransaccionSantander { get; set; }
        public decimal monto { get; set; }
        public DateTime fecha { get; set; }
        public string referencia { get; set; }
        public string merchant { get; set; }

        public string NumTdc { get; set; }
        public string NomTdc { get; set; }
        public string Mes { get; set; }
        public string Anio { get; set; }

        public string response { get; set; }

        public string NOperacion { get; set; }

        public string NAutorizacion { get; set; }
        public string CDResp { get; set; }
        public string Ref { get; set; }
        public string Arqc { get; set; }
        public string Aid { get; set; }
        public string AidLabel { get; set; }
        public string getRspDsOperationType { get; set; }
        public int idTransaccion { get; set; }

        public decimal MontoTotal { get; set; }
        public decimal MontoCashback { get; set; }

        public decimal CostoServicio { get; set; }

        public string folioVenta { get; set; }
        public int Cancelada { get; set; }  



    }
}
