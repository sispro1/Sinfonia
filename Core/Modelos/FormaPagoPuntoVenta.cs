using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class FormaPagoPuntoVenta
    {
        public FormaPagoPuntoVenta(FormaDePago _formaPago, string _referencia, decimal _cantidad, int _idBanco, int _idValeDevolucion, string _nombreFormaPago, int _idTransaccion, decimal _comision)
        {
            this.formaPago = _formaPago;
            this.referencia = _referencia;
            this.cantidad = _cantidad;
            this.idBanco = _idBanco;
            this.idValeDevolucion = _idValeDevolucion;
            this.nombreFormaPago = _nombreFormaPago;
            this.idTransaccion = _idTransaccion;
            this.comision = _comision;
        }
        public FormaDePago formaPago { get; private set; }
        public string referencia { get; private set; }
        public decimal cantidad { get; private set; }
        public int idBanco { get; private set; }
        public int idValeDevolucion { get; private set; }
        public string nombreFormaPago { get; private set; }
        public int idTransaccion { get; private set; }
        public decimal comision { get; private set; }
    }
}
