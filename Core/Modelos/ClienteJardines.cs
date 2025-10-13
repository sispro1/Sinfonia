using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace Core.Modelos
{
    public class ClienteJardines
    {

        public string folioTicket { get; set; }
        public string fecha { get; set; }

        public decimal Monto { get; set; }

        public string nombreCliente { get; set; }

        public string telefono { get; set; }



    }

}
