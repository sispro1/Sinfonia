using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class TransaccionBanco
    {
        public TransaccionBanco(int _idTransaccion, int _idSucursal, int _idCaja, int _idTicket, string _folioTicket, int _idMovimientoCaja, string _folioMovCaja, bool _autorizado, int _idValeTransDevolucion, decimal _importe, decimal _comision, string _banco, string _referencia, string _numeroOperacion, string _numeroAutorizacion, int _idUsuario, DateTime _fechaRegistro)
        {
            this.idTransaccion = _idTransaccion;
            this.idSucursal = _idSucursal;
            this.idCaja = _idCaja;
            this.idTicket = _idTicket;
            this.folioTicket = _folioTicket;
            this.idMovimientoCaja = _idMovimientoCaja;
            this.folioMovCaja = _folioMovCaja;
            this.autorizado = _autorizado;
            this.idValeTransDevolucion = _idValeTransDevolucion;
            this.importe = _importe;
            this.comision = _comision;
            this.banco = _banco;
            this.referencia = _referencia;
            this.numeroOperacion = _numeroOperacion;
            this.numeroAutorizacion = _numeroAutorizacion;
            this.idUsuario = _idUsuario;
            this.fechaRegistro = _fechaRegistro;
        }

        //public TransaccionBanco(int _idTransaccion, int _idSucursal, int _idCaja, int _idTicket, string _folioTicket, int _idMovimientoCaja, string _folioMovCaja, bool _autorizado, int _idValeTransDevolucion, decimal _importe, decimal _comision, string _banco, string _referencia, string _numeroOperacion, string _numeroAutorizacion, int _idUsuario, DateTime _fechaRegistro, Decimal _cashback, Decimal _costoServicio)
        //{
        //    this.idTransaccion = _idTransaccion;
        //    this.idSucursal = _idSucursal;
        //    this.idCaja = _idCaja;
        //    this.idTicket = _idTicket;
        //    this.folioTicket = _folioTicket;
        //    this.idMovimientoCaja = _idMovimientoCaja;
        //    this.folioMovCaja = _folioMovCaja;
        //    this.autorizado = _autorizado;
        //    this.idValeTransDevolucion = _idValeTransDevolucion;
        //    this.importe = _importe;
        //    this.comision = _comision;
        //    this.banco = _banco;
        //    this.referencia = _referencia;
        //    this.numeroOperacion = _numeroOperacion;
        //    this.numeroAutorizacion = _numeroAutorizacion;
        //    this.idUsuario = _idUsuario;
        //    this.fechaRegistro = _fechaRegistro;
        //    this.Cashback = _cashback;
        //    this.costoServicio = _costoServicio;
        //}
        public TransaccionBanco(int _idSucursal, int _idCaja, decimal _importe, decimal _comision, string _banco, string _referencia, string _numeroOperacion, string _numeroAutorizacion, int _idUsuario)
        {
            this.idSucursal = _idSucursal;
            this.idCaja = _idCaja;
            this.importe = _importe;
            this.comision = _comision;
            this.banco = _banco;
            this.referencia = _referencia;
            this.numeroOperacion = _numeroOperacion;
            this.numeroAutorizacion = _numeroAutorizacion;
            this.idUsuario = _idUsuario;
        }
        public TransaccionBanco(int _idSucursal, int _idCaja, decimal _importe, decimal _comision, string _banco, string _referencia, string _numeroOperacion, string _numeroAutorizacion, int _idUsuario, Decimal _cashback, Decimal _costoServicio,int _meses)
        {
            this.idSucursal = _idSucursal;
            this.idCaja = _idCaja;
            this.importe = _importe;
            this.comision = _comision;
            this.banco = _banco;
            this.referencia = _referencia;
            this.numeroOperacion = _numeroOperacion;
            this.numeroAutorizacion = _numeroAutorizacion;
            this.idUsuario = _idUsuario;
            this.Cashback = _cashback;
            this.costoServicio = _costoServicio;
            this.meses = _meses;
        }
        public int idTransaccion { get; set; }
        public int idSucursal { get; private set; }
        public int idCaja { get; private set; }
        public int idTicket { get; private set; }
        public string folioTicket { get; private set; }
        public int idMovimientoCaja { get; private set; }
        public string folioMovCaja { get; private set; }
        public bool autorizado { get; private set; }
        public int idValeTransDevolucion { get; private set; }
        public decimal importe { get; private set; }
        public decimal comision { get; private set; }
        public string banco { get; private set; }
        public string referencia { get; private set; }
        public string numeroOperacion { get; private set; }
        public string numeroAutorizacion { get; private set; }
        public int idUsuario { get; private set; }
        public int meses { get; private set; }
        public DateTime fechaRegistro { get; private set; }
        public Decimal Cashback { get; private set; }
        public Decimal costoServicio { get; private set; }
    }
}
