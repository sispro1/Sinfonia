using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class TerminalConfiguracionBanamex
    {
        public int idterminalBanamexConfig { get; set; }
        public int idCaja { get; set; }
        public string ambiente { get; set; }
        public string Ip { get; set; }
        public int puerto { get; set; }
        public int timeoutTrans { get; set; }
        public string llave { get; set; }
        public string NegocioPesos { get; set; }
        public string terminalPesos { get; set; }
        public string NegocioDolares { get; set; }
        public string terminalDolares { get; set; }
        public string socketIp { get; set; }
        public int socketPort { get; set; }
        public string HTTPAddress { get; set; }
        public int HTTPPort { get; set; }
        public int PuertoCom { get; set; }
        public string settingPinpad { get; set; }
        public int settingPrintCopy { get; set; }


    }
}
