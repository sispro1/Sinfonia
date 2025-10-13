using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Extensiones;

namespace Core.Modelos
{
    public class FormatoFactura
    {
        public String tipoRedondeo { get; set; }
        public DateTime fecha { get; set; }
        public String formaPago { get; set; }
        public decimal subTotal { get; set; }
        public decimal descuento { get; set; }
        public String condicionesPago { get; set; }
        public String moneda { get; set; }
        public decimal total { get; set; }
        public String tipoComprobante { get; set; }
        public String metodoPago { get; set; }
        public String cpExpedicion { get; set; }
        public String serie { get; set; }
        public String folio { get; set; }

        //02
        public String rfc { get; set; }
        public String nombre { get; set; }
        public String residenciaFiscal { get; set; }
        public String usoCFDI { get; set; }

        public List<FormatoFacturaConcepto> conceptos { get; set; }

        //04 traslados
        //public decimal tasa { get; set; }
        //public String claveImpuesto { get; set; }
        //public decimal importe { get; set; }
        //public String tipoFactor { get; set; }
        public List<FormatoFacturaTraslado> traslados { get; set; }

        //04TI
        public decimal totalTraslados { get; set; }


        private String conceptosString()
        {
            String res = "";
            foreach (var item in conceptos)
            {
                res += item.ToString(tipoRedondeo);
            }

            return res;
        }

        private String conceptosStringToValid()
        {
            String res = "";
            foreach (var item in conceptos)
            {
                res += "\n" +item.ToString(tipoRedondeo);
            }

            return res;
        }
        private String trasladosString()
        {
            String res = "";
            foreach (var item in traslados)
            {
                res += item.ToString(false, tipoRedondeo);
            }

            return res;
        }

        public override String ToString()
        {
            String res = "#01@|" + fecha.ToString("yyyy-MM-ddThh:mm:ss") + "|" + formaPago + "|" + subTotal.formatoDecimal() + "|" + descuento.formatoDecimal() + "|" + condicionesPago + "|" + moneda + "|" + total.formatoDecimal() + "|" + tipoComprobante + "|" + metodoPago + "|" + cpExpedicion + "|" + serie + "|" + folio + "|||||";
            res += "#02@|" + rfc + "|" + nombre + "|" + residenciaFiscal + "||" + usoCFDI;
            res += conceptosString();
            res += trasladosString();
            res += "#04TI@|" + totalTraslados.formatoDecimal() + "|0.00|";

            return res;
        }

        public String ToValid()
        {
            String res = "#01@|" + fecha.ToString("yyyy-MM-ddThh:mm:ss") + "|" + formaPago + "|" + subTotal.formatoDecimal() + "|" + descuento.formatoDecimal() + "|" + condicionesPago + "|" + moneda + "|" + total.formatoDecimal() + "|" + tipoComprobante + "|" + metodoPago + "|" + cpExpedicion + "|" + serie + "|" + folio + "|||||";
            res += "\n#02@|" + rfc + "|" + nombre + "|" + residenciaFiscal + "||" + usoCFDI;
            res += conceptosStringToValid();
            res += "\n" +trasladosString();
            res += "\n#04TI@|" + totalTraslados.formatoDecimal() + "|0.00|";

            return res;
        }

        public FormatoFactura(String tipoRedondeo)
        {
            this.tipoRedondeo = tipoRedondeo;
        }
    }
}
