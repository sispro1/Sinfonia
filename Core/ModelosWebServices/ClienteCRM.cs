using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.ModelosWebServices
{
    public class Cliente
    {
        public string idCliente { get; set; }
        public string nombre { get; set; }
        public string aPaterno { get; set; }
        public string aMaterno { get; set; }
        public string correo { get; set; }
        public string telefono1 { get; set; }
        public string telefono2 { get; set; }
        public string fechaNacimiento { get; set; }
        public string calle { get; set; }
        public string colonia { get; set; }
        public string codigoPostal { get; set; }
        public string alcaldia { get; set; }
        public string estado { get; set; }
        public string genero { get; set; }
        public string idNegocio { get; set; }
        public string ultimaConexion { get; set; }
    }

    public class RootCliente
    {
        public bool status { get; set; }
        public List<Cliente> Clientes { get; set; }
        public string header { get; set; }
    }
}
