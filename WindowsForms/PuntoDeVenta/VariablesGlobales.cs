using Core.Modelos;
using cpIntegracionEMV;
//using DocumentFormat.OpenXml.Drawing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Controls;
using WindowsForms.Recargas;

namespace WindowsForms.PuntoDeVenta
{
    public static class VariablesGlobales
    {
        internal static bool _anticipo;
        internal static bool _excluido;
        internal static bool _costoclientes;

        internal static bool _esEmpleado;
        internal static string _cashbackBanco;

        internal static bool _cobrocashback;
        internal static decimal _totalSinDescuento;
        internal static decimal _totalAhorrado;
        internal static decimal _totalAhorradoMensaje;
        internal static decimal _montoCashback;
        internal static decimal _costoServicio;
        internal static bool _precioGanaGana;

        internal static string _urlRecargas; 
        internal static string _urlRServicios;
        internal static string _referenciaVale;

        internal static bool _recargas;
        internal static bool _servicios;

        internal static bool _validoVeces;
        internal static bool _ClienteValidado;

        internal static decimal _porcentajeGanaGana;

        internal static CodigoBarraCliente _codigo;

        internal static bool _multicodigo;

        internal static bool _mensajeTexto;


        //internal static bool sinCliente;

        //public static clsCpIntegracionEMV cpIntegraEMV = new clsCpIntegracionEMV();
        //public static clsPrePagoTrx PPOperacion = new clsPrePagoTrx();
        //public static clsCodi objCodi = new clsCodi();
        //public static clsPayback objPayback { get; set; }

        //pendiente
        //public static cpIntegracionEMV.clsServicios Servicios = new clsServicios();

        private static int _idClienteCRM;

        private static int _idAnticipo;
        private static bool _activo;
        private static bool _sinCliente;
        private static bool _cotizaSinCliente;
        private static bool _gana;

        private static decimal _total;
        private static string _numeroCliente;
        private static string _llavero;
        private static string _telefono;
        private static string _token;
        private static string _tokenServicio;
        private static string _namecliente;


        private static ArticuloRecargas _articuloRecarga;


        private static List<int> _listaArticulosGananana; 
            private static List<int> _listaArticulosCodigoBarras;
        //private static string _usrTrax;
        //private static string _company;
        //private static string _branch;
        //private static string _country;
        //private static string _url;
        //private static string _tabSelected;
        //private static string _resProductos;
        //private static bool _imprimeLeyenda;
        //private static int _tabGeneral;
        //private static int _ini = 0;
        //private static string _pagomVMC;
        //private static string _pagomAMEX;
        //private static string _pagobVMC;
        //private static string _pagobAMEX;
        //private static string _pagobSIP;
        //private static bool _FacturaE;
        //private static bool _Points2;
        //public static bool Cerrar;

        //private static string _paynopain;
        //private static string csvAmexenBanda;




        //public static string User
        //{
        //    get 
        //    { return _user; }
        //    set { _user = value; }
        //}

        //public static string Pass
        //{
        //    get { return _pass; }
        //    set { _pass = value; }
        //}

        //public static string UsrTrx
        //{
        //    get { return _usrTrax; }
        //    set { _usrTrax = value; }
        //}

        //public static string Company
        //{
        //    get { return _company; }
        //    set { _company = value; }
        //}

        //public static string Branch
        //{
        //    get { return _branch; }
        //    set { _branch = value; }
        //}

        //public static string Country
        //{
        //    get { return _country; }
        //    set { _country = value; }
        //}

        //public static string Url
        //{
        //    get { return _url; }
        //    set { _url = value; }
        //}

        //public static string tabSelected
        //{
        //    get { return _tabSelected; }
        //    set { _tabSelected = value; }
        //}

        //public static string resProductos
        //{
        //    get { return _resProductos; }
        //    set { _resProductos = value; }
        //}

        //public static bool imprimeLeyenda
        //{
        //    get { return _imprimeLeyenda; }
        //    set { _imprimeLeyenda = value; }
        //}

        

                  public static string referenciaVale
        {
            get { return _referenciaVale; }
            set { _referenciaVale = value; }
        }

        public static ArticuloRecargas articuloRecarga
        {
            get { return _articuloRecarga; }
            set { _articuloRecarga = value; }
        }


        public static CodigoBarraCliente codigo
        {
            get { return _codigo; }
            set { _codigo = value; }
        }


        public static bool multiCodigo
        {
            get { return _multicodigo; }
            set { _multicodigo = value; }
        }


        public static bool mensajeTexto
        {
            get { return _mensajeTexto; }
            set { _mensajeTexto = value; }
        }

        

        public static int idAnticipo
        {
            get { return _idAnticipo; }
            set { _idAnticipo = value; }
        }

        public static int idClienteCRM
        {
            get { return _idClienteCRM; }
            set { _idClienteCRM = value; }
        }

        

             public static string token
        {
            get { return _token; }
            set { _token = value; }
        }

        public static string tokenServicio
        {
            get { return _tokenServicio; }
            set { _tokenServicio = value; }
        }

        public static string urlRecargas
        {
            get { return _urlRecargas; }
            set { _urlRecargas = value; }
        }

        public static string urlServicios
        {
            get { return _urlRServicios; }
            set { _urlRServicios = value; }
        }




        public static string llavero
        {
            get { return _llavero; }
            set { _llavero = value; }
        }

        public static string telefono
        {
            get { return _telefono; }
            set { _telefono = value; }
        }

        public static string namecliente
        {
            get { return _namecliente; }
            set { _namecliente = value; }
        }

        public static string numeroCliente
        {
            get { return _numeroCliente; }
            set { _numeroCliente = value; }
        }

        public static bool cobroCashback
        {
            get { return _cobrocashback; }
            set { _cobrocashback = value; }
        }


        public static bool excluido
        {
            get { return _excluido; }
            set { _excluido = value; }
        }


        public static bool recargasActivo
        {
            get { return _recargas; }
            set { _recargas = value; }
        }

        public static bool serviciosActivo
        {
            get { return _servicios; }
            set { _servicios = value; }
        }


        public static bool validoVeces
        {
            get { return _validoVeces; }
            set { _validoVeces = value; }
        }

        public static bool ClienteValidado
        {
            get { return _ClienteValidado; }
            set { _ClienteValidado = value; }
        }

        


        public static bool esEmpleado
        {
            get { return _esEmpleado; }
            set { _esEmpleado = value; }
        }

    

        public static decimal montoCashback
        {
            get { return _montoCashback; }
            set { _montoCashback = value; }
        }


        public static decimal porcentajeGanaGana
        {
            get { return _porcentajeGanaGana; }
            set { _porcentajeGanaGana = value; }
        }

        public static string cashbackBanco
        {
            get { return _cashbackBanco; }
            set { _cashbackBanco = value; }
        }



        public static decimal costoServicio
        {
            get { return _costoServicio; }
            set { _costoServicio = value; }
        }

        public static bool anticipo
        {
            get { return _anticipo; }
            set { _anticipo = value; }
        }

        public static bool costoclientes
        {
            get { return _costoclientes; }
            set { _costoclientes = value; }
        }

        public static bool precioGanaGana
        {
            get { return _precioGanaGana; }
            set { _precioGanaGana = value; }
        }
        

        public static bool activo
        {
            get { return _activo; }
            set { _activo = value; }
        }

        public static bool gana
        {
            get { return _gana; }
            set { _gana = value; }
        }

        public static bool sinCliente
        {
            get { return _sinCliente; }
            set { _sinCliente = value; }
        }

        public static bool cotizaSinCliente
        {
            get { return _cotizaSinCliente; }
            set { _cotizaSinCliente = value; }
        }

        public static decimal total
        {
            get { return _total; }
            set { _total = value; }
        }

        public static decimal totalSinDescuento
        {
            get { return _totalSinDescuento; }
            set { _totalSinDescuento = value; }
        }



        public static decimal totalAhorrado
        {
            get { return _totalAhorrado; }
            set { _totalAhorrado = value; }
        }

        public static decimal totalAhorradoMensaje
        {
            get { return _totalAhorradoMensaje; }
            set { _totalAhorradoMensaje = value; }
        }

        public static List<int> listaArticulosGananana
        {
            get { return _listaArticulosGananana; }
            set { _listaArticulosGananana = value; }
        }

        public static List<int> listaArticulosCodigoBarras
        {
            get { return _listaArticulosCodigoBarras; }
            set { _listaArticulosCodigoBarras = value; }
        }

       

        //public static List<int> listaArticulosGananana { get;  set; }


        //public static int ini
        //{
        //    get { return _ini; }
        //    set { _ini = value; }
        //}

        //public static string pagomVMC
        //{
        //    get { return _pagomVMC; }
        //    set { _pagomVMC = value; }
        //}

        //public static string pagomAMEX
        //{
        //    get { return _pagomAMEX; }
        //    set { _pagomAMEX = value; }
        //}

        //public static string pagobVMC
        //{
        //    get { return _pagobVMC; }
        //    set { _pagobVMC = value; }
        //}

        //public static string pagobAMEX
        //{
        //    get { return _pagobAMEX; }
        //    set { _pagobAMEX = value; }
        //}

        //public static string pagobSIP
        //{
        //    get { return _pagobSIP; }
        //    set { _pagobSIP = value; }
        //}

        //public static bool FacturaE
        //{
        //    get { return _FacturaE; }
        //    set { _FacturaE = value; }
        //}

        //public static bool Points2
        //{
        //    get { return _Points2; }
        //    set { _Points2 = value; }
        //}

        ////PayNoPain
        //public static bool PayNoPain { get; set; }

        ////Tiempo Aire
        //public static string CSVAmexenBanda
        //{
        //    get { return csvAmexenBanda; }
        //    set { csvAmexenBanda = value; }
        //}


        ////URL keyWeb
        //public static string URL_PublicKey { get; set; }

        ////url para codi
        //public static string URL_CODI = "";

        ////Info DCC
        //public static string infoDCC { get; set; }
        //public static string TypeDCC { get; set; }
        //public static string TxAmount { get; set; }
        //public static decimal CostoServicio { get; set; }

        ////manejo de moneda
        //public static bool HidePPMoneda = false;
        //public static bool HidePPMerchant = false;

        ////Cashback
        //public static String amountCashback = "";
        //public static bool aplicaCashBack = false;
        //public static bool cashBackApplied = false;
        //public static String amountTotalCashback = "";

        ////url para codi
        //public static string URL_Ligas = "";

        ////Ethernet
        ////public static String IPAdress = "";
        //public static Boolean validaConectividad = false;
        //public static ConnectionType connectionType;

        ////payback
        //public static string URL_PayBack = "";

        ////wpos QT
        //public static String LicenseWpos = "";
        //public static String SerialNumberWpos = "";

        ////para guardar las respuestas de las encuestas
        ////public static DataTable TableTemplate1;
        ////public static DataTable TableTemplate2;
        ////public static DataTable TableTemplate3;
        //public static int contadorSurvey = 0;
        ////public static IEnumerable<string> response;

        ////venta con propina
        //public static Boolean addTip = false;
    }
}
