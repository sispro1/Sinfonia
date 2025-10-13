using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FabricaEnlaceBanco.Auxiliares
{
    class GeneradorCadenasBancomer
    {
        String codTransacion = String.Empty;
        String numTerminal = String.Empty;
        String numSesion = String.Empty;
        String numSecuenciaTransaccion = String.Empty;
        String importeTransaccion = String.Empty;
        String propina = String.Empty;
        String folio = String.Empty;
        String capacidadEMV = String.Empty;
        String tipoLectorTarjeta = String.Empty;
        String capacidadCVV2 = String.Empty;
        String mesesFinanciamiento = String.Empty;
        String parcializacionPagos = String.Empty;
        String promociones = String.Empty;
        String tipoMoneda = String.Empty;
        String autorizacion = String.Empty;
        String modoIngresoTarjeta = String.Empty;
        String CVV2CVC2 = String.Empty;
        String trackII = String.Empty;
        String numSecuenciaTarjeta = String.Empty;
        String importeCashBackCashAdvance = String.Empty;
        String fechaHoraComercioPagare = String.Empty;
        String refComercio = String.Empty;
        String otroImporte = String.Empty;
        String claveOperador = String.Empty;
        String afiliacion = String.Empty;
        String numCuarto = String.Empty;
        String refFinanciera = String.Empty;
        String filler1 = String.Empty;
        String filler2 = String.Empty;
        String filler3 = String.Empty;
        String longitudPagosMultipagos = String.Empty;
        String identificador = String.Empty;

        string idUsuario = ("00000" + Sesion.usuario.idUsuario);
        string pinPadId = String.Empty;
        string noAfiliacion = String.Empty;
        string noTerminal = String.Empty;

        public GeneradorCadenasBancomer() {
            idUsuario = idUsuario.Substring((idUsuario.Length - 6), 6);
        }

        public void establecerPinPadId(string _pinPadId) {
            pinPadId = _pinPadId;
        }

        public void establecerAfiliacion(string _afiliacion) {
            noAfiliacion = _afiliacion;
        }

        public void establecerNoTerminal(string _noTerminal)
        {
            noTerminal = _noTerminal;
        }

        private String generarCadena() {
            if (codTransacion.Length != 3)
                throw new Exception("Codigo de transación incorrecto");
            if (numTerminal.Length != 8)
                throw new Exception("Número de terminal incorrecto");
            if (numSesion.Length != 4)
                throw new Exception("Número de sesión incorrecto");
            if (numSecuenciaTransaccion.Length != 4)
                throw new Exception("Número secuencia transacción incorrecto");
            if (importeTransaccion.Length != 12)
                throw new Exception("Importe transacción incorrecto");
            if (propina.Length != 12)
                throw new Exception("Propina incorrecto");
            if (folio.Length != 7)
                throw new Exception("Folio incorrecto");
            if (capacidadEMV.Length != 1)
                throw new Exception("Capacidad EMV incorrecto");
            if (tipoLectorTarjeta.Length != 1)
                throw new Exception("Tipo lector tarjeta incorrecto");
            if (capacidadCVV2.Length != 1)
                throw new Exception("Capacidad CVV2 incorrecto");
            if (mesesFinanciamiento.Length != 2)
                throw new Exception("Meses de financiamiento incorrecto");
            if (parcializacionPagos.Length != 2)
                throw new Exception("Parcialización de pagos incorrecto");
            if (promociones.Length != 2)
                throw new Exception("Promociones incorrecto");
            if (tipoMoneda.Length != 1)
                throw new Exception("Tipo moneda incorrecto");
            if (autorizacion.Length != 6)
                throw new Exception("Autorización incorrecto");
            if (modoIngresoTarjeta.Length != 2)
                throw new Exception("Modo ingreso tarjeta incorrecto");
            if (CVV2CVC2.Length != 4)
                throw new Exception("CVV2CVC2 incorrecto");
            if (trackII.Length != 40)
                throw new Exception("TrackII incorrecto");
            if (numSecuenciaTarjeta.Length != 3)
                throw new Exception("Número secuencia tarjeta incorrecto");
            if (importeCashBackCashAdvance.Length != 12)
                throw new Exception("Importe cashback cash advance incorrecto");
            if (fechaHoraComercioPagare.Length != 12)
                throw new Exception("Fecha y hora comercio incorrecto");
            if (refComercio.Length != 45)
                throw new Exception("Referencia comercio incorrecto");
            if (otroImporte.Length != 12)
                throw new Exception("Otro importe incorrecto");
            if (claveOperador.Length != 6)
                throw new Exception("Clave operador incorrecto");
            if (afiliacion.Length != 8)
                throw new Exception("Afiliación incorrecto");
            if (numCuarto.Length != 4)
                throw new Exception("Número cuarto incorrecto");
            if (refFinanciera.Length != 8)
                throw new Exception("Referencia financiera incorrecto");
            if (filler1.Length != 1)
                throw new Exception("Filler1 incorrecto");
            if (filler2.Length != 3)
                throw new Exception("Filler2 incorrecto");
            if (filler3.Length != 3)
                throw new Exception("Filler3 incorrecto");
            if (longitudPagosMultipagos.Length != 4)
                throw new Exception("Longitud pagos multipagos incorrecto");
            if (identificador.Length != 2)
                throw new Exception("Identificador incorrecto");


            return
                codTransacion +
                numTerminal +
                numSesion +
                numSecuenciaTransaccion +
                importeTransaccion +
                propina +
                folio +
                capacidadEMV +
                tipoLectorTarjeta +
                capacidadCVV2 +
                mesesFinanciamiento +
                parcializacionPagos +
                promociones +
                tipoMoneda +
                autorizacion +
                modoIngresoTarjeta +
                CVV2CVC2 +
                trackII +
                numSecuenciaTarjeta +
                importeCashBackCashAdvance +
                fechaHoraComercioPagare +
                refComercio +
                otroImporte +
                claveOperador +
                afiliacion +
                numCuarto +
                refFinanciera +
                filler1 +
                filler2 +
                filler3 +
                longitudPagosMultipagos +
                identificador;
        }

        public String obtenerCadenaCargaLlaves(string con) {
            string consecutivo = "0000" + con;
            consecutivo = consecutivo.Substring(consecutivo.Length - 4, 4);
            //return carga_llaves;
            codTransacion = "092";
            numTerminal = noTerminal;
            numSesion = "0002";
            numSecuenciaTransaccion = consecutivo;
            importeTransaccion = "000000000000";
            propina = "000000000000";
            folio = "0000000";
            capacidadEMV = "3";
            tipoLectorTarjeta = "8";
            capacidadCVV2 = "0";
            mesesFinanciamiento = "00";
            parcializacionPagos = "00";
            promociones = "00";
            tipoMoneda = "0";
            autorizacion = "      ";
            modoIngresoTarjeta = "01";
            CVV2CVC2 = "    ";
            trackII = "                                        ";
            numSecuenciaTarjeta = "   ";
            importeCashBackCashAdvance = "000000000000";
            fechaHoraComercioPagare = DateTime.Now.ToString("yMMddHHmmss");
            refComercio = "                                             ";
            otroImporte = "000000000000";
            claveOperador = "      ";
            //afiliacion = "07036401";
            afiliacion = noAfiliacion;
            numCuarto = "0000";
            refFinanciera = "00000000";
            filler1 = "0";
            filler2 = "000";
            filler3 = "000";
            longitudPagosMultipagos = "0000";
            identificador = "0000";

            return
                codTransacion +
                numTerminal +
                numSesion +
                numSecuenciaTransaccion +
                importeTransaccion +
                propina +
                folio +
                capacidadEMV +
                tipoLectorTarjeta +
                capacidadCVV2 +
                mesesFinanciamiento +
                parcializacionPagos +
                promociones +
                tipoMoneda +
                autorizacion +
                modoIngresoTarjeta +
                CVV2CVC2 +
                trackII +
                numSecuenciaTarjeta +
                importeCashBackCashAdvance +
                fechaHoraComercioPagare +
                refComercio +
                otroImporte +
                claveOperador +
                afiliacion +
                numCuarto +
                refFinanciera +
                filler1 +
                filler2 +
                filler3 +
                longitudPagosMultipagos +
                identificador;
        }

        public String obtenerCadenaTeleCargaActualizacion(String consecutivo)
        {
            string con = "0000" + consecutivo;
            con = con.Substring(con.Length - 4, 4);
            codTransacion = "070";
            numTerminal = noTerminal;
            numSesion = "0000";
            numSecuenciaTransaccion = con;
            importeTransaccion = "000000000000";
            propina = "000000000000";
            folio = "0000000";
            capacidadEMV = "3";
            tipoLectorTarjeta = "8";
            capacidadCVV2 = "0";
            mesesFinanciamiento = "00";
            parcializacionPagos = "00";
            promociones = "00";
            tipoMoneda = "0";
            autorizacion = "      ";
            modoIngresoTarjeta = "01";
            CVV2CVC2 = "    ";
            trackII = "                                        ";
            numSecuenciaTarjeta = "   ";
            importeCashBackCashAdvance = "000000000000";
            fechaHoraComercioPagare = DateTime.Now.ToString("yMMddHHmmss");
            refComercio = "                                             ";
            otroImporte = "000000000000";
            claveOperador = idUsuario;
            //afiliacion = "07036401";
            afiliacion = noAfiliacion;
            numCuarto = "    ";
            refFinanciera = "00000000";
            filler1 = "0";
            filler2 = "000";
            filler3 = "000";
            longitudPagosMultipagos = "0000";
            identificador = "05";
            
            return generarCadena();
        }

        public String obtenerCadenaVenta(decimal _importe, String consecutivo)
        {
            string importe = "000000000000" + _importe.ToString("0.00").Replace(".", "");
            string con = "0000" + consecutivo;
            importe = importe.Substring(importe.Length - 12, 12);
            con = con.Substring(con.Length - 4, 4);
            codTransacion = "001";
            numTerminal = noTerminal;
            numSesion = "0000";
            numSecuenciaTransaccion = con;
            importeTransaccion = importe;
            propina = "000000000000";
            folio = "0000000";
            capacidadEMV = "3";
            tipoLectorTarjeta = "8";
            capacidadCVV2 = "0";
            mesesFinanciamiento = "00";
            parcializacionPagos = "00";
            promociones = "00";
            tipoMoneda = "0";
            autorizacion = "      ";
            modoIngresoTarjeta = "  ";
            CVV2CVC2 = "    ";
            trackII = "                                        ";
            numSecuenciaTarjeta = "   ";
            importeCashBackCashAdvance = "000000000000";
            fechaHoraComercioPagare = DateTime.Now.ToString("yMMddHHmmss");
            refComercio = "                                             ";
            otroImporte = "000000000000";
            claveOperador = idUsuario;
            //afiliacion = "07036401";
            afiliacion = noAfiliacion;
            numCuarto = "    ";
            refFinanciera = "00000000";
            filler1 = "0";
            filler2 = "000";
            filler3 = "000";
            longitudPagosMultipagos = "0000";
            identificador = "05";

            return generarCadena();
        }
    }
}
