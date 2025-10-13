using Core.Auxiliares;
using Core.Interfaces.Configuraciones;
using Core.Interfaces.EnlaceBanco;
using Core.Modelos;
//using cpIntegracionEMV;
using FabricaEnlaceBanco.Auxiliares;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Timers;

namespace FabricaEnlaceBanco.Controladores.Santander
{
    public class ControladorSantander
    {
        IMensajesEnPuntoVenta iConexion;
        IUsuarioSantander iUSantander;
        IVariablesConfiguracion iVarConf;
        // private clsCpIntegracionEMV cpIntegraEMV = new clsCpIntegracionEMV();
        private string error = string.Empty;
        string user = string.Empty;
        string pass = string.Empty;
        string url = string.Empty;
        string userTrx = string.Empty;
        string numTdc = string.Empty;
        string nomTdc = string.Empty;
        string mes = string.Empty;
        string anio = string.Empty;
        string merchant = string.Empty;
        string company = string.Empty;
        string branch = string.Empty;
        string country = string.Empty;
        string ccType = string.Empty;
        string referencia = string.Empty;
        string operType = string.Empty;
        string respuesta = string.Empty;
        string voucher = string.Empty;
        string VComercio = string.Empty;
        string VCliente = string.Empty;
        string nOperacion = string.Empty;
        string nAutorizacion = string.Empty;
        decimal comision = 0;
        decimal monto = 0;
        bool hayConexion = false;
        Timer timer;

        public ControladorSantander(IMensajesEnPuntoVenta _iConexion, IUsuarioSantander _iUSantander, IVariablesConfiguracion _iVarConf)
        {
            iConexion = _iConexion;
            iUSantander = _iUSantander;
            iVarConf = _iVarConf;
            establecerValoresIniciales();
        }

        private void establecerValoresIniciales()
        {
            Result<UsuarioSantander> resultUS = iUSantander.consultarUsuarioSantander(Sesion.usuario.idSucursal);
            if (resultUS.isSuccess())
            {
                UsuarioSantander uSantander = resultUS.getResult();
                user = uSantander.usuario;
                pass = uSantander.contrasena;
                url = uSantander.url;
                ccType = uSantander.ccType;
                operType = uSantander.operType;
            }
        }

        public Result<ResultBancos> realizaTransaccion(FormaDePago formaPago, decimal monto, decimal comision)
        {
            Result<bool> res = conexionInicial();
            if (!hayConexion)
                if (!res.isSuccess())
                    return new Result<ResultBancos>(null, res.getError());

            string mensaje = string.Empty;
            if (monto > 0)
            {
                establecerValores();
                mensaje = realizaCobro(monto);
                if (mensaje.Equals(string.Empty))
                {
                    TransaccionBanco transBanco = new TransaccionBanco(Sesion.usuario.idSucursal, Sesion.usuario.idCaja, monto, comision, "Santander", referencia, nOperacion, nAutorizacion, Sesion.usuario.idUsuario);
                    return new Result<ResultBancos>(new ResultBancos(transBanco, null, false), null);
                }
                else
                    return new Result<ResultBancos>(null, new Error(mensaje, "realizaCobro"));
            }
            else
                return new Result<ResultBancos>(null, new Error(Errores.SIN_MONTO, "realizaTransaccion"));
        }

        private void establecerValores()
        {
            //url = "https://qa3.mitec.com.mx";
            //user = cpIntegraEMV.dbgGetUser();
            //pass = cpIntegraEMV.dbgGetPass();
            //userTrx = Sesion.usuario.nombreUsuario;
            //company = cpIntegraEMV.dbgGetId_Company();
            //branch = cpIntegraEMV.dbgGetId_Branch();
            //country = cpIntegraEMV.dbgGetCountry();
            //ccType = "V/MC"; //Para las Tarjetas Visa, MasterCard, Discover, Diners
            //operType = "11"; //Código será entregado por CENTRO DE PAGOS
            voucher = string.Empty;
        }

        private string realizaCobro(decimal monto)
        {
            string mensaje = leerTarjeta(monto);
            if (mensaje.Equals(string.Empty))
            {
                try
                {
                    if (merchant.Equals(string.Empty))
                        return Errores.NO_AFILIACIONES;

                    referencia = Guid.NewGuid().ToString();

                    this.monto = monto;

                    //Ejecuta Cobro
                    //cpIntegraEMV.sndVtaDirectaEMV(user, pass, userTrx, company, branch, country, ccType, merchant, referencia, operType, cpIntegraEMV.GetTipoMoneda());

                    timer = new Timer(30000);
                    timer.Elapsed += timer_Elapsed;
                    timer.Enabled = true;

                    mensaje = obtenerRespuesta();

                    //cpIntegraEMV.dbgEndOperation();
                }
                catch (Exception e)
                {
                    //cpIntegraEMV.dbgEndOperation();
                    //cpIntegraEMV.dbgCancelOperation();
                    mensaje = "Ocurrio un problema";
                    iConexion.mostrarMensajeError(new Error(e.Message, "exception"));
                }
            }
            return mensaje;
        }

        private string obtenerRespuesta()
        {
            timer.Enabled = false;
            string mensaje = string.Empty;
            //switch (cpIntegraEMV.getRspDsResponse())
            //{
            //    case "approved":  //Transacción Aprobada
            //        nOperacion = cpIntegraEMV.getRspOperationNumber();
            //        nAutorizacion = cpIntegraEMV.getRspAuth();
            //        referencia = cpIntegraEMV.getTx_Reference();
            //        voucher = cpIntegraEMV.getRspVoucher();
            //        string mAprobado = "Aprobado\n" +
            //            "Número de Operación: " + nOperacion + "\n" +
            //            "Número de Autorización: " + nAutorizacion + "\n" +
            //            "Referencia: " + referencia + "\n" +
            //            "Importe: " + monto.ToString("C");
            //        iConexion.mostrarMensajeMB(mAprobado);
            //        imprimirVoucher();
            //        if (cpIntegraEMV.getRspVoucherCliente() != "")
            //        {
            //            VComercio = cpIntegraEMV.getRspVoucherComercio();
            //            VCliente = cpIntegraEMV.getRspVoucherCliente() + cpIntegraEMV.getRspFeTxLeyenda(); //(Este parametro se usa solamente si se requiere factura electronica)
            //        }

            //        //******************************************************************************************
            //        //Se solicita la Firma en Panel
            //        StringBuilder textoAgua = new StringBuilder();
            //        textoAgua.Append("Folio: " + cpIntegraEMV.getRspOperationNumber());
            //        textoAgua.Append("\nAuth: " + cpIntegraEMV.getRspAuth());
            //        textoAgua.Append("\nImporte: " + cpIntegraEMV.getTx_Amount());
            //        textoAgua.Append("\nFecha: " + cpIntegraEMV.getRspDate());
            //        textoAgua.Append("\nMerchant: " + cpIntegraEMV.getRspDsMerchant());
            //        textoAgua.Append("\n ");
            //        textoAgua.Append("\n___________________");
            //        textoAgua.Append("\nFIRMA DIGITALIZADA:");

            //        bool IsChipAndPin = false;
            //        bool esQPS = false;
            //        string cadenaHexFirma = string.Empty;
            //        string strHexFirmaPanel = string.Empty;
            //        string ipFirmaPanel = url;

            //        if (cpIntegraEMV.chkCc_IsPin().Equals("01"))
            //            IsChipAndPin = true;

            //        if (cpIntegraEMV.getRspVoucher().Contains("@cnn Autorizado sin Firma ") && !IsChipAndPin)
            //            esQPS = true;


            //        //Se detecta el dispositivo desde donde se ejecuta PcPay
            //        if (cpIntegraEMV.EsTouch())
            //        {
            //            //Se llama el Form para la firma
            //            cpIntegraEMV.ObtieneFirmaPanel(textoAgua.ToString());

            //            //Se valida si hay error
            //            //Si no hay error, se obtiene la cadena string de la firma digital
            //            if (string.IsNullOrEmpty(cpIntegraEMV.Error()))
            //            {
            //                cpIntegraEMV.TextoHEXFirmaPanel();

            //                //Se guarda la firma en base de datos
            //                string numeroOperacion = cpIntegraEMV.getRspOperationNumber();
            //                if (!cpIntegraEMV.sndGuardaFirmaPanel(strHexFirmaPanel, ipFirmaPanel, numeroOperacion, cpIntegraEMV.chkPp_Serial()))
            //                    mensaje = Errores.NO_GUARDAR_FIRMA;
            //            }
            //            else
            //                mensaje = Errores.NO_FIRMA_DISPOSITIVO + cpIntegraEMV.Error();
            //        }
            //        else
            //        {
            //            if (cpIntegraEMV.getRspSoportaFirmaPanel())
            //            {
            //                //Se pide la firma en la PinPad
            //                strHexFirmaPanel = cpIntegraEMV.sndObtieneFirmaPanel(false, textoAgua.ToString(), cpIntegraEMV.getRspVoucher(), IsChipAndPin, cpIntegraEMV.chkPp_Trademark(), 1, esQPS);

            //                //Se valida si hay error
            //                //Si no hay error, se obtiene la cadena string de la firma digital
            //                if (!strHexFirmaPanel.Contains("Error"))
            //                {
            //                    //Se guarda la firma en base de datos
            //                    string numeroOperacion = cpIntegraEMV.getRspOperationNumber();
            //                    if (!cpIntegraEMV.sndGuardaFirmaPanel(strHexFirmaPanel, ipFirmaPanel, numeroOperacion, cpIntegraEMV.chkPp_Serial()))
            //                        mensaje = Errores.NO_GUARDAR_FIRMA;
            //                }
            //                else
            //                    mensaje = Errores.NO_FIRMA_DISPOSITIVO + cpIntegraEMV.Error();
            //            }
            //        }
            //        break;

            //    case "denied":
            //        mensaje = "Operación Denegada";
            //        nOperacion = cpIntegraEMV.getRspOperationNumber();
            //        nAutorizacion = cpIntegraEMV.getRspCdResponse();
            //        referencia = cpIntegraEMV.getTx_Reference();
            //        break;

            //    case "error":
            //        mensaje = "Error en la operación, " + cpIntegraEMV.getRspDsError();
            //        break;

            //    default:
            //        mensaje = "Ocurrio un problema de conexión" + cpIntegraEMV.getRspDsError();
            //        break;
            //}
            return mensaje;
        }

        void timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            timer.Enabled = false;
            //cpIntegraEMV.sndConsulta(user, pass, company, branch, DateTime.Now.ToString(), referencia);
            iConexion.mostrarMensajeMB("sndConsulta");
            obtenerRespuesta();
            //cpIntegraEMV.dbgEndOperation();
            timer.Dispose();
        }

        private void imprimirVoucher()
        {
            //if (cpIntegraEMV.chkPp_Printer() == "1")
            //    cpIntegraEMV.dbgPrintVoucher(voucher);
            //else
            //{
            //    if (VCliente != "")
            //    {
            //        iConexion.mostrarMensajeMB(VComercio);
            //        iConexion.mostrarMensajeMB(VCliente);
            //    }
            //    else
            //        iConexion.mostrarMensajeMB(voucher);
            //}
        }

        private string leerTarjeta(decimal monto)
        {
            string mensaje = string.Empty;
            //cpIntegraEMV.EstableceTipoMoneda(cpIntegraEMV.ObtieneMonedaVtaPropiaBanda());
            //cpIntegraEMV.dbgStartTxEMV(monto.ToString());
            //if (cpIntegraEMV.chkPp_CdError().Equals(string.Empty))
            //{
            //    numTdc = cpIntegraEMV.chkCc_Number();
            //    nomTdc = cpIntegraEMV.chkCc_Name();
            //    mes = cpIntegraEMV.chkCc_ExpMonth();
            //    anio = cpIntegraEMV.chkCc_ExpYear();
            //    merchant = cpIntegraEMV.dbgGetMerchantBanda(operType);
            //    string datosTarjeta = "N. Tarjeta: " + numTdc
            //        + "\nNombre: " + nomTdc
            //        + " Fecha: " + mes + "/" + anio;
            //    iConexion.mostrarMensajePV(TipoMensajePV.mensaje, datosTarjeta, 19);
            //}
            //else
            //    mensaje = cpIntegraEMV.chkPp_CdError();
            return mensaje;
        }

        public Result<bool> conexionInicial()
        {
            Result<bool> conexion = new Result<bool>(true, null);

            //try
            //{
            //    if (!user.Equals(string.Empty) || !pass.Equals(string.Empty))
            //    {
            //        hayConexion = false;
            //        cpIntegraEMV.dbgSetUrl("https://qa3.mitec.com.mx");
            //        if (cpIntegraEMV.dbgLoginUser(user, pass))
            //        {
            //            cpIntegraEMV.dbgSetUrlIpKeyWeb("https://qa10.mitec.com.mx");
            //            cpIntegraEMV.ObtieneLlavePublicaRSA();
            //            if (cpIntegraEMV.getRespPublicKeyRSA().ToUpper().Equals("FALSE"))
            //            {
            //                error = cpIntegraEMV.getErrorPublicKeyRSA();
            //                conexion = new Result<bool>(false, new Error(error, "PublicKeyRSA"));
            //            }
            //            else
            //                hayConexion = true;
            //        }
            //        else
            //        {
            //            error = cpIntegraEMV.dbgGetRspError();
            //            if (error == null)
            //            {
            //                conexion = new Result<bool>(false, new Error("Sin respuesta concreta de MITEC", "Error De Controlador Santander"));
            //            }
            //            else
            //            {
            //                conexion = new Result<bool>(false, new Error(error, "SantanderLogin"));
            //            }
            //        }
            //    }
            //    else
            //    {
            //        conexion = new Result<bool>(false, new Error(Errores.NO_CREDENCIALES_SANTANDER, "SantanderLogin"));
            //    }
            //}
            //catch (Exception)
            //{
            //    conexion = new Result<bool>(false, new Error("Error de comunicación con MITEC", "Error De Controlador Santander"));
            //}

            return conexion;
        }

        public Result<ResultBancos> reimprimirVoucher(string numeroOperacion)
        {
            establecerValores();
            //cpIntegraEMV.sndReimpresion(user, pass, company, branch, country, numeroOperacion);
            //voucher = cpIntegraEMV.getRspVoucher();
            imprimirVoucher();
            return new Result<ResultBancos>(null, null);
        }
    }
}

/*using Core.Auxiliares;
using Core.Interfaces.Configuraciones;
using Core.Interfaces.EnlaceBanco;
using Core.Modelos;
using cpIntegracionEMV;
using FabricaEnlaceBanco.Auxiliares;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Timers;

namespace FabricaEnlaceBanco.Controladores.Santander
{
    public class ControladorSantander
    {
        IMensajesEnPuntoVenta iConexion;
        IUsuarioSantander iUSantander;
        IVariablesConfiguracion iVarConf;
        private clsCpIntegracionEMV cpIntegraEMV = new clsCpIntegracionEMV();
        private string error = string.Empty;
        string user = string.Empty;
        string pass = string.Empty;
        string url = string.Empty;
        string userTrx = string.Empty;
        string numTdc = string.Empty;
        string nomTdc = string.Empty;
        string mes = string.Empty;
        string anio = string.Empty;
        string merchant = string.Empty;
        string company = string.Empty;
        string branch = string.Empty;
        string country = string.Empty;
        string ccType = string.Empty;
        string referencia = string.Empty;
        string operType = string.Empty;
        string respuesta = string.Empty;
        string voucher = string.Empty;
        string VComercio = string.Empty;
        string VCliente = string.Empty;
        string nOperacion = string.Empty;
        string nAutorizacion = string.Empty;
        decimal comision = 0;
        decimal monto = 0;
        bool hayConexion = false;
        Timer timer;

        public ControladorSantander(IMensajesEnPuntoVenta _iConexion, IUsuarioSantander _iUSantander, IVariablesConfiguracion _iVarConf)
        {
            iConexion = _iConexion;
            iUSantander = _iUSantander;
            iVarConf = _iVarConf;
            establecerValoresIniciales();
        }

        private void establecerValoresIniciales()
        {
            Result<UsuarioSantander> resultUS = iUSantander.consultarUsuarioSantander(Sesion.usuario.idSucursal);
            if (resultUS.isSuccess())
            {
                UsuarioSantander uSantander = resultUS.getResult();
                user = uSantander.usuario;
                pass = uSantander.contrasena;
                url = uSantander.url;
                ccType = uSantander.ccType;
                operType = uSantander.operType;
            }
        }

        public Result<ResultBancos> realizaTransaccion(FormaDePago formaPago, decimal monto, decimal comision)
        {
            Result<bool> res = conexionInicial();
            if (!hayConexion)
                if (!res.isSuccess())
                    return new Result<ResultBancos>(null, res.getError());

            string mensaje = string.Empty;
            if (monto > 0)
            {
                establecerValores();
                mensaje = realizaCobro(monto);
                if (mensaje.Equals(string.Empty))
                {
                    TransaccionBanco transBanco = new TransaccionBanco(Sesion.usuario.idSucursal, Sesion.usuario.idCaja, monto, comision, "Santander", referencia, nOperacion, nAutorizacion, Sesion.usuario.idUsuario);
                    return new Result<ResultBancos>(new ResultBancos(transBanco, null, false), null);
                }
                else
                    return new Result<ResultBancos>(null, new Error(mensaje, "realizaCobro"));
            }
            else
                return new Result<ResultBancos>(null, new Error(Errores.SIN_MONTO, "realizaTransaccion"));
        }

        private void establecerValores()
        {
            //url = "https://qa3.mitec.com.mx";
            user = cpIntegraEMV.dbgGetUser();
            pass = cpIntegraEMV.dbgGetPass();
            userTrx = Sesion.usuario.nombreUsuario;
            company = cpIntegraEMV.dbgGetId_Company();
            branch = cpIntegraEMV.dbgGetId_Branch();
            country = cpIntegraEMV.dbgGetCountry();
            //ccType = "V/MC"; //Para las Tarjetas Visa, MasterCard, Discover, Diners
            //operType = "11"; //Código será entregado por CENTRO DE PAGOS
            voucher = string.Empty;
        }

        private string realizaCobro(decimal monto)
        {
            string mensaje = leerTarjeta(monto);
            if (mensaje.Equals(string.Empty))
            {
                try
                {
                    if (merchant.Equals(string.Empty))
                        return Errores.NO_AFILIACIONES;

                    referencia = Guid.NewGuid().ToString();

                    this.monto = monto;

                    //Ejecuta Cobro
                    cpIntegraEMV.sndVtaDirectaEMV(user, pass, userTrx, company, branch, country, ccType, merchant, referencia, operType, cpIntegraEMV.GetTipoMoneda());

                    timer = new Timer(30000);
                    timer.Elapsed += timer_Elapsed;
                    timer.Enabled = true;

                    mensaje = obtenerRespuesta();

                    cpIntegraEMV.dbgEndOperation();
                }
                catch (Exception e)
                {
                    cpIntegraEMV.dbgEndOperation();
                    cpIntegraEMV.dbgCancelOperation();
                    mensaje = "Ocurrio un problema";
                    iConexion.mostrarMensajeError(new Error(e.Message, "exception"));
                }
            }
            return mensaje;
        }

        private string obtenerRespuesta()
        {
            timer.Enabled = false;
            string mensaje = string.Empty;
            switch (cpIntegraEMV.getRspDsResponse())
            {
                case "approved":  //Transacción Aprobada
                    nOperacion = cpIntegraEMV.getRspOperationNumber();
                    nAutorizacion = cpIntegraEMV.getRspAuth();
                    referencia = cpIntegraEMV.getTx_Reference();
                    voucher = cpIntegraEMV.getRspVoucher();
                    string mAprobado = "Aprobado\n" +
                        "Número de Operación: " + nOperacion + "\n" +
                        "Número de Autorización: " + nAutorizacion + "\n" +
                        "Referencia: " + referencia + "\n" +
                        "Importe: " + monto.ToString("C");
                    iConexion.mostrarMensajeMB(mAprobado);
                    imprimirVoucher();
                    if (cpIntegraEMV.getRspVoucherCliente() != "")
                    {
                        VComercio = cpIntegraEMV.getRspVoucherComercio();
                        VCliente = cpIntegraEMV.getRspVoucherCliente() + cpIntegraEMV.getRspFeTxLeyenda(); //(Este parametro se usa solamente si se requiere factura electronica)
                    }

                    //******************************************************************************************
                    //Se solicita la Firma en Panel
                    StringBuilder textoAgua = new StringBuilder();
                    textoAgua.Append("Folio: " + cpIntegraEMV.getRspOperationNumber());
                    textoAgua.Append("\nAuth: " + cpIntegraEMV.getRspAuth());
                    textoAgua.Append("\nImporte: " + cpIntegraEMV.getTx_Amount());
                    textoAgua.Append("\nFecha: " + cpIntegraEMV.getRspDate());
                    textoAgua.Append("\nMerchant: " + cpIntegraEMV.getRspDsMerchant());
                    textoAgua.Append("\n ");
                    textoAgua.Append("\n___________________");
                    textoAgua.Append("\nFIRMA DIGITALIZADA:");

                    bool IsChipAndPin = false;
                    bool esQPS = false;
                    string cadenaHexFirma = string.Empty;
                    string strHexFirmaPanel = string.Empty;
                    string ipFirmaPanel = url;

                    if (cpIntegraEMV.chkCc_IsPin().Equals("01"))
                        IsChipAndPin = true;

                    if (cpIntegraEMV.getRspVoucher().Contains("@cnn Autorizado sin Firma ") && !IsChipAndPin)
                        esQPS = true;


                    //Se detecta el dispositivo desde donde se ejecuta PcPay
                    if (cpIntegraEMV.EsTouch())
                    {
                        //Se llama el Form para la firma
                        cpIntegraEMV.ObtieneFirmaPanel(textoAgua.ToString());

                        //Se valida si hay error
                        //Si no hay error, se obtiene la cadena string de la firma digital
                        if (string.IsNullOrEmpty(cpIntegraEMV.Error()))
                        {
                            cpIntegraEMV.TextoHEXFirmaPanel();

                            //Se guarda la firma en base de datos
                            string numeroOperacion = cpIntegraEMV.getRspOperationNumber();
                            if (!cpIntegraEMV.sndGuardaFirmaPanel(strHexFirmaPanel, ipFirmaPanel, numeroOperacion, cpIntegraEMV.chkPp_Serial()))
                                mensaje = Errores.NO_GUARDAR_FIRMA;
                        }
                        else
                            mensaje = Errores.NO_FIRMA_DISPOSITIVO + cpIntegraEMV.Error();
                    }
                    else
                    {
                        if (cpIntegraEMV.getRspSoportaFirmaPanel())
                        {
                            //Se pide la firma en la PinPad
                            strHexFirmaPanel = cpIntegraEMV.sndObtieneFirmaPanel(false, textoAgua.ToString(), cpIntegraEMV.getRspVoucher(), IsChipAndPin, cpIntegraEMV.chkPp_Trademark(), 1, esQPS);

                            //Se valida si hay error
                            //Si no hay error, se obtiene la cadena string de la firma digital
                            if (!strHexFirmaPanel.Contains("Error"))
                            {
                                //Se guarda la firma en base de datos
                                string numeroOperacion = cpIntegraEMV.getRspOperationNumber();
                                if (!cpIntegraEMV.sndGuardaFirmaPanel(strHexFirmaPanel, ipFirmaPanel, numeroOperacion, cpIntegraEMV.chkPp_Serial()))
                                    mensaje = Errores.NO_GUARDAR_FIRMA;
                            }
                            else
                                mensaje = Errores.NO_FIRMA_DISPOSITIVO + cpIntegraEMV.Error();
                        }
                    }
                    break;

                case "denied":
                    mensaje = "Operación Denegada";
                    nOperacion = cpIntegraEMV.getRspOperationNumber();
                    nAutorizacion = cpIntegraEMV.getRspCdResponse();
                    referencia = cpIntegraEMV.getTx_Reference();
                    break;

                case "error":
                    mensaje = "Error en la operación, " + cpIntegraEMV.getRspDsError();
                    break;

                default:
                    mensaje = "Ocurrio un problema de conexión" + cpIntegraEMV.getRspDsError();
                    break;
            }
            return mensaje;
        }

        void timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            timer.Enabled = false;
            cpIntegraEMV.sndConsulta(user, pass, company, branch, DateTime.Now.ToString(), referencia);
            iConexion.mostrarMensajeMB("sndConsulta");
            obtenerRespuesta();
            cpIntegraEMV.dbgEndOperation();
            timer.Dispose();
        }

        private void imprimirVoucher()
        {
            if (cpIntegraEMV.chkPp_Printer() == "1")
                cpIntegraEMV.dbgPrintVoucher(voucher);
            else
            {
                if (VCliente != "")
                {
                    iConexion.mostrarMensajeMB(VComercio);
                    iConexion.mostrarMensajeMB(VCliente);
                }
                else
                    iConexion.mostrarMensajeMB(voucher);
            }
        }

        private string leerTarjeta(decimal monto)
        {
            string mensaje = string.Empty;
            cpIntegraEMV.EstableceTipoMoneda(cpIntegraEMV.ObtieneMonedaVtaPropiaBanda());
            cpIntegraEMV.dbgStartTxEMV(monto.ToString());
            if (cpIntegraEMV.chkPp_CdError().Equals(string.Empty))
            {
                numTdc = cpIntegraEMV.chkCc_Number();
                nomTdc = cpIntegraEMV.chkCc_Name();
                mes = cpIntegraEMV.chkCc_ExpMonth();
                anio = cpIntegraEMV.chkCc_ExpYear();
                merchant = cpIntegraEMV.dbgGetMerchantBanda(operType);
                string datosTarjeta = "N. Tarjeta: " + numTdc
                    + "\nNombre: " + nomTdc
                    + " Fecha: " + mes + "/" + anio;
                iConexion.mostrarMensajePV(TipoMensajePV.mensaje, datosTarjeta, 19);
            }
            else
                mensaje = cpIntegraEMV.chkPp_CdError();
            return mensaje;
        }

        public Result<bool> conexionInicial()
        {
            Result<bool> conexion = new Result<bool>(true, null);

            try
            {
                if (!user.Equals(string.Empty) || !pass.Equals(string.Empty))
                {
                    hayConexion = false;
                    cpIntegraEMV.dbgSetUrl("https://qa3.mitec.com.mx");
                    if (cpIntegraEMV.dbgLoginUser(user, pass))
                    {
                        cpIntegraEMV.dbgSetUrlIpKeyWeb("https://qa10.mitec.com.mx");
                        cpIntegraEMV.ObtieneLlavePublicaRSA();
                        if (cpIntegraEMV.getRespPublicKeyRSA().ToUpper().Equals("FALSE"))
                        {
                            error = cpIntegraEMV.getErrorPublicKeyRSA();
                            conexion = new Result<bool>(false, new Error(error, "PublicKeyRSA"));
                        }
                        else
                            hayConexion = true;
                    }
                    else
                    {
                        error = cpIntegraEMV.dbgGetRspError();
                        if (error == null)
                        {
                            conexion = new Result<bool>(false, new Error("Sin respuesta concreta de MITEC", "Error De Controlador Santander"));
                        }
                        else
                        {
                            conexion = new Result<bool>(false, new Error(error, "SantanderLogin"));
                        }
                    }
                }
                else
                {
                    conexion = new Result<bool>(false, new Error(Errores.NO_CREDENCIALES_SANTANDER, "SantanderLogin"));
                }
            }
            catch (Exception)
            {
                conexion = new Result<bool>(false, new Error("Error de comunicación con MITEC", "Error De Controlador Santander"));
            }
            
            return conexion;
        }

        public Result<ResultBancos> reimprimirVoucher(string numeroOperacion)
        {
            establecerValores();
            cpIntegraEMV.sndReimpresion(user, pass, company, branch, country, numeroOperacion);
            voucher = cpIntegraEMV.getRspVoucher();
            imprimirVoucher();
            return new Result<ResultBancos>(null, null);
        }
    }
}


*/