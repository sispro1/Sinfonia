using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FabricaEnlaceBanco.Auxiliares
{
    public static class ErroresBanco
    {
        private const String
            LLAMAR_EMISOR = "Transacción rechazada, llame al emisor.",
            TERMINAL_INVALIDA = "Transacción rechazada, terminal inválida.",
            RETENER = "Transacción rechazada, retener.",
            DECLINADA = "Transacción declinada.",
            OPERACION_NO_SOPORTADA = "Operación no soportada.",
            NO_CONEXION_REINTENTAR = "Error de conexión, reintente.",
            SERVICIO_NO_DISPONIBLE = "Servicio no disponible.",
            ERROR_FORMATO_BANCOMER = "Error en el mensaje de comunicación, informar a corporativo.",
            TARJETA_EXPIRADA = "Tarjeta expirada.",
            COD_SEG_ERRORNEO = "Código de seguridad erroneo.",
            EXCESO_TRANSACCIONES_RECHAZADAS = "Ha superado el número de transacciones rechazadas.",
            FONDOS_INSUFICIENTES = "Fondos insuficientes.",
            EMISOR_NO_RESPONDE = "Emisor no disponible.",
            TRANSACCION_YA_HECHA = "Esta transacción ya se realizó con éxito anteriormente.",
            REGISTRAR_TERMINAL = "Registrar terminal, informar a corporativo.",
            INGRESE_CVV = "Ingrese CVV.";

        public const String
            ERROR_NO_UNIFICADO = "ERROR_NO_UNIFICADO";

        public static String obtenerErrorBancomer(String codigo) {
            String error = "";
            switch (codigo)
            {
                case "01":
                    error = LLAMAR_EMISOR;
                    break;
                case "03":
                    error = TERMINAL_INVALIDA;
                    break;
                case "04":
                    error = RETENER;
                    break;
                case "05":
                    error = DECLINADA;
                    break;
                case "08":
                    error = OPERACION_NO_SOPORTADA;
                    break;
                case "19":
                    error = NO_CONEXION_REINTENTAR;
                    break;
                case "28":
                    error = SERVICIO_NO_DISPONIBLE;
                    break;
                case "30":
                    error = ERROR_FORMATO_BANCOMER;
                    break;
                case "33":
                    error = TARJETA_EXPIRADA;
                    break;
                case "48":
                    error = INGRESE_CVV;
                    break;
                case "49":
                    error = COD_SEG_ERRORNEO;
                    break;
                case "50":
                    error = EXCESO_TRANSACCIONES_RECHAZADAS;
                    break;
                case "51":
                    error = FONDOS_INSUFICIENTES;
                    break;
                case "81":
                    error = EMISOR_NO_RESPONDE;
                    break;
                case "82":
                    error = SERVICIO_NO_DISPONIBLE;
                    break;
                case "87":
                    error = TRANSACCION_YA_HECHA;
                    break;
                case "RI":
                    error = REGISTRAR_TERMINAL;
                    break;
                default:
                    error = ERROR_NO_UNIFICADO;
                    break;
            }
            return error;
        }

        public static String obtenerErrorSantander(int codigo)
        {
            return "error";
        }
    }
}
