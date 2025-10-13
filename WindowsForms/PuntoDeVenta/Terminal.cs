using cpIntegracionEMV;
//using DocumentFormat.OpenXml.Drawing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace WindowsForms.PuntoDeVenta
{
    public static class Terminal
    {
        public static clsCpIntegracionEMV cpIntegraEMV = new clsCpIntegracionEMV();
        public static clsPrePagoTrx PPOperacion = new clsPrePagoTrx();
        public static clsCodi objCodi = new clsCodi();
        public static clsPayback objPayback { get; set; }

        //pendiente
        //public static cpIntegracionEMV.clsServicios Servicios = new clsServicios();

        private static string _user;
        private static string _pass;
        private static string _usrTrax;
        private static string _company;
        private static string _branch;
        private static string _country;
        private static string _url;
        private static string _tabSelected;
        private static string _resProductos;
        private static bool _imprimeLeyenda;
        private static int _tabGeneral;
        private static int _ini = 0;
        private static string _pagomVMC;
        private static string _pagomAMEX;
        private static string _pagobVMC;
        private static string _pagobAMEX;
        private static string _pagobSIP;
        private static bool _FacturaE;
        private static bool _Points2;
        public static bool Cerrar;

        private static string _paynopain;
        private static string csvAmexenBanda;




        public static string User
        {
            get 
            { return _user; }
            set { _user = value; }
        }

        public static string Pass
        {
            get { return _pass; }
            set { _pass = value; }
        }

        public static string UsrTrx
        {
            get { return _usrTrax; }
            set { _usrTrax = value; }
        }

        public static string Company
        {
            get { return _company; }
            set { _company = value; }
        }

        public static string Branch
        {
            get { return _branch; }
            set { _branch = value; }
        }

        public static string Country
        {
            get { return _country; }
            set { _country = value; }
        }

        public static string Url
        {
            get { return _url; }
            set { _url = value; }
        }

        public static string tabSelected
        {
            get { return _tabSelected; }
            set { _tabSelected = value; }
        }

        public static string resProductos
        {
            get { return _resProductos; }
            set { _resProductos = value; }
        }

        public static bool imprimeLeyenda
        {
            get { return _imprimeLeyenda; }
            set { _imprimeLeyenda = value; }
        }

        public static int tabGeneral
        {
            get { return _tabGeneral; }
            set { _tabGeneral = value; }
        }

        public static int ini
        {
            get { return _ini; }
            set { _ini = value; }
        }

        public static string pagomVMC
        {
            get { return _pagomVMC; }
            set { _pagomVMC = value; }
        }

        public static string pagomAMEX
        {
            get { return _pagomAMEX; }
            set { _pagomAMEX = value; }
        }

        public static string pagobVMC
        {
            get { return _pagobVMC; }
            set { _pagobVMC = value; }
        }

        public static string pagobAMEX
        {
            get { return _pagobAMEX; }
            set { _pagobAMEX = value; }
        }

        public static string pagobSIP
        {
            get { return _pagobSIP; }
            set { _pagobSIP = value; }
        }

        public static bool FacturaE
        {
            get { return _FacturaE; }
            set { _FacturaE = value; }
        }

        public static bool Points2
        {
            get { return _Points2; }
            set { _Points2 = value; }
        }

        //PayNoPain
        public static bool PayNoPain { get; set; }

        //Tiempo Aire
        public static string CSVAmexenBanda
        {
            get { return csvAmexenBanda; }
            set { csvAmexenBanda = value; }
        }


        //URL keyWeb
        public static string URL_PublicKey { get; set; }

        //url para codi
        public static string URL_CODI = "";

        //Info DCC
        public static string infoDCC { get; set; }
        public static string TypeDCC { get; set; }
        public static string TxAmount { get; set; }
        public static decimal CostoServicio { get; set; }

        //manejo de moneda
        public static bool HidePPMoneda = false;
        public static bool HidePPMerchant = false;

        //Cashback
        public static String amountCashback = "";
        public static bool aplicaCashBack = false;
        public static bool cashBackApplied = false;
        public static String amountTotalCashback = "";

        //url para codi
        public static string URL_Ligas = "";

        //Ethernet
        //public static String IPAdress = "";
        public static Boolean validaConectividad = false;
        public static ConnectionType connectionType;

        //payback
        public static string URL_PayBack = "";

        //wpos QT
        public static String LicenseWpos = "";
        public static String SerialNumberWpos = "";

        //para guardar las respuestas de las encuestas
        //public static DataTable TableTemplate1;
        //public static DataTable TableTemplate2;
        //public static DataTable TableTemplate3;
        public static int contadorSurvey = 0;
        //public static IEnumerable<string> response;

        //venta con propina
        public static Boolean addTip = false;
    }
}
