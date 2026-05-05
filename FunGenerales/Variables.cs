using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FunGenerales
{
    public static class Variables
    {
        //public static String Server = "ACER\\SQLSRV2012";
        //public static String CadCon = "Connection Timeout=120;Password=ml110;User ID=sa;Data Source=" + Variables.Server + ";Initial Catalog=CORPORATIVO";
        public static String Server = "192.168.1.6";
        public static String CadCon = "Connection Timeout=0;Password=wincaja;User ID=sa;Persist Security Info=False;Data Source=" + Variables.Server + ";Initial Catalog=PV_VIAMORELOS";
        public static String PassLoc = "wincaja";
        public static String SrvSuc = "192.168.1.11";
        public static String PassSuc = "msoft250713";
        public static String CadSuc = "Connection Timeout=0;Password=wincaja;User ID=sa;Persist Security Info=False;Data Source=" + Variables.SrvSuc + ";Initial Catalog=PV_VIAMORELOS";
        public static String ClaveU;
        public static String Usuario = "";
        public static Int16 NivelU;
        public static String NombreU;
        public static String DeptoU;
        public static String ImpInformes;
        public static double IVA = 0.16;
        public static bool Error;
        public static Int16 Mensajes;
        public static String[] Mes = { "", "ENE", "FEB", "MAR", "ABR", "MAY", "JUN", "JUL", "AGO", "SEP", "OCT", "NOV", "DIC" };
        public static String Msg;
        public static Int32 NRA;
        public static string Sucursal = "";
        public static string ImpresoraT = "";
        public static string ImpresoraC = "";
        //public static String Server = "";
        public static String Base = "";
        public static String CveSuc = "";
        public static String Gerente = "";
        public static String Base2 = "";
        public static String IPWeb = "corporativo.mine.nu";
        

    }
}
