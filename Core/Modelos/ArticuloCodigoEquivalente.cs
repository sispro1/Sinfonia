using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class ArticuloCodigoEquivalente
    {
        //public ArticuloCodigoEquivalente(int id, string codigo, bool aUnidadCompra) {
        //    this.idArticulo = id;
        //    this.codigoBarras = codigo;
        //    this.aUnidadCompra = aUnidadCompra;
        //}

        public ArticuloCodigoEquivalente(long _numero, int _idArticuloEquivalente, int _idArticulo, string _codigoBarras, decimal _cantidadVenta, DateTime _fechaAlta, bool _activo) {
            this.numero = _numero;
            this.idArticuloEquivalente = _idArticuloEquivalente;
            this.idArticulo = _idArticulo;
            this.codigoBarras = _codigoBarras;
            this.cantidadVenta = _cantidadVenta;
            this.fechaAlta = _fechaAlta;
            this.activo = _activo;
        }

        public ArticuloCodigoEquivalente(int _idArticuloEquivalente, int _idArticulo, string _codigoBarras, decimal _cantidadVenta)
        {
            this.idArticuloEquivalente = _idArticuloEquivalente;
            this.idArticulo = _idArticulo;
            this.codigoBarras = _codigoBarras;
            this.cantidadVenta = _cantidadVenta;
        }

        public long numero { get; private set; }
        public int idArticuloEquivalente { get; private set; }
        public int idArticulo { get; private set; }
        public String codigoBarras { get; private set; }
        public decimal cantidadVenta { get; private set; }
        public DateTime fechaAlta { get; private set; }
        public Boolean activo { get; private set; }

    }
}
