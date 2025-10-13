using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class Arqueo
    {
        public Arqueo(int _idSucursal, int _idCaja, decimal _montoReal, decimal _montoSistema, int _idUsuarioLogueado, int _idUsuarioAutorizo)
        {
            this.idSucursal = _idSucursal;
            this.idCaja = _idCaja;
            this.montoReal = _montoReal;
            this.montoSistema = _montoSistema;
            this.idUsuarioLogueado = _idUsuarioLogueado;
            this.idUsuarioAutorizo = _idUsuarioAutorizo;
        }
        public int idArqueo { get; private set; }
        public int idSucursal { get; private set; }
        public int idCaja { get; private set; }
        public decimal montoSistema { get; private set; }
        public decimal montoReal { get; private set; } 
        public DateTime fechaRegistro { get; private set; }
        public int idUsuarioLogueado { get; private set; }
        public int idUsuarioAutorizo { get; private set; }


    }
}
