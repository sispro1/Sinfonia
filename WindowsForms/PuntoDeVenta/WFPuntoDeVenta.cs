using BarcodeLib;
using Core.Auxiliares;
using Core.Extensiones;
using Core.Interfaces;
using Core.Interfaces.Articulo;
using Core.Interfaces.Configuraciones;
using Core.Interfaces.Dinamicas;
using Core.Interfaces.EnlaceBanco;
using Core.Interfaces.GeneradorFormatos;
using Core.Interfaces.MovimientoAlmacen;
using Core.Interfaces.MovimientoCaja;
using Core.Interfaces.Premio;
using Core.Interfaces.Promocion;
using Core.Interfaces.PuntoDeVenta;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using FabricaEnlaceBanco.Controladores;
using FabricaEnlaceBanco.Interfaces;
using GeneradorFormatos.MovimientosAlmacen;
using Microsoft.VisualBasic.ApplicationServices;
using MySqlX.XDevAPI;
using Negocio.PuntoDeVenta;
using Newtonsoft.Json;
using Recargas.Interfaces;
using Recargas.Modelos;
using Recargas.Servicios;
using Repositorio.Catalogo;
using Repositorio.EnlaceBanco;
using Repositorio.MovimientosCaja;
using Repositorio.PuntoDeVenta;
using Repositorio.Repositorio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using WindowsForms.Auxiliares;
using WindowsForms.Catalogo;
using WindowsForms.Loader;
using WindowsForms.Modelos;
using WindowsForms.MovimientoCaja;
using WindowsForms.PagoServicios;
using WindowsForms.Recargas;
using WindowsForms.SaldoPagoWS;
using static WindowsForms.PagoServicios.PagosServicio;
using static WindowsForms.Recargas.RecargasS;
using Color = System.Drawing.Color;
using FunGenerales;
using Microsoft.SqlServer.Server;

namespace WindowsForms.PuntoDeVenta
{
    public partial class WFPuntoDeVenta : WindowsFormMonitoreable, IMensajesEnPuntoVenta
    {
        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        const int MOD_CONTROL           = 0x0002;
        const int WM_HOTKEY             = 0x0312;
        const string VARIABLE_DECIMALES = "TIPO_RECORTE_2_DECIMALES_PV";
        private static readonly HttpClient client = new HttpClient();

        string tipoRedondeo                   = "redondear";
        decimal importe                       = 0;
        decimal totalConcurso                 = 0;
        int bandera                           = 0;
        int idAlmacen                         = 0;
        int porcentaje                        = 0;
        int montoBloqueoCaja                  = 0;
        int montoAvisoBloqueoCaja             = 0;
        int tipoMonitoreo                     = 0;
        int totalIntentos = 0;
        bool pagoVenta                        = true;
        bool hacerCambio                      = false;
        bool pagosActivo                      = false;
        bool ventaBloqueadaPorMonto           = false;
        bool variablePreguntarLimitarVentaFac = false;
        bool filtrarFormasPagoEnlaceBanco     = false;
        bool guardandoVenta                   = false;
        bool ventaCanceladaPorUSuario         = false;
        bool existeDinamica                   = false;
        bool facturaConEfectivo               = false;
        private bool ventanaMayoreo           = false;
        private bool concursoActivo           = false;
        private bool concursoActivoJardines = false;
        private bool concursoNestleActivo = false;
        private bool tieneRespuesta           = false;
        bool esAnticipo                     = false;
        bool esPagoCredito = false;
        decimal totalDeuda = 0;
        private bool precioGanaGana = false;


        bool llenoCliente = false;
        CodigoRespuesta3 ClienteConcurso = null;

        ClienteJardines clienteJardines = null;

        DateTime fechaInicioCobro = new DateTime();

        string telefono = "";

        string sFolioVenta = "";

        int sucursal;
        bool permiteSwitch;
        public bool errorCargar;

        private BackgroundWorker bwTerminarRecarga;

        WFLoader loader;

        List<Control> lstControl       = new List<Control>();
        ControladorPuntoVenta ctlVista = new ControladorPuntoVenta();
        WFAvisoPV wfAviso              = new WFAvisoPV();

        List<ArticuloPuntoVenta> listaVentaSuper;
        List<int> listaArticulosExcluidos;
        List<int> listaArticulosParticipantes;
        List<int> listaArticulosCostoClientes;
        List<ArticulosGanaGana> listaArticulosPrecioGanaGana;
        List<ArticuloPuntoVenta> listaVentaMayoreo;
        List<ArticuloPuntoVenta> listaEliminados;
        List<ArticuloPuntoVenta> listaPromociones;
        List<ArticuloPuntoVenta> listaCombos;
        List<ArticuloPuntoVenta> listaCombosDetalles;
        List<int> listaPrecioOferta;
        List<Tuple<PromocionCompra, decimal>> listaPromocionesAplicadas;
        List<ArticuloAgrupadorCantidad> lsAPV;

        List<ArticulosPromoTiempo> listaArticulosPromoTiempo;
        List<ArticulosPromoTiempo> listaArticulosPromoTiempoDefault;

        List<Combo> lstCombosActivos;
        ValidadorPuntoVenta vPV;
        ControladorGaleriaPromociones ctlGPPV;
        ControladorPrecios ctlP;
        ControladorPremios ctlPr;
        ControladorPagoPuntoVenta ctlPPV;
        ControladorGridPuntoVenta ctlAGPV;
        ControladorPreciosPuntoVenta ctlCPPV;
        ControladorArticulosPuntoVenta ctlAPV;
        ControladorEncabezadoPuntoVenta ctlEPV;
        ControladorVerificadorPrecios ctlVP;
        ControladorVerificadorPremios ctlVPr;
        ControladorTotales ctlT;
        ControladorCajaPuntoVenta ctlCajaPV;
        ControladorPromociones ctlPromociones;
        ControladorEscaner ctlE;
        ControladorCotizaciones ctlCot;
        WFBusquedaAvanzadaCatalogos busquedaAvanzada;
        DAOBusquedaAvanzadaCatalogos daoBusquedaAvanzada;
        WFBusquedaAvanzadaArticulo WFBusquedaAvanzadaArticulos;
        ControlAutorizacionesIU control;
        ControladorCajon ctlCajon;
        TotalesPV totales;
        ProductoRecargas productoRecarga;
        String celularRecarga;
        RecargasServicios recargasServicios;
        Core.Modelos.Recarga rec;
        //WFProgresoProductos wfProgreso;
        //WFProgresoProductos wfTerminacion;
        infoRecarga infoRecarga;

        infoPagoServicios pagoServicioPV;

        List<int> listaArticulosCodigoBarras;
        bool pagoPrecioEspecial;

        EsquemaTipoVenta movimiento;
        IUsuario iU;
        IImpuestoRespositorio iIR;
        IArticuloInfoGeneralABC iAIG;
        IPremio iPremio;
        IFormaDePagoRepositorio iFPPV;
        IArticuloPrecioABC iAP;
        IAlmacenABC iAlmacen;
        ICliente iCliente;
        IDatosFacturacion iDatosFacturacion;
        IUnidadesDeMedida iUM;
        IArticuloAdicionalesABC iAA;
        IPromocion iP;
        IVariablesConfiguracion iVC;
        IArticuloOfertaABC iAO;
        IPrecioAgrupador iPA;
        IArticuloExistenciaABC iAE;
        ICajaRepositorio iCR;
        IDenominacion iD;
        IGuardarMovimientoCaja iGMC;
        IMovimientoCajaConcepto iMCC;
        IGestorFoliador iGF;
        ISucursal iSuc;
        IArticuloProveedorABC iAProv;
        ICotizacion iCotizacion;
        EsquemaMovimientoCajaTipo tipo;
        ICotizacion iCot;
        ICatalogosEstaticos iCEstaticos;
        ITiraBanco iTB;
        IValeDevolucion iValeDev;
        IVenta iVenta;
        IRecetaVenta iRV;
        IGuardarMovimientoAlmacen iMA;
        IMovimientoAlmacenEncabezado iMAE;
        IMovimientoAlmacenDetalle iMAD;
        IGeneradorFormatos iGenerador;
        IBitacoraImpresionDAO iBitacora;
        ITransaccionBanco iTransBanco;
        IValeDevolucionTransaccion iValeDevTrans;
        IUsuarioSantander iUSantander;
        IDinamicas iDinamicas;
        IEnlaceBanco iEnlace;
        IProductoRecargas iPR;
        IRecargasConfig iRC;
        IRecarga iR;

        public WFPuntoDeVenta(IGeneradorFormatos _iGenerador, IBitacoraImpresionDAO _iBitacora, EsquemaTipoVenta _movimiento, IVenta _iVenta, IRecetaVenta _iRV, IGuardarMovimientoAlmacen _iMA, IMovimientoAlmacenEncabezado _iMAE, IMovimientoAlmacenDetalle _iMAD, IAlmacenABC _almacen, ICliente _iCliente, IDatosFacturacion _iDatosFacturacion, IUnidadesDeMedida _iUM, IArticuloInfoGeneralABC _iAIG, IArticuloPrecioABC _iAP, IImpuestoRespositorio _iIR, IFormaDePagoRepositorio _iFPPV, IArticuloAdicionalesABC _iAA, IPromocion _iP, IVariablesConfiguracion _iVC, IArticuloOfertaABC _iAO, IPrecioAgrupador _iPA, IUsuario _iU, IArticuloExistenciaABC _iAE, ICajaRepositorio _iCR, IDenominacion _iD, IGuardarMovimientoCaja _iGMC, IMovimientoCajaConcepto _iMCC, IGestorFoliador _iGF, ISucursal iSuc, IArticuloProveedorABC _iAProv, ICotizacion _iCot, ICatalogosEstaticos _iCEstaticos, ITiraBanco iTB, IValeDevolucion _iValeDev, ICotizacion _iCotizacion, IProductoRecargas iPR, IRecargasConfig iRC, IRecarga iR, ITransaccionBanco _iTransBanco, IValeDevolucionTransaccion _iValeDevTrans, IUsuarioSantander _iUSantander, IDinamicas _iDinamicas, IPremio _iPremio)
        {
            try
            {
                VariablesGlobales.codigo = null;
                VariablesGlobales.idClienteCRM = 0;
                VariablesGlobales.esEmpleado = false;
                VariablesGlobales.validoVeces = false;
                VariablesGlobales.ClienteValidado = false;
                pagoPrecioEspecial = false;
                InitializeComponent();

                this.iMCC              = _iMCC;
                this.iGMC              = _iGMC;
                this.iU                = _iU;
                this.iPA               = _iPA;
                this.iAO               = _iAO;
                this.iP                = _iP;
                this.iPremio           = _iPremio;
                this.iVC               = _iVC;
                this.iAA               = _iAA;
                this.iIR               = _iIR;
                this.iAP               = _iAP;
                this.iAIG              = _iAIG;
                this.iUM               = _iUM;
                this.iFPPV             = _iFPPV;
                this.iDatosFacturacion = _iDatosFacturacion;
                this.iCliente          = _iCliente;
                this.iAlmacen          = _almacen;
                this.movimiento        = _movimiento;
                this.iAE               = _iAE;
                this.iCR               = _iCR;
                this.iD                = _iD;
                this.iSuc              = iSuc;
                this.iAProv            = _iAProv;
                this.iCot              = _iCot;
                this.iCEstaticos       = _iCEstaticos;
                this.iTB               = iTB;
                this.iValeDev          = _iValeDev;
                this.iVenta            = _iVenta;
                this.iRV               = _iRV;
                this.iMA               = _iMA;
                this.iMAE              = _iMAE;
                this.iMAD              = _iMAD;
                this.iGenerador        = _iGenerador;
                this.iBitacora         = _iBitacora;
                this.iCotizacion       = _iCotizacion;
                this.iTransBanco       = _iTransBanco;
                this.iValeDevTrans     = _iValeDevTrans;
                this.iUSantander       = _iUSantander;
                this.iDinamicas        = _iDinamicas;
                this.iPR               = iPR;
                this.iRC               = iRC;
                VariablesGlobales.listaArticulosGananana = new List<int>();
                VariablesGlobales.listaArticulosCodigoBarras = new List<int>();
                VariablesGlobales.referenciaVale = "";
                VariablesGlobales.mensajeTexto = false;
                validarAlmacenes();
                configurarEnlaceBanco();
                buscarConcursoNestleActivo();

                totales           = new TotalesPV(0, 0, 0, 0, 0, 0, 0);
                listaVentaSuper   = new List<ArticuloPuntoVenta>();
                listaVentaMayoreo = new List<ArticuloPuntoVenta>();
                listaEliminados   = new List<ArticuloPuntoVenta>();
                listaPromociones  = new List<ArticuloPuntoVenta>();
                listaCombos = new List<ArticuloPuntoVenta>();
                listaCombosDetalles = new List<ArticuloPuntoVenta>();

                listaArticulosPromoTiempo = new List<ArticulosPromoTiempo>();





                listaArticulosParticipantes = new List<int>();
                listaArticulosCostoClientes = new List<int>();
                listaArticulosPrecioGanaGana=new List<ArticulosGanaGana>();
                listaArticulosCodigoBarras = new List<int>();



                verificarDinamicaCostoClientes();

                bool preguntarCliente = verificarPreguntarClienteCRM();


                bool ganaGana = verificarGanaActivo();

                VariablesGlobales.gana=ganaGana;

                VariablesGlobales.porcentajeGanaGana = obtenerPorcentajeGanaGana();

                VariablesGlobales.mensajeTexto = verificarMensajeActivo();



                if (VariablesGlobales.costoclientes|| preguntarCliente)
                {
                    bool llavero = utilizaLlavero();

                    if(!llavero)
                    preguntarEsClienteCRM();

                    llenarlistaArticulosCostoClientes();
                }





                this.recargasServicios = new RecargasServicios(iRC, iPR);

                switch (movimiento)
                {
                    case EsquemaTipoVenta.VentaSuper:
                        tipoMonitoreo = (int)EsquemaModulos.pvSuper;
                        break;

                    case EsquemaTipoVenta.VentaMayoreo:
                        tipoMonitoreo = (int)EsquemaModulos.pvMayoreo;
                        break;

                    case EsquemaTipoVenta.Cotizacion:
                        tipoMonitoreo = (int)EsquemaModulos.pvCotizacion;
                        break;
                }


                //wfProgreso = new WFProgresoProductos("Cargando productos de Recarga . . .", "continous");

                //InitializeBackgroundWorker();


                if (validarServicioRecargas())
                {
                    VariablesGlobales.recargasActivo = true;

                    RecargasS obj = new RecargasS(null);


                    UsuarioRecargas usuario = obj.obtenerDatosUsuario();

                    VariablesGlobales.urlRecargas = usuario.url;


                    
                    int intento = 0;
                    if (!revisarToken())
                    {
                        intento++;

                        if (intento < 2)
                        {
                            obtenerTokenDiario();
                            if (!revisarToken())
                            {
                                MessageBox.Show("No se pudo obtener el Token de hoy Para el Servicio de Recargas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }

                //valida pago servicio sucursal
                if (validarPagoServicio())
                {
                    VariablesGlobales.serviciosActivo = true;

                    // RecargasS obj = new RecargasS(null);
                    PagosServicio obj = new PagosServicio(null);


                    UsuarioServicios usuario = obj.obtenerDatosUsuario();

                    VariablesGlobales.urlServicios = usuario.url;



                    int intento = 0;
                    if (!revisarTokenServicio())
                    {
                        intento++;

                        if (intento < 2)
                        {
                            obtenerTokenDiarioServicio();
                            if (!revisarTokenServicio())
                            {
                                MessageBox.Show("No se pudo obtener el Token de hoy Para el pago de Servicios", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }







                //if (recargasServicios.AccesoInternet()) //CAMBIAR IP
                //{
                //    //bwRecarga.RunWorkerAsync();

                //    //Verificar si hay token del dia de hoy
                //    //RECARGA CAMBIO
                //}
                //else
                //{
                //    MessageBox.Show(Errores.SERVICIO_RECARGA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //}

                this.iR = iR;

                this.tbCodigoArticulo.Select();
                cargarTodo();
                ctlVista.establecerPanel(tableLayoutPanel7);

                ctlVista.CambiaCPuntoVenta += new ControladorPuntoVenta.delegadoMovPuntoVenta(CambiaCPuntoVenta);

                ctlVista.construirVista(_movimiento, lstControl, pagoVenta, 0,Sesion.usuario.idTipoCaja);
                buscarPrecioGanaGanaActivo();
                if (VariablesGlobales.precioGanaGana)
                {
                    llenarlistaArticulosPrecioGanaGana();
                }
                
                llenarlistaArticulosCodigoBarras();

                cargarDatos();

                if (EsquemaTipoVenta.VentaSuper.Equals(_movimiento))
                {
                    permiteSwitch = true;
                }
                else
                {
                    permiteSwitch = true;
                    ventanaMayoreo = true;
                }

                this.WindowState      = FormWindowState.Maximized;
                wfAviso.StartPosition = FormStartPosition.CenterScreen;

                cargarTamanoImagen();

                Result<VariableConfiguracion> resBloqueo      = iVC.obtenerVariable(Sesion.usuario.idSucursal, Sesion.usuario.idCaja, "MONTO_BLOQUEO_CAJA");
                Result<VariableConfiguracion> resAvisoBloqueo = iVC.obtenerVariable(Sesion.usuario.idSucursal, Sesion.usuario.idCaja, "MONTO_AVISO_BLOQUEO_CAJA");

                if (resBloqueo.isSuccess() && resAvisoBloqueo.isSuccess())
                {
                    if (!(Int32.TryParse(resBloqueo.getResult().valor, out montoBloqueoCaja) && Int32.TryParse(resAvisoBloqueo.getResult().valor, out montoAvisoBloqueoCaja)))
                    {
                        montoBloqueoCaja = 5000;
                        montoAvisoBloqueoCaja = 4000;
                    }
                }
                else
                {
                    montoBloqueoCaja = 5000;
                    montoAvisoBloqueoCaja = 4000;
                }

                Result<VariableConfiguracion> res = iVC.obtenerVariableSN(Sesion.usuario.idSucursal, VARIABLE_DECIMALES);

                if (res.isSuccess())
                {
                    tipoRedondeo = res.getResult().valor;
                }
                else
                {
                    tipoRedondeo = "redondear";
                }

                verificarMontosBloqueoCaja();
                buscarSiExisteDinamica();
                buscarConcursoActivo();
               

                

                buscarConcursoActivoJardines();

                preguntarEsCliente();

               

                infoRecarga = null;
            }
            catch (Exception)
            {
                MessageBox.Show("Error en WF de punto de venta", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private decimal obtenerPorcentajeGanaGana()
        {
            Result<VariableConfiguracion> res = iVC.obtenerVariableSN(Sesion.usuario.idSucursal, "PORCENTAJE_GANA");
            if (res.isSuccess())
            {
                return Convert.ToDecimal(res.getResult().valor);
            }
            else
            {
                return 2.75M;
            }
        }

        private bool validarServicioRecargas()
        {
            Result<VariableConfiguracion> res = iVC.obtenerVariableSN(Sesion.usuario.idSucursal, "RECARGAS_ACTIVO");
            if (res.isSuccess())
            {
                return Convert.ToBoolean(res.getResult().valor);
            }
            else
            {
                return false;
            }
        }

        private bool validarPagoServicio()
        {
            Result<VariableConfiguracion> res = iVC.obtenerVariableSN(Sesion.usuario.idSucursal, "SERVICIOS_ACTIVO");
            if (res.isSuccess())
            {
                return Convert.ToBoolean(res.getResult().valor);
            }
            else
            {
                return false;
            }
        }

        private void obtenerTokenDiario()
        {
            RecargasS obj = new RecargasS(null);
            obj.autenticateAPI();
        }


        private void obtenerTokenDiarioServicio()
        {
            PagosServicio obj = new PagosServicio(null);
            obj.autenticateAPI();
        }

        private bool revisarToken()
        {
            RecargasS obj=new RecargasS(null);

            Token token= obj.ObtenerTokens();

            VariablesGlobales.token = token!=null?token.TokenBearer:"";

            return token != null;
        }

        //private bool revisarTokenServicio()
        //{
        //    PagosServicio obj = new PagosServicio(null);

        //    TokenServicio token = obj.ObtenerTokens();

        //    VariablesGlobales.tokenServicio = token != null ? token.TokenBearer : "";

        //    return token != null;
        //}


        private bool revisarTokenServicio()
        {
            PagosServicio obj = new PagosServicio(null);

            TokenServicio token = obj.ObtenerTokens();

            VariablesGlobales.tokenServicio = token != null ? token.TokenBearer : "";

            return token != null;
        }



        private void llenarlistaArticulosPrecioGanaGana()
        {
            

                Result<List<ArticulosGanaGana>> resAP = iAIG.consultaArticulosGanaGana();
                if (resAP.isSuccess())
                {
                    listaArticulosPrecioGanaGana = resAP.getResult();

                }

           
        }


        private void llenarlistaArticulosCodigoBarras()
        {


            //Result<List<int>> resAP = iAIG.consultaArticulosCodigoBarras();
            //if (resAP.isSuccess())
            //{
            //    listaArticulosCodigoBarras = resAP.getResult();

            //}


        }

        private void llenarlistaArticulosCostoClientes()
        {
            if (VariablesGlobales.costoclientes)
            {

                Result<List<int>> resAP = iAIG.consultaArticulosParticipantesCosto();
                if (resAP.isSuccess())
                {
                    listaArticulosCostoClientes = resAP.getResult();

                }
            }
            else
            {
                listaArticulosCostoClientes = new List<int>();
            }
        }

        private void verificarDinamicaCostoClientes()
        {
            Result<VariableConfiguracion> res = iVC.obtenerVariableSN(Sesion.usuario.idSucursal, "PRECIOS_CLIENTES");
            if (res.isSuccess())
            {
                VariablesGlobales.costoclientes = Convert.ToBoolean(res.getResult().valor); 
            }
            else
            {
                VariablesGlobales.costoclientes = false;
            }
        }

        private bool verificarPreguntarClienteCRM()
        {
            Result<VariableConfiguracion> res = iVC.obtenerVariableSN(Sesion.usuario.idSucursal, "CRM_ACTIVO");
            if (res.isSuccess())
            {
                return  Convert.ToBoolean(res.getResult().valor);
            }
            else
            {
                return  false;
            }
        }

        private bool verificarGanaActivo()
        {
            Result<VariableConfiguracion> res = iVC.obtenerVariableSN(Sesion.usuario.idSucursal, "GANA_ACTIVO");
            if (res.isSuccess())
            {
                return Convert.ToBoolean(res.getResult().valor);
            }
            else
            {
                return false;
            }
        }


        private bool verificarMensajeActivo()
        {
            Result<VariableConfiguracion> res = iVC.obtenerVariableSN(Sesion.usuario.idSucursal, "MENSAJE_ACTIVO");
            if (res.isSuccess())
            {
                return Convert.ToBoolean(res.getResult().valor);
            }
            else
            {
                return false;
            }
        }

        private bool utilizaLlavero()
        {
            Result<VariableConfiguracion> res = iVC.obtenerVariableSN(Sesion.usuario.idSucursal, "UTILIZA_LLAVERO");
            if (res.isSuccess())
            {
                return Convert.ToBoolean(res.getResult().valor);
            }
            else
            {
                return false;
            }
        }

        private void llenarCombos()
        {
            lstCombosActivos = new List<Combo>();

            

            List<ComboLISTA> lista=new List<ComboLISTA>();

            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "select m.Id_Combo,m.CB_CVECBO,m.CB_DESCRI,Convert(decimal(18,6),M.CB_PRECIO),D.CB_CVEART,D.CB_NOMART,Convert(decimal(18,2),d.CB_COSTOS),Convert(decimal(18,6),D.CB_PRECIOS),Convert(decimal(18,2),D.CB_CANTID) from MCOMBOS m inner join DCOMBOS d on m.CB_CVECBO=d.CB_CVECBO where convert(date,getdate()) between m.CB_FECINI and m.CB_FECFIN ";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    ComboLISTA c=new ComboLISTA();

                    c.idCombo = Convert.ToInt32(dr[0].ToString());
                    c.claveCombo = dr[1].ToString();
                    c.descCombo = dr[2].ToString();
                    c.precioCombo = Convert.ToDecimal(dr[3].ToString());
                    c.claveArticulo = dr[4].ToString();
                    c.nomArticulo = dr[5].ToString();
                    c.costoarticulo = Convert.ToDecimal(dr[6].ToString());
                    c.precioArticulo = Convert.ToDecimal(dr[7].ToString());
                    c.cantidadArticulo = Convert.ToDecimal(dr[8].ToString());
                    lista.Add(c);
                }

                bd.Cerrar();


                List<int> listaId=new List<int>();

                listaId = (from con in lista
                           select con.idCombo).Distinct().ToList();

                foreach(int id in listaId)
                {
                    ComboLISTA com =(from c in lista
                                     where c.idCombo == id
                                     select c).FirstOrDefault();
                    Combo combo = new Combo();

                        combo.idCombo = com.idCombo;
                    combo.claveCombo= com.claveCombo;
                    combo.precioCombo= com.precioCombo;

                    combo.descCombo= com.descCombo;

                    List<ArticulosCombo> lstdetalles = new List<ArticulosCombo>();

                    

                    List<ComboLISTA> comdet = (from c in lista
                                               where c.idCombo==com.idCombo
                                      select c).ToList();

                    foreach(ComboLISTA item in comdet)
                    {
                        ArticulosCombo detalle = new ArticulosCombo();

                        detalle.claveArticulo = item.claveArticulo;
                        detalle.nomArticulo = item.nomArticulo;
                        detalle.cantidadArticulo = item.cantidadArticulo;
                        detalle.costoarticulo = item.costoarticulo;
                        detalle.precioArticulo = item.precioArticulo;

                        lstdetalles.Add(detalle);

                    }

                    combo.ArtsCombo = lstdetalles;

                    lstCombosActivos.Add(combo);

                }


            }
            catch (Exception)
            {
                MessageBox.Show("No se cargo los datos del emisor", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }






        }

        private void preguntarEsCliente()
        {
            if (concursoActivo)
            {
                //aniversario
                        //WFClienteConcurso cliente = new WFClienteConcurso(false);
                        //cliente.StartPosition = FormStartPosition.CenterScreen;
                        //cliente.contrato = this;
                        //cliente.ShowDialog();
 
            }
        }

        private void preguntarEsClienteCRM()
        {
            //if (concursoActivo)
            //{v27480046821

            WFClienteCRM cliente = new WFClienteCRM(false);
            cliente.StartPosition = FormStartPosition.CenterScreen;
            cliente.contrato = this;
            cliente.ShowDialog();

            int a = 0;



            //}
        }

        /// <summary>
        /// Busca si existe dinamica activa para preguntar por los premios al final de cada venta
        /// </summary>
        private void buscarSiExisteDinamica()
        {
            try
            {
                Result<bool> res = iDinamicas.existeDinamica();

                if (res.isSuccess())
                {
                    existeDinamica = res.getResult();
                }
                else
                {
                    existeDinamica = false;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error en buscar si existe dinámica", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        

        private void buscarPrecioGanaGanaActivo()
        {
            Result<bool> res = null;


            try
            {
                res = iDinamicas.precioGanaGana();
                if (res.isSuccess())
                {

                    if (res.getResult())
                    {
                        precioGanaGana = true;
                        VariablesGlobales.precioGanaGana= precioGanaGana;
                        
                    }
                    else
                    {
                        precioGanaGana = false;
                        VariablesGlobales.precioGanaGana = precioGanaGana;

                    }
                }
                else
                {
                    VariablesGlobales.precioGanaGana = false;
                }
            }
            catch (Exception ex2)
            {
                MessageBox.Show("Error en buscar si el precio Gana Gana esta activo: " + ex2.Message, "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                VariablesGlobales.precioGanaGana = false;
            }

            //concursoActivo = false;
            //lblOportunidades.Visible = false;
            //}
            //}
            //catch (Exception ex)
            //{
            //    try
            //    {
            //        if (res.isSuccess())
            //        {
            //            concursoActivo = true;
            //        }
            //        else
            //        {
            //            concursoActivo = false;
            //        }
            //    }
            //    catch (Exception ex2)
            //    {
            //        MessageBox.Show("Error en buscar si el concurso esta activo: " + ex.Message, "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    }


            //}
        }
        private void buscarConcursoActivo()
        {
            Result<bool> res = null;


            try
            {
                res = iDinamicas.concursoActivo();
                if (res.isSuccess())
                {
                    
                    if (res.getResult()) {
                        concursoActivo = true;
                       lblOportunidades.Visible = true;
                        concursoNestleActivo = false;

                        if (ClienteConcurso != null)
                        {
                            lblOportunidades.Text = "Hola " + ClienteConcurso.nombre + " Tienes un saldo de: " + totalConcurso + "  que se sumaran a tu saldo registrado de $" + ClienteConcurso.saldo;
                        }
                        else
                        {
                            lblOportunidades.Text = "Tienes 0 oportunidades";
                        }
                        lblOportunidades.Refresh();
                    }
                    else
                    {
                        concursoActivo = false;
                        lblOportunidades.Visible = false;
                    }
                }
                else
                {
                    
                }
            }
            catch (Exception ex2)
            {
                MessageBox.Show("Error en buscar si el concurso esta activo: " + ex2.Message, "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            //concursoActivo = false;
            //lblOportunidades.Visible = false;
            //}
            //}
            //catch (Exception ex)
            //{
            //    try
            //    {
            //        if (res.isSuccess())
            //        {
            //            concursoActivo = true;
            //        }
            //        else
            //        {
            //            concursoActivo = false;
            //        }
            //    }
            //    catch (Exception ex2)
            //    {
            //        MessageBox.Show("Error en buscar si el concurso esta activo: " + ex.Message, "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    }


            //}
        }


        private void buscarConcursoActivoJardines()
        {
            Result<bool> res = null;


            try
            {
                res = iDinamicas.concursoActivoJardines();
                if (res.isSuccess())
                {

                    if (res.getResult())
                    {
                        concursoActivoJardines = true;
                        lblOportunidades.Visible = true;
                        concursoNestleActivo = false;

                        //if (ClienteConcurso != null)
                        //{
                        //    lblOportunidades.Text = "Hola " + ClienteConcurso.nombre + " Tienes un saldo de: " + totalConcurso + "  que se sumaran a tu saldo registrado de $" + ClienteConcurso.saldo;
                        //}
                        //else
                        //{
                        //    lblOportunidades.Text = "Tienes 0 oportunidades";
                        //}
                        //lblOportunidades.Refresh();
                    }
                    else
                    {
                        concursoActivoJardines = false;
                        //lblOportunidades.Visible = false;
                    }
                }
                else
                {

                }
            }
            catch (Exception ex2)
            {
                MessageBox.Show("Error en buscar si el concurso esta activo: " + ex2.Message, "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            //concursoActivo = false;
            //lblOportunidades.Visible = false;
            //}
            //}
            //catch (Exception ex)
            //{
            //    try
            //    {
            //        if (res.isSuccess())
            //        {
            //            concursoActivo = true;
            //        }
            //        else
            //        {
            //            concursoActivo = false;
            //        }
            //    }
            //    catch (Exception ex2)
            //    {
            //        MessageBox.Show("Error en buscar si el concurso esta activo: " + ex.Message, "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    }


            //}
        }

        private void buscarConcursoNestleActivo()
        {
            Result<bool> res = null;


            try
            {
                res = iDinamicas.concursoNestleActivo();
                if (res.isSuccess())
                {

                    if (res.getResult() && !concursoActivo)
                    {
                        concursoNestleActivo = true;
                        lblOportunidades.Visible = true;

                        lblOportunidades.Text = "";
                        //if (ClienteConcurso != null)
                        //{
                        //    lblOportunidades.Text = "Hola " + ClienteConcurso.nombre + " Tienes un saldo de: " + totalConcurso + "  que se sumaran a tu saldo registrado de $" + ClienteConcurso.saldo;
                        //}
                        //else
                        //{
                        //    lblOportunidades.Text = "Tienes 0 oportunidades";
                        //}
                        lblOportunidades.Refresh();
                    }
                    else
                    {
                        concursoNestleActivo = false;
                        lblOportunidades.Visible = false;
                    }
                }
                else
                {

                }
            }
            catch (Exception ex2)
            {
                MessageBox.Show("Error en buscar si el concurso esta activo: " + ex2.Message, "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            //concursoActivo = false;
            //lblOportunidades.Visible = false;
            //}
            //}
            //catch (Exception ex)
            //{
            //    try
            //    {
            //        if (res.isSuccess())
            //        {
            //            concursoActivo = true;
            //        }
            //        else
            //        {
            //            concursoActivo = false;
            //        }
            //    }
            //    catch (Exception ex2)
            //    {
            //        MessageBox.Show("Error en buscar si el concurso esta activo: " + ex.Message, "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    }


            //}
        }

        private void mostrarPremiosObtenidos(string folioVenta)
        {
            try
            {
                Result<string> res = iDinamicas.obtenerTextoPremios(folioVenta);
                string premios = string.Empty;

                if (res.isSuccess())
                {
                    premios = res.getResult();
                }

                if (premios != string.Empty)
                {
                    MessageBox.Show(premios, "Dinamica", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error en mostrar premios obtenidos", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Obtiene la variable de configuracion ENLACE_BANCO_TIPO, para realizar el enlace con terminal Santander o Bancomer
        /// </summary>
        private void configurarEnlaceBanco()
        {
            try
            {
                Result<VariableConfiguracion> res = iVC.obtenerVariable(Sesion.usuario.idSucursal, Sesion.usuario.idCaja, "ENLACE_BANCO_TIPO");

                if (res.isSuccess())
                {
                    switch (res.getResult().valor)
                    {
                        case "bancomer":
                            Result<Sucursal> resS = iSuc.consultarPorId(Sesion.usuario.idSucursal);
                            if (resS.isSuccess())
                            {
                                string afilacion = resS.getResult().AfiliacionBancomer;

                                if (afilacion.Length != 8)
                                {
                                    filtrarFormasPagoEnlaceBanco = false;
                                    MessageBox.Show(Errores.ERROR_AFILIACION_BANCOMER, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                                else
                                {
                                    filtrarFormasPagoEnlaceBanco = false;
                                    iEnlace = new ControladorEnlaces(this, iTransBanco, iUSantander, iVC, BancosEnlace.Bancomer);
                                    iEnlace.realizaEnlanceBanco();
                                }
                            }
                            else
                            {
                                filtrarFormasPagoEnlaceBanco = true;
                                MessageBox.Show(Errores.ERROR_AFILIACION_BANCOMER, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            break;

                        case "santander":
                            filtrarFormasPagoEnlaceBanco = false;
                            iEnlace = new ControladorEnlaces(this, iTransBanco, iUSantander, iVC, BancosEnlace.Santander);
                            iEnlace.realizaEnlanceBanco();
                            break;

                        default:
                            filtrarFormasPagoEnlaceBanco = true;
                            break;
                    }
                }
                else
                {
                    filtrarFormasPagoEnlaceBanco = true;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error configurar enlace de banco", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Inicializa los eventos asociados al BackgroundWorker de la carga de productos
        /// </summary>
        //private void InitializeBackgroundWorker()
        //{
        //    try
        //    {
        //        bwRecarga.DoWork += new DoWorkEventHandler(bwRecarga_DoWork);
        //        bwRecarga.RunWorkerCompleted += new RunWorkerCompletedEventHandler(bwRecarga_RunWorkerCompleted);
        //        bwRecarga.ProgressChanged += new ProgressChangedEventHandler(bwRecarga_ProgressChanged);
        //    }
        //    catch (Exception)
        //    {
        //        MessageBox.Show("Error al iniciar BackgroundWorker", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}

        /// <summary>
        /// Asocia la tarea a realizar al Worker
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bwRecarga_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                BackgroundWorker worker = sender as BackgroundWorker;
                e.Result = recargasServicios.cargarProductos(worker, e);
            }
            catch (Exception)
            {
                MessageBox.Show("Error en bwRecarga DoWork", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Funcionalidad asociada al progreso del worker
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        //private void bwRecarga_ProgressChanged(object sender, ProgressChangedEventArgs e)
        //{
        //    try
        //    {
        //        porcentaje = e.ProgressPercentage;
        //        wfProgreso.actualizar(porcentaje);
        //    }
        //    catch (Exception)
        //    {
        //        MessageBox.Show("Error en bwRecarga ProgressChanged", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}

        /// <summary>
        /// Funcionalidad asociada al termino del Worker de carga de productos
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        //private void bwRecarga_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        //{
        //    try
        //    {
        //        // First, handle the case where an exception was thrown.
        //        if (e.Error != null)
        //        {
        //            MessageBox.Show(e.Error.Message);
        //        }
        //        else
        //        {
        //            // Finally, handle the case where the operation 
        //            // succeeded.
        //            recargasServicios.productos = (List<ProductoRecargas>)e.Result;

        //            if (Application.OpenForms["WFProgresoProductos"] != null)
        //            {
        //                wfProgreso.Visible = false;
        //                recarga();
        //            }

        //            wfProgreso.Close();
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        MessageBox.Show("Error en bwRecarga RunWorkerCompleted", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}

        public void cargarTamanoImagen()
        {
            try
            {
                //int altura = 0, ancho = 0;

                //Result<VariableConfiguracion> resAltura = iVC.obtenerVariableSN(Sesion.usuario.idSucursal, "PIX_ALTO_IMG_PROMO");

                //if (resAltura.isSuccess())
                //{
                //    VariableConfiguracion v = resAltura.getResult();
                //    altura = Convert.ToInt32(v.valor);
                //}

                //Result<VariableConfiguracion> resAncho = iVC.obtenerVariableSN(Sesion.usuario.idSucursal, "PIX_ANCHO_IMG_PROMO ");

                //if (resAncho.isSuccess())
                //{
                //    VariableConfiguracion v = resAncho.getResult();
                //    ancho = Convert.ToInt32(v.valor);
                //}

                //if (resAltura.isSuccess() && resAncho.isSuccess())
                //{
                //    this.pbGaleriaPromocion.Size = new System.Drawing.Size(altura, ancho);
                //}
                //else
                //{
                    this.pbGaleriaPromocion.Size = new System.Drawing.Size(200, 100);
                //}
                //this.pbGaleriaPromocion.Visible = false;
            }
            catch (Exception)
            {
                MessageBox.Show("Error en cargar tamaño de imagen", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        


        /// <summary>
        /// Cuando la cuenta por pagar es menor o igual a 0, se debe de guardar la venta.
        /// </summary>
        void ctlPPV_ventaPagada()
        {

            
            try
            {
                if (!ctlAPV.hayArticulosRecarga())
                {
                    infoRecarga = null;
                }

                if (!ctlAPV.hayArticulosServicio())
                {
                    pagoServicioPV = null;
                }

                if (ctlAPV.valorEsRecarga() || infoRecarga != null)
                {
                    //if (recargasServicios.AccesoInternet())
                    //{
                        if (bandera == 0)
                        {
                            //Guardamos venta si es recarga y si se completo el servicio con el proveedor
                            if (guardarRecargaTelefonica())  //Aqui guardar la peticion y la Venta para ver si se realizo o no RECARGAS CAMBIO
                            {


                                #region Anterior;
                                //if (RecargaTelefonicaProveedor() && infoRecarga.id_recarga>0)
                                //{
                                //    guardarVenta();

                                //    //totalConcurso = ctlT.obtenerTotalConcurso();

                                //    //int totalIntentos = CalcularNumeroOportunidades(totalConcurso);



                                //    //loader = new WFLoader(sFolioVenta,totalIntentos,totalConcurso,0);
                                //    //    loader.codigoVerificado += checarRespuestaIntentos;
                                //    //    loader.Show();





                                //}
                                //else
                                //{
                                //    if (!modEstadoRecargaTelefonica())
                                //    {
                                //        MessageBox.Show("No se actualizo los datos de recarga que no se concreto, favor de avisar a programación.", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                //    }

                                //    ventaCanceladaPorUSuario = false;
                                //    MessageBox.Show("No se realizo el servicio de recarga telefónica por errores con el proveedor, favor de devolver el dinero al cliente. No se genero ningún cargo de venta.", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                //    accionCancelarVenta(true);
                                //}

                                #endregion

                                #region NUEVO


                                Recargas.RecargasS objRecargas = new Recargas.RecargasS(infoRecarga);

                               bool realizoRecarga= objRecargas.realizarRecarga(infoRecarga);

                                if (realizoRecarga)
                                {
                                    guardarVenta();
                                    MessageBox.Show("Recarga Realizada Correctamente.", "Recarga Correcta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else
                                {
                                    
                                    MessageBox.Show("No se llevo a cabo la recarga.", "Error de Recarga", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    limpiarVenta();
                                }


                                #endregion





                            }
                            else
                            {
                                ventaCanceladaPorUSuario = false;
                                MessageBox.Show("No se guardo los datos de recarga, favor de devolver el dinero al cliente. No se genero ningún cargo de venta.", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                accionCancelarVenta(true);
                            }
                        }
                        else
                        {
                            MessageBox.Show("La venta ya se cobro y se volvió a presionar Enter, por favor consulte con sistemas si la venta se registró y cancele este movimiento cerrando y volviendo a abrir esta ventana de punto de venta para evitar duplicar la información", "Advertencia De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }



                        //hasta aqui

                        if (infoRecarga == null)
                        {
                            infoRecarga = new infoRecarga();
                            infoRecarga.tel = "";
                        }


                        if (infoRecarga.tel != "")
                        {
                            if (!validarRecarga(infoRecarga.id_ma))
                            {

                                if (!guardarRecargaTelefonica())
                                {
                                    MessageBox.Show("Se reintento guardar la Recarga pero no fue posible, Favor de avisar a programación", "Advertencia De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                                else
                                {

                                    if (RecargaTelefonicaProveedor())
                                    {
                                        if (!modEstadoRecargaTelefonica())
                                        {
                                            MessageBox.Show("Se reintento Actualizar los datos de la recarga pero no fue posible, Favor de avisar a programación", "Advertencia De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                        }
                                    }
                                    else
                                    {
                                        MessageBox.Show("Se reintento hacer la recarga pero no fue posible, Favor de avisar a programación", "Advertencia De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    }



                                }


                            }

                        }



                        ///Hasta aqui


                 



                   
                }
                else if (ctlAPV.valorEsServicio() || pagoServicioPV != null)
                {
                    if (bandera == 0)
                    {
                        //Guardamos venta si es recarga y si se completo el servicio con el proveedor
                        if ( guardarPagoServicio())  //Aqui guardar la peticion y la Venta para ver si se realizo o no RECARGAS CAMBIO
                        {


                            #region Anterior;
                            //if (RecargaTelefonicaProveedor() && infoRecarga.id_recarga>0)
                            //{
                            //    guardarVenta();

                            //    //totalConcurso = ctlT.obtenerTotalConcurso();

                            //    //int totalIntentos = CalcularNumeroOportunidades(totalConcurso);



                            //    //loader = new WFLoader(sFolioVenta,totalIntentos,totalConcurso,0);
                            //    //    loader.codigoVerificado += checarRespuestaIntentos;
                            //    //    loader.Show();





                            //}
                            //else
                            //{
                            //    if (!modEstadoRecargaTelefonica())
                            //    {
                            //        MessageBox.Show("No se actualizo los datos de recarga que no se concreto, favor de avisar a programación.", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            //    }

                            //    ventaCanceladaPorUSuario = false;
                            //    MessageBox.Show("No se realizo el servicio de recarga telefónica por errores con el proveedor, favor de devolver el dinero al cliente. No se genero ningún cargo de venta.", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            //    accionCancelarVenta(true);
                            //}

                            #endregion

                            #region NUEVO


                           // Recargas.RecargasS objRecargas = new Recargas.RecargasS(infoRecarga);

                            PagosServicio objPgoServicio = new PagosServicio(pagoServicioPV);

                            bool realizoServicio = objPgoServicio.realizarServicio();

                            if (realizoServicio)
                            {
                                guardarVenta();
                                MessageBox.Show("Pago De Servicio Realizado Correctamente.", "Recarga Correcta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {

                                MessageBox.Show("No se llevo a cabo El pago del Servicio.", "Error de Recarga", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                limpiarVenta();
                            }


                            #endregion





                        }
                        else
                        {
                            ventaCanceladaPorUSuario = false;
                            MessageBox.Show("No se guardo los datos de recarga, favor de devolver el dinero al cliente. No se genero ningún cargo de venta.", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            accionCancelarVenta(true);
                        }
                    }
                    else
                    {
                        MessageBox.Show("La venta ya se cobro y se volvió a presionar Enter, por favor consulte con sistemas si la venta se registró y cancele este movimiento cerrando y volviendo a abrir esta ventana de punto de venta para evitar duplicar la información", "Advertencia De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    if (bandera == 0)
                    {
                        guardarVenta();

                        
                    }
                    else
                    {
                        MessageBox.Show("La venta ya se cobro y se volvió a presionar Enter, por favor consulte con sistemas si la venta se registró y cancele este movimiento cerrando y volviendo a abrir esta ventana de punto de venta para evitar duplicar la información", "Advertencia De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error en ctlPPV de venta pagada", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool guardarPagoServicio()
        {
            Conexion.SqlServer bd = new Conexion.SqlServer();

            try
            {
                string sql = "INSERT INTO servicios_ventas(id_producto,id_movimiento_almacen,id_estado,fecha_registro,monto,costo_servicio,referencia,no_autorizacion,descripcion,codigo_respuesta,transaccion_servicio) " +
                             "VALUES(" +
                             pagoServicioPV.id_producto + "," +
                             pagoServicioPV.id_movimiento_almacen + "," +
                             pagoServicioPV.id_estado + "," +
                             "GETDATE()," +
                             pagoServicioPV.monto + "," +
                             pagoServicioPV.costo + "," +
                             "'" + pagoServicioPV.referencia + "'," +
                             "'" + pagoServicioPV.no_autorizacion + "'," +
                             "'" + pagoServicioPV.descripcion + "'," +
                             pagoServicioPV.rcode + "," +

                             "(select isnull(max(transaccion_servicio),0)+1 from servicios_ventas)" + "); SELECT @@IDENTITY;";

                bd.Conectar();
                bd.Begin();
                bd.Command(sql);

                pagoServicioPV.id_servicio_venta = bd.Transaccion(sql);

                bd.Commit();
                bd.Cerrar();

                if (pagoServicioPV.id_servicio_venta > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception)
            {
                bd.Rollback();
                bd.Cerrar();

                return false;
            }
        }

        private bool ReintentarRecarga()
        {
            throw new NotImplementedException();
        }

        private bool validarRecarga(int id_ma)
        {
            bool existe_registro = true;
           // Conexion.SqlServer bd = new Conexion.SqlServer();

            try
            {
                string sql = "select count(1) from recargas_ventas where id_movimiento_almacen="+id_ma;

                Conexion.SqlServer bd = new Conexion.SqlServer();

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    int existe = Convert.ToInt32(dr[0].ToString());
                    existe_registro = existe == 0 ? false : true;


                 }

                bd.Cerrar();



                return existe_registro;

            }
            catch (Exception)
            {

                return true;
            }
        }

        /// <summary>
        /// Valida que la recarga tenga un estatus final
        /// </summary>
        /// <param name="respuesta"></param>
        /// <returns></returns>
        private bool terminarRecarga(EsquemaCodigoRespuesta respuesta)
        {
            bool valido = true;

            try
            {
                switch (respuesta)
                {
                    case EsquemaCodigoRespuesta.exito:
                        valido = true;
                        break;

                    default:
                        valido = false;
                        break;
                }

                return valido;
            }
            catch (Exception)
            {
                MessageBox.Show("Error en terminar recarga", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return valido = false;
            }
        }

        private void hacerProrrateoComisiones(decimal comision, decimal totalPagado, bool formaPagoAgregada)
        {
            try
            {
                if (!formaPagoAgregada)
                {
                    RNPuntoDeVenta.prorrateoComisionPagoTarjeta(listaVentaSuper, listaVentaMayoreo,listaCombos, comision, tipoRedondeo);
                    ctlAGPV.actualizarGridPorProrrateo();
                }

                if(!esPagoCredito)
                ctlT.actualizarTotalesFormaPago(totales.totalIU, totales.totalIU - totalPagado);
                else
                   ctlT.actualizarTotalesFormaPagoCredito(totalDeuda, totalDeuda - totalPagado);
            }
            catch (Exception)
            {
                MessageBox.Show("Error en hacer prorrateo de comisiones", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cargarDatos()
        {
            try
            {
                Result<VariableConfiguracion> resC = iVC.obtenerVariable(Sesion.usuario.idSucursal, Sesion.usuario.idCaja, "LIMITAR_VENTA_FAC_EFEC");

                if (resC.isSuccess())
                {
                    variablePreguntarLimitarVentaFac = bool.Parse(resC.getResult().valor);
                }
                else
                {
                    variablePreguntarLimitarVentaFac = false;
                }

                sucursal = Sesion.usuario.idSucursal;
                ctlGPPV = new ControladorGaleriaPromociones(iP, pbGaleriaPromocion, iVC);
                Thread hiloGaleria = new Thread(new ThreadStart(ctlGPPV.comenzarGaleriaPromocion));

                hiloGaleria.Start();

                ctlCPPV = new ControladorPreciosPuntoVenta(iAIG, iAP, iUM, DGVNombreDeProducto, gpNombreProducto, movimiento, lbPrecioSugerido, lbPrecioVenta, iAA, lbRelacion, iVC,listaArticulosCostoClientes);
                ctlEPV = new ControladorEncabezadoPuntoVenta(movimiento, iAlmacen, cmbAlmacen, sucursal, tbRFCCliente, iCliente, iDatosFacturacion, tbRZCliente, errorProvider1, busquedaAvanzada, daoBusquedaAvanzada, iU, cmbVendedor, iCR);
                ctlEPV.clienteCambiado += clienteCambiado;
                ctlEPV.almacenCambiado += ctlEPV_almacenCambiado;
                idAlmacen = ctlEPV.cargarAlmacen();

                Result<List<int>> resAE= iAIG.consultaArticulosExcluidosConcurso();
                if (resAE.isSuccess())
                {
                    listaArticulosExcluidos = resAE.getResult();
                    
                }

                if (concursoNestleActivo)
                {

                    Result<List<int>> resAP = iAIG.consultaArticulosParticipantesConcurso();
                    if (resAP.isSuccess())
                    {
                        listaArticulosParticipantes = resAP.getResult();

                    }
                }
              



                ctlEPV.cargarVendedor();
                llenarCombos();

                ctlP = new ControladorPrecios(iAIG, iAP, iAO, iPA, listaArticulosCostoClientes,listaArticulosPrecioGanaGana, listaArticulosCodigoBarras);
                ctlPr = new ControladorPremios(iPremio);
                vPV = new ValidadorPuntoVenta(tbCodigoArticulo, tbNombreArticulo, tbCant, errorProvider1, tbReferencia, tbImporte, cmbTipoDePago, tbRZCliente, tbRFCCliente);
                ctlAPV = new ControladorArticulosPuntoVenta(iAIG, tbCodigoArticulo, tbNombreArticulo, tbCant, cmbUnidad, iUM, movimiento, iAP, gpNombreProducto, lbPrecioSugerido, lbPrecioVenta, iIR, iAA, ctlAGPV, ctlP, iVC, errorProvider1, iAE, listaVentaSuper, listaVentaMayoreo, idAlmacen, vPV, iCotizacion,lstCombosActivos,listaCombos,listaCombosDetalles, listaArticulosCostoClientes);
                ctlAPV.limpiarGrid += limpiarGridPrecios;
                ctlAPV.articuloBuscado += articuloBuscadoSinAgregar;
                ctlAPV.listaVentaModificada += actualizarGrid;
                ctlAPV.cantidadEditadaCero += eliminarArticuloPorEdicion;
                ctlAPV.iniciarMonitoreo += initMon;
                ctlPPV = new ControladorPagoPuntoVenta(cmbTipoDePago, tbImporte, tbReferencia, DGVFormaDePago, iFPPV, lblAPagar, lblPagado, lblPorPagarMonto, lblPorPagarTexto, lblReferencia, vPV, iEnlace, iValeDev, totales, wfAviso, iGenerador, iVC, iValeDevTrans, errorProvider1, this, filtrarFormasPagoEnlaceBanco, movimiento, iAE, ctlEPV, lblOportunidades);
                ctlPPV.ventaPagada += ctlPPV_ventaPagada;
                ctlPPV.ImprimirAnticipo += imprimirValeAnticipo;
                ctlPPV.cambioEnComisiones += hacerProrrateoComisiones;
                ctlPPV.imprimirVale += imprimirValeDevolucionTransaccion;
                ctlPPV.hacerSwitch += switchVentaPago;
                //ctlAGPV = new ControladorGridPuntoVenta(movimiento, DGVVenta, importe, tbCodigoArticulo, listaVentaSuper, listaVentaMayoreo, listaEliminados, ctlP, listaPromociones, iVC);
                ctlAGPV = new ControladorGridPuntoVenta(movimiento, DGVVenta, importe, tbCodigoArticulo, listaVentaSuper, listaVentaMayoreo, listaEliminados, ctlP, listaPromociones, iVC,listaCombos, listaCombosDetalles, lstCombosActivos);
                ctlAGPV.filaCambiada += cambiarPrecios;
                ctlAGPV.filaEnter += editarArticulo;
                ctlAGPV.gridActualizado += gridActualizado;
                ctlAGPV.listaVentaModificada += actualizarGridEliminados;
                ctlAGPV.gridLeaveFocus += gridLeaveFocus;
                ctlAPV.nuevoArticulo += ctlAGPV.establecerNuevoArticulo;
                ctlE = new ControladorEscaner();
                ctlVP = new ControladorVerificadorPrecios(ctlP, ctlE, ctlAPV, iAIG, iVC, iUM, iAA);
                ctlVPr = new ControladorVerificadorPremios(ctlPr);
                //ctlT = new ControladorTotales(lblTotalArticulos, lblTotal, listaVentaSuper, listaVentaMayoreo, listaPromociones, totales, lblTotales1, lblTotales2, this, listaArticulosExcluidos);
                //ctlT = new ControladorTotales(lblTotalArticulos, lblTotal, listaVentaSuper, listaVentaMayoreo, listaPromociones, totales, lblTotales1, lblTotales2, this, listaArticulosExcluidos,listaCombos);
                ctlT = new ControladorTotales(lblTotalArticulos, lblTotal, listaVentaSuper, listaVentaMayoreo, listaPromociones, totales, lblTotales1, lblTotales2, this, listaArticulosExcluidos, listaCombos,listaArticulosParticipantes);
                ctlCajaPV = new ControladorCajaPuntoVenta(iVC);
                ctlPromociones = new ControladorPromociones(iP, iAE, iAProv, iAlmacen, listaPromociones, listaArticulosPromoTiempo);

                ctlE.codigoBarrasEscaneado += codigoBarrasEscaneado;
                ctlCajon = new ControladorCajon(iVC);
                ctlCot = new ControladorCotizaciones(iCotizacion);

                if (ctlEPV.errorCargar || ctlAPV.errorCargar || ctlPPV.errorCargar)
                {
                    string mensajeError = ctlEPV.mensajeError + ctlAPV.mensajeError + ctlPPV.mensajeError;
                    errorCargar = true;

                    if (errorCargar)
                    {
                        MessageBox.Show(mensajeError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    if (ctlCajaPV.cajaEstaBloqueada())
                    {
                        ctlAPV.ventaBloqueada(true);
                        MessageBox.Show(Errores.CAJA_BLOQUEADA_MOVIMIENTO.Replace(":movimiento", "una Venta"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error en cargar datos", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void gridLeaveFocus()
        {
            try
            {
                ctlCPPV.vaciarGrid();
                ctlCPPV.limpiarImportes();
            }
            catch (Exception)
            {
                MessageBox.Show("Error en grid leave focus", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ctlEPV_almacenCambiado(int idAlmacen)
        {
            try
            {
                this.idAlmacen = idAlmacen;
                ctlAPV.establecerIdAlmacen(idAlmacen);
            }
            catch (Exception)
            {
                MessageBox.Show("Error en ctlEPV almacén cambiado", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void codigoBarrasEscaneado(string codigoBarras)
        {
            try
            {
                if (!ventaBloqueadaPorMonto && !pagosActivo)
                {
                    int cantidadArticulos = listaVentaSuper.Count;
                    ctlAPV.agregarArticuloDesdeEscaner(codigoBarras);
                    if (cantidadArticulos != 1 && listaVentaSuper.Count == 1)
                    {
                        fechaInicioCobro = DateTime.Now;
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error en código de barras escaneado", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /*private void calcularImporte(decimal precio, Impuesto iva, Impuesto ieps)
        {
            importe = ((precio * iva.Tasa) / 100 + (precio * ieps.Tasa) / 100 + precio) * Convert.ToDecimal(tbCant.Text);  
        }*/

        public void articuloBuscado(int id, bool esPromocion)
        {
            try
            {
                if (esPromocion)
                {
                    ctlCPPV.vaciarGrid();
                }
                else
                {
                    Result<Core.Modelos.Articulo> res = iAIG.consultaPorId(id);

                    if (res.isSuccess())
                    {
                        ctlCPPV.cargarPrecios(res.getResult());
                    }
                    else

                    {
                        ctlCPPV.vaciarGrid();

                        if (!res.getError()._message.Equals(Errores.SIN_RESULTADOS))
                        {
                            MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error en artículo buscado", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void cargarPreciosVentaSugerido(int id, decimal precio, bool esPromocion)
        {
            try
            {
                

                if (esPromocion)
                {
                    lbPrecioVenta.Text = "--";
                    lbPrecioSugerido.Text = "--";
                }
                else
                {
                    Result<ArticuloAdicionales> resAA = iAA.consultaPorIdArticulo(id);

                    if (resAA.isSuccess())
                    {
                        ArticuloAdicionales aa = resAA.getResult();
                        lbPrecioVenta.Text = (Math.Truncate(precio * 1000000) / 1000000).ToString("C");
                        decimal precioSugerido = Math.Truncate((precio + (precio * aa.precioSugerido) / 100) * 1000000) / 1000000;
                        //lbPrecioVenta.Text = Math.Round(precio, 2).ToString("C");
                        //decimal precioSugerido = Math.Round((precio + (precio * aa.precioSugerido) / 100), 2);
                        lbPrecioSugerido.Text = precioSugerido.ToString("C");
                        ArticuloPuntoVenta artPV = listaVentaSuper.Find(x => x.idArticulo == id);

                        if (artPV != null)
                        {
                            artPV.precioSugerido = precioSugerido;
                        }
                        else
                        {
                            artPV = listaVentaMayoreo.Find(x => x.idArticulo == id);

                            if (artPV != null)
                            {
                                artPV.precioSugerido = precioSugerido;
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error en cargar precios de venta sugerido", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private double Ajusta(double Precio)
        {
            double Pre = Precio;
            double nCifra = Convert.ToDouble(Precio);
            double nEntero = Math.Truncate(nCifra);
            double nDifEnt = nCifra - nEntero;
            double nNumDec = 0;
            if (nDifEnt < 0)
            {
                nEntero = nEntero - 1;
                nDifEnt = nCifra - nEntero;
            }
            if (nEntero <= 15)
            {
                if (nDifEnt > 0.0499999 && nDifEnt <= 0.1499999) nNumDec = 0.10;
                if (nDifEnt > 0.1499999 && nDifEnt <= 0.2499999) nNumDec = 0.20;
                if (nDifEnt > 0.2499999 && nDifEnt <= 0.3499999) nNumDec = 0.30;
                if (nDifEnt > 0.3499999 && nDifEnt <= 0.4499999) nNumDec = 0.40;
                if (nDifEnt > 0.4499999 && nDifEnt <= 0.5499999) nNumDec = 0.50;
                if (nDifEnt > 0.5499999 && nDifEnt <= 0.6499999) nNumDec = 0.60;
                if (nDifEnt > 0.6499999 && nDifEnt <= 0.7499999) nNumDec = 0.70;
                if (nDifEnt > 0.7499999 && nDifEnt <= 0.8499999) nNumDec = 0.80;
                if (nDifEnt > 0.8499999 && nDifEnt < 1) nNumDec = 0.90;
            }
            else if (nEntero > 15 && nEntero <= 100)
            {
                if (nDifEnt > 0.0499999 && nDifEnt <= 0.5099999) nNumDec = 0.50;
                if (nDifEnt > 0.5099999 && nDifEnt <= 0.9099999) nNumDec = 0.90;
                if (nDifEnt > 0.9099999 && nDifEnt < 1.0) nNumDec = 1;
                if (nDifEnt > 0.97 & nDifEnt < 0.999999999) nNumDec = 0.98;
            }
            else
            {
                if (nDifEnt > 0.0499999 && nDifEnt < 1.0) nNumDec = 0.98;
            }
            return nEntero + nNumDec;
        }

        private void obtenerControles()
        {
            try
            {
                lstControl.Clear();

                foreach (Control control in this.tableLayoutPanel7.Controls)
                {
                    if(control.Name!= "pbGaleriaPromocion")
                    lstControl.Add(control);
                }

            }
            catch (Exception)
            {
                MessageBox.Show("Error en obtener controles", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cargarTodo()
        {
            try
            {
                obtenerControles();
                obtenerControlesTable();
            }
            catch (Exception)
            {
                MessageBox.Show("Error en cargar todo", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void obtenerControlesTable()
        {
            try
            {
                foreach (Control control in this.tableLayoutPanel5.Controls)
                {
                    lstControl.Add(control);
                }

                foreach (Control control in this.tableLayoutPanel4.Controls)
                {
                    lstControl.Add(control);
                }

                foreach (Control control in this.tableLayoutPanel1.Controls)
                {
                    lstControl.Add(control);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error en obtener controles de tabla", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void accionAtajos(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            try
            {
                if (e.Alt)
                {
                    e.Handled = true;
                    return;
                }

                if (e.KeyCode == Keys.Escape)
                {
                    if (!guardandoVenta)
                    {
                        cerrar();
                    }
                }

                //if (e.Control && e.KeyCode == Keys.O)
                //{
                //    //WFClienteCRM vr = new WFClienteCRM();
                //    //        vr.StartPosition = FormStartPosition.CenterScreen;
                //    //        vr.ShowDialog();
                //    //preguntarEsClienteCRM();

                //    WFAnticipos vr = new WFAnticipos();
                //    vr.StartPosition = FormStartPosition.CenterScreen;
                //    vr.ShowDialog();


                //}

                if (ctlPPV.obtenerCantidadElementosEnListaPagos() == 0)
                {
                    if (e.KeyCode == Keys.F12)
                    {
                        esPagoCredito = false;
                        if (EsquemaTipoVenta.Cotizacion.Equals(movimiento))
                        {
                            guardarCotizacion();
                        }
                        else
                        {
                            if (!ctlCajaPV.cajaEstaBloqueada())
                            {
                                if ((listaVentaSuper.Count + listaVentaMayoreo.Count+listaCombosDetalles.Count) > 0)
                                {
                                    esAnticipo = false;
                                    ctlPPV.establecerAnticipo(esAnticipo);
                                    switchVentaPago();
                                }

                                else
                                {

                                    Cliente cliente = ctlEPV.obtenerClienteActual();
                                    int idCliente = 0;
                                    string nombreCliente = "";
                                    string observaciones = "";

                                    if (cliente != null)
                                    {
                                        idCliente = cliente.idCliente;
                                        nombreCliente = cliente.nombre;
                                        observaciones = cliente.observaciones;
                                        esAnticipo = true;
                                        ctlPPV.establecerAnticipo(esAnticipo);
                                    }

                                    if (idCliente > 0)
                                    {
                                        switchVentaPago();
                                    }
                                    else
                                    {
                                        MessageBox.Show("Si quiere agregar un anticipo primero seleccione un cliente", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    }
                                }

                            }
                            else
                            {
                                MessageBox.Show(Errores.CAJA_BLOQUEADA_MOVIMIENTO.Replace(":movimiento", "una Venta"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }

                if (e.Control && e.KeyCode == Keys.O)
                {
                    //WFClienteCRM vr = new WFClienteCRM();
                    //        vr.StartPosition = FormStartPosition.CenterScreen;
                    //        vr.ShowDialog();
                    //preguntarEsClienteCRM();

                    WFAnticipos vr = new WFAnticipos();
                    vr.StartPosition = FormStartPosition.CenterScreen;
                    vr.ShowDialog();


                }

                if (!pagosActivo)
                {
                    if (e.KeyCode == Keys.F1)
                    {
                        banco();
                    }

                    if (e.KeyCode == Keys.F2)
                    {
                        gastos();
                    }

                    if (e.KeyCode == Keys.F4)
                    {
                        abrirCajon(true);
                        ControladorImprimirVenta.imprimirTicketVacio();
                        retiro();
                        verificarMontosBloqueoCaja();
                    }

                    if (e.KeyCode == Keys.F5)
                    {
                        //if (EsquemaTipoVenta.Cotizacion.Equals(movimiento))
                        //    guardarCotizacion();
                        //else

                        arqueo();
                    }

                    if (e.KeyCode == Keys.F8)
                    {
                        //verificarPrecios();
                        Cliente cl = ctlEPV.obtenerClienteActual();

                        if (cl != null && cl.idCliente != 0)
                        {
                            pagarCredito(cl.idCliente);
                        }
                        else
                        {
                            MessageBox.Show("Debe seleccionar un cliente para registrar un pago del crédito", "Advertencia De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }

                    }

                    if (!ventaBloqueadaPorMonto)
                    {
                        if (e.KeyCode == Keys.F11)
                        {
                            if (permiteSwitch)
                            {
                                if (DGVVenta.Rows.Count > 0)
                                {
                                    MessageBox.Show("No se puede combinar la venta de los almacenes en la misma transacción, eliminé los artículos agregados si requiere cambiar de almacén", "Advertencia De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                                else
                                {
                                    switchSuperMayoreo();
                                }
                            }
                        }

                        if (e.KeyCode == Keys.F10)
                        {
                            if (!ctlCajaPV.cajaEstaBloqueada())
                            {
                                anticiparCantidad();
                            }
                            else
                            {
                                MessageBox.Show(Errores.CAJA_BLOQUEADA_MOVIMIENTO.Replace(":movimiento", "un anticipo de cantidad"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }

                        if (e.KeyCode == Keys.F9)
                        {
                            //MessageBox.Show("Abrir cajon actual");
                            abrirCajon(true);
                            ControladorImprimirVenta.imprimirTicketVacio();
                        }

                        if (e.KeyCode == Keys.F7)
                        {
                            clientes();
                        }

                        if (e.KeyCode == Keys.F6)
                        {
                            if (EsquemaTipoVenta.VentaMayoreo.Equals(movimiento))
                            {
                                cotizaciones();
                            }
                            else
                            {
                                if (EsquemaTipoVenta.VentaSuper.Equals(movimiento))
                                {


                                    if (VariablesGlobales.recargasActivo)
                                    {

                                        if (listaVentaSuper.Count > 0 || listaVentaMayoreo.Count > 0)
                                        {
                                            MessageBox.Show("Solo es posible un Pago por ticket y no se puede combinar con otros articulos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        }
                                        else
                                        {

                                            #region servicios
                                            //int valor = 0;
                                            //using (var form = new WfServiciosDisponibles())
                                            //{
                                            //    var result = form.ShowDialog();

                                            //    if (result == DialogResult.OK || result == DialogResult.Cancel)
                                            //    {
                                            //        valor = form.Resultado;
                                            //        //MessageBox.Show($"El valor recibido es: {valor}");
                                            //        // Aquí haces lo que necesites con "valor"
                                            //    }
                                            //}


                                            //switch (valor)
                                            //{
                                            //    case 0:
                                            //        MessageBox.Show("No se seleccionó ningún servicio");
                                            //        break;
                                            //    case 1:

                                            //        WFRecargasNuevo rec = new WFRecargasNuevo();
                                            //        rec.StartPosition = FormStartPosition.CenterScreen;
                                            //        rec.ShowDialog();
                                            //        break;
                                            //    case 2:
                                            //        WFPagoDeServicios pagoDeServicios = new WFPagoDeServicios();
                                            //        pagoDeServicios.StartPosition = FormStartPosition.CenterScreen;
                                            //        pagoDeServicios.ShowDialog();
                                            //        break;
                                            //    case 3:
                                            //        break;
                                            //}

                                            #endregion


                                            WFRecargasNuevo rec = new WFRecargasNuevo();
                                            rec.StartPosition = FormStartPosition.CenterScreen;
                                            rec.ShowDialog();


                                        }
                                    }
                                    else
                                    {
                                        MessageBox.Show("Las recargas estan DESACTIVADAS, comunicate con programación", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    }


                                    //MessageBox.Show("Por el momento no hay Servicio de Recargas hasta nuevo aviso, no es necesario Reportar a Programación", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);


                                }
                            }
                        }

                        if (e.KeyCode == Keys.F3)
                        {
                            if (!ctlCajaPV.cajaEstaBloqueada())
                            {
                                incremento();
                            }
                            else
                            {
                                MessageBox.Show(Errores.CAJA_BLOQUEADA_MOVIMIENTO.Replace(":movimiento", "un Incremento"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }

                        if (e.Control && e.KeyCode == Keys.P)
                        {
                            verificarPremios();
                        }


                        if (e.Control && e.KeyCode == Keys.M)
                        {
                            //WFClienteCRM vr = new WFClienteCRM();
                            //        vr.StartPosition = FormStartPosition.CenterScreen;
                            //        vr.ShowDialog();
                            preguntarEsClienteCRM();

                            //if (VariablesGlobales.idClienteCRM != 0)
                            //{

                            //    DialogResult dRes = MessageBox.Show("¿Desea Agregar los articulos para sus promociones acumuladas?", "Cancelar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                            //    if (dRes == DialogResult.Yes)
                            //    {
                            //        agregarArticulosPromociones();
                            //    }
                            //}

                        }

                       

                        if (e.KeyCode == Keys.PageUp)
                        {
                            ctlAGPV.seleccionarPrimerElementoGrid();
                        }

                        if (e.KeyCode == Keys.PageDown)
                        {
                            ctlAGPV.seleccionarUltimoElementoGrid();
                        }

                        if (e.Control && e.KeyCode == Keys.A)
                        {
                            ctlAPV.focusSobreCampoClaveArticulo();
                        }

                        if (e.Control && e.KeyCode == Keys.E)
                        {
                            if (!ctlCajaPV.cajaEstaBloqueada())
                            {
                                ctlAGPV.eliminarDelGrid();
                                if (concursoActivo)
                                {
                                    ActualizarLabelConcurso();
                                }

                                if (concursoNestleActivo && !concursoActivo)
                                {
                                    ActualizarLabelConcursoNestle();
                                }
                            }
                        }

                        if (e.Control && e.KeyCode == Keys.R)
                        {
                            if (!ctlCajaPV.cajaEstaBloqueada())
                            {
                                if (!(movimiento.Equals(EsquemaTipoVenta.Cotizacion) || movimiento.Equals(EsquemaTipoVenta.VentaMayoreo)))
                                {
                                    if ((listaVentaSuper.Count + listaVentaMayoreo.Count) > 0)
                                    {
                                        MessageBox.Show(Errores.NO_AGREGAR_ES_RECARGA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    }
                                    else
                                    {
                                        //recarga();
                                    }
                                }
                                else
                                    MessageBox.Show(Errores.NO_RECARGA_COTIZACION, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else
                            {
                                MessageBox.Show(Errores.CAJA_BLOQUEADA_MOVIMIENTO.Replace(":movimiento", "una Recarga"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }

                        if (e.Control && e.KeyCode == Keys.M)
                        {
                            //if (!ctlCajaPV.cajaEstaBloqueada())
                            //{
                            //    if (!(movimiento.Equals(EsquemaTipoVenta.Cotizacion) || movimiento.Equals(EsquemaTipoVenta.VentaMayoreo)))
                            //    {
                            //        if ((listaVentaSuper.Count + listaVentaMayoreo.Count) > 0)
                            //        {
                            //            MessageBox.Show(Errores.NO_AGREGAR_ES_RECARGA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            //        }
                            //        else
                            //        {
                            //            //recarga();
                            //        }
                            //    }
                            //    else
                            //        MessageBox.Show(Errores.NO_RECARGA_COTIZACION, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            //}
                            //else
                            //{
                            //    MessageBox.Show(Errores.CAJA_BLOQUEADA_MOVIMIENTO.Replace(":movimiento", "una Recarga"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            //}

                            //if (ventanaMayoreo && !ctlCajaPV.cajaEstaBloqueada())
                            //{

                            //    Contador co = new Contador(Sesion.usuario.sucursal);
                            //    co.StartPosition = FormStartPosition.CenterScreen;
                            //    co.ShowDialog();

                            //    verificarMontosBloqueoCaja();
                            //}
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en acción de atajos", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void agregarArticulosPromociones()
        {
            if (VariablesGlobales.idClienteCRM != 0)
            {
                List<PromocionTiempo> lista = buscarPromocionesCliente(VariablesGlobales.idClienteCRM);

                if (lista.Count > 0)
                {


                   


                    WFPuntoDeVenta pv = Application.OpenForms.OfType<WFPuntoDeVenta>().SingleOrDefault();


                    foreach (PromocionTiempo p in lista)
                    {

                        pv.addPRomoGrid(p.Clave, Convert.ToDecimal(p.Resta));

                    }


                    //VariablesGlobales.idClienteCRM = 0;

                    //this.Close();

                }

                else
                {
                    VariablesGlobales.idClienteCRM = 0;

                    MessageBox.Show("No se encontraron Promociones Acumuladas para este Cliente.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private List<PromocionTiempo> buscarPromocionesCliente(int idClienteCRM)
        {

            List<PromocionTiempo> listaPC = new List<PromocionTiempo>();
            try
            {
                //string cveSucursal = Sesion.usuario.cveSucursal.Length == 1 ? "0" + Sesion.usuario.cveSucursal : Sesion.usuario.cveSucursal;

                //DateTime fecha = Convert.ToDateTime(fechaTicket);

                Conexion.SqlServer bd = new Conexion.SqlServer();

                try
                {
                    string sql = "select p.clave as promocion,art.clave as clave,art.desc_super as descripcion,mad.usadoOferta as 'cantidad',case when pc.id_unidad_medida=art.id_unidad_compra then p.cantidad*art.relacion_venta else p.cantidad end as necesaria,(case when pc.id_unidad_medida=art.id_unidad_compra then p.cantidad*art.relacion_venta else p.cantidad end)-usadoOferta as 'Resta',umc.descripcion as unidad,Convert(date,vigencia_fin) as vigencia,artrel.clave as regalo, artrel.desc_super as 'descRegalo',pr.cantidad as CantidadPromo, umrel.descripcion as unidadRegalo, case when pr.id_unidad_medida=artrel.id_unidad_compra then pr.cantidad*artrel.relacion_venta else pr.cantidad end as 'cantRegalo', case when (case when pr.id_unidad_medida=artrel.id_unidad_compra then pr.cantidad*artrel.relacion_venta else pr.cantidad end)<3 then round((select (precio_venta*(1+(ieps.tasa/100)))*(1+(iva.tasa/100)) from articulo_precio ap where ap.id_articulo=artrel.id_articulo and no_orden=1 ) ,2) else round((select (precio_venta*(1+(ieps.tasa/100)))*(1+(iva.tasa/100)) from articulo_precio ap where ap.id_articulo=artrel.id_articulo and no_orden=3 ) ,2) end as precio from movimiento_almacen_detalle mad inner join movimiento_almacen ma on mad.id_movimiento_almacen=ma.id_movimiento_almacen inner join articulo art on mad.id_articulo=art.id_articulo inner join promocion_compra pc on art.clave=pc.clave inner join promocion p on pc.id_promocion=p.id_promocion and p.id_promocion_aplicacion=1 AND vigencia_inicio <= CONVERT(date, GETDATE()) AND vigencia_fin >= CONVERT(date, GETDATE()) and ((SELECT ISNULL(SUM(aplicadas), 0) FROM promocion_venta pv WHERE pv.id_promocion = p.id_promocion) < limite_sucursal OR limite_sucursal = 0) inner join promocion_regalo pr on p.id_promocion=pr.id_promocion inner join articulo artrel on pr.id_articulo=artrel.id_articulo inner join unidad_medida umrel on pr.id_unidad_medida=umrel.id_unidad_medida inner join unidad_medida umc on art.id_unidad_venta=umc.id_unidad_medida  inner join impuesto ieps on artrel.id_ieps_venta=ieps.id_impuesto inner join impuesto iva on artrel.id_iva_venta=iva.id_impuesto WHERE  ma.id_movimiento_almacen_tipo=12 and   ma.idClienteCRM=" + idClienteCRM + " and mad.importe>0 and usadoOferta>0  and mad.fecha_devuelto is null and mad.fecha_devuelto is null";

                    bd.Conectar();

                    SqlDataReader dr = bd.consulta_sql(sql);

                    while (dr.Read())
                    {
                        PromocionTiempo pc = new PromocionTiempo();

                        ////ProvedorRecargas obj = new ProvedorRecargas();
                        //pc.IdProvedorRecargas = Convert.ToDecimal(dr["idProvedorRecargas"].ToString());
                        //pc.NombreProveedor = dr["nombreProveedor"].ToString();
                        //pc.Activo = Convert.ToBoolean(dr["activo"].ToString());


                        pc.PromocionCodigo = dr["promocion"].ToString();
                        pc.Clave = dr["clave"].ToString();
                        pc.Descripcion = dr["descripcion"].ToString();
                        pc.Cantidad = (int)Convert.ToDecimal(dr["cantidad"].ToString());
                        pc.CantidadNecesaria = (int)Convert.ToDecimal(dr["necesaria"].ToString());
                        pc.Resta = (int)Convert.ToDecimal(dr["Resta"].ToString());
                        pc.unidad = dr["unidad"].ToString();
                        pc.Vigencia = Convert.ToDateTime(dr["vigencia"].ToString());
                        pc.Regalo = dr["regalo"].ToString();
                        pc.DescripcionRegalo = dr["descRegalo"].ToString();
                        pc.CantidadPromo = (int)Convert.ToDecimal(dr["CantidadPromo"].ToString());
                        pc.UnidadRegalo = dr["unidadRegalo"].ToString();
                        pc.CantidadRegalo = (int)Convert.ToDecimal(dr["cantRegalo"].ToString());
                        pc.Precio = Convert.ToDecimal(dr["precio"].ToString()) * pc.CantidadRegalo;


                        listaPC.Add(pc);

                        //cr = new CodigoRespuesta3(true, 0, dr[1].ToString(), Convert.ToDecimal(dr[0].ToString()));



                    }

                    bd.Cerrar();



                }
                catch (Exception ex)
                {



                }





            }
            catch (Exception ex)
            {


            }
            return listaPC;

        }

        private void pagarCredito(int idCliente)
        {
            totalDeuda = 0;
             totalDeuda = ConsultarCreditoCliente(idCliente);

            if (totalDeuda > 0)
            {
                esPagoCredito = true;
                ctlPPV.establecerCredito(esPagoCredito);
                ctlPPV.establecerMontoCredito(totalDeuda);
                ctlPPV.establecerAnticipo(false);
                //totalDeuda = 0;
                switchVentaPago();
            }
            else
            {
                MessageBox.Show("Este cliente no tiene un saldo a Pagar", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }


        private void limpiarGridPrecios()
        {
            try
            {
                ctlCPPV.vaciarGrid();
            }
            catch (Exception)
            {
                MessageBox.Show("Error en limpiar grid de precios", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void eliminarArticuloPorEdicion(int idArticulo)
        {
            try
            {
                ctlAGPV.eliminarArticuloDeLista(idArticulo);
            }
            catch (Exception)
            {
                MessageBox.Show("Error en eliminar artículo por edición", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cerrar()
        {
            try
            {
                if (listaVentaMayoreo.Count != 0 || listaVentaSuper.Count != 0 || listaEliminados.Count != 0)
                {
                    DialogResult dRes = MessageBox.Show("¿Desea Cancelar Venta?", "Cancelar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (dRes == DialogResult.Yes)
                    {
                        pedirAutorizacionesParaCerrar();
                    }
                }
                else
                {
                    this.Close();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error en cerrar", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pedirAutorizacionesParaCerrar()
        {
            try
            {
                ventaCanceladaPorUSuario = true;

                if (EsquemaTipoVenta.VentaSuper.Equals(movimiento))
                {
                    control = new ControlAutorizacionesIU(EsquemaModulos.pvSuper, EsquemaPermisos.cancelarVenta, "Cancelar Venta");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(accionCancelarVenta);
                    control.verificaAutorizacion();
                }
                else if (EsquemaTipoVenta.VentaMayoreo.Equals(movimiento))
                {
                    control = new ControlAutorizacionesIU(EsquemaModulos.pvMayoreo, EsquemaPermisos.cancelarVenta, "Cancelar Venta");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(accionCancelarVenta);
                    control.verificaAutorizacion();
                }
                else if (EsquemaTipoVenta.Cotizacion.Equals(movimiento))
                {
                    control = new ControlAutorizacionesIU(EsquemaModulos.pvCotizacion, EsquemaPermisos.cancelarVenta, "Cancelar Venta");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(accionCancelarVenta);
                    control.verificaAutorizacion();
                }

                tbCodigoArticulo.Select();
            }
            catch (Exception)
            {
                MessageBox.Show("Error en pedir autorizaciones para cerrar", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string listaEliminadosAString()
        {
            string eliminados = "";

            try
            {
                foreach (ArticuloPuntoVenta a in listaEliminados)
                {
                    eliminados += "\n" + a.nombreArticulo;
                }

                return eliminados;
            }
            catch (Exception)
            {
                MessageBox.Show("Error en lista de eliminados", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return eliminados;
            }
        }

        private void accionCancelarVenta(bool autorizado)
        {
            try
            {
                if (autorizado)
                {
                    decimal importe = 0;
                    List<Core.Modelos.MovimientoCaja> lstMovsCaja = ctlPPV.obtenerListaMovimientosCaja();
                    String folioPrimerMC = "";

                    foreach (Core.Modelos.MovimientoCaja mC in lstMovsCaja)
                    {
                        if (mC.esTarjeta)
                        {
                            importe += mC.importeTotal;

                            if (folioPrimerMC == "")
                            {
                                folioPrimerMC = mC.referencia;
                            }
                        }

                        if (mC.idValeDevolucion > 0)
                        {
                            Result<bool> resVD = iValeDev.actualizarAplicar(mC.referencia, false);

                            if (!resVD.isSuccess())
                            {
                                Result<bool> resVDT = iValeDevTrans.actualizarAplicar(mC.referencia, false);

                                if (!resVD.isSuccess())
                                {
                                    MessageBox.Show(Errores.ACTUALIZAR_VALE_DEV, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                        if(mC.nombreFormaPago == "PUNTOS")
                        {
                            try
                            {
                                Ejecuta("UPDATE clientesCRM SET saldo = '"+mC.importeTotal+"' WHERE idClienteCRM = "+VariablesGlobales.idClienteCRM+"");
                            }
                            catch(Exception ex)
                            {
                                MessageBox.Show(ex.Message);
                            }
                        }
                    }

                    if (importe > 0)
                    {
                        List<ListaIDs> lstIDsTransacciones = ctlPPV.obtenerIDsTransacciones();
                        imprimirValeDevolucionTransaccion(importe, lstIDsTransacciones, ventaCanceladaPorUSuario);

                        /*ValeDevolucionTransaccion valeDevtrans = new ValeDevolucionTransaccion(Sesion.usuario.idSucursal, Sesion.usuario.idCaja, importe, Sesion.usuario.idUsuario);
                        if (lstIDsTransacciones.Count > 0)
                        {
                            Result<ValeDevolucionTransaccion> resVDT = iValeDevTrans.guardar(valeDevtrans, lstIDsTransacciones);
                            if (resVDT.isSuccess())
                            {
                                FormatoMovimientoAlmacen fa = new FormatoMovimientoAlmacen(EsquemaMovimientosAlmacen.DevolucionCliente);
                                fa.total = importe;
                                fa.referencia = resVDT.getResult().folio;
                                fa.tituloVale = "VALE DE DEVOLUCIÓN POR TRANSFERENCIA";
                                ControlImpresion control = new ControlImpresion(EsquemaImpresion.valeDevolucionTransaccion, fa, iGenerador, iBitacora);
                                control.imprimir();
                            }
                        }*/
                    }

                    listaEliminados.AddRange(listaVentaMayoreo);
                    listaEliminados.AddRange(listaVentaSuper);
                    listaEliminados.AddRange(listaPromociones);
                    listaEliminados.AddRange(listaCombosDetalles);

                    listaArticulosPromoTiempo = new List<ArticulosPromoTiempo>();

                    foreach (ArticuloPuntoVenta a in listaEliminados)
                    {
                        if (a.claveLineaNegocio == "T")
                        {
                            infoRecarga = null;
                        }
                    }

                    if (ctlAPV.eliminarArticulosExistencia(listaEliminados))
                    {
                        this.terminarMonitoreo();
                        limpiarVenta();
                        
                    }
                    else
                    {
                        MessageBox.Show(Errores.NO_SE_REGISTRO_ARTICULOS_ELIMINADOS, "", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error en acción de cancelar venta", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void accionCancelarArticuloCotizacion()
        {
            try
            {

                    if (ctlAPV.eliminarArticulosExistencia(listaEliminados))
                    {
                        this.terminarMonitoreo();
                        limpiarVenta();
                    }
                    else
                    {
                        MessageBox.Show(Errores.NO_SE_REGISTRO_ARTICULOS_ELIMINADOS, "", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    }
                
            }
            catch (Exception)
            {
                MessageBox.Show("Error en acción de cancelar venta", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void imprimirValeDevolucionTransaccion(decimal importe, List<ListaIDs> lstIDsTransacciones, bool canceladaPorUsuario)
        {
            try
            {
                ValeDevolucionTransaccion valeDevtrans = new ValeDevolucionTransaccion(Sesion.usuario.idSucursal, Sesion.usuario.idCaja, importe, Sesion.usuario.idUsuario);

                if (lstIDsTransacciones.Count > 0)
                {
                    Result<ValeDevolucionTransaccion> resVDT = iValeDevTrans.guardar(valeDevtrans, lstIDsTransacciones, canceladaPorUsuario);

                    if (resVDT.isSuccess())
                    {
                        FormatoMovimientoAlmacen fa = new FormatoMovimientoAlmacen(EsquemaMovimientosAlmacen.DevolucionCliente);
                        fa.total = importe;
                        fa.referencia = resVDT.getResult().folio;
                        fa.tituloVale = "VALE DE DEVOLUCIÓN POR TRANSFERENCIA";
                        ControlImpresion control = new ControlImpresion(EsquemaImpresion.valeDevolucionTransaccion, fa, iGenerador, iBitacora);
                        control.imprimir();
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error en imprimir vale de devolución de transacción", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        public void imprimirValeAnticipo(int idAnticipo)
        {
            try
            {
                //ValeDevolucionTransaccion valeDevtrans = new ValeDevolucionTransaccion(Sesion.usuario.idSucursal, Sesion.usuario.idCaja, importe, Sesion.usuario.idUsuario);

                //if (lstIDsTransacciones.Count > 0)
                //{
                //    Result<ValeDevolucionTransaccion> resVDT = iValeDevTrans.guardar(valeDevtrans, lstIDsTransacciones, canceladaPorUsuario);

                //    if (resVDT.isSuccess())
                //    {

                Anticipo anti = new Anticipo();
                ITransaccionBanco iTrans = new DAOTransaccionBanco();

                Result<Anticipo> respT = iTrans.consultarAnticipo(idAnticipo);


                if (respT.isSuccess())
                {
                    anti=respT.getResult();
                    bool guardoGMC = true;
                    using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
                    {
                        sqlConn.Open();
                        SqlTransaction sqlTrans = sqlConn.BeginTransaction();
                        try
                        {
                            Core.Modelos.MovimientoCaja movCaja = null;
                            Result<Tuple<int, string>> resGMC = null;
                            Tuple<int, string> tupla = null;
                            
                            //Retiro por cierre
                           
                                movCaja = new Core.Modelos.MovimientoCaja(Sesion.usuario.idSucursal, Sesion.usuario.idCaja, 1, 3, 4, anti.monto, false, "", Sesion.usuario.idUsuario, Sesion.usuario.idUsuario, "INCREMENTO POR ANTICIPO");
                            if (movCaja != null)
                                resGMC = iGMC.guardar(movCaja, null, new DAOCaja(), sqlConn, sqlTrans);
                            if (resGMC != null)
                            {
                                if (resGMC.isSuccess())
                                {
                                    tupla = resGMC.getResult();
                                    sqlTrans.Commit();
                                }
                                else
                                {
                                    guardoGMC = false;
                                    sqlTrans.Rollback();
                                }
                            }

                        }

                        catch (Exception e)
                        {

                        }
                    }


                    if (guardoGMC)
                    {



                        GenerarCodigoBarrasAnticipo(respT.getResult().Folio);


                        FormatoMovimientoAlmacen fa = new FormatoMovimientoAlmacen(EsquemaMovimientosAlmacen.TransferenciaAutomaticaEnSuper);
                        fa.total = importe;
                        fa.referencia = "AA";
                        fa.tituloVale = "Anticipo";
                        ControlImpresion control = new ControlImpresion(EsquemaImpresion.Anticipo, fa, iGenerador, iBitacora, anti);
                        control.imprimir();
                        //}

                    }
                    else
                    {

                        MessageBox.Show("Error al realizar el movimiento de caja", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }



                }
                
            }
            catch (Exception)
            {
                MessageBox.Show("Error en imprimir vale de devolución de transacción", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
               
            }
            limpiarVenta();
        }

        private void limpiarArticulosEliminados(bool autorizado)
        {
            try
            {
                hacerCambio = autorizado;

                if (autorizado)
                {
                    if (ctlAPV.eliminarArticulosExistencia(listaEliminados))
                    {
                        listaEliminados.Clear();
                    }
                    else
                    {
                        MessageBox.Show(Errores.NO_SE_REGISTRO_ARTICULOS_ELIMINADOS, "", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error en limpiar artículos eliminados", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void actualizarGridEliminados()
        {
            try
            {
                ctlAPV.limpiarArticulo();
                ctlAPV.modoNuevoArticulo();
                ctlAPV.limpiarCampos();
                actualizarGrid();
                ctlAPV.establecerEsRecarga(ctlAPV.valorEsRecarga());
                ctlAPV.establecerEsServicio(ctlAPV.valorEsServicio());

                bool bHayArticulosRecarga= ctlAPV.hayArticulosRecarga();

                if (!bHayArticulosRecarga)
                {
                    infoRecarga = null;
                    ctlAPV.establecerEsRecarga(false);
                }

                if ((listaVentaSuper.Count + listaVentaMayoreo.Count) == 0)
                {
                    this.terminarMonitoreo();
                }
                if (concursoActivo)
                {
                    ActualizarLabelConcurso();
                }

                if (concursoNestleActivo && !concursoActivo)
                {
                    ActualizarLabelConcursoNestle();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error en actualizar grid eliminados", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void actualizarGrid()
        {
            try
            {
                listaPrecioOferta = new List<int>();
                decimal total = 0;
                List<int> lista = new List<int>();

                if (movimiento.Equals(EsquemaTipoVenta.VentaSuper))
                {
                    ctlAGPV.actualizarPreciosLista(listaVentaSuper, false);
                    //ctlAGPV.actualizarPreciosListaCombo(listaCombos, false);

                    lista = ctlAGPV.obtenerOfertasEspeciales(listaVentaSuper, false);
                }
                else
                {
                    ctlAGPV.actualizarPreciosLista(listaVentaMayoreo, true);
                    lista = ctlAGPV.obtenerOfertasEspeciales(listaVentaMayoreo, true);
                }

                ctlAGPV.actualizarPreciosListaCombo(listaCombos,listaCombosDetalles, true);

                listaPrecioOferta = lista;

                total += ctlAPV.obtenerImporteTotalSuper();
                total += ctlAPV.obtenerImporteTotalMayoreo();
                total += ctlAPV.obtenerImporteTotalCombo();
                total = Herramientas.formatoDecimal(total);

                if (VariablesGlobales.cotizaSinCliente && VariablesGlobales.total > 0)
                {
                    lblOportunidades.Visible = true;

                    decimal resta = 0;

                    //resta = total - (VariablesGlobales.total+VariablesGlobales.totalSinDescuento);

                    resta = VariablesGlobales.totalAhorradoMensaje;
                    //if (resta < 0)
                    //    resta=resta * -1;

                    lblOportunidades.Text = "Si te registras ahorras: $"+resta  ;
                }
                else
                {
                    lblOportunidades.Text = "";
                    lblOportunidades.Visible= false;
                }


                if (facturaConEfectivo && total > 2000)
                {
                    UltimoArticuloAgregado articuloAgregado = ctlAPV.obtenerUltimoArticuloAgregado();
                    ArticuloPuntoVenta aPV = articuloAgregado.articulo;
                    decimal cantidadOriginal = articuloAgregado.cantidadOriginal;
                    bool esEdicion = articuloAgregado.esEdicion;
                    decimal cant = aPV.cantidad * -1;

                    if (esEdicion)
                    {
                        cant = cant + cantidadOriginal;
                    }

                    if (!movimiento.Equals(EsquemaTipoVenta.VentaSuper))
                    {
                        cant *= aPV.relacionVenta;
                    }

                    iAE.consultarExistenciaAlmacenPV(aPV.idArticulo, aPV.idAlmacen, Sesion.usuario.idSucursal, aPV.idCotizacion, cant, Sesion.usuario.idCaja, Sesion.usuario.idUsuario, (int)movimiento);

                    if (movimiento.Equals(EsquemaTipoVenta.VentaSuper))
                    {
                        if (cantidadOriginal == 0)
                        {
                            listaVentaSuper.Remove(listaVentaSuper[0]);
                        }
                        else
                        {
                            listaVentaSuper.Find(x => x.idArticulo == aPV.idArticulo).cantidad = cantidadOriginal;
                        }
                    }
                    else
                    {
                        if (cantidadOriginal == 0)
                        {
                            listaVentaMayoreo.Remove(listaVentaMayoreo[0]);
                        }
                        else
                        {
                            listaVentaMayoreo.Find(x => x.idArticulo == aPV.idArticulo).cantidad = cantidadOriginal;
                        }

                    }

                    if (movimiento.Equals(EsquemaTipoVenta.VentaSuper))
                    {
                        ctlAGPV.actualizarPreciosLista(listaVentaSuper, false);
                    }
                    else
                    {
                        ctlAGPV.actualizarPreciosLista(listaVentaMayoreo, true);
                    }

                    listaCombos = ctlAPV.listaVentaCombos;

                    total = 0;
                    total += ctlAPV.obtenerImporteTotalSuper();
                    total += ctlAPV.obtenerImporteTotalMayoreo();
                    total = Herramientas.formatoDecimal(total);
                    MessageBox.Show(Errores.MONTO_EXCEDE_FACTURACION_EFECIVO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                
                listaPromocionesAplicadas = ctlPromociones.llenarListaArticulosPromocion(listaVentaSuper, listaVentaMayoreo, ctlCot.obtenerIdCotizacion());
                ctlAGPV.actualizarGrid();

                if ((listaVentaSuper.Count + listaVentaMayoreo.Count) == 0)
                {
                    ctlT.limpiarTotales();
                    ctlCPPV.limpiarImportes();
                    limpiarGridPrecios();
                }

                if (listaVentaSuper.Count == 1 || listaVentaMayoreo.Count == 1)
                {
                    fechaInicioCobro = DateTime.Now;
                }
                if (concursoActivo)
                {
                    ActualizarLabelConcurso();
                }

            }
            catch (Exception)
            {
                MessageBox.Show("Error en actualizar grid", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


            //if (listaVentaSuper.Count == 1 || listaVentaMayoreo.Count==1)
            //{
            //    fechaInicioCobro = DateTime.Now;
            //}
        }

        private void editarArticulo(ArticuloPuntoVenta art)
        {
            try
            {
                ctlAPV.establecerEdicion(art);
            }
            catch (Exception)
            {
                MessageBox.Show("Error en editar artículo", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cambiarPrecios(int idArticulo, decimal precioUnitario, bool esPromocion)
        {
            try
            {
                if (idArticulo != 0)
                {
                    articuloBuscado(idArticulo, esPromocion);
                    cargarPreciosVentaSugerido(idArticulo, precioUnitario, esPromocion);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error en cambiar precios", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void articuloBuscadoSinAgregar(Core.Modelos.Articulo a, bool mostrarPrecioSugerido, bool esEdicion)
            {
            try
            {
                articuloBuscado(a.idArticulo, false);

                if (mostrarPrecioSugerido)
                {
                    int idUnidad = cmbUnidad.SelectedIndex;
                    decimal cantidad = 1;
                    Decimal.TryParse(tbCant.Text, out cantidad);

                    if (esEdicion)
                    {
                        cantidad = 0;
                    }

                    decimal precio = ctlP.obtenerPrecioArticuloNuevo(a.idArticulo, cantidad, idUnidad, ctlAGPV.obtenerListaArticulosAgrupadorCantidad(),false);

                    if (precio != -1)
                    {
                        decimal ivaCalculado = (precio * a.tasaIVAVenta) / 100;
                        decimal iepsCalculado = (precio * a.tasaIEPSVenta) / 100;
                        precio = ivaCalculado + iepsCalculado + precio;

                        if (!movimiento.Equals(EsquemaTipoVenta.VentaSuper))
                        {
                            precio = precio * a.relacionVenta;
                        }

                        //List<int> lista = ctlP.obtenerListaArticulosGananana();

                        //lista.Remove(a.idArticulo);


                        cargarPreciosVentaSugerido(a.idArticulo, precio, false);
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error en artículo buscado sin agregar", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Función que se ejecuta al cambiarse un usuario, ligada a un evento del controlador de encabezado
        /// </summary>
        private void clienteCambiado()
        { }

        private void banco()
        {
            try
            {
                WFTiraBanco tiraBanco = new WFTiraBanco(iCR, iGMC, iTB, iSuc, iU);
                tiraBanco.StartPosition = FormStartPosition.CenterScreen;
                tiraBanco.ShowDialog();
                //MessageBox.Show("Banco", "Controlador", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
            catch (Exception)
            {
                MessageBox.Show("Error en banco", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //------------------------Incremento--------------------
        private void incremento()
        {
            try
            {
                //if (Sesion.usuario.idPerfil == 1)
                //{
                    WFAjusteCaja ajuste = new WFAjusteCaja(iCR, iD, iGF, iGMC, iSuc, EsquemaMovimientoCajaTipo.Incremento, iU, iVC);
                    ajuste.StartPosition = FormStartPosition.CenterScreen;
                    ajuste.folioGuardado += new WFAjusteCaja.delegadoAjuste(mostrarAjusteCaja);
                    ajuste.ShowDialog();
                //}
                //else
                //{
                //    MessageBox.Show("Por el momento no puedes hacer incrementos, comunicate con el área de contabilidad", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //}

            }
            catch (Exception)
            {
                MessageBox.Show("Error en incremento", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mostrarAjusteCaja(string ajuste)
        {
            try
            {
                MessageBox.Show("Ajuste: " + ajuste);
                abrirCajon(false);
            }
            catch (Exception)
            {
                MessageBox.Show("Error en mostrar ajuste", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mostrarAjuste(string ajuste)
        {
            try
            {
                MessageBox.Show("Ajuste: " + ajuste);
                abrirCajon(true);
            }
            catch (Exception)
            {
                MessageBox.Show("Error en mostrar ajuste", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //---------------------- FIN Incremento--------------------
        //------------------------Retiro--------------------
        private void retiro()
        {
            try
            {
                WFAjusteCaja ajuste = new WFAjusteCaja(iCR, iD, iGF, iGMC, iSuc, EsquemaMovimientoCajaTipo.Retiro, iU, iVC);
                ajuste.StartPosition = FormStartPosition.CenterScreen;
                ajuste.folioGuardado += new WFAjusteCaja.delegadoAjuste(mostrarAjusteCaja);
                ajuste.ShowDialog();
            }
            catch (Exception)
            {
                MessageBox.Show("Error en retiro", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //---------------------- FIN Retiro--------------------
        //---------------------- Arqueo --------------------
        private void arqueo()
        {
            try
            {
                WFArqueoCaja arqueo = new WFArqueoCaja(iCR, Sesion.usuario.idCaja, iD, iGMC, iSuc);
                arqueo.StartPosition = FormStartPosition.CenterScreen;
                arqueo.ShowDialog();
            }
            catch (Exception)
            {
                MessageBox.Show("Error en arqueo", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //---------------------- FIN Arqueo --------------------
        //---------------------- GurdarCotizacion --------------------
        /// <summary>
        /// Guardar cotización con su detalle y apartar la existencia.
        /// </summary>
        private void guardarCotizacion()
        {
            try
            {
                if (ctlEPV.obtenerIdVendedor() != 0)
                {
                    if (ctlAGPV.numeroArticulos() > 0)
                    {
                        Cliente cliente = ctlEPV.obtenerClienteActual();
                        int idCliente = 0;
                        string nombreCliente = "";
                        string observaciones = "";

                        if (cliente != null)
                        {
                            idCliente = cliente.idCliente;
                            nombreCliente = cliente.nombre;
                            observaciones = cliente.observaciones;
                        }

                        Cotizacion cot = new Cotizacion(Sesion.usuario.idSucursal, Sesion.usuario.idCaja, idCliente, nombreCliente, observaciones, totales.subtotal, totales.descuento, totales.total, Sesion.usuario.idUsuario);

                        List<ArticuloPuntoVenta> lstArticulos = RNPromocionesPuntoDeVenta.juntarListas(listaVentaSuper, listaVentaMayoreo);

                        //lstArticulos = RNPromocionesPuntoDeVenta.juntarListaArticulosConPromociones(lstArticulos, listaPromociones);
                        List<CotizacionDetalle> lstCotD = new List<CotizacionDetalle>();

                        foreach (ArticuloPuntoVenta artPV in lstArticulos)
                        {
                            CotizacionDetalle cotD = new CotizacionDetalle(artPV.idArticulo, artPV.cantidad, artPV.idUnidad, artPV.idAlmacen, false);
                            lstCotD.Add(cotD);
                        }

                        foreach (ArticuloPuntoVenta artPV in listaPromociones)
                        {
                            CotizacionDetalle cotD = new CotizacionDetalle(artPV.idArticulo, artPV.cantidad, artPV.idUnidad, artPV.idAlmacen, true);
                            lstCotD.Add(cotD);
                        }

                        if (EsquemaTipoVenta.Cotizacion.Equals(movimiento))
                        {
                            accionCancelarArticuloCotizacion();
                        }

                        WFGuardarCotizacion wfGuardarCot = new WFGuardarCotizacion(iCot, cot, lstCotD);
                        wfGuardarCot.guardarCotizacion += wfGuardarCot_guardarCotizacion;
                        wfGuardarCot.StartPosition = FormStartPosition.CenterScreen;
                        wfGuardarCot.ShowDialog();
                    }
                }
                else
                {
                    MessageBox.Show(Errores.NO_VENDEDOR_ELEGIDO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error guardar cotización", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Evento delegado que recibe si se guardo la cotización.
        /// Si la cotización se guardo bien, se limpia la cotización.
        /// </summary>
        /// <param name="mensaje"></param>
        void wfGuardarCot_guardarCotizacion(string mensaje)
        {
            try
            {
                if (!mensaje.Equals(Errores.SIN_GUARDAR))
                {
                    this.terminarMonitoreo();
                    limpiarVenta();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error WFG guardar cotización", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //---------------------- FIN GurdarCotizacion --------------------
        //-----------------------------Cotizaciones--------------------------------------
        private void cotizaciones()
        {
            try
            {
                List<ArticuloPuntoVenta> lstCot = ctlCot.abrirBusquedaCotizacion();

                if (lstCot.Count > 0)
                {
                    ctlAPV.agregarArticulosCotizacion(lstCot);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error en cotización", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //------------------------------FIN Cotizaciones----------------------------------
        //------------------------------Inicio Cliente------------------------------------
        private void clientes()
        {
            try
            {
                WFCliente cliente = new WFCliente(iCliente, iDatosFacturacion, iCEstaticos, iFPPV);
                cliente.StartPosition = FormStartPosition.CenterScreen;
                cliente.clienteGuardado += clienteGuardado;
                cliente.ShowDialog();
            }
            catch (Exception)
            {
                MessageBox.Show("Error en clientes", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void clienteGuardado(string idFactCliente)
        {
            try
            {
                ctlEPV.consultarPorID(idFactCliente);
            }
            catch (Exception)
            {
                MessageBox.Show("Error en cliente guardado", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //--------------------------------Fin Cliente------------------------------------
        private void verificarPrecios()
        {
            try
            {
                ctlVP.cargarForm();
            }
            catch (Exception)
            {
                MessageBox.Show("Error en verificar precios", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void verificarPremios()
        {
            try
            {
                ctlVPr.cargarForm();
            }
            catch (Exception)
            {
                MessageBox.Show("Error en verificar precios", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void abrirCajon(bool pedirAutorizacion)
        {
            try
            {
                ctlCajon.abrirCajon(pedirAutorizacion);
            }
            catch (Exception)
            {
                MessageBox.Show("Error en abrir cajón", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void abrirCajonSinVenta(bool pedirAutorizacion)
        {
            try
            {
                ctlCajon.abrirCajon(pedirAutorizacion);
            }
            catch (Exception)
            {
                MessageBox.Show("Error en abrir cajón", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //---------------Totales-------------------------
        private void gridActualizado(bool vieneDeProrrateo)
        {
            try
            {
                limpiarGridPrecios();
                ctlT.actualizarTotales();


                //if (concursoActivo)
                //{

                   
                //}



                if (concursoActivo)
                
                {
                    ActualizarLabelConcurso();
                }
                
                //else
                //{
                    ctlPPV.actualizarMontos(ctlT.obtenerTotalAPagar(), vieneDeProrrateo);
                //}

                if ((listaVentaSuper.Count + listaVentaMayoreo.Count) == 0)
                {
                    ctlAPV.establecerEsRecarga(false);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en grid actualizado", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarLabelConcurso()
        {
            totalConcurso = ctlT.obtenerTotalConcurso();
            int totalIntentos = CalcularNumeroOportunidades(totalConcurso);


            if (ClienteConcurso != null)
            {
                if (ClienteConcurso.id != 0 && ClienteConcurso.nombre != "")
                {



                    if (totalIntentos == 0)
                    {
                        lblOportunidades.Text = "Hola " + ClienteConcurso.nombre + " Tienes un saldo de: " + totalConcurso + "  que se sumaran a tu saldo registrado de $" + ClienteConcurso.saldo;
                    }
                    else
                    {
                        lblOportunidades.Text = "Hola " + ClienteConcurso.nombre + " Tienes " + totalIntentos + " Oportunidades";
                    }
                }

                else
                {
                    if (totalIntentos == 0)
                    {
                        lblOportunidades.Text = "Tienes un saldo de " + totalConcurso + " En este ticket";
                    }
                    else
                    {
                        lblOportunidades.Text = "Tienes: " + totalIntentos + " Oportunidades";
                    }
                }
            }
            else
            {
                if (totalIntentos == 0)
                {
                    lblOportunidades.Text = "Tienes un saldo de " + totalConcurso + " En este ticket";
                }
                else
                {
                    lblOportunidades.Text = "Tienes: " + totalIntentos + " Oportunidades";
                }


            }


            lblOportunidades.Visible = true;
            lblOportunidades.Refresh();
        }

        private void ActualizarLabelConcursoNestle()
        {
            totalConcurso = ctlT.obtenerTotalConcursoNestle();
            int totalIntentos = CalcularNumeroOportunidadesNestle(totalConcurso);


            if (ClienteConcurso != null)
            {
                if (ClienteConcurso.id != 0 && ClienteConcurso.nombre != "")
                {



                    if (totalIntentos == 0)
                    {
                        lblOportunidades.Text = "Hola " + ClienteConcurso.nombre + " Tienes un saldo de: " + totalConcurso + "  que se sumaran a tu saldo registrado de $" + ClienteConcurso.saldo;
                    }
                    else
                    {
                        lblOportunidades.Text = "Hola " + ClienteConcurso.nombre + " Tienes " + totalIntentos + " Oportunidades";
                    }
                }

                else
                {
                    if (totalIntentos == 0)
                    {
                        lblOportunidades.Text = "Tienes un saldo de " + totalConcurso + " En este ticket";
                    }
                    else
                    {
                        lblOportunidades.Text = "Tienes: " + totalIntentos + " Oportunidades";
                    }
                }
            }
            else
            {
                if (totalIntentos == 0)
                {
                    lblOportunidades.Text = "Tienes un saldo de " + totalConcurso + " En este ticket";
                }
                else
                {
                    lblOportunidades.Text = "Tienes: " + totalIntentos + " Oportunidades";
                }


            }



            lblOportunidades.Refresh();
        }





        //----------------------Gasto----------------------------
        private void gastos()
        {
            try
            {
                WFGasto Wgasto = new WFGasto(iCR, iGMC, iMCC, new DAOSucursal());
                Wgasto.StartPosition = FormStartPosition.CenterScreen;
                Wgasto.folioGuardado += new WFGasto.delegadoGasto(mostrarAjuste);
                Wgasto.ShowDialog();
            }
            catch (Exception)
            {
                MessageBox.Show("Error en gastos", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //---------------------FIN Gasto-------------------------
        //------------------- Anticipar Cantidad-----------------------------------
        private void anticiparCantidad()
        {
            try
            {
                WFAnticiparCantidad antCantidad = new WFAnticiparCantidad();
                antCantidad.StartPosition = FormStartPosition.CenterScreen;
                antCantidad.cantidadAnticipada += cantidadAnticipada;
                antCantidad.ShowDialog();
            }
            catch (Exception)
            {
                MessageBox.Show("Error en anticipar cantidad", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void cantidadAnticipada(decimal cant)
        {
            try
            {
                ctlAPV.establecerCantidadAnticipada(cant);
            }
            catch (Exception)
            {
                MessageBox.Show("Error en cantidad anticipada", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //-------------------  Fin Anticipar Cantidad-----------------------------------
        private void switchSuperMayoreo()
        {
            try
            {
                cargarTodo();
                ctlVista.limpiarVista(movimiento, lstControl, pagoVenta, Sesion.usuario.idTipoCaja);
                cargarTodo();

                if (EsquemaTipoVenta.VentaSuper.Equals(movimiento))
                {
                    movimiento = EsquemaTipoVenta.VentaMayoreo;
                    ctlEPV.establecerMovimiento(movimiento);
                    ctlAPV.establecerMovimiento(movimiento);
                    ctlAGPV.establecerMovimiento(movimiento);
                    ctlPPV.establecerTipoVenta(movimiento);
                    ctlVista.construirVista(EsquemaTipoVenta.VentaMayoreo, lstControl, pagoVenta, 1, Sesion.usuario.idTipoCaja);
                }
                else if (EsquemaTipoVenta.VentaMayoreo.Equals(movimiento))
                {
                    movimiento = EsquemaTipoVenta.VentaSuper;
                    ctlEPV.establecerMovimiento(movimiento);
                    ctlAPV.establecerMovimiento(movimiento);
                    ctlAGPV.establecerMovimiento(movimiento);
                    ctlPPV.establecerTipoVenta(movimiento);
                    ctlVista.construirVista(EsquemaTipoVenta.VentaSuper, lstControl, pagoVenta, 1, Sesion.usuario.idTipoCaja);
                }

                ctlEPV.cargarAlmacen();
                ctlAGPV.actualizarGrid();
                ctlAPV.establecerUnidad();
                ctlAPV.establecerEsRecarga(ctlAPV.valorEsRecarga());

                ctlAPV.establecerEsRecarga(ctlAPV.valorEsServicio());
            }
            catch (Exception)
            {
                MessageBox.Show("Error en cambio de Super/Mayoreo", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //------------------- Venta/Pago-----------------------------------
        private void switchVentaPago()
        
        {

            bool entrar = true;

            if (VariablesGlobales.idClienteCRM == 0 && VariablesGlobales.sinCliente)
            {
                DialogResult preg = MessageBox.Show("Se esta por cobrar articulos con un precio mayor por no identificar al cliente, desea continuar?", "Eliminar artículos", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (preg == DialogResult.Yes)
                {
                    entrar = true;
                }
                else
                {
                    entrar = false;
                }

            }

                if (entrar)
                {


                    try
                    {
                        if (pagoVenta)
                        {
                            if (listaEliminados.Count > 0)
                            {
                                DialogResult eliminadosRes = MessageBox.Show("Se requiere autorización para eliminar los siguientes artículos: " + listaEliminadosAString(), "Eliminar artículos", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                                if (eliminadosRes == DialogResult.Yes)
                                {
                                    if (EsquemaTipoVenta.VentaSuper.Equals(movimiento))
                                    {
                                        control = new ControlAutorizacionesIU(EsquemaModulos.pvSuper, EsquemaPermisos.cancelarVenta, "Cancelar Venta");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                                        control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(limpiarArticulosEliminados);
                                        control.verificaAutorizacion();
                                    }
                                    else if (EsquemaTipoVenta.VentaMayoreo.Equals(movimiento))
                                    {
                                        control = new ControlAutorizacionesIU(EsquemaModulos.pvMayoreo, EsquemaPermisos.cancelarVenta, "Cancelar Venta");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                                        control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(limpiarArticulosEliminados);
                                        control.verificaAutorizacion();
                                    }
                                    else if (EsquemaTipoVenta.Cotizacion.Equals(movimiento))
                                    {
                                        control = new ControlAutorizacionesIU(EsquemaModulos.pvCotizacion, EsquemaPermisos.cancelarVenta, "Cancelar Venta");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                                        control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(limpiarArticulosEliminados);
                                        control.verificaAutorizacion();
                                    }

                                    if (hacerCambio)
                                    {
                                        pagosActivo = true;
                                        cargarTodo();
                                        ctlVista.limpiarVista(movimiento, lstControl, pagoVenta, Sesion.usuario.idTipoCaja);
                                        if (pagoVenta) pagoVenta = false;
                                        else pagoVenta = true;
                                        cargarTodo();
                                        ctlVista.construirVista(movimiento, lstControl, pagoVenta, 0, Sesion.usuario.idTipoCaja);
                                        ctlAPV.ventaBloqueada(true);
                                        ctlPPV.calcuarImporte();
                                        ctlAPV.limpiarArticulo();
                                        ctlAPV.limpiarCampos();
                                        ctlAGPV.establecerBloqueraGrid(true);
                                    }
                                }
                            }
                            else
                            {
                                pagosActivo = true;
                                cargarTodo();
                                ctlVista.limpiarVista(movimiento, lstControl, pagoVenta, Sesion.usuario.idTipoCaja);
                                if (pagoVenta) pagoVenta = false;
                                else pagoVenta = true;
                                cargarTodo();
                                ctlVista.construirVista(movimiento, lstControl, pagoVenta, 0, Sesion.usuario.idTipoCaja);
                                this.tbCodigoArticulo.Select();
                                ctlAPV.ventaBloqueada(true);
                                ctlPPV.calcuarImporte();
                                ctlAPV.limpiarArticulo();
                                ctlAPV.limpiarCampos();
                                ctlAGPV.establecerBloqueraGrid(true);


                                if (concursoActivo)
                                {
                               // aniversario
                                    int totalIntentos = CalcularNumeroOportunidades(totalConcurso);

                                    decimal faltante = (totalIntentos * 500) - totalConcurso;
                                    faltante = 500 - (faltante * -1);

                                    if (faltante <= 100)
                                       MessageBox.Show("Tienes " + totalIntentos + " oportunidades para el concurso, te faltan $" + faltante + " más para otra oportunidad", "Aviso!", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                                }

                            VariablesGlobales.excluido = false;

                            VariablesGlobales.excluido = ctlT.obtenerExcluidos();
                        }

                            ctlPPV.actualizarListasIniciales(listaVentaSuper, listaVentaMayoreo, listaCombos);
                            this.cmbTipoDePago.SelectedValue = 1; //Efectivo
                            this.cmbTipoDePago.Select();
                            this.cmbTipoDePago.Visible = true;

                            if (esAnticipo)
                            {
                                ctlPPV.actualizarListasIniciales(listaVentaSuper, listaVentaMayoreo, listaCombos);
                                this.cmbTipoDePago.SelectedIndex = 0; //Efectivo

                                this.cmbTipoDePago.Select();
                                //this.cmbTipoDePago.Enabled = false;
                                //this.cmbTipoDePago.SelectedText = "ANTICIPO";


                                //this.cmbTipoDePago.Visible = false;
                            }
                            else if (esPagoCredito)
                            {
                                ctlPPV.actualizarListasIniciales(listaVentaSuper, listaVentaMayoreo, listaCombos);
                                this.cmbTipoDePago.SelectedText = "EFECTIVO"; //Efectivo

                                //this.cmbTipoDePago.Select();
                                //this.cmbTipoDePago.Enabled = false;
                                //this.cmbTipoDePago.SelectedText = "ANTICIPO";

                                ctlT.actualizarTotalesFormaPagoCredito(totales.total, totalDeuda);
                                //this.cmbTipoDePago.Visible = false;
                                this.cmbTipoDePago.Visible = true;
                                this.cmbTipoDePago.Enabled = true;
                            }
                            else
                            {
                                this.cmbTipoDePago.Select();
                                this.cmbTipoDePago.Enabled = true;
                                ctlT.actualizarTotalesFormaPago(totales.total, 0);
                            }
                        }
                        else
                        {
                            pagosActivo = false;
                            cargarTodo();
                            ctlVista.limpiarVista(movimiento, lstControl, pagoVenta, Sesion.usuario.idTipoCaja);
                            if (pagoVenta) pagoVenta = false;
                            else pagoVenta = true;
                            cargarTodo();
                            ctlVista.construirVista(movimiento, lstControl, pagoVenta, 0, Sesion.usuario.idTipoCaja);
                            this.tbCodigoArticulo.Select();
                            actualizarGrid();
                            ctlAPV.ventaBloqueada(false);
                            ctlT.actualizarTotales();
                            if (concursoActivo)
                            {
                                totalConcurso = ctlT.obtenerTotalConcurso();

                            VariablesGlobales.excluido = false;

                            VariablesGlobales.excluido = ctlT.obtenerExcluidos();

                                ActualizarLabelConcurso();
                            }

                        VariablesGlobales.excluido = false;

                        VariablesGlobales.excluido = ctlT.obtenerExcluidos();
                        ctlAPV.limpiarArticulo();
                            ctlAPV.limpiarCampos();
                            ctlAGPV.establecerBloqueraGrid(false);
                        }

                        if (!ctlAPV.hayArticulosRecarga())
                        {
                            infoRecarga = null;
                        }
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Error en cambio de pago de venta", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            



        }

        private int CalcularNumeroOportunidades(decimal totalConcurso)
        {
            decimal numeroOportunidades = 0;

            int intentos = 0;

            

            numeroOportunidades = Math.Truncate(totalConcurso / 500);

            intentos =(int) numeroOportunidades;

            return intentos;
        }

        private int CalcularNumeroOportunidadesNestle(decimal totalConcurso)
        {
            //decimal numeroOportunidades = 0;

            int intentos = 0;

            if(totalConcurso>=300 && totalConcurso < 500)
            {
                intentos = 1;
            }
            else if (totalConcurso>=500)
            {
                intentos = 2;
            }



            //numeroOportunidades = Math.Truncate(totalConcurso / 500);

            //intentos = (int)numeroOportunidades;

            return intentos;
        }

        //------------------- Fin Veta/pago-----------------------------------
        //private void recarga()
        //{
        //    try
        //    {
        //        if (bwRecarga.IsBusy)
        //        {
        //            wfProgreso.StartPosition = FormStartPosition.CenterScreen;
        //            wfProgreso.ShowDialog();
        //        }
        //        else
        //        {
        //            if (recargasServicios.optimo)
        //            {
        //                if (recargasServicios.AccesoInternet())
        //                {
        //                    mostrarRecargasForm();
        //                }
        //                else
        //                {
        //                    MessageBox.Show(Errores.SERVICIO_RECARGA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //                }
        //            }
        //            else
        //            {
        //                MessageBox.Show(EsquemaCodigoRespuesta.no_optimo.texto(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        MessageBox.Show("Error en recarga", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}

        //--------------------Fin Eventos shortcut------------------------------

        private void mostrarRecargasForm()
        {
            try
            {
                WFRecargas recargas = new WFRecargas(recargasServicios);
                recargas.StartPosition = FormStartPosition.CenterScreen;

                recargas.celularGuardado += new WFRecargas.delegadoRecarga(celular =>
                {
                    rec = new Core.Modelos.Recarga(Sesion.usuario, recargas.producto, celular);

                    Result<Core.Modelos.Articulo> res = iAIG.consultaPorClave(recargas.producto.clave);

                    if (res.isSuccess())
                    {
                        Core.Modelos.Articulo articulo = res.getResult();
                        ArticuloPuntoVenta articuloPV = new ArticuloPuntoVenta(articulo, rec.productoRecargas);

                        try
                        {
                            String idTransaccion = recargasServicios.pedirIDTransaction();

                            if (!idTransaccion.Equals(""))
                            {
                                rec.setIdTransaccion(idTransaccion);

                                Result<int> resGuardar = iR.guardar(rec);

                                if (resGuardar.isSuccess())
                                {
                                    ctlAPV.agregarArticuloRecarga(articuloPV);
                                    rec.setIdRecarga(resGuardar.getResult());

                                    if (listaVentaSuper.Count == 1 || listaVentaMayoreo.Count == 1)
                                    {
                                        fechaInicioCobro = DateTime.Now;
                                    }
                                }
                                else
                                {
                                    MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                            else
                            {
                                MessageBox.Show("Error al conectar con el servicio de recargas.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        catch (Exception e)
                        {
                            MessageBox.Show("Error en el servicio de recargas: " + e.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Error al obtener articulo recarga", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    }
                });

                recargas.ShowDialog();
            }
            catch (Exception)
            {
                MessageBox.Show("Error en mostrar formulario de recargas", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void CambiaCPuntoVenta(EsquemaTipoVenta m)
        {
            try
            {
                if (m.Equals(EsquemaTipoVenta.VentaSuper))
                {
                    this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(249)))), ((int)(((byte)(248)))));
                }
                else if (m.Equals(EsquemaTipoVenta.VentaMayoreo))
                {
                    this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(213)))), ((int)(((byte)(210)))));
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error en cambiar color de punto de venta", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void WFPuntoDeVenta_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                ctlE.keyPress(sender, e);
            }
            catch (Exception)
            {
                MessageBox.Show("Error en teclas de punto de venta", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void limpiarVenta()
        {
            try
            {
                pagoPrecioEspecial = false;
                VariablesGlobales.referenciaVale = "";
                ctlP.limpiarListaArticulosGananana();
                VariablesGlobales.listaArticulosGananana = new List<int>();
                VariablesGlobales.listaArticulosCodigoBarras = new List<int>();
                VariablesGlobales.codigo = null;
                VariablesGlobales.validoVeces = false;

                listaArticulosPromoTiempo = new List<ArticulosPromoTiempo>();
                verificarDinamicaCostoClientes();
                VariablesGlobales.idClienteCRM = 0;
                VariablesGlobales.esEmpleado = false;
                if (permiteSwitch && !ventanaMayoreo)
                {
                    movimiento = EsquemaTipoVenta.VentaSuper;
                    ctlEPV.establecerMovimiento(movimiento);
                    ctlAPV.establecerMovimiento(movimiento);
                    ctlAGPV.establecerMovimiento(movimiento);
                    ctlPPV.establecerTipoVenta(movimiento);
                }
                int tipoCaja = Sesion.usuario.idTipoCaja;
                if (tipoCaja == 3)
                {
                    movimiento = EsquemaTipoVenta.VentaMayoreo;
                    ctlEPV.establecerMovimiento(movimiento);
                    ctlAPV.establecerMovimiento(movimiento);
                    ctlAGPV.establecerMovimiento(movimiento);
                    ctlPPV.establecerTipoVenta(movimiento);
                }

                pagoVenta = true;
                pagosActivo = false;
                listaEliminados.Clear();
                //ctlPPV.limpiarPagoPV();
                ctlEPV.limpiarEncabezado();
                ctlCPPV.vaciarGrid();
                ctlAGPV.limpiarGrid();
                ctlAPV.establecerEsRecarga(false);
                ctlAPV.limpiarCampos();
                ctlAPV.establecerIdCotizacion(0);
                vPV.limpiarErrorProvider();
                ctlPPV.limpiarPagoPV();
                ctlT.limpiarTotales();
                cargarTodo();
                ctlVista.limpiarVista(movimiento, lstControl, false, Sesion.usuario.idTipoCaja);
                cargarTodo();
                ctlVista.construirVista(movimiento, lstControl, true, 0, Sesion.usuario.idTipoCaja);
                ctlAGPV.establecerBloqueraGrid(false);
                ctlCPPV.limpiarImportes();
                ctlPPV.limpiarIDsTransacciones();
                ctlCot.establecerIdContizacion(0);
                verificarMontosBloqueoCaja();
                lblOportunidades.Text = "Tienes 0 Oportunidades";
                lblOportunidades.Refresh();
                if (!llenoCliente)
                {
                    telefono = "";
                    ClienteConcurso = null;
                }
                llenoCliente = false;

                ctlPromociones.ActualizaPromociones();

                ctlPromociones.EstablecerPromoTiempo(listaArticulosPromoTiempo);
                llenarCombos();

                


                VariablesGlobales.sinCliente = false;
                lblOportunidades.Text = "";
                lblOportunidades.Visible = false;
                VariablesGlobales.idClienteCRM = 0;
                VariablesGlobales.esEmpleado = false;
                lblOportunidades.Refresh();
                ClienteConcurso = null;
                telefono = "";

                buscarConcursoNestleActivo();
                bool preguntarCliente = verificarPreguntarClienteCRM();
                if (VariablesGlobales.costoclientes || preguntarCliente)
                {
                    bool llavero = utilizaLlavero();
                    if (!llavero)
                        preguntarEsClienteCRM();
                    //preguntarEsClienteCRM();
                }

                buscarPrecioGanaGanaActivo();
                if (VariablesGlobales.precioGanaGana)
                {
                    llenarlistaArticulosPrecioGanaGana();
                    ctlP. EstablecerGanaGana(listaArticulosPrecioGanaGana);

                }

                llenarlistaArticulosCodigoBarras();
                ctlP.EstablecerCodigoBarras(listaArticulosCodigoBarras);


                VariablesGlobales.cobroCashback = false;
                VariablesGlobales.montoCashback = 0;
                VariablesGlobales.costoServicio = 0;
                pagoServicioPV = null;
                

            }
            catch (Exception)
            {
                MessageBox.Show("Error en limpiar venta", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void form_Close(object sender, System.Windows.Forms.FormClosingEventArgs e)
        {
            try
            {
                cerrarOpciones(e);
            }
            catch (Exception)
            {
                MessageBox.Show("Error cerrar formulario", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cerrarOpciones(System.Windows.Forms.FormClosingEventArgs e)
        {
            try
            {
                if (listaVentaMayoreo.Count != 0 || listaVentaSuper.Count != 0 || listaEliminados.Count != 0)
                {
                    DialogResult dRes = MessageBox.Show("¿Desea Cancelar Venta?", "Cancelar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (dRes == DialogResult.Yes)
                    {
                        ventaCanceladaPorUSuario = true;

                        if (EsquemaTipoVenta.VentaSuper.Equals(movimiento))
                        {
                            control = new ControlAutorizacionesIU(EsquemaModulos.pvSuper, EsquemaPermisos.cancelarVenta, "Cancelar Venta");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(accionCancelarVenta);
                            control.verificaAutorizacion();
                        }
                        else if (EsquemaTipoVenta.VentaMayoreo.Equals(movimiento))
                        {
                            control = new ControlAutorizacionesIU(EsquemaModulos.pvMayoreo, EsquemaPermisos.cancelarVenta, "Cancelar Venta");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(accionCancelarVenta);
                            control.verificaAutorizacion();
                        }
                        else if (EsquemaTipoVenta.Cotizacion.Equals(movimiento))
                        {
                            control = new ControlAutorizacionesIU(EsquemaModulos.pvCotizacion, EsquemaPermisos.cancelarVenta, "Cancelar Venta");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(accionCancelarVenta);
                            control.verificaAutorizacion();
                        }

                        tbCodigoArticulo.Select();
                    }
                    else
                    {
                        e.Cancel = true;
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error en cerrar opciones", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Evento clic Guardar Cotización.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                guardarCotizacion();
            }
            catch (Exception)
            {
                MessageBox.Show("Error en boton de guardar cotización", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        public void mostrarMensajeMB(string mensaje)
        {
            try
            {
                //wfAviso.ocultarAviso();
                MessageBox.Show(mensaje, "Aviso!", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            catch (Exception)
            {
                MessageBox.Show("Error en mostrar mensaje MB", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void mostrarMensajePV(TipoMensajePV tipo, string mensaje)
        {
            try
            {
                enviarMensajeALabel(tipo, mensaje);
            }
            catch (Exception)
            {
                MessageBox.Show("Error en mostrar mensaje PV 1", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void mostrarMensajePV(TipoMensajePV tipo, string mensaje, int tamanoLetra)
        {
            try
            {
                enviarMensajeALabel(tipo, mensaje, tamanoLetra);
            }
            catch (Exception)
            {
                MessageBox.Show("Error en mostrar mensaje PV 2", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void mostrarMensajeError(Error error)
        {
            try
            {
                //wfAviso.ocultarAviso();
                MessageBox.Show(error._message, "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception)
            {
                MessageBox.Show("Error en mostrar mensaje de error", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public bool mostrarMensajeRespuesta(string titulo, string mensaje)
        {
            try
            {
                //wfAviso.ocultarAviso();
                DialogResult dRes = MessageBox.Show(mensaje, titulo, MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dRes == DialogResult.Yes)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error en mostrar mensaje de respuesta", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void enviarMensajeALabel(TipoMensajePV tipo, String mensaje)
        {
            try
            {
                switch (tipo)
                {
                    case TipoMensajePV.totales:
                        lblTotales1.ForeColor = SystemColors.HotTrack;
                        lblTotales1.Font = new Font(lblTotales1.Font.FontFamily, 36);
                        break;

                    case TipoMensajePV.mensaje:
                        lblTotales1.ForeColor = Color.Black;
                        lblTotales1.Font = new Font(lblTotales1.Font.FontFamily, 20);
                        break;

                    case TipoMensajePV.terminadoExitoso:
                        lblTotales1.ForeColor = Color.Green;
                        lblTotales1.Font = new Font(lblTotales1.Font.FontFamily, 20);
                        break;

                    case TipoMensajePV.error:
                        lblTotales1.ForeColor = Color.IndianRed;
                        lblTotales1.Font = new Font(lblTotales1.Font.FontFamily, 36);
                        break;
                }

                lblTotales1.Text = mensaje;
                lblTotales1.Refresh();
            }
            catch (Exception)
            {
                MessageBox.Show("Error en enviar mensaje a etiqueta 1", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void enviarMensajeALabel(TipoMensajePV tipo, String mensaje, int tamanoLetra)
        {
            try
            {
                lblTotales1.Text = mensaje;

                switch (tipo)
                {
                    case TipoMensajePV.totales:
                        lblTotales1.ForeColor = SystemColors.HotTrack;
                        lblTotales1.Font = new Font(lblTotales1.Font.FontFamily, tamanoLetra);
                        break;

                    case TipoMensajePV.mensaje:
                        lblTotales1.ForeColor = Color.Black;
                        lblTotales1.Font = new Font(lblTotales1.Font.FontFamily, tamanoLetra);
                        break;

                    case TipoMensajePV.terminadoExitoso:
                        lblTotales1.ForeColor = Color.Green;
                        lblTotales1.Font = new Font(lblTotales1.Font.FontFamily, tamanoLetra);
                        break;

                    case TipoMensajePV.error:
                        lblTotales1.ForeColor = Color.IndianRed;
                        lblTotales1.Font = new Font(lblTotales1.Font.FontFamily, tamanoLetra);
                        break;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error en enviar mensaje a etiqueta 2", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void WndProc(ref Message m)
        {
            try
            {
                //Bloquea maximizar y minimizar desde el sistema
                const Int32 WM_NCLBUTTONCLK = 162;
                const Int32 WM_NCLBUTTONDBLCLK = 163;

                if (m.Msg == WM_NCLBUTTONCLK)
                {
                    this.WindowState = FormWindowState.Maximized;
                    return;
                }

                if (m.Msg == WM_NCLBUTTONDBLCLK)
                {
                    this.WindowState = FormWindowState.Maximized;
                    return;
                }

                if (m.Msg == WM_HOTKEY && (int)m.WParam == 0)
                {
                    //CTRL+V Abre ventana para reporte de ventas registradas
                   

                    if ((int)m.LParam == 5636098)
                    {
                        WFVentasRegistradas form = Application.OpenForms.OfType<WFVentasRegistradas>().SingleOrDefault();

                        if (form == null)
                        {
                            WFVentasRegistradas vr = new WFVentasRegistradas();
                            vr.StartPosition = FormStartPosition.CenterScreen;
                            vr.ShowDialog();
                        }
                    }

                    //if ((int)m.LParam == 5046274)
                    //{
                    //    WFClienteCRM form = Application.OpenForms.OfType<WFClienteCRM>().SingleOrDefault();

                    //    if (form == null)
                    //    {
                    //        WFClienteCRM vr = new WFClienteCRM();
                    //        vr.StartPosition = FormStartPosition.CenterScreen;
                    //        vr.ShowDialog();
                    //    }
                    //}


                }
                //else if(m.Msg == WM_HOTKEY)
                //{
                //    int a = (int)m.LParam;

                    
                //}



                base.WndProc(ref m);
            }
            catch (Exception)
            {
                MessageBox.Show("Error WndProc", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Inicializa el worker de terminacion de recarga
        /// </summary>
        //private void InitializeTerminacionRecarga()
        //{
        //    try
        //    {
        //        bwTerminarRecarga = new BackgroundWorker();
        //        bwTerminarRecarga.WorkerReportsProgress = true;

        //        bwTerminarRecarga.DoWork += new DoWorkEventHandler(bwTerminarRecarga_DoWork);
        //        bwTerminarRecarga.RunWorkerCompleted += new RunWorkerCompletedEventHandler(bwTerminarRecarga_RunWorkerCompleted);
        //        bwTerminarRecarga.ProgressChanged += new ProgressChangedEventHandler(bwTerminarRecarga_ProgressChanged);

        //        bwTerminarRecarga.RunWorkerAsync();

        //        wfTerminacion = new WFProgresoProductos("Completando recarga . . .", "continous");
        //        wfTerminacion.StartPosition = FormStartPosition.CenterScreen;
        //        wfTerminacion.ShowDialog();
        //    }
        //    catch (Exception)
        //    {
        //        MessageBox.Show("Error en terminación de recarga", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}

        /// <summary>
        /// Funcion que asocia la tarea al worker de la terminacion de recarga
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bwTerminarRecarga_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                BackgroundWorker worker = sender as BackgroundWorker;
                e.Result = recargasServicios.completarRecarga(rec, worker);
            }
            catch (Exception)
            {
                MessageBox.Show("Error en terminación de recarga DoWork", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Funcionalidad asociada al progreso del worker de terminacion de recarga
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        //private void bwTerminarRecarga_ProgressChanged(object sender, ProgressChangedEventArgs e)
        //{
        //    try
        //    {
        //        porcentaje = e.ProgressPercentage;
        //        wfTerminacion.actualizar(porcentaje);
        //    }
        //    catch (Exception)
        //    {
        //        MessageBox.Show("Error en terminación de recarga ProgressChanged", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}

        /// <summary>
        /// Funcionalidad asociada a la conclusion del worker de terminacion de recarga
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /*private void bwTerminarRecarga_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            try
            {
                wfTerminacion.Close();

                if (e.Error != null)
                {
                    ventaCanceladaPorUSuario = false;
                    MessageBox.Show(e.Error.Message);
                    accionCancelarVenta(true);
                }
                else
                {
                    Result<XDocument> respuesta = (Result<XDocument>)e.Result;

                    if (respuesta.isSuccess())
                    {
                        rec.complete(respuesta.getResult());

                        if (rec.idEstatus == (int)EsquemaCodigoRespuesta.en_proceso)
                        {
                            MessageBox.Show(EsquemaCodigoRespuesta.llamar_proveedor.texto().Replace(":idTransaccion", recargasServicios.requestId), "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            if (bandera == 0)
                            {
                                guardarVenta();

                                //totalConcurso = ctlT.obtenerTotalConcurso();

                                //int totalIntentos = CalcularNumeroOportunidades(totalConcurso);



                                //loader = new WFLoader(sFolioVenta, totalIntentos, totalConcurso, 0);
                                //loader.codigoVerificado += checarRespuestaIntentos;
                                //loader.Show();
                            }
                            else
                            {
                                MessageBox.Show("La venta ya se cobro y se volvió a presionar Enter, por favor consulte con sistemas si la venta se registró y cancele este movimiento cerrando y volviendo a abrir esta ventana de punto de venta para evitar duplicar la información", "Advertencia De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                        else if (terminarRecarga((EsquemaCodigoRespuesta)rec.idEstatus))
                        {
                            if (bandera == 0)
                            {
                                guardarVenta();

                            }
                            else
                            {
                                MessageBox.Show("La venta ya se cobro y se volvió a presionar Enter, por favor consulte con sistemas si la venta se registró y cancele este movimiento cerrando y volviendo a abrir esta ventana de punto de venta para evitar duplicar la información", "Advertencia De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                        else
                        {
                            MessageBox.Show(((EsquemaCodigoRespuesta)rec.idEstatus).texto(), "Respuesta recarga", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

                            Result<int> resRec = iR.actualizar(rec);

                            if (!resRec.isSuccess())
                            {
                                MessageBox.Show(resRec.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }

                            ventaCanceladaPorUSuario = false;
                            accionCancelarVenta(true);
                        }
                    }
                    else
                    {
                        ventaCanceladaPorUSuario = false;
                        MessageBox.Show(respuesta.getError()._message, "Respuesta recarga", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        accionCancelarVenta(true);
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error en terminación de recarga RunWorkerCompleted", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }*/


        // Función para bloquear el punto de venta en caso de que se llegue al monto máximo permitido en caja, o desbloquearlo si ya no se supera dicho monto
        private void bloquearPuntoVenta(bool bloquear)
        {
            try
            {
                ctlAPV.ventaBloqueada(bloquear);
                ventaBloqueadaPorMonto = bloquear;

                if (!bloquear)
                {
                    mostrarMensajePV(TipoMensajePV.totales, "Artículos: 00        Total: 00.00");
                    preguntarSiFacturarConEfectivo();
                }
                else
                {
                    mostrarMensajePV(TipoMensajePV.mensaje, StringsMensajes.CAJA_BLOQUEADA, 16);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error en bloquear punto de venta", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void verificarMontosBloqueoCaja()
        {
            try
            {
                if (!movimiento.Equals(EsquemaTipoVenta.Cotizacion))
                {
                    Result<decimal> resConte = iCR.conteo(Sesion.usuario.idCaja, true);

                    if (resConte.isSuccess())
                    {
                        decimal dineroEnCaja = resConte.getResult();

                        if (dineroEnCaja >= montoBloqueoCaja)
                        {
                            bloquearPuntoVenta(true);
                            MessageBox.Show(StringsMensajes.CAJA_BLOQUEADA, "AvisoBloqueo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        }
                        else if (dineroEnCaja >= montoAvisoBloqueoCaja && dineroEnCaja < montoBloqueoCaja)
                        {
                            MessageBox.Show(StringsMensajes.AVISO_BLOQUEO_CAJA, "AvisoBloqueo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

                            if (ventaBloqueadaPorMonto)
                            {
                                ventaBloqueadaPorMonto = false;
                                bloquearPuntoVenta(false);
                            }

                            preguntarSiFacturarConEfectivo();
                        }
                        else if (ventaBloqueadaPorMonto)
                        {
                            ventaBloqueadaPorMonto = false;
                            bloquearPuntoVenta(false);
                        }
                        else
                        {
                            preguntarSiFacturarConEfectivo();
                        }
                    }
                }



                preguntarEsCliente();
            }
            catch (Exception)
            {
                MessageBox.Show("Error en verificar montos de bloqueo de caja", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void preguntarSiFacturarConEfectivo()
        {
            try
            {
                if (variablePreguntarLimitarVentaFac && !errorCargar)
                {
                    DialogResult dRes = MessageBox.Show("¿Va a facturar pagando con efectivo?", "Aviso", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    facturaConEfectivo = dRes == DialogResult.Yes;
                    ctlAPV.establecerFacturaConEfectivo(facturaConEfectivo);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error en preguntar si facturar con efectivo", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


           
        }

        /*private void eliminarArticuloDeListaAuxiliar(int idArt)
        {
            ctlAPV.eliminarArticuloEnListaAuxiliar(idArt);
        }*/

        private void validarAlmacenes()
        {
            try
            {
                //Result<List<Almacen>> res = iAlmacen.consultarPorSucursal(Sesion.usuario.idSucursal);
                Result<List<Almacen>> res = iAlmacen.consultarPorSucursalTipoCaja(Sesion.usuario.idSucursal,Sesion.usuario.idTipoCaja);

                if (res.isSuccess())
                {
                    if (res.getResult().Count == 0)
                    {
                        DialogResult dRes = MessageBox.Show(Errores.SUCURSAL_NO_ALMACENES, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                        if (dRes == DialogResult.OK)
                        {
                            this.Close();
                        }
                    }
                }
                else
                {
                    DialogResult dRes = MessageBox.Show(Errores.SUCURSAL_NO_ALMACENES, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    if (dRes == DialogResult.OK)
                    {
                        this.Close();
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error en validar almacenes", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /*public void listaAuxiliarAlterada(List<ArticuloPuntoVenta> lista)
        {
            ctlAGPV.establecerListaAuxiliar(lista);
        }*/

        private void initMon()
        {
            try
            {
                this.iniciarMonitoreo(tipoMonitoreo);
            }
            catch (Exception)
            {
                MessageBox.Show("Error en initMon", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void WFPuntoDeVenta_Load(object sender, EventArgs e)
        {
            RegisterHotKey(this.Handle, 0, MOD_CONTROL, (int)Keys.V);

            //RegisterHotKey(this.Handle, 0, MOD_CONTROL, (int)Keys.O);
            //RegisterHotKey(this.Handle, 0, MOD_CONTROL, (int)Keys.M);
            timer1.Enabled = true;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            UnregisterHotKey(this.Handle, 0);
        }

        public void addRecargaGrid(ProductoRecargas rec)
        {
            try
            {
                Result<Core.Modelos.Articulo> res = iAIG.consultaPorClave(rec.clave);

                if (res.isSuccess())
                {
                    Core.Modelos.Articulo articulo = res.getResult();
                    ArticuloPuntoVenta articuloPV  = new ArticuloPuntoVenta(articulo, rec);

                    getDatosRecargas(rec);
                    ctlAPV.agregarArticuloRecarga(articuloPV);
                    if (listaVentaSuper.Count == 1 || listaVentaMayoreo.Count == 1)
                    {
                        fechaInicioCobro = DateTime.Now;
                    }
                }
                else
                {
                    MessageBox.Show("Error al obtener el artículo de recarga", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



        public void addServicioGrid(infoPagoServicios rec)
        {
            try
            {
                Result<Core.Modelos.Articulo> res = iAIG.consultaPorClave("SX005");

                if (res.isSuccess())
                {
                    Core.Modelos.Articulo articulo = res.getResult();
                    ArticuloPuntoVenta articuloPV = new ArticuloPuntoVenta(articulo, rec);

                  //  getDatosRecargas(rec);

                    getDatosServicio(rec);
                   // ctlAPV.agregarArticuloRecarga(articuloPV);
                    ctlAPV.agregarArticuloServicio(articuloPV);
                    if (listaVentaSuper.Count == 1 || listaVentaMayoreo.Count == 1)
                    {
                        fechaInicioCobro = DateTime.Now;
                    }
                }
                else
                {
                    MessageBox.Show("Error al obtener el artículo de servicios 'No está en la tabla de artículos'", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void getDatosServicio(infoPagoServicios rec)
        {
            pagoServicioPV = rec;
        }

        public void addPRomoGrid(string clave,decimal cantidad)
        {
            try
            {
                Result<Core.Modelos.Articulo> res = iAIG.consultaPorClave(clave);

                if (res.isSuccess())
                {
                    Core.Modelos.Articulo articulo = res.getResult();
                    ArticuloPuntoVenta articuloPV = new ArticuloPuntoVenta(articulo);
                    articuloPV.cantidad = cantidad;

                    //getDatosRecargas(rec);
                    ctlAPV.agregarArticuloPromocion(articuloPV);
                    if (listaVentaSuper.Count == 1 || listaVentaMayoreo.Count == 1)
                    {
                        fechaInicioCobro = DateTime.Now;
                    }
                }
                else
                {
                    MessageBox.Show("Error al obtener el artículo de recarga", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        //public void addRecargaGrid(ArticuloRecargas rec)
        //{
        //    try
        //    {
        //        Result<Core.Modelos.Articulo> res = iAIG.consultaPorClave(rec.ClaveProducto);

        //        if (res.isSuccess())
        //        {
        //            Core.Modelos.Articulo articulo = res.getResult();
        //            //ArticuloPuntoVenta articuloPV = new ArticuloPuntoVenta(articulo, rec);

        //            //getDatosRecargas(rec);
        //            //ctlAPV.agregarArticuloRecarga(articuloPV);
        //            if (listaVentaSuper.Count == 1 || listaVentaMayoreo.Count == 1)
        //            {
        //                fechaInicioCobro = DateTime.Now;
        //            }
        //        }
        //        else
        //        {
        //            MessageBox.Show("Error al obtener el artículo de recarga", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Hand);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message);
        //    }
        //}

        /// <summary>
        /// Guardar venta.
        /// </summary>
        private void guardarVenta()
        {
            bandera = bandera + 1;
            bool imprimirBoleto = false;

            try
            {


                if(concursoActivoJardines && (Sesion.usuario.idCaja==10 || Sesion.usuario.idCaja == 11) && totales.total>=500)
                {
                    WFDatosClienteConcurso cliente = new WFDatosClienteConcurso(false);
                    cliente.StartPosition = FormStartPosition.CenterScreen;
                    cliente.contrato = this;
                    cliente.ShowDialog();

                    if(clienteJardines!=null)
                    {
                        imprimirBoleto = true;
                        clienteJardines.Monto = totales.total;
                        clienteJardines.fecha = DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture); 
                    }

                    else
                    {
                        imprimirBoleto = true;
                        clienteJardines =new ClienteJardines();
                        clienteJardines.nombreCliente = "";

                        clienteJardines.telefono = "";
                        clienteJardines.Monto = totales.total;
                        clienteJardines.fecha = DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    }



                }





                if (!esPagoCredito)
                {
                    guardandoVenta = true;
                    List<Core.Modelos.MovimientoCaja> lstMovsCaja = ctlPPV.obtenerListaMovimientosCaja();
                    RNPuntoDeVenta.prorrateoComisionPagoTarjeta(listaVentaSuper, listaVentaMayoreo,listaCombos, ctlPPV.obtenerTotalComision(), tipoRedondeo);
                    List<ArticuloPuntoVenta> lstArticulosM = new List<ArticuloPuntoVenta>();

                    List<ArticuloPuntoVenta> lstArticulosD = new List<ArticuloPuntoVenta>();

                    foreach (ArticuloPuntoVenta artPV in listaVentaMayoreo)
                    {
                        ArticuloPuntoVenta aPV = new ArticuloPuntoVenta(artPV);
                        aPV.cantidad = aPV.cantidad * aPV.relacionVenta;
                        lstArticulosM.Add(aPV);
                    }

                    if (EsquemaTipoVenta.VentaMayoreo.Equals(movimiento))
                    {
                        foreach (ArticuloPuntoVenta artPV in listaCombosDetalles)
                        {
                            ArticuloPuntoVenta aPV = new ArticuloPuntoVenta(artPV);

                            

                            aPV.cantidad = aPV.cantidad * aPV.relacionVenta;
                            obtenerTotalesCombos(aPV);

                            aPV.importe = aPV.importe * aPV.cantidad;
                            aPV.importeUI =Math.Round(aPV.importe,2);
                            aPV.importeVenta = Math.Round(aPV.importe, 2);
                            lstArticulosD.Add(aPV);
                        }
                    }
                    else
                    {
                        foreach (ArticuloPuntoVenta artPV in listaCombosDetalles)
                        {
                            ArticuloPuntoVenta aPV = new ArticuloPuntoVenta(artPV);
                            obtenerTotalesCombos(aPV);
                            aPV.importe = aPV.importe * aPV.cantidad;
                            aPV.importeUI = Math.Round(aPV.importe, 2);
                            aPV.importeVenta = Math.Round(aPV.importe, 2);




                            aPV.ivaCalculado = aPV.ivaCalculado; 
                            aPV.ivaCalculadoVenta = aPV.ivaCalculado;
                            aPV.ivaUI = aPV.ivaCalculado;


                            aPV.iepsCalculado = aPV.iepsCalculado;
                            aPV.iepsUI = aPV.iepsCalculado;
                            aPV.iepsCalculadoVenta = aPV.iepsCalculado;

                            lstArticulosD.Add(aPV);
                        }
                    }



                    List<ArticuloPuntoVenta> lstArticulos = new List<ArticuloPuntoVenta>(listaVentaSuper);
                    if (VariablesGlobales.cobroCashback)
                    {
                        ArticuloPuntoVenta art = agregarArticuloCashback();

                        art.precioUnitarioVenta = art.precioUnitario;

                        QuitarImpuestos(art.precioUnitarioVenta, art.tasaIVA / 100, art.tasaIEPS / 100, out decimal precioSinImpuestos, out decimal valorIeps, out decimal valorIva);

                        art.importeUI = art.precioUnitarioVenta;
                        art.importeUI = art.precioUnitarioVenta;
                        art.importeVenta = art.precioUnitarioVenta;

                        art.precioUnitario = art.precioUnitarioVenta;

                        art.precioUnitarioSinImpuestos = precioSinImpuestos;
                        art.precioUnitarioSinImpuestosSinProrrateo = precioSinImpuestos;
                        art.precioUnitarioSinImpuestosSinProrrateoVenta = precioSinImpuestos;
                        art.precioUnitarioSinImpuestosVenta = precioSinImpuestos;

                        art.ivaCalculado = valorIva;
                        art.ivaCalculadoVenta = valorIva;
                        art.ivaUI = valorIva;

                        lstArticulos.Add(art);


                        SumarATotal(totales, art);


                    }
                    lstArticulos.AddRange(lstArticulosM);
                    lstArticulos.AddRange(lstArticulosD);



                    List<Tuple<PromocionCompra, decimal>> lstPromosEntregadas = listaPromocionesAplicadas;
                    List<ListaIDs> lstIDsTransacciones = ctlPPV.obtenerIDsTransacciones();
                    Cliente cliente = ctlEPV.obtenerClienteActual();
                    int idCliente = 0;

                    if (cliente != null) idCliente = cliente.idCliente;


                    if (infoRecarga == null)
                    {
                        infoRecarga = new infoRecarga();
                        infoRecarga.tel = "";
                    }



                   





                    Result<string> res = iVenta.guardarVenta(totales.subtotal, totales.descuento, totales.total, totales.totalIVA, totales.totalIEPS, lstMovsCaja, lstArticulos, lstPromosEntregadas, idAlmacen, idCliente, lstIDsTransacciones, iGMC, iRV, iMA, iMAE, iMAD, iAlmacen, infoRecarga.tel);

                    if (ctlAPV.valorEsRecarga())
                    {
                        infoRecarga.id_ma = lstMovsCaja[0].idVenta;

                        if (!modEstadoRecargaTelefonica())
                        {
                            MessageBox.Show("No se actualizo los datos de recarga que si se concreto, favor de avisar a programación.", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else if (ctlAPV.valorEsServicio())
                    {
                        pagoServicioPV.id_movimiento_almacen = lstMovsCaja[0].idVenta;

                        if (!modEstadoServicio())
                        {
                            MessageBox.Show("No se actualizo los datos del servicio que si se concreto, favor de avisar a programación.", "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }




                    if (res.isSuccess())
                    {
                        TimeSpan duracion = DateTime.Now - fechaInicioCobro;
                        double segundosTotales = duracion.TotalSeconds;
                        int segundos = Convert.ToInt32(segundosTotales);
                        string folioVenta = res.getResult();

                        iVenta.actualizarTiempoVenta(folioVenta, segundos);

                        GenerarCodigoBarras(folioVenta);


                        sFolioVenta = folioVenta;
                        List<KeyValuePair<String, decimal>> formasPago = new List<KeyValuePair<string, decimal>>();
                        bool cajonAbierto = false;
                        decimal cambio = 0;
                        bool esCredito = false;



                       




                        foreach (Core.Modelos.MovimientoCaja mC in lstMovsCaja)
                        {
                            if (mC.nombreFormaPago.Equals("Cambio"))
                            {
                                cambio = mC.importeTotal;
                            }
                            else
                            {
                                formasPago.Add(new KeyValuePair<String, decimal>(mC.nombreFormaPago, mC.importeTotal));
                            }

                            if (mC.abreCajon && !cajonAbierto)
                            {

                                cajonAbierto = true;
                                abrirCajon(false);
                            }

                            if (mC.nombreFormaPago.Equals("CREDITO"))
                            {
                                esCredito = true;
                            }
                        }

                        if (esCredito)
                        {
                            GuardarCreditoCliente(folioVenta);
                        }

                        //Acciones para recarga
                        EsquemaModulos mod = EsquemaModulos.pvSuper;

                        switch (movimiento)
                        {
                            case EsquemaTipoVenta.VentaSuper:
                                mod = EsquemaModulos.pvSuper;
                                break;

                            case EsquemaTipoVenta.VentaMayoreo:
                                mod = EsquemaModulos.pvMayoreo;
                                break;

                            case EsquemaTipoVenta.Cotizacion:
                                mod = EsquemaModulos.pvCotizacion;
                                break;
                        }

                        Result<List<Almacen>> resAlms = iAlmacen.consultarCatalogoCompleto();

                        if (resAlms.isSuccess())
                        {
                            this.terminarMonitoreo();
                            foreach (ArticuloPuntoVenta art in listaPromociones)
                            {
                                int idAlmacenSuper = 0;
                                Result<Almacen> resu = iAlmacen.consultarAlmacenSuperSucursal(Sesion.usuario.idSucursal);
                                if (resu.isSuccess())
                                    idAlmacenSuper = resu.getResult().IdAlmacen;
                                art.idAlmacen = idAlmacenSuper;
                            }


                            try
                            {
                                guardarVentaCombo(folioVenta);
                            }
                            catch (Exception ex)
                            {

                            }

                            try
                            {
                                //modificar aqui
                                //ver si se utilizo precio especial, debe traer en la lista de precios especiales desactivados y el idClienteCRM diferente a 0






                                desactivarPreciosEspeciales(folioVenta);


                                if (VariablesGlobales.idClienteCRM != 0)
                                {
                                    desactivarPreciosEspecialesCliente(folioVenta);
                                    //insertarRelacionConsultaVenta(folioVenta);
                                }

                            }
                            catch (Exception ex)
                            {

                            }


                            if (VariablesGlobales.idClienteCRM != 0 && VariablesGlobales.codigo != null)
                            {
                                if (!VariablesGlobales.multiCodigo)
                                    desactivarCodigoBarras(folioVenta, VariablesGlobales.idClienteCRM, VariablesGlobales.codigo.idCodigo);
                                else
                                    desactivarCodigoBarrasMultiCupon(folioVenta, VariablesGlobales.idClienteCRM, VariablesGlobales.codigo.idCodigo);

                            }


                            if (VariablesGlobales.referenciaVale != "")
                            {
                                desactivarValeEspecial(folioVenta, VariablesGlobales.referenciaVale);
                            }



                            #region CRM

                            if (VariablesGlobales.idClienteCRM != 0)
                            {

                                try
                                {
                                    iVenta.actualizarClienteSucursal(folioVenta, VariablesGlobales.idClienteCRM);
                                    if (VariablesGlobales.gana)
                                        iVenta.actualizarCantidadOfertas(folioVenta);

                                    string cveSuc = Sesion.usuario.cveSucursal;
                                    insertarRelacionConsultaVenta(folioVenta);


                                    enviarDatosCRMAsync(iVenta, folioVenta);
                                }
                                catch (Exception ex)
                                {

                                }

                            }

                            #endregion



                            //Thread hilo = new Thread(new ThreadStart(enviarDatosConcurso);

                            //hilo.Start();
                            //hilo.Join();





                            //    loader = new WFLoader(sFolioVenta, totalIntentos, totalConcurso, 0);
                            //    loader.codigoVerificado += checarRespuestaIntentos;
                            //    loader.Show();

                            //}
                            CodigoRespuesta2 cr = new CodigoRespuesta2(false, "");
                            DateTime fechaTicket = DateTime.Now;
                            string region = "";
                            string cveSucursal = Sesion.usuario.cveSucursal.Length == 1 ? "0" + Sesion.usuario.cveSucursal : Sesion.usuario.cveSucursal;
                            region = obtenerRegion(cveSucursal);
                            bool esClienteRegistrado = false;

                            if (ClienteConcurso != null)
                            {
                                idCliente = ClienteConcurso.id;
                                esClienteRegistrado = ClienteConcurso.nombre == "" ? false : true;
                            }
                            else
                            {
                                telefono = "";
                            }

                            if (concursoActivo)
                            {
                                cr = null;
                                totalConcurso = ctlT.obtenerTotalConcurso();
                                //aniversario
                                totalIntentos = CalcularNumeroOportunidades(totalConcurso); //totalConcurso >= 100 ? 1 : 0;

                                if (pagoPrecioEspecial)
                                {
                                    totalConcurso = 0;
                                    totalIntentos = 0;
                                }

                                try
                                {

                                    cr = enviarTicketConcurso(sFolioVenta, totalIntentos, totalConcurso, idCliente, telefono, fechaTicket.ToString(), region);

                                }
                                catch (Exception ex)
                                {
                                    cr = new CodigoRespuesta2(false, "error");
                                }

                                //if (cr.success)
                                //    {
                                //        //string cveSucursal = Sesion.usuario.cveSucursal.Length == 1 ? "0" + Sesion.usuario.cveSucursal : Sesion.usuario.cveSucursal;
                                //        region = obtenerRegion(cveSucursal);
                                //    }
                                //    else
                                //    {


                                if (cr == null || !cr.status)
                                {

                                    try
                                    {
                                        //string cveSucursal = Sesion.usuario.cveSucursal.Length == 1 ? "0" + Sesion.usuario.cveSucursal : Sesion.usuario.cveSucursal;

                                        int id_cliente = 0;
                                        int saldo = totalIntentos > 0 ? 0 : 1;
                                        int esRegistrado = 0;
                                        if (ClienteConcurso != null)
                                        {
                                            id_cliente = ClienteConcurso.id;
                                            string nombre = ClienteConcurso.nombre;
                                            esRegistrado = nombre == "" ? 0 : 1;

                                        }

                                        region = obtenerRegion(cveSucursal);

                                        bool resul = iVenta.guardarTicketLocal(idCliente, sFolioVenta, Sesion.usuario.cveSucursal, region, saldo, totalIntentos, totalConcurso, fechaTicket, telefono, Sesion.usuario.idUsuario, esRegistrado);

                                    }
                                    catch
                                    {

                                    }
                                }
                                //}
                            }

                            Result<int> resDin1 = iDinamicas.obteNerBoletosDisponibles();
                            int bol = 0;

                            if (resDin1.isSuccess())
                            {
                                bol = resDin1.getResult();

                                if (bol > 0)
                                {
                                    buscarConcursoNestleActivo();
                                }
                            }






                            if (concursoNestleActivo && !concursoActivo)
                            {
                                totalConcurso = ctlT.obtenerTotalConcursoNestle();

                                totalIntentos = CalcularNumeroOportunidadesNestle(totalConcurso);


                                Result<int> resDin = iDinamicas.obteNerBoletosDisponibles();
                                int boletosDisponibles = 0;

                                if (resDin.isSuccess())
                                {
                                    boletosDisponibles = resDin.getResult();
                                }

                                if (boletosDisponibles > 0)
                                {

                                    if (totalIntentos > 0)
                                    {
                                        if (totalIntentos > boletosDisponibles)
                                        {
                                            totalIntentos = boletosDisponibles;
                                        }
                                    }

                                    if (totalIntentos > 0)
                                    {
                                        resDin = iDinamicas.agregarticketBoletos(folioVenta, totalIntentos);
                                    }

                                }
                                else
                                {
                                    concursoNestleActivo = false;
                                }


                                //try
                                //{
                                //    //string cveSucursal = Sesion.usuario.cveSucursal.Length == 1 ? "0" + Sesion.usuario.cveSucursal : Sesion.usuario.cveSucursal;

                                //    int id_cliente = 0;
                                //    int saldo = totalIntentos > 0 ? 0 : 1;
                                //    int esRegistrado = 0;
                                //    if (ClienteConcurso != null)
                                //    {
                                //        id_cliente = ClienteConcurso.id;
                                //        string nombre = ClienteConcurso.nombre;
                                //        esRegistrado = nombre == "" ? 0 : 1;

                                //    }

                                //    region = obtenerRegion(cveSucursal);

                                //    bool resul = iVenta.guardarTicketLocal(idCliente, sFolioVenta, Sesion.usuario.cveSucursal, region, saldo, totalIntentos, totalConcurso, fechaTicket, telefono, Sesion.usuario.idUsuario, esRegistrado);

                                //}
                                //catch
                                //{

                                //}

                            }


                            try
                            {

                                //if (VariablesGlobales.idClienteCRM != null && VariablesGlobales.idClienteCRM > 0)
                                //{

                                verificarPromosArticulos(lstArticulos, lstPromosEntregadas);


                                consultarPromos();

                                consultarPromosDefault();

                                consultarPromos2();


                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show("Error funcionalidad Promociones 1" + ex.Message, "Atencion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }



                            try
                            {

                                if (VariablesGlobales.idClienteCRM != null && VariablesGlobales.idClienteCRM > 0)
                                {

                                    if (VariablesGlobales.gana)
                                    {

                                        List<ArticulosPromoTiempo> lstDioPromo = marcarExistentes();
                                    }
                                }
                                //}
                                //else
                                //{
                                //    listaArticulosPromoTiempo.Clear();
                                //}

                                if (!VariablesGlobales.gana)
                                {
                                    listaArticulosPromoTiempo.Clear();
                                    listaArticulosPromoTiempoDefault.Clear();
                                }
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show("Error funcionalidad Promociones 2" + ex.Message, "Atencion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }




                            if (pagoPrecioEspecial && concursoActivo) {
                                totalIntentos = -1;
                                totalConcurso = -1;

                            }





                            #region MONEDERO

                            string pre_avisoVT = "";
                            decimal monedero = 0m;

                            //Cambio 28/11/2025. De esta parte en adelante se calculará el monedero. ACTUALIZACION. Hay que cambiar la presentación de la finalización porque parece que si se logró cuando no
                            if (activoMonedero())
                            {
                                if (!formasPago.Any(f => f.Key == "CREDITO"))
                                {
                                    List<ArticuloPuntoVenta> listaPIVOTE1 = new List<ArticuloPuntoVenta>();

                                    foreach (ArticuloPuntoVenta APV in listaVentaSuper)
                                    {
                                        bool revOFC = false;

                                        if (VariablesGlobales.idClienteCRM > 0)
                                        {
                                            revOFC = revisarOfertaC(APV, VariablesGlobales.idClienteCRM);
                                        }
                                        bool revXZ = revisarXZ(APV);
                                        bool revOF = revisarOferta(APV);
                                        if (!(APV.claveLineaNegocio == "T" || APV.claveLineaNegocio == "H" || APV.claveLineaNegocio == "U" || APV.claveLineaNegocio == "I"))
                                        {
                                            if (!revXZ && !revOFC && !revOF)
                                                listaPIVOTE1.Add(APV);
                                        }
                                    }

                                    foreach (ArticuloPuntoVenta APV in listaVentaMayoreo)
                                    {
                                        bool revOFC = false;

                                        if (VariablesGlobales.idClienteCRM > 0)
                                        {
                                            revOFC = revisarOfertaC(APV, VariablesGlobales.idClienteCRM);
                                        }
                                        bool revXZ = revisarXZ(APV);
                                        bool revOF = revisarOferta(APV);
                                        if (!(APV.claveLineaNegocio == "T" || APV.claveLineaNegocio == "H" || APV.claveLineaNegocio == "U" || APV.claveLineaNegocio == "I"))
                                        {
                                            if (!revXZ && !revOFC && !revOF)
                                                listaPIVOTE1.Add(APV);
                                        }
                                    }



                                    //decimal total = totales.total;
                                    decimal total = listaPIVOTE1.Sum(p => p.importeUI);
                                    //decimal monedero = 0m;
                                    string movimiento = folioVenta.Substring(0, 1);
                                    //string pre_avisoVT = "";

                                    if (total >= 100m && !(formasPago.Any(efp => efp.Key == "PUNTOS"))  /*&& Validacion()*/)
                                    {
                                        if (VariablesGlobales.mensajeTexto)
                                        {
                                            if (VariablesGlobales.idClienteCRM > 0 && VariablesGlobales.ClienteValidado)
                                            {
                                                monedero = .01m * total;

                                                pre_avisoVT = "Venta terminada\r\nSin cambio\nUsted ha acumulado " + monedero.ToString("C") + " pesos";

                                                if (cambio < 0)
                                                {
                                                    pre_avisoVT = "Venta terminada\r\nCambio: $" + (cambio * -1) + "\nUsted ha acumulado " + monedero.ToString("C") + " pesos";
                                                }

                                                try
                                                {
                                                    guardarMonedero(monedero, folioVenta, fechaTicket, total, movimiento);

                                                }
                                                catch (Exception ex)
                                                {
                                                    pre_avisoVT = "Venta finalizada.\n Error en el monedero electrónico";
                                                }



                                                //Antes de mostrar avisos de venta terminada mostrar los posibles premios por dinamic
                                                if (existeDinamica)
                                                {
                                                    mostrarPremiosObtenidos(folioVenta);
                                                }

                                                //mostrarMensajePV(TipoMensajePV.terminadoExitoso, "Venta terminada");
                                                //aviso.mostrarAviso(TipoAvisoPV.ventaTerminada, avisoVT);
                                            }
                                            else
                                            {
                                                MessageBox.Show("PARA SER ACREEDOR AL MONEDERO TIENE QUE DARSE DE ALTA EN LA VENTANA DE CLIENTE CRM");
                                            }
                                        }
                                        else
                                        {
                                            if (VariablesGlobales.idClienteCRM > 0)
                                            {
                                                monedero = .01m * total;
                                                pre_avisoVT = "Venta terminada\r\nSin cambio\nUsted ha acumulado " + monedero.ToString("C") + " pesos";

                                                if (cambio < 0)
                                                {
                                                    pre_avisoVT = "Venta terminada\r\nCambio: $" + (cambio * -1) + "\nUsted ha acumulado " + monedero.ToString("C") + " pesos";
                                                }

                                                try
                                                {
                                                    guardarMonedero(monedero, folioVenta, fechaTicket, total, movimiento);

                                                }
                                                catch (Exception ex)
                                                {
                                                    pre_avisoVT = "Venta finalizada.\n Error en el monedero electrónico";
                                                }

                                                //Antes de mostrar avisos de venta terminada mostrar los posibles premios por dinamic
                                                if (existeDinamica)
                                                {
                                                    mostrarPremiosObtenidos(folioVenta);
                                                }

                                                //mostrarMensajePV(TipoMensajePV.terminadoExitoso, "Venta terminada");
                                                //aviso.mostrarAviso(TipoAvisoPV.ventaTerminada, avisoVT);

                                            }
                                            else
                                            {
                                                MessageBox.Show("PARA SER ACREEDOR AL MONEDERO TIENE QUE VALIDARCE EN LA VENTANA DE CLIENTE CRM");
                                            }
                                        }


                                    }
                                    else
                                    {
                                        pre_avisoVT = "Venta terminada\r\nSin cambio";

                                        if (cambio < 0)
                                        {
                                            pre_avisoVT = "Venta terminada\r\nCambio: $" + (cambio * -1);
                                        }

                                        //Antes de mostrar avisos de venta terminada mostrar los posibles premios por dinamic
                                        if (existeDinamica)
                                        {
                                            mostrarPremiosObtenidos(folioVenta);
                                        }

                                    }
                                }
                            }




                            #endregion






                            //ControladorImprimirVenta.imprimirTicketDescuento(res.getResult(), Sesion.usuario.nombreUsuario, totales, listaVentaSuper, listaVentaMayoreo, listaPromociones, iGenerador, iBitacora, iVC, formasPago, mod, resAlms.getResult(), concursoActivo, totalIntentos, cr.status, fechaTicket, region, totalConcurso, concursoNestleActivo, listaArticulosParticipantes);
                            //ControladorImprimirVenta.imprimirTicketCombo(res.getResult(), Sesion.usuario.nombreUsuario, totales, listaVentaSuper, listaVentaMayoreo, listaPromociones, listaCombos, listaCombosDetalles, iGenerador, iBitacora, iVC, formasPago, mod, resAlms.getResult(), concursoActivo, totalIntentos, cr.status, fechaTicket, region, totalConcurso, concursoNestleActivo, listaArticulosParticipantes, listaArticulosPromoTiempo, listaArticulosPromoTiempoDefault, VariablesGlobales.totalAhorrado);
                            ControladorImprimirVenta.imprimirTicketCombo(res.getResult(), Sesion.usuario.nombreUsuario, totales, listaVentaSuper, listaVentaMayoreo, listaPromociones, listaCombos, listaCombosDetalles, iGenerador, iBitacora, iVC, formasPago, mod, resAlms.getResult(), concursoActivo, totalIntentos, cr.status, fechaTicket, region, totalConcurso, concursoNestleActivo, listaArticulosParticipantes, listaArticulosPromoTiempo, listaArticulosPromoTiempoDefault, VariablesGlobales.totalAhorrado,monedero);
                            if (imprimirBoleto)
                            {
                                try
                                {
                                    clienteJardines.folioTicket = sFolioVenta;
                                    ControladorImprimirVenta.imprimirBoletoJardines(clienteJardines, iGenerador, iBitacora);
                                } catch (Exception ex)
                                {

                                }
                            }

                            this.Activate();
                            WFAvisoPV aviso = new WFAvisoPV();
                            string avisoVT = "";

                            if(pre_avisoVT == "")

                            {
                                avisoVT = "Venta terminada\r\nSin cambio";

                                if (cambio < 0)
                                {
                                    avisoVT = "Venta terminada\r\nCambio: $" + (cambio * -1);
                                }

                                //Antes de mostrar avisos de venta terminada mostrar los posibles premios por dinamic
                                if (existeDinamica)
                                {
                                    mostrarPremiosObtenidos(folioVenta);
                                }
                            }
                            else
                            {
                                avisoVT = pre_avisoVT;
                            }



                            mostrarMensajePV(TipoMensajePV.terminadoExitoso, "Venta terminada");
                            aviso.mostrarAviso(TipoAvisoPV.ventaTerminada, avisoVT);

                            limpiarVenta();
                            tbCodigoArticulo.Select();
                            bandera = 0;
                        }
                        else
                        {
                            MessageBox.Show(Errores.GUARDAR_VENTA + "resAlms.isSuccess() falló: " + resAlms.getError(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        ventaCanceladaPorUSuario = false;
                        MessageBox.Show(Errores.GUARDAR_VENTA + " res.issuccess() fallo: " + res.getError(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        accionCancelarVenta(true);
                        bandera = 0;
                    }

                    guardandoVenta = false;
                }
                else
                {
                    List<Core.Modelos.MovimientoCaja> lstMovsCaja = ctlPPV.obtenerListaMovimientosCaja();

                    bool cajonAbierto = false;
                    decimal cambio = 0;


                    foreach (Core.Modelos.MovimientoCaja mC in lstMovsCaja)
                    {
                        if (mC.nombreFormaPago.Equals("Cambio"))
                        {
                            cambio = mC.importeTotal;
                            mC.idMovimientoCajaConcepto = 53;
                        }
                        else
                        {
                            mC.idMovimientoCajaConcepto = 52;
                        }

                       


                        if (mC.abreCajon && !cajonAbierto)
                        {

                            cajonAbierto = true;
                            abrirCajon(false);
                        }
                    }

                    Cliente cli = ctlEPV.obtenerClienteActual();


                    if (cli != null && cli.idCliente != 0)
                    {
                        Result<decimal> res = iVenta.guardarPagoCredito(lstMovsCaja, iGMC, cli.idCliente);

                        if (res.isSuccess())
                        {
                            this.Activate();
                            WFAvisoPV aviso = new WFAvisoPV();
                            string avisoVT = "Pago Guardado Correctamente";

                            if (cambio < 0)
                            {
                                avisoVT = "Pago Guardado Correctamente\r\nCambio: $" + (cambio * -1);
                            }


                            mostrarMensajePV(TipoMensajePV.terminadoExitoso, "Venta terminada");
                            aviso.mostrarAviso(TipoAvisoPV.ventaTerminada, avisoVT);





                            limpiarVenta();
                            tbCodigoArticulo.Select();
                            bandera = 0;

                            this.Close();

                            //limpiarVenta();
                            //tbCodigoArticulo.Select();
                            //bandera = 0;
                        }
                    }
                    else {
                        MessageBox.Show("No se identificó al cliente para pagar el credito correctamente favor de intentarlo de nuevo");
                        cli = null;
                        limpiarVenta();
                        ctlEPV.limpiarEncabezado();
                        this.Close();
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en guardar venta" + " EX:" +ex.Message, "Error De Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool activoMonedero()
        {
            bool res = false;
            SqlDataReader tb = null;
            try
            {
                tb = Tabla("SELECT valor FROM variable_config WHERE nombre = 'MONEDERO'");
                if (tb.Read())
                {
                    res = Convert.ToBoolean(tb.GetValue(0));
                }
                

            }
            catch {
                MessageBox.Show("No se ha podido verificar el monedero");
                res = false;
            }
            finally
            {
                if (tb != null) tb.Close();
            }
            return res;
        }
        private void guardarMonedero(decimal monedero,string folio,DateTime fechaTicket,decimal total,string mov)
        {
            Conexion.SqlServer bd = new Conexion.SqlServer();
            
                Ejecuta("UPDATE clientesCRM SET saldo = ISNULL(saldo, 0) WHERE idClienteCRM = "+VariablesGlobales.idClienteCRM+"");
                Ejecuta("UPDATE clientesCRM SET saldo = saldo +" + monedero + " WHERE idClienteCRM = "+VariablesGlobales.idClienteCRM+"");
                Ejecuta("INSERT INTO Monedero (idClienteCRM,folio,fecha_registro,importe,saldo,movimiento) VALUES (" + VariablesGlobales.idClienteCRM + ",'" + folio + "',GETDATE()," + total + "," + monedero + ",'" + mov + "')");                
                     
        }
        //¿Requiere validación?
        private bool Validacion ()
        {
            bool res = false;
            try
            {
                SqlDataReader tb = Tabla("SELECT valor FROM variable_config WHERE nombre = 'VALIDACION'");
                    if (tb.Read())
                    {
                        res = Convert.ToBoolean(tb.GetValue(0));
                    } 
            }
            catch(Exception ex)
            {
                res = false;
                MessageBox.Show("No fue posible revisar la validacion. Error en MONEDERO NO SERÁ ALMACENADO EL MONEDERO");
            }
            return res;
        }

        private void insertarRelacionConsultaVenta(string folioVenta)
        {
            Conexion.SqlServer bd = new Conexion.SqlServer();

         


            try
            {
                string sql = "exec spRelacionarConsultaConVenta '" + folioVenta+"'";

                bd.Conectar();
                bd.Begin();
                bd.Command(sql);
                bd.Transaccion(sql);

                bd.Commit();
                bd.Cerrar();



            }
            catch (Exception)
            {
                bd.Rollback();
                bd.Cerrar();


            }
        }

        private void SumarATotal(TotalesPV totales, ArticuloPuntoVenta art)
        {
            totales.subtotal = totales.subtotal+art.precioUnitarioSinImpuestos;
            totales.total = totales.total + art.importe;
            totales.totalIVA = totales.totalIVA+art.ivaCalculado;
            totales.totalIU=Math.Round(totales.total,2);
        }

        public static void QuitarImpuestos(decimal precioFinal, decimal tasaIva, decimal tasaIeps,
                                      out decimal precioSinImpuestos, out decimal valorIeps, out decimal valorIva)
        {
            // Primero, calculamos el precio sin impuestos usando las tasas.
            // La fórmula inversa de aplicar IEPS e IVA es: precioSinImpuestos = precioFinal / ((1 + tasaIeps) * (1 + tasaIva))
            precioSinImpuestos = precioFinal / ((1 + tasaIeps) * (1 + tasaIva));

            // Calculamos el valor de IEPS sobre el precio sin impuestos
            valorIeps = precioSinImpuestos * tasaIeps;

            // Calculamos el valor de IVA sobre el precio sin impuestos + IEPS
            valorIva = (precioSinImpuestos + valorIeps) * tasaIva;
        }

        private ArticuloPuntoVenta agregarArticuloCashback()
        {

            ArticuloPuntoVenta artPV;

            string clave = "";

            clave = VariablesGlobales.esEmpleado ? VariablesGlobales.cashbackBanco=="SANTANDER"? "SX002": "SX004" : VariablesGlobales.cashbackBanco == "SANTANDER" ? "SX001":"SX003";

            //ArticuloPuntoVenta artPV = new ArticuloPuntoVenta(combo.idCombo, combo.claveCombo, combo.descCombo, cantidadminima, "PZ", 5, combo.precioCombo, combo.precioCombo * cantidadminima, 0, 0, 0, 0, false, receta, "", "", "", 1, false, 0, true, 0, cantidadminima, combo.idCombo);

            //listaVentaCombos.Add(artPV);


            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "SELECT art.id_articulo,art.clave,art.desc_super as desc_mayoreo,1,'PZ' as descripcion_unidad,4 as id_unidad_medida,ap.precio_venta*(1+(1*iva.tasa/100)) AS precio_neto ,ap.precio_venta as unitario_sin_Impuestos,8,art.id_agrupador_articulo,iva.tasa as tasaIVA,0,0,Convert(bit,'false'),null FROM articulo ART INNER JOIN articulo_precio AP on ART.id_articulo=AP.id_articulo and ap.no_orden=1 inner join impuesto iva on art.id_iva_venta=iva.id_impuesto where art.clave='"+clave+"'";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {

                    int idArticulo = dr.GetInt32(dr.GetOrdinal("id_articulo"));//
                    //int consecutivo = dr.GetInt32(dr.GetOrdinal("consecutivo"));
                   // decimal cantidad = dr.GetDecimal(dr.GetOrdinal("cantidad"));
                    int idUnidad = dr.GetInt32(dr.GetOrdinal("id_unidad_medida"));//
                    //int idAlmacen = dr.GetInt32(dr.GetOrdinal("id_almacen"));
                    string claveArticulo = dr.GetString(dr.GetOrdinal("clave"));//
                    string nombreArticulo = dr.GetString(dr.GetOrdinal("desc_mayoreo"));//
                    string descripcionUnidad = dr.GetString(dr.GetOrdinal("descripcion_unidad"));//
                    int idAgrupador = dr.GetInt32(dr.GetOrdinal("id_agrupador_articulo"));//
                    decimal tasaIVA = dr.GetDecimal(dr.GetOrdinal("tasaIVA"));//
                   // decimal tasaIEPS = dr.GetDecimal(dr.GetOrdinal("tasaIEPS"));
                    //string familia = dr.GetString(dr.GetOrdinal("clave_familia"));
                    //string agrupador = dr.GetString(dr.GetOrdinal("clave_agrupador"));
                    //string lineaNegocio = dr.GetString(dr.GetOrdinal("clave_linea_negocio"));
                    //bool pesable = dr.GetBoolean(dr.GetOrdinal("pesable"));
                    //decimal relacionVenta = dr.GetDecimal(dr.GetOrdinal("relacion_venta"));
                    decimal unitarioSinImpuestos= dr.GetDecimal(dr.GetOrdinal("unitario_sin_Impuestos"));//
                    decimal precioVenta= Math.Round(dr.GetDecimal(dr.GetOrdinal("precio_neto")),2);


                    return  artPV = new ArticuloPuntoVenta(idArticulo, claveArticulo, nombreArticulo, 1, "PZ", 5, precioVenta, precioVenta, 1, tasaIVA, 0, 0, false, null, "", "", "", 1, false, 0, true, unitarioSinImpuestos, 1, 0,false,0);


                    
                }

                bd.Cerrar();


                return null;


            }
            catch (Exception ex)
            {

                return null;

            }
        }

        private void consultarPromosDefault()
        {


            List<int> vs = new List<int>();

            listaArticulosPromoTiempoDefault = new List<ArticulosPromoTiempo>();


                Conexion.SqlServer bd = new Conexion.SqlServer();




            try
            {
                string sql = "SELECT pp.id_promocion FROM promociones_Principales pp INNER JOIN promocion p ON pp.id_promocion = p.id_promocion INNER JOIN promocion_regalo pr ON p.id_promocion = pr.id_promocion  INNER JOIN articulo_existencia ae ON pr.id_articulo = ae.id_articulo WHERE p.activo = 1 AND CONVERT(date, GETDATE()) BETWEEN vigencia_inicio AND vigencia_fin GROUP BY pp.id_promocion,p.cantidad HAVING SUM(ae.existencia_actual) > isnull(p.cantidad,1)";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    int contador= (from l in listaArticulosPromoTiempo
                                   where l.idPromocion== Convert.ToInt32(dr[0].ToString())
                                   select l).Count();

                    if(contador==0)
                    vs.Add(Convert.ToInt32(dr[0].ToString()));

                }

                bd.Cerrar();



            }
            catch (Exception ex)
            {

                bd.Cerrar();

            }



            foreach (int obj in vs)
            {


                ArticulosPromoTiempo item = new ArticulosPromoTiempo();



                 bd = new Conexion.SqlServer();




                try
                {
                    string sql = "select  top(1) art.clave,art.desc_super,isnull(pr.cantidad,p.cantidad),um.descripcion,round( ((isnull(aps.precio_venta,0)+((isnull(aps.precio_venta,0)*ieps.tasa)/100))+(((isnull(aps.precio_venta,0)+((isnull(aps.precio_venta,0)*ieps.tasa)/100))*iva.tasa)/100)),2),round( ((isnull(apm.precio_venta,0)+((isnull(apm.precio_venta,0)*ieps.tasa)/100))+(((isnull(apm.precio_venta,0)+((isnull(apm.precio_venta,0)*ieps.tasa)/100))*iva.tasa)/100)),2)*relacion_venta, case when um.id_unidad_medida=art.id_unidad_compra then 1 else 0 end,art.relacion_venta,p.vigencia_fin   from promocion_compra pr inner join articulo art on pr.clave=art.clave inner join unidad_medida um on pr.id_unidad_medida=um.id_unidad_medida left outer join articulo_precio aps on art.id_articulo=aps.id_articulo and aps.no_orden=1 left outer join articulo_precio apm on art.id_articulo=apm.id_articulo and apm.no_orden=3 inner join impuesto iva on art.id_iva_venta=iva.id_impuesto inner join impuesto ieps on art.id_ieps_venta=ieps.id_impuesto inner join promocion p on pr.id_promocion=p.id_promocion  where pr.id_promocion =" + obj;

                    bd.Conectar();

                    SqlDataReader dr = bd.consulta_sql(sql);

                    while (dr.Read())
                    {
                       

                       item.Articulo= dr[1].ToString();
                       item.cantidadComprada= Convert.ToDecimal(0);
                        item.cantidadPromo = Convert.ToDecimal(dr[2].ToString());
                        item.cantidadRestante = item.cantidadPromo;
                        item.claveArticulo = dr[0].ToString();
                        item.idPromocion = obj;
                        item.relacionVenta= Convert.ToDecimal(dr[7].ToString());
                        item.umCompre= dr[3].ToString();
                        item.vigencia =Convert.ToDateTime(dr[8].ToString());

                        listaArticulosPromoTiempoDefault.Add(item);

                    }

                    bd.Cerrar();



                }
                catch (Exception ex)
                {



                }









            }







        }

        private bool revisarXZ(ArticuloPuntoVenta art)
        {
            string medida = "";
            decimal cantidad = 0m;
            string aplicacion = "";
            try
            {
                SqlDataReader tb = Tabla("SELECT PC.clave, um.descripcion,p.cantidad,PA.descripcion FROM promocion P left join promocion_compra PC on P.id_promocion = PC.id_promocion LEFT JOIN unidad_medida UM on pc.id_unidad_medida = UM.id_unidad_medida LEFT JOIN promocion_aplicacion PA on P.id_promocion_aplicacion = PA.id_promocion_aplicacion WHERE  CAST(vigencia_fin as date) > GETDATE() and p.activo = 1 AND PC.clave = '" + art.claveArticulo + "'");
                if (tb.Read())
                {
                    medida = tb.GetString(1);
                    cantidad = tb.GetDecimal(2);
                    aplicacion = tb.GetString(3);
                    var a = art.relacionVenta;
                    var b = art.cantidad;
                    if (aplicacion == "Unidades")
                    {
                        if (medida == art.unidad && cantidad == art.cantidad)
                        {
                            return true;
                        }
                        if (medida == "BL" && art.unidad == "KG")
                        {

                            if (b >= a)
                            {
                                return true;
                            }

                        }
                        if (medida == "CJ" && art.unidad == "PZ")
                        {
                            if (b >= a)
                            {
                                return true;
                            }
                        }
                        if (medida == "EX" && art.unidad == "PZ")
                        {
                            if (b >= a)
                            {
                                return true;
                            }
                        }

                        return false;
                    }
                    else if (aplicacion == "Monto")
                    {
                        if (art.importeUI >= cantidad)
                        {
                            return true;
                        }


                        return false;
                    }
                    return false;

                }
                else
                {
                    return false;
                }
            }
            catch(Exception ex)
            {
                return false;
            }
        }

        private bool revisarOferta(ArticuloPuntoVenta art)
        {

            SqlDataReader tb1 = Tabla("SELECT * FROM articulo_oferta WHERE activo = 1 AND CAST(fecha_inicio as date) <= GETDATE() and CAST(fecha_termino as date) >= GETDATE() AND id_articulo IN (SELECT id_articulo FROM articulo WHERE clave = '"+art.claveArticulo+ "') and no_orden = 1");
            if (tb1.Read())
            {
                return true;
            }
            else
                return false;
        }

        private bool revisarOfertaC(ArticuloPuntoVenta art,int idCRM)
        {
            List<int> listaPrecios = new List<int>();
            SqlDataReader tb2 = Tabla("SELECT id_precio,id_cliente,id_venta from  precio_cliente PC where id_cliente = '" + idCRM + "' AND id_venta is not null");
            while (tb2.Read())
            {
                int precio = tb2.GetInt32(0);
                listaPrecios.Add(precio);
            }

            if (listaPrecios.Count > 0)
            {
                foreach (int precio in listaPrecios)
                {
                    SqlDataReader tb3 = Tabla("SELECT id_articulo,cantidad_min FROM articulo_oferta_cliente WHERE id_articulo = '" + art.idArticulo + "' AND id_articulo_oferta_cliente = '" + precio + "' and activo = 1");
                    if (tb3.Read())
                    {
                        if (art.cantidad == tb3.GetInt32(1))
                        {
                            return true;
                        }
                        else
                            return false;
                    }
                    else
                        return false;
                }
                return false;
            }
            else
            {
                return false;
            }


        }


        private void consultarPromos2()
        {
            foreach (ArticulosPromoTiempo item in listaArticulosPromoTiempoDefault)
            {


                ArticulosPromoTiempo obj = new ArticulosPromoTiempo();
                Conexion.SqlServer bd = new Conexion.SqlServer();


                try
                {

                    string sql = "select top(1) art.clave,art.desc_super,pr.cantidad,um.descripcion,round( ((isnull(aps.precio_venta,0)+((isnull(aps.precio_venta,0)*ieps.tasa)/100))+(((isnull(aps.precio_venta,0)+((isnull(aps.precio_venta,0)*ieps.tasa)/100))*iva.tasa)/100)),2),round( ((isnull(apm.precio_venta,0)+((isnull(apm.precio_venta,0)*ieps.tasa)/100))+(((isnull(apm.precio_venta,0)+((isnull(apm.precio_venta,0)*ieps.tasa)/100))*iva.tasa)/100)),2)*relacion_venta, case when um.id_unidad_medida=art.id_unidad_compra then 1 else 0 end   from promocion_regalo pr inner join articulo art on pr.id_articulo=art.id_articulo inner join unidad_medida um on pr.id_unidad_medida=um.id_unidad_medida left outer join articulo_precio aps on art.id_articulo=aps.id_articulo and aps.no_orden=1 left outer join articulo_precio apm on art.id_articulo=apm.id_articulo and apm.no_orden=3 inner join impuesto iva on art.id_iva_venta=iva.id_impuesto inner join impuesto ieps on art.id_ieps_venta=ieps.id_impuesto  where id_promocion= " + item.idPromocion;

                    bd.Conectar();

                    SqlDataReader dr = bd.consulta_sql(sql);

                    while (dr.Read())
                    {
                        ComboLISTA c = new ComboLISTA();

                        item.claveRegalada = dr[0].ToString();
                        item.Regalo = dr[1].ToString();
                        item.cantRegalo = Convert.ToDecimal(dr[2].ToString());
                        item.umRegalo = dr[3].ToString();
                        item.precioUnitario = Convert.ToDecimal(dr[4].ToString());
                        item.precioMayoreo = Convert.ToDecimal(dr[5].ToString());
                        item.esMayoreoRegalo = Convert.ToInt32(dr[6].ToString());

                    }

                    bd.Cerrar();


                }
                catch (Exception ex)
                {



                }
            }
        }


        private void consultarPromos()
        {
            foreach (ArticulosPromoTiempo item in listaArticulosPromoTiempo)
            {

                
                    ArticulosPromoTiempo obj = new ArticulosPromoTiempo();
                    Conexion.SqlServer bd = new Conexion.SqlServer();


                    try
                    {
                        string sql = "select top(1) art.clave,art.desc_super,pr.cantidad,um.descripcion,round( ((isnull(aps.precio_venta,0)+((isnull(aps.precio_venta,0)*ieps.tasa)/100))+(((isnull(aps.precio_venta,0)+((isnull(aps.precio_venta,0)*ieps.tasa)/100))*iva.tasa)/100)),2),round( ((isnull(apm.precio_venta,0)+((isnull(apm.precio_venta,0)*ieps.tasa)/100))+(((isnull(apm.precio_venta,0)+((isnull(apm.precio_venta,0)*ieps.tasa)/100))*iva.tasa)/100)),2)*relacion_venta, case when um.id_unidad_medida=art.id_unidad_compra then 1 else 0 end   from promocion_regalo pr inner join articulo art on pr.id_articulo=art.id_articulo inner join unidad_medida um on pr.id_unidad_medida=um.id_unidad_medida left outer join articulo_precio aps on art.id_articulo=aps.id_articulo and aps.no_orden=1 left outer join articulo_precio apm on art.id_articulo=apm.id_articulo and apm.no_orden=3 inner join impuesto iva on art.id_iva_venta=iva.id_impuesto inner join impuesto ieps on art.id_ieps_venta=ieps.id_impuesto  where id_promocion= " + item.idPromocion;

                        bd.Conectar();

                        SqlDataReader dr = bd.consulta_sql(sql);

                        while (dr.Read())
                        {
                            ComboLISTA c = new ComboLISTA();

                            item.claveRegalada = dr[0].ToString();
                            item.Regalo = dr[1].ToString();
                            item.cantRegalo = Convert.ToDecimal(dr[2].ToString());
                            item.umRegalo = dr[3].ToString();
                            item.precioUnitario = Convert.ToDecimal(dr[4].ToString());
                            item.precioMayoreo = Convert.ToDecimal(dr[5].ToString());
                            item.esMayoreoRegalo = Convert.ToInt32(dr[6].ToString());

                    }

                        bd.Cerrar();



                    }
                    catch (Exception ex)
                    {



                    }


            }
        }

        private List<ArticulosPromoTiempo> marcarExistentes()
        {
            List<ArticulosPromoTiempo> result = new List<ArticulosPromoTiempo>();

            foreach (ArticulosPromoTiempo item in listaArticulosPromoTiempo)
            {

                if (item.cantidadEntregar > 0)
                {
                    ArticulosPromoTiempo obj = new ArticulosPromoTiempo();

                    decimal cantEntregadas = item.cantidadPromo * item.cantidadEntregar;

                    decimal cantComprado = item.cantidadComprada;

                    decimal restante = cantComprado - cantEntregadas;


                    Conexion.SqlServer bd = new Conexion.SqlServer();


                    try
                    {
                        string sql = "exec spActualizarCantidadesPromocion '" + item.claveArticulo + "'," + cantEntregadas + ",'" + item.vigenciaInicio.ToString("dd/MM/yyyy") + "'," + VariablesGlobales.idClienteCRM + "," +item.idPromocion;

                        bd.Conectar();
                        bd.Begin();
                        bd.Command(sql);
                        bd.Transaccion(sql);

                        bd.Commit();
                        bd.Cerrar();



                    }
                    catch (Exception ex)
                    {
                        bd.Rollback();
                        bd.Cerrar();


                    }



                    if (restante > 0)
                    {

                    }

                }



            }

            return result;
        }

        private void verificarPromosArticulos( List<ArticuloPuntoVenta> lstArticulos, List<Tuple<PromocionCompra, decimal>> lstPromosEntregadas)
        {
            List<ArticulosPromoTiempo> aux = new List<ArticulosPromoTiempo>(listaArticulosPromoTiempo);
            //aux= new  listaArticulosPromoTiempo;
            List<ArticulosPromoTiempo> entregadas=new List<ArticulosPromoTiempo>();
            List<ArticulosPromoTiempo> noentregadas= new List<ArticulosPromoTiempo>();
            List<ArticulosPromoTiempo> existentes = new List<ArticulosPromoTiempo>();


            foreach (Tuple<PromocionCompra, decimal> promoEntregar in lstPromosEntregadas)
                    {
                int idPromo = promoEntregar.Item1.idPromocion;
                decimal cantidadPromos= promoEntregar.Item2;



                ArticulosPromoTiempo a= (from  r in listaArticulosPromoTiempo
                                         where r.idPromocion==idPromo
                                         select r).FirstOrDefault();

                if (a != null)
                {

                    a.cantidadEntregar = Convert.ToInt32(cantidadPromos);

                    a.cantidadRestante = a.cantidadComprada - (a.cantidadEntregar * a.cantidadPromo);

                    entregadas.Add(a);
                }
            }

                 foreach (ArticulosPromoTiempo item in entregadas)
            {
                aux.Remove(item);

            }


                 noentregadas = new List<ArticulosPromoTiempo>(aux);


            foreach (ArticulosPromoTiempo item in noentregadas)
            {
                int cont = 0;

                    cont=(from a in lstArticulos
                          where a.claveArticulo==item.claveArticulo
                          select a).Count();

                if (cont == 0)
                {
                    aux.Remove(item);
                }
                item.cantidadRestante = item.cantidadComprada;
            }

            noentregadas = new  List<ArticulosPromoTiempo>(aux); 


            listaArticulosPromoTiempo = new List<ArticulosPromoTiempo>();

            listaArticulosPromoTiempo.AddRange(noentregadas);
            listaArticulosPromoTiempo.AddRange(entregadas);

        }

        private async Task enviarDatosCRMAsync(IVenta iVenta, string folioVenta)
        {

            try
            {
                
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Add("user", "ACVprogrammer");
                client.DefaultRequestHeaders.Add("pass", "V=.a{Xf}e0CR");
                var ListDetalleVenta = new List<DetalleVenta>();
                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "select clave,cantidad,um.descripcion from movimiento_almacen_detalle mad inner join movimiento_almacen ma on mad.id_movimiento_almacen=ma.id_movimiento_almacen inner join unidad_medida um on mad.id_unidad_medida=um.id_unidad_medida inner join articulo art on mad.id_articulo=art.id_articulo where ma.folio= '" + folioVenta + "'";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {

                    ListDetalleVenta.Add(new DetalleVenta
                    {
                        CveArt =  dr[0].ToString(),
                        Cantidad = Convert.ToDouble(dr[1].ToString()),
                        Unidad = dr[2].ToString()
                    });

                }
                bd.Cerrar();

                var datosCliente = new DatosCliente
                {
                    IdCliente = VariablesGlobales.idClienteCRM,
                    CveSuc = Convert.ToInt32(Sesion.usuario.cveSucursal),
                    Folio = folioVenta,
                    FechaCompra = DateTime.Now,
                    DetalleVentas = ListDetalleVenta.ToArray()
                };
                //string rutaAPI = "https://abarrotescasavargas.mx/authorizations/backend/ventaspost.php";
                string rutaAPI = "https://abarrotescasavargas.mx/authorizations/backend/ventaspost.php";
                var content = new StringContent(JsonConvert.SerializeObject(datosCliente), Encoding.UTF8, "application/json");
                try
                {
                    var response = await client.PostAsync(rutaAPI, content);
                    response.EnsureSuccessStatusCode();
                    var responseText = await response.Content.ReadAsStringAsync();


                    RespAgregar re = Newtonsoft.Json.JsonConvert.DeserializeObject<RespAgregar>(responseText);

                    
                    if(re!=null && re.status)
                    {
                        iVenta.ActualizarEstatusVenta(folioVenta);
                    }


                }
                catch (HttpRequestException ex)
                {
                    Console.WriteLine($"Error al realizar la solicitud HTTP: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error inesperado: {ex.Message}");
                }




                //var ListDetalleVenta = new List<DetalleVenta>();
                //Conexion.SqlServer bd = new Conexion.SqlServer();

                //string sql = "select clave,cantidad,um.descripcion from movimiento_almacen_detalle mad inner join movimiento_almacen ma on mad.id_movimiento_almacen=ma.id_movimiento_almacen inner join unidad_medida um on mad.id_unidad_medida=um.id_unidad_medida inner join articulo art on mad.id_articulo=art.id_articulo where ma.folio= '"+folioVenta+"'";

                //bd.Conectar();

                //SqlDataReader dr = bd.consulta_sql(sql);

                //while (dr.Read())
                //{

                //    ListDetalleVenta.Add(new DetalleVenta
                //    {
                //        CveArt = "$"+ dr[0].ToString(),
                //        Cantidad = Convert.ToDouble(dr[1].ToString()),
                //        Unidad = dr[2].ToString()
                //});


                   
                //}
                //bd.Cerrar();

                //var datosCliente = new DatosCliente
                //{
                //    IdCliente = VariablesGlobales.idClienteCRM,
                //    CveSuc = Convert.ToInt32(Sesion.usuario.cveSucursal),
                //    Folio = folioVenta,
                //    FechaCompra = DateTime.Now,
                //    DetalleVentas = ListDetalleVenta.ToArray()
                //};


                



            }
            catch (Exception)
            {
                MessageBox.Show("No se cargo los datos del emisor", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void obtenerTotalesCombos(ArticuloPuntoVenta artPV)
        {
            Combo com=(from a in lstCombosActivos
                       where a.idCombo==artPV.idCombo
                       select a).FirstOrDefault();

            ArticulosCombo artscom = (from lis in com.ArtsCombo
                                      where lis.claveArticulo == artPV.claveArticulo
                                      select lis).FirstOrDefault();

            decimal unitario = artscom.precioArticulo / artscom.cantidadArticulo;
            decimal unitarioConImpuestos = unitario + (unitario * (artPV.tasaIEPS / 100));
            decimal baseIva= unitario + (unitario * (artPV.tasaIEPS / 100)); 
            unitarioConImpuestos = unitarioConImpuestos + (unitarioConImpuestos * (artPV.tasaIVA / 100));

            decimal ieps = (unitario * (artPV.tasaIEPS / 100));
            decimal iva =  (baseIva * (artPV.tasaIVA / 100));

            artPV.precioUnitarioSinImpuestos = unitario;
            artPV.precioUnitarioVenta = unitarioConImpuestos;
            artPV.precioUnitario = unitarioConImpuestos;
            artPV.precioUnitarioSinImpuestosSinProrrateo = unitario;
            artPV.precioUnitarioSinImpuestosSinProrrateoVenta = unitario;
            artPV.precioUnitarioSinImpuestosVenta= Math.Round(unitario, 2);
            artPV.precioUnitarioUI= Math.Round(artPV.precioUnitarioVenta, 2);

            artPV.ivaCalculado = iva;
            artPV.ivaCalculadoVenta = iva;
            artPV.ivaUI = iva;


            artPV.iepsCalculado = ieps;
            artPV.iepsUI = ieps;
            artPV.iepsCalculadoVenta= ieps;

            artPV.importe = artPV.precioUnitarioVenta;
            artPV.importeUI = Math.Round(artPV.importe, 2);
            artPV.importeVenta= Math.Round(artPV.importe, 2);



        }

        private void guardarVentaCombo(string folioVenta)
        {

            List<int> ids = (from cons in listaCombos
                             select cons.idCombo).Distinct().ToList();

            foreach (int idCombo in ids)
            {
                decimal cantidad = (from con in listaCombos
                                where con.idCombo == idCombo
                                select con.cantidad).FirstOrDefault();

                Conexion.SqlServer bd = new Conexion.SqlServer();




                try
                {
                    string sql = "exec spGuardarComboVenta '" + folioVenta + "'," + idCombo +","+Convert.ToInt32(cantidad);

                    bd.Conectar();
                    bd.Begin();
                    bd.Command(sql);
                    bd.Transaccion(sql);

                    bd.Commit();
                    bd.Cerrar();



                }
                catch (Exception)
                {
                    bd.Rollback();
                    bd.Cerrar();


                }


            }
        }


        private void GuardarCreditoCliente(string folioVenta)
        {
            try
            {
                iVenta.guardarCredito(folioVenta);
                //iCR.guardarCredito(folioVenta);
            }
            catch (Exception ex)
            {

            }
        }


        private decimal ConsultarCreditoCliente(int idCliente)
        {
            try
            {
                decimal monto = 0;
               Result<decimal> res= iVenta.ConsultarMontoCredito(idCliente);
                //iCR.guardarCredito(folioVenta);

                if (res.isSuccess())
                {
                     monto=res.getResult();
                }

                return monto;
            }
            catch (Exception ex)
            {return 0;

            }
        }

        private void desactivarPreciosEspeciales(string folioVenta)
        {
            foreach (int idPrecioOferta in listaPrecioOferta)
            {

                Conexion.SqlServer bd = new Conexion.SqlServer();

                try
                {
                    string sql = "update articulo_oferta set activo=0 where id_articulo_oferta=" + idPrecioOferta;

                    bd.Conectar();
                    bd.Begin();
                    bd.Command(sql);
                    bd.Transaccion(sql);

                    bd.Commit();
                    bd.Cerrar();



                }
                catch (Exception)
                {
                    bd.Rollback();
                    bd.Cerrar();


                }


                try
                {
                    string sql = "exec spActualizarPrecioEspecial '" +folioVenta+"',"+ idPrecioOferta;

                    bd.Conectar();
                    bd.Begin();
                    bd.Command(sql);
                    bd.Transaccion(sql);

                    bd.Commit();
                    bd.Cerrar();



                }
                catch (Exception)
                {
                    bd.Rollback();
                    bd.Cerrar();


                }


            }
        }



        private void desactivarPreciosEspecialesCliente(string folioVenta)
        {
            foreach (int idPrecioOferta in listaPrecioOferta)
            {

                Conexion.SqlServer bd = new Conexion.SqlServer();

                try
                {
                    string sql = "update precio_cliente set id_venta=(select id_movimiento_almacen from movimiento_almacen where folio='"+folioVenta+"') where id_precio=" + idPrecioOferta +" and id_cliente="+VariablesGlobales.idClienteCRM;

                    bd.Conectar();
                    bd.Begin();
                    bd.Command(sql);
                    bd.Transaccion(sql);

                    bd.Commit();
                    bd.Cerrar();
                    pagoPrecioEspecial = true;


                }
                catch (Exception)
                {
                    bd.Rollback();
                    bd.Cerrar();


                }


                try
                {
                    string sql = "exec spActualizarPrecioEspecialCliente '" + folioVenta + "'," + idPrecioOferta;

                    bd.Conectar();
                    bd.Begin();
                    bd.Command(sql);
                    bd.Transaccion(sql);

                    bd.Commit();
                    bd.Cerrar();



                }
                catch (Exception)
                {
                    bd.Rollback();
                    bd.Cerrar();


                }


            }
        }

        private void desactivarCodigoBarras(string folioVenta,int idCliente,int idCodigo)
        {
            

                Conexion.SqlServer bd = new Conexion.SqlServer();

                try
                {
                    string sql = "update Cupones set idCliente=" + idCliente+",id_Movimiento_almacen=(select id_movimiento_almacen from movimiento_almacen where folio='"+folioVenta+"'),usado=1 where id_Cupon=" +idCodigo ;

                    bd.Conectar();
                    bd.Begin();
                    bd.Command(sql);
                    bd.Transaccion(sql);

                    bd.Commit();
                    bd.Cerrar();



                }
                catch (Exception)
                {
                    bd.Rollback();
                    bd.Cerrar();


                }


           


            
        }


        private void desactivarCodigoBarrasMultiCupon(string folioVenta, int idCliente, int idCodigo)
        {


            Conexion.SqlServer bd = new Conexion.SqlServer();

            try
            {
                string sql = "insert into relacionCienteMultiCupon values(getdate()," + idCodigo + "," + idCliente + ",(select id_movimiento_almacen from movimiento_almacen where folio='" + folioVenta + "'))";

                bd.Conectar();
                bd.Begin();
                bd.Command(sql);
                bd.Transaccion(sql);

                bd.Commit();
                bd.Cerrar();



            }
            catch (Exception)
            {
                bd.Rollback();
                bd.Cerrar();


            }






        }


        private void desactivarValeEspecial(string folioVenta, string referenciaVale)
        {

            Conexion.SqlServer bd = new Conexion.SqlServer();

            try
            {
                string sql = "update valeEspecial set id_Movimiento_almacen=(select id_movimiento_almacen from movimiento_almacen where folio='" + folioVenta + "'),usado=1 where referencia='" + referenciaVale+"'";

                bd.Conectar();
                bd.Begin();
                bd.Command(sql);
                bd.Transaccion(sql);

                bd.Commit();
                bd.Cerrar();



            }
            catch (Exception)
            {
                bd.Rollback();
                bd.Cerrar();


            }
        }

        private void GenerarCodigoBarras(string sFolioVenta)
        {
            Barcode barcodeAPI = new Barcode();

            // Definir la configuración básica de la imagen.
            int imageWidth = 290;
            int imageHeight = 120;
            Color foreColor = Color.Black;
            Color backColor = Color.Transparent;
            string data = sFolioVenta;

            Image barcodeImage = barcodeAPI.Encode(TYPE.CODE128, data, foreColor, backColor, imageWidth, imageHeight);

            // Almacene la imagen en alguna ruta con el formato deseado
            barcodeImage.Save(@"C:\Sinfonia\Barcode.png", ImageFormat.Png);
        }

        private void GenerarCodigoBarrasAnticipo(string folio)
        {
            Barcode barcodeAPI = new Barcode();

            // Definir la configuración básica de la imagen.
            int imageWidth = 250;
            int imageHeight = 100;
            Color foreColor = Color.Black;
            Color backColor = Color.Transparent;
            string data = folio;

            Image barcodeImage = barcodeAPI.Encode(TYPE.CODE128, data, foreColor, backColor, imageWidth, imageHeight);

            // Almacene la imagen en alguna ruta con el formato deseado
            barcodeImage.Save(@"C:\Sinfonia\BarcodeAnticipo.png", ImageFormat.Png);
        }

        private string obtenerRegion(string cveSucursal)
        {
            string region = "";
            switch (cveSucursal)
            {

                case "07":
                case "05":
                case "08":
                case "37":
                case "16":
                case "42":
                case "38":
                case "09":
                case "29":
                case "01":
                case "41":
                case "02":
                case "50":
                case "22":
                case "13":
                case "11":
                case "34":
                case "36":
                case "06":
                case "19":
                case "12":
                
                    region = "JARDINES";
                    break;

                case "10":
                case "03":
                case "31":
                case "18":
                case "46":
                case "44":
                case "45":
                case "43":
                case "51":
                case "28":
                case "32":
                case "27":
                case "21":
                case "26":
                case "48":
                case "23":
                case "40":
                case "35":
                case "49":

                    region = "APIZACO";

                    break;

                default:
                    region = "";

                    break;
            }


            return region;
        }

        private CodigoRespuesta2 enviarTicketConcurso(string sFolioTicket, int iNoIntentos, decimal dMontoTicket, int idCliente, string telefono, string fechaTicket,string region)
        {
            string cveSucursal = Sesion.usuario.cveSucursal.Length == 1 ? "0" + Sesion.usuario.cveSucursal : Sesion.usuario.cveSucursal;

            DateTime fecha = Convert.ToDateTime(fechaTicket);

            //string region = "Oriente";
            int saldo = iNoIntentos > 0 ? 0 : 1;

            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            string pass = "V=.a{Xf}e0CR";
            string type = "gasto";
            string codigo = "opcion=2"+ "&numTicket=" + sFolioTicket + "&cveSucursal=" + cveSucursal + "&region=" + region + "&saldo=" + saldo + "&oportunidades=" + iNoIntentos + "&monto=" + dMontoTicket + "&fecregsucursal=" + String.Format("{0:yyyy-MM-dd HH:mm:ss}", fecha) + "&idCliente=" + idCliente +"&telefono=" + telefono;
            byte[] postBytes = Encoding.ASCII.GetBytes(codigo);

            //HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create("https://abarrotescasavargas.mx/api/proyects/anniversary.php");
            //webRequest.Method = "POST";
            //webRequest.ContentType = "application/x-www-form-urlencoded";
            //webRequest.ContentLength = postBytes.Length;
            //Stream requestStream = webRequest.GetRequestStream();



            //HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create("https://abarrotescasavargas.mx/api/proyects/anniversaryTest.php");
            HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create("https://abarrotescasavargas.mx/api/proyects/anniversaryTest.php");
            webRequest.Headers.Add("user", "ACVprogrammer");
            webRequest.Headers.Add("pass", "V=.a{Xf}e0CR");
            webRequest.Method = "POST";
            webRequest.ContentType = "application/x-www-form-urlencoded";
            webRequest.ContentLength = postBytes.Length;
            Stream requestStream = webRequest.GetRequestStream();

            requestStream.Write(postBytes, 0, postBytes.Length);
            requestStream.Close();

            HttpWebResponse webResponse = (HttpWebResponse)webRequest.GetResponse();
            Stream responseDataStream = webResponse.GetResponseStream();
            StreamReader readerResponseDataStream = new StreamReader(responseDataStream);
            DataContractJsonSerializer js = new DataContractJsonSerializer(typeof(CodigoRespuesta2));
            CodigoRespuesta2 cr = (CodigoRespuesta2)js.ReadObject(responseDataStream);

            readerResponseDataStream.Close();
            webResponse.Close();

            return cr;
        }

        public void getDatosRecargas(ProductoRecargas rec)
        {
            infoRecarga                   = new infoRecarga();
            infoRecarga.id_prod           = 0;
            infoRecarga.id_recarga        = 0;
            infoRecarga.id_prod           = rec.id_prod;
            infoRecarga.id_ma             = 0;
            infoRecarga.id_estado         = 1;
            infoRecarga.tel               = rec.telefono;
            infoRecarga.trequest_id       = "";
            infoRecarga.op_account        = rec.telefono;
            infoRecarga.op_authorization  = "";
            infoRecarga.rcode             = 4;
            infoRecarga.rcode_description = "";
            infoRecarga.rcode_detail      = "";
            infoRecarga.transaction_id    = 0;
            infoRecarga.sku               = rec.sku;
            infoRecarga.monto             = rec.precio;
        }

        public bool guardarRecargaTelefonica()
        {
            Conexion.SqlServer bd = new Conexion.SqlServer();

            try
            {
                string sql = "INSERT INTO recargas_ventas(id_prod,id_movimiento_almacen,id_estado,fecha,tel,trequest_id,op_account,op_authorization,rcode,rcode_description,rcode_detail,transaction_id,transaccion_recarga) " +
                             "VALUES(" + 
                             infoRecarga.id_prod + "," + 
                             infoRecarga.id_ma + "," + 
                             infoRecarga.id_estado + "," + 
                             "GETDATE()," +
                             "'" + infoRecarga.tel + "'," +
                             "'" + infoRecarga.trequest_id + "'," +
                             "'" + infoRecarga.op_account + "'," +
                             "'" + infoRecarga.op_authorization + "'," +
                             infoRecarga.rcode + "," +
                             "'" + infoRecarga.rcode_description + "'," +
                             "'" + infoRecarga.rcode_detail + "'," +
                             infoRecarga.transaction_id +"," +
                             "(select isnull(max(transaccion_recarga),0)+1 from recargas_ventas)" + "); SELECT @@IDENTITY;";

                bd.Conectar();
                bd.Begin();
                bd.Command(sql);

                infoRecarga.id_recarga = bd.Transaccion(sql);

                bd.Commit();
                bd.Cerrar();

                if (infoRecarga.id_recarga > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
                
            }
            catch (Exception)
            {
                bd.Rollback();
                bd.Cerrar();

                return false;
            }
        }

        public bool modEstadoRecargaTelefonica()
        {
            Conexion.SqlServer bd = new Conexion.SqlServer();

            try
            {
                if (infoRecarga.id_recarga > 0)
                {
                    string sql = "UPDATE recargas_ventas SET " +
                                 "id_movimiento_almacen = " + infoRecarga.id_ma + ", " +
                                 "id_estado = " + 0 + "," +
                                 "trequest_id = '" + infoRecarga.trequest_id + "'," +
                                 "op_account = '" + infoRecarga.op_account + "'," +
                                 "op_authorization = '" + infoRecarga.op_authorization + "'," +
                                 "rcode = " + infoRecarga.rcode + "," +
                                 "rcode_description = '" + infoRecarga.rcode_description + "'," +
                                 "rcode_detail = '" + infoRecarga.rcode_detail + "'," +
                                 "transaction_id = " + infoRecarga.transaction_id + " " +
                                 "WHERE id_recarga = " + infoRecarga.id_recarga;

                    bd.Conectar();
                    bd.Begin();
                    bd.Command(sql);
                    bd.Transaccion(sql);
                    bd.Commit();
                    bd.Cerrar();

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                bd.Rollback();
                bd.Cerrar();

                return false;
            }
        }



        public bool modEstadoServicio()
        {
            Conexion.SqlServer bd = new Conexion.SqlServer();

            try
            {
                if (pagoServicioPV.id_movimiento_almacen > 0)
                {
                    string sql = "UPDATE servicios_ventas SET " +
                                 "id_movimiento_almacen = " + pagoServicioPV.id_movimiento_almacen + ", " +
                                 "id_estado = " + 0 + "," +
                                 "no_autorizacion = '" + pagoServicioPV.no_autorizacion + "'," +
                                 "codigo_respuesta = " + pagoServicioPV.rcode + "," +
                                 "descripcion = '" + pagoServicioPV.descripcion + "'" +

                                 "WHERE id_servicio_venta = " + pagoServicioPV.id_servicio_venta;

                    bd.Conectar();
                    bd.Begin();
                    bd.Command(sql);
                    bd.Transaccion(sql);
                    bd.Commit();
                    bd.Cerrar();

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                bd.Rollback();
                bd.Cerrar();

                return false;
            }
        }

        public bool RecargaTelefonicaProveedor()
        {
            bool ret = false;
            try
            {
                ServicioRecargas sr = new ServicioRecargas();
                SaldoPagoWS.TResponse res;

                infoRecarga.trequest_id = sr.GetTRequestID();

                if (infoRecarga.trequest_id.Length > 0)
                {
                    res = sr.DoT(infoRecarga.sku, infoRecarga.tel, infoRecarga.monto);
                    infoRecarga.id_estado = res.rcode;
                    infoRecarga.op_account = res.op_account;
                    infoRecarga.op_authorization = res.op_authorization;
                    infoRecarga.rcode = res.rcode;
                    infoRecarga.rcode_description = res.rcode_description;
                    infoRecarga.rcode_detail = res.rcode_detail;
                    infoRecarga.transaction_id = res.transaction_id;

                    if (infoRecarga.rcode == 2)
                    {
                        for (int i = 0; i < 30; i++)
                        {
                            Thread.Sleep(3000);

                            res = sr.CheckTransaction();
                            infoRecarga.id_estado = res.rcode;
                            infoRecarga.op_account = res.op_account;
                            infoRecarga.op_authorization = res.op_authorization;
                            infoRecarga.rcode = res.rcode;
                            infoRecarga.rcode_description = res.rcode_description;
                            infoRecarga.rcode_detail = res.rcode_detail;
                            infoRecarga.transaction_id = res.transaction_id;

                            if (infoRecarga.rcode != 2)
                            {
                                break;
                            }
                        }
                    }

                    if (infoRecarga.id_estado == 0 && res.rcode == 0)
                    {
                        ret = true;
                    }
                    else
                    {
                        ret = false;
                    }
                }
                else
                {
                    infoRecarga.id_estado = 3;
                    infoRecarga.rcode_description = "Error en el proceso GetTRequestID()";
                    ret = false;
                }
            }
            catch (Exception ex)
            {
                infoRecarga.id_estado = 3;
                infoRecarga.rcode_description = "Error en el proceso RecargaTelefonicaProveedor() "+ ex.Message;
                ret = false;
            }

            return ret;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

            if (movimiento == EsquemaTipoVenta.VentaSuper)
            {
                label1.Text = Sesion.usuario.idTipoCaja == 6 || Sesion.usuario.idTipoCaja == 7 ? "P.V. Súper Mascotas " : "P.V. Súper";
            }
            else
            {
                label1.Text = Sesion.usuario.idTipoCaja == 6 || Sesion.usuario.idTipoCaja == 7 ? "P.V. Mayoreo Mascotas" : "P.V. Mayoreo";
            }
            label1.Text = label1.Text+"\n" +DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss");
            //label1.Text = DateTime.Now.ToLongDateString();
        }

       

        void IMensajesEnPuntoVenta.Ejecutar(CodigoRespuesta3 texto,string telef)
        {
            

            ClienteConcurso = texto;
            VariablesGlobales.idClienteCRM = ClienteConcurso.id;
            telefono = telef;

            VariablesGlobales.esEmpleado = verificarEsEmpleado(telef);
            VariablesGlobales.telefono = telef;
            ActualizarLabelConcurso();
            llenoCliente = true;

        }

        public void Ejecuta(string Consulta, Int32 TO = 0)
        {
            SqlConnection Conecta = new SqlConnection(Core.Auxiliares.CadenaConexionBD.obtenerCadenaConexion());
            Conecta.Open();
            SqlCommand Comando = new SqlCommand(Consulta, Conecta);
            Comando.CommandTimeout = TO;
            Comando.ExecuteNonQuery();
            Conecta.Close();
        }

        public SqlDataReader Tabla(string Consulta, bool Leer = false, bool Suc = false, Int32 TO = 0)
        {
            SqlConnection Conecta = new SqlConnection(Core.Auxiliares.CadenaConexionBD.obtenerCadenaConexion());
            Conecta.Open();
            SqlCommand Comando = new SqlCommand(Consulta, Conecta);

            Comando.CommandTimeout = TO;
            if (Leer)
            {
                SqlDataReader Regis = Comando.ExecuteReader(CommandBehavior.CloseConnection);
                Regis.Read();
                return Regis;
            }
            else
            {
                return Comando.ExecuteReader(CommandBehavior.CloseConnection);
            }
        }

        private bool verificarEsEmpleado(string telefono)
        {
            bool empleado = false;

            Conexion.SqlServer bd = new Conexion.SqlServer();




            try
            {
                string sql = "select case when count(*)>0 then Convert(bit,1) else Convert(bit,0) end from clientesCRM where (telefono1='" + telefono + "' and numeroEmpleado is not null)";
                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    ComboLISTA c = new ComboLISTA();

                    empleado = Convert.ToBoolean(dr[0].ToString());
                    

                }

                bd.Cerrar();



            }
            catch (Exception ex)
            {

                return false;

            }

            return empleado; 
        }

        void IMensajesEnPuntoVenta.Ejecutar2(CodigoRespuesta3 texto, string telef)
        {

           int cantidad= validarClienteMovimientos(telef);



            if (cantidad <= 3)
            {
                ClienteConcurso = texto;


                //VariablesGlobales.idClienteCRM = ClienteConcurso.id;
                // VariablesGlobales.numeroCliente = ClienteConcurso.nombre;
                telefono = telef;
                // ActualizarLabelConcurso();
                llenoCliente = true;

                if (listaVentaSuper.Count > 0 || listaVentaMayoreo.Count > 0)
                    actualizarGrid();
            }
            

        }

        private int validarClienteMovimientos(string telefono)
        {
            int contador = 0;

            Conexion.SqlServer bd = new Conexion.SqlServer();




            try
            {
                string sql = "select count(id_movimiento_almacen) from movimiento_almacen where convert(date,fecha_registro)=convert(date,GETDATE()) and idClienteCRM =( select idClienteCRM from clientesCRM where telefono1='" + telefono + "')"; ;
                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    ComboLISTA c = new ComboLISTA();

                    contador = Convert.ToInt32(dr[0].ToString());


                }

                bd.Cerrar();



            }
            catch (Exception ex)
            {

                return 0;

            }

            return contador;
        }





        void IMensajesEnPuntoVenta.Ejecutar3(CodigoRespuesta3 texto, string telef)
        {


            VariablesGlobales.activo = false;

            if (listaVentaSuper.Count > 0 || listaVentaMayoreo.Count > 0)
                actualizarGrid();

        }


        void IMensajesEnPuntoVenta.EjecutarCliente(ClienteJardines cliente)
        {

            clienteJardines = cliente;
            //VariablesGlobales.activo = false;

            //if (listaVentaSuper.Count > 0 || listaVentaMayoreo.Count > 0)
            //    actualizarGrid();

        }
        
    }


    public class ComboLISTA
    {

        public int idCombo { get; set; }
        public string claveCombo { get; set; }
        public string descCombo { get; set; }
        public decimal precioCombo { get; set; }
        public string claveArticulo { get; set; }
        public string nomArticulo { get; set; }
        public decimal costoarticulo { get; set; }
        public decimal precioArticulo { get; set; }
        public decimal cantidadArticulo { get; set; }

        //public List<ArticulosCombo> ArtsCombo { get; set; }



    }

    public class DetalleVenta
    {
        public string CveArt { get; set; }
        public double Cantidad { get; set; }
        public string Unidad { get; set; }

    }
    public class DatosCliente
    {
        public int IdCliente { get; set; }
        public int CveSuc { get; set; }
        public string Folio { get; set; }
        public DateTime FechaCompra { get; set; }
        public DetalleVenta[] DetalleVentas { get; set; }
    }




    public class RespAgregar
    {
        public bool status { get; set; }
        public string message { get; set; }
    }



    




}