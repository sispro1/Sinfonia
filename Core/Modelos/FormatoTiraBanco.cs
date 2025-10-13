using Core.Auxiliares;
using System;
using System.Collections.Generic;

namespace Core.Modelos
{
    public class FormatoTiraBanco
    {
        public EsquemaModulos modulo { get; set; }
        public int retiro { get; set; }
        public int tipoMov { get; set; }
        public int concepto { get; set; }
        public String sucursal { get; set; }
        public String cajero { get; set; }
        public String fecha { get; set; }
        public int caja { get; set; }
        public String autorizo { get; set; }
        public String folioPanamericano { get; set; }
        public String folioInicial { get; set; }
        public String folioFinal { get; set; }
        public String descripcion { get; set; }
        public decimal total { get; set; }
        public int totalRetiros { get; set; }
        public String observaciones { get; set; }
        public List<FormatoRetiro> retiros { get; set; }
    }
}