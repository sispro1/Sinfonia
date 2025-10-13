using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class RecargasConfig
    {
        public int idRecargasConfig { get; private set; }
        public int idSucursal { get; private set; }
        public String usuario { get; private set; }
        public String contrasena { get; private set; }
        public String url { get; private set; }
        public bool isDefault { get; private set; }

        public RecargasConfig(int idRecargasConfig, 
        int idSucursal, 
        String usuario, 
        String contrasena, 
        String url, 
        bool isDefault)
        {
            this.idRecargasConfig = idRecargasConfig;
            this.idSucursal = idSucursal;
            this.usuario = usuario;
            this.contrasena = contrasena;
            this.url = url;
            this.isDefault = isDefault;
        }
    }
}
