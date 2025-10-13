using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class Facturacion
    {
        public int id_facturacion { get; private set; }
        public int id_consolidacion { get; private set; }
        public String folio_fiscal { get; private set; }
        public DateTime? fecha_generado { get; private set; }
        public DateTime? fecha_cancelado { get; private set; }
        public DateTime? fecha_devuelto { get; private set; }
        public decimal iva { get; private set; }
        public decimal ieps { get; private set; }
        public decimal descuento { get; private set; }
        public decimal subtotal { get; private set; }
        public decimal total { get; private set; }
        public int  id_cliente { get; private set; }
        public String error { get; private set; }
        public int id_usuario { get; private set; }
        public int idUsoCFDI { get; private set; }
        public Facturacion(int id_facturacion, int id_consolidacion, String folio_fiscal, DateTime? fecha_generado, DateTime? fecha_cancelado,
            DateTime? fecha_devuelto, decimal iva, decimal ieps, decimal descuento, decimal subtotal, decimal total, int id_cliente, int idUsoCFDI)
        {
            this.id_facturacion = id_facturacion;
            this.id_consolidacion = id_consolidacion;
            this.folio_fiscal = folio_fiscal;
            this.fecha_generado = fecha_generado;
            this.fecha_cancelado = fecha_cancelado;
            this.fecha_devuelto = fecha_devuelto;
            this.iva = iva;
            this.ieps = ieps;
            this.descuento = descuento;
            this.subtotal = subtotal;
            this.total = total;
            this.id_cliente = id_cliente;
            this.idUsoCFDI = idUsoCFDI;
        }

        public Facturacion(decimal iva, decimal ieps, decimal descuento, decimal subtotal, decimal total, int id_cliente, int id_usuario, int idUsoCFDI)
        {
            this.iva = iva;
            this.ieps = ieps;
            this.descuento = descuento;
            this.subtotal = subtotal;
            this.total = total;
            this.id_cliente = id_cliente;
            this.id_usuario = id_usuario;
            this.idUsoCFDI = idUsoCFDI;
        }

        public Facturacion(int idFacturacion)
        {
            this.id_facturacion = idFacturacion;
        }

        public void setError(String error)
        {
            this.error = error;
        }

        public void setFolioFiscal(String folioFiscal)
        {
            this.folio_fiscal = folioFiscal;
        }

        public void setIdFacturacion(int idFacturacion)
        {
            this.id_facturacion = idFacturacion;
        }
    }
}
