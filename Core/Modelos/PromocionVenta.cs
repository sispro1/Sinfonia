using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class PromocionVenta
    {
        public PromocionVenta(int _idPromocionVenta, int _idPromocion, int _idTicket, int _idArticuloRegalo, decimal _montoCantidad, DateTime _fechaRegistro, decimal _aplicadas)
        {
            this.idPromocionVenta = _idPromocionVenta;
            this.idPromocion = _idPromocion;
            this.idTicket = _idTicket;
            this.idArticuloRegalo = _idArticuloRegalo;
            this.montoCantidad = _montoCantidad;
            this.fechaRegistro = _fechaRegistro;
            this.aplicadas = _aplicadas;
        }
        public PromocionVenta(int _idPromocionVenta, int _idPromocion, int _idTicket, int _idArticuloRegalo, decimal _montoCantidad, DateTime _fechaRegistro)
        {
            this.idPromocionVenta = _idPromocionVenta;
            this.idPromocion = _idPromocion;
            this.idTicket = _idTicket;
            this.idArticuloRegalo = _idArticuloRegalo;
            this.montoCantidad = _montoCantidad;
            this.fechaRegistro = _fechaRegistro;
        }
        public PromocionVenta(int _idPromocion, int _idArticuloRegalo, decimal _montoCantidad, decimal _aplicadas)
        {
            this.idPromocion = _idPromocion;
            this.idArticuloRegalo = _idArticuloRegalo;
            this.montoCantidad = _montoCantidad;
            this.fechaRegistro = DateTime.Now;
            this.aplicadas = _aplicadas;
        }
        public PromocionVenta(int _idPromocionVenta, decimal _aplicadas)
        {
            this.idPromocionVenta = _idPromocionVenta;
            this.aplicadas = _aplicadas;
        }
        public int idPromocionVenta { get; private set; }
        public int idPromocion { get; private set; }
        public int idTicket { get; private set; }
        public int idArticuloRegalo { get; private set; }
        public decimal montoCantidad { get; private set; }
        public DateTime fechaRegistro { get; private set; }
        public decimal aplicadas { get; private set; }
    }
}
