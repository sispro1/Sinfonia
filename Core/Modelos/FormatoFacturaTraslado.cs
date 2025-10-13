using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Extensiones;

namespace Core.Modelos
{
    public class FormatoFacturaTraslado
    {
        //TRA concepto
        public Decimal baseImpuesto { get; set; }
        public String claveImpuesto { get; set; }
        public String tipoFactor { get; set; }
        public decimal tasa { get; set; }
        public decimal importe { get; set; }

        public FormatoFacturaTraslado() { }

        public FormatoFacturaTraslado(FormatoFacturaTraslado ff)
        {
            this.baseImpuesto = ff.baseImpuesto;
            this.claveImpuesto = ff.claveImpuesto;
            this.tipoFactor = ff.tipoFactor;
            this.tasa = ff.tasa;
            this.importe = ff.importe;
        }

        public FormatoFacturaTraslado(Decimal baseImpuesto, 
            String claveImpuesto, 
            String tipoFactor, 
            decimal tasa, decimal valorImpuesto)
        {
            this.baseImpuesto = baseImpuesto.formatoDecimal();
            this.claveImpuesto = claveImpuesto;
            this.tipoFactor = tipoFactor;
            this.tasa = tasa;
            this.importe = this.baseImpuesto * tasa;
        }

        public String ToString(bool esConcepto, String tipoRedondeo)
        {
            if(esConcepto){
                if (baseImpuesto == 0)
                {
                    return "";
                }
                else
                {
                    return "%TRA/" + baseImpuesto + "/" + claveImpuesto + "/" + tipoFactor + "/" + tasa.ToString("0.000000") + "/" + importe.manejoRedondeo(tipoRedondeo);
                }
                
            }else{
                return "#04A@|" + tasa.ToString("0.000000") + "|" + claveImpuesto + "|" + importe.manejoRedondeo(tipoRedondeo) + "|" + tipoFactor;
            }
        }
        public class Comparer : IEqualityComparer<FormatoFacturaTraslado>
        {
            public bool Equals(FormatoFacturaTraslado x, FormatoFacturaTraslado y)
            {
                if (x.tasa == y.tasa && string.Equals(x.claveImpuesto, y.claveImpuesto, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
                return false;
            }

            public int GetHashCode(FormatoFacturaTraslado obj)
            {
                return obj.claveImpuesto.GetHashCode();
            }
        }

        public static List<FormatoFacturaTraslado> clonar(List<FormatoFacturaTraslado> list)
        {
            List<FormatoFacturaTraslado> result = new List<FormatoFacturaTraslado>();

            foreach (var item in list)
            {
                result.Add(new FormatoFacturaTraslado(item));
            }

            return result;
        }
    }

    
}
