using cpIntegracionEMV;
//using DocumentFormat.OpenXml.Drawing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace WindowsForms.PuntoDeVenta
{
    public static class Banamex
    {


        //pendiente
        //public static cpIntegracionEMV.clsServicios Servicios = new clsServicios();

        private static string _user;
        private static string _pass;
        private static int _timeout;

        public static bool Cerrar;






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

        public static int Timeout
        {
            get { return _timeout; }
            set { _timeout = value; }
        }



        //URL keyWeb

        //Cashback
        public static String amountCashback = "";
        public static bool aplicaCashBack = false;
        public static bool cashBackApplied = false;
        public static String amountTotalCashback = "";
        public static String amount = "";

        ////url para codi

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
