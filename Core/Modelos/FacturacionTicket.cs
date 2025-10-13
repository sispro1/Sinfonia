using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class FacturacionTicket
    {
        public FacturacionTicket(string _folio, int _articulos, int _descuento, DateTime _fecha, decimal _ieps, decimal _iva, decimal _subtotal, decimal _total) {
            this.folio = _folio;
            this.articulos = _articulos;
            this.descuento = _descuento;
            this.fecha = _fecha;
            this.ieps = _ieps;
            this.iva = _iva;
            this.subtotal = _subtotal;
            this.total = _total;
        }

        public string folio { get; private set; }
        public decimal total { get; private set; }
        public decimal subtotal { get; private set; }
        public DateTime fecha { get; private set; }
        public decimal iva { get; private set; }
        public decimal ieps { get; private set; }
        public int descuento { get; private set; }
        public int articulos { get; private set; }
    }
}
