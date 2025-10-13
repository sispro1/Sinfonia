using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class ArticuloCantidades
    {
        public ArticuloCantidades(int _cantidad, decimal _costo, decimal _descuento, decimal _iva, decimal _ieps, decimal _importe) {
            cantidad = _cantidad;
            costo = _costo;
            descuento = _descuento;
            iva = _iva;
            ieps = _ieps;
            importe = _importe;
        }
        public ArticuloCantidades(int _cantidad, decimal _costo, decimal _iva, decimal _ieps, decimal _importe)
        {
            cantidad = _cantidad;
            costo = _costo;
            iva = _iva;
            ieps = _ieps;
            importe = _importe;
        }
        public int cantidad { get; private set; }
        public decimal costo { get; private set; }
        public decimal descuento { get; private set; }
        public decimal iva { get; private set; }
        public decimal ieps { get; private set; }
        public decimal importe { get; private set; }
    }
}
