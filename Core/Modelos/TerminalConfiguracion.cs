using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class TerminalConfiguracion
    {
        public int idTerminalConfig { get; set; }
        public string ambiente { get; set; }
        public string usuario { get; set; }
        public string contrasena { get; set; }
        public string URL_PublicKey { get; set; }
        public string Url { get; set; }
        public string URL_CODI { get; set; }
        public string URL_Ligas { get; set; }
        public string URL_PayBack { get; set; }
        public string conexion { get; set; }


    }
}
