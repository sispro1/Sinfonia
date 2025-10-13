using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Extensiones;

namespace Core.Modelos
{
    public class FormatoFacturaConcepto
    {
        //03
        public decimal cantidad { get; set; }
        public String unidadMedida { get; set; }
        public String descripcion { get; set; }
        public decimal valorUnitario { get; set; }
        public decimal importe { get; set; }
        public String numIdentificacion { get; set; }
        public String claveProductoServicio { get; set; }
        public String claveUnidad { get; set; }
        public decimal descuento { get; set; }
        public List<FormatoFacturaTraslado> impuesto { get; set; }
        public decimal iva { get; set; }
        public decimal ieps { get; set; }
        public decimal subtotal { get; set; }

        public FormatoFacturaConcepto() { }
        public FormatoFacturaConcepto(decimal cantidad, 
        String unidadMedida, 
        String descripcion, 
        decimal valorUnitario, 
        decimal importe, 
        String numIdentificacion, 
        String claveProductoServicio, 
        String claveUnidad, 
        decimal descuento, 
        List<FormatoFacturaTraslado> impuesto)
        {
            this.cantidad = cantidad;
            this.unidadMedida = unidadMedida;
            this.descripcion = descripcion;
            this.valorUnitario = valorUnitario;
            this.importe = importe;
            this.numIdentificacion = numIdentificacion; 
            this.claveProductoServicio = claveProductoServicio;
            this.claveUnidad = claveUnidad;
            this.descuento = descuento;
            this.impuesto = impuesto;
        }

        public FormatoFacturaConcepto(decimal cantidad,
        String unidadMedida,
        String descripcion,
        decimal valorUnitario,
        decimal importe,
        String numIdentificacion,
        String claveProductoServicio,
        String claveUnidad,
        decimal descuento,
        List<FormatoFacturaTraslado> impuesto, decimal iva, decimal ieps, decimal subtotal)
        {
            this.cantidad = cantidad;
            this.unidadMedida = unidadMedida;
            this.descripcion = descripcion;
            this.valorUnitario = valorUnitario;
            this.importe = importe;
            this.numIdentificacion = numIdentificacion;
            this.claveProductoServicio = claveProductoServicio;
            this.claveUnidad = claveUnidad;
            this.descuento = descuento;
            this.impuesto = impuesto;
            this.iva = iva;
            this.ieps = ieps;
            this.subtotal = subtotal;
        }

        private String impuestoString(String tipoRedondeo)
        {
            String res = "";
            foreach (var item in impuesto)
            {
                res += item.ToString(true, tipoRedondeo);
            }

            return res;
        }

        public String ToString(String tipoRedondeo)
        {
            return "#03@|" + cantidad.formatoDecimal() + "|" + unidadMedida + "|" + descripcion.Replace("#","No.") + "|" + valorUnitario + "|" + importe + "|" + numIdentificacion + "|" + claveProductoServicio + "|" + claveUnidad + "|" + descuento.formatoDecimal() + "|" + impuestoString(tipoRedondeo) + "||||";
        }
    }
}
