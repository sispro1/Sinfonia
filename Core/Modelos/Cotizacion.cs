using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class Cotizacion
    {
        public Cotizacion(int _idSucursal, int _idCaja, int _idCliente, string _nombreCliente, string _observaciones, decimal _subtotal, decimal _descuento, decimal _totalNeto, int _idUsuario)
        {
            this.idSucursal = _idSucursal;
            this.idCaja = _idCaja;
            this.idCliente = _idCliente;
            this.nombreCliente = _nombreCliente;
            this.observaciones = _observaciones;
            this.subtotal = _subtotal;
            this.descuento = _descuento;
            this.totalNeto = _totalNeto;
            this.idUsuario = _idUsuario;
        }
        public int idSucursal { get; private set; }
        public int idCaja { get; private set; }
        public int idCliente { get; private set; }
        public string nombreCliente { get; set; }
        public string observaciones { get; set; }
        public decimal subtotal { get; private set; }
        public decimal descuento { get; private set; }
        public decimal totalNeto { get; private set; }
        public DateTime fechaRegistro { get; private set; }
        public int idUsuario { get; private set; }
        public int idVenta { get; private set; }
    }
}
