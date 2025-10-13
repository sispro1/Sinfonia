using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class ResultBancos
    {
        public ResultBancos(TransaccionBanco _transaccionBanco, FormatoTicketBancomer _formatoImpresion, bool _imprimirTicket) {
            transaccionBanco = _transaccionBanco;
            formatoImpresion = _formatoImpresion;
            imprimirTicket = _imprimirTicket;
        }
        public TransaccionBanco transaccionBanco { get; set; }
        public FormatoTicketBancomer formatoImpresion { get; set; }
        public bool imprimirTicket { get; set; }
    }
}
