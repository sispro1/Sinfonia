using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class Perfil
    {
        public Perfil(int _iPerfil, string _nombre, DateTime _fecha){
            idPerfil = _iPerfil;
            nombre = _nombre;
            fecha = _fecha;
        }
        public Perfil(int _idPerfil, string _nombre){
            idPerfil = _idPerfil;
            nombre = _nombre;
        }
        public int idPerfil { get; private set; }
        public string nombre { get; private set; }
        public DateTime fecha { get; private set; }

    }
}
