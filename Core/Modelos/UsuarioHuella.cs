using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class UsuarioHuella
    {
        public int idUsuarioHuella { get; private set; }
        public int idUsuario { get; private set; }
        public int idSucursal { get; private set; }
        public string huella { get; private set; }
        public DateTime fechaAlta { get; private set; }
        public int idUsuarioAlta { get; private set; }
        public bool activa { get; private set; }

        public UsuarioHuella(int _idUsuario, int _idSucursal, string _huella, int _idUsuarioAlta, bool _activa)
        {
            this.idUsuario = _idUsuario;
            this.idSucursal = _idSucursal;
            this.huella = _huella;
            this.idUsuarioAlta = _idUsuarioAlta;
            this.activa = _activa;
        }

        public UsuarioHuella(int _idUsuarioHuella, int _idUsuario, int _idSucursal, string _huella, DateTime _fechaAlta, int _idUsuarioAlta, bool _activa)
        {
            this.idUsuarioHuella = _idUsuarioHuella;
            this.idUsuario = _idUsuario;
            this.idSucursal = _idSucursal;
            this.huella = _huella;
            this.fechaAlta = _fechaAlta;
            this.idUsuarioAlta = _idUsuarioAlta;
            this.activa = _activa;
        }
    }
}
