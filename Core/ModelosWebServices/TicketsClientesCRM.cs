using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.ModelosWebServices
{
    public class RootTicket
    {
        public bool status { get; set; }
        public List<Ticket> tickets { get; set; }
        public string header { get; set; }
    }

    public class Ticket
    {
        public string idCliente { get; set; }
        public string numTicket { get; set; }
        public string cveSuc { get; set; }
    }
}
