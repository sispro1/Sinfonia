using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class ValeDevolucion
    {
        public int idValeDevolucion { get; private set; }
        public int idSucursal { get; private set; }
        public int idCaja { get; private set; }
        public int idDevolucion { get; private set; }
        public String folio { get; private set; }
        public decimal monto { get; private set; }
        public bool aplicado { get; private set; }
        public int idClient { get; private set; }
        public DateTime fechaRegistro { get; private set; }
        public int idUsuarioLogueado { get; private set; }
        public int idUsuarioAutorizo { get; private set; }

        public ValeDevolucion(int idValeDevolucion, int idSucursal, int idCaja, int idDevolucion, String folio, decimal monto, bool aplicado, int idClient, DateTime fechaRegistro, int idUsuarioLogueado, int idUsuarioAutorizo)
        {
            this.idValeDevolucion = idValeDevolucion;
            this.idSucursal = idSucursal;
            this.idCaja = idCaja;
            this.idDevolucion = idDevolucion;
            this.folio = folio;
            this.monto = monto;
            this.aplicado = aplicado;
            this.idClient = idClient;
            this.fechaRegistro = fechaRegistro;
            this.idUsuarioLogueado = idUsuarioLogueado;
            this.idUsuarioAutorizo = idUsuarioAutorizo;
        }

        public ValeDevolucion(int idSucursal, int idCaja, int idDevolucion, String folio, decimal monto, int idClient, int idUsuarioLogueado, int idUsuarioAutorizo)
        {
            this.idSucursal = idSucursal;
            this.idCaja = idCaja;
            this.idDevolucion = idDevolucion;
            this.folio = folio;
            this.monto = monto;
            this.idClient = idClient;
            this.idUsuarioLogueado = idUsuarioLogueado;
            this.idUsuarioAutorizo = idUsuarioAutorizo;
        }
    }
}
