using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class TiraBanco
    {
        public int idTiraBanco { get; private set; }
        public int idSucursal { get; private set; }
        public int idCaja { get; private set; }
        public int idFolioInicial { get; private set; }
        public String folioInicial { get; private set; }
        public int idFolioFinal { get; private set; }
        public String folioFinal { get; private set; }
        public Decimal montoTotal { get; private set; }
        public String folioPanamericano { get; private set; }
        public String observaciones { get; private set; }
        public DateTime fechaRegistro { get; private set; }
        public int idUsuarioLogueado { get; private set; }
        public int idUsuarioAutorizo { get; private set; }


        public TiraBanco(int idTiraBanco, int idSucursal, int idCaja, int idFolioInicial, String folioInicial, int idFolioFinal, String folioFinal, Decimal montoTotal, String folioPanamericano, String observaciones, DateTime fechaRegistro, int idUsuarioLogueado, int idUsuarioAutorizo)
        {
            this.idTiraBanco = idTiraBanco;
            this.idSucursal = idSucursal;
            this.idCaja = idCaja;
            this.idFolioInicial =idFolioInicial; 
            this.folioInicial = folioInicial;
            this.idFolioFinal = idFolioFinal;
            this.folioFinal = folioFinal;
            this.montoTotal = montoTotal;
            this.folioPanamericano = folioPanamericano;
            this.observaciones = observaciones;
            this.fechaRegistro = fechaRegistro;
            this.idUsuarioLogueado = idUsuarioLogueado;
            this.idUsuarioAutorizo = idUsuarioAutorizo;
        }

        public TiraBanco(int idSucursal, int idCaja, int idFolioInicial, String folioInicial, int idFolioFinal, String folioFinal, Decimal montoTotal, String folioPanamericano, String observaciones, int idUsuarioLogueado, int idUsuarioAutorizo)
        {
            this.idSucursal = idSucursal;
            this.idCaja = idCaja;
            this.idFolioInicial = idFolioInicial;
            this.folioInicial = folioInicial;
            this.idFolioFinal = idFolioFinal;
            this.folioFinal = folioFinal;
            this.montoTotal = montoTotal;
            this.folioPanamericano = folioPanamericano;
            this.observaciones = observaciones;
            this.idUsuarioLogueado = idUsuarioLogueado;
            this.idUsuarioAutorizo = idUsuarioAutorizo;
        }
    }
}
