using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class ResumenCorte
    {
        public int idFormaPago { get; private set; }
        public string nombreFormaPago { get; private set; }
        public decimal dotacionInicial { get; private set; }
        public decimal recibido { get; private set; }
        public decimal incrementos { get; private set; }
        public decimal retInc { get; private set; }
        public decimal retVen { get; private set; }
        public decimal cambio { get; private set; }
        public decimal gastos { get; private set; }
        public decimal subtotal { get; private set; }
        public decimal total { get; private set; }
        public decimal cashback { get; private set; }

        public decimal comision { get; private set; }
        public string descripcionResumen { get; private set; }

        public ResumenCorte(int _idFormaPago, string _nombreFormaPago, decimal _dotacionInicial, decimal _recibido, decimal _incrementos,
        decimal _retInc, decimal _retVen, decimal _cambio, decimal _gastos, decimal _subtotal, decimal _total, decimal _cashback, string _descripcionResumen, decimal _comision)
        {
            this.idFormaPago = _idFormaPago;
            this.nombreFormaPago = _nombreFormaPago;
            this.dotacionInicial = _dotacionInicial;
            this.recibido = _recibido;
            this.incrementos = _incrementos;
            this.retInc = _retInc;
            this.retVen = _retVen;
            this.cambio = _cambio;
            this.gastos = _gastos;
            this.subtotal = _subtotal;
            this.total = _total;
            this.descripcionResumen = _descripcionResumen;
            this.cashback = _cashback;
            this.comision = _comision;
        }


        //   public ResumenCorte(int _idFormaPago, string _nombreFormaPago, decimal _dotacionInicial, decimal _recibido, decimal _incrementos,
        //decimal _retInc, decimal _retVen, decimal _cambio, decimal _gastos, decimal _subtotal, decimal _total, decimal _cashback, string _descripcionResumen)
        //   {
        //       this.idFormaPago = _idFormaPago;
        //       this.nombreFormaPago = _nombreFormaPago;
        //       this.dotacionInicial = _dotacionInicial;
        //       this.recibido = _recibido;
        //       this.incrementos = _incrementos;
        //       this.retInc = _retInc;
        //       this.retVen = _retVen;
        //       this.cambio = _cambio;
        //       this.gastos = _gastos;
        //       this.subtotal = _subtotal;
        //       this.total = _total;
        //       this.descripcionResumen = _descripcionResumen;
        //       this.cashback = _cashback;
        //   }
    }
}