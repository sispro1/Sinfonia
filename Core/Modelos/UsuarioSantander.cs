using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class UsuarioSantander
    {
        public UsuarioSantander(int _idSucursal, string _usuario, string _contrasena, string _url, string _ccType, string _operType)
        {
            this.idSucursal = _idSucursal;
            this.usuario = _usuario;
            this.contrasena = _contrasena;
            this.url = _url;
            this.ccType = _ccType;
            this.operType = _operType;
        }
        public int idSucursal { get; private set; }
        public string usuario { get; private set; }
        public string contrasena { get; private set; }
        public string url { get; private set; }
        public string ccType { get; private set; }
        public string operType { get; private set; }
    }
}
