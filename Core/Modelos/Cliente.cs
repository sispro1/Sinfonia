using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class Cliente
    {
        //public Cliente(int _idCliente, string _nombre, string _observaciones, int _idFormaPago, string _telefono1, string _telefono2, int _puntosAcumulados, int _puntosCobrados, decimal _saldoFavor, DateTime _ultimaCompra, DateTime _fechaAlta, int _idDatosFacturacion, bool _activo)
        //{
        //    this.idCliente = _idCliente;
        //    this.nombre = _nombre;
        //    this.observaciones = _observaciones;
        //    this.idFormaPago = _idFormaPago;
        //    this.telefono1 = _telefono1;
        //    this.telefono2 = _telefono2;
        //    this.puntosAcumulados = _puntosAcumulados;
        //    this.puntosCobrados = _puntosCobrados;
        //    this.saldoFavor = _saldoFavor;
        //    this.ultimaCompra = _ultimaCompra;
        //    this.fechaAlta = _fechaAlta;
        //    this.idDatosFacturacion = _idDatosFacturacion;
        //    this.activo = _activo;
        //}

        public Cliente(int _idCliente, string _nombre, string _observaciones, int _idFormaPago, string _telefono1, string _telefono2, int _puntosAcumulados, int _puntosCobrados, decimal _saldoFavor, DateTime _ultimaCompra, DateTime _fechaAlta, int _idDatosFacturacion, bool _activo, bool _sinFactura)
        {
            this.idCliente = _idCliente;
            this.nombre = _nombre;
            this.observaciones = _observaciones;
            this.idFormaPago = _idFormaPago;
            this.telefono1 = _telefono1;
            this.telefono2 = _telefono2;
            this.puntosAcumulados = _puntosAcumulados;
            this.puntosCobrados = _puntosCobrados;
            this.saldoFavor = _saldoFavor;
            this.ultimaCompra = _ultimaCompra;
            this.fechaAlta = _fechaAlta;
            this.idDatosFacturacion = _idDatosFacturacion;
            this.activo = _activo;
            this.sinFactura = _sinFactura;
        }

        public Cliente( string _nombre, string _observaciones, int _idFormaPago, string _telefono1,  int _idDatosFacturacion, bool _activo)
        {
            this.nombre = _nombre;
            this.observaciones = _observaciones;
            this.idFormaPago = _idFormaPago;
            this.telefono1 = _telefono1;
            this.idDatosFacturacion = _idDatosFacturacion;
            this.activo = _activo;
        }
        public Cliente(string _nombre, string _observaciones, int _idFormaPago, string _telefono1, int _idDatosFacturacion, bool _activo, bool _sinFactura)
        {
            this.nombre = _nombre;
            this.observaciones = _observaciones;
            this.idFormaPago = _idFormaPago;
            this.telefono1 = _telefono1;
            this.idDatosFacturacion = _idDatosFacturacion;
            this.activo = _activo;
            this.sinFactura = _sinFactura;
        }
        public Cliente(string _nombre, string _observaciones, int _idFormaPago, string _telefono1, int _idDatosFacturacion)
        {
            this.nombre = _nombre;
            this.observaciones = _observaciones;
            this.idFormaPago = _idFormaPago;
            this.telefono1 = _telefono1;
            this.idDatosFacturacion = _idDatosFacturacion;
        }

        public Cliente(int _idCliente, string _nombre, string _observaciones, int _idFormaPago, string _telefono1, bool _activo)
        {
            this.idCliente = _idCliente;
            this.nombre = _nombre;
            this.observaciones = _observaciones;
            this.idFormaPago = _idFormaPago;
            this.telefono1 = _telefono1;
            this.activo = _activo;
        }
        

        public int idCliente { get; private set; }
        public string nombre { get; private set; }
        public string observaciones { get; private set; }
        public int idFormaPago { get; private set; }
        public string telefono1 { get; private set; }
        public string telefono2 { get; private set; }
        public int puntosAcumulados { get; private set; }
        public int puntosCobrados { get; private set; }
        public decimal saldoFavor { get; private set; }
        public DateTime ultimaCompra { get; private set; }
        public DateTime fechaAlta { get; private set; }
        public int idDatosFacturacion { get; private set; }
        public bool activo { get; private set; }
        public bool sinFactura { get; private set; }
    }
}