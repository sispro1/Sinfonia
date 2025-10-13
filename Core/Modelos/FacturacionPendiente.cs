using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class FacturacionPendiente
    {
        public int id_facturacion { get; private set; }
        public int id_consolidacion { get; private set; }
        public DateTime? fecha_generado { get; private set; }
        public String venta { get; private set; }
        public decimal subtotal { get; private set; }
        public decimal impuestos { get; private set; }
        public decimal descuento { get; private set; }
        public decimal total { get; private set; }
        public String detalleError { get; private set; }
        public int idCliente { get; private set; }
        public String nombre { get; private set; }
        public String usoCFDI { get; private set; }
        public int idUsoCFDI { get; private set; }

        public FacturacionPendiente(int id_facturacion, int id_consolidacion, DateTime? fecha_generado, String venta, decimal subtotal, decimal impuestos, decimal descuento, decimal total, String detalleError, int idCliente, String usoCFDI, int idUsoCFDI, String nombre)
        {
            this.id_facturacion = id_facturacion;
            this.id_consolidacion = id_consolidacion;
            this.fecha_generado = fecha_generado;
            this.venta = venta;
            this.subtotal = subtotal;
            this.descuento = descuento;
            this.impuestos = impuestos;
            this.total = total;
            this.detalleError = detalleError;
            this.idCliente = idCliente;
            this.nombre = nombre;
            this.usoCFDI = usoCFDI;
            this.idUsoCFDI = idUsoCFDI;
        }
    }
}
