using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class Autorizacion
    {
        public Autorizacion(bool autorizado, bool mostrarMensaje, string mensaje, int usuario, int idPerfil, bool conHuella)
        {
            this.autorizado = autorizado;
            this.mostrarMensaje = mostrarMensaje;
            this.mensaje = mensaje;
            this.idUsuario = usuario;
            this.idPerfil = idPerfil;
            this.conHuella = conHuella;
        }

        public bool autorizado { get; private set; }
        public bool mostrarMensaje { get; private set; }
        public string mensaje { get; private set; }
        public int idUsuario { get; private set; }
        public int idPerfil { get; private set; }
        public bool conHuella { get; private set; }
    }
}
