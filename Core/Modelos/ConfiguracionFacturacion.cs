using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class ConfiguracionFacturacion
    {
        public int idConfiguracionFacturacion { get; private set; }
        public int idSucursal { get; private set; }
        public String rfc { get; private set; }
        public String razonSocial { get; private set; }
        public String regimen { get; private set; }
        public String rutaFileCer { get; private set; }
        public String rutaFileKey { get; private set; }
        public String passwordKey { get; private set; }
        public String rutaGuardado { get; private set; }
        public String usuario { get; private set; }
        public String contrasena { get; private set; }
        public int idClienteGlobal { get; private set; }
        public String rfcGlobal { get; private set; }
        public String razonGlobal { get; private set; }
        public String usoCFDIGlobal { get; private set; }
        public int idUsoCFDI { get; private set; }
        public String correo { get; private set; }
        public String urlCorreo { get; private set; }


        public ConfiguracionFacturacion(int idConfiguracionFacturacion, 
            int idSucursal, 
            String rfc, 
            String razonSocial, 
            String regimen, 
            String rutaFileCer, 
            String rutaFileKey, 
            String passwordKey, 
            String rutaGuardado, 
            String usuario, 
            String contrasena,
            int idClienteGlobal,
            String rfcGlobal,
            String razonGlobal,
            String usoCFDIGlobal,
            int idUsoCFDI,
            String correo,
            String urlCorreo)
        {
            this.idConfiguracionFacturacion = idConfiguracionFacturacion;
            this.idSucursal = idSucursal;
            this.rfc = rfc;
            this.razonSocial = razonSocial;
            this.regimen = regimen;
            this.rutaFileCer = rutaFileCer;
            this.rutaFileKey = rutaFileKey;
            this.passwordKey = passwordKey;
            this.rutaGuardado = rutaGuardado;
            this.usuario = usuario;
            this.contrasena = contrasena;
            this.idClienteGlobal = idClienteGlobal;
            this.rfcGlobal = rfcGlobal;
            this.razonGlobal = razonGlobal;
            this.usoCFDIGlobal = usoCFDIGlobal;
            this.idUsoCFDI = idUsoCFDI;
            this.correo = correo;
            this.urlCorreo = urlCorreo;
        }
    }
}
