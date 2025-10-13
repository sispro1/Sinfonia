using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class FormatoTicketBancomer
    {
        public FormatoTicketBancomer() {
            nombreBanco = "BBVA Bancomer";
            nombreComercio = "Abarrotes Casa Vargas";
            domicilioComercio = "Domicilio Casa Vargas";
            leyenda1 = "Por este pagaré me obligo incondicionalmente a pagar a la orden del banco acreditante el importe de este título. Este pagaré procede del contrato de apertura de crédito que el banco acreditante y el tarjetahabiente tienen celebrado";
            leyenda2 = "Pagaré negociable únicamente en Instituciones de Crédito";
        }
        public string nombreBanco { get; set;}
        public string nombreComercio { get; set; }
        public string nombreCliente { get; set; }
        public string domicilioComercio { get; set; }
        public string noAfiliacion { get; set; }
        public string terminal { get; set; }
        public string tipoTransaccion { get; set; } //VENTA, CARGA LLAVES, ETC

        public string tienda { get; set; }
        public string vendedor { get; set; }
        public string noTarjeta { get; set; }
        public string tipoTarjeta { get; set; } //NombreAplicacion
        public string aprobada { get; set; } //Leyenda "APROBADA" - "DECLINADA"
        public string ticket { get; set; }
        public string fechaVencimiento { get; set; }
        public string importe { get; set; }
        public string totalAPagar { get; set; }
        public string noAutorizacion { get; set; }
        public string criptogramaChip { get; set; } //Sólo se muestra en ticket cuando el modo ingreso fue con chip
        public string fechaTransaccion { get; set; }
        public string horaTransaccion { get; set; }
        public string noSecuenciaTNX { get; set; }
        public string noSecuencia { get; set; }
        public string referenciaFinanciera { get; set; }
        public string noRefFinanciera { get; set; }
        public string leyenda1 { get; set; }
        public string leyenda2 { get; set; }
        public string formatoTransaccion { get; set; }
        public bool ventaConPuntos { get; set; }
        public bool conChip { get; set; }
        public string caja { get; set; }
        public string AID { get; set; } //Sólo se muestra en ticket cuando el modo ingreso fue con chip
        public PuntosBancomer puntos { get; set; }
        public int tipoFirma { get; set; } //1: firma electrónica; 2: autorizada sin firma; 3: pedir firma
        public bool fueAprobada { get; set; }
        public string tipoCopia { get; set; }
    }
}
