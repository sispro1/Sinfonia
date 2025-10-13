using Core.Interfaces.EnlaceBanco;
using Core.Modelos;
using EglobalBBVA;
using FabricaEnlaceBanco.Auxiliares;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Globalization;
using Core.Auxiliares;
using System.Threading;
using Core.Interfaces.Repositorio;

namespace FabricaEnlaceBanco.Conexiones
{

    /// <summary>
    /// Enum que contiene el tipo de transacciones soportadas por el enlace con Bancomer.
    /// </summary>
    public enum TipoTransaccionBancomer{
        venta,
        ventaPuntos
    }
    /// <summary>
    /// Clase encargada de la conexión con la dll de Bancomer.
    /// </summary>
    public class ConexionBancomer
    {
        PinPadSC pinpadSC = new PinPadSC();
        IMensajesEnPuntoVenta iConexionPV;
        GeneradorCadenasBancomer generador = new GeneradorCadenasBancomer();
        decimal importe;
        bool pagoConPuntos = false;
        ISucursal iSucursal;
        string afiliacion = "";
        string noTerminal = "";

        public ConexionBancomer(IMensajesEnPuntoVenta _iConexionPV, ISucursal _iSucursal)
        {
            iConexionPV = _iConexionPV;
            iSucursal = _iSucursal;
            Result<Sucursal> resSuc = iSucursal.consultarPorId(Sesion.usuario.idSucursal);
            if (resSuc.isSuccess())
            {
                afiliacion = resSuc.getResult().AfiliacionBancomer;
            }
            noTerminal = "00000000" + Sesion.usuario.noCaja;
            noTerminal = noTerminal.Substring(noTerminal.Length - 8, 8);
            generador.establecerAfiliacion(afiliacion);
            generador.establecerNoTerminal(noTerminal);
        }
        /// <summary>
        /// Establece la conexión inicial con el pinpad.
        /// </summary>
        /// <returns></returns>
        public Result<bool> establerConexion()
        {
            pinpadSC.SincronicacionInicial();

            try
            {
                if (!File.Exists(AppDomain.CurrentDomain.BaseDirectory + "\\PinpadConfig.txt"))
                {
                    return new Result<bool>(false, new Error("No existe el archivo " + AppDomain.CurrentDomain.BaseDirectory + "\\PinpadConfig.txt", "ConexionBancomer.establecerConexion"));
                }

                Auxiliares.ClsConfiguracion.LeeDatosFromTXT();
                generador.establecerPinPadId(Auxiliares.ClsConfiguracion.PinPadID);
            }
            catch (Exception Ex)
            {
                return new Result<bool>(false, new Error(Ex.Message, "ConexionBancomer.establecerConexion"));
            }

            if (Auxiliares.ClsConfiguracion.CargaLlave == 1)
            {
                //pinpadSC.fncEglobalBBVA(generador.obtenerCadenaCargaLlaves(Auxiliares.ClsConfiguracion.HeaderConsecutivo.ToString()), 0, "");
                cargaLLavesManual();
                pinpadSC.SincronicacionInicial();
                iConexionPV.mostrarMensajeMB(pinpadSC.Response);
            }
            else if (Auxiliares.ClsConfiguracion.BACTVersion == 1) //Para Actualizar la versión del PinPad Forma Automatica
            {
                String CadEnviar = String.Empty;

                bool actualizar = iConexionPV.mostrarMensajeRespuesta("Actualización PinPad", "Existe actualización disponible para PinPad ¿Dese realizarla?");

                if (actualizar)
                {
                    realizarActualizacion(Auxiliares.ClsConfiguracion.HeaderConsecutivo.ToString());
                }
            }
            else {
                String SA = "0";
                String BCargaLlave = "0";
                String BACT = "0";
                File.Delete(AppDomain.CurrentDomain.BaseDirectory + "/PinpadConfig.txt");
                using (StreamWriter w = File.AppendText(AppDomain.CurrentDomain.BaseDirectory + "/PinpadConfig.txt"))
                {

                    w.WriteLine("IPHOST:" + Auxiliares.ClsConfiguracion.IpHost);
                    w.WriteLine("SOCKETHOST:" + Auxiliares.ClsConfiguracion.PuertoHost);
                    w.WriteLine("PINPADTIMEOUT:" + Auxiliares.ClsConfiguracion.PinpadTimeOut);
                    w.WriteLine("NOMBREPUERTO:" + Auxiliares.ClsConfiguracion.PuertoSerie);
                    w.WriteLine("PINPADID:" + Auxiliares.ClsConfiguracion.PinPadID);
                    w.WriteLine("AFILIACION:" + Auxiliares.ClsConfiguracion.Afiliacion);
                    w.WriteLine("TERMINAL:" + Auxiliares.ClsConfiguracion.Terminal);
                    w.WriteLine("TIMEOUTHOST:" + Auxiliares.ClsConfiguracion.HostTimeOut);
                    w.WriteLine("NOMBRECOMERCIO:" + Auxiliares.ClsConfiguracion.Comercio);
                    w.WriteLine("HEADERCONSECUTIVO:" + Auxiliares.ClsConfiguracion.HeaderConsecutivo);
                    w.WriteLine("FOLIO:" + Auxiliares.ClsConfiguracion.IsFolio);
                    w.WriteLine("LOG:" + Auxiliares.ClsConfiguracion.IsLog);
                    w.WriteLine("DIRUSERDB:" + Auxiliares.ClsConfiguracion.DirUserDB);
                    w.WriteLine("BINESCOMERCIO:" + Auxiliares.ClsConfiguracion.IDBinesComercio);
                    w.WriteLine("SESIONABRIR:" + SA);
                    w.WriteLine("CARGALLAVE:" + BCargaLlave);
                    w.WriteLine("VERSION:" + Auxiliares.ClsConfiguracion.Password); //Solo si la DLL es por Internet
                    w.WriteLine("IMPRESIOND:" + Auxiliares.ClsConfiguracion.Impresion);
                    w.WriteLine("ACTUALIZACION:" + BACT);
                    w.WriteLine("DIRACTPINPAD:" + Auxiliares.ClsConfiguracion.DIRACTVersion);
                    w.WriteLine("CONAUX:" + Auxiliares.ClsConfiguracion.ConAMEX);
                    w.WriteLine("CASH:" + Auxiliares.ClsConfiguracion.Cash);
                    w.Flush();
                    w.Close();

                }
            }

            return new Result<bool>(true, null);
        }
        /// <summary>
        /// Función que realiza la actualización del software del pinpad, requiere de los archivos necesarios en la carpeta especificada en el archivo de configuración.
        /// </summary>
        private void realizarActualizacion(string consecutivo)
        {
            try {
                string cadenaSolicitud = generador.obtenerCadenaTeleCargaActualizacion(consecutivo);
                pinpadSC.fncEglobalBBVA(cadenaSolicitud, 0, "");
                if (pinpadSC.RespDLL != 0)
                {
                    if (pinpadSC.ClsResponse.C05_CodigoRespuesta == String.Empty)
                    {
                        iConexionPV.mostrarMensajeMB(pinpadSC.Response);
                    }
                    else if (pinpadSC.ClsResponse.C05_CodigoRespuesta != "00")
                    {
                        iConexionPV.mostrarMensajeMB(pinpadSC.ClsResponse.C16_Leyenda.Trim());
                    }
                }
                else
                {
                    if (pinpadSC.ClsResponse.ToString() != "")
                    {
                        String Mensaje = pinpadSC.ClsResponse.ToString();
                        iConexionPV.mostrarMensajeMB(Mensaje);
                    }
                }
            }catch(Exception e){
                iConexionPV.mostrarMensajeError(new Error(e.Message, "ConexionBancomer.realizarActualización"));
            }
            
        }
        /// <summary>
        /// Realiza la conexión al pinpad y a la DLL para realizar la transacción solicitada en el parametro tipo.
        /// </summary>
        /// <param name="tipo">Tipo de transacción</param>
        /// <param name="formaPago">Modelo que contiene todos los datos de la forma de pago agregada</param>
        /// <param name="monto">Monto de la transacción a realizar</param>
        /// <returns></returns>
        public Result<ResultBancos> realizaTransaccion(TipoTransaccionBancomer tipo, FormaDePago formaPago, decimal monto, decimal comision){
            Result<ResultBancos> res = new Result<ResultBancos>(null, null);
            ResultBancos resban;
            TransaccionBanco transaccion;
            FormatoTicketBancomer infoTicket;
            String cadenaConexion = String.Empty;
            Error error = null;
            importe = monto;
            pagoConPuntos = false;

            iConexionPV.mostrarMensajePV(TipoMensajePV.mensaje, "Comunicando con pinpad...");
            
            try {
                switch (tipo)
                {
                    case TipoTransaccionBancomer.venta:
                        try
                        {
                            if (!File.Exists(AppDomain.CurrentDomain.BaseDirectory + "\\PinpadConfig.txt"))
                            {
                                //throw new Exception("No existe el archivo " + AppDomain.CurrentDomain.BaseDirectory + "\\PinpadConfig.txt");
                                return new Result<ResultBancos>(null, new Error("No existe el archivo " + AppDomain.CurrentDomain.BaseDirectory + "\\PinpadConfig.txt", "ConexionBancomer.establecerConexion"));
                            }

                            Auxiliares.ClsConfiguracion.LeeDatosFromTXT();
                            cadenaConexion = generador.obtenerCadenaVenta(importe, Auxiliares.ClsConfiguracion.HeaderConsecutivo.ToString());
                        }
                        catch (Exception Ex)
                        {
                            return new Result<ResultBancos>(null, new Error(Ex.Message, "ConexionBancomer.establecerConexion"));
                        }
                        break;
                }
            }catch(Exception ex){
                //iConexionPV.mostrarMensajeError(new Error(ex.Message, "Realizar Actualización"));
                return new Result<ResultBancos>(null, new Error(ex.Message, "ConexionBancomer.realizarTransaccion"));
            }

            pinpadSC.fncEglobalBBVA(cadenaConexion, 0, "");

            if (pinpadSC.RespDLL == 0)
            {
                if (pinpadSC.TnxConPuntos)
                {
                    iConexionPV.mostrarMensajePV(TipoMensajePV.mensaje, "Puede utilizar sus puntos para pagar.");
                    bool pagarPuntos = iConexionPV.mostrarMensajeRespuesta("Pago con puntos", "¿Desea pagar con puntos?");
                    pagoConPuntos = pagarPuntos;
                    if (pagarPuntos)
                    {
                        pinpadSC.fncTerminaProceso(true);
                    }
                    else
                    {
                        pinpadSC.fncTerminaProceso(false);
                    }
                }

                if (pinpadSC.RespDLL == 0)
                {
                    if (pinpadSC.ClsResponse.C05_CodigoRespuesta == String.Empty)
                    {
                        iConexionPV.mostrarMensajePV(TipoMensajePV.error, "Algo salió mal.");
                        infoTicket = obtenerInfoTicket();
                        transaccion = null;

                        res = new Result<ResultBancos>(null, new Error(pinpadSC.Response, "ConexionBancomer.realizaTransaccion"));
                    }
                    else if (pinpadSC.ClsResponse.C05_CodigoRespuesta != "00")
                    {
                        iConexionPV.mostrarMensajePV(TipoMensajePV.error, "Algo salió mal.");
                        String cadError = ErroresBanco.obtenerErrorBancomer(pinpadSC.ClsResponse.C05_CodigoRespuesta);
                        if (cadError.Equals(ErroresBanco.ERROR_NO_UNIFICADO))
                        {
                            error = new Error(pinpadSC.ClsResponse.C16_Leyenda, "ConexionBancomer.realizaTransaccion");
                        }
                        else
                        {
                            error = new Error(cadError, "ConexionBancomer.realizaTransaccion");
                        }
                        infoTicket = obtenerInfoTicket();
                        transaccion = null;
                        resban = new ResultBancos(transaccion, infoTicket, true);
                        res = new Result<ResultBancos>(resban, error);
                    }
                    else
                    {
                        //IMPRIMIR TICKET
                        infoTicket = obtenerInfoTicket();
                        iConexionPV.mostrarMensajePV(TipoMensajePV.mensaje, "Transacción exitosa con la autorización: " + infoTicket.noAutorizacion);
                        iConexionPV.mostrarMensajeMB("Transacción autorizada con el número: " + infoTicket.noAutorizacion);
                        transaccion = new TransaccionBanco(
                            Sesion.usuario.idSucursal,
                            Sesion.usuario.idCaja,
                            monto,
                            comision,
                            "BANCOMER",
                            infoTicket.noRefFinanciera,
                            infoTicket.noSecuencia,
                            infoTicket.noAutorizacion,
                            Sesion.usuario.idUsuario
                            );
                        resban = new ResultBancos(transaccion, infoTicket, true);
                        res = new Result<ResultBancos>(resban, null);
                    }
                }
                else
                {
                    iConexionPV.mostrarMensajePV(TipoMensajePV.error, "Algo salió mal.");
                    string mensajeError = "";
                    if (pinpadSC.ClsResponse.C05_CodigoRespuesta == String.Empty)
                    {
                        if (pinpadSC.Response == "PinPad TimeOut")
                        {
                            mensajeError = "Tiempo de espera excedido.";
                        }else if (pinpadSC.Response == "Falla al Enviar Comando Z4")
                        {
                            mensajeError = "Error en la conexión con el PinPad";
                        }
                        else
                        {
                            mensajeError = pinpadSC.Response;
                        }
                    }
                    else if (pinpadSC.ClsResponse.C05_CodigoRespuesta != "00")
                    {
                        mensajeError = pinpadSC.ClsResponse.C16_Leyenda.Trim();
                    }
                    infoTicket = null;
                    transaccion = null;
                    resban = new ResultBancos(transaccion, infoTicket, false);
                    res = new Result<ResultBancos>(resban, new Error(mensajeError, "ConexionBancomer.realizaTransaccion"));
                }
            }
            else {
                iConexionPV.mostrarMensajePV(TipoMensajePV.error, "Algo salió mal.");
                string mensajeError = "";
                if (pinpadSC.ClsResponse.C05_CodigoRespuesta == String.Empty)
                {
                    if (pinpadSC.Response == "PinPad TimeOut")
                    {
                        mensajeError = "Tiempo de espera excedido.";
                    }else if (pinpadSC.Response == "Falla al Enviar Comando Z4")
                    {
                        mensajeError = "Error en la conexión con el PinPad";
                    }
                    else
                    {
                        mensajeError = pinpadSC.Response;
                    }
                }
                else if (pinpadSC.ClsResponse.C05_CodigoRespuesta != "00")
                {
                    mensajeError = pinpadSC.ClsResponse.C16_Leyenda.Trim();
                }
                infoTicket = null;
                transaccion = null;
                resban = new ResultBancos(transaccion, infoTicket, false);
                res = new Result<ResultBancos>(resban, new Error(mensajeError, "ConexionBancomer.realizaTransaccion"));
            }
            return res;
        }
        /// <summary>
        /// Regresa toda la inforación en un modelo para la impresión del ticket
        /// </summary>
        /// <returns></returns>
        private FormatoTicketBancomer obtenerInfoTicket()
        {
            FormatoTicketBancomer infoTicket = new FormatoTicketBancomer();
            infoTicket.nombreCliente = pinpadSC.NombreCliente;
            infoTicket.noAfiliacion = pinpadSC.ClsResponse.C07_Afiliacion;
            infoTicket.terminal = pinpadSC.ClsResponse.C02_Teminal;
            infoTicket.tipoTransaccion = "VENTA";
            infoTicket.noTarjeta = "Tarjeta: *************" + pinpadSC.NumeroTarjeta.Substring(pinpadSC.NumeroTarjeta.Length - 4, 4);
            infoTicket.tipoTarjeta = pinpadSC.NombreAplicacion + " " + pinpadSC.CreditoDebito;
            if (pinpadSC.ClsResponse.C05_CodigoRespuesta == "04")
                infoTicket.aprobada = "DECLINADA";
            else
                infoTicket.aprobada = pinpadSC.ClsResponse.C16_Leyenda;
            infoTicket.importe = importe.ToString("C") + " M.N.";
            if (pagoConPuntos)
            {
                PuntosBancomer puntos = new PuntosBancomer();
                decimal pesosRedimidos, puntosRedimidos, puntosSaldoAnterior, pesosSaldoAnterior, puntosSaldoDisponible, pesosSaldoDisponible;
                if (
                    Decimal.TryParse(pinpadSC.Puntos.PesosRedimidos, out pesosRedimidos) &&
                    Decimal.TryParse(pinpadSC.Puntos.PuntosRedimidos, out puntosRedimidos) &&
                    Decimal.TryParse(pinpadSC.Puntos.PuntosSaldoAnterior, out puntosSaldoAnterior) &&
                    Decimal.TryParse(pinpadSC.Puntos.PesosSaldoAnterior, out pesosSaldoAnterior) &&
                    Decimal.TryParse(pinpadSC.Puntos.PuntosSaldoDisponible, out puntosSaldoDisponible) &&
                    Decimal.TryParse(pinpadSC.Puntos.PesosSaldoDisponible, out pesosSaldoDisponible)
                  )
                {
                    decimal pagado = pesosRedimidos / 100;
                    puntos.montoPagadoConPuntos = pagado.ToString("C") + " M.N.";
                    puntos.puntosRedimidos = puntosRedimidos.ToString("0.##");
                    puntos.puntosRedimidosEnPesos = puntos.montoPagadoConPuntos;
                    puntos.saldoAnterior = puntosSaldoAnterior.ToString("0.##");
                    puntos.saldoAnteriorEnPesos = (pesosSaldoAnterior / 100).ToString("C") + " M.N.";
                    puntos.saldoActual = puntosSaldoDisponible.ToString("0.##");
                    puntos.saldoActualEnPesos = (pesosSaldoDisponible / 100).ToString("C") + " M.N.";
                    infoTicket.totalAPagar = (importe - pagado).ToString("C") + (" M.N.");
                    infoTicket.puntos = puntos;
                    infoTicket.ventaConPuntos = true;
                }
                else {
                    infoTicket.totalAPagar = infoTicket.importe;
                    infoTicket.puntos = null;
                }
                
            }
            else {
                infoTicket.totalAPagar = infoTicket.importe;
                infoTicket.puntos = null;
            }
            infoTicket.noAutorizacion = pinpadSC.ClsResponse.C06_NoAutorizacion;
            infoTicket.criptogramaChip = pinpadSC.Criptograma;
            DateTime hoy = DateTime.Now;
            infoTicket.fechaTransaccion = hoy.ToString("dd-MMMM-yyyy", CultureInfo.CreateSpecificCulture("es-ES"));
            infoTicket.horaTransaccion = hoy.ToString("HH:mm");
            infoTicket.noSecuenciaTNX = "SEC TNX: " + pinpadSC.ClsRequest.C04_secuencia;
            infoTicket.noSecuencia = pinpadSC.ClsRequest.C04_secuencia;
            infoTicket.referenciaFinanciera = "REF: " + pinpadSC.ClsResponse.C17_referenciafinan;
            infoTicket.noRefFinanciera = pinpadSC.ClsResponse.C17_referenciafinan;
            switch(pinpadSC.ModoIngreso){
                case "05":
                    infoTicket.conChip = true;
                    infoTicket.formatoTransaccion = "I@1";
                    break;
                case "01":
                    infoTicket.formatoTransaccion = "T@1";
                    break;
                default:
                    infoTicket.formatoTransaccion = "D@1";
                    break;
            }
            infoTicket.caja = "CAJA: " + Sesion.usuario.caja;
            infoTicket.AID = "AID: " + pinpadSC.AID;
            int tipoFirma = 0;
            if (pinpadSC.FirmaElectronica)
                tipoFirma = 1;
            if (pinpadSC.FirmaQPS)
                tipoFirma = 2;
            if (pinpadSC.FirmaAutografa)
                tipoFirma = 3;
            infoTicket.tipoFirma = tipoFirma;

            if (pinpadSC.RespDLL != 0 || pinpadSC.ClsResponse.C05_CodigoRespuesta != "00" || pinpadSC.ClsResponse.C05_CodigoRespuesta == String.Empty)
            {
                infoTicket.tipoFirma = -1;
                infoTicket.fueAprobada = false;
            }
            else {
                infoTicket.fueAprobada = true;
            }
            return infoTicket;
        }
        /// <summary>
        /// Permite realizar la carga de llaves manualmente
        /// </summary>
        /// <returns></returns>
        public Result<string> cargaLLavesManual() {
            string mensaje = "";
            try
            {
                if (!File.Exists(AppDomain.CurrentDomain.BaseDirectory + "\\PinpadConfig.txt"))
                {
                    return new Result<string>(null, new Error("No existe el archivo " + AppDomain.CurrentDomain.BaseDirectory + "\\PinpadConfig.txt", "ConexionBancomer.establecerConexion"));
                }

                Auxiliares.ClsConfiguracion.LeeDatosFromTXT();
                generador.establecerPinPadId(Auxiliares.ClsConfiguracion.PinPadID);
            }
            catch (Exception Ex)
            {
                return new Result<string>(null, new Error(Ex.Message, "ConexionBancomer.establecerConexion"));
            }

            pinpadSC.fncEglobalBBVA(generador.obtenerCadenaCargaLlaves(Auxiliares.ClsConfiguracion.HeaderConsecutivo.ToString()), 0, "");
            if (pinpadSC.RespDLL != 0)
            {
                if (pinpadSC.ClsResponse.C05_CodigoRespuesta == String.Empty)
                {
                    mensaje = pinpadSC.ClsResponse.ToString();
                }
                else if (pinpadSC.ClsResponse.C05_CodigoRespuesta != "00")
                {
                    mensaje = pinpadSC.ClsResponse.C16_Leyenda.ToString();
                }
            }
            else {
                if (pinpadSC.ClsResponse.C05_CodigoRespuesta == "") {
                    mensaje = pinpadSC.ClsResponse.ToString();
                }
            }

            //iConexionPV.mostrarMensajeMB(pinpadSC.Leyenda);

            String SA = "0";
            String BCargaLlave = "0";
            String BACT = "0";
            File.Delete(AppDomain.CurrentDomain.BaseDirectory + "/PinpadConfig.txt");
            using (StreamWriter w = File.AppendText(AppDomain.CurrentDomain.BaseDirectory + "/PinpadConfig.txt"))
            {

                w.WriteLine("IPHOST:" + Auxiliares.ClsConfiguracion.IpHost);
                w.WriteLine("SOCKETHOST:" + Auxiliares.ClsConfiguracion.PuertoHost);
                w.WriteLine("PINPADTIMEOUT:" + Auxiliares.ClsConfiguracion.PinpadTimeOut);
                w.WriteLine("NOMBREPUERTO:" + Auxiliares.ClsConfiguracion.PuertoSerie);
                w.WriteLine("PINPADID:" + Auxiliares.ClsConfiguracion.PinPadID);
                w.WriteLine("AFILIACION:" + Auxiliares.ClsConfiguracion.Afiliacion);
                w.WriteLine("TERMINAL:" + Auxiliares.ClsConfiguracion.Terminal);
                w.WriteLine("TIMEOUTHOST:" + Auxiliares.ClsConfiguracion.HostTimeOut);
                w.WriteLine("NOMBRECOMERCIO:" + Auxiliares.ClsConfiguracion.Comercio);
                w.WriteLine("HEADERCONSECUTIVO:" + (Int32.Parse(Auxiliares.ClsConfiguracion.HeaderConsecutivo.ToString()) + 1));
                w.WriteLine("FOLIO:" + Auxiliares.ClsConfiguracion.IsFolio);
                w.WriteLine("LOG:" + Auxiliares.ClsConfiguracion.IsLog);
                w.WriteLine("DIRUSERDB:" + Auxiliares.ClsConfiguracion.DirUserDB);
                w.WriteLine("BINESCOMERCIO:" + Auxiliares.ClsConfiguracion.IDBinesComercio);
                w.WriteLine("SESIONABRIR:" + SA);
                w.WriteLine("CARGALLAVE:" + BCargaLlave);
                w.WriteLine("VERSION:" + Auxiliares.ClsConfiguracion.Password); //Solo si la DLL es por Internet
                w.WriteLine("IMPRESIOND:" + Auxiliares.ClsConfiguracion.Impresion);
                w.WriteLine("ACTUALIZACION:" + BACT);
                w.WriteLine("DIRACTPINPAD:" + Auxiliares.ClsConfiguracion.DIRACTVersion);
                w.WriteLine("CONAUX:" + Auxiliares.ClsConfiguracion.ConAMEX);
                w.WriteLine("CASH:" + Auxiliares.ClsConfiguracion.Cash);
                w.Flush();
                w.Close();

            }

            return new Result<string>(mensaje, null);
        }

    }
}
