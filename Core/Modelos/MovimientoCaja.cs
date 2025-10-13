using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class MovimientoCaja
    {
        public MovimientoCaja(int _idSucursal, int _idCaja, int _idFormaPago, int _idMovimientoCajaTipo, int _idMovimientoCajaConcepto, decimal _importeTotal, bool _dotacionInicial, string _folio, int  _idUsuarioLogueado, int _idUsuarioAutorizo, int _idValeDevolucion)
        {
            this.idSucursal = _idSucursal;
            this.idCaja = _idCaja;
            this.idFormaPago = _idFormaPago;
            this.idMovimientoCajaTipo = _idMovimientoCajaTipo;
            this.idMovimientoCajaConcepto = _idMovimientoCajaConcepto;
            this.importeTotal = _importeTotal;
            this.dotacionInicial = _dotacionInicial;
            this.folio = _folio;
            this.idUsuarioLogueado = _idUsuarioLogueado;
            this.idUsuarioAutorizo = _idUsuarioAutorizo;
            this.fechaRegistro = DateTime.Now;
            this.idValeDevolucion = _idValeDevolucion;
        }
        public MovimientoCaja(int _idSucursal, int _idCaja, int _idFormaPago, int _idMovimientoCajaTipo, int _idMovimientoCajaConcepto, decimal _importeTotal, bool _dotacionInicial, string _folio, int _idUsuarioLogueado, int _idUsuarioAutorizo, string _observaciones)
        {
            this.idSucursal = _idSucursal;
            this.idCaja = _idCaja;
            this.idFormaPago = _idFormaPago;
            this.idMovimientoCajaTipo = _idMovimientoCajaTipo;
            this.idMovimientoCajaConcepto = _idMovimientoCajaConcepto;
            this.importeTotal = _importeTotal;
            this.dotacionInicial = _dotacionInicial;
            this.folio = _folio;
            this.idUsuarioLogueado = _idUsuarioLogueado;
            this.idUsuarioAutorizo = _idUsuarioAutorizo;
            this.observaciones = _observaciones;
        }

        public void setReferencia(String referencia)
        {
            this.referencia = referencia;
        }


        public void setAutorizacion(String referencia)
        {
            this.codigoAutorizacion = referencia;
        }
        public void setCorporativo(String referencia)
        {
            this.corporativo = referencia == "1" ? true : false; 
        }
        public void setDeducible(String referencia)
        {
            this.deducible = referencia == "1" ? true : false;
        }

        public MovimientoCaja(int _idSucursal, int _idCaja, int _idFormaPago, int _idMovimientoCajaTipo, int _idMovimientoCajaConcepto, decimal _importeTotal, bool _dotacionInicial, string _folio, int _idUsuarioLogueado, int _idUsuarioAutorizo, int _idVenta, string _folioVenta, string _referencia, int _idBanco, int _idValeDevolucion, string _nombreFormaPago, int _idTransaccion, bool _esTarjeta, bool _abreCajon, decimal _comision)
        {
            this.idSucursal = _idSucursal;
            this.idCaja = _idCaja;
            this.idFormaPago = _idFormaPago;
            this.idMovimientoCajaTipo = _idMovimientoCajaTipo;
            this.idMovimientoCajaConcepto = _idMovimientoCajaConcepto;
            this.importeTotal = _importeTotal;
            this.dotacionInicial = _dotacionInicial;
            this.folio = _folio;
            this.idUsuarioLogueado = _idUsuarioLogueado;
            this.idUsuarioAutorizo = _idUsuarioAutorizo;
            this.idValeDevolucion = _idValeDevolucion;
            this.idBanco = _idBanco;
            this.referencia = _referencia;
            this.fechaRegistro = DateTime.Now;
            this.nombreFormaPago = _nombreFormaPago;
            this.idTransaccion = _idTransaccion;
            this.esTarjeta = _esTarjeta;
            this.abreCajon = _abreCajon;
            this.comision = _comision;
        }
        public MovimientoCaja(int _idMovimientoCaja, int _idFormaPago, int _idMovimientoCajaTipo, int _idMovimientoCajaConcepto)
        {
            this.idMovimientoCaja = _idMovimientoCaja;
            this.idFormaPago = _idFormaPago;
            this.idMovimientoCajaTipo = _idMovimientoCajaTipo;
            this.idMovimientoCajaConcepto = _idMovimientoCajaConcepto;
        }
        public int idMovimientoCaja { get; private set; }
        public int idSucursal { get; private set; }
        public int idCaja { get; private set; }
        public int idFormaPago { get; private set; }
        public int idMovimientoCajaTipo { get; private set; }
        public int idMovimientoCajaConcepto { get;  set; }
        public decimal importeTotal { get; private set; }
        public bool dotacionInicial { get; private set; }
        public string folio { get; private set; }
        public int idTiraBanco { get; private set; }
        public string folioVenta { get; set; }
        public int idVenta { get; set; }
        public int idCierre { get; private set; }
        public int idConsolidacion { get; private set; }
        public string codigoAutorizacion { get; private set; }
        public string observaciones { get; private set; }
        public DateTime fechaRegistro { get; private set; }
        public int idUsuarioLogueado { get; private set; }
        public int idUsuarioAutorizo { get; private set; }
        public string referencia { get; private set; }
        public int idBanco { get; private set; }
        public int idValeDevolucion { get; private set; }
        public string nombreFormaPago { get; private set; }
        public int idTransaccion { get; set; }
        public bool esTarjeta { get; set; }
        public bool abreCajon { get; set; }
        public decimal comision { get; set; }
        public bool corporativo { get; private set; }
        public bool deducible { get; private set; }
    }
}
