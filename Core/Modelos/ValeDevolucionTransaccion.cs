using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class ValeDevolucionTransaccion
    {
        public ValeDevolucionTransaccion(int _idValeDevolucionTransaccion, int _idSucursal, int _idCaja, string _folio, decimal _importe, DateTime _fechaRegistro, int _idUsuario, bool _aplicado)
        {
            this.idValeDevolucionTransaccion = _idValeDevolucionTransaccion;
            this.idSucursal = _idSucursal;
            this.idCaja = _idCaja;
            this.folio = _folio;
            this.importe = _importe;
            this.fechaRegistro = _fechaRegistro;
            this.idUsuario = _idUsuario;
            this.aplicado = _aplicado;
        }
        public ValeDevolucionTransaccion(int _idSucursal, int _idCaja, decimal _importe, int _idUsuario)
        {
            this.idSucursal = _idSucursal;
            this.idCaja = _idCaja;
            this.importe = _importe;
            this.idUsuario = _idUsuario;
        }
        public ValeDevolucionTransaccion(int _idValeDevolucionTransaccion, string _folio)
        {
            this.idValeDevolucionTransaccion = _idValeDevolucionTransaccion;
            this.folio = _folio;
        }
        public int idValeDevolucionTransaccion { get; private set; }
        public int idSucursal { get; private set; }
        public int idCaja { get; private set; }
        public string folio { get; private set; }
        public decimal importe { get; private set; }
        public DateTime fechaRegistro { get; private set; }
        public int idUsuario { get; private set; }
        public bool aplicado { get; private set; }
    }
}
