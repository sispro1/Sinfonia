using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public sealed class Sesion
    {
        public static readonly Sesion usuario = new Sesion();
        private Sesion() {
            idUsuario = 1;
            nombreUsuario = "MASTER";
            idSucursal = 48;
            sucursal = "CORPORATIVO";
            idPerfil = 1;
            perfil = "administrador";
            idCaja = 1;
            caja = "CAJA 1";
            noCaja = 1;
            idTipoCaja = 2;
        }

        public int idUsuario { get; set; }
        public string nombreUsuario { get; set; }
        public int idSucursal { get; set; }
        public string sucursal { get; set; }
        public string cveSucursal { get; set; }
        public int idPerfil { get; set; }
        public string perfil { get; set; }
        public int idCaja { get; set; }
        public string caja { get; set; }
        public int idTipoCaja { get; set; }
        public int noCaja { get; set; }
        public string RFC { get; set; }

    }
}
